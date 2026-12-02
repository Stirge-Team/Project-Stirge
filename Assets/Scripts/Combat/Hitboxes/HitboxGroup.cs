using UnityEngine;

namespace Stirge.Combat.Hitboxes
{
    public class HitboxGroup : Hitbox
    {
        [SerializeField] private HitboxCollider[] m_hitboxes = new HitboxCollider[0];

        public override void SetData(SerializedHitboxData hitboxData)
        {
            if (Owner == null)
            {
                Debug.LogError($"Please provide a reference to the owner of this {nameof(HitboxGroup)}!", this);
                enabled = false;
                return;
            }

            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                hitbox.SetData(hitboxData);
            }
        }
        protected override void Enable()
        {
            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                hitbox.IsActive = true;
            }
        }
        protected override void Disable()
        {
            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                hitbox.IsActive = false;
            }
        }

        protected override void Hit(HurtboxCollider target)
        {
            
        }

        public override void OnGroupHit(HitData data, HitboxCollider hit)
        {
            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                if (hitbox != hit)
                    hitbox.OnGroupHit(data, hit);
            }
        }

        public override void SetOwner(CombatEntity owner)
        {
            m_owner = owner;
            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                hitbox.SetOwner(owner);
            }
        }

        public override void SetGroup(HitboxGroup group)
        {
            m_group = group;
            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                hitbox.SetGroup(this);
            }
        }

#if UNITY_EDITOR
        public override void OnDrawGizmosSelected()
        {
            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                hitbox.OnDrawGizmosSelected();
            }
        }
    }
#endif
}
