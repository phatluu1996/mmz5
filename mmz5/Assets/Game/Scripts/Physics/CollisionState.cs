using UnityEngine;

namespace MMZ5
{
    /// <summary>What a character touched during its last move. Adapted from Sebastian Lague (MIT).</summary>
    public struct CollisionState
    {
        /// <summary>Contacts on each side.</summary>
        public bool Above, Below, Left, Right;

        /// <summary>True while walking up a slope.</summary>
        public bool Climbing;

        /// <summary>True while walking down a slope.</summary>
        public bool Descending;

        /// <summary>True while sliding down ground too steep to stand on.</summary>
        public bool SlidingDown;

        /// <summary>Slope of the ground now and on the previous move, in degrees.</summary>
        public float SlopeAngle, PreviousSlopeAngle;

        /// <summary>Displacement requested before any correction.</summary>
        public Vector2 Requested;

        /// <summary>Direction of the last horizontal move: -1 or 1.</summary>
        public int Direction;

        /// <summary>Clears contacts before a new move.</summary>
        /// <param name="requested">Displacement about to be attempted.</param>
        public void Begin(Vector2 requested)
        {
            Above = Below = Left = Right = false;
            Climbing = Descending = SlidingDown = false;
            PreviousSlopeAngle = SlopeAngle;
            SlopeAngle = 0f;
            Requested = requested;
            if (requested.x != 0f) Direction = requested.x > 0f ? 1 : -1;
            else if (Direction == 0) Direction = 1;
        }
    }
}
