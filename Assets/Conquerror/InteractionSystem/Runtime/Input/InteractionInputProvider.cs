using System;
using UnityEngine;

namespace Conquerror.Interaction
{
    public static class InteractionInputProvider
    {
        public static Func<InteractKey, IInteractionInput> InputSystemFactory { get; set; }

        public static IInteractionInput Create(InteractKey key)
        {
            if (InputSystemFactory != null) return InputSystemFactory(key);

#if ENABLE_LEGACY_INPUT_MANAGER
            return new LegacyInteractionInput(key);
#else
            Debug.LogError("Interaction System: no input backend available. Enable the Input System package or the legacy Input Manager, or call Interactor.SetInput with your own IInteractionInput.");
            return null;
#endif
        }
    }
}
