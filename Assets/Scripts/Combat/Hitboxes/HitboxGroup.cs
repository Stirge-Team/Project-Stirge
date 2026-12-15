using System.Collections.Generic;
using UnityEngine;

namespace Stirge.Combat.Hitboxes
{
    public class HitboxGroup : Hitbox
    {
        [SerializeField] private HitboxCollider[] m_hitboxes = new HitboxCollider[0];

        public override void SetData(SerializedHitboxData hitboxData)
        {
            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                hitbox.SetData(hitboxData);
            }
        }
        protected override void Enable()
        {
            // reset collided objects
            SavedHurtboxes.Clear();
            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                hitbox.SetProperties(Owner, this);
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

        public override void OnGroupHit(HitData data, HitboxCollider hit)
        {
            if (Owner == null)
            {
                Debug.LogError($"Please provide a reference to the owner of this {nameof(HitboxGroup)}!", this);
                enabled = false;
                return;
            }

            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                if (hitbox != hit) // ??
                    hitbox.OnGroupHit(data, hit);
            }
        }

        public override void SetProperties(CombatEntity owner, HitboxGroup group)
        {
            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                if (hitbox != null)
                    hitbox.SetProperties(owner, this);
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                if (hitbox != null)
                    hitbox.SetProperties(Owner, this);
            }
        }

        public override void DrawGizmos()
        {
            foreach (HitboxCollider hitbox in m_hitboxes)
            {
                if (hitbox != null)
                    hitbox.DrawGizmos();
            }
        }
#endif
    }

}
