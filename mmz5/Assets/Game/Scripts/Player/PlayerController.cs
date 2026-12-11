using System;
using UnityEngine;

namespace MMZ5
{
    /// <summary>Owns what the hero's states share. The behaviour itself lives in the states.</summary>
    public sealed class PlayerController : MonoBehaviour
    {
        /// <summary>Seconds one-way platforms are ignored when dropping through.</summary>
        const float DropTime = 0.18f;

        /// <summary>How far from a ladder's centre it can still be grabbed.</summary>
        const float LadderReach = 0.5f;

        [Tooltip("Movement numbers.")]
        [SerializeField] PlayerTuning tuning;

        [Tooltip("Animations and attacks.")]
        [SerializeField] PlayerVisuals visuals;

        [Tooltip("Shows the hero's sprite.")]
        [SerializeField] SpriteAnimator animator;

        [Tooltip("Appear by teleporting in when the scene starts.")]
        [SerializeField] bool arriveByTeleport;

        /// <summary>Recent presses.</summary>
        readonly ActionBuffer buffer = new ActionBuffer();

        /// <summary>Reused query results, to avoid allocations.</summary>
        readonly Collider2D[] overlaps = new Collider2D[8];

        /// <summary>Seconds left of dropping through a platform.</summary>
        float dropTimer;

        /// <summary>Seconds left in which hits are ignored after being hurt.</summary>
        float invincible;

        /// <summary>True when the animation the state asked for plays backwards.</summary>
        bool baseReversed;

        /// <summary>Seconds since the state asked for its animation, so it can go on underneath a weapon animation.</summary>
        float baseAge;

        /// <summary>Where the hero started, and returns to.</summary>
        Vector3 spawnPoint;

        /// <summary>Raised when the hero touches down from the air or a wall.</summary>
        public event Action Landed;

        /// <summary>Raised at the end of every step, with its length in seconds.</summary>
        public event Action<float> Stepped;

        /// <summary>Current speed in units per second.</summary>
        public Vector2 Velocity;

        /// <summary>Movement numbers.</summary>
        public PlayerTuning Tuning => tuning;

        /// <summary>Animations and attacks.</summary>
        public PlayerVisuals Visuals => visuals;

        /// <summary>Shows the hero's sprite.</summary>
        public SpriteAnimator Animator => animator;

        /// <summary>Moves the hero through the level.</summary>
        public ICharacterMotor Motor { get; private set; }

        /// <summary>The hero's hit points, or null when he has none.</summary>
        public Health Health { get; private set; }

        /// <summary>Deals the hero's sword damage.</summary>
        public MeleeHitbox Blade { get; private set; }

        /// <summary>The hero's sword and gun.</summary>
        public PlayerWeapons Weapons { get; private set; }

        /// <summary>Runs the hero's states.</summary>
        public StateMachine Machine { get; private set; }

        /// <summary>Where intent comes from. Replace it to script the hero.</summary>
        public IIntentSource Source { get; set; }

        /// <summary>Standing and running.</summary>
        public GroundState Ground { get; private set; }

        /// <summary>Jumping and falling.</summary>
        public AirState Air { get; private set; }

        /// <summary>Dashing on the ground.</summary>
        public DashState Dash { get; private set; }

        /// <summary>Sliding down a wall.</summary>
        public WallSlideState WallSlide { get; private set; }

        /// <summary>Grounded sword combo.</summary>
        public ComboState Combo { get; private set; }

        /// <summary>A sword swing that takes control: charged on the ground, or out of a dash.</summary>
        public GroundSlashState GroundSlash { get; private set; }

        /// <summary>Thrusting a rod with the feet planted.</summary>
        public RodThrustState RodThrust { get; private set; }

        /// <summary>Crouching.</summary>
        public CrouchState Crouch { get; private set; }

        /// <summary>On a ladder.</summary>
        public ClimbState Climb { get; private set; }

        /// <summary>Walking through a doorway.</summary>
        public EnterDoorState EnterDoor { get; private set; }

        /// <summary>Teleporting in or out.</summary>
        public TeleportState Teleport { get; private set; }

        /// <summary>Knocked back by a hit.</summary>
        public HurtState Hurt { get; private set; }

        /// <summary>Defeated or paralysed.</summary>
        public DownState Down { get; private set; }

        /// <summary>Intent for the current step.</summary>
        public PlayerIntent Intent { get; private set; }

        /// <summary>The animation the current state asked for, which a weapon animation may be covering.</summary>
        public SpriteClip BasePose { get; private set; }

        /// <summary>What the body is doing, for picking weapon animations.</summary>
        public Posture Posture => Machine.Current is PlayerState state ? state.Posture : Posture.None;

        /// <summary>-1 for left, 1 for right.</summary>
        public int Facing { get; private set; } = 1;

