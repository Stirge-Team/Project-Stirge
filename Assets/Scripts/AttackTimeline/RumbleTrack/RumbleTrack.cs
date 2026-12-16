using UnityEngine;
using UnityEngine.Timeline;

namespace Stirge.AttackTimeline.RumbleTrack
{
    using Rumble;

    [TrackClipType(typeof(RumbleClip))]
    [TrackBindingType(typeof(RumbleController))]
    [TrackColor(14 / 255f, 122 / 255f, 13 / 255f)]
    public class RumbleTrack : TrackAsset
    {
        protected override void OnCreateClip(TimelineClip clip)
        {
            //clip.displayName = "Hitbox";
            clip.duration = 0.5d;
            base.OnCreateClip(clip);
        }
    }
}
