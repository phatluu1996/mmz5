using System;
using UnityEngine;

namespace MMZ5
{
    /// <summary>One value for each posture, such as the shooting animation that fits it.</summary>
    /// <typeparam name="T">What is kept per posture.</typeparam>
    [Serializable]
    public sealed class PostureSet<T>
    {
        [Tooltip("Standing still.")]
        public T stand;

        [Tooltip("Running.")]
        public T run;

        [Tooltip("Crouching.")]
        public T crouch;

        [Tooltip("Dashing on the ground.")]
        public T dash;

        [Tooltip("In the air, moving up.")]
        public T rise;

        [Tooltip("In the air, moving down.")]
        public T fall;

        [Tooltip("Sliding down a wall. Drawn facing the wall, acting away from it.")]
        public T wall;

        [Tooltip("On a ladder.")]
        public T ladder;

        /// <summary>The value for a posture, or the default when it has none.</summary>
        public T For(Posture posture)
        {
            switch (posture)
            {
                case Posture.Stand: return stand;
                case Posture.Run: return run;
                case Posture.Crouch: return crouch;
                case Posture.Dash: return dash;
                case Posture.Rise: return rise;
                case Posture.Fall: return fall;
                case Posture.Wall: return wall;
                case Posture.Ladder: return ladder;
                default: return default;
            }
        }
    }
}
