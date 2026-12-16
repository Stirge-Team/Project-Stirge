using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Stirge.Rumble
{
    public class PlayerRumbleController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerInput m_input;

        [Header("Fields")]
        [SerializeField] private string m_gamepadControlScheme;
        [Tooltip("How often in seconds this Component will check if the current Control Scheme has changed.\n" +
            "Lower values will cause more frequent checks and thus be more accurate but will be more expensive.")]
        [SerializeField, Min(0.01f)] private float m_gamepadDetectionDelay = 0.5f;

        private bool m_hasGamepad;
        private string m_currentControlScheme;
        private Coroutine m_gamepadDetection;

        [Header("Motor Debug")]
        [Tooltip("Enable to use the below sliders to test your Gamepad's rumble motors at different frequencies.")]
        [SerializeField] private bool m_isDebug = false;
        [SerializeField, Range(0f, 1f)] private float m_debugMotorLowFrequencySpeed;
        [SerializeField, Range(0f, 1f)] private float m_debugMotorHighFrequencySpeed;
        // 0.005000000121072f is the absolute lowest you can go before the motor stops working

        private Gamepad m_gamepad;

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
            if (m_isDebug)
            {
                //m_currentControlScheme = m_input.currentControlScheme;
                SetRumble(m_debugMotorLowFrequencySpeed, m_debugMotorHighFrequencySpeed);
            }
        }

        private void OnEnable()
        {
            // begin checking for gamepad changes
            m_gamepadDetection = StartCoroutine(DetectControlSchemeChangeContinuous());
            PlayRumble();
        }
        private void OnDisable()
        {
            // stop checking for gamepad changes
            StopCoroutine(m_gamepadDetection);
            PauseRumble();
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
            }
        }
        #endregion Gamepad Detection

        #region Rumble Controls
        /// <summary>
        /// Set the low and high frequency motor speeds of the Gamepad's rumble motors.<br/>
        /// The low and high frequencies must range between 0 and 1.
        /// </summary>
        /// <param name="low">0-1 range low frequency motor speed.</param>
        /// <param name="high">0-1 range high frequency motor speed.</param>
        public void SetRumble(float low, float high)
        {
            if (m_hasGamepad)
                m_gamepad.SetMotorSpeeds(low, high);
        }
        /// <summary>
        /// Pause the Gamepad's rumble motors. Can be resumed with <see cref="PlayerRumbleController.PlayRumble"/>.
        /// </summary>
        public void PauseRumble()
        {
            if (m_hasGamepad)
                m_gamepad.PauseHaptics();
        }
        /// <summary>
        /// Call to continue the Gamepad's rumble motors after pausing with <see cref="PauseRumble"/>.
        /// </summary>
        public void PlayRumble()
        {
            if (m_hasGamepad)
                m_gamepad.ResumeHaptics();
        }
        /// <summary>
        /// Stops the Gamepad's rumble motors with no way to resume.<br/>
        /// You'll need to call <see cref="SetRumble(float, float)"/> again.
        /// </summary>
        public void StopRumble()
        {
            if (m_hasGamepad)
                m_gamepad.ResetHaptics();
        }
        #endregion
    }
}
