using System;
using UnityEngine;

namespace Stirge.UtilityAI.Statuses
{
    using Combat;
    using Serialization;

    public class Knockback : Status, ISetupable<float, Vector3, Knockback.LocalTo>
    {
        private float m_strength;
        private Vector3 m_direction;
        private LocalTo m_localTo;

        public override Type StatusType => typeof(Knockback);

        public override StatusStackType StackType => StatusStackType.Single;
        public override StatusDurationType DurationType => StatusDurationType.Instant;

        public void Setup(float strength, Vector3 direction, LocalTo localTo)
        {
            m_strength = strength;
            m_direction = direction;
            m_localTo = localTo;
        }

        protected override float EvaluateInternal(UtilityEnemy user, CombatEntity target)
        {
            return target.IsStunned ? 0f : 5f;
        }

        protected override void OnApplyInternal(CombatEntity inflicter, CombatEntity target)
        {
            Vector3 direction = m_localTo switch
            {
                LocalTo.World => m_direction,
                LocalTo.Inflicter => inflicter.Motor.GetRotation() * m_direction,
                LocalTo.Target => target.Motor.GetRotation() * m_direction,
                _ => m_direction,
            };
            Vector3 knockback = direction * m_strength;
            target.Motor.SetVelocity(knockback);

            target.Motor.onBecomeGrounded += OnTargetBecomeGrounded;

            target.OnEndStunned += OnTargetEndStun;
        }

        public override void OnUpdate(CombatEntity target)
        {
            
        }

        protected override void OnClearInternal(CombatEntity target)
        {
            
        }

        private void OnTargetBecomeGrounded(CombatEntity target)
        {
            // knockdown logic here
            target.Motor.StartKnockdown();
            
            //Debug.Log("Landed"); // double check using this log if called at right time, when landing after being knocked back
            //Debug.Break();

            target.Motor.onBecomeGrounded -= OnTargetBecomeGrounded;
        }

        private void OnTargetEndStun(CombatEntity target)
        {
            //Debug.Log("Stun Finished");
            //Debug.Break();

            target.Motor.EndKnockdown();

            target.OnEndStunned -= OnTargetEndStun;
        }

        public enum LocalTo
        {
            World,
            Inflicter,
            Target
        }
    }
}
