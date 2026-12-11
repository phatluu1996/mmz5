using UnityEngine;

namespace MMZ5
{
    /// <summary>
    /// Turns the two attack buttons into slashes and shots, whatever the hero's body is doing.
    /// Attacks that leave the body free are shown as a cover: an animation laid over the one
    /// the current state asked for, which comes back when the cover ends.
    /// </summary>
    public sealed class PlayerWeapons
    {
        /// <summary>What kind of cover is showing.</summary>
        enum Cover { None, Shot, Slash, Rod }

        /// <summary>The hero.</summary>
        readonly PlayerController P;

        /// <summary>Charge of the main attack button.</summary>
        readonly ChargeMeter mainCharge = new ChargeMeter();

        /// <summary>Charge of the sub attack button.</summary>
        readonly ChargeMeter subCharge = new ChargeMeter();

        /// <summary>The cover in progress.</summary>
        Cover mode;

        /// <summary>The cover's animation, or null when the posture has none and the state's own shows.</summary>
        SpriteClip shown;

        /// <summary>The slash in progress, for its hit frames.</summary>
        AttackMove move;

        /// <summary>True while the slash in progress is a fully charged one.</summary>
        bool chargedSlash;

        /// <summary>Full length of the cover, in seconds.</summary>
        float coverLength;

        /// <summary>Posture the slash started in. Leaving it cuts the slash short.</summary>
        Posture began;

        /// <summary>Seconds left of the cover.</summary>
        float coverTimer;

        /// <summary>Seconds left before another shot is accepted.</summary>
        float refire;

        /// <summary>The rod whose thrust is the cover in progress.</summary>
        WeaponKind rod;

        /// <summary>Where that rod points.</summary>
        RodAim rodAim;

        /// <summary>The way that thrust goes: 1 right, -1 left.</summary>
        int rodFacing;

        /// <summary>True while that thrust is a charged one that has not thrown the hero yet.</summary>
        bool rodKickDue;

        /// <summary>Creates the weapons of a hero.</summary>
        public PlayerWeapons(PlayerController player)
        {
            P = player;
            Kick = new RodKick(player);
        }

        /// <summary>What the rods do to the hero's movement.</summary>
        public RodKick Kick { get; }

        /// <summary>Which weapon each button uses.</summary>
        public WeaponLoadout Loadout { get; } = new WeaponLoadout();

        /// <summary>Where shots go. Without one, the Buster Shot does nothing.</summary>
        public IShotLauncher Launcher { get; set; }

        /// <summary>True while a weapon animation is shown in place of the state's own.</summary>
        public bool Covering => shown != null;

        /// <summary>True while a shooting pose is showing, with the gun in hand.</summary>
        public bool Shooting => mode == Cover.Shot && shown != null;

        /// <summary>Shots fired so far, so that watchers can tell a new shot from a held pose.</summary>
        public int ShotsFired { get; private set; }

        /// <summary>Animation to draw over the hero, such as the blade of a running slash, or null.</summary>
        public SpriteClip Blade { get; private set; }

        /// <summary>Longest time either button has been charging, in seconds.</summary>
        public float ChargeTime => Mathf.Max(mainCharge.Held, subCharge.Held);

        /// <summary>The higher charge level of the two buttons.</summary>
        public ChargeLevel Charge
        {
            get
            {
                var a = mainCharge.Level(Tune.semiChargeTime, Tune.fullChargeTime);
                var b = subCharge.Level(Tune.semiChargeTime, Tune.fullChargeTime);
                return a > b ? a : b;
            }
        }

        /// <summary>The hero's numbers.</summary>
        PlayerTuning Tune => P.Tuning;

        /// <summary>The hero's animations.</summary>
        PlayerVisuals Visuals => P.Visuals;

