---
name: add-map-spawns
description: Add, change or remove T/CT spawn points of a map in CSPracticePlugin, or add a new map with its spawns - the provider data, MapNames, the map's spawn test class and the test run. Use when asked to add spawns or spawn points to a map ("dodaj spawnpointy", "dodaj spawn na mapę", "nowa mapa", "add spawns to de_nuke"), or when the user pastes CS2 getpos/setpos output for a map.
argument-hint: "<map, e.g. de_nuke> <T|CT> <getpos output or x y z per spawn>"
---

# Adding spawn points to a map

The spawns players reach with `.spawn <n>`, `.tspawn <n>` and `.ctspawn <n>` are fixed data in one provider class per map. Adding spawns means editing that data and the map's test class, then running the tests.

## 1. Collect the input

- **Map**: the CS2 map name, e.g. `de_nuke`. Find its constant in `CSPracticePlugin/Consts/MapNames.cs` and its provider in `CSPracticePlugin/MapProvider/Providers/<Map>SpawnsProvider.cs` (`de_nuke` → `MapNames.Nuke` → `NukeSpawnsProvider`). No provider yet: see "New map" below.
- **Team**: T (`TSpawnCoordinates`) or CT (`CTSpawnCoordinates`).
- **Positions**: three numbers X Y Z per spawn. In game a player stands on the spot and types `getpos` in the console; it prints `setpos <x> <y> <z>;setang <pitch> <yaw> <roll>`. Take the three numbers after `setpos` and ignore `setang`.

If the map, the team or any coordinate is missing or unclear, ask. Never invent or estimate coordinates.

## 2. Edit the provider

In `<Map>SpawnsProvider.cs`, in the team's dictionary:

- **Append** new spawns after the last one, numbered N+1, N+2, ... The keys are the numbers players type, so do not renumber existing spawns unless the user asks for it.
- Keys must run 1..N without gaps (test `SpawnNumbers_AreConsecutiveFromOne`; the invalid-number message prints the range). Removing a spawn therefore renumbers the ones after it: say so and confirm with the user first.
- Positions within a team must be distinct (test `SpawnPositions_AreDistinct`). If a new position equals an existing one, tell the user instead of adding it.
- Write each entry as `{ 9, new Vector(-1947.01001f, -1102.109985f, -351.96875f) },`: `float` literals with `f`, the user's digits with trailing zeros dropped (`1136.000000` → `1136f`, `-79.968750` → `-79.96875f`).
- Keep the file's style: tabs, and the UTF-8 BOM the provider files start with.

## 3. Update the map's test class

`CSPracticePlugin.Tests/MapProvider/Providers/<Map>SpawnsTests.cs` repeats the provider's positions; keep it in step:

1. In `SpawnCommand_ShouldNotReturnNull_ShouldBeEqual`, add a `[DataRow(".spawn <n>", CsTeam.<Team>, x, y, z)]` row per new spawn, next to the team's other `.spawn` rows, with exactly the provider's numbers.
2. The `.tspawn` / `.ctspawn` row for `CsTeam.Spectator` uses the team's **last** spawn: point it at the new last spawn.
3. In `SpawnCommand_ShouldReturnNull`, the rows with the first number past the end (`.spawn N+1` for that team, `.tspawn N+1` / `.ctspawn N+1`) must use the new N+1.

The checks inherited from `BaseSpawnsTest` (every spawn reachable, numbers consecutive, positions distinct, out of range gives nothing) need no edits.

## New map

1. `CSPracticePlugin/Consts/MapNames.cs`: add `public const string <Map> = "de_<map>";` unless it exists (`Train` already does).
2. Create `<Map>SpawnsProvider : BaseSpawnsProvider` modelled on `NukeSpawnsProvider`: `MapName => MapNames.<Map>`, both dictionaries filled (each team needs at least one spawn). Registration is automatic (assembly scanning): add nothing to DI.
3. Create `<Map>SpawnsTests : BaseSpawnsTest<<Map>SpawnsProvider>` in `CSPracticePlugin.Tests/MapProvider/Providers/`, modelled on `NukeSpawnsTests`, with a row for every spawn plus the `.tspawn` / `.ctspawn` and null rows described above.
4. Tests that use a map *without* a provider must keep using one: `MapResolverTests.Resolve_MapWithoutProvider_ReturnsNull` lists `MapNames.Train`, and `MapSpawnsInitializerTests` uses `MapNames.Train` as the unsupported map. When adding Train, remove that row and switch those tests to a map name that has no provider (for example `"de_unknown"`).

## 4. Verify

```bash
dotnet build CSPracticePlugin.sln
dotnet test --project CSPracticePlugin.Tests --filter "FullyQualifiedName~<Map>SpawnsTests"
dotnet test --solution CSPracticePlugin.sln
```

Everything must pass, including `MapResolverTests` and `PluginCompositionTests.EveryImplementation_IsRegistered` for a new map. The tests prove the data is consistent, not that a position is a good spot in the map: tell the user to check the new spawns in game with `.spawn <n>` / `.tspawn <n>` / `.ctspawn <n>`.

## 5. Report

Name the map, the team, the new spawn numbers with their coordinates, the files changed and the test result, and remind the user of the in-game check.
