using UnityEngine;

namespace Stirge.Combat.Hitboxes
{
    public abstract class Hurtbox : MonoBehaviour
    {
        /// <summary>
        /// Add to this Event to perform logic when this <see cref="Hittable"/> is hit.<br/>
        /// </summary>
        public event System.Action<HitData> OnHit;

        [SerializeField] protected CombatEntity m_owner;

        protected SerializedHurtboxData m_data;
        protected HurtboxGroup m_group;

        private bool m_isActive = false;
        public bool isActive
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

        public CombatEntity Owner => m_owner;

        public abstract void Init(SerializedHurtboxData hurtboxData, HurtboxGroup group);
        /// <summary>
        /// Call to "Hit" this HurtboxCollider.
        /// </summary>
        /// <param name="data"></param>
        public abstract void Hit(HitData data);
        /// <summary>
        /// Message called when a HurtboxCollider that is within the same HurtboxGroup as this HurtboxCollider is Hit.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="hit"></param>
        public abstract void OnGroupHit(HitData data, HurtboxCollider hit);
        protected abstract void Enable();
        protected abstract void Disable();

        protected void InvokeOnHitEvent(HitData data)
        {
            OnHit?.Invoke(data);
        }
        public void SetOwner(CombatEntity owner)
        {
            m_owner = owner;
        }

#if UNITY_EDITOR
        public abstract void OnDrawGizmosSelected();
#endif
    }
}
