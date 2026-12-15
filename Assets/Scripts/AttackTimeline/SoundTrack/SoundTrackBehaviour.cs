using System;
using UnityEngine;

namespace Stirge.AttackTimeline.SoundTrack
{
    using Sound;
    using UnityEngine.Playables;

    [Serializable]
    public class SoundTrackBehaviour : PlayableBehaviour
    {
        [SerializeField] private SoundClip m_clip;
        private bool m_played = false;
        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
	    if(m_played)
                return;

	    if(m_clip == null)
	    {
		Debug.LogError($"[{this}] There is no attached clip to this track so there is nothing to play! Please attach one in the timeline window!");
	    }

	    if(playerData == null)
	    {
		Debug.LogWarning($"[{this}] There is no proper player attached to play the sound from! Defaulting to the camera.");
	    }            

            SoundManager.Instance.PlaySoundClipAtPosition(m_clip, playerData != null ? (playerData as Transform).position : UnityEngine.Camera.main.transform.position);
            m_played = true;
        }
    }
}
