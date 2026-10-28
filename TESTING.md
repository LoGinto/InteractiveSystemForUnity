# Testing checklist

The package was written without access to the Unity editor, so this is its first real run. Work through the list and note anything that fails.

## 1. Set up

1. Create a new **3D** project in Unity 6 (Built-in, URP or HDRP all work).
2. Get the repo: `git clone` it, or download the ZIP from GitHub.
3. Copy the `Assets/Conquerror` folder into your project's `Assets` folder.
4. Wait for the compile. The Console should show **no errors**. If it does, copy the first error line (file, line, message).
5. Run `Conquerror > Interaction > Validate Setup`. Everything should say `[OK]` except the two scene checks, which only pass once a scene has an Interactor and prompt UI.
6. If asked, import the TMP Essential Resources.

## 2. Demo scene

Run `Conquerror > Interaction > Build Demo Scene`. Check the Console for errors, then press Play. Click the Game view if the mouse is not captured. Esc releases the cursor, a click captures it again.

| Step | What to do | Expected |
|---|---|---|
| Start | Look around, walk with WASD, Shift to sprint | Smooth movement, a small crosshair dot |
| Lever | Walk to the west wall (left, near the start), look at the lever, press E | Prompt "[E] Pull lever". Lever tilts and the lamp on the right lights up. Press again to turn it off |
| Door | Walk to the first doorway in the middle of the hall, press E | Prompt "[E] Open door", door swings away from you. Prompt becomes "Close door" |
| Crate | Go through, face the crate on the right, **hold** E for 2 seconds | Prompt "[E] Hold to search crate", ring fills, a red key appears on top. Releasing early resets the ring |
| Key | Look at the red key, press E | Toast "Picked up the red key.", the key disappears |
| Locked door | Go to the far door. Check it first with and without the key | Without key: prompt "Locked - find the red key" and toast on E. With key: "[E] Open door", it slides into the wall |
| NPC | Face the blue capsule on the left, press E | Prompt "[E] Talk", toast with the placeholder line |
| Treasure | Go through the far door, face the gold cube, press E | Toast "You found the treasure. Demo complete." |
| Highlight | Look at any interactable | It tints yellow while focused |

## 3. Other configurations

- **Input handling:** in `Edit > Project Settings > Player > Active Input Handling`, test `Input System Package (New)`, `Input Manager (Old)` and `Both`. Unity restarts after each change. Interaction and movement should work in all three.
- **Sphere mode:** select `DemoPlayer`, set the Interactor's Mode to `SphereClosestInFront`. Standing near objects should focus the closest one in front of you, and walls should block objects behind them.
- **Keys:** change the Interactor's Key to F and check the prompt label follows.

## 4. If something fails

Send back:
- Unity version (for example 6000.0.x), render pipeline, and Active Input Handling setting
- The first Console error with its file and line, or a description of what you saw
- The result of `Validate Setup`

## 5. Before committing back to the repo

Unity will have generated `.meta` files next to every file. Commit them.
