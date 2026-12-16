using UnityEngine;
using System.Collections;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Stirge.Combat
{
    using Hitboxes;

    public enum MotorMovementState
    {
        Force,
        Velocity,
        Kinematic,
        Navigation,
        Action
    }

    public abstract class CombatEntityMotor : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CombatEntity m_entity;
        [SerializeField] private Transform m_transform;
        [SerializeField] private Animator m_anim;
        [SerializeField] private Rigidbody m_rb;
        [SerializeField] private Collider m_col;
        [SerializeField] private Hurtbox[] m_hurtboxes = new Hurtbox[0];

        [Header("Movement")]
        [SerializeField] private MotorMovementState m_defaultGroundedMovementState = MotorMovementState.Velocity;
        [SerializeField] private MotorMovementState m_defaultAerialMovementState = MotorMovementState.Velocity;
        [SerializeField] private MovementProperties m_groundedMovementProperties;
        [SerializeField] private MovementProperties m_aerialMovementProperties;

        [Header("Velocity")]
        [Tooltip("Represents a percentage of the current velocity to reduce by each second.")]
        [SerializeField, Range(0f, 1f)] private float m_drag = 0.05f;
        [SerializeField, Min(0f)] private float m_verticalTopSpeed;
        [SerializeField, Min(0f)] private float m_maxFallingSpeed;
        [SerializeField, Min(0f)] private float m_fallSpeedMultiplier;

        [Header("Sliding")]
        [SerializeField] private LayerMask m_slideLayerMask = int.MaxValue;
        [SerializeField, Min(0f)] private float m_slopeSlipperyness = 5f;

        [Header("Grounded Check")]
        [SerializeField] private LayerMask m_walkableLayers;
        [SerializeField, Min(0)] private float m_groundCheckDistance;
        [SerializeField, Min(0)] private float m_groundCheckRadius;
        [SerializeField, Range(0f, 90f)] private float m_slopeLimit;

        [Header("Penetration Detection")]
        [SerializeField, Range(1, 256)] private int m_penCheckMaxNeighbours;
        [SerializeField, Min(0f)] private float m_penCheckRadius;
        [SerializeField] private LayerMask m_penCheckMask;

        // penetration detection
        private Collider[] m_penCheckNeighbours;

        // velocities
        protected Vector3 m_currentVelocity;
        private Vector3 m_feetOffset;

        // sliding
        private Vector3 m_slideObjectPosition;
        private Vector3 m_slideNormal;
        private float m_slideTimer;

        // heading
        protected Vector3 m_targetHeading;

        // movement state
        private MotorMovementState m_movementState;
        private float m_airTime;
        private bool m_isGrounded = false;
        private readonly RaycastHit[] m_groundedCheckHits = new RaycastHit[10];
        private bool m_preventRotations;
        private bool m_preventTranslations;

        // reference properties
        public new Transform transform => m_transform;
        public CombatEntity Entity => m_entity;
        public Animator animator => m_anim;
        public Rigidbody Rigidbody => m_rb;
        public Collider Collider => m_col;
        public Hurtbox[] Hurtboxes => m_hurtboxes;

        // protected properties
        protected MovementProperties groundedMovementProperties => m_groundedMovementProperties;
        protected MovementProperties aerialMovementProperties => m_aerialMovementProperties;
        protected LayerMask walkableLayers => m_walkableLayers;
        protected MotorMovementState defaultGroundedMovementState => m_defaultGroundedMovementState;
        protected MotorMovementState defaultAerialMovementState => m_defaultAerialMovementState;
        protected float horizontalTopSpeed => CurrentMovementProperties.HorizontalTopSpeed;
        protected float acceleration => CurrentMovementProperties.Acceleration;
        protected float angularSpeed => CurrentMovementProperties.AngularSpeed;
        protected float friction => CurrentMovementProperties.Friction;
        protected float verticalTopSpeed => m_verticalTopSpeed;
        protected float maxFallingSpeed => m_maxFallingSpeed;
        protected bool preventingRotations => m_preventRotations;
        protected bool preventingTranslations => m_preventTranslations;

        // public properties
        public MovementProperties CurrentMovementProperties => m_isGrounded ? m_groundedMovementProperties : m_aerialMovementProperties;
        public MotorMovementState MovementState => m_movementState;
        public bool IsGrounded => m_isGrounded;
        public bool IsSliding => m_slideNormal != Vector3.zero;
        public float AirTime => m_airTime;
        public Vector3 FeetOffset => m_rb.position + m_feetOffset;

        // public events
        public event System.Action<CombatEntity> onBecomeGrounded;

        #region Unity Events
        private void Awake()
        {
            m_feetOffset = new(0f, -m_col.bounds.extents.y, 0f);
            m_penCheckNeighbours = new Collider[m_penCheckMaxNeighbours];

            OnAwake();
        }
        protected virtual void OnAwake() { }

        private void Start()
        {
            SetMovementState(m_defaultAerialMovementState);
            OnStart();
        }
        protected virtual void OnStart() { }

        private void Update()
        {
            if (!m_isGrounded)
            {
                m_airTime += Time.deltaTime;
            }

            OnUpdate();
        }
        protected virtual void OnUpdate() { }

        private void OnEnable()
        {
            OnEnableInternal();
        }
        protected virtual void OnEnableInternal() { }

        private void OnDisable()
        {
            OnDisableInternal();
        }
        protected virtual void OnDisableInternal() { }

        private void FixedUpdate()
        {
            // only do cast once per physics frame
            m_isGrounded = PerformIsGroundedCheck();

            switch (m_movementState)
            {
                case MotorMovementState.Force:
                    UpdateForce();
                    UpdateHeading();
                    break;
                case MotorMovementState.Velocity:
                    UpdateVelocity();
                    UpdateHeading();
                    break;
                case MotorMovementState.Navigation:
                    UpdateNavigation();
                    break;
                case MotorMovementState.Action:
                    UpdateAction();
                    break;
                default:
                    break;
            }

            OnFixedUpdate();
        }
        protected virtual void OnFixedUpdate() { }

        private void OnAnimatorMove()
        {
            if (m_anim.deltaPosition != Vector3.zero)
                MovePosition(m_rb.position + m_anim.deltaPosition);
            if (m_anim.deltaRotation != Quaternion.identity)
                SetRotation(m_rb.rotation * m_anim.deltaRotation);
        }
        #endregion

        #region Transformation
        /// <summary>
        /// Transform the <see cref="CombatEntityMotor"/> with respect to collisions as defined in <see cref="m_penCheckMask"/>;
        /// </summary>
        /// <param name="newPosition"></param>
        public void MovePosition(Vector3 newPosition)
        {
            m_rb.MovePosition(newPosition);

            int count = Physics.OverlapSphereNonAlloc(newPosition, 2.5f, m_penCheckNeighbours, m_penCheckMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider other = m_penCheckNeighbours[i];
                if (other == null || other == m_col)
                    continue;

                if (Physics.ComputePenetration(m_col, m_rb.position, m_rb.rotation,
                    other, other.transform.position, other.transform.rotation,
                    out Vector3 direction, out float distance))
                {
                    m_rb.MovePosition(newPosition + direction * distance);
                }
            }

            OnMovePosition(m_rb.position);
        }
        protected virtual void OnMovePosition(Vector3 newPosition) { }

        public void SetPosition(Vector3 newPosition)
        {
            //transform.position = newPosition;
            m_rb.MovePosition(newPosition);
            OnSetPosition(newPosition);
        }
        protected virtual void OnSetPosition(Vector3 newPosition) { }
        public void SetRotation(Quaternion newRotation)
        {
            //transform.rotation = newRotation;
            m_rb.MoveRotation(newRotation);
            OnSetRotation(newRotation);
        }
        protected virtual void OnSetRotation(Quaternion newRotation) { }
        public void SetPositionAndRotation(Vector3 newPosition, Quaternion newRotation)
        {
            //transform.SetPositionAndRotation(newPosition, newRotation);
            m_rb.Move(newPosition, newRotation);
            OnSetPositionAndRotation(newPosition, newRotation);
        }
        protected virtual void OnSetPositionAndRotation(Vector3 newPosition, Quaternion newRotation) { }

        public Vector3 GetPosition()
        {
            return m_rb.position;
        }
        public Quaternion GetRotation()
        {
            return m_rb.rotation;
        }

        public void LockTranslations(bool lockState, float time = 0)
        {
            m_preventTranslations = lockState;
	    if(time > 0)
		StartCoroutine(UnlockTranslations(time));
        }
	private IEnumerator UnlockTranslations(float time)
	{
	    yield return new WaitForSeconds(time);
	    m_preventTranslations = false;
	}
        public void LockRotations(bool lockState, float time = 0)
        {
            m_preventRotations = lockState;
	    if(time > 0)
		    StartCoroutine(UnlockRotations(time));
        }
	private IEnumerator UnlockRotations(float time)
	{
	    yield return new WaitForSeconds(time);
	    m_preventRotations = false;
	}

        #endregion

        #region Update
        private void UpdateForce()
        {
            OnPreUpdateForce();

            if (!m_isGrounded)
            {
                m_rb.AddForce(Physics.gravity * Time.fixedDeltaTime, ForceMode.VelocityChange);
            }

            m_rb.linearVelocity = Vector3.ClampMagnitude(m_rb.linearVelocity, horizontalTopSpeed);

            OnPostUpdateForce();
        }
        protected virtual void OnPreUpdateForce() { }
        protected virtual void OnPostUpdateForce() { }

        private void UpdateVelocity()
        {
            OnPreUpdateVelocity();

            // Entity is not standing on Ground object
            if (!m_isGrounded)
            {
                // if Entity is sliding
                if (m_slideNormal != Vector3.zero)
                {
                    // while sliding, increase timer (used like acceleration)
                    m_slideTimer += Time.fixedDeltaTime;

                    // if normal is up, then on flat surface. If so, pick arbitrary direction to slide instead
                    if (m_slideNormal == Vector3.up)
                    {
                        // slide away from centre of object we're sliding on
                        // this is fine? but should probably be changed later
                        Vector3 slideDirection = GetPosition() - m_slideObjectPosition; // Vector from object centre to Entity position
                        slideDirection.y = 0; // remove any vertical displacement
                        slideDirection = slideDirection.normalized; // normalise for direction
                        Vector3 slideVelocity = m_slopeSlipperyness * m_slideTimer * slideDirection;
                        m_currentVelocity = slideVelocity;
                    }
                    // otherwise slide based on slope angle using dot product
                    else
                    {
                        Vector3 slideDirection = Vector3.ProjectOnPlane(Vector3.down, m_slideNormal);
                        Vector3 slideVelocity = m_slopeSlipperyness * m_slideTimer * Vector3.Dot(Vector3.down, slideDirection) * slideDirection;
                        m_currentVelocity = slideVelocity;
                    }
                }
                // if not sliding, let gravity do its thing, and add falling velocity
                else
                {
                    m_slideTimer = 0f;
                    if (m_fallSpeedMultiplier == 0)
                    {
                        m_currentVelocity += Time.fixedDeltaTime * Physics.gravity;
                    }
                    else
                    {
                        m_currentVelocity += m_fallSpeedMultiplier * m_airTime * Time.fixedDeltaTime * Physics.gravity;
                    }
                }
            }

            // Apply drag
            // sloppy as actual drag is based on the square of the velocity but this is quicker/easier
            if (m_drag != 0f)
                m_currentVelocity *= 1f - m_drag * Time.fixedDeltaTime;

            // Clamp vertical and horizontal parts of the velocity
            float verticalvelocity = m_currentVelocity.y;
            verticalvelocity = Mathf.Clamp(verticalvelocity, -m_maxFallingSpeed, m_verticalTopSpeed);
            // verticalVelocity = Mathf.Min(verticalvelocity, verticalvelocity < 0 ? m_maxFallingSpeed : m_verticalTopSpeed);

            Vector2 horizontalVelocity = new(m_currentVelocity.x, m_currentVelocity.z);
            horizontalVelocity = Vector2.ClampMagnitude(horizontalVelocity, horizontalTopSpeed);

            Vector3 clampedVelocity = new(horizontalVelocity.x, verticalvelocity, horizontalVelocity.y);

            m_rb.linearVelocity = clampedVelocity;

            OnPostUpdateVelocity();
        }
        protected virtual void OnPreUpdateVelocity() { }
        protected virtual void OnPostUpdateVelocity() { }

        private void UpdateHeading()
        {
            OnPreUpdateHeading();

            m_targetHeading.y = 0;

            if (transform.forward != m_targetHeading && !m_preventRotations)
            {
                Vector3 newHeading = Vector3.RotateTowards(transform.forward, m_targetHeading, angularSpeed * Time.fixedDeltaTime, 0f);
                Quaternion newRotation = Quaternion.LookRotation(newHeading);
                m_rb.MoveRotation(newRotation);
            }

            OnPostUpdateHeading();
        }
        protected virtual void OnPreUpdateHeading() { }
        protected virtual void OnPostUpdateHeading() { }

        /// <summary>
        /// Unless we want to add a NavMeshAgent to the player, this only needs to be implemented for the UtilityEnemy.<br/>
        /// It is defined here so that the FixedUpdate does not need to be overriden to add the Navigation case.<br/>
        /// </summary>
        protected virtual void UpdateNavigation() { }

        private void UpdateAction()
        {
            //m_rb.linearVelocity = Vector3.zero;

            OnUpdateAction();
        }
        protected virtual void OnUpdateAction() { }
        #endregion

        #region Physics
        private bool PerformIsGroundedCheck()
        {
            if (!m_col)
                return false;

            // check the area under the Enemy to check for objects on Layers marked in m_walkableLayers
            int hitCount = Physics.BoxCastNonAlloc(
                m_rb.position,
                new Vector3(m_groundCheckRadius, 0.1f, m_groundCheckRadius),
                Vector3.down,
                m_groundedCheckHits,
                m_rb.rotation,
                m_groundCheckDistance,
                m_walkableLayers,
                QueryTriggerInteraction.Ignore);

            // if no hits, not grounded
            if (hitCount == 0)
            {
                // check for a surface to slide on
                if (Physics.BoxCast(
                    m_rb.position,
                    new Vector3(m_groundCheckRadius, 0.1f, m_groundCheckRadius),
                    Vector3.down,
                    out RaycastHit slideHit,
                    m_rb.rotation,
                    m_groundCheckDistance,
                    m_slideLayerMask,
                    QueryTriggerInteraction.Ignore))
                {
                    m_slideObjectPosition = slideHit.collider.transform.position;
                    m_slideNormal = slideHit.normal;
                }
                else
                {
                    m_slideNormal = Vector3.zero;
                }

                // if changing from grounded to not grounded aka leaving ground
                if (m_isGrounded)
                {
                    OnBecomeNotGrounded();
                }
                return false;
            }
            else
            {
                // get closest hit walkable object,
                // as we assume that is the object the Entity is standing on
                RaycastHit closestHit = m_groundedCheckHits[0];
                if (hitCount > 1)
                {
                    float closestDistance = Vector3.Distance(closestHit.point, FeetOffset);
                    for (int i = 1; i < hitCount; i++)
                    {
                        float distance = Vector3.Distance(m_groundedCheckHits[i].point, FeetOffset);
                        if (distance < closestDistance)
                        {
                            closestHit = m_groundedCheckHits[i];
                            closestDistance = distance;
                        }
                    }
                }

                // if the closest object does not meet the slope limit requirements, then the
                // Entity is NOT grounded
                if (Vector3.Angle(closestHit.normal, Vector3.up) > m_slopeLimit)
                {
                    // However, the Entity is still on this object, so start sliding on it
                    m_slideObjectPosition = closestHit.collider.transform.position;
                    m_slideNormal = closestHit.normal;
                    return false;
                }

                // reset slide normal as Entity is not sliding
                m_slideNormal = Vector3.zero;

                // if changing from not-grounded to grounded aka landing
                if (!m_isGrounded)
                {
                    onBecomeGrounded?.Invoke(m_entity);
                    OnBecomeGrounded();
                }

                return true;
            }
        }
        protected virtual void OnBecomeGrounded()
        {
            m_airTime = 0f;
            ResetVerticalVelocity();
            SetMovementState(m_defaultGroundedMovementState);
        }
        protected virtual void OnBecomeNotGrounded()
        {

        }

        public void AddForce(Vector3 force)
        {
            SetMovementState(MotorMovementState.Force);
            m_rb.AddForce(force);
        }

        public void SetVelocity(Vector3 velocity)
        {
            SetMovementState(MotorMovementState.Velocity);
            m_currentVelocity = velocity;
        }
        public void AddVelocity(Vector3 velocity)
        {
            SetMovementState(MotorMovementState.Velocity);
            m_currentVelocity += velocity;
        }
        public void ResetHorizontalVelocity()
        {
            m_currentVelocity.x = 0;
            m_currentVelocity.z = 0;
        }
        public void ResetVerticalVelocity()
        {
            m_currentVelocity.y = 0;
        }
        public void ResetVelocity()
        {
            m_currentVelocity = Vector3.zero;
        }

        public void ChangeGroundedMovementProperties(MovementProperties newProperties)
        {
            m_groundedMovementProperties = newProperties;
            OnChangeGroundedMovementProperties(newProperties);
        }
        protected virtual void OnChangeGroundedMovementProperties(MovementProperties newProperties) { }

        public void ChangeAerialMovementProperties(MovementProperties newProperties)
        {
            m_aerialMovementProperties = newProperties;
            OnChangeAerialMovementProperties(newProperties);
        }
        protected virtual void OnChangeAerialMovementProperties(MovementProperties newProperties) { }
        #endregion

        #region Knockdown
        public virtual void StartKnockdown() { }
        public virtual void EndKnockdown() { }
        #endregion

        #region Movement State
        public void SetMovementState(MotorMovementState newState)
        {
            if (m_movementState != newState)
            {
                // stop performing action when changing from Action state
                if (m_movementState == MotorMovementState.Action)
                {
                    m_entity.TryStopPerformingAction();
                }

                m_movementState = newState;

                switch (m_movementState)
                {
                    case MotorMovementState.Force:
                        OnMovementStateChangedToForce();
                        break;
                    case MotorMovementState.Velocity:
                        OnMovementStateChangedToVelocity();
                        break;
                    case MotorMovementState.Kinematic:
                        OnMovementStateChangedToKinematic();
                        break;
                    case MotorMovementState.Navigation:
                        OnMovementStateChangedToNavigation();
                        break;
                    case MotorMovementState.Action:
                        OnMovementStateChangedToAction();
                        break;
                    default:
                        break;
                }

                OnMovementStateChanged();
            }
        }
        protected virtual void OnMovementStateChanged() { }
        protected virtual void OnMovementStateChangedToForce()
        {
            m_rb.isKinematic = false;
        }
        protected virtual void OnMovementStateChangedToVelocity()
        {
            m_rb.isKinematic = false;
        }
        protected virtual void OnMovementStateChangedToKinematic()
        {
            m_rb.isKinematic = true;
        }
        protected virtual void OnMovementStateChangedToNavigation()
        {
            m_rb.isKinematic = true;
        }
        protected virtual void OnMovementStateChangedToAction()
        {
            m_rb.isKinematic = true;
            m_rb.linearVelocity = Vector3.zero;
            ResetVelocity();
        }

        private MotorMovementState GetDefaultMovementState()
        {
            return m_isGrounded ? m_defaultGroundedMovementState : m_defaultAerialMovementState;
        }

        #endregion

        #region Action
        public void OnActionStart()
        {
            SetMovementState(MotorMovementState.Action);
            OnActionStartInternal();
        }
        protected virtual void OnActionStartInternal() { }

        public void OnActionEnd()
        {
            // set movement state based on if its grounded
            if (IsGrounded)
                SetMovementState(m_defaultGroundedMovementState);
            else
                SetMovementState(m_defaultAerialMovementState);
        }
        protected virtual void OnActionEndInternal() { }
        #endregion

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (TryGetComponent(out Rigidbody rb))
            {
                if (rb.isKinematic)
                    rb.isKinematic = false;
                if (rb.useGravity)
                    rb.useGravity = false;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (Selection.activeGameObject != gameObject)
                return;

            if (m_rb == null || m_col == null)
                return;

            // grounded check distance
            Handles.color = Color.blue;
            Vector3 cubePos = (m_rb.position + m_rb.position + (Vector3.down * m_groundCheckDistance)) / 2f;
            Handles.DrawWireCube(cubePos, new Vector3(m_groundCheckRadius, m_groundCheckDistance, m_groundCheckRadius));

            // grounded check radius
            Handles.color = Color.green;
            if (m_feetOffset == Vector3.zero)
                m_feetOffset = new(0f, -m_col.bounds.extents.y, 0f);
            Handles.DrawWireCube(FeetOffset, new Vector3(m_groundCheckRadius, m_groundCheckRadius / 10f, m_groundCheckRadius));

            // ground slope limit visualiser
            Handles.color = Color.magenta;
            //Vector3 p1 = Quaternion.AngleAxis(m_slopeLimit, transform.right) * transform.forward + FeetPosition;
            //Vector3 p2 = Quaternion.AngleAxis(m_slopeLimit, transform.right) * -transform.forward + FeetPosition;
            //Handles.DrawLine(p1, p2);
            Handles.DrawWireDisc(FeetOffset, Quaternion.AngleAxis(m_slopeLimit, Vector3.right) * Vector3.up, 0.75f);

            // penetration check radius
            Handles.color = Color.red;
            Handles.DrawWireDisc(m_rb.position, Vector3.up, m_penCheckRadius);
            Handles.DrawWireDisc(m_rb.position, Vector3.right, m_penCheckRadius);
            Handles.DrawWireDisc(m_rb.position, Vector3.forward, m_penCheckRadius);
        }
#endif
    }
}
