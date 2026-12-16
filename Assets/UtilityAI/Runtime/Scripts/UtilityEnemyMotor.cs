using UnityEngine;
using UnityEngine.AI;

namespace Stirge.UtilityAI
{
    using Combat;
    using System.Collections;

    public class UtilityEnemyMotor : CombatEntityMotor
    {
        [Header("Enemy References")]
        [SerializeField] private NavMeshAgent m_nav;
        private UtilityEnemy m_enemy;

        [Header("Enemy Animation Properties")]
        [SerializeField] private string m_deathAnimationStateName = "Death";
        [SerializeField] private string m_knockdownAnimationStateName = "Knockdown";
        [SerializeField] private string m_getUpAnimationStateName = "GetUp";
        [Space]
        [SerializeField] private string m_isGroundedPropertyName = "IsGrounded";
        [SerializeField] private string m_getUpPropertyName = "GetUp";
        [SerializeField] private string m_speedPropertyName = "Speed";
        [SerializeField] private string m_isPerformingActionPropertyName = "IsPerformingAction";

        // animation properties
        private int m_deathAnimationStateHash;
        private int m_kockdownAnimationStateHash;
        private int m_getUpAnimationStateHash;
        private int m_getUpPropertyHash;
        private int m_isGroundedPropertyHash;
        private int m_speedPropertyHash;
        private int m_isPerformingActionPropertyHash;

        // navigation
        private bool m_headingIsTargetPosition;

        // properties
        public NavMeshAgent NavMeshAgent => m_nav;
        public bool HeadingIsTargetPosition => m_headingIsTargetPosition;

        #region Unity Events
        protected override void OnAwake()
        {
            m_enemy = (UtilityEnemy)Entity;

            m_deathAnimationStateHash = Animator.StringToHash(m_deathAnimationStateName);
            m_kockdownAnimationStateHash = Animator.StringToHash(m_knockdownAnimationStateName);
            m_getUpAnimationStateHash = Animator.StringToHash(m_getUpAnimationStateName);
            m_isGroundedPropertyHash = Animator.StringToHash(m_isGroundedPropertyName);
            m_getUpPropertyHash = Animator.StringToHash(m_getUpPropertyName);
            m_speedPropertyHash = Animator.StringToHash(m_speedPropertyName);
            m_isPerformingActionPropertyHash = Animator.StringToHash(m_isPerformingActionPropertyName);
        }
        protected override void OnStart()
        {
            if (MovementState != MotorMovementState.Navigation)
                m_nav.enabled = false;
        }
        protected override void OnUpdate()
        {
            if (IsGrounded)
            {
                animator.SetFloat(m_speedPropertyHash, Rigidbody.linearVelocity.magnitude / m_nav.speed);
            }
            else
            {
                animator.SetFloat(m_speedPropertyHash, 0f);
            }
        }
        #endregion

        #region Transformation
        protected override void OnMovePosition(Vector3 newPosition)
        {
            if (MovementState == MotorMovementState.Navigation)
            {
                SyncNavMeshAgentPosition();
            }
        }
        protected override void OnSetPosition(Vector3 newPosition)
        {
            if (MovementState == MotorMovementState.Navigation)
            {
                SyncNavMeshAgentPosition();
            }
        }
        protected override void OnSetRotation(Quaternion newRotation)
        {
            if (MovementState == MotorMovementState.Navigation)
            {
                SyncNavMeshAgentRotation();
            }
        }
        protected override void OnSetPositionAndRotation(Vector3 newPosition, Quaternion newRotation)
        {
            if (MovementState == MotorMovementState.Navigation)
            {
                SyncNavMeshAgentPosition();
                SyncNavMeshAgentRotation();
            }
        }
        #endregion

        #region Physics
        public void ChangeHeadingBehaviour(bool lookAtTarget)
        {
            m_headingIsTargetPosition = lookAtTarget;
        }
        protected override void OnPreUpdateHeading()
        {
            // if should update heading to match movement direction
            // determine what target heading is
            if (m_headingIsTargetPosition)
            {
                // determine what target heading is
                m_targetHeading = (m_enemy.Target.Motor.GetPosition() - GetPosition()).normalized;
                m_targetHeading.y = 0;
            }
            else
            {
                if (m_currentVelocity != Vector3.zero)
                    m_targetHeading = m_currentVelocity.normalized;
            }
        }

        protected override void OnChangeGroundedMovementProperties(MovementProperties newProperties)
        {
            m_nav.speed = newProperties.HorizontalTopSpeed;
            m_nav.acceleration = newProperties.Acceleration;
            m_nav.angularSpeed = newProperties.AngularSpeed;
        }

        protected override void OnBecomeGrounded()
        {
            if (m_enemy.IsPerformingAction || m_enemy.IsStunned)
            {
                // no sliding from knockback if still actioning
                ResetVelocity();
            }
            else
            {
                SetMovementState(MotorMovementState.Navigation);
            }

            animator.SetBool(m_isGroundedPropertyHash, true);
        }
        protected override void OnBecomeNotGrounded()
        {
            if (!m_enemy.IsPerformingAction)
                SetMovementState(defaultAerialMovementState);

            animator.SetBool(m_isGroundedPropertyHash, false);
        }
        #endregion

