using Stirge.Combat;
using UnityEngine.Playables;

namespace Stirge.AttackTimeline.InputLock
{
    public class InputLockBehaviour : PlayableBehaviour
    {
        private bool m_lockedRotation;
        private bool m_lockedMovmenet;
        private CombatEntityMotor m_boundMotor;
        private bool m_hasBoundHealth => m_boundMotor != null;

        public InputLockBehaviour() { }
        public InputLockBehaviour(bool lockRot, bool lockMove)
        {
            m_lockedRotation = lockRot;
            m_lockedMovmenet = lockMove;
        }
        public static ScriptPlayable<InputLockBehaviour> Create(PlayableGraph graph, bool lockrotation, bool lockMovement)
        {
            return ScriptPlayable<InputLockBehaviour>.Create(graph, new InputLockBehaviour(lockrotation, lockMovement));
        }
        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            if (!m_boundMotor)
            {
                m_boundMotor = playerData as CombatEntityMotor;
            }
            if (!m_boundMotor)
                return;

            m_boundMotor.LockRotations(m_lockedRotation, (float)playable.GetDuration());
            m_boundMotor.LockTranslations(m_lockedMovmenet, (float)playable.GetDuration());
        }
    }
}
