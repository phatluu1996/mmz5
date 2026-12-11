using System;

namespace MMZ5
{
    /// <summary>Buttons that started being pressed.</summary>
    [Flags]
    public enum Press { None = 0, Jump = 1, Dash = 2, Attack = 4, Up = 8, SubAttack = 16, Swap = 32, NextMain = 64, NextSub = 128 }

    /// <summary>What the player wants during one step, independent of the input device.</summary>
    public struct PlayerIntent
    {
        /// <summary>Horizontal direction: -1, 0 or 1.</summary>
        public int MoveX;

        /// <summary>Vertical direction: -1, 0 or 1.</summary>
        public int MoveY;

        /// <summary>True while jump is held.</summary>
        public bool JumpHeld;

        /// <summary>True while dash is held.</summary>
        public bool DashHeld;

        /// <summary>True while the main attack button is held.</summary>
        public bool AttackHeld;

        /// <summary>True while the sub attack button is held.</summary>
        public bool SubAttackHeld;

        /// <summary>Buttons pressed since the previous step.</summary>
        public Press Pressed;
    }

    /// <summary>Supplies the hero's intent: a device, a replay or a test script.</summary>
    public interface IIntentSource
    {
        /// <summary>Returns the intent and clears the presses gathered since the last call.</summary>
        PlayerIntent Consume();
    }
}
