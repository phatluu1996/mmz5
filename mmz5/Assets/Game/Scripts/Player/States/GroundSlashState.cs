using UnityEngine;

namespace MMZ5
{
    /// <summary>
    /// One sword swing that takes control until it ends: the charged slash on the ground,
    /// which stands still, and the dash slash, which slides to a walking pace.
    /// </summary>
    public sealed class GroundSlashState : PlayerState
    {
        /// <summary>The swing.</summary>
        AttackMove move;

        /// <summary>True when the swing slides forward out of a dash.</summary>
        bool sliding;

        /// <summary>How far into the swing to start, from 0 to 1.</summary>
        float startAt;

        /// <summary>Direction of the slide.</summary>
        int direction;

        /// <inheritdoc/>
        public GroundSlashState(PlayerController player) : base(player) { }

        /// <summary>Chooses the swing. Call before changing to this state.</summary>
        /// <param name="newMove">The swing to play.</param>
        /// <param name="slide">Slide forward, slowing from dash speed to run speed.</param>
        /// <param name="progress">How far into the swing to start, from 0 to 1, when it carries on from another.</param>
        public void Begin(AttackMove newMove, bool slide, float progress = 0f)
        {
            move = newMove;
            sliding = slide;
            startAt = progress;
        }

        /// <inheritdoc/>
        public override void Enter()
        {
            P.DashMomentum = false;
            direction = P.Facing;
            P.Blade.BeginSwing();
            P.Show(move.clip, true);
            if (startAt > 0f) P.Animator.Resume(move.clip, startAt * move.clip.Length);
        }

        /// <inheritdoc/>
        public override void Tick(float dt)
        {
            float speed = sliding ? Mathf.Lerp(Tune.dashSpeed, Tune.runSpeed, Machine.Elapsed / Tune.dashSlashSlideTime) : 0f;
            P.Velocity.x = direction * speed;
            if (P.Motor.Grounded) P.StickToGround(dt);
            else P.ApplyGravity(dt);
            StrikeIfActive(move);
            if (P.Animator.Finished) P.Recover();
        }
    }
}
