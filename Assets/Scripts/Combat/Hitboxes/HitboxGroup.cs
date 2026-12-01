using UnityEngine;

namespace Stirge.Combat.Hitboxes
{
    public class HitboxGroup : Hitbox
    {
        [SerializeField] private HitboxCollider[] m_hitboxes = new HitboxCollider[0];

        public override void InitHitbox(SerializedHitboxData hitboxData)
        {
            if (m_owner == null)
            {
                Debug.LogError($"Please provide a reference to the owner of this {nameof(HitboxGroup)}!", this);
                enabled = false;
                return;
            }

            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                hitbox.SetOwner(m_owner);
                hitbox.InitHitbox(hitboxData);
            }
        }
        protected override void EnableHitbox()
        {
            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                hitbox.isActive = true;
            }
        }
        protected override void DisableHitbox()
        {
            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                hitbox.isActive = false;
            }
        }
    }
}
