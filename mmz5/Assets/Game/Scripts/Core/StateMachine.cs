namespace MMZ5
{
    /// <summary>One behaviour of an actor (State pattern).</summary>
    public abstract class State
    {
        /// <summary>Called once when the state becomes active.</summary>
        public virtual void Enter() { }

        /// <summary>Called every simulation step, before the actor moves.</summary>
        /// <param name="dt">Step length in seconds.</param>
        public virtual void Tick(float dt) { }

        /// <summary>Called every simulation step, after the actor moved.</summary>
        /// <param name="dt">Step length in seconds.</param>
        public virtual void LateTick(float dt) { }

        /// <summary>Called once when the state stops being active.</summary>
        public virtual void Exit() { }
    }

    /// <summary>Runs exactly one <see cref="State"/> at a time.</summary>
    public sealed class StateMachine
    {
        /// <summary>The active state, or null before the first change.</summary>
        public State Current { get; private set; }

        /// <summary>Seconds spent in the active state.</summary>
        public float Elapsed { get; private set; }

        /// <summary>Leaves the active state and enters another one.</summary>
        /// <param name="next">State to enter. May be the active state, which restarts it.</param>
        public void Change(State next)
        {
            Current?.Exit();
            Current = next;
            Elapsed = 0f;
            next.Enter();
        }

        /// <summary>Runs the active state before the actor moves.</summary>
        /// <param name="dt">Step length in seconds.</param>
        public void Tick(float dt)
        {
            Elapsed += dt;
            Current?.Tick(dt);
        }

        /// <summary>Runs the active state after the actor moved.</summary>
        /// <param name="dt">Step length in seconds.</param>
        public void LateTick(float dt) => Current?.LateTick(dt);
    }
}