        /// <summary>Reads the buttons. Runs before the hero's state.</summary>
        /// <param name="dt">Step length in seconds.</param>
        public void Tick(float dt)
        {
            coverTimer -= dt;
            refire -= dt;
            if (P.Take(Press.Swap))
            {
                Loadout.Swap();
                mainCharge.Reset();
                subCharge.Reset();
            }
            if (P.Take(Press.NextMain))
            {
                Loadout.NextMain();
                mainCharge.Reset();
            }
            if (P.Take(Press.NextSub))
            {
                Loadout.NextSub();
                subCharge.Reset();
            }
            Handle(Press.Attack, P.Intent.AttackHeld, mainCharge, Loadout.Main, dt);
            Handle(Press.SubAttack, P.Intent.SubAttackHeld, subCharge, Loadout.Sub, dt);
        }

        /// <summary>Keeps the cover in line with what the state did this step. Runs after the hero has moved.</summary>
        public void LateTick()
        {
            if (mode == Cover.None) return;
            var posture = P.Posture;
            if (posture == Posture.None) { Drop(); return; }
            if (coverTimer <= 0f) { Uncover(); return; }
            if (mode == Cover.Shot)
            {
                var clip = Visuals.busterShot.For(posture);
                if (clip != shown) SetShown(clip, posture);
                return;
            }
            if (!SameGroup(posture, began))
            {
                if (mode == Cover.Rod || !LandChargedSlash(posture)) Uncover();
                return;
            }
            if (mode == Cover.Rod)
            {
                MoveWithRod();
                return;
            }
            if (move.IsActive(P.Animator.Frame))
                P.Blade.Strike(P.transform.position, P.Facing, move.area, move.damage);
        }

        /// <summary>Uses up a recent press of the button that holds a weapon.</summary>
        public bool TakePress(WeaponKind weapon) =>
            (Loadout.Main == weapon && P.Take(Press.Attack)) || (Loadout.Sub == weapon && P.Take(Press.SubAttack));

        /// <summary>Forgets the cover without touching the animation, because a state has taken it over.</summary>
        public void Drop()
        {
            mode = Cover.None;
            shown = null;
            move = null;
            Blade = null;
        }

        /// <summary>Charges one button and acts on its presses and releases.</summary>
        void Handle(Press button, bool held, ChargeMeter meter, WeaponKind weapon, float dt)
        {
            // As in the original, nothing gathers while the weapon's own attack is still showing.
            if (Busy(weapon)) meter.Reset();
            var released = meter.Tick(held, dt, Tune.semiChargeTime, Tune.fullChargeTime);
            var posture = P.Posture;
            if (posture == Posture.None) return;
            if (released != ChargeLevel.None && Release(weapon, released, posture)) return;
            if (!CanStart(weapon) || !P.Take(button)) return;
            if (weapon == WeaponKind.ZSaber) Slash(posture, false);
            else if (weapon == WeaponKind.BusterShot) Fire(ChargeLevel.None, posture);
            else Thrust(weapon, posture, false);
        }

        /// <summary>Acts on a button let go with some charge.</summary>
        /// <returns>True when an attack came out.</returns>
        bool Release(WeaponKind weapon, ChargeLevel level, Posture posture)
        {
            if (weapon == WeaponKind.BusterShot) return Fire(level, posture);
            if (weapon != WeaponKind.ZSaber) return Thrust(weapon, posture, level == ChargeLevel.Full);
            // Half a charge is not enough for the sword: it swings as usual.
            return Slash(posture, level == ChargeLevel.Full);
        }

        /// <summary>True while a weapon's own attack is showing.</summary>
        bool Busy(WeaponKind weapon)
        {
            if (weapon == WeaponKind.BusterShot) return mode == Cover.Shot;
            if (weapon != WeaponKind.ZSaber)
                return (mode == Cover.Rod && rod == weapon) || (P.Machine.Current == P.RodThrust && P.RodThrust.Weapon == weapon);
            return mode == Cover.Slash || P.Machine.Current == P.Combo || P.Machine.Current == P.GroundSlash;
        }

        /// <summary>True when a weapon accepts a new press.</summary>
        bool CanStart(WeaponKind weapon) => weapon == WeaponKind.BusterShot ? refire <= 0f : !Busy(weapon);

