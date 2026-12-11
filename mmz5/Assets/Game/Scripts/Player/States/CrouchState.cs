namespace MMZ5
{
    /// <summary>Crouching on the spot, with a lower collision box.</summary>
    public sealed class CrouchState : PlayerState
    {
        /// <inheritdoc/>
        public CrouchState(PlayerController player) : base(player) { }

        /// <inheritdoc/>
        public override Posture Posture => Posture.Crouch;

        /// <inheritdoc/>
        public override void Enter()
        {
            P.Motor.Height = Tune.crouchHeight;
            P.Velocity.x = 0f;
            P.Show(P.Visuals.crouch, true);
        }

        /// <inheritdoc/>
        public override void Exit() => P.Motor.Height = P.StandHeight;

        /// <inheritdoc/>
        public override void Tick(float dt)
        {
            if (!P.Motor.Grounded) { P.WalkOffEdge(); return; }

            P.Face(P.Intent.MoveX);
            P.Velocity.x = 0f;
            P.StickToGround(dt);

            // Down and jump drops through a platform, even when there is no room to stand.
            bool jump = P.Take(Press.Jump);
            if (jump && P.Motor.OnOneWay) { P.DropThrough(); return; }
            if (!P.Motor.HasRoomFor(P.StandHeight)) return;

            if (jump) P.Jump(0f, Tune.JumpSpeed);
            else if (P.Take(Press.Dash)) Machine.Change(P.Dash);
            else if (P.Intent.MoveY >= 0) Machine.Change(P.Ground);
        }
    }
}
