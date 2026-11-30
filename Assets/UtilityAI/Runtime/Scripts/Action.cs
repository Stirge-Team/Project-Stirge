using System.Linq;
using UnityEngine;
using UnityEngine.Timeline;

namespace Stirge.UtilityAI
{
    using Combat;
    using Serialization;

    public enum ActionType
    {
        Melee,
        Ranged,
        Movement,
        Utility
    }

    /// <summary>
    /// Part of the <see cref="UtilityBrain"/>. Used to determine the things the <see cref="UtilityEnemy"/> can do.<br/>
    /// When inheriting this class, you must also implement either <see cref="INotSetupable"/> or one of the <see cref="ISetupable{TArg}"/> interfaces.
    /// The number of generic arguments in <see cref="ISetupable{TArg}"/> should be equal to the number of unique properties you want your <see cref="Action"/> to have.
    /// </summary>
    public class Action : IScorable
    {
        // fields
        /// <summary>
        /// The returned score of this <see cref="Action"/> will be multiplied by this value.
        /// </summary>
        private float m_scoreScaling = 1f;
        /// <summary>
        /// If the <see cref="Player.Player"/> performs this <see cref="Action"/>, should the <see cref="Input.PlayerInputProcessing"/> buffer be flushed?
        /// </summary>
        private bool m_shouldFlushPlayerInputBuffer;
        /// <summary>
        /// The length of time in seconds the <see cref="UtilityBrain"/> will wait after this <see cref="Action"/> is Performed until it Evaluates a new <see cref="Action"/>.
        /// </summary>
        private float m_duration;
        /// <summary>
        /// The name of this <see cref="Action"/> for testing purposes and in case we want to be able to show the Player names of Attacks.
        /// </summary>
        private string m_displayName;
        /// <summary>
        /// Which type of <see cref="Action"/> this is.
        /// </summary>
        private ActionType m_actionType;
        /// <summary>
        /// The <see cref="TimelineAsset"/> that will be played when this <see cref="Action"/> is performed.
        /// </summary>
        private TimelineAsset m_timeline;
        /// <summary>
        /// The base damage if this is an Attack.
        /// </summary>
        private float m_damage = 1f;
        /// <summary>
        /// The base range if this is an Attack.
        /// </summary>
        private float m_range = 1f;
        /// <summary>
        /// If this attack will snap onto nearby targets.
        /// </summary>
        private bool m_snapping = true;
        /// <summary>
        /// The <see cref="Status"/>es that can be inflicted by this <see cref="Action"/>. See the individual <see cref="Status"/>es for targeting information.
        /// </summary>
        private Status[] m_statuses;
        /// <summary>
        /// The Conditions that must be met for this <see cref="Action"/> to be Performed.
        /// </summary>
        private ICondition[] m_conditions;
        /// <summary>
        /// The ScoringMethods that determine the score this <see cref="Action"/> will return when Evaluated.
        /// </summary>
        private IScoringMethod[] m_scoringMethods;
        private SerializedStatus_Base[] m_serializedStatuses;

        protected bool m_performed;

        // properties
        public bool ShouldFlushPlayerInputBuffer => m_shouldFlushPlayerInputBuffer;
        public float Duration => m_duration;
        public string DisplayName => m_displayName;
        public ActionType ActionType => m_actionType;
        public TimelineAsset Timeline => m_timeline;
        public float Damage => m_damage;
        public float Range => m_range;
        public bool DoSnapping => m_snapping;

        /// <inheritdoc/>
        public float Evaluate(UtilityEnemy user, CombatEntity target)
        {
            // If any Condition is false, return 0 score
            foreach (ICondition condition in m_conditions)
            {
                if (!condition.Evaluate(user, target))
                    return 0f;
            }

            // Get score from Scoring Methods
            int scoringMethodCount = m_scoringMethods.Length;
            float scoringMethodScore = scoringMethodCount > 0 ? m_scoringMethods.Sum(m => m.Evaluate(user, target)) / scoringMethodCount : 0f;

            // Get Score from Statuses
            int statusCount = m_statuses.Length;
            float statusScore = statusCount > 0 ? m_statuses.Sum(s => s.Evaluate(user, target)) / statusCount : 0f;

            return (scoringMethodScore + statusScore + EvaluateInternal(user, target)) * m_scoreScaling;
        }

        /// <inheritdoc cref="IScorable.Evaluate"/>
        protected virtual float EvaluateInternal(UtilityEnemy user, CombatEntity target)
        {
            return 1f;
        }

        /// <summary>
        /// What happens when the <paramref name="user"/> Performs this <see cref="Action"/>.
        /// </summary>
        public virtual void Perform(CombatEntity user, CombatEntity target)
        {
            if (!m_performed)
            {
                m_performed = true;
                user.PerformAction(this);
            }
        }

