using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Stirge.AttackTimeline.RumbleTrack
{
    [DisplayName("Rumble Clip")]
    public class RumbleClip : PlayableAsset, ITimelineClipAsset
    {
        [SerializeField] private RumbleBehaviour m_template;

        public ClipCaps clipCaps => ClipCaps.Blending;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            return RumbleBehaviour.Create(graph, m_template);
        }
    }
}
