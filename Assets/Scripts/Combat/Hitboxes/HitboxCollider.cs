using System.Collections.Generic;
using UnityEngine;

namespace Stirge.Combat.Hitboxes
{
    using Sound;
    using Stirge.Tools;
    using UtilityAI;

    //[RequireComponent(typeof(Collider))]
    public class HitboxCollider : Hitbox
    {
        private Vector3 m_lastPos;
        private Vector3 m_velocity;

        private readonly List<Collider> m_savedColliders = new();
        private readonly Dictionary<Hurtbox, List<int>> m_appliedStatuses = new();

        private void OnTriggerStay(Collider other)
        {
            //if the checked object's layer is NOT in the layer mask, do nothing
            if (!(((1 << other.gameObject.layer) & m_data.CollisionMask) != 0))
                return;

            //prevent repeat collisions
            if (m_savedColliders.Contains(other))
                return;

            // do OnHit Shtuff
            if (other.TryGetComponent(out HurtboxCollider target))
            {
                //add collider to list of collided objects
                m_savedColliders.Add(other);
                Hit(target);
            }
        }

        private void Start()
        {
            // keep this check in Start as this may be part of a HitboxGroup,
            // which assigns its owner to all of its HitboxColliders in Awake, which will happen before this check
            
            m_lastPos = transform.position;
        }

        private void Update()
        {
            m_velocity = transform.position - m_lastPos;

            m_lastPos = transform.position;
        }

        public override void SetData(SerializedHitboxData hitboxData)
        {
            if (m_owner == null)
            {
                Debug.LogError($"Please provide a reference to the owner of this {nameof(HitboxCollider)}!", this);
                enabled = false;
                return;
            }

            m_data = hitboxData;
        }
        protected override void Enable()
        {
            gameObject.SetActive(true);

            //reset collided objects
            m_savedColliders.Clear();
            m_appliedStatuses.Clear();

            //reset vectors
            m_lastPos = transform.position;
            m_velocity = Vector3.zero;
        }
        protected override void Disable()
        {
            gameObject.SetActive(false);
        }

        protected override void Hit(HurtboxCollider target)
        {
            List<Status> statusesToInflict = null;
            int statusCount = m_data.StatusInflictDatas.Length;
            if (statusCount > 0)
            {
                statusesToInflict = new();
                for (int i = 0; i < statusCount; i++)
                {
                    // if the Status at this index has already been inflicted on this Hittable and should only be inflicted once, skip
                    // We use the index of the StatusInflictData from the HitboxData because multiple of those Statuses may inflict the same Status but in different ways
                    if (m_appliedStatuses.ContainsKey(target) && m_appliedStatuses[target].Contains(i))
                        continue;

                    // if the Status at this index should only be inflicted once, add its index to the tracking list
                    StatusInflictData inflictData = m_data.StatusInflictDatas[i];
                    if (inflictData.InflictOnlyOnce)
                    {
                        // create Dictionary entry for this Hittable if it doesn't exist
                        m_appliedStatuses.TryAdd(target, new());
                        m_appliedStatuses[target].Add(i);
                    }

                    // create the status and set it up with the Inflict Data
                    Status toInflict = m_owner.CreateRuntimeStatusFromCurrentActionAtIndex(inflictData.StatusActionIndex);
                    toInflict.Setup(inflictData);
                    statusesToInflict.Add(toInflict);
                }
            }

            // camera shake, hitstop, and sfx
            if (m_data.CameraShakePreset != null) m_data.CameraShakePreset.TriggerScreenShake();
            if (m_data.HitstopPreset != null) m_data.HitstopPreset.TriggerHitstop();
            if (m_data.HitSound != null) SoundManager.Instance.PlaySoundClipAtPosition(m_data.HitSound, m_owner.transform.position);

            // do the onhit
            //hitTarget.Hit(m_owner, m_data, hitTarget.transform.position, m_velocity, statusesToInflict.ToArray());
            HitData hitData = new(m_owner, m_data.Damage, target.transform.position, m_velocity, statusesToInflict?.ToArray());
            target.Hit(hitData);
            InvokeOnHitEvent(hitData);
        }

        public override void OnGroupHit(HitData data, HitboxCollider hit)
        {
            
        }

        public override void SetOwner(CombatEntity owner)
        {
            m_owner = owner;
        }

        public override void SetGroup(HitboxGroup group)
        {
            m_group = group;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (TryGetComponent(out Collider collider))
            {
                if (!collider.isTrigger)
                    collider.isTrigger = true;
            }
            else
            {
                gameObject.AddComponent<CapsuleCollider>();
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
        }

        public override void OnDrawGizmosSelected()
        {
            // TODO: Draw ALL Colliders on this GameObject
            if (enabled && TryGetComponent(out Collider col))
            {
                Gizmos.color = Color.paleGreen;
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
#endif
    }
}

