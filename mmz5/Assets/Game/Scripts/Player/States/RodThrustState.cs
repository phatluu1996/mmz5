using UnityEngine;

namespace MMZ5
{
    /// <summary>
    /// A rod thrust with the feet planted. Another press of the rod's button goes on to the next
    /// step of its chain; a charged thrust has no chain and may throw the hero.
    /// </summary>
    public sealed class RodThrustState : PlayerState
    {
        /// <summary>Where the rod points.</summary>
        RodAim aim;

        /// <summary>Step of the chain being played.</summary>
        int step;

        /// <summary>True for the charged attack.</summary>
        bool charged;

        /// <summary>True once the charged attack has had its chance to throw the hero.</summary>
        bool kicked;

        /// <summary>True when the button was pressed again during this step.</summary>
        bool pressedAgain;

        /// <inheritdoc/>
        public RodThrustState(PlayerController player) : base(player) { }

        /// <summary>The rod in use.</summary>
        public WeaponKind Weapon { get; private set; }

        /// <summary>Chooses the thrust. Call before changing to this state.</summary>
        /// <param name="weapon">The rod.</param>
        /// <param name="newAim">Where it points.</param>
        /// <param name="isCharged">True for the charged attack.</param>
        public void Begin(WeaponKind weapon, RodAim newAim, bool isCharged)
        {
            Weapon = weapon;
            aim = newAim;
            charged = isCharged;
            step = 0;
        }

        /// <inheritdoc/>
        public override void Enter()
        {
            P.DashMomentum = false;
            P.Velocity.x = 0f;
            kicked = pressedAgain = false;
            P.Show(Clip(), true);
        }

        /// <inheritdoc/>
        public override void Tick(float dt)
        {
            // Whatever a recoil gave wears off; a plain thrust stands still.
            P.Velocity.x = Mathf.MoveTowards(P.Velocity.x, 0f, Tune.rodRecoilFriction * dt);
            if (P.Motor.Grounded) P.StickToGround(dt);
            else P.ApplyGravity(dt);

            if (charged) Kick();
            else if (Chain()) return;
            if (Machine.Current == this && P.Animator.Finished) P.Recover();
        }

        /// <summary>The animation of the step in progress.</summary>
        SpriteClip Clip()
        {
            var rod = P.Visuals.RodOf(Weapon);
            var set = charged ? rod.chargedGround : rod.ground[step];
            return set.Exactly(set.Nearest(aim));
        }

        /// <summary>Lets the charged attack throw the hero once, when the rod is fully out.</summary>
        void Kick()
        {
            if (kicked || P.Animator.Progress < Tune.rodKickPoint) return;
            kicked = true;
            var set = P.Visuals.RodOf(Weapon).chargedGround;
            P.Weapons.Kick.Recoil(Weapon, set.Nearest(aim));
        }

        /// <summary>Goes on to the next step of the chain when the button was pressed again.</summary>
        /// <returns>True when a new step started.</returns>
        bool Chain()
        {
            var rod = P.Visuals.RodOf(Weapon);
            if (step + 1 >= rod.ground.Length) return false;
            // A press at any time during the thrust is remembered, as in the original.
            pressedAgain |= P.Weapons.TakePress(Weapon);
            if (!pressedAgain || P.Animator.Progress < rod.chainPoint) return false;
            pressedAgain = false;
            step++;
            // A rod that grows keeps its line; one that strikes again may be pointed anew.
            if (!rod.chainKeepsAim)
            {
                P.Face(P.Intent.MoveX);
                aim = P.Weapons.Kick.ReadAim();
            }
            P.Show(Clip(), true);
            return true;
        }
    }
}
