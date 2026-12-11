namespace MMZ5
{
    /// <summary>Dashing along the ground while the button is held.</summary>
    public sealed class DashState : PlayerState
    {
        /// <summary>-1 for left, 1 for right.</summary>
        int direction;

        /// <inheritdoc/>
        public DashState(PlayerController player) : base(player) { }

        /// <inheritdoc/>
        public override Posture Posture => Posture.Dash;

        /// <inheritdoc/>
        public override void Enter()
        {
            P.Face(P.Intent.MoveX);
            direction = P.Facing;
            P.Show(P.Visuals.dash, true);
        }

        /// <inheritdoc/>
        public override void Tick(float dt)
        {
            P.Velocity.x = direction * Tune.dashSpeed;
            P.StickToGround(dt);

            if (P.Take(Press.Jump))
            {
                P.DashMomentum = true;
                P.Jump(P.Velocity.x, Tune.JumpSpeed);
            }
            else if (!P.Motor.Grounded)
            {
                P.DashMomentum = true;
                P.WalkOffEdge();
            }
            else if (ShouldStop())
            {
                Machine.Change(P.Ground);
                P.Ground.PlayOnce(P.Visuals.dashEnd);
            }
        }

        /// <summary>True when the dash ran out, was released, reversed or hit a wall.</summary>
        bool ShouldStop() =>
            Machine.Elapsed >= Tune.dashTime || !P.Intent.DashHeld
            || P.Intent.MoveX == -direction || P.Motor.WallSide == direction;
    }
}
