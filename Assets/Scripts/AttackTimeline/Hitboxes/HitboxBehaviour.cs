using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Stirge.AttackTimeline.HitboxTrack
{
    using Combat.Hitboxes;

    [Serializable]
    public class HitboxBehaviour : PlayableBehaviour
    {
        [Tooltip("Should the existing HitboxData on the HitboxCollider be overriden with this one?")]
        [SerializeField] private bool m_overrideData = true;
        [SerializeField] private SerializedHitboxData m_hitboxData;

        private Hitbox m_boundHitbox;
        private bool m_initialised = false;

        public override void OnPlayableCreate(Playable playable)
        {
            m_initialised = false;
        }

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            if (!m_overrideData || m_initialised)
                return;

            if (m_boundHitbox == null)
            {
                m_boundHitbox = playerData as Hitbox;
                m_initialised = true;
            }

            if (m_boundHitbox == null)
                return;

#if UNITY_EDITOR
            if (Application.isPlaying)
#endif
            // Enable Hitbox using found Data
                m_boundHitbox.SetData(m_hitboxData);
            m_initialised = true;
        }

        /// <summary>
        /// necessary?
        /// </summary>
        public void SetBoundHitbox(Hitbox hitbox)
        {
            m_boundHitbox = hitbox;
        }
    }
}
