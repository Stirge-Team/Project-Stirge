using UnityEngine;

namespace Stirge.Player
{
    using Combat;
    using Input;
    using Stirge.Tools;
    using Stirge.UtilityAI;
    using UnityEngine.InputSystem;
    using UnityEngine.Playables;

    [RequireComponent(typeof(PlayerInputProcessing))]
    [RequireComponent(typeof(EntityHealth))]
    public class Player : CombatEntity
    {
        [Header("Player References")]
        [SerializeField] private PlayerInputProcessing m_input;
        private UnityEngine.Camera m_camera;

        [Header("Attack Snapping")]
        [SerializeField, Tooltip("The minimum angle (in degrees) to find a valid snapping target.")]
        private float m_snappingMaxAngle = 90;
        [SerializeField] private LayerMask m_attackSnappingMask;
        private Transform m_softlockTarget = null; //either move this to the camera or put the hard lock on here (along with some of the lock on code.)
        [SerializeField, Tooltip("How far until the soft lock target is cleared.")] private float m_softLockHoldRange = 2;
        [SerializeField] private bool m_debug;

        protected PlayerMotor PlayerMotor => (PlayerMotor)base.Motor;
        protected Vector2 m_inputDirection;
        public bool IsGettingMovementInput => m_inputDirection.sqrMagnitude > 0f;

        #region UnityEvents
        protected override void AwakeThis()
        {
            if (!PlayerMotor || !m_input || !Health)
            {
                Debug.LogError("Player is missing key components. Please ensure that the movement and input scripts are attached to the player!");
            }

            if (m_camera == null)
            {
                m_camera = UnityEngine.Camera.main;
            }
        }

        protected override void FixedUpdateThis()
        {
            if (!IsPerformingAction)
            {
                Transform camTransform = m_camera.transform;
                Vector3 attemptedMoveDirection = (new Vector3(camTransform.forward.x, 0, camTransform.forward.z) * m_inputDirection.y +
                                                  new Vector3(camTransform.right.x, 0, camTransform.right.z) * m_inputDirection.x).normalized;
                //TODO player rotation and lock on stuff here
                if (attemptedMoveDirection.sqrMagnitude > 0)
                {
                    PlayerMotor.SetRotation(Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(attemptedMoveDirection), PlayerMotor.CurrentMovementProperties.AngularSpeed * Time.fixedDeltaTime));
                }

                // add force if not at top speed or new direction is more than 90 deg away?
                if (PlayerMotor.HorizontalSpeed < PlayerMotor.CurrentMovementProperties.HorizontalTopSpeed ||
                   Vector3.Angle(PlayerMotor.HorizontalDirection, attemptedMoveDirection) > 90.0f)
                {
                    PlayerMotor.AddForceClamped(PlayerMotor.InputStrengthScalar.Evaluate(m_inputDirection.sqrMagnitude) * m_inputDirection.magnitude * transform.forward * PlayerMotor.CurrentMovementProperties.Acceleration * Time.fixedDeltaTime);
                }
                else if(!IsGettingMovementInput && PlayerMotor.IsGrounded) PlayerMotor.SetMovementState(MotorMovementState.Kinematic);
                
                if (IsGettingMovementInput)
                    PlayerMotor.AddForceClamped(PlayerMotor.HorizontalDirection * -PlayerMotor.CurrentMovementProperties.Friction * Mathf.Clamp01(PlayerMotor.HorizontalSpeed) * Time.fixedDeltaTime);
                else
                    PlayerMotor.AddForceClamped(PlayerMotor.HorizontalDirection * -PlayerMotor.CurrentMovementProperties.Friction * Mathf.Clamp01(PlayerMotor.HorizontalSpeed) * 5f * Time.fixedDeltaTime);

            }
        }
        #endregion

        #region Inputs
        public void AttemptJump(InputAction.CallbackContext context)
        {
            // prevent Player from jumping while Performing an Action or while Stunned
            if (context.performed && !IsPerformingAction && !IsStunned)
            {
                if (PlayerMotor.OnJump())
                {
                    Health.StartInvincibility(1, EntityHealth.InvincibilityType.NoModifiations);
                }
            }
        }

        public override void PerformAction(Action action)
        {
            // if action is an Attack
            if (action.DoSnapping)
            {
                if (m_softlockTarget == null || Vector3.Distance(transform.position, m_softlockTarget.position) > m_softLockHoldRange) //if the last target is out of range or dead
                {
                    //clear the target as we're looking for a new one now
                    m_softlockTarget = null;
                    //Check for nearby enemies - range value to be pulled from the attack data later on.
                    //use the attack data to determine the range to check, TODO - currently not possible
                    RaycastHit[] hits = Physics.SphereCastAll(transform.position, action.Range, transform.forward, action.Range, m_attackSnappingMask);

                    if (hits.Length > 0)
                    {
                        if (m_debug)
                            Debug.Log("Attempting to snap the player to a nearby target");
                        //only check against a given angle infront of the player (90 degress currently) - the player whipping around might be annoying
                        float recordAngle = m_snappingMaxAngle;
                        foreach (var hit in hits)
                        {
                            if (AbsoluteParent.GetAbsoluteParent(hit.transform).GetComponentInChildren<CombatEntity>() && hit.transform != transform) //change to hittable later
                            {
                                //check angle against player forward
                                Vector3 directionFromPlayer = (hit.transform.position - transform.position).normalized;
                                float angleFromPlayer = Vector3.Angle(directionFromPlayer, transform.forward);
                                if (m_debug)
                                    Debug.Log($"Angle to nearby enemy, {hit.transform.name}, is: {angleFromPlayer}");
                                if (Mathf.Abs(recordAngle) > Mathf.Abs(angleFromPlayer))
                                {
                                    if (m_debug)
                                        Debug.Log($"Closer attack target found at angle {Mathf.Abs(angleFromPlayer)}");
                                    m_softlockTarget = hit.transform;
                                    recordAngle = angleFromPlayer;
                                }
                            }
                        }
                    }
                }
                //hard rotate the player towards valid target if there is one
                if (m_softlockTarget != null)
                {
                    transform.LookAt(new Vector3(m_softlockTarget.position.x, transform.position.y, m_softlockTarget.position.z)); //stupid ngl
                }
            }

            base.PerformAction(action);
        }
        public void OnMove(InputAction.CallbackContext context)
        {
            // prevent movement input while Player is stunned
            if (IsStunned)
                m_inputDirection = Vector2.zero;
            else
                m_inputDirection = context.ReadValue<Vector2>();
        }

        protected override void OnActionEndInternal(PlayableDirector director)
        {
            m_input.ClearStoredComboAction();
        }
        #endregion

        #region DeathState
        protected override void OnDamageTaken(int damage)
        {

        }
        #endregion

        #region Status
        protected override void OnStartStun(float duration)
        {
            PlayerMotor.ResetHorizontalVelocity();
            m_input.SetInputReading(false, duration);
        }
        #endregion
    }
}