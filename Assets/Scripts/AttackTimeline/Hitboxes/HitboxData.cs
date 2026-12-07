using System;
using UnityEngine;

namespace Stirge.Combat.OldStatus
{
    using Combat;

    [Serializable]
    public class HitboxData
    {
        [SerializeField] private OnHitEffect m_onHitEffect;
        [SerializeField] private LayerMask m_mask;

        public OnHitEffect OnHitEffect => m_onHitEffect;
        public LayerMask Mask => m_mask;

        //No need to be accessed outside of scripts
        [HideInInspector] public Vector3 HitboxWorldPosition;

        [HideInInspector] public Vector3 HitboxVelocityVector;
    }


}


