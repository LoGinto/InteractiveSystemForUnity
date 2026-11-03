# Interaction System for Unity

A lightweight 3D interaction system for Unity 6 by Conquerror. Look at an object, press a key, something happens.

## Features

- Raycast (first and third person) or proximity (top-down) detection
- Hold-to-interact with a progress ring
- Ready-made door, pickup and lever/button
- Keys and locked objects
- On-screen prompt built automatically with TextMeshPro
- Works without code: connect everything with Inspector events
- Input System, legacy Input Manager, or both
- Built-in, URP and HDRP

## Requirements

Unity 6. TextMeshPro and UI ship with Unity.

## Install

Copy `Assets/Conquerror` into your project's `Assets` folder.

## Quick start

1. Add `Interactor` to your player.
2. Add `Interactable`, `Door`, `Pickup` or `SwitchInteractable` to any object with a collider.
3. Add `InteractionPromptUI` to an empty object in the scene.
4. Press Play, look at the object, press **E**.

If the prompt text is blank, run **Window > TextMeshPro > Import TMP Essential Resources**. **Conquerror > Interaction > Validate Setup** checks your setup in one click.

## Demo

Open `Assets/Conquerror/InteractionSystem/Demo/InteractionDemo.unity` and press Play.

| Control | Action |
|---|---|
| WASD + mouse | Move and look |
| Shift | Sprint |
| E | Interact (hold on the crate) |
| Esc / click | Free / lock the mouse |

## Documentation

Open `Assets/Conquerror/InteractionSystem/Documentation/Documentation.html` in a browser. It includes a no-code guide, a component reference, code examples and learning links.
