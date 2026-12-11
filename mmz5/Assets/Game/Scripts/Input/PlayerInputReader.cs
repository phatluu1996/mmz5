using UnityEngine;
using UnityEngine.InputSystem;

namespace MMZ5
{
    /// <summary>
    /// Reads the keyboard and gamepad. Move: WASD or arrows. Main weapon: J. Sub weapon: U.
    /// Swap the two weapons: Q. Jump: K.
    /// Dash: L, or double tap a direction. Hold down and jump to drop through.
    /// Up enters doors and climbs ladders; down crouches.
    /// </summary>
    public sealed class PlayerInputReader : MonoBehaviour, IIntentSource
    {
        /// <summary>How far a stick must tilt to count as a direction.</summary>
        const float DeadZone = 0.4f;

        [Tooltip("Longest pause between two taps that still dashes, in seconds.")]
        [SerializeField, Min(0.05f)] float doubleTapWindow = 0.25f;

        /// <summary>Device bindings.</summary>
        InputAction move, jump, dash, attack, subAttack, swap, nextMain, nextSub;

        /// <summary>Recognises double-tap dashes.</summary>
        DoubleTapDetector doubleTap;

        /// <summary>Presses waiting to be consumed.</summary>
        Press pending;

        /// <summary>Vertical direction seen on the previous frame, to notice up being pressed.</summary>
        int lastY;

        void Awake()
        {
            doubleTap = new DoubleTapDetector(doubleTapWindow);
            move = new InputAction("Move", InputActionType.Value);
            BindDirections("w", "s", "a", "d");
            BindDirections("upArrow", "downArrow", "leftArrow", "rightArrow");
            move.AddBinding("<Gamepad>/dpad");
            move.AddBinding("<Gamepad>/leftStick");
            attack = CreateButton("Attack", "<Keyboard>/j", "<Gamepad>/buttonWest");
            jump = CreateButton("Jump", "<Keyboard>/k", "<Gamepad>/buttonSouth");
            dash = CreateButton("Dash", "<Keyboard>/l", "<Gamepad>/rightShoulder");
            subAttack = CreateButton("SubAttack", "<Keyboard>/u", "<Gamepad>/buttonNorth");
            swap = CreateButton("Swap", "<Keyboard>/q", "<Gamepad>/select");
            nextMain = CreateButton("NextMain", "<Keyboard>/e", "<Gamepad>/leftShoulder");
            nextSub = CreateButton("NextSub", "<Keyboard>/r", "<Gamepad>/leftTrigger");
        }

        void OnEnable() { move.Enable(); jump.Enable(); dash.Enable(); attack.Enable(); subAttack.Enable(); swap.Enable(); nextMain.Enable(); nextSub.Enable(); }

        void OnDisable() { move.Disable(); jump.Disable(); dash.Disable(); attack.Disable(); subAttack.Disable(); swap.Disable(); nextMain.Disable(); nextSub.Disable(); }

        void OnDestroy() { move.Dispose(); jump.Dispose(); dash.Dispose(); attack.Dispose(); subAttack.Dispose(); swap.Dispose(); nextMain.Dispose(); nextSub.Dispose(); }

        // Presses are latched per rendered frame so a physics step can never miss one.
        void Update()
        {
            if (jump.WasPressedThisFrame()) pending |= Press.Jump;
            if (attack.WasPressedThisFrame()) pending |= Press.Attack;
            if (subAttack.WasPressedThisFrame()) pending |= Press.SubAttack;
            if (swap.WasPressedThisFrame()) pending |= Press.Swap;
            if (nextMain.WasPressedThisFrame()) pending |= Press.NextMain;
            if (nextSub.WasPressedThisFrame()) pending |= Press.NextSub;
            int y = ToDirection(move.ReadValue<Vector2>().y);
            if (y > 0 && lastY <= 0) pending |= Press.Up;
            lastY = y;
            bool tappedTwice = doubleTap.Update(ToDirection(move.ReadValue<Vector2>().x), Time.unscaledTime);
            if (dash.WasPressedThisFrame() || tappedTwice) pending |= Press.Dash;
        }

        /// <inheritdoc/>
        public PlayerIntent Consume()
        {
            var axis = move.ReadValue<Vector2>();
            var intent = new PlayerIntent
            {
                MoveX = ToDirection(axis.x),
                MoveY = ToDirection(axis.y),
                JumpHeld = jump.IsPressed(),
                DashHeld = dash.IsPressed() || doubleTap.HeldDirection != 0,
                AttackHeld = attack.IsPressed(),
                SubAttackHeld = subAttack.IsPressed(),
                Pressed = pending,
            };
            pending = Press.None;
            return intent;
        }

        /// <summary>Adds four keyboard keys as one direction pad.</summary>
        void BindDirections(string up, string down, string left, string right) =>
            move.AddCompositeBinding("2DVector(mode=1)")
                .With("Up", "<Keyboard>/" + up).With("Down", "<Keyboard>/" + down)
                .With("Left", "<Keyboard>/" + left).With("Right", "<Keyboard>/" + right);

        /// <summary>Creates a button with any number of bindings.</summary>
        static InputAction CreateButton(string name, params string[] paths)
        {
            var action = new InputAction(name, InputActionType.Button);
            foreach (var path in paths) action.AddBinding(path);
            return action;
        }

        /// <summary>Turns an analogue value into -1, 0 or 1.</summary>
        static int ToDirection(float value) => value > DeadZone ? 1 : value < -DeadZone ? -1 : 0;
    }
}
