using System.Collections.Generic;
using UnityEngine;

namespace Stirge.Combat.Hitboxes
{
    using Sound;
    using UtilityAI;

    [RequireComponent(typeof(Collider))]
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
                OnHit(target);
            }
        }

        private void Start()
        {
            // keep this check in Start as this may be part of a HitboxGroup,
            // which assigns its owner to all of its HitboxColliders in Awake, which will happen before this check
            if (m_owner == null)
            {
                Debug.LogError($"{nameof(HitboxCollider)} '{name}' has a null reference for property '{nameof(m_owner)}'. Please assign it!", this);
                enabled = false;
                return;
            }
            m_lastPos = transform.position;
        }

        private void Update()
        {
            m_velocity = transform.position - m_lastPos;

            m_lastPos = transform.position;
        }

        public override void InitHitbox(SerializedHitboxData hitboxData)
        {
            m_data = hitboxData;
        }
        protected override void EnableHitbox()
        {
            gameObject.SetActive(true);

            //reset collided objects
            m_savedColliders.Clear();
            m_appliedStatuses.Clear();

            //reset vectors
            m_lastPos = transform.position;
            m_velocity = Vector3.zero;
        }
        protected override void DisableHitbox()
        {
            gameObject.SetActive(false);
        }

        private void OnHit(HurtboxCollider target)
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
            HitData hitData = new HitData(m_owner, m_data.Damage, target.transform.position, m_velocity, statusesToInflict?.ToArray());
            target.Hit(hitData);
        }

        public void SetOwner(CombatEntity owner)
        {
            m_owner = owner;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (enabled && TryGetComponent(out Collider col))
            {
                Gizmos.matrix = transform.localToWorldMatrix;

                Gizmos.color = Color.red;
                if (m_velocity != Vector3.zero)
                {
                    Gizmos.DrawLine(Vector3.zero, m_velocity);
                    Gizmos.DrawSphere(m_velocity, .05f);
                }

                Gizmos.color = Color.paleGreen;
                if (col is SphereCollider sphere)
                {
                    Gizmos.DrawWireSphere(sphere.center, sphere.radius);
                }
                else if (col is BoxCollider box)
                {
                    Gizmos.DrawWireCube(box.center, box.size);
                }
                else if (col is CapsuleCollider capsule)
                {
                    Vector3 pos = capsule.center;
                    Vector3 up = pos + new Vector3(0f, capsule.height / 2f - capsule.radius);
                    Vector3 down = pos + new Vector3(0f, -capsule.height / 2f + capsule.radius);
                    float radius = capsule.radius;

                    Gizmos.DrawWireSphere(up, radius);
                    Gizmos.DrawLine(up + Vector3.right * radius, down + Vector3.right * radius);
                    Gizmos.DrawLine(up - Vector3.right * radius, down - Vector3.right * radius);
                    Gizmos.DrawLine(up + Vector3.forward * radius, down + Vector3.forward * radius);
                    Gizmos.DrawLine(up - Vector3.forward * radius, down - Vector3.forward * radius);
                    Gizmos.DrawWireSphere(down, radius);
                }
            }
        }

       
#endif
    }
}

