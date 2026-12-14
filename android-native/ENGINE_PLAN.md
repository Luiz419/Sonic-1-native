# Native engine plan

## Source-derived facts

The supplied archive identifies itself as the 16-bit Sonic the Hedgehog disassembly. Its configuration selects Revision 1 and defines six zones: GHZ, LZ, MZ, SLZ, SYZ and SBZ. The archive includes GHZ level binaries, GHZ block/chunk data, GHZ collision data, GHZ palette data, object placement files, object assembly references, sprite mappings and audio source.

The disassembly build script assembles a Mega Drive ROM. This Android project will **not** execute that ROM. The native engine will reimplement gameplay and parse converted source assets.

## Runtime architecture

- Android host: lifecycle, immersive landscape mode, touch input.
- Renderer: OpenGL ES 2, camera-space sprite/tile batches.
- Simulation: fixed-step update, independent from rendering.
- World: chunks, 16x16 blocks, tile flips, palette indices and collision planes.
- Player: fixed-point position/velocity, ground/air modes, slope response, rolling and damage.
- Entities: data-driven placement plus native implementations for each object.
- Audio: Android audio backend with converted music and effects.

## Required validation

- Compare decoded tile/palette output against known GHZ source data.
- Validate block/chunk orientation and collision flags.
- Test player movement and collision at slopes, loops/edges, bridges and moving platforms.
- Test touch input and frame pacing on physical Android hardware.

## Scope guard

Do not add emulator cores, 68000 interpreters, Z80 interpreters or Mega Drive VDP emulation. Do not delete or rewrite the original disassembly archive. This folder is a separate native implementation.
