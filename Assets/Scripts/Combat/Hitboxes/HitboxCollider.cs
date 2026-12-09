using System.Collections.Generic;
using UnityEngine;

namespace Stirge.Combat.Hitboxes
{
    using Sound;
    using Stirge.Tools;
    using UtilityAI;

    [RequireComponent(typeof(Collider))]
    public class HitboxCollider : Hitbox
    {
        private HitboxGroup m_group;

        private Vector3 m_lastPos;
        private Vector3 m_velocity;

        public HitboxGroup Group => m_group;
        public override List<Hurtbox> SavedHurtboxes => m_group == null ? base.SavedHurtboxes : m_group.SavedHurtboxes;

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
                    m_onHit -= value;
                else
                    m_group.OnHit -= value;
            }
        }

        private void OnTriggerStay(Collider other)
        {
            //if the checked object's layer is NOT in the layer mask, do nothing
            if (!(((1 << other.gameObject.layer) & m_data.CollisionMask) != 0))
                return;

            // do OnHit Shtuff
            if (other.TryGetComponent(out HurtboxCollider hit))
            {
                // Hurtboxes in the same group count as the same Hurtbox
                // check if already hit by this attack
                Hurtbox target = hit.Group == null ? hit : hit.Group;

                if (SavedHurtboxes.Contains(target))
                    return;

                // add Hurtbox to saved list
                SavedHurtboxes.Add(target);
                Hit(hit);
            }
        }

        private void Start()
        {
            m_lastPos = transform.position;
        }

        private void FixedUpdate()
        {
            m_velocity = transform.position - m_lastPos;

            m_lastPos = transform.position;
        }

        public override void SetData(SerializedHitboxData hitboxData)
        {
            m_data = hitboxData;
        }

        public void Hit(HurtboxCollider hit)
        {
            if (m_owner == null)
            {
                Debug.LogError($"Please provide a reference to the owner of this {nameof(HitboxCollider)}!", this);
                enabled = false;
                return;
            }

            CombatEntity targetOwner = hit.Owner;

            // Create Statuses to apply
            Status[] statusesToInflict;
            int statusCount = m_data.StatusInflictDatas.Length;
            if (statusCount > 0)
            {
                List<Status> statuses = new();
                for (int i = 0; i < statusCount; i++)
                {
                    StatusInflictData inflictData = m_data.StatusInflictDatas[i];

                    // create the status and set it up with the Inflict Data
                    Status toInflict = m_owner.CreateRuntimeStatusFromCurrentActionAtIndex(inflictData.StatusActionIndex);
                    toInflict.Setup(inflictData);
                    statuses.Add(toInflict);
                }
                statusesToInflict = statuses.ToArray();
            }
            else
            {
                statusesToInflict = null;
            }

            // camera shake, hitstop, and sfx
            if (m_data.CameraShakePreset != null) m_data.CameraShakePreset.TriggerScreenShake();
            if (m_data.HitstopPreset != null) m_data.HitstopPreset.TriggerHitstop();
            if (m_data.HitSound != null) SoundManager.Instance.PlaySoundClipAtPosition(m_data.HitSound, m_owner.transform.position);

            // do the onhit
            //hitTarget.Hit(m_owner, m_data, hitTarget.transform.position, m_velocity, statusesToInflict.ToArray());
            HitData hitData = new(m_owner, targetOwner, m_data.Damage, transform.position, m_velocity, statusesToInflict);
            hit.Hit(hitData);
            if (m_group != null)
                m_group.OnGroupHit(hitData, this);
            InvokeOnHitEvent(hitData);
        }

        public override void OnGroupHit(HitData data, HitboxCollider hit)
        {
            // do stuff here
        }

        protected override void Enable()
        {
            gameObject.SetActive(true);

            //reset collided objects
            if (m_group == null)
                SavedHurtboxes.Clear();

            //reset vectors
            m_lastPos = transform.position;
            m_velocity = Vector3.zero;
        }
        protected override void Disable()
        {
            gameObject.SetActive(false);
        }

        public override void InvokeOnHitEvent(HitData data)
        {
            if (m_group == null)
                base.InvokeOnHitEvent(data);
            else
                m_group.InvokeOnHitEvent(data);
        }

#if UNITY_EDITOR
        public override void SetProperties(CombatEntity owner, HitboxGroup group)
        {
            m_owner = owner;
            m_group = group;
        }

        private void OnValidate()
        {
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

        private void OnDrawGizmos()
        {
            if (Application.isPlaying)
            {
                // draw velocity vector
                Gizmos.color = Color.red;
                if (m_velocity != Vector3.zero)
                {
                    Vector3 p1 = Owner.Motor.GetPosition();
                    Vector3 p2 = p1 + m_velocity;
                    Gizmos.DrawLine(p1, p2);
                    UnityEditor.Handles.SphereHandleCap(0, p2, Quaternion.LookRotation(m_velocity), 3f, EventType.Repaint);
                    //Gizmos.DrawSphere(p2, .05f);
                }
            }
            
            if (gameObject.activeSelf)
            {
                DrawGizmos();
            }
        }

        public override void DrawGizmos()
        {
            if (enabled)
            {
                Collider[] cols = GetComponents<Collider>();
                foreach (Collider col in cols)
                {
                    if (col is SphereCollider sphere)
                    {
                        StirgeGizmos.DrawWireSphere(sphere, transform.localToWorldMatrix, Color.orangeRed, 10f);
                    }
                    else if (col is BoxCollider box)
                    {
                        StirgeGizmos.DrawWireBox(box, transform.localToWorldMatrix, Color.orangeRed, 10f);
                    }
                    else if (col is CapsuleCollider capsule)
                    {
                        StirgeGizmos.DrawWireCapsule(capsule, transform.localToWorldMatrix, Color.orangeRed, 10f);
                    }
                }
            }
        }
#endif
    }
}
