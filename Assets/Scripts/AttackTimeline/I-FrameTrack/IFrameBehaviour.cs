using System.Diagnostics;
using Stirge.Combat;
using UnityEngine.Playables;

namespace Stirge.AttackTimeline.IFrameTrack
{
    public class IFrameBehaviour : PlayableBehaviour
    {
        private EntityHealth.InvincibilityType m_invincibilityType;
        private EntityHealth m_boundHealth;
        private bool m_hasBoundHealth => m_boundHealth != null;
        private bool m_IsActive => m_boundHealth.HasActiveInvincibility(m_invincibilityType);  

        public IFrameBehaviour() { }
        public IFrameBehaviour(EntityHealth.InvincibilityType type)
        {
            m_invincibilityType = type;
        }
        public static ScriptPlayable<IFrameBehaviour> Create(PlayableGraph graph, EntityHealth.InvincibilityType type)
        {
            return ScriptPlayable<IFrameBehaviour>.Create(graph, new IFrameBehaviour(type));
        }
        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            if (!m_boundHealth)
            {
                m_boundHealth = playerData as EntityHealth;
            }
            if (!m_boundHealth)
                return;

            if(!m_IsActive) m_boundHealth.StartInvincibility((float)playable.GetDuration(), m_invincibilityType);
        }
    }
}
