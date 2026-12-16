using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Stirge.Player
{
    using Combat;
    using Combat.Hitboxes;

    public class PlayerMotor : CombatEntityMotor
    {
        [Header("Player References")]
        [SerializeField] private Player m_player;
	    [SerializeField] private Transform m_camera;

        [Header("Player Movement Properties")]
        [Tooltip("How high (in units) the player should be able to jump.")]
        [SerializeField] private float m_jumpHeight = 1;
        [SerializeField, Min(0f)] private float m_coyoteTime;
        [Tooltip("How strong the player's input should register.")]
        [SerializeField] private AnimationCurve m_inputStrengthScalar;

        private float m_coyoteCountdown;

        /*
        [Tooltip("How much should the change in input is needed to trigger a burst/dash")]
        [SerializeField] private float m_inputBurstThreashhold = 0.5f;
        [SerializeField] private float m_directionalBurstStrength = 2.0f;
        */
        // put as many initial values as you want the length to be
        private readonly List<Vector2> m_inputCache = new(3) { Vector2.zero, Vector2.zero, Vector2.zero };
        private int m_inputCacheSize;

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

        public Vector3 InputDirection => m_inputCache[0];
        // use square magnitude when checking if vector size is greater than 0 to avoid using sq-root calc
        public bool IsGettingMovementInput => InputDirection.sqrMagnitude > 0f;
        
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
            // removed getting camera reference here as its unnecessary when we can just assign it in the editor

            m_inputCacheSize = m_inputCache.Count;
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
	        ApplyDirectionalInput();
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

        public void ApplyDirectionalInput()
        {
            //figure out the input direction based on the given camera transform.
            Vector3 attemptedMoveDirection = (new Vector3(m_camera.forward.x, 0, m_camera.forward.z) * InputDirection.y +
                                              new Vector3(m_camera.right.x, 0, m_camera.right.z) * InputDirection.x).normalized;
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
                    m_currentVelocity = m_inputStrengthScalar.Evaluate(InputDirection.sqrMagnitude) * transform.forward * CurrentMovementProperties.Acceleration * directionFacingAlignment * Time.fixedDeltaTime;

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

	    public void OnMove(InputAction.CallbackContext context)
        {
            // Need to consider, how often does this fire?
            // iirc, these event bindings only get called when the value changes,
            // meaning in current form the input cache is not an accurate depiction of
            // what input has been for the last x frames/fixed frames.
            // There is a way to get the value every frame by getting a
            // PlayerInput component reference and reading from the wanted
            // binding.
            if (m_player.IsStunned)
            {
                AddToInputCache(Vector2.zero);
            }
            else
            {
                AddToInputCache(context.ReadValue<Vector2>());
            }
        }

        private void AddToInputCache(Vector2 inputVector)
        {
            // remove oldest value
            m_inputCache.RemoveAt(m_inputCacheSize - 1);

            // insert new value into front slot
            m_inputCache.Insert(0, inputVector);
        }
        #endregion
    }
}