        /// <summary>Swings the sword in the way that fits the posture.</summary>
        /// <returns>True when a swing started.</returns>
        bool Slash(Posture posture, bool charged)
        {
            var set = charged ? Visuals.saberCharged : Visuals.saberSlash;
            if (posture == Posture.Ladder) P.Face(P.Intent.MoveX);
            bool lowCeiling = posture == Posture.Crouch && !P.Motor.HasRoomFor(P.StandHeight);
            var fitting = set.For(posture);
            // A charged slash on the ground always plants the feet, as does any slash without its own animation.
            bool planted = posture == Posture.Stand
                || (charged && (posture == Posture.Run || posture == Posture.Dash))
                || (fitting == null && IsGrounded(posture) && !lowCeiling);
            if (planted) return SlashOnTheSpot(charged);
            if (fitting == null) return false;
            if (posture == Posture.Dash)
            {
                P.GroundSlash.Begin(fitting, true);
                P.Machine.Change(P.GroundSlash);
                return true;
            }
            mode = Cover.Slash;
            move = fitting;
            began = posture;
            Blade = posture == Posture.Run ? Visuals.runSlashBlade : null;
            coverTimer = coverLength = fitting.clip.loop && Blade != null ? Blade.Length : fitting.clip.Length;
            chargedSlash = charged;
            P.Blade.BeginSwing();
            SetShown(fitting.clip, posture);
            return true;
        }

        /// <summary>Thrusts a rod the way the player points it, in the way that fits the posture.</summary>
        /// <returns>True when a thrust started.</returns>
        bool Thrust(WeaponKind weapon, Posture posture, bool charged)
        {
            var visuals = Visuals.RodOf(weapon);
            var aim = Kick.ReadAim();
            if (IsGrounded(posture))
            {
                if (!P.Motor.HasRoomFor(P.StandHeight)) return false;
                var set = charged ? visuals.chargedGround : visuals.ground.Length > 0 ? visuals.ground[0] : null;
                if (set == null || set.forward == null) return false;
                P.RodThrust.Begin(weapon, aim, charged);
                P.Machine.Change(P.RodThrust);
                return true;
            }
            if (posture == Posture.Ladder) P.Face(P.Intent.MoveX);
            SpriteClip clip;
            if (IsAirborne(posture))
            {
                var set = charged ? visuals.chargedAir : visuals.air;
                aim = set.Nearest(aim);
                clip = set.Exactly(aim);
            }
            else
            {
                // On a wall or a ladder the rod only goes straight out.
                aim = RodAim.Forward;
                clip = posture == Posture.Wall
                    ? (charged ? visuals.chargedWall : visuals.wall)
                    : (charged ? visuals.chargedLadder : visuals.ladder);
            }
            if (clip == null) return false;
            mode = Cover.Rod;
            move = null;
            Blade = null;
            began = posture;
            rod = weapon;
            rodAim = aim;
            // On a wall the hero faces the wall and thrusts away from it.
            rodFacing = posture == Posture.Wall ? -P.Facing : P.Facing;
            rodKickDue = charged;
            chargedSlash = false;
            coverTimer = coverLength = clip.Length;
            SetShown(clip, posture);
            return true;
        }

        /// <summary>Lets the rod thrust in progress throw or bounce the hero.</summary>
        void MoveWithRod()
        {
            if (rodKickDue && coverTimer <= coverLength * (1f - Tune.rodKickPoint))
            {
                rodKickDue = false;
                Kick.Recoil(rod, rodAim, rodFacing);
            }
            if (rod == WeaponKind.TripleRod && rodAim == RodAim.Down && IsAirborne(began)) Kick.Bounce();
        }