        /// <summary>True while dash speed carries through a jump.</summary>
        public bool DashMomentum { get; set; }

        /// <summary>Height of the collision box when standing.</summary>
        public float StandHeight { get; private set; }

        /// <summary>Horizontal speed available in the air.</summary>
        public float AirSpeed => DashMomentum ? tuning.dashSpeed : tuning.runSpeed;

        /// <summary>True while hits are ignored after being hurt.</summary>
        public bool Invincible => invincible > 0f;

        /// <summary>True when few hit points are left.</summary>
        public bool LowHealth => Health != null && !Health.Dead && Health.Current <= tuning.lowHealth;

        void Awake() => Initialize();

        void FixedUpdate() => Step(Time.fixedDeltaTime);

        void OnDestroy()
        {
            if (Health != null) Health.Damaged -= OnDamaged;
        }

        /// <summary>Supplies data when the hero is built from code.</summary>
        public void Configure(PlayerTuning newTuning, PlayerVisuals newVisuals, SpriteAnimator newAnimator, bool teleportIn = false)
        {
            tuning = newTuning;
            visuals = newVisuals;
            animator = newAnimator;
            arriveByTeleport = teleportIn;
        }

        /// <summary>Creates the states and starts the hero off.</summary>
        public void Initialize()
        {
            Motor = GetComponent<ICharacterMotor>();
            Source ??= GetComponent<IIntentSource>();
            if (Health != null) Health.Damaged -= OnDamaged;
            Health = GetComponent<Health>();
            if (Health != null) Health.Damaged += OnDamaged;
            StandHeight = Motor.Height;
            spawnPoint = transform.position;

            Blade = new MeleeHitbox(Team.Player);
            Machine = new StateMachine();
            Weapons = new PlayerWeapons(this) { Launcher = GetComponent<IShotLauncher>() };
            Ground = new GroundState(this);
            Air = new AirState(this);
            Dash = new DashState(this);
            WallSlide = new WallSlideState(this);
            Combo = new ComboState(this);
            GroundSlash = new GroundSlashState(this);
            RodThrust = new RodThrustState(this);
            Crouch = new CrouchState(this);
            Climb = new ClimbState(this);
            EnterDoor = new EnterDoorState(this);
            Teleport = new TeleportState(this);
            Hurt = new HurtState(this);
            Down = new DownState(this);

            if (arriveByTeleport) TeleportIn();
            else Machine.Change(Air);
        }

        /// <summary>Advances the hero by one step.</summary>
        /// <param name="dt">Step length in seconds.</param>
        public void Step(float dt)
        {
            Intent = Source != null ? Source.Consume() : default;
            buffer.Update(Intent.Pressed, tuning.inputBuffer, dt);
            dropTimer -= dt;
            invincible -= dt;
            if (Health != null) Health.Invulnerable = Invincible || ((PlayerState)Machine.Current).Untouchable;
            Motor.IgnoreOneWay = dropTimer > 0f;

            Weapons.Tick(dt);
            Machine.Tick(dt);
            Motor.Move(Velocity * dt);
            if (Motor.HitCeiling) Velocity.y = 0f;
            Machine.LateTick(dt);
            Weapons.LateTick();
            baseAge += dt;

            animator.Face(Facing);
            animator.Tick(dt);
            Stepped?.Invoke(dt);
        }

        /// <summary>Uses up a recent press of a button.</summary>
        public bool Take(Press button) => buffer.Take(button);

        /// <summary>Turns the hero. Zero keeps the current direction.</summary>
        public void Face(int direction)
        {
            if (direction != 0) Facing = direction;
        }

        /// <summary>Shows an animation, unless a weapon animation covers it for now.</summary>
        public void Show(SpriteClip clip, bool restart = false, bool reverse = false)
        {
            if (clip == null) return;
            if (restart || clip != BasePose || reverse != baseReversed) baseAge = 0f;
            BasePose = clip;
            baseReversed = reverse;
            if (Weapons.Covering)
            {
                if (Posture != Posture.None) return;
                // A state that allows no weapon owns the animation outright.
                Weapons.Drop();
            }
            animator.Play(clip, restart, reverse);
        }

        /// <summary>Brings back the animation the state asked for, as far along as if it had never been covered.</summary>
        public void ResumeBase() => animator.Resume(BasePose, baseAge, baseReversed);

        /// <summary>Adds gravity, up to the fastest falling speed.</summary>
        public void ApplyGravity(float dt) =>
            Velocity.y = Mathf.Max(Velocity.y - tuning.Gravity * dt, -tuning.maxFall);

        /// <summary>Presses the hero down a little, so it keeps contact with floors and slopes.</summary>
        public void StickToGround(float dt) => Velocity.y = -tuning.Gravity * dt;

