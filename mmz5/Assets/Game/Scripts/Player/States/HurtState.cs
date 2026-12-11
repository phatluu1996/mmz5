using UnityEngine;

namespace MMZ5
{
    /// <summary>Knocked back by a hit, with no control for a moment.</summary>
    public sealed class HurtState : PlayerState
    {
        /// <summary>Direction the hero is pushed: -1 or 1.</summary>
        public int Direction { get; set; }

        /// <inheritdoc/>
        public HurtState(PlayerController player) : base(player) { }

        /// <inheritdoc/>
        public override void Enter()
        {
            P.DashMomentum = false;
            // Face whatever dealt the hit.
            P.Face(-Direction);
            P.Velocity.y = Mathf.Min(P.Velocity.y, 0f);
            P.Show(P.Visuals.hurt, true);
        }

        /// <inheritdoc/>
        public override void Tick(float dt)
        {
            P.Velocity.x = Direction * Tune.knockbackSpeed;
            if (P.Motor.Grounded) P.StickToGround(dt);
            if (Machine.Elapsed >= Tune.hurtTime) P.Recover();
        }

        /// <inheritdoc/>
        public override void LateTick(float dt) => FallIfAirborne(dt);
    }
}
