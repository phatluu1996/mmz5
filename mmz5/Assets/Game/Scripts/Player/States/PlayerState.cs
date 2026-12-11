namespace MMZ5
{
    /// <summary>Base of every hero state.</summary>
    public abstract class PlayerState : State
    {
        /// <summary>The hero.</summary>
        protected readonly PlayerController P;

        /// <summary>Creates a state for the given hero.</summary>
        protected PlayerState(PlayerController player) => P = player;

        /// <summary>True while nothing can hurt or interrupt the hero.</summary>
        public virtual bool Untouchable => false;

        /// <summary>What the body is doing, for picking weapon animations. None allows no weapon.</summary>
        public virtual Posture Posture => Posture.None;

        /// <summary>The hero's state machine.</summary>
        protected StateMachine Machine => P.Machine;

        /// <summary>The hero's movement numbers.</summary>
        protected PlayerTuning Tune => P.Tuning;

        /// <summary>Deals damage when the current animation frame can hurt.</summary>
        protected void StrikeIfActive(AttackMove move)
        {
            if (move.IsActive(P.Animator.Frame))
                P.Blade.Strike(P.transform.position, P.Facing, move.area, move.damage);
        }

        /// <summary>Stands still on the ground, or keeps falling.</summary>
        protected void HoldStill(float dt)
        {
            P.Velocity.x = 0f;
            if (P.Motor.Grounded) P.StickToGround(dt);
        }

        /// <summary>Lets gravity act while not on the ground.</summary>
        protected void FallIfAirborne(float dt)
        {
            if (!P.Motor.Grounded) P.ApplyGravity(dt);
        }
    }
}
