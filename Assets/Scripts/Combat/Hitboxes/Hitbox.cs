using System.Collections.Generic;
using UnityEngine;

namespace Stirge.Combat.Hitboxes
{
    public abstract class Hitbox : MonoBehaviour
    {
        [SerializeField] protected CombatEntity m_owner;
        [SerializeField] protected SerializedHitboxData m_data;
        private bool m_isActive = false;

        private readonly List<Hurtbox> m_savedHurtboxes = new();
        public virtual List<Hurtbox> SavedHurtboxes => m_savedHurtboxes;

        public CombatEntity Owner => m_owner;
        public SerializedHitboxData Data => m_data;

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
        /// Add to this event to perform logic when this Hitbox hits a Hurtbox.
        /// </summary>
        protected event OnHitEvent m_onHit;
        public virtual event OnHitEvent OnHit
        {
            add { m_onHit += value; }
            remove { m_onHit -= value; }
        }

        /// <summary>
        /// Set the data of this Hitbox.
        /// </summary>
        /// <param name="hitboxData"></param>
        public abstract void SetData(SerializedHitboxData hitboxData);
        /// <summary>
        /// Implement to perform logic when a Hitbox in the same HitboxGroup as this performs a Hit.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="hit">The HitboxCollider that performed the Hit.</param>
        public abstract void OnGroupHit(HitData data, HitboxCollider hit);
        protected abstract void Enable();
        protected abstract void Disable();
        public virtual void InvokeOnHitEvent(HitData data)
        {
            m_onHit?.Invoke(data);
        }

        // call this if you want to allow the same attack to hit the same Hurtboxes again
        public void ClearSavedHurtboxes()
        {
            m_savedHurtboxes.Clear();
        }


#if UNITY_EDITOR
        public abstract void SetProperties(CombatEntity owner, HitboxGroup group);
        protected void OnDrawGizmosSelected()
        {
            if (UnityEditor.Selection.activeGameObject == gameObject)
            {
                DrawGizmos();
            }
        }

        public abstract void DrawGizmos();
#endif
    }
}
