using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Conquerror.Interaction
{
    public sealed class InputSystemInteractionInput : IInteractionInput
    {
        readonly InteractKey key;

        public InputSystemInteractionInput(InteractKey key)
        {
            this.key = key;
        }

        public string InteractLabel => InteractKeyInfo.GetLabel(key);

        public bool InteractPressed
        {
            get
            {
                ButtonControl control = GetControl();
                if (control != null && control.wasPressedThisFrame) return true;
                Gamepad pad = Gamepad.current;
                return pad != null && pad.buttonWest.wasPressedThisFrame;
            }
        }

        public bool InteractHeld
        {
            get
            {
                ButtonControl control = GetControl();
                if (control != null && control.isPressed) return true;
                Gamepad pad = Gamepad.current;
                return pad != null && pad.buttonWest.isPressed;
            }
        }

        ButtonControl GetControl()
        {
            if (key == InteractKey.MouseLeft) return Mouse.current != null ? Mouse.current.leftButton : null;
            if (key == InteractKey.MouseRight) return Mouse.current != null ? Mouse.current.rightButton : null;

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return null;

            switch (key)
            {
                case InteractKey.E: return keyboard.eKey;
                case InteractKey.F: return keyboard.fKey;
                case InteractKey.G: return keyboard.gKey;
                case InteractKey.Q: return keyboard.qKey;
                case InteractKey.R: return keyboard.rKey;
                case InteractKey.T: return keyboard.tKey;
                case InteractKey.X: return keyboard.xKey;
                case InteractKey.Space: return keyboard.spaceKey;
                case InteractKey.Enter: return keyboard.enterKey;
                default: return keyboard.eKey;
            }
        }
    }

    internal static class InputSystemRegistration
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Register()
        {
            InteractionInputProvider.InputSystemFactory = k => new InputSystemInteractionInput(k);
        }
    }
}
