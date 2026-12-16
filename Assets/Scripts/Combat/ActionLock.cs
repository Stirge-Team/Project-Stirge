using System;
using UnityEngine;

namespace Stirge.Combat
{
    [Flags]
    public enum LockReason : sbyte
    {
        None = 0,           // 0b_0000000
        Action = 1,         // 0b_0000001
        Stunned = 1 << 1,   // 0b_0000010
        Knockback = 1 << 2, // 0b_0000100
        Knockdown = 1 << 3, // 0b_0001000
        All = -1
    }

    public struct ActionLock
    {
        private LockReason m_reasons;

        public readonly bool IsActionable => m_reasons == 0;

        public void Lock(LockReason reason)
        {
            m_reasons |= reason; // OR
        }
        public void Unlock(LockReason reason)
        {
            m_reasons &= ~reason; // XOR
        }

        /// <summary>
        /// Returns which reasons are currently Locked.
        /// </summary>
        /// <returns></returns>
        public LockReason GetReason()
        {
            return m_reasons;
        }
        /// <summary>
        /// Returns which reasons of the reasons you provide are currently Locked.
        /// </summary>
        /// <param name="reason"></param>
        /// <returns></returns>
        public LockReason GetReasons(LockReason reason)
        {
            return m_reasons & reason;
        }
    }
}
