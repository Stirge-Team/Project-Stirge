using UnityEngine;

namespace Stirge.Player
{
    using Combat;
    using Stirge.Combat.Hitboxes;
    using UnityEngine.InputSystem;

    public class PlayerMotor : CombatEntityMotor
    {
        [Header("Player References")]
        [SerializeField] private Player m_player;
	private Transform m_camera;

        [Header("Player Movement Properties")]
        [SerializeField, Tooltip("How high (in units) the player should be able to jump.")]
        private float m_jumpHeight = 1;
        [SerializeField, Min(0f)] private float m_coyoteTime;
        private float m_coyoteCountdown;
        [SerializeField, Tooltip("How strong the player's input should register.")]
        private AnimationCurve m_inputStrengthScalar;
        //[SerializeField, Tooltip("How much should the change in input is needed to trigger a burst/dash")]
        //private float m_inputBurstThreashhold = 0.5f;
        //[SerializeField]
        //public float m_directionalBurstStrength = 2.0f;

        [Header("Player Animation Properties")]
        [SerializeField] private string m_speedPropertyName = "Speed";
        [SerializeField] private string m_isGroundedPropertyName = "IsGrounded";
        [SerializeField] private string m_isPerformingActionPropertyName = "IsPerformingAction";
        [SerializeField] private string m_hitstunAnimName = "Hitstun";
        [SerializeField] private string m_deathAnimName = "Death";


        private int m_speedPropertyHash;
        private int m_isGroundedPropertyHash;
        private int m_isPerformingActionPropertyHash;
        private int m_hitstunAnimHash;
        private int m_deathAnimHash;

        private float m_speedSmoothVelocity;

        // public properties
        public Vector3 HorizontalVelocity
        {
            get
            {
                Vector3 value = Rigidbody.linearVelocity;
                value.y = 0;
                return value;
            }
        }
        public float HorizontalSpeed => HorizontalVelocity.sqrMagnitude;
        public Vector3 HorizontalDirection => HorizontalVelocity.normalized;
        private Vector2 m_inputDirection = Vector2.zero;
        public Vector2 InputDirection => m_inputDirection;
        

        public bool IsGettingMovementInput => InputDirection.magnitude > 0f;
        public AnimationCurve InputStrengthScalar => m_inputStrengthScalar;
        //private Vector2[] m_inputCache = new Vector2[] { Vector2.zero, Vector2.zero };
        //private float m_inputDelta => m_inputCache[1].magnitude - m_inputCache[0].magnitude;//).magnitude;
        //public bool HasRecivedSuddenInput => m_inputDelta > m_inputBurstThreashhold;

        #region Unity Events
        protected override void OnAwake()
        {
            m_speedPropertyHash = Animator.StringToHash(m_speedPropertyName);
            m_isGroundedPropertyHash = Animator.StringToHash(m_isGroundedPropertyName);
            m_isPerformingActionPropertyHash = Animator.StringToHash(m_isPerformingActionPropertyName);
            m_hitstunAnimHash = Animator.StringToHash(m_hitstunAnimName);
            m_deathAnimHash = Animator.StringToHash(m_deathAnimName);
	    m_camera = UnityEngine.Camera.main.transform;
        }
        protected override void OnUpdate()
        {
            animator.SetBool(m_isGroundedPropertyHash, IsGrounded);
            animator.SetBool(m_isPerformingActionPropertyHash, Entity.IsPerformingAction);
            
            if (m_coyoteCountdown > 0)
            {
                m_coyoteCountdown -= Time.deltaTime;
            }

            if (!IsGrounded || m_player.IsPerformingAction)
            {
                animator.SetFloat(m_speedPropertyHash, 0f);
            }
            else
            {
                float newValue = Mathf.SmoothDamp(animator.GetFloat(m_speedPropertyHash), HorizontalSpeed / groundedMovementProperties.HorizontalTopSpeed, ref m_speedSmoothVelocity, 0.1f);
                // min value is 0
                if (newValue <= 0.005f)
                    newValue = 0f;
                animator.SetFloat(m_speedPropertyHash, newValue);
            }
        }

	    protected override void OnFixedUpdate()
	    {
	        ApplyDirectionalInput(m_camera);
	    }

