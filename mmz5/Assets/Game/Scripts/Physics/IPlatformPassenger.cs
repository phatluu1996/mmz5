using UnityEngine;

namespace MMZ5
{
    /// <summary>Anything a moving platform can carry or push.</summary>
    public interface IPlatformPassenger
    {
        /// <summary>Moves along with a platform, stopping at obstacles.</summary>
        /// <param name="delta">Displacement in world units.</param>
        /// <param name="standing">True when the passenger stands on the platform.</param>
        void Ride(Vector2 delta, bool standing);
    }
}
