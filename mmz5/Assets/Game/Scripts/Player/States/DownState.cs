namespace MMZ5
{
    /// <summary>Helpless on the spot: defeated, or paralysed for a while. Both share one animation.</summary>
    public sealed class DownState : PlayerState
    {
        /// <summary>Seconds the state lasts.</summary>
        float duration;

        /// <summary>True when the hero was defeated and will respawn.</summary>
        bool fatal;

        /// <inheritdoc/>
        public DownState(PlayerController player) : base(player) { }

        /// <inheritdoc/>
        /// <remarks>A paralysed hero can still be hit.</remarks>
        public override bool Untouchable => fatal;

        /// <summary>Sets up the next entry.</summary>
        /// <param name="seconds">How long the hero stays down.</param>
        /// <param name="isFatal">True for defeat, false for paralysis.</param>
        public void Begin(float seconds, bool isFatal)
        {
            duration = seconds;
            fatal = isFatal;
        }

        /// <inheritdoc/>
        public override void Enter()
        {
            P.DashMomentum = false;
            P.Velocity.x = 0f;
            P.Show(P.Visuals.death, true);
        }

        /// <inheritdoc/>
        public override void Tick(float dt)
        {
            HoldStill(dt);
            if (Machine.Elapsed < duration) return;
            if (fatal) P.Respawn();
            else P.Recover();
        }

        /// <inheritdoc/>
        public override void LateTick(float dt) => FallIfAirborne(dt);
    }
}
