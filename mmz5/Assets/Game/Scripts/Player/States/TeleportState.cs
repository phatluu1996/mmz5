using System;

namespace MMZ5
{
    /// <summary>Teleporting away, or arriving, which is the same animation backwards.</summary>
    public sealed class TeleportState : PlayerState
    {
        /// <summary>True when arriving, false when leaving.</summary>
        bool arriving;

        /// <summary>True once the hero has vanished.</summary>
        bool gone;

        /// <summary>Called once the hero has vanished.</summary>
        Action whenGone;

        /// <inheritdoc/>
        public TeleportState(PlayerController player) : base(player) { }

        /// <inheritdoc/>
        public override bool Untouchable => true;

        /// <summary>Makes the next entry an arrival.</summary>
        public void Arrive()
        {
            arriving = true;
            whenGone = null;
        }

        /// <summary>Makes the next entry a departure.</summary>
        /// <param name="then">Called once the hero has vanished.</param>
        public void Depart(Action then)
        {
            arriving = false;
            whenGone = then;
        }

        /// <inheritdoc/>
        public override void Enter()
        {
            gone = false;
            P.DashMomentum = false;
            P.Velocity.x = 0f;
            P.Animator.Alpha = 1f;
            P.Show(P.Visuals.teleport, true, arriving);
        }

        /// <inheritdoc/>
        public override void Exit() => P.Animator.Alpha = 1f;

        /// <inheritdoc/>
        public override void Tick(float dt)
        {
            HoldStill(dt);
            if (gone || !P.Animator.Finished) return;
            if (arriving) { P.Recover(); return; }

            gone = true;
            P.Animator.Alpha = 0f;
            var then = whenGone;
            whenGone = null;
            then?.Invoke();
        }

        /// <inheritdoc/>
        public override void LateTick(float dt) => FallIfAirborne(dt);
    }
}
