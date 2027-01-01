# Interview notes

## What invariant does the progression core protect?

Collectibles are identified, not merely counted: the `HashSet<int>` rejects a
second collection of the same ID. Checkpoints can only advance within configured
bounds. Falling records a death without erasing collected progress or the last
checkpoint. Completion is terminal.

## Why keep the core outside Unity?

The state model has no `UnityEngine` dependency, so the exact production source
can be compiled and checked by a small .NET console runner without opening a
scene. Unity tests remain useful for controller and scene integration, but are
a separate layer and were not run in this environment.

## What remains unproven?

The six standalone checks do not prove that the generated scene assigns unique
crystal IDs, that the controller wires all Unity events correctly, or that the
game builds or runs on a device. No frame-rate or profiler claim is made.
