using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace ThreadsOfVengeance.Player
{
    // Ren's controls, read once a frame before anything uses them. Same keys as the RenPreview stage.
    [DefaultExecutionOrder(-50)]
    public sealed class PlayerInput : MonoBehaviour
    {
        public int Direction { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool JumpHeld { get; private set; }
        public bool DownHeld { get; private set; }
        public bool AttackPressed { get; private set; }
        public bool AttackHeld { get; private set; }
        public bool HealHeld { get; private set; }

        // Whether this key went down this frame.
        public bool Pressed(Key key) => Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame;

        private void Update()
        {
            Keyboard keys = Keyboard.current;
            Mouse mouse = Mouse.current;
            Direction = (Held(keys?.dKey) || Held(keys?.rightArrowKey) ? 1 : 0) - (Held(keys?.aKey) || Held(keys?.leftArrowKey) ? 1 : 0);
            JumpPressed = Down(keys?.wKey) || Down(keys?.upArrowKey);
            JumpHeld = Held(keys?.wKey) || Held(keys?.upArrowKey);
            DownHeld = Held(keys?.sKey) || Held(keys?.downArrowKey);
            AttackPressed = Down(keys?.jKey) || Down(keys?.spaceKey) || Down(mouse?.leftButton);
            AttackHeld = Held(keys?.jKey) || Held(keys?.spaceKey) || Held(mouse?.leftButton);
            HealHeld = Held(keys?.cKey);
        }

        private static bool Down(ButtonControl button) => button != null && button.wasPressedThisFrame;
        private static bool Held(ButtonControl button) => button != null && button.isPressed;
    }
}
