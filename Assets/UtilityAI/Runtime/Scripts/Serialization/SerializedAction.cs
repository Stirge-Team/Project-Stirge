using System;
using UnityEngine;
using UnityEngine.Timeline;

namespace Stirge.UtilityAI
{
    using Serialization;

    [CreateAssetMenu(menuName = "Utility AI/Serialized Actions/Action", fileName = "New Action")]
    public class SerializedAction : ScriptableObject
    {
        [SerializeField, Range(0, 5f)] protected float m_scoreScaling = 1f;
        [SerializeField] protected bool m_shouldFlushPlayerInputBuffer = true;
        [SerializeField] protected float m_duration;
        [SerializeField] protected string m_displayName;
        [SerializeField] protected ActionType m_actionType;
        [SerializeField] protected TimelineAsset m_timeline;
        [SerializeField, Min(0)] protected float m_damage = 1f;
        [SerializeField, Min(0)] protected float m_range = 1f;
        [SerializeField] protected bool m_snapping = false;
        [SerializeField] protected SerializedStatus_Base[] m_statuses = new SerializedStatus_Base[0];
        [SerializeField] protected SerializedCondition_Base[] m_conditions = new SerializedCondition_Base[0];
        [SerializeField] protected SerializedScoringMethod_Base[] m_scoringMethods = new SerializedScoringMethod_Base[0];

        public bool ShouldFlushPlayerInputBuffer => m_shouldFlushPlayerInputBuffer;

        public virtual Type ActionType => typeof(Action);

        protected Status[] CreateRuntimeStatuses(Action action)
        {
            int statusCount = m_statuses.Length;
            Status[] statuses = new Status[statusCount];
            for (int i = 0; i < statusCount; i++)
            {
                statuses[i] = m_statuses[i].CreateRuntimeStatus(action);
            }
            return statuses;
        }

        protected ICondition[] CreateRuntimeConditions(Action action)
        {
            int conditionCount = m_conditions.Length;
            ICondition[] conditions = new ICondition[conditionCount];
            for (int i = 0; i < conditionCount; i++)
            {
                conditions[i] = m_conditions[i].CreateRuntimeCondition(action);
            }
            return conditions;
        }

        protected IScoringMethod[] CreateRuntimeScoringMethods(Action action)
        {
            int scoringMethodCount = m_scoringMethods.Length;
            IScoringMethod[] scoringMethods = new IScoringMethod[scoringMethodCount];
            for (int i = 0; i < scoringMethodCount; i++)
            {
                scoringMethods[i] = m_scoringMethods[i].CreateRuntimeScoringMethod(action);
            }
            return scoringMethods;
        }

        public virtual Action CreateRuntimeAction()
        {
            var action = Action.Create<Action>(m_scoreScaling, m_shouldFlushPlayerInputBuffer, m_duration, m_displayName, m_actionType, m_timeline, m_damage, m_range, m_snapping, m_statuses);
            action.Setup(CreateRuntimeStatuses(action), CreateRuntimeConditions(action), CreateRuntimeScoringMethods(action));
            return action;
        }
    }

    public abstract class SerializedAction<TAction, TArg> : SerializedAction where TAction : Action, ISetupable<TArg>, new()
    {
        [SerializeField, NameOverriden(0)] private TArg m_arg;

        public override Type ActionType => typeof(TAction);

        public sealed override Action CreateRuntimeAction()
        {
            var action = Action.Create<TAction, TArg>(m_arg, m_scoreScaling, m_shouldFlushPlayerInputBuffer, m_duration, m_displayName, m_actionType, m_timeline, m_damage, m_range, m_snapping, m_statuses);
            action.Setup(CreateRuntimeStatuses(action), CreateRuntimeConditions(action), CreateRuntimeScoringMethods(action));
            return action;
        }
    }

    public abstract class SerializedAction<TAction, TArg0, TArg1> : SerializedAction where TAction : Action, ISetupable<TArg0, TArg1>, new()
    {
        [SerializeField, NameOverriden(0)] private TArg0 m_arg0;
        [SerializeField, NameOverriden(1)] private TArg1 m_arg1;