        protected override void OnEnableInternal()
        {
            foreach (Hurtbox hurtbox in Hurtboxes)
                hurtbox.OnHit += OnHit;
        }
        protected override void OnDisableInternal()
        {
            foreach (Hurtbox hurtbox in Hurtboxes)
                hurtbox.OnHit -= OnHit;
        }
        #endregion

        #region Physics
        protected override void OnBecomeNotGrounded()
        {
            // if leaving the ground, start coyote countdown
            m_coyoteCountdown = m_coyoteTime;
        }
        protected override void OnBecomeGrounded()
        {
            SetMovementState(MotorMovementState.Kinematic);
        }

        public bool AddForceClamped(Vector3 force, float minimumStrength = 0)
        {
            if (force.magnitude > minimumStrength) { AddForce(force); return true; }
            else return false;
        }
        public void AddImpluse(Vector3 force)
        {
            SetMovementState(MotorMovementState.Force);
            Rigidbody.AddForce(force, ForceMode.Impulse);
        }

        public void ApplyDirectionalInput(Transform cam)
        {
            //figure out the input direction based on the given camera transform.
            Vector3 attemptedMoveDirection = (new Vector3(cam.forward.x, 0, cam.forward.z) * InputDirection.y +
                                              new Vector3(cam.right.x, 0, cam.right.z) * InputDirection.x).normalized;
            //Todo: Lock on here

            //Remember the last input given
            if (attemptedMoveDirection.sqrMagnitude > 0 && !preventingRotations)
            {
                m_targetHeading = attemptedMoveDirection;
            }

            //If we're moving slower then our top speed or turing around...
            if (!preventingTranslations)
	        {
                if (HorizontalSpeed < CurrentMovementProperties.HorizontalTopSpeed ||
                        Vector3.Angle(HorizontalDirection, attemptedMoveDirection) > 90.0f)
                {
                    //check alignment
                    float directionFacingAlignment = Mathf.Max(Vector3.Dot(transform.forward, m_targetHeading), 0);
                    m_currentVelocity = InputStrengthScalar.Evaluate(InputDirection.sqrMagnitude) * transform.forward * CurrentMovementProperties.Acceleration * directionFacingAlignment * Time.fixedDeltaTime;

                    //if (HasRecivedSuddenInput) AddVelocity(InputStrengthScalar.Evaluate(InputDirection.sqrMagnitude) * m_targetHeading * m_directionalBurstStrength);
                }
                else if (!IsGettingMovementInput && IsGrounded)
                {
                    SetMovementState(MotorMovementState.Kinematic);
                }
	        }
            //apply friction
            //m_currentVelocity = HorizontalDirection * -CurrentMovementProperties.Friction * Mathf.Clamp01(HorizontalSpeed);
        }
        #endregion

        #region Combat
        private void OnHit(HitData data)
        {
            //m_targetHeading = -hitVelocity.normalized;

            if (m_player.Health._isDead)
                animator.Play(m_deathAnimHash);
            else
                animator.Play(m_hitstunAnimHash, 0, 0f);
        }

        protected override void OnMovementStateChangedToAction()
        {
            base.OnMovementStateChangedToAction();
            animator.SetFloat(m_speedPropertyHash, 0f);
        }
        #endregion

        #region Inputs
        public bool OnJump()
        {
            //If the player is considered grounded
            if (IsGrounded)
            {
                ResetVerticalVelocity();
                //Apply a force up on the player
                AddImpluse(transform.up * Mathf.Sqrt(2 * m_jumpHeight * -Physics.gravity.y));
                //Remove all coyote time
                m_coyoteTime = 0f;
                //Grounded is not set to off here as the first check in fixed update will reset the player to being grounded in this frame
                return true;
            }
            return false;
        }

	public Vector2 SetInputDirection(Vector2 value)
        {
            //l = 2; i = 1
            //for(int i = m_inputCache.Length - 1; i > 0; i--)
            //{
            //    m_inputCache[i] = m_inputCache[i-1];
            //}
            m_inputDirection = value; //m_inputCache[0];

            if (m_inputDirection.magnitude > 0) SetMovementState(MotorMovementState.Velocity);
            else SetMovementState(MotorMovementState.Kinematic);

            return m_inputDirection;
        }

	public void OnMove(InputAction.CallbackContext context)
        {
            // prevent movement input while Player is stunned
            SetInputDirection(m_player.IsStunned ? Vector2.zero : context.ReadValue<Vector2>());
        }
        #endregion
    }
}
