using UnityEngine;

namespace Stirge.Combat.Hitboxes
{
    using Stirge.UtilityAI;

    public readonly struct HitData
    {
        public readonly CombatEntity attacker;
        public readonly CombatEntity target;
        public readonly int damage;
        public readonly Vector3 hitPosition;
        public readonly Vector3 hitVelocity;
        public readonly Status[] inflictedStatuses;

        public HitData(CombatEntity attacker, CombatEntity target, int damage, Vector3 hitPosition, Vector3 hitVelocity, Status[] inflictedStatuses = null)
        {
            this.attacker = attacker;
            this.target = target;
            this.damage = damage;
            this.hitPosition = hitPosition;
            this.hitVelocity = hitVelocity;
            this.inflictedStatuses = inflictedStatuses;
        }
    }
}
