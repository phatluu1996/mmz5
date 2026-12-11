namespace MMZ5
{
    /// <summary>Sliding slowly down a wall.</summary>
    public sealed class WallSlideState : PlayerState
    {
        /// <summary>Gentle push that keeps the hero against the wall.</summary>
        const float HugSpeed = 0.5f;

        /// <summary>Side the wall is on: -1 or 1.</summary>
        public int Side { get; set; }

        /// <inheritdoc/>
        public WallSlideState(PlayerController player) : base(player) { }

        /// <inheritdoc/>
        public override Posture Posture => Posture.Wall;

        /// <inheritdoc/>
        public override void Enter()
        {
            P.DashMomentum = false;
            P.Face(Side);
            P.Show(P.Visuals.wallSlide, true);
        }

        /// <inheritdoc/>
        public override void Tick(float dt)
        {
            P.Velocity.x = Side * HugSpeed;
            P.Velocity.y = -Tune.wallSlideSpeed;

            if (P.Motor.Grounded) P.Land();
            else if (P.Take(Press.Jump)) KickOff(Side, true);
            else if (P.Intent.MoveX != Side || !P.Motor.TouchingWall(Side)) Machine.Change(P.Air);
        }

        /// <summary>Jumps away from a wall, as the original does: a plain kick keeps facing the wall, one with dash held is long and faces away.</summary>
        /// <param name="wallSide">Side the wall is on: -1 or 1.</param>
        /// <param name="fromSlide">True when the hero was sliding on the wall, false when it was only near.</param>
        public void KickOff(int wallSide, bool fromSlide = false)
        {
            P.DashMomentum = P.Intent.DashHeld;
            // A sliding body hugs the wall more tightly than a jumping one; the original shows this as a small step away.
            if (fromSlide && !P.DashMomentum) P.Motor.Move(new UnityEngine.Vector2(-wallSide * Tune.wallKickGap, 0f));
            P.Face(P.DashMomentum ? -wallSide : wallSide);
            // The rise starts at once; the push away from the wall may start a moment later.
            P.Jump(0f, Tune.wallJumpSpeed);
            P.Air.PushFromWall(P.DashMomentum, -wallSide * (P.DashMomentum ? Tune.wallDashJumpPushSpeed : Tune.wallJumpPushSpeed));
            P.Air.ShowWallKick(wallSide, P.DashMomentum);
        }
    }
}
