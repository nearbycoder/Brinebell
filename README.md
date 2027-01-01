# Brinebell

A tiny fish with a taste for the moon. Brinebell is a first-person feeding adventure: swim, bite, carve and grow through nine dives across Citrus Shoals, The Hanging Sea and Starwater, break guardian shields, and finish by eating the Bell Moon.

- **Unity edition:** open this folder in Unity `7000.0.0b2` and play `Assets/Scenes/Brinebell.unity`. Rendering uses the Universal Render Pipeline.
- **Browser edition:** `docs/play` (Three.js), served by GitHub Pages at `/play`.
- **Models:** procedural geometry baked with [Bloodshot](https://github.com/anomalyco/bloodshot) into `Assets/Resources/Sculptures.txt`.

## Controls

WASD swim, mouse aim, hold left click to bite, right click or F to find food, Space rises, C dives, Shift sprints, Tab opens upgrades. Touch devices get an on-screen pad and buttons.

## Building

```
Unity -batchmode -quit -projectPath . -buildTarget <Linux64|Win64|OSXUniversal|WebGL|iOS|Android> \
  -executeMethod Brinebell.Editor.ReleaseBuild.Run
```

## Checks

`node docs/play/sim.mjs --all --upgrade` plays the whole campaign headlessly (Node 24+).
