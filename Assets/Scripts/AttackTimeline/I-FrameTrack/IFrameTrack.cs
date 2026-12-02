using System;
using Stirge.Combat;
using UnityEngine.Timeline;

namespace Stirge.AttackTimeline.IFrameTrack
{
    [Serializable]
    [TrackClipType(typeof(IFramePlayableAsset))]
    [TrackBindingType(typeof(EntityHealth))]
    public class IFrameTrack : TrackAsset
    {
        protected override void OnCreateClip(TimelineClip clip)
        {
            clip.duration = 1d;
        } 
    }
}
