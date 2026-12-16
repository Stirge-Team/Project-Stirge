using UnityEngine;
using UnityEngine.Playables;

namespace Stirge.AttackTimeline.RumbleTrack
{
    using Rumble;

    [System.Serializable]
    public class RumbleBehaviour : PlayableBehaviour
    {
        [SerializeField] private RumblePreset m_preset;
        [SerializeField] private bool m_overrideDuration = true;

        private RumblePreset m_presetClone;
        private bool m_hasPlayed = false;

        public RumbleBehaviour() { }
        public RumbleBehaviour(RumblePreset preset)
        {
            m_preset = preset;
        }

        public static ScriptPlayable<RumbleBehaviour> Create(PlayableGraph graph, RumblePreset preset)
        {
            return ScriptPlayable<RumbleBehaviour>.Create(graph, new RumbleBehaviour(preset));
        }
        public static ScriptPlayable<RumbleBehaviour> Create(PlayableGraph graph, RumbleBehaviour template)
        {
            return ScriptPlayable<RumbleBehaviour>.Create(graph, template);
        }

        public override void OnPlayableCreate(Playable playable)
        {
            m_presetClone = Object.Instantiate(m_preset);
            m_hasPlayed = false;
        }

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            if (m_hasPlayed)
                return;
            
            if (playerData is RumbleController controller)
            {
                if (m_overrideDuration)
                    m_presetClone.SetDuration((float)playable.GetDuration());
                controller.PlayRumble(m_presetClone);
                m_hasPlayed = true;
            }
            else
            {
                Debug.LogError($"No '{nameof(RumbleController)}' component bound to this RumbleTrack.");
            }
        }
    }
}
