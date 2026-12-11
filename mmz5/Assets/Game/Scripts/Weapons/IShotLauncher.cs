using UnityEngine;

namespace MMZ5
{
    /// <summary>Puts the hero's shots into the world.</summary>
    public interface IShotLauncher
    {
        /// <summary>Fires a shot unless too many are already flying.</summary>
        /// <param name="level">Charge the shot was released with.</param>
        /// <param name="origin">Where the shot appears.</param>
        /// <param name="direction">-1 for left, 1 for right.</param>
        /// <returns>True when a shot was fired.</returns>
        bool TryFire(ChargeLevel level, Vector2 origin, int direction);
    }
}
