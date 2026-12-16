using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Stirge.Rumble
{
    public class RumbleController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerInput m_input;

        [Header("Gamepad")]
        [SerializeField] private string m_gamepadControlScheme = "Gamepad";
        [Tooltip("How often in seconds this Component will check if the current Control Scheme has changed.\n" +
            "Lower values will cause more frequent checks and thus be more accurate but will be more expensive.")]
        [SerializeField, Min(0.01f)] private float m_gamepadDetectionDelay = 0.5f;

        private Gamepad m_gamepad;
        private bool m_hasGamepad;
        private string m_currentControlScheme;
        private Coroutine m_gamepadDetection;

        // motor control
        private RumblePreset m_currentRumble;
        private float m_rumbleCountdown;
        private float m_lowFrequencyMotorSpeed;
        private float m_highFrequencyMotorSpeed;

        [Header("Motor Debug")]
        [Tooltip("Enable to use the below sliders to test your Gamepad's rumble motors at different frequencies.")]
        [SerializeField] private bool m_isDebug = false;
        [SerializeField, Range(-0.1f, 1f)] private float m_debugMotorLowFrequencySpeed;
        [SerializeField, Range(-0.1f, 1f)] private float m_debugMotorHighFrequencySpeed;
        // 0.005000000121072f is the absolute lowest you can go before the motor stops working

        public bool IsRumbling => m_rumbleCountdown > 0f;

        #region Unity Events
        private void Start()
        {
            if (string.IsNullOrEmpty(m_gamepadControlScheme))
            {
                Debug.LogError("Please provide the string name of the Gamepad control scheme to allow rumble.", this);
                enabled = false;
                return;
            }

            // if starting in Gamepad scheme, then get the gamepad reference
            if (m_input.currentControlScheme == m_gamepadControlScheme)
            {
                m_hasGamepad = true;
                m_gamepad = Gamepad.current;
            }
        }

        private void Update()
        {
            // if rumbling
            if (IsRumbling)
            {
                // update countdown
                m_rumbleCountdown -= Time.deltaTime;

                // if no longer rumbling
                if (!IsRumbling)
                {
                    // reset motor speeds
                    SetMotorSpeeds();
                }
                else
                {
                    // update motor speeds
                    float t =  (m_currentRumble.Duration - m_rumbleCountdown) / m_currentRumble.Duration;
                    SetMotorSpeeds(m_currentRumble.GetLowFrequency(t), m_currentRumble.GetHighFrequency(t));
                }
            }
            
            // debug overrides
            if (m_isDebug)
            {
                //m_currentControlScheme = m_input.currentControlScheme;
                SetMotorSpeeds(m_debugMotorLowFrequencySpeed, m_debugMotorHighFrequencySpeed);
            }
        }

        private void OnEnable()
        {
            // begin checking for gamepad changes
            m_gamepadDetection = StartCoroutine(DetectControlSchemeChangeContinuous());

            // if has gamepad, restart motor
            if (m_hasGamepad)
            {
                m_gamepad.SetMotorSpeeds(m_lowFrequencyMotorSpeed, m_highFrequencyMotorSpeed);
            }
        }
        private void OnDisable()
        {
            // stop checking for gamepad changes
            StopCoroutine(m_gamepadDetection);
            StopRumble();
        }
        #endregion Unity Events

        #region Gamepad Detection
        private IEnumerator DetectControlSchemeChangeContinuous()
        {
            while (true)
            {
                yield return new WaitForSecondsRealtime(m_gamepadDetectionDelay);

                string newScheme = m_input.currentControlScheme;

                // if scheme is different
                if (newScheme != m_currentControlScheme)
                {
                    if (m_isDebug)
                        Debug.Log($"Control Scheme changed to '{newScheme}'!", this);

                    // if new scheme is Gamepad
                    if (newScheme == m_gamepadControlScheme)
                    {
                        // assign new gamepad if null
                        // unless device is removed, m_gamepad will not be null (disconnecting a device does not remove it)
                        m_gamepad ??= Gamepad.current;
                        m_hasGamepad = true;

                        // set speeds if enabled
                        if (enabled)
                            m_gamepad.SetMotorSpeeds(m_lowFrequencyMotorSpeed, m_highFrequencyMotorSpeed);
                    }
                    // if new scheme is not Gamepad
                    else
                    {
                        StopRumble();
                        m_hasGamepad = false;
                    }
                }

                // update tracked scheme
                m_currentControlScheme = newScheme;

                // ensure does not get stuck in while loop
                yield return null;
            }
        }
        #endregion Gamepad Detection

        #region Rumble Controls
        public void PlayRumble(RumblePreset preset)
        {
            if (preset == null)
            {
                if (m_isDebug)
                    Debug.LogError($"Provided {nameof(RumblePreset)} parameter '{nameof(preset)}' is null.", this);
                return;
            }

            m_currentRumble = preset;
            m_rumbleCountdown = preset.Duration;
        }
        
        /// <summary>
        /// Set the low and high frequency motor speeds of the Gamepad's rumble motors.<br/>
        /// The low and high frequencies must range between 0 and 1.<br/>
        /// Param values below 0 are ignored, meaning the motor maintains its current motor speed.
        /// </summary>
        /// <param name="low">0-1 range low frequency motor speed.</param>
        /// <param name="high">0-1 range high frequency motor speed.</param>
        public void SetMotorSpeeds(float low = 0, float high = 0)
        {
            // incoming values below 0 are ignored
            // still set values if no gamepad detected
            if (low >= 0)
                m_lowFrequencyMotorSpeed = low;
            if (high >= 0)
                m_highFrequencyMotorSpeed = high;

            // only try to set speeds if gamepad detected
            if (m_hasGamepad)
            {
                m_gamepad.SetMotorSpeeds(m_lowFrequencyMotorSpeed, m_highFrequencyMotorSpeed);
            }
        }

        /// <summary>
        /// Stops the Gamepad's rumble motors with no way to resume.<br/>
        /// You'll need to call <see cref="SetMotorSpeeds(float, float)"/> again.
        /// </summary>
        public void StopRumble()
        {
            m_lowFrequencyMotorSpeed = 0f;
            m_highFrequencyMotorSpeed = 0f;

            m_rumbleCountdown = 0f;

            if (m_hasGamepad)
            {
                m_gamepad.ResetHaptics();
            }
        }
        #endregion Rumble Controls
    }
}
