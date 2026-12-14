# Sonic 1 Native — Android native engine

This project is a native Android reimplementation. It does not execute a Mega Drive ROM and does not include a Mega Drive emulator.

## Current milestone: original Sonic player sprite

- Native Android activity and OpenGL ES 2 renderer.
- Touch controls for left, right and jump.
- Import the user's original Sonic 1 disassembly ZIP from inside the app.
- Reads artunc/Sonic.unc, palette/Sonic.bin and the standing-frame tile layout from the Sonic 1 source data.
- Builds Sonic's original 4bpp sprite texture at runtime and saves the imported art privately on the device.
- Basic horizontal movement and jump arc.

## Importing the original data

1. Open the app.
2. Tap **IMPORTAR SONIC 1**.
3. Select the genuine s1disasm-AS.zip archive (not the Sonic 2 Nick Arcade archive).
4. The app extracts only the original Sonic sprite art and palette it needs. The ZIP itself is not copied into the public repository.

The archive must contain:
- artunc/Sonic.unc
- palette/Sonic.bin

## What is still a placeholder

The ground strip and sky are temporary. Green Hill Zone's actual level art, background layers, tile mappings and collision have not been integrated yet. The standing sprite is currently used for the player; walk/run/roll animation frames are the next player-art task.

## Next milestones

1. Decode and render Green Hill's original level tiles, palette and background.
2. Decode the GHZ 16x16 Enigma mappings and 256x256 Kosinski chunk mappings.
3. Load GHZ level layout and spawn position.
4. Replace the simple movement test with Sonic's ground speed, inertia, slopes, rolling and collision.
5. Add rings, monitors, Motobug, Crabmeat, bridges and other GHZ objects.
6. Add the remaining zones, title screen, music/SFX and save data.

## Build

```sh
dotnet build Sonic1Native.csproj -c Release -f net10.0-android -p:AndroidPackageFormat=apk
```
