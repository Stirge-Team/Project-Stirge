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

        [Header("Attack Snapping")]
        [SerializeField, Tooltip("The minimum angle (in degrees) to find a valid snapping target.")]
        private float m_snappingMaxAngle = 90;
        [SerializeField] private LayerMask m_attackSnappingMask;
        private UtilityEnemy m_softlockTarget = null; //either move this to the camera or put the hard lock on here (along with some of the lock on code.)
	private CombatEntity m_hardlockTarget = null;
	private Transform m_lockOnTarget => m_hardlockTarget != null ? m_hardlockTarget.transform : (m_softlockTarget != null ? m_softlockTarget.transform : null);
        [SerializeField, Tooltip("How far until the soft lock target is cleared.")] private float m_softLockHoldRange = 2;
        [SerializeField] private bool m_debug;

        protected PlayerMotor PlayerMotor => (PlayerMotor)base.Motor;

        #region UnityEvents
        protected override void AwakeThis()
        {
            if (!PlayerMotor || !m_input || !Health)
            {
                if(m_debug) Debug.LogError("Player is missing key components. Please ensure that the movement and input scripts are attached to the player!");
            }
        }

        #endregion

        #region Inputs
        //this function might be rendered unused with the timeline - i dont believe that the dodge needs this.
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
                if (m_hardlockTarget == null && (m_softlockTarget == null || Vector3.Distance(transform.position, m_softlockTarget.transform.position) > m_softLockHoldRange || m_softlockTarget.IsDead())) //if the last target is out of range or dead
                {
                    //clear the target as we're looking for a new one now
                    m_softlockTarget = null;
                    //Check for nearby enemies - range value to be pulled from the attack data later on.
                    //use the attack data to determine the range to check, TODO - currently not possible
                    RaycastHit[] hits = Physics.SphereCastAll(transform.position, action.Range, transform.forward, action.Range, m_attackSnappingMask);
		    
		    if(m_debug) Debug.Log("Attempting to snap the player to a nearby target");
		    //only check against a given angle infront of the player (90 degress currently) - the player whipping around might be annoying
                    float recordAngle = m_snappingMaxAngle;
                    foreach (var hit in hits)
                    {
			var cEnt = AbsoluteParent.GetAbsoluteParent(hit.transform).GetComponentInChildren<UtilityEnemy>();
                        if (cEnt != null && hit.transform != transform && !cEnt.IsDead()) //change to hittable later
                        {
                  	    //check angle against player forward
                            Vector3 directionFromPlayer = (hit.transform.position - transform.position).normalized;
                            float angleFromPlayer = Vector3.Angle(directionFromPlayer, transform.forward);
                            if(m_debug) Debug.Log($"Angle to nearby enemy, {hit.transform.name}, is: {angleFromPlayer}");
                            if (Mathf.Abs(recordAngle) > Mathf.Abs(angleFromPlayer))
                            {
                                if(m_debug) Debug.Log($"Closer attack target found at angle {Mathf.Abs(angleFromPlayer)}");
                                m_softlockTarget = cEnt;
                                recordAngle = angleFromPlayer;
                            }
                        }
                    }
                }
                //hard rotate the player towards valid target if there is one
                if (m_lockOnTarget != null)
                {
                    transform.LookAt(new Vector3(m_lockOnTarget.position.x, transform.position.y, m_lockOnTarget.position.z)); //stupid ngl
                }
            }

            base.PerformAction(action);
        }
	private void ClearSoftlockOn(UtilityEnemy target)
	{
	    if(target == m_softlockTarget)
		m_softlockTarget = null;
	}

	public void ReciveLockOnTarget(CombatEntity target)
	{
	    if(m_debug) Debug.Log($"[{this.name}] Recived a hard lock on target!");
	    m_hardlockTarget = target;
	}
	public void ClearLockOnTarget()
	{
	    if(m_debug) Debug.Log($"[{this.name}] Clearing a hard lock on target.");
	    m_hardlockTarget = null;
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