        public virtual void Reset()
        {
            m_performed = false;
        }

        /// <summary>
        /// Override to draw custom gizmos per Action.
        /// </summary>
        public virtual void OnDrawGizmos(CombatEntity user, CombatEntity target)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(user.Motor.GetPosition(), m_range);
        }

        public Status CreateRuntimeStatusAtIndex(int statusIndex)
        {
            return m_serializedStatuses[statusIndex].CreateRuntimeStatus(this);
        }

        #region Setup
        public void Setup(Status[] statuses, ICondition[] conditions, IScoringMethod[] scoringMethods)
        {
            m_statuses = statuses;
            m_conditions = conditions;
            m_scoringMethods = scoringMethods;
        }

        public static TAction Create<TAction>(float scaling, bool shouldFlushPlayerInputBuffer, float duration, string displayName, ActionType actionType, TimelineAsset timeline, float damage, float range, bool snapping, SerializedStatus_Base[] serializedStatuses) where TAction : Action, new()
        {
            TAction action = new()
            {
                m_scoreScaling = scaling,
                m_shouldFlushPlayerInputBuffer = shouldFlushPlayerInputBuffer,
                m_duration = duration,
                m_displayName = displayName,
                m_actionType = actionType,
                m_timeline = timeline,
                m_damage = damage,
                m_range = range,
                m_snapping = snapping,
                m_serializedStatuses = serializedStatuses,
            };

            return action;
        }
        public static TAction Create<TAction, TArg>(TArg arg, float scaling, bool shouldFlushPlayerInputBuffer, float duration, string displayName, ActionType actionType, TimelineAsset timeline, float damage, float range, bool snapping, SerializedStatus_Base[] serializedStatuses) where TAction : Action, ISetupable<TArg>, new()
        {
            var action = Create<TAction>(scaling, shouldFlushPlayerInputBuffer, duration, displayName, actionType, timeline, damage, range, snapping, serializedStatuses);
            action.Setup(arg);
            return action;
        }
        public static TAction Create<TAction, TArg0, TArg1>(TArg0 arg0, TArg1 arg1, float scaling, bool shouldFlushPlayerInputBuffer, float duration, string displayName, ActionType actionType, TimelineAsset timeline, float damage, float range, bool snapping, SerializedStatus_Base[] serializedStatuses) where TAction : Action, ISetupable<TArg0, TArg1>, new()
        {
            var action = Create<TAction>(scaling, shouldFlushPlayerInputBuffer, duration, displayName, actionType, timeline, damage, range, snapping, serializedStatuses);
            action.Setup(arg0, arg1);
            return action;
        }
        public static TAction Create<TAction, TArg0, TArg1, TArg2>(TArg0 arg0, TArg1 arg1, TArg2 arg2, float scaling, bool shouldFlushPlayerInputBuffer, float duration, string displayName, ActionType actionType, TimelineAsset timeline, float damage, float range, bool snapping, SerializedStatus_Base[] serializedStatuses) where TAction : Action, ISetupable<TArg0, TArg1, TArg2>, new()
        {
            var action = Create<TAction>(scaling, shouldFlushPlayerInputBuffer, duration, displayName, actionType, timeline, damage, range, snapping, serializedStatuses);
            action.Setup(arg0, arg1, arg2);
            return action;
        }
        public static TAction Create<TAction, TArg0, TArg1, TArg2, TArg3>(TArg0 arg0, TArg1 arg1, TArg2 arg2, TArg3 arg3, float scaling, bool shouldFlushPlayerInputBuffer, float duration, string displayName, ActionType actionType, TimelineAsset timeline, float damage, float range, bool snapping, SerializedStatus_Base[] serializedStatuses) where TAction : Action, ISetupable<TArg0, TArg1, TArg2, TArg3>, new()
        {
            var action = Create<TAction>(scaling, shouldFlushPlayerInputBuffer, duration, displayName, actionType, timeline, damage, range, snapping, serializedStatuses);
            action.Setup(arg0, arg1, arg2, arg3);
            return action;
        }
        public static TAction Create<TAction, TArg0, TArg1, TArg2, TArg3, TArg4>(TArg0 arg0, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, float scaling, bool shouldFlushPlayerInputBuffer, float duration, string displayName, ActionType actionType, TimelineAsset timeline, float damage, float range, bool snapping, SerializedStatus_Base[] serializedStatuses) where TAction : Action, ISetupable<TArg0, TArg1, TArg2, TArg3, TArg4>, new()
        {
            var action = Create<TAction>(scaling, shouldFlushPlayerInputBuffer, duration, displayName, actionType, timeline, damage, range, snapping, serializedStatuses);
            action.Setup(arg0, arg1, arg2, arg3, arg4);
            return action;
        }
        #endregion
    }
}
