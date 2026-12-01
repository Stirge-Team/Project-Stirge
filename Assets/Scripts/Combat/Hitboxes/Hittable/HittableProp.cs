using UnityEngine;

namespace Stirge.Combat.Hitboxes
{
    using Destroyable;

    public class HittableProp : HurtboxCollider
    {
        [SerializeField] private int m_health = 3;

        /// <inheritdoc/>
        public override void Hit(HitData data)
        {
            m_health -= data.damage;

            if (m_health <= 0)
            {
                //my main goal is to
                BlowUp(data.hitPosition, data.hitVelocity.normalized);
            }
        }

        public void BlowUp(Vector3 statusPosition, Vector3 hitboxVelocityVector)
        {
            if (TryGetComponent(out Destroyable destroyable))
            { 
                destroyable.Destroy(statusPosition, hitboxVelocityVector);
            }
        }
    }
}
