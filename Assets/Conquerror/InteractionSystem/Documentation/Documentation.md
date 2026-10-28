# Interaction System - Documentation

A small, dependency-free interaction framework for Unity 6 (3D). Look at something, press a key, something happens.

Requirements: Unity 6, `UnityEngine.UI` and TextMeshPro (both ship with Unity 6 projects). Works with the Input System package, the legacy Input Manager, or both. Built-in, URP and HDRP.

## Quick start (about 5 minutes)

1. Copy the `Assets/Conquerror` folder into your project.
2. **Player:** add the `Interactor` component to your player object. It finds a camera among its children, or you can assign one in the `View Camera` field.
3. **Object:** add the `Interactable` component (or `Door`, `Pickup`, `SwitchInteractable`) to any object that has a collider. Set the `Prompt` text.
4. **UI:** add the `InteractionPromptUI` component to any object in the scene. It builds its own prompt, hold ring and crosshair at runtime.
5. Press Play, look at the object, press **E**.

First time using TextMeshPro in the project? If the prompt text is blank, run `Window > TextMeshPro > Import TMP Essential Resources`.

## Demo scene

Run `Conquerror > Interaction > Build Demo Scene`. It builds and saves `Demo/InteractionDemo.unity` for your current render pipeline. Open it and press Play.

The demo shows a door, a lever that switches a lamp, a hold-to-search crate that reveals a key, a locked sliding door that needs that key, an NPC placeholder and a treasure pickup.

Everything is built from basic shapes with generated materials (`Demo/Materials`). Each object is also saved as a prefab in `Demo/Prefabs` (`Door`, `LockedDoor`, `Lever`, `Crate`, `RedKey`, `Npc`, `Treasure`, `Lamp`, `DemoPlayer`, `DemoRoom`), so you can drop them into your own scenes. Scene-specific wiring (the toast messages, the lever-to-lamp link, the crate revealing the key) lives on the scene instances, not in the prefabs.

## Components

### Interactor
Put it on the player.

| Field | Purpose |
|---|---|
| View Camera | Camera used for raycasts. Defaults to a child camera, then `Camera.main`. |
| Mode | `CameraRaycast` (first person / third person) or `SphereClosestInFront` (top-down, proximity). |
| Max Distance | Raycast range. |
| Cast Radius | 0 = plain raycast, above 0 = sphere cast (more forgiving aim). |
| Sphere Radius / View Angle | Sphere mode: search radius and half-angle of the cone in front of the player. |
| Require Line Of Sight | Sphere mode: ignore objects behind walls. |
| Layer Mask / Trigger Interaction | Which colliders are considered. Use the mask to exclude the player's own colliders in third person. |
| Key | Interact key: E, F, G, Q, R, T, X, Space, Enter, left or right mouse. A gamepad's West button also works with the Input System. |

Runtime API: `Focused`, `HoldProgress`, `Keys`, `InteractLabel`, `SetInput(IInteractionInput)`, and the events `FocusChanged`, `Interacted`, `InteractFailed`, `HoldProgressChanged`.

### Interactable
| Field | Purpose |
|---|---|
| Prompt / Locked Prompt | Text shown when focused, or when a required key is missing. |
| Max Distance | Per-object range limit (0 = use the Interactor's). Never exceeds the Interactor's range. |
| Hold Duration | 0 = instant. Above 0 = hold the key for that many seconds. Releasing or looking away cancels. |
| One Shot / Cooldown | Single use, or minimum seconds between uses. |
| Required Key Id / Consume Key | Needs a key id in the player's `KeyRing`. Once opened, stays open. |
| Focus Point | Optional transform used as the target position for sphere mode. |

Events (inspector): `On Interact`, `On Focus`, `On Unfocus`, `On Interact Failed`. The same are available in code as `Interacted`, `FocusGained`, `FocusLost`, `InteractFailed`.

### Door
Rotates or slides a part of the object. Author the door in its **closed** pose. `Rotate` turns by `Open Rotation` around the object's pivot (put the pivot on the hinge). `Slide` moves by `Open Offset`. Events: `On Opened`, `On Closed`. Methods: `SetOpen(bool)`, `Toggle()`.

### Pickup
Destroys or disables itself, adds its `Item Id` to the player's `KeyRing` (optional), and raises `On Picked Up (string itemId)` plus the static `Pickup.ItemPickedUp` event. This is the hook for your own inventory.

### SwitchInteractable
`Toggle` or `Momentary` lever/button with `On Turned On` / `On Turned Off`. Optional `Handle` transform rotates between `Off Euler` and `On Euler`.

### KeyRing
A set of key id strings on the player. Added automatically by the Interactor if missing. `Has`, `Add`, `Remove`, `GiveKey(string)`.

### InteractionPromptUI
Shows `[E] Open door`, a radial hold ring and an optional crosshair dot. To use your own UI, assign `Prompt Root`, `Label`, and optionally `Progress Root` / `Progress Fill` (an Image set to Filled/Radial 360), or ignore it and subscribe to the Interactor's events.

### InteractableHighlight
Add it next to an `Interactable` to tint the object while focused. It uses a `MaterialPropertyBlock` on `_BaseColor` / `_Color`, so no shader changes and no material copies.

## Writing your own interactable

```csharp
using Conquerror.Interaction;
using UnityEngine;

public class Radio : Interactable
{
    bool playing;

    public override string GetPrompt(Interactor interactor)
    {
        return playing ? "Turn off radio" : "Turn on radio";
    }

    protected override void HandleInteract(Interactor interactor)
    {
        playing = !playing;
    }
}
```

Or implement `IInteractable` on any component without inheriting.

## Custom input

```csharp
interactor.SetInput(myInputImplementation);
```

Implement `IInteractionInput` (`InteractPressed`, `InteractHeld`, `InteractLabel`) to read from your own input layer.

## FAQ

**Nothing is highlighted or prompted.** The object needs a collider, it must be within range, and its layer must be in the Interactor's Layer Mask. For colliders set to Is Trigger, keep Trigger Interaction on `Collide`.

**The ray hits my own player in third person.** Put the player on its own layer and remove it from the Layer Mask.

**A trigger zone blocks the interaction.** Remove the zone's layer from the Layer Mask.

**Prompt text is blank.** Import the TMP Essential Resources (see Quick start).

**Does it work with the new Input System only?** Yes. With only the legacy Input Manager? Also yes. Both: the Input System is used.

**Multiplayer / networking?** Not included. Subscribe to `Interactor.Interacted` or implement `IInteractable` to forward actions to your netcode.

## Not included on purpose

Inventory, save/load and quest logic. `KeyRing` and `Pickup.ItemPickedUp` are the integration points.
