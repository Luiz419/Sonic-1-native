# Sonic 1 Native — Android engine bootstrap

This folder starts a **native Android game implementation**. It does not contain or call a Mega Drive emulator.

## Current milestone

- .NET for Android application target.
- Fullscreen landscape activity.
- OpenGL ES 2 rendering surface.
- Touch controls wired to a small native movement test.
- Continuous render loop with frame delta time.

The red rectangle is only a temporary player placeholder. It is **not** Sonic artwork and this is **not yet a playable Green Hill build**.

## Next implementation milestones

1. Decode the original disassembly's 4bpp art and palettes into engine textures.
2. Parse the original GHZ level layout, 16x16 block mappings and 256x256 chunk mappings.
3. Implement Sonic movement state, ground angle, slopes, rolling, jumping and collision sampling.
4. Load GHZ object placements and implement rings, monitors, bridges and enemies.
5. Add title screen, music/SFX, save data and Marble Zone transition.

## Build

Open this folder in an environment with the .NET 10 Android workload installed and build:

```sh
dotnet build Sonic1Native.csproj -c Release
```

The uploaded disassembly is the data/reference source. It is not copied into this folder yet; asset conversion will be added as a separate, reproducible import step.
