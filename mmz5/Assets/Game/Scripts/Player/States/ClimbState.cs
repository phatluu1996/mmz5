using UnityEngine;

namespace MMZ5
{
    /// <summary>Climbing a ladder. Jump lets go.</summary>
    public sealed class ClimbState : PlayerState
    {
        /// <summary>The ladder being climbed.</summary>
        public Ladder Target { get; set; }

        /// <summary>True when the ladder was entered from the floor above it.</summary>
        public bool FromTop { get; set; }

        /// <summary>True while the stepping-on animation plays.</summary>
        bool entering;

        /// <inheritdoc/>
        public ClimbState(PlayerController player) : base(player) { }

        /// <inheritdoc/>
        public override Posture Posture => entering ? Posture.None : Posture.Ladder;

        /// <inheritdoc/>
        public override void Enter()
        {
            P.DashMomentum = false;
            P.Velocity = Vector2.zero;
            var position = P.transform.position;
            position.x = Target.X;
            if (FromTop) position.y = TopHeight;
            P.transform.position = position;

            entering = FromTop && P.Visuals.ladderEnter != null;
            P.Show(entering ? P.Visuals.ladderEnter : P.Visuals.climb, true);
        }

        /// <inheritdoc/>
        public override void Exit() => P.Animator.Paused = false;

        /// <inheritdoc/>
        public override void Tick(float dt)
        {
            // The floor at the top of a ladder must not stop the climber.
            P.Motor.IgnoreOneWay = true;
            P.Velocity = Vector2.zero;
            if (entering)
            {
                if (!P.Animator.Finished) return;
                entering = false;
                P.Show(P.Visuals.climb, true);
            }
            if (P.Take(Press.Jump)) { Machine.Change(P.Air); return; }

            // An attack holds the climber in place until its pose is over.
            if (P.Weapons.Covering) return;
            int direction = P.Intent.MoveY;
            P.Velocity.y = direction * Tune.climbSpeed;
            P.Animator.Paused = direction == 0;
            if (direction != 0) P.Show(P.Visuals.climb, false, direction < 0);
        }

        /// <inheritdoc/>
        public override void LateTick(float dt)
        {
            if (entering) return;
            float feet = P.transform.position.y;
            if (P.Intent.MoveY > 0 && feet >= TopHeight) StepOffTheTop();
            else if (P.Intent.MoveY < 0 && P.Motor.Grounded) Machine.Change(P.Ground);
            else if (feet < Target.Bottom - 0.05f) Machine.Change(P.Air);
        }

        /// <summary>
        /// Height of the feet at which the set share of the body is above the top of the ladder.
        /// Climbing up ends there, and stepping on from above starts there, so both ways meet.
        /// </summary>
        float TopHeight => Target.Top - P.StandHeight * (1f - Tune.ladderTopShare);

        /// <summary>Stands on the floor at the top of the ladder.</summary>
        void StepOffTheTop()
        {
            var position = P.transform.position;
            position.y = Target.Top;
            P.transform.position = position;
            // A tiny move down finds the floor, so the hero is grounded right away.
            P.Motor.IgnoreOneWay = false;
            P.Motor.Move(Vector2.down * 0.02f);
            Machine.Change(P.Ground);
            P.Ground.PlayOnce(P.Visuals.ladderExit);
        }
    }
}
