# Trading Spot

Trading Spot is a RimWorld 1.7 mod. It adds one placeable spot per map where visiting traders and caravans gather to trade, instead of wandering the colony. Visitors can go there too, behind a mod setting.

This repo is a modernization of Kiame Vivacity's Trading Spot (`KiameV/rimworld-tradingspot`, original author TheUbie). GMT's Workshop fork (`2874517333`) supplied the T-Post look and Def values. The goal is the current game version with the same behavior.

This mod lives in RimWorld's `Mods` folder. Read `Mods\AGENTS.md` first: it has the game version, the core mods this mod must work with, and the read-only paths. This file only adds what is specific to this mod.

## What we never compromise on

Players have years of colonies built around this mod. Keep the things they rely on.

### 1. Same behavior as the original

Modernize, don't redesign. One spot per map, traders gather there, visitors optionally. New features only when Steven asks.

### 2. Old saves still load

Saves reference the `TradingSpot` building, the `WorldComp` class, and the `TradingSpot` namespace. Keep those names. Renaming one breaks every existing colony that used the mod.

### 3. Multiplayer safe

The mod works alongside the core mods in `Mods\AGENTS.md`, Multiplayer included. Any new game-state change goes through MP sync.

## A note from Steven

I dream big and like combining ideas in ways people don't expect. But this mod is small on purpose, and I want it to stay that way. Understand the real constraint, then make the smallest change that fully solves it. Deleting beats adding.

Channel both "measure twice, cut once" and "yagni". Fight scope creep. Try to honor the dev's intent in both a minimal and realistic fashion.

I'm still learning. When you do something non-obvious, tell me why in a line.

The rest of this document is meant to help you navigate the mod and make changes effectively. Think of these instructions less as "hard rules", more as "good defaults". My preferences in the prompt override anything here.

## Terminology

- **you** = the agent reading this file. **Steven** = the maintainer of this fork. **player** = someone running the mod in RimWorld.
- **spot** = the Trading Spot building. **visitors** = non-trader guests, sent to the spot only when the setting is on.

## The three ways to hurt yourself

1. **Pushing to `upstream`.** `origin` is Steven's fork (`Steve524/rimworld-tradingspot`). Push to `origin`. `upstream` (`KiameV/rimworld-tradingspot`) is for fetching only.
2. **Renaming what saves reference.** A changed `defName`, class name, or namespace silently drops the spot from old saves. See [Old saves still load](#2-old-saves-still-load).
3. **Shipping extra DLLs.** `0MultiplayerAPI.dll` is a build reference only (`Private=false`). Only `TradingSpot.dll` goes in `1.7/Assemblies/`.

## Building

```powershell
& 'C:\Users\Steven\.dotnet\dotnet.exe' build Source/TradingSpot.csproj -c Release
```

- Plain `dotnet` on PATH has no matching SDK on this machine. Use the full path above.
- The build references `Mods\Multiplayer\1.7\Assemblies\0MultiplayerAPI.dll` and `Mods\Harmony\1.7\Assemblies\0Harmony.dll` from the game folder.
- Output lands in `1.7/Assemblies/TradingSpot.dll`, which is tracked. Commit it only when the source change is meant to ship.

## Verifying

- **Validate Defs:** `rw_validate` can't read a mod folder directly. Run `powershell -NoProfile -ExecutionPolicy Bypass -File <toolbox>\team\snapshot.ps1 -Mod <this folder> -Forge <scratch> -Version <v>`, then `rw_validate` on `<scratch>`.
- **In game:** `gabs` → `games_start rimworld`, place a Trading Spot, then call a trade caravan with a debug action. Traders should go to the spot.
- **Read errors:** `rimworldforge` `rw_log_analyze` on `Player.log`.

## Pull requests

- Conventional commit titles, plain language: `fix(build): point the Multiplayer API reference at Mods\Multiplayer`.
- Body: the problem in a sentence or two, then how you fixed it, then what you checked.
- One request is one PR.

## Where code lives

- `About/` - mod metadata for RimWorld 1.7.
- `Defs/ThingDefs_Buildings/` - the Trading Spot building def.
- `Languages/` - 11 translations. Keep keys and `DefInjected` paths in sync with any renamed def.
- `Source/` - C# in an SDK-style .NET 10 project. `TradingSpot.cs` holds the building and its tick; `Settings.cs` holds mod settings and Harmony setup.
- `Textures/` - the T-Post art.

## Taste

- Trader and visitor behavior lives in the building tick. Harmony has zero patches today. Keep Harmony in `modDependencies` and `loadAfter` anyway, per Steven.
- Match the existing code style. Small, readable diffs over clever ones.
- If a rule here fights the task in front of you, say so loudly and get Steven's sign-off before breaking it.
