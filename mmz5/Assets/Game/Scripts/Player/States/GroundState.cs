namespace MMZ5
{
    /// <summary>Standing and running.</summary>
    public sealed class GroundState : PlayerState
    {
        /// <summary>A one-off animation shown in place of idle. It never blocks control.</summary>
        SpriteClip overlay;

        /// <inheritdoc/>
        public GroundState(PlayerController player) : base(player) { }

        /// <summary>Shows a short animation, such as landing, unless the hero is already running.</summary>
        public void PlayOnce(SpriteClip clip)
        {
            overlay = P.Intent.MoveX == 0 ? clip : null;
            if (overlay != null) P.Show(overlay, true);
        }

        /// <inheritdoc/>
        public override Posture Posture => P.Intent.MoveX != 0 ? Posture.Run : Posture.Stand;

        /// <inheritdoc/>
        public override void Enter()
        {
            P.DashMomentum = false;
            overlay = null;
        }

        /// <inheritdoc/>
        public override void Tick(float dt)
        {
            if (!P.Motor.Grounded) { P.WalkOffEdge(); return; }
            if (P.TryUseSurroundings()) return;
            if (P.Intent.MoveY < 0) { Machine.Change(P.Crouch); return; }

            P.Face(P.Intent.MoveX);
            P.Accelerate(P.Intent.MoveX * Tune.runSpeed, dt);
            P.StickToGround(dt);
            if (P.Intent.MoveX != 0 || P.Animator.Finished) overlay = null;
            if (overlay == null) P.Show(P.Intent.MoveX != 0 ? P.Visuals.run : Idle);

            if (P.Take(Press.Dash)) Machine.Change(P.Dash);
            else if (P.Take(Press.Jump)) P.Jump(P.Velocity.x, Tune.JumpSpeed);
        }

        /// <summary>The standing pose that fits the hero's health.</summary>
        SpriteClip Idle => P.LowHealth && P.Visuals.lowHealthIdle != null ? P.Visuals.lowHealthIdle : P.Visuals.idle;
    }
}
