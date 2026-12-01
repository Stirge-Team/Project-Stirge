using UnityEngine;

namespace Stirge.Combat.Hitboxes
{
    public class HurtboxGroup : Hurtbox
    {
        [SerializeField] private HurtboxCollider[] m_hurtboxes;

        public override void Init(SerializedHurtboxData hurtboxData, HurtboxGroup group = null)
        {
            if (m_owner == null)
            {
                Debug.LogError($"Please provide a reference to the owner of this {nameof(HurtboxGroup)}!", this);
                enabled = false;
                return;
            }

            // the group param here is the group that *this* HurtboxGroup is part of (group-ception)
            // whereas the hurtboxes in *this* HurtboxGroup need the reference to *this*
            m_group = group;
            foreach (HurtboxCollider hurtbox in m_hurtboxes)
            {
                hurtbox.SetOwner(m_owner);
                hurtbox.Init(hurtboxData, this);
            }
        }

        protected override void Enable()
        {
            foreach (HurtboxCollider hurtbox in m_hurtboxes)
            {
                hurtbox.isActive = true;
            }
        }

        protected override void Disable()
        {
            foreach (HurtboxCollider hurtbox in m_hurtboxes)
            {
                hurtbox.isActive = false;
            }
        }

        public override void Hit(HitData data)
        {
            foreach (HurtboxCollider hurtbox in m_hurtboxes)
            {
                hurtbox.Hit(data);
            }
        }

        public override void OnGroupHit(HitData data, HurtboxCollider hit)
        {
            foreach (HurtboxCollider hurtbox in m_hurtboxes)
            {
                if (hurtbox != hit)
                    hurtbox.OnGroupHit(data, hit);
            }
        }

#if UNITY_EDITOR
        public override void OnDrawGizmosSelected()
        {
            foreach (HurtboxCollider hurtbox in m_hurtboxes)
            {
                hurtbox.OnDrawGizmosSelected();
            }
        }
#endif
    }
}
