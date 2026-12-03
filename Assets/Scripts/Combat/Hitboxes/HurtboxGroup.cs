using UnityEngine;

namespace Stirge.Combat.Hitboxes
{
    public class HurtboxGroup : Hurtbox
    {
        [SerializeField] private HurtboxCollider[] m_hurtboxes = new HurtboxCollider[0];

        public override void SetData(SerializedHurtboxData hurtboxData)
        {
            foreach (HurtboxCollider hurtbox in m_hurtboxes)
            {
                hurtbox.SetData(hurtboxData);
            }
        }

        protected override void Enable()
        {
            foreach (HurtboxCollider hurtbox in m_hurtboxes)
            {
                hurtbox.IsActive = true;
            }
        }

        protected override void Disable()
        {
            foreach (HurtboxCollider hurtbox in m_hurtboxes)
            {
                hurtbox.IsActive = false;
            }
        }

        public override void OnGroupHit(HitData data, HurtboxCollider hit)
        {
            if (Owner == null)
            {
                Debug.LogError($"Please provide a reference to the owner of this {nameof(HurtboxGroup)}!", this);
                enabled = false;
                return;
            }

            foreach (HurtboxCollider hurtbox in m_hurtboxes)
            {
                if (hurtbox != hit) // ??
                    hurtbox.OnGroupHit(data, hit);
            }
        }

#if UNITY_EDITOR
        public override void SetProperties(CombatEntity owner, HurtboxGroup group)
        {
            m_owner = owner;
        }

        // fine to do this in Validate as these properties never change during gameplay
        private void OnValidate()
        {
            foreach (HurtboxCollider hurtbox in m_hurtboxes)
            {
                if (hurtbox != null)
                    hurtbox.SetProperties(Owner, this);
            }
        }

        public override void DrawGizmos()
        {
            foreach (HurtboxCollider hurtbox in m_hurtboxes)
            {
                if (hurtbox != null)
                    hurtbox.DrawGizmos();
            }
        }
#endif
    }
}
