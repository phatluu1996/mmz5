using UnityEngine;

namespace MMZ5
{
    /// <summary>
    /// Moves an actor through the level and reports what it touched. Gameplay
    /// depends on this contract, so the collision code can be replaced freely.
    /// </summary>
    public interface ICharacterMotor
    {
        /// <summary>True when the last move ended standing on something.</summary>
        bool Grounded { get; }

        /// <summary>True when the last move was stopped by a ceiling.</summary>
        bool HitCeiling { get; }

        /// <summary>-1 or 1 when the last move was stopped by a wall, else 0.</summary>
        int WallSide { get; }

        /// <summary>True when standing only on a platform that can be dropped through.</summary>
        bool OnOneWay { get; }

        /// <summary>While true, one-way platforms do not stop the actor.</summary>
        bool IgnoreOneWay { get; set; }

        /// <summary>Height of the collision box, measured up from the feet.</summary>
        float Height { get; set; }

        /// <summary>Checks that nothing solid is in the way of growing to a height.</summary>
        bool HasRoomFor(float height);

        /// <summary>Moves by a displacement, stopping at obstacles.</summary>
        /// <param name="delta">Displacement in world units.</param>
        void Move(Vector2 delta);

        /// <summary>Checks for a wall right against one side.</summary>
        /// <param name="side">-1 for left, 1 for right.</param>
        bool TouchingWall(int side);

        /// <summary>Checks for a wall no farther than a distance from one side.</summary>
        /// <param name="side">-1 for left, 1 for right.</param>
        /// <param name="distance">How far to look, in units.</param>
        bool WallWithin(int side, float distance);
    }
}
