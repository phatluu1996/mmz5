using UnityEngine;

namespace MMZ5
{
    /// <summary>Which clip to show for each action. Swap this asset to swap the hero's art.</summary>
    [CreateAssetMenu(menuName = "MMZ5/Player Visuals")]
    public sealed class PlayerVisuals : ScriptableObject
    {
        [Header("Ground")]
        public SpriteClip idle;

        [Tooltip("Replaces idle when health is low.")]
        public SpriteClip lowHealthIdle;

        public SpriteClip run;
        public SpriteClip crouch;
        public SpriteClip dash;

        [Tooltip("Played once when a dash ends. Any input cuts it short.")]
        public SpriteClip dashEnd;

        [Header("Air")]
        public SpriteClip jump;
        public SpriteClip fall;

        [Tooltip("Played once on touching down. Any input cuts it short.")]
        public SpriteClip land;

        [Header("Wall")]
        public SpriteClip wallSlide;
        public SpriteClip wallJump;

        [Tooltip("Jumping off a wall while dash is held.")]
        public SpriteClip wallDashJump;

        [Tooltip("Turning away from the wall after a plain wall jump, before the ordinary jump pose.")]
        public SpriteClip wallTurn;

        [Header("Ladder")]
        public SpriteClip climb;

        [Tooltip("Stepping onto a ladder from the floor above it.")]
        public SpriteClip ladderEnter;

        [Tooltip("Stepping off the top of a ladder.")]
        public SpriteClip ladderExit;

        [Header("Travel")]
        [Tooltip("Walking into a doorway. Played backwards when coming out.")]
        public SpriteClip enterDoor;

        [Tooltip("Teleporting away. Played backwards when arriving.")]
        public SpriteClip teleport;

        [Header("Damage")]
        public SpriteClip hurt;

        [Tooltip("Defeat. Also shown while paralysed.")]
        public SpriteClip death;

        [Header("Z-Saber")]
        [Tooltip("Swings of the grounded combo, in order.")]
        public AttackMove[] groundCombo = new AttackMove[0];

        [Tooltip("Single swings for the postures that have their own. Standing uses the combo; a posture left empty on the ground falls back to it.")]
        public PostureSet<AttackMove> saberSlash = new PostureSet<AttackMove>();

        [Tooltip("Fully charged swings. The standing one also serves running and dashing.")]
        public PostureSet<AttackMove> saberCharged = new PostureSet<AttackMove>();

        [Tooltip("Blade drawn over the hero during the running slash.")]
        public SpriteClip runSlashBlade;

        [Tooltip("Where the blade's hilt sits on each sprite of the running slash.")]
        public HandGrip[] runSlashGrips = new HandGrip[0];

        [Header("Buster Shot")]
        [Tooltip("Shooting pose for each posture. The running one must have the shape of the run clip.")]
        public PostureSet<SpriteClip> busterShot = new PostureSet<SpriteClip>();

        [Tooltip("Where a shot appears for each posture: units forward and up from the feet.")]
        public PostureSet<Vector2> busterMuzzle = new PostureSet<Vector2>();

        [Tooltip("The gun drawn in the hero's hand while shooting: the flash of a shot first, the gun at rest last.")]
        public SpriteClip busterGun;

        [Tooltip("Where the gun sits on each sprite of the shooting poses. Sprites without a grip show no gun.")]
        public HandGrip[] busterGrips = new HandGrip[0];

        [Header("Rods")]
        [Tooltip("Animations of the Triple Rod.")]
        public RodVisuals tripleRod = new RodVisuals();

        [Tooltip("Animations of the Recoil Rod.")]
        public RodVisuals recoilRod = new RodVisuals();

        /// <summary>The animations of a rod, or null for a weapon that is not one.</summary>
        public RodVisuals RodOf(WeaponKind weapon) =>
            weapon == WeaponKind.TripleRod ? tripleRod : weapon == WeaponKind.RecoilRod ? recoilRod : null;
    }
}
