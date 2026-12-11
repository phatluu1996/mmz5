using UnityEngine;

namespace MMZ5
{
    /// <summary>Walks into a doorway, then out of the one it leads to. Control is locked meanwhile.</summary>
    public sealed class EnterDoorState : PlayerState
    {
        /// <summary>Steps of the trip.</summary>
        enum Phase { GoingIn, Hidden, ComingOut }

        /// <summary>The door being entered.</summary>
        public Door Target { get; set; }

        /// <summary>Current step of the trip.</summary>
        Phase phase;

        /// <summary>Seconds left out of sight.</summary>
        float hidden;

        /// <inheritdoc/>
        public EnterDoorState(PlayerController player) : base(player) { }

        /// <inheritdoc/>
        public override bool Untouchable => true;

        /// <inheritdoc/>
        public override void Enter()
        {
            P.DashMomentum = false;
            P.Velocity = Vector2.zero;
            var position = P.transform.position;
            position.x = Target.Entrance.x;
            P.transform.position = position;
            phase = Phase.GoingIn;
            P.Show(P.Visuals.enterDoor, true);
        }

        /// <inheritdoc/>
        public override void Exit() => P.Animator.Alpha = 1f;

        /// <inheritdoc/>
        public override void Tick(float dt)
        {
            HoldStill(dt);
            switch (phase)
            {
                case Phase.GoingIn:
                    P.Animator.Alpha = FadeOver(1f - P.Animator.Progress);
                    if (!P.Animator.Finished) break;
                    phase = Phase.Hidden;
                    hidden = Tune.doorTravelTime;
                    P.Animator.Alpha = 0f;
                    break;
                case Phase.Hidden:
                    hidden -= dt;
                    if (hidden > 0f) break;
                    P.transform.position = Target.Destination.Entrance;
                    phase = Phase.ComingOut;
                    P.Show(P.Visuals.enterDoor, true, true);
                    break;
                case Phase.ComingOut:
                    P.Animator.Alpha = FadeOver(P.Animator.Progress);
                    if (P.Animator.Finished) P.Recover();
                    break;
            }
        }

        /// <inheritdoc/>
        public override void LateTick(float dt) => FallIfAirborne(dt);

        /// <summary>Opacity that is full for the outer half of the walk and fades over the inner half.</summary>
        /// <param name="distanceFromDoor">1 when outside the doorway, 0 when deep inside.</param>
        static float FadeOver(float distanceFromDoor) => Mathf.Clamp01(distanceFromDoor * 2f);
    }
}
