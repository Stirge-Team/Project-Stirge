using System;
using UnityEngine;

namespace Stirge.Combat
{
    [Flags]
    public enum LockReason : short
    {
        None = 0,           // 0
        Action = 1,         // 1
        Stunned = 1 << 1,   // 2
        Knockback = 1 << 2, // 3
        Knockdown = 1 << 3, // 4
        All = ~None,
    }

    public struct ActionLock
    {
        private LockReason m_reasons;

        public readonly bool IsActionable => m_reasons == LockReason.None;

        public void Lock(LockReason reason)
        {
            m_reasons |= reason; // OR
        }
        public void Unlock(LockReason reason)
        {
            m_reasons &= ~reason; // invert AND
        }

        /// <summary>
        /// Returns the LockReasons.
        /// </summary>
        /// <returns></returns>
        public readonly LockReason GetReasons()
        {
            return m_reasons;
        }
        
        /// <summary>
        /// If the ActionLock is locked for all of the provided LockReasons, then returns true.
        /// </summary>
        /// <param name="reason"></param>
        /// <returns></returns>
        public readonly bool IsLockedForReason(LockReason reason) // Stunend
        {
            return (m_reasons & reason) == reason;
        }
    }
}