        public override Type ActionType => typeof(TAction);

        public sealed override Action CreateRuntimeAction()
        {
            var action = Action.Create<TAction, TArg0, TArg1>(m_arg0, m_arg1, m_scoreScaling, m_shouldFlushPlayerInputBuffer, m_duration, m_displayName, m_actionType, m_timeline, m_damage, m_range, m_snapping, m_statuses);
            action.Setup(CreateRuntimeStatuses(action), CreateRuntimeConditions(action), CreateRuntimeScoringMethods(action));
            return action;
        }
    }

    public abstract class SerializedAction<TAction, TArg0, TArg1, TArg2> : SerializedAction where TAction : Action, ISetupable<TArg0, TArg1, TArg2>, new()
    {
        [SerializeField, NameOverriden(0)] private TArg0 m_arg0;
        [SerializeField, NameOverriden(1)] private TArg1 m_arg1;
        [SerializeField, NameOverriden(2)] private TArg2 m_arg2;

        public override Type ActionType => typeof(TAction);

        public sealed override Action CreateRuntimeAction()
        {
            var action = Action.Create<TAction, TArg0, TArg1, TArg2>(m_arg0, m_arg1, m_arg2, m_scoreScaling, m_shouldFlushPlayerInputBuffer, m_duration, m_displayName, m_actionType, m_timeline, m_damage, m_range, m_snapping, m_statuses);
            action.Setup(CreateRuntimeStatuses(action), CreateRuntimeConditions(action), CreateRuntimeScoringMethods(action));
            return action;
        }
    }

    public abstract class SerializedAction<TAction, TArg0, TArg1, TArg2, TArg3> : SerializedAction where TAction : Action, ISetupable<TArg0, TArg1, TArg2, TArg3>, new()
    {
        [SerializeField, NameOverriden(0)] private TArg0 m_arg0;
        [SerializeField, NameOverriden(1)] private TArg1 m_arg1;
        [SerializeField, NameOverriden(2)] private TArg2 m_arg2;
        [SerializeField, NameOverriden(3)] private TArg3 m_arg3;

        public sealed override Type ActionType => typeof(TAction);

        public sealed override Action CreateRuntimeAction()
        {
            var action = Action.Create<TAction, TArg0, TArg1, TArg2, TArg3>(m_arg0, m_arg1, m_arg2, m_arg3, m_scoreScaling, m_shouldFlushPlayerInputBuffer, m_duration, m_displayName, m_actionType, m_timeline, m_damage, m_range, m_snapping, m_statuses);
            action.Setup(CreateRuntimeStatuses(action), CreateRuntimeConditions(action), CreateRuntimeScoringMethods(action));
            return action;
        }
    }

    public abstract class SerializedAction<TAction, TArg0, TArg1, TArg2, TArg3, TArg4> : SerializedAction where TAction : Action, ISetupable<TArg0, TArg1, TArg2, TArg3, TArg4>, new()
    {
        [SerializeField, NameOverriden(0)] private TArg0 m_arg0;
        [SerializeField, NameOverriden(1)] private TArg1 m_arg1;
        [SerializeField, NameOverriden(2)] private TArg2 m_arg2;
        [SerializeField, NameOverriden(3)] private TArg3 m_arg3;
        [SerializeField, NameOverriden(4)] private TArg4 m_arg4;

        public sealed override Type ActionType => typeof(TAction);

        public sealed override Action CreateRuntimeAction()
        {
            var action = Action.Create<TAction, TArg0, TArg1, TArg2, TArg3, TArg4>(m_arg0, m_arg1, m_arg2, m_arg3, m_arg4, m_scoreScaling, m_shouldFlushPlayerInputBuffer, m_duration, m_displayName, m_actionType, m_timeline, m_damage, m_range, m_snapping, m_statuses);
            action.Setup(CreateRuntimeStatuses(action), CreateRuntimeConditions(action), CreateRuntimeScoringMethods(action));
            return action;
        }
    }
}
