using System.Collections.Generic;

namespace MMZ5
{
    /// <summary>Remembers presses briefly, so one made slightly early still counts.</summary>
    public sealed class ActionBuffer
    {
        /// <summary>Every button that is buffered.</summary>
        static readonly Press[] Buttons = { Press.Jump, Press.Dash, Press.Attack, Press.Up, Press.SubAttack, Press.Swap, Press.NextMain, Press.NextSub };

        /// <summary>Seconds left for each remembered press.</summary>
        readonly Dictionary<Press, float> remaining = new Dictionary<Press, float>();

        /// <summary>Ages remembered presses and records new ones.</summary>
        /// <param name="pressed">Buttons pressed this step.</param>
        /// <param name="lifetime">Seconds a press is remembered.</param>
        /// <param name="dt">Step length in seconds.</param>
        public void Update(Press pressed, float lifetime, float dt)
        {
            foreach (var button in Buttons)
            {
                remaining.TryGetValue(button, out float left);
                remaining[button] = (pressed & button) != 0 ? lifetime : left - dt;
            }
        }

        /// <summary>Uses up a remembered press.</summary>
        /// <returns>True when the button had been pressed recently.</returns>
        public bool Take(Press button)
        {
            if (!remaining.TryGetValue(button, out float left) || left <= 0f) return false;
            remaining[button] = 0f;
            return true;
        }
    }
}
