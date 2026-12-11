namespace MMZ5
{
    /// <summary>Grounded sword combo. Press again late in a swing to chain the next.</summary>
    public sealed class ComboState : PlayerState
    {
        /// <summary>Index of the current swing.</summary>
        int step;

        /// <inheritdoc/>
        public ComboState(PlayerController player) : base(player) { }

        /// <summary>The current swing.</summary>
        AttackMove Move => P.Visuals.groundCombo[step];

        /// <inheritdoc/>
        public override void Enter() => Begin(0);

        /// <inheritdoc/>
        public override void Tick(float dt)
        {
            P.Velocity.x = 0f;
            P.StickToGround(dt);
            if (!P.Motor.Grounded) { P.WalkOffEdge(); return; }
            if (P.Take(Press.Dash)) { Machine.Change(P.Dash); return; }
            if (P.Take(Press.Jump)) { P.Jump(P.Intent.MoveX * Tune.runSpeed, Tune.JumpSpeed); return; }

            StrikeIfActive(Move);
            bool hasNext = step + 1 < P.Visuals.groundCombo.Length;
            if (hasNext && P.Animator.Frame >= Move.chainFrame && P.Weapons.TakePress(WeaponKind.ZSaber)) Begin(step + 1);
            else if (P.Animator.Finished) Machine.Change(P.Ground);
        }

        /// <summary>Starts one swing of the combo.</summary>
        void Begin(int index)
        {
            step = index;
            P.Face(P.Intent.MoveX);
            P.Blade.BeginSwing();
            P.Show(Move.clip, true);
        }
    }
}
