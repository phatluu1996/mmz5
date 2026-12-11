using UnityEngine;

namespace MMZ5
{
    /// <summary>
    /// Every number that shapes how the hero feels. 1 unit = 16 pixels.
    /// Defaults follow measurements of the original GBA games; see D-015 in DECISION.md.
    /// </summary>
    [CreateAssetMenu(menuName = "MMZ5/Player Tuning")]
    public sealed class PlayerTuning : ScriptableObject
    {
        [Header("Ground")]
        [Tooltip("Running speed in units per second. Original: 2 pixels per frame.")]
        public float runSpeed = 7.5f;

        [Tooltip("Seconds to reach running speed. 0 is instant.")]
        [Min(0f)] public float accelerationTime = 0f;

        [Tooltip("Dashing speed in units per second. Original: 3.5 pixels per frame.")]
        public float dashSpeed = 13.125f;

        [Tooltip("Longest dash in seconds. Original: 29 frames.")]
        public float dashTime = 29f / 60f;

        [Header("Air")]
        [Tooltip("Height of a full jump in units. Original: about 50 pixels.")]
        [Min(0.1f)] public float jumpHeight = 3.125f;

        [Tooltip("Seconds to reach the top of a full jump. Original: 20 frames.")]
        [Min(0.05f)] public float timeToApex = 20f / 60f;

        [Tooltip("Fastest falling speed. Original: 7 pixels per frame.")]
        public float maxFall = 26.25f;

        [Tooltip("Share of upward speed kept when jump is released early. Original: none.")]
        [Range(0f, 1f)] public float jumpCut = 0f;

        [Tooltip("Seconds into a jump when pressing dash still makes it a dash jump. Original: 5 frames.")]
        public float lateDashTime = 5f / 60f;

        [Header("Wall")]
        [Tooltip("Speed while sliding down a wall. Original: 1.5 pixels per frame.")]
        public float wallSlideSpeed = 5.625f;

        [Tooltip("Upward speed when jumping off a wall. Original: 4.75 pixels per frame.")]
        public float wallJumpSpeed = 17.8125f;

        [Tooltip("Seconds a wall jump carries the hero away with no steering, while jump is held. Original: 7 frames.")]
        public float wallPushTime = 7f / 60f;

        [Tooltip("Speed away from the wall during a plain wall jump. The original uses run speed; the owner asked for a little more.")]
        public float wallJumpPushSpeed = 8.25f;

        [Tooltip("Speed away from the wall during a wall jump with dash held. Original: dash speed, 3.5 pixels per frame. Afterwards the hero steers at dash speed.")]
        public float wallDashJumpPushSpeed = 13.125f;

        [Tooltip("Seconds a plain wall jump waits before it starts pushing away from the wall. 1 frame, so the push starts on the 2nd. 0 pushes at once.")]
        [Min(0f)] public float wallJumpPushDelay = 1f / 60f;

        [Tooltip("The same wait, in seconds, for the wall jump with dash held.")]
        [Min(0f)] public float wallDashJumpPushDelay = 1f / 60f;

        [Tooltip("Seconds at the start of a plain wall jump when releasing or pressing jump and the direction keys do nothing. 0 turns it off.")]
        [Min(0f)] public float wallJumpInputLock = 0.033f;

        [Tooltip("The same lock, in seconds, for the wall jump with dash held. 0 turns it off.")]
        [Min(0f)] public float wallDashJumpInputLock = 0.033f;

        [Tooltip("How far the body steps off the wall when a plain kick starts from a slide. Original: the collision box changes shape and leaves 5.5 pixels.")]
        public float wallKickGap = 5.5f / 16f;

        [Tooltip("How near a wall must be, in units, for a jump press in the air to kick off it. 2 pixels; the original allows 8.")]
        public float wallKickReach = 2f / 16f;

        [Header("Forgiveness")]
        [Tooltip("Seconds after leaving an edge when a jump still works.")]
        public float coyoteTime = 0.08f;

        [Tooltip("Seconds an early press is remembered.")]
        public float inputBuffer = 0.1f;

        [Header("Crouch and ladder")]
        [Tooltip("Height of the collision box while crouching.")]
        [Min(0.1f)] public float crouchHeight = 1f;

