using UnityEngine;
using System;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using Stirge.Combat;

namespace Stirge.AttackTimeline.IFrameTrack
{
#if UNITY_EDITOR
    using System.ComponentModel;

    [DisplayName("IFrame Clip")]
#endif
    [Serializable]
    public class IFramePlayableAsset : PlayableAsset, ITimelineClipAsset
    {
        [SerializeField] private EntityHealth.InvincibilityType m_invincibilityType;

        public ClipCaps clipCaps => ClipCaps.None;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            return IFrameBehaviour.Create(graph, m_invincibilityType);
        }
    }
}
