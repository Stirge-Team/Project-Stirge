using UnityEngine;
using Stirge.Tools;

namespace Stirge.Combat.Hitboxes
{
    [RequireComponent(typeof(Rigidbody), typeof(Collider))]
    public class HurtboxCollider : Hurtbox
    {
        private HurtboxGroup m_group;

        public HurtboxGroup Group => m_group;

        public override event OnHitEvent OnHit
        {
            add
            {
                if (m_group == null)
                    m_onHit += value;
                else
                    m_group.OnHit += value;
            }
            remove
            {
                if (m_group == null)
                    m_onHit += value;
                else
                    m_group.OnHit += value;
            }
        }

        public override void SetData(SerializedHurtboxData hurtboxData)
        {
            m_data = hurtboxData;
        }

        public virtual void Hit(HitData data)
        {
            if (Owner == null)
            {
                Debug.LogError($"Please provide a reference to the owner of this {nameof(HurtboxCollider)}!", this);
                enabled = false;
                return;
            }

            Owner.OnHit(data);
            if (m_group != null) // ??
                m_group.OnGroupHit(data, this);

            InvokeOnHitEvent(data);
        }

        public override void OnGroupHit(HitData data, HurtboxCollider hit)
        {

        }

        protected override void Disable()
        {
            gameObject.SetActive(false);
        }

        protected override void Enable()
        {
            gameObject.SetActive(true);
        }

        public override void InvokeOnHitEvent(HitData data)
        {
            if (m_group == null)
                base.InvokeOnHitEvent(data);
            else
                m_group.InvokeOnHitEvent(data);
        }

#if UNITY_EDITOR
        public override void SetProperties(CombatEntity owner, HurtboxGroup group)
        {
            m_owner = owner;
            m_group = group;
        }

        private void OnValidate()
        {
            if (TryGetComponent(out Rigidbody rb))
            {
                if (!rb.isKinematic)
                    rb.isKinematic = true;
                if (rb.useGravity)
                    rb.useGravity = false;
            }

            Collider[] cols = GetComponents<Collider>();
            if (cols != null && cols.Length > 0)
            {
                foreach (Collider col in cols)
                {
                    if (!col.isTrigger)
                        col.isTrigger = true;
                }
            }
        }

        public override void DrawGizmos()
        {
            if (enabled)
            {
                Collider[] cols = GetComponents<Collider>();
                foreach (Collider col in cols)
                {
                    if (col is CapsuleCollider capsule)
                    {
                        StirgeGizmos.DrawWireCapsule(capsule, transform.localToWorldMatrix, Color.cornflowerBlue, 10f);
                    }
                    else if (col is SphereCollider sphere)
                    {
                        StirgeGizmos.DrawWireSphere(sphere, transform.localToWorldMatrix, Color.cornflowerBlue, 10f);
                    }
                    else if (col is BoxCollider box)
                    {
                        StirgeGizmos.DrawWireBox(box.center, box.size, transform.localToWorldMatrix, Color.cornflowerBlue, 10f);
                    }
                }
            }
        }
#endif
    }
}