        /// <summary>Carries a charged slash from the air on as the ground one, as far along as it was, when the hero lands.</summary>
        /// <returns>True when the slash went on.</returns>
        bool LandChargedSlash(Posture posture)
        {
            var ground = Visuals.saberCharged.stand;
            bool landed = posture == Posture.Stand || posture == Posture.Run;
            if (!chargedSlash || !IsAirborne(began) || !landed || ground == null) return false;
            P.GroundSlash.Begin(ground, false, Mathf.Clamp01(1f - coverTimer / coverLength));
            P.Machine.Change(P.GroundSlash);
            return true;
        }

        /// <summary>Starts a slash that holds the hero in place: the combo, or the charged ground slash.</summary>
        bool SlashOnTheSpot(bool charged)
        {
            var charge = Visuals.saberCharged.stand;
            if (charged && charge == null) return false;
            if (charged) P.GroundSlash.Begin(charge, false);
            else if (Visuals.groundCombo.Length == 0) return false;
            P.Machine.Change(charged ? (State)P.GroundSlash : P.Combo);
            return true;
        }

        /// <summary>Fires the Buster Shot and shows the pose that fits the posture.</summary>
        /// <returns>True when a shot was fired.</returns>
        bool Fire(ChargeLevel level, Posture posture)
        {
            if (Launcher == null) return false;
            if (posture == Posture.Ladder) P.Face(P.Intent.MoveX);
            // On a wall the hero faces the wall and shoots away from it.
            int direction = posture == Posture.Wall ? -P.Facing : P.Facing;
            var muzzle = Visuals.busterMuzzle.For(posture);
            var origin = (Vector2)P.transform.position + new Vector2(muzzle.x * direction, muzzle.y);
            if (!Launcher.TryFire(level, origin, direction)) return false;
            ShotsFired++;
            mode = Cover.Shot;
            move = null;
            Blade = null;
            coverTimer = Tune.shootPoseTime;
            refire = Tune.shotInterval;
            var clip = Visuals.busterShot.For(posture);
            // Every shot starts the pose again, except the looping ones, which keep their stride.
            if (clip == null || clip != shown) SetShown(clip, posture);
            else if (!clip.loop) P.Animator.Play(clip, true);
            return true;
        }

        /// <summary>Shows a cover animation, or the state's own when there is none for the posture.</summary>
        /// <param name="clip">Animation to show, or null.</param>
        /// <param name="posture">Posture the clip is for. Variants of the run and dash cycles keep the stride of the one showing.</param>
        void SetShown(SpriteClip clip, Posture posture)
        {
            if (clip == null)
            {
                if (shown == null) return;
                shown = null;
                P.ResumeBase();
                return;
            }
            bool keepStride = clip != P.Animator.Clip && SharesStride(P.Animator.Clip, posture);
            shown = clip;
            P.Animator.Paused = false;
            if (keepStride) P.Animator.Swap(clip);
            else P.Animator.Play(clip, true);
        }

        /// <summary>Ends the cover and brings back the state's animation.</summary>
        void Uncover()
        {
            bool covered = shown != null;
            Drop();
            if (covered) P.ResumeBase();
        }

        /// <summary>True when the clip showing is the cycle of a posture, or a weapon variant of it with the same stride.</summary>
        bool SharesStride(SpriteClip showing, Posture posture)
        {
            if (showing == null) return false;
            if (posture == Posture.Dash) return showing == Visuals.dash || showing == Visuals.busterShot.dash;
            if (posture != Posture.Run) return false;
            return showing == Visuals.run || showing == Visuals.busterShot.run
                || (Visuals.saberSlash.run != null && showing == Visuals.saberSlash.run.clip);
        }

        /// <summary>True for the postures that stand on the ground.</summary>
        static bool IsGrounded(Posture posture) =>
            posture == Posture.Stand || posture == Posture.Run || posture == Posture.Crouch || posture == Posture.Dash;

        /// <summary>True when a slash started in one posture may go on in the other.</summary>
        static bool SameGroup(Posture a, Posture b) => a == b || (IsAirborne(a) && IsAirborne(b));

        /// <summary>True for the two postures in the air.</summary>
        static bool IsAirborne(Posture posture) => posture == Posture.Rise || posture == Posture.Fall;
    }
}
