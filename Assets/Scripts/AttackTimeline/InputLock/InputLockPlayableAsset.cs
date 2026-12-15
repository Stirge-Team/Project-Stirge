using UnityEngine;
using System;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using Stirge.Combat;

namespace Stirge.AttackTimeline.InputLock
{
#if UNITY_EDITOR
    using System.ComponentModel;

    [DisplayName("InputLock Clip")]
#endif
    [Serializable]
    public class InputLockPlayableAsset : PlayableAsset, ITimelineClipAsset
    {
        [SerializeField] private bool m_lockRotation;
        [SerializeField] private bool m_lockMovement;

        public ClipCaps clipCaps => ClipCaps.None;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            return InputLockBehaviour.Create(graph, m_lockRotation, m_lockMovement);
        }
    }
}
