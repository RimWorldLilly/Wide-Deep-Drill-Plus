# Wide Deep Drill Plus

RimWorld 1.7 extension for **Wide Deep Drill** (PackageId: `Natsuki.guangjue.deepdrill`). Requires Harmony 3.0.

## Features

### Drill footprint and placement
- Changes the manual `GuangJueDeepDrill` and automatic `GuangJueDeepDrill_Auto` ThingDefs to a 1x1 footprint.
- Sets both graphics to draw at 1x1.
- Moves the manual drill interaction cell to `(0, 0, -1)`, in front of the drill.
- Changes the required terrain affordance to `Walkable` and removes the `PlaceWorker_InvalidOverSubstructure` restriction from both drill definitions.

### Plus settings
The original Wide Deep Drill settings window is extended with two global settings:
- **Work speed factor:** default 1.0x, range 0.2x–500x. Overrides the original work-speed factor used by the manual drill.
- **Automatic drill work per tick:** default 1, range 1–60,000. Applied to the automatic drill's `workPerTick` property, both at startup and when an automatic drill is spawned.

Both values are saved in this mod's Mod Settings. The original per-resource enable/disable list is retained in a scrollable list.

## Requirements
- RimWorld 1.7
- Harmony 3.0
- Wide Deep Drill (`Natsuki.guangjue.deepdrill`)

## Installation and build
Place this mod in `RimWorld/Mods/Wide-Deep-Drill-Plus`, enable its dependencies, and run `Build.bat` from the mod root. The compiled DLL is written to `Assemblies/WideDeepDrillPlus.dll`.

The XML patches are under `1.7/Patches`. C# settings and Harmony patches are under `Source`.