        [Tooltip("Climbing speed on ladders. Estimate: 1.5 pixels per frame.")]
        public float climbSpeed = 5.625f;

        [Tooltip("Share of the body that rises above the top of a ladder before the hero steps off it. Stepping on from above starts at the same height.")]
        [Range(0f, 1f)] public float ladderTopShare = 1f / 3f;

        [Header("Damage")]
        [Tooltip("At or below this many hit points the hero looks worn out.")]
        public int lowHealth = 4;

        [Tooltip("Speed of being pushed back by a hit. Original: 1 pixel per frame.")]
        public float knockbackSpeed = 3.75f;

        [Tooltip("Seconds without control after a hit. Estimate.")]
        public float hurtTime = 0.4f;

        [Tooltip("Seconds of safety after regaining control. Estimate.")]
        public float invincibleTime = 1.5f;

        [Tooltip("Seconds between defeat and coming back. Estimate.")]
        public float deathTime = 2f;

        [Header("Weapons")]
        [Tooltip("Seconds an attack button is held for half a charge. Original: 40 frames.")]
        public float semiChargeTime = 40f / 60f;

        [Tooltip("Seconds an attack button is held for a full charge. Original: 120 frames.")]
        public float fullChargeTime = 2f;

        [Tooltip("Seconds an attack button is held before the charge glow appears. Estimate.")]
        public float chargeGlowDelay = 0.3f;

        [Tooltip("Speed of a plain shot. Original: 4.75 pixels per frame.")]
        public float shotSpeed = 17.8125f;

        [Tooltip("Speed of a half charged shot. Original: 6 pixels per frame.")]
        public float semiShotSpeed = 22.5f;

        [Tooltip("Speed of a fully charged shot. Original: 7 pixels per frame.")]
        public float fullShotSpeed = 26.25f;

        [Tooltip("Most shots flying at once, charged ones included. Original: 3.")]
        [Min(1)] public int maxShots = 3;

        [Tooltip("Seconds before the next shot is accepted. Original: about 6 frames.")]
        public float shotInterval = 0.1f;

        [Tooltip("Seconds the shooting pose lasts after a shot. Original: about 24 frames.")]
        public float shootPoseTime = 0.4f;

        [Tooltip("Seconds a shot flies before it disappears. Estimate, about one screen.")]
        public float shotLife = 1f;

        [Tooltip("Seconds a dash slash takes to slow from dash speed to run speed. Original: 16 frames.")]
        public float dashSlashSlideTime = 16f / 60f;

        [Header("Rods")]
        [Tooltip("Share of a charged thrust at which the rod is fully out and can throw the hero. Zero 3: frame 8 of 28.")]
        [Range(0f, 1f)] public float rodKickPoint = 8f / 28f;

        [Tooltip("How far past the body a rod's tip reaches, for pushing off things, in units. Zero 3: about 40 pixels below the feet.")]
        public float rodReach = 2.5f;

        [Tooltip("Speed at which a charged Recoil Rod thrust ahead or up throws the hero back from what it met. Zero 3 has no such push, so this is 0.")]
        [Min(0f)] public float recoilPushSpeed = 0f;

        [Tooltip("Upward speed when a charged Recoil Rod thrust straight down meets the ground, or an enemy in the air. Zero 3: 7 pixels per frame, against 5 for a jump.")]
        public float recoilLaunchSpeed = 26.25f;

        [Tooltip("How fast the push of a recoil wears off while standing, in units per second squared.")]
        public float rodRecoilFriction = 40f;

        [Tooltip("Upward speed after the Triple Rod, pointed straight down in the air, meets an enemy.")]
        public float tripleRodBounceSpeed = 16f;

        [Header("Doors")]
        [Tooltip("Seconds out of sight between two doors.")]
        public float doorTravelTime = 0.25f;

        /// <summary>Downward acceleration that gives the chosen jump.</summary>
        public float Gravity => 2f * jumpHeight / (timeToApex * timeToApex);

        /// <summary>Upward speed that gives the chosen jump.</summary>
        public float JumpSpeed => Gravity * timeToApex;
    }
}