        /// <summary>Changes horizontal speed, at once unless the tuning asks for acceleration.</summary>
        /// <param name="target">Wanted speed in units per second.</param>
        /// <param name="dt">Step length in seconds.</param>
        public void Accelerate(float target, float dt)
        {
            float step = tuning.accelerationTime > 0f ? tuning.runSpeed / tuning.accelerationTime * dt : float.PositiveInfinity;
            Velocity.x = Mathf.MoveTowards(Velocity.x, target, step);
        }

        /// <summary>Leaves the ground or a wall with the given speed.</summary>
        public void Jump(float speedX, float speedY)
        {
            Velocity = new Vector2(speedX, speedY);
            Machine.Change(Air);
            Air.BeginJump();
        }

        /// <summary>Touches down from the air or a wall.</summary>
        public void Land()
        {
            Machine.Change(Ground);
            Ground.PlayOnce(visuals.land);
            Landed?.Invoke();
        }

        /// <summary>Starts falling after running off an edge.</summary>
        public void WalkOffEdge()
        {
            Machine.Change(Air);
            Air.AllowCoyote();
        }

        /// <summary>Starts falling through a one-way platform.</summary>
        public void DropThrough()
        {
            dropTimer = DropTime;
            Motor.IgnoreOneWay = true;
            Machine.Change(Air);
        }

        /// <summary>Goes back to standing or falling, whichever fits.</summary>
        public void Recover() => Machine.Change(Motor.Grounded ? (State)Ground : Air);

        /// <summary>Walks into a door when up was pressed, or takes hold of a ladder.</summary>
        /// <returns>True when the state changed.</returns>
        public bool TryUseSurroundings()
        {
            if (Take(Press.Up))
            {
                var door = FindAt<Door>(Vector2.up);
                if (door != null && door.Destination != null)
                {
                    EnterDoor.Target = door;
                    Machine.Change(EnterDoor);
                    return true;
                }
            }
            return TryGrabLadder();
        }

        /// <summary>Takes hold of a ladder: up at its foot or in the air, down when standing on its top.</summary>
        /// <returns>True when the state changed.</returns>
        public bool TryGrabLadder()
        {
            if (Intent.MoveY == 0) return false;
            bool fromTop = Intent.MoveY < 0;
            if (fromTop && !Motor.Grounded) return false;

            var ladder = FindAt<Ladder>(fromTop ? Vector2.down * 0.3f : Vector2.up * 0.5f);
            if (ladder == null || Mathf.Abs(ladder.X - transform.position.x) > LadderReach) return false;
            float feet = transform.position.y;
            if (fromTop ? Mathf.Abs(feet - ladder.Top) > 0.1f : feet > ladder.Top - 0.1f) return false;

            Climb.Target = ladder;
            Climb.FromTop = fromTop;
            Machine.Change(Climb);
            return true;
        }

        /// <summary>Teleports away. The hero stays hidden until told to come back.</summary>
        /// <param name="whenGone">Called once the hero has vanished.</param>
        public void TeleportOut(Action whenGone = null)
        {
            if (((PlayerState)Machine.Current).Untouchable) return;
            Teleport.Depart(whenGone);
            Machine.Change(Teleport);
        }

        /// <summary>Appears where the hero stands by teleporting in.</summary>
        public void TeleportIn()
        {
            Teleport.Arrive();
            Machine.Change(Teleport);
        }

        /// <summary>Teleports in at the starting point.</summary>
        public void ReturnToSpawn()
        {
            transform.position = spawnPoint;
            Velocity = Vector2.zero;
            TeleportIn();
        }

        /// <summary>Comes back at the starting point with full health.</summary>
        public void Respawn()
        {
            if (Health != null) Health.Restore();
            invincible = 0f;
            ReturnToSpawn();
        }

        /// <summary>Leaves the hero helpless on the spot for a while.</summary>
        public void Paralyze(float seconds)
        {
            if (((PlayerState)Machine.Current).Untouchable) return;
            Down.Begin(seconds, false);
            Machine.Change(Down);
        }

        /// <summary>Finds something at a point measured from the feet.</summary>
        T FindAt<T>(Vector2 offset) where T : Component
        {
            var point = (Vector2)transform.position + offset;
            int count = Physics2D.OverlapPoint(point, new ContactFilter2D { useTriggers = true }, overlaps);
            for (int i = 0; i < count; i++)
            {
                var found = overlaps[i].GetComponentInParent<T>();
                if (found != null) return found;
            }
            return null;
        }

        /// <summary>Reacts to an accepted hit: knocked back, or defeated.</summary>
        void OnDamaged(DamageInfo info)
        {
            if (Health.Dead)
            {
                Down.Begin(tuning.deathTime, true);
                Machine.Change(Down);
                return;
            }
            invincible = tuning.hurtTime + tuning.invincibleTime;
            Hurt.Direction = info.Direction != 0 ? info.Direction : -Facing;
            Machine.Change(Hurt);
        }
    }
}
