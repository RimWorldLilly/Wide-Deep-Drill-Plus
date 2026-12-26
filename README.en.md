# Wide Deep Drill Plus

A **RimWorld 1.7** extension for Wide Deep Drill.

The mod targets the original manual drill (`GuangJueDeepDrill`) and automated drill (`GuangJueDeepDrill_Auto`). Their placement, appearance, and work values can be configured in **Options > Mod Settings > Wide Deep Drill Plus**.

## Features

- Configure the occupied footprint and graphic draw size independently for the manual and automated drills.
- Configure the manual drill's worker interaction-cell X/Z offset.
- Select a terrain affordance from the actual `TerrainAffordanceDef` database for both drills.
- Independently bypass the over-substructure placement restriction for either drill.
- Configure the manual drill work-speed multiplier and automated drill work per tick.
- Disable any override to restore the original Def value captured before this mod changes it. Settings are saved in Mod Settings and applied immediately in game.

## Mod settings

### Manual deep drill

| Option | Description | Default |
|---|---|---:|
| Override footprint | Changes the occupied building size. X and Z are configurable separately. | On, 1×1 |
| Override draw size | Changes the graphic's X/Z draw size. | On, 1×1 |
| Override interaction cell | Changes the worker interaction-cell X/Z offset. | On, (0, -1) |
| Bypass over-substructure restriction | Bypasses the original `PlaceWorker_InvalidOverSubstructure` check for this drill only. | On |

### Automated deep drill

| Option | Description | Default |
|---|---|---:|
| Override footprint | Changes the occupied building size. X and Z are configurable separately. | On, 1×1 |
| Override draw size | Changes the graphic's X/Z draw size. | On, 1×1 |
| Bypass over-substructure restriction | Bypasses the original `PlaceWorker_InvalidOverSubstructure` check for this drill only. | On |

### Shared settings

| Option | Description | Default |
|---|---|---:|
| Override terrain affordance | Applies a terrain affordance selected from the game's registered definitions to both drills. | On, Walkable |
| Override work speed | Overrides the original Wide Deep Drill work-speed factor. When disabled, the original setting is used. | On, 1.0× |
| Override automated work per tick | Changes the automated drill's `workPerTick`. When disabled, the original Def value is used. | On, 1 |
| Reset to defaults | Restores all Plus options to values matching the previous Plus behavior. | Button |

**Value ranges**

- Footprint X/Z: 1–20 cells
- Draw size X/Z: 0.1–20
- Interaction-cell X/Z offset: -10–10
- Work-speed multiplier: 0.2×–500×
- Automated work per tick: 1–60,000

Disabling an override restores the corresponding original Def value. The terrain selector is populated from the game's registered definitions, so terrain affordances added by other mods can also be selected.

## Original drill settings window

The original Wide Deep Drill settings window remains available. Its per-resource mining enable/disable list is retained there in a scrollable list. The Plus work-speed and automated work-per-tick settings can also be adjusted in that window.

## Applying and saving settings

- Changes made in Mod Settings are applied to the Defs immediately.
- Changing a graphic draw size invalidates the cached graphic so it is recreated with the new size.
- Values are stored in this mod's Mod Settings, not in individual saves.
- Saved options are applied to the drill Defs after game startup has finished loading them, and numeric fields are initialized from the loaded values.
- Existing drills refer to shared Def data for the affected properties. A footprint change also affects subsequent placement and building-size checks.

## Requirements

- RimWorld 1.7
- Harmony 3.0
- [Wide Deep Drill](https://steamcommunity.com/sharedfiles/filedetails/?id=3628875027) (PackageId: `Natsuki.guangjue.deepdrill`)

## Installation and build

Install the mod at `RimWorld/Mods/Wide-Deep-Drill-Plus` and enable its dependencies. Run `Build.bat` from the repository root. It builds `Source/WideDeepDrillPlus.csproj` and writes the DLL to `1.7/Assemblies/WideDeepDrillPlus.dll`.

- C# source: `Source/WideDeepDrillPlus.cs`
- Project: `Source/WideDeepDrillPlus.csproj`
- Patches: runtime Def changes and Harmony patches; no XML Def patches are used.

## Original mod and attribution

This extension targets 時穂's [Wide Deep Drill](https://steamcommunity.com/sharedfiles/filedetails/?id=3628875027). It extends the original drills and retains the original per-resource allow list rather than replacing those features.
