using UnityEngine;

namespace Stirge.Combat.Hitboxes
{
    public abstract class Hitbox : MonoBehaviour
    {
        [SerializeField] protected CombatEntity m_owner;
        protected SerializedHitboxData m_data;
        protected HitboxGroup m_group;
        private bool m_isActive = false;

        protected SerializedHitboxData data => m_data;
        protected HitboxGroup group => m_group;

        public CombatEntity Owner => m_owner;
        public bool IsActive
        {
            get => m_isActive;
            set
            {
                if (value != m_isActive)
                {
                    m_isActive = value;
                    if (value)
                        Enable();
                    else
                        Disable();
                }
            }
        }

        public event System.Action<HitData> OnHit;

        public void Init(SerializedHitboxData data, CombatEntity owner, HitboxGroup group)
        {
            SetOwner(owner);
            SetGroup(group);
            SetData(data);
        }
        protected abstract void Hit(HurtboxCollider target);
        public abstract void OnGroupHit(HitData data, HitboxCollider hit);
        protected abstract void Enable();
        protected abstract void Disable();
        public abstract void SetData(SerializedHitboxData hitboxData);
        public abstract void SetOwner(CombatEntity owner);
        public abstract void SetGroup(HitboxGroup group);

        protected void InvokeOnHitEvent(HitData data)
        {
            OnHit?.Invoke(data);
        }

#if UNITY_EDITOR
        public abstract void OnDrawGizmosSelected();
#endif
    }
}
