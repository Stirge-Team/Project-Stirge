using System;
using UnityEngine;
using UnityEngine.Timeline;

namespace Stirge.AttackTimeline.MoveTrack
{
    using Combat;

    [Serializable]
    [TrackClipType(typeof(MovePlayableAsset))]
    [TrackBindingType(typeof(CombatEntityMotor))]
    [TrackColor(1, 1, 0)]
    public class MoveTrack : TrackAsset
    {
        protected override void OnCreateClip(TimelineClip clip)
        {
            clip.duration = 1.5d;
        }
    }
}
