using UnityEngine;

namespace Stirge.Combat.Hitboxes
{
    public abstract class Hurtbox : MonoBehaviour
    {
        [SerializeField] protected CombatEntity m_owner;
        [SerializeField] protected SerializedHurtboxData m_data;
        private bool m_isActive = false;

        public CombatEntity Owner => m_owner;
        public SerializedHurtboxData Data => m_data;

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

        public delegate void OnHitEvent(HitData data);
        /// <summary>
        /// Add to this Event to perform logic when this is hit.<br/>
        /// </summary>
        protected event OnHitEvent m_onHit;
        public virtual event OnHitEvent OnHit
        {
            add { m_onHit += value; }
            remove { m_onHit -= value; }
        }

        public abstract void SetData(SerializedHurtboxData data);
        /// <summary>
        /// Implement to perform logic when a HurtboxCollider that is within the same HurtboxGroup as this is Hit.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="hit">The HurtboxCollider that was Hit.</param>
        public abstract void OnGroupHit(HitData data, HurtboxCollider hit);
        protected abstract void Enable();
        protected abstract void Disable();
        public virtual void InvokeOnHitEvent(HitData data)
        {
            m_onHit?.Invoke(data);
        }

#if UNITY_EDITOR
        public abstract void SetProperties(CombatEntity owner, HurtboxGroup group);
        protected void OnDrawGizmosSelected()
        {
            if (UnityEditor.Selection.activeGameObject == gameObject)
                DrawGizmos();
        }
        public abstract void DrawGizmos();
#endif
    }
}
