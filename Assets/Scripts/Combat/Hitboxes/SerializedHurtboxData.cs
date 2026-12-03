using UnityEngine;

namespace Stirge.Combat.Hitboxes
{
    [System.Serializable]
    public struct SerializedHurtboxData
    {
        [SerializeField] private LayerMask m_collisionMask;
    }
}
