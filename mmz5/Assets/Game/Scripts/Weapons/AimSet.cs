using System;
using UnityEngine;

namespace MMZ5
{
    /// <summary>One thing of a kind, such as an animation, for each way a rod can be pointed.</summary>
    /// <typeparam name="T">What is stored per aim.</typeparam>
    [Serializable]
    public sealed class AimSet<T> where T : UnityEngine.Object
    {
        [Tooltip("Pointed straight ahead.")]
        public T forward;

        [Tooltip("Pointed ahead and up.")]
        public T upForward;

        [Tooltip("Pointed straight up.")]
        public T up;

        [Tooltip("Pointed ahead and down.")]
        public T downForward;

        [Tooltip("Pointed straight down.")]
        public T down;

        /// <summary>The entry stored for exactly this aim, or null.</summary>
        public T Exactly(RodAim aim)
        {
            switch (aim)
            {
                case RodAim.UpForward: return upForward;
                case RodAim.Up: return up;
                case RodAim.DownForward: return downForward;
                case RodAim.Down: return down;
                default: return forward;
            }
        }

        /// <summary>
        /// The nearest aim this set has an entry for: a missing straight up or down becomes the diagonal,
        /// and a missing diagonal becomes straight ahead.
        /// </summary>
        public RodAim Nearest(RodAim aim)
        {
            if (Exactly(aim) != null) return aim;
            if (aim == RodAim.Up && upForward != null) return RodAim.UpForward;
            if (aim == RodAim.Down && downForward != null) return RodAim.DownForward;
            if (aim == RodAim.UpForward && up != null) return RodAim.Up;
            if (aim == RodAim.DownForward && down != null) return RodAim.Down;
            return RodAim.Forward;
        }
    }
}
