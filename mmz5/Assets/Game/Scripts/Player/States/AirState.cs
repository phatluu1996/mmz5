namespace MMZ5
{
    /// <summary>Jumping and falling.</summary>
    public sealed class AirState : PlayerState
    {
        /// <summary>Seconds left in which a late jump still works.</summary>
        float coyote;

        /// <summary>Seconds left of being pushed away from a wall.</summary>
        float push;

        /// <summary>Seconds left before a wall jump starts pushing away from the wall.</summary>
        float pushDelay;

        /// <summary>Sideways speed the wall jump takes once its push starts.</summary>
        float pushSpeed;

        /// <summary>True while a wall jump waits to start its push.</summary>
        bool pushPending;

        /// <summary>Timers this close to zero count as run out, so a wait of whole steps does not last one step longer.</summary>
        const float TimerSlack = 0.0001f;

        /// <summary>Seconds left at the start of a wall jump in which jump and the direction keys are ignored.</summary>
        float kickLock;

        /// <summary>True while releasing jump would shorten it.</summary>
        bool canCut;

        /// <summary>True when the hero left the ground by jumping.</summary>
        bool jumped;

        /// <summary>Animation shown while rising. Wall jumps replace the plain one.</summary>
        SpriteClip rise;

        /// <summary>Side of the wall just kicked while the kick's own pose is shown: -1 or 1, otherwise 0.</summary>
        int kickedWall;

        /// <summary>Seconds in the air before a ladder can be grabbed, so jumping off one works.</summary>
        const float LadderRegrabTime = 0.2f;

        /// <inheritdoc/>
        public AirState(PlayerController player) : base(player) { }

        /// <summary>Marks this as a jump, which can be shortened or turned into a dash jump.</summary>
        public void BeginJump() => canCut = jumped = true;

        /// <summary>Shows a wall kick's pose while rising, until the hero steers out of it.</summary>
        /// <param name="wallSide">Side the wall is on: -1 or 1.</param>
        /// <param name="dash">True for the long kick with dash held.</param>
        public void ShowWallKick(int wallSide, bool dash)
        {
            kickedWall = wallSide;
            rise = dash ? P.Visuals.wallDashJump : P.Visuals.wallJump;
        }

        /// <summary>Lets the player still jump for a moment.</summary>
        public void AllowCoyote() => coyote = Tune.coyoteTime;

        /// <summary>Ignores steering for a while, unless jump is released.</summary>
        /// <param name="dash">True for the long wall jump with dash held, which has its own timings.</param>
        /// <param name="speed">Sideways speed of the push; negative is left.</param>
        public void PushFromWall(bool dash, float speed)
        {
            pushDelay = dash ? Tune.wallDashJumpPushDelay : Tune.wallJumpPushDelay;
            pushSpeed = speed;
            pushPending = true;
            // The time without steering covers the wait and then the push itself.
            push = pushDelay + Tune.wallPushTime;
            kickLock = dash ? Tune.wallDashJumpInputLock : Tune.wallJumpInputLock;
            StartPushWhenDue(0f);
        }

        /// <inheritdoc/>
        public override Posture Posture => P.Velocity.y > 0f ? Posture.Rise : Posture.Fall;

        /// <inheritdoc/>
        public override void Enter()
        {
            coyote = push = kickLock = pushDelay = 0f;
            pushPending = false;
            canCut = jumped = false;
            kickedWall = 0;
            rise = P.Visuals.jump;
        }

        /// <inheritdoc/>
        public override void Tick(float dt)
        {
            coyote -= dt;
            kickLock -= dt;
            push = kickLock > 0f || P.Intent.JumpHeld ? push - dt : 0f;
            StartPushWhenDue(dt);

            // The elapsed check keeps a drop or jump from landing on the step it starts.
            if (P.Motor.Grounded && P.Velocity.y <= 0f && Machine.Elapsed > dt) { P.Land(); return; }

            if (Machine.Elapsed > LadderRegrabTime && P.TryGrabLadder()) return;
            LateJump();
            if (KickNearbyWall()) return;
            LateDash();
            Steer(dt);
            CutJump();
            if (GrabWall()) return;
            LeaveKickPose();
            P.Show(P.Velocity.y > 0f ? rise : P.Visuals.fall);
        }

        /// <inheritdoc/>
        /// <remarks>Gravity comes after moving, as in the original, so a jump's first step is at full speed.</remarks>
        public override void LateTick(float dt) => P.ApplyGravity(dt);

        /// <summary>Gives a wall jump its sideways speed once its wait is over; a jump cut short before that gets none.</summary>
        void StartPushWhenDue(float dt)
        {
            if (!pushPending) return;
            pushDelay -= dt;
            if (push <= 0f) pushPending = false;
            else if (pushDelay <= TimerSlack)
            {
                pushPending = false;
                P.Velocity.x = pushSpeed;
            }
        }

        /// <summary>Jumps shortly after running off an edge.</summary>
        void LateJump()
        {
            if (coyote <= 0f || !P.Take(Press.Jump)) return;
            coyote = 0f;
            P.Velocity.y = Tune.JumpSpeed;
            BeginJump();
        }

        /// <summary>Turns a jump that just started into a dash jump.</summary>
        void LateDash()
        {
            if (jumped && Machine.Elapsed <= Tune.lateDashTime && P.Take(Press.Dash)) P.DashMomentum = true;
        }

        /// <summary>Applies horizontal control.</summary>
        void Steer(float dt)
        {
            if (push > 0f) return;
            P.Face(P.Intent.MoveX);
            P.Accelerate(P.Intent.MoveX * P.AirSpeed, dt);
        }

        /// <summary>Ends a wall kick's pose once the push is over and the hero steers out of it, as the original does.</summary>
        /// <remarks>A plain kick ends by turning away from the wall; a dash kick ends by no longer holding away.</remarks>
        void LeaveKickPose()
        {
            if (rise == P.Visuals.wallTurn && P.Animator.Clip == rise && P.Animator.Finished) rise = P.Visuals.jump;
            if (kickedWall == 0 || push > 0f) return;
            bool dash = rise == P.Visuals.wallDashJump;
            if (dash ? P.Intent.MoveX == -kickedWall : P.Facing == kickedWall) return;
            rise = dash || P.Visuals.wallTurn == null ? P.Visuals.jump : P.Visuals.wallTurn;
            kickedWall = 0;
        }

        /// <summary>Shortens the jump when the button is released.</summary>
        void CutJump()
        {
            if (!canCut || P.Intent.JumpHeld || P.Velocity.y <= 0f || kickLock > 0f) return;
            P.Velocity.y *= Tune.jumpCut;
            canCut = false;
        }

        /// <summary>Kicks off a wall that is close on either side when jump is pressed, with no need to slide first.</summary>
        /// <remarks>The original allows this while rising, falling or still being pushed from the last kick; here the first moments of a kick are locked.</remarks>
        /// <returns>True when a wall jump started.</returns>
        bool KickNearbyWall()
        {
            if (kickLock > 0f) return false;
            int side = P.Motor.WallWithin(P.Facing, Tune.wallKickReach) ? P.Facing
                : P.Motor.WallWithin(-P.Facing, Tune.wallKickReach) ? -P.Facing : 0;
            if (side == 0 || !P.Take(Press.Jump)) return false;
            P.WallSlide.KickOff(side);
            return true;
        }

        /// <summary>Slides down a wall being pushed against while falling.</summary>
        /// <returns>True when the state changed.</returns>
        bool GrabWall()
        {
            int side = P.Intent.MoveX;
            if (side == 0 || push > 0f || !P.Motor.TouchingWall(side)) return false;
            if (P.Velocity.y >= 0f) return false;
            P.WallSlide.Side = side;
            Machine.Change(P.WallSlide);
            return true;
        }
    }
}
