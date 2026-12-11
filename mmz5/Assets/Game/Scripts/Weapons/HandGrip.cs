using System;
using UnityEngine;

namespace MMZ5
{
    /// <summary>Where a weapon drawn as its own sprite sits in the hero's hand on one sprite of the body.</summary>
    [Serializable]
    public struct HandGrip
    {
        [Tooltip("Sprite of the hero this grip belongs to.")]
        public Sprite body;

        [Tooltip("Pivot of the weapon's sprite: units forward and up from the sprite's pivot.")]
        public Vector2 offset;

        [Tooltip("True when the weapon points against the way the hero faces, as on a wall.")]
        public bool reversed;
    }
}