        #region Navigation
        protected override void UpdateNavigation()
        {
            // If the Agent is not on the NavMesh, keep trying until it is
            if (!m_nav.isOnNavMesh)
            {
                SyncNavMeshAgentPosition();
                return;
            }
            
            // Move Rigidbody to follow NavMeshAgent's calculated path
            Vector3 nextPosition = m_nav.nextPosition;
            Rigidbody.MovePosition(nextPosition);

            // Optionally, update rotation manually
            if (m_nav.hasPath)
            {
                Vector3 dir = m_nav.desiredVelocity;
                // only update look direction if direction is not zero
                if (dir != Vector3.zero)
                {
                    dir.y = 0;
                    Quaternion targetRotation = Quaternion.LookRotation(dir);
                    Rigidbody.MoveRotation(targetRotation);
                }
            }
        }

        private void SyncNavMeshAgentPosition()
        {
            // Check if NavAgent actually needs to be moved
            if (m_nav.transform.position != Rigidbody.position)
            {
                // Sync to position on NavMesh
                if (NavMesh.SamplePosition(Rigidbody.position, out NavMeshHit hit, 4f, NavMesh.AllAreas))
                {
                    m_nav.Warp(hit.position);
                    if (!m_nav.isOnNavMesh)
                    {
                        // restart the component as this can help with placing it on the NavMesh for some reason, Unity shit
                        m_nav.enabled = false;
                        m_nav.enabled = true;
                    }

                    // NavMeshAgent.Warp() clears destination, so reset it if there's a target
                    if (m_enemy.HasTarget)
                    {
                        m_nav.SetDestination(m_enemy.TargetPosition);
                    }
                }
                else
                {
                    Debug.LogError($"Could not place Agent on NavMesh at position {Rigidbody.position}", NavMeshAgent);
                }
            }
        }
        private void SyncNavMeshAgentRotation()
        {
            m_nav.transform.rotation = Rigidbody.rotation; // does this work?
        }
        #endregion

        #region Knockdown
        public override void StartKnockdown()
        {
            //play the knockdown animation
            animator.Play(m_kockdownAnimationStateHash, 0, 0f);

            //set knockdown state
            m_enemy.SetKnockdownState(KnockdownState.KnockedDown);

            //reset trigger if it is already active
            animator.ResetTrigger(m_getUpPropertyHash);
        }

        public override void EndKnockdown()
        {
            //play pick up animation
            animator.SetTrigger(m_getUpPropertyHash);

            StopCoroutine(WaitForEndOfTransition());

            StartCoroutine(WaitForEndOfTransition());

            IEnumerator WaitForEndOfTransition()
            {
                //wait one update (so trigger can activate)
                yield return null;

                //wait until first transition is finished
                while (animator.IsInTransition(0)) 
                    yield return null;

                //wait until get up animation is finished
                while (m_getUpAnimationStateHash == animator.GetCurrentAnimatorStateInfo(0).shortNameHash)
                    yield return null;

                //Finish get up logic and make entity actionable again
                m_enemy.SetKnockdownState(KnockdownState.Neutral);
            }
        }
        #endregion

        #region State
        protected override void OnMovementStateChangedToVelocity()
        {
            Rigidbody.isKinematic = false;
            m_nav.enabled = false;
        }
        protected override void OnMovementStateChangedToKinematic()
        {
            Rigidbody.isKinematic = true;
            m_nav.enabled = false;
        }
        protected override void OnMovementStateChangedToNavigation()
        {
            Rigidbody.isKinematic = true;
            m_nav.enabled = true;
            m_nav.isStopped = false;
            SyncNavMeshAgentPosition();
            // no need to Set Destination as this happens in Sync
        }
        #endregion

        #region Actions
        protected override void OnActionStartInternal()
        {
            // set action bool
            animator.SetBool(m_isPerformingActionPropertyHash, true);
        }

        public override void OnActionEnd()
        {
            // set movement state based on if its grounded
            if (IsGrounded)
                SetMovementState(MotorMovementState.Navigation);
            else
                SetMovementState(MotorMovementState.Velocity);

            // set action bool
            animator.SetBool(m_isPerformingActionPropertyHash, false);
        }
        #endregion

        #region Death
        public void OnStartDeath()
        {
            animator.Play(m_deathAnimationStateHash);
            ResetVelocity();
            SetMovementState(MotorMovementState.Kinematic);
        }
        #endregion


        [ContextMenu("add random force")]
        public void AddRandomForce()
        {
            AddForce(3f * new Vector3((Random.value * 2f - 1f) * 3f, Random.value * 3f, (Random.value * 2f - 1f) * 3f));
        }
    }

}
