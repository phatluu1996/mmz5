using System;
using UnityEngine;

namespace MMZ5
{
    /// <summary>The animations of one rod: a thrust for each posture and aim, and the charged attack.</summary>
    [Serializable]
    public sealed class RodVisuals
    {
        [Tooltip("Thrusts with the feet on the ground. Each entry is one step of the chain: the next press plays the next entry.")]
        public AimSet<SpriteClip>[] ground = new AimSet<SpriteClip>[0];

        [Tooltip("True when the chain is one thrust reaching further, so it keeps its aim; false when each step is a new thrust.")]
        public bool chainKeepsAim;

        [Tooltip("Share of a ground thrust that must have played before a press made during it starts the next step.")]
        [Range(0f, 1f)] public float chainPoint = 0.5f;

        [Tooltip("Thrusts in the air.")]
        public AimSet<SpriteClip> air = new AimSet<SpriteClip>();

        [Tooltip("Thrust while sliding down a wall, away from it.")]
        public SpriteClip wall;

        [Tooltip("Thrust while holding a ladder.")]
        public SpriteClip ladder;

        [Tooltip("Charged attack with the feet on the ground.")]
        public AimSet<SpriteClip> chargedGround = new AimSet<SpriteClip>();

        [Tooltip("Charged attack in the air.")]
        public AimSet<SpriteClip> chargedAir = new AimSet<SpriteClip>();

        [Tooltip("Charged attack while sliding down a wall.")]
        public SpriteClip chargedWall;

        [Tooltip("Charged attack while holding a ladder.")]
        public SpriteClip chargedLadder;
    }
}
