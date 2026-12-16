using UnityEngine;

namespace Stirge.Rumble
{
    [CreateAssetMenu(fileName = "New Rumble Preset", menuName = "Stirge/Rumble Preset")]
    public class RumblePreset : ScriptableObject
    {
        [SerializeField] private AnimationCurve m_lowFrequencyCurve;
        [SerializeField] private bool m_enableLowCurve = true;
        [SerializeField] private AnimationCurve m_highFrequencyCurve;
        [SerializeField] private bool m_enableHighCurve = true;
        [SerializeField, Min(0f)] private float m_duration;

        public float Duration => m_duration;
        
        public float GetLowFrequency(float t)
        {
            return m_enableLowCurve ? m_lowFrequencyCurve.Evaluate(t) : -1f;
        }
        public float GetHighFrequency(float t)
        {
            return m_enableHighCurve ? m_highFrequencyCurve.Evaluate(t) : -1f;
        }

        public void SetDuration(float newDuration)
        {
            m_duration = newDuration;
        }
    }
}
