using System;
using Stirge.Combat;
using UnityEngine.Timeline;
using Stirge.Player;

namespace Stirge.AttackTimeline.InputLock
{
    [Serializable]
    [TrackClipType(typeof(InputLockPlayableAsset))]
    [TrackBindingType(typeof(CombatEntityMotor))]
    public class InputLockTrack : TrackAsset
    {
        protected override void OnCreateClip(TimelineClip clip)
        {
            clip.duration = 1d;
        } 
    }
}
