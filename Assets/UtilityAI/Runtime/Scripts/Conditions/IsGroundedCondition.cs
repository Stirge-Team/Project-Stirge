using UnityEngine;

namespace Stirge.UtilityAI.Conditions
{
    using Combat;
    using Serialization;

    public class IsGroundedCondition : Condition<IScorable>, INotSetupable
    {
        public override bool Evaluate(CombatEntity user, CombatEntity target)
        {
            return user.Motor.IsGrounded;
        }
    }
}
