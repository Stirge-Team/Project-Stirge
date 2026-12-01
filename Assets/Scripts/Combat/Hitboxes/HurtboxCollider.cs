using UnityEngine;
using Stirge.Tools;


#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Stirge.Combat.Hitboxes
{
    [RequireComponent(typeof(Rigidbody), typeof(Collider))]
    public class HurtboxCollider : Hurtbox
    {
        /// <summary>
        /// Called when a <see cref="Hittable"/> object is hit by a <see cref="HitboxCollider"/>.
        /// </summary>
        public override void Hit(HitData data)
        {
            Owner.OnHit(data);
            InvokeOnHitEvent(data);

            if (m_group != null)
            {
                m_group.OnGroupHit(data, this);
            }
        }

        public override void OnGroupHit(HitData data, HurtboxCollider hit)
        {

        }

        public override void Init(SerializedHurtboxData hurtboxData, HurtboxGroup group = null)
        {
            m_data = hurtboxData;
            m_group = group;
        }

        protected override void Disable()
        {
            throw new System.NotImplementedException();
        }

        protected override void Enable()
        {
            throw new System.NotImplementedException();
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

            if (TryGetComponent(out Collider col))
            {
                if (!col.isTrigger)
                    col.isTrigger = true;
            }
        }

#if UNITY_EDITOR
        public override void OnDrawGizmosSelected()
        {
            // TODO: Draw EVERY Collider, not just the first one found
            if (enabled && TryGetComponent(out Collider col))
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
#endif
    }
}
