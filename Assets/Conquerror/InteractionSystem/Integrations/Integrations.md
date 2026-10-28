# Integrations

The Interaction System has no references to other assets. Everything below is wired in the inspector with UnityEvents, so nothing breaks if the other asset is not installed.

## Dialogue system

1. Add an `Interactable` to the NPC (prompt "Talk").
2. In `On Interact`, click `+`, drag in the NPC object, and choose the method of your dialogue component that starts a conversation.
3. Optional: add `InteractableHighlight` so the NPC lights up when focused.

Use `Interactor.Interacted` in code if you prefer scripting over the inspector.

## Wave / enemy spawner

1. Add a `SwitchInteractable` (lever or button), or a hold-to-use `Interactable` (Hold Duration 3 for "defend the generator").
2. In `On Turned On` (or `On Interact`), call the method of your spawner that starts a wave.
3. For a locked start: set `Required Key Id` and let a `Pickup` grant the key elsewhere in the level.

## Your own systems

- Start any quest, cutscene or door sequence from `On Interact`.
- Track collected items by subscribing to `Pickup.ItemPickedUp(string itemId, Interactor interactor)`.
- Gate content with `KeyRing` ids (for example `"red_key"`, `"generator_fuse"`).
