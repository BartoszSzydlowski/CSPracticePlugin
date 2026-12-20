# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

A server-side Counter-Strike 2 plugin built on CounterStrikeSharp (`CounterStrikeSharp.API` 1.0.381, .NET 10). The plugin needs CounterStrikeSharp v1.0.369 or later on the server, the first release on the .NET 10 runtime; a plugin targeting a newer .NET than the server's CounterStrikeSharp does not load. It is for practice servers: in chat a player types `.spawn <number>` to be teleported to that spawn of the team they are in, or `.tspawn <number>` / `.ctspawn <number>` for a terrorist / counter-terrorist spawn whatever their team, on the current map.

## Commands

```bash
dotnet build CSPracticePlugin.sln
dotnet test --solution CSPracticePlugin.sln
```

`global.json` pins the .NET 10 SDK and switches `dotnet test` to Microsoft.Testing.Platform (MSTest 4 runs only there). In that mode a solution or project is passed with `--solution` / `--project` (a positional path is rejected) and MSTest options such as `--filter` go straight on the command line:

```bash
dotnet test --project CSPracticePlugin.Tests --filter "FullyQualifiedName~MirageSpawnsTests"
dotnet test --project CSPracticePlugin.Tests --filter "Name=Map_ResolvesToItsProvider"
```

Tests need no CS2 server.

`./build.sh` (bash), `build.ps1` (PowerShell) and `build.cmd` (Windows command prompt, independent of PowerShell; zips with Windows' own `%SystemRoot%\System32\tar.exe`) restore, build and test in Release, and zip the plugin to `artifacts/CSPracticePlugin.zip` (`--skip-tests` / `-SkipTests` to skip the tests). They do not read or check the version; only the release workflow does. Keep the three scripts in step; the release workflow runs `build.sh` and renames the zip to `CSPracticePlugin-v<version>.zip`.

Releases are started by hand in GitHub (Actions > Release > Run workflow, `.github/workflows/release.yml`); pushing a tag does not release. The workflow only runs for the repository owner, reads the version from `ModuleVersion` in `MainPlugin.cs`, fails if tag `v<version>` already exists (so raise `ModuleVersion` first), runs `build.sh` (DLL zipped under `addons/counterstrikesharp/plugins/CSPracticePlugin/`) and creates the release and tag at the commit it ran on.

## Architecture

**Composition.** CounterStrikeSharp finds `IoC/DependencyInjection` (`IPluginServiceCollection<MainPlugin>`), adds logging (`ILogger<T>` is injectable), and resolves `MainPlugin` inside one scope that lives as long as the plugin. `DependencyInjection` only lists the modules: each folder registers its own services in a `<Folder>ServiceCollectionExtensions` class with an `Add...()` method (`AddChatCommands`, `AddMapSpawnsProviders`, ...); new modules get one there and a call in `DependencyInjection`. Classes implementing `IChatCommand`, `IBaseSpawnsProvider`, `IGameEventHandlers` or `IPluginListeners` are registered by assembly scanning (`IoC/ServiceCollectionScanExtensions.AddScopedImplementationsOf<T>`, Scrutor), so adding one needs no registration line. Scrutor comes from CounterStrikeSharp's dependencies and the host's copy is used at runtime: do not ship it or add a separate package version. `PluginCompositionTests.EveryImplementation_IsRegistered` fails when such a class is not registered. Everything is registered `AddScoped`, so scoped services are effectively per-plugin singletons. Stateful services rely on this: `SpawnCommandHandler` (current spawns) and `IMapContext` (current map) are shared by everyone who injects them.

**`MainPlugin` only wires things up.** `Load` passes every `IGameEventHandlers` and `IPluginListeners` from DI to CounterStrikeSharp's `RegisterAllAttributes`, which registers their `[GameEventHandler]` / `[ListenerHandler<T>]` methods. Those methods must be `public` (CounterStrikeSharp reflects over public methods only). A new event or listener class only has to implement the marker interface; scanning registers it. On a hot reload `OnMapStart` does not fire, so `Load` initializes the running map itself.

**Chat command flow.** `EventPlayerChat` → `Events/PlayerChatEventHandler` → `ChatCommandDispatcher.TryExecute`:
1. `ChatCommandParser` splits `.name args` (prefix `.`). Every message starting with `.` is logged with player name and SteamID, known command or not; other chat is ignored.
2. The dispatcher looks the name up among all `IChatCommand` registrations (`Names`, case-insensitive; a name registered twice throws at startup).
3. The arguments must match the command's `ArgumentsPattern`; otherwise the player gets `Usage`. On a match, `Execute` receives the `Match` and reads named groups.

`EventPlayerChat` is a post event: returning `Handled` does not hide the message from other players.

To add a chat command: a folder `Commands/<Name>/` with the `IChatCommand` class and a `<Name>ChatCommandRegexes` class (`internal static partial`, `[GeneratedRegex]` methods), and nothing else: scanning registers it. Use `[0-9]`, not `\d`, for numbers that go to `int.Parse`. Shared command infrastructure lives in `Commands/Common`.

**Spawn commands.** `Commands/Spawn/SpawnChatCommandBase` parses the number and calls `SpawnCommandHandler.TeleportToSpawn(player, team, number)`; each subclass (`SpawnChatCommand`, `TSpawnChatCommand`, `CtSpawnChatCommand`) only names itself and chooses the team in `GetSpawnTeam(playerTeam)`. `TeleportToSpawn` refuses a team without spawns (spectators using `.spawn`) and dead players, and tells the player why.

**Map spawns.** `MapProvider/Providers/<Map>SpawnsProvider` holds one map's T and CT spawns (keys are spawn numbers, which must run 1..N without gaps: the invalid-number message prints the lowest and highest key as a range). Providers are registered by scanning; `MapResolver` picks one by map name (`Consts/MapNames`). On map start `MapStartListener` → `MapSpawnsInitializer` stores the map name in `IMapContext` and copies the provider's spawns into `SpawnCommandHandler`. An unsupported map leaves the previous map's spawns in place. To add spawns or a map, follow the project skill `.claude/skills/add-map-spawns/SKILL.md`.

## Tests

- `CSPracticePlugin.Tests` mirrors the plugin's folders: the tests of `CSPracticePlugin/<Folder>/X.cs` live in `CSPracticePlugin.Tests/<Folder>/XTests.cs` with namespace `CSPracticePlugin.Tests.<Folder>` (map tests in `MapProvider/Providers/`, their base `BaseSpawnsTest` in `MapProvider/Common/`). Shared test infrastructure (`ContainerTestBase`, `TestServices`) is in `Common/`; `MSTestSettings.cs` stays at the root.
- Anything that calls CounterStrikeSharp's native API cannot run in tests: constructing `MainPlugin` (the `BasePlugin` constructor calls native code), `CCSPlayerController`, teleporting, printing to chat. `Vector` is managed and fine. Keep logic reachable through methods that take no player, as `SpawnCommandHandler.GetSpawn`, `ChatCommandDispatcher.Resolve` and `SpawnChatCommandBase.GetSpawnTeam` / `ParseSpawnNumber` do. `BaseSpawnsTest.SpawnFromChat(text, playerTeam)` works for all three spawn commands.
- `TestServices.Build()` builds the container the way CounterStrikeSharp does, with `ValidateOnBuild`. Test classes that need it derive from `ContainerTestBase`, which builds it and opens the plugin's scope before each test (its `[TestInitialize]` runs before a subclass's own), disposes both after, and offers `GetService<T>()` / `GetServices<T>()`; do not repeat that setup in a test class. `PluginCompositionTests` use it to check that `MainPlugin`'s dependencies resolve and that event/listener method signatures fit `RegisterAllAttributes`, failures that would otherwise only appear when the server loads the plugin.
- `BaseSpawnsTest<TProvider>` runs the real code: it initializes the map like `OnMapStart`, and `SpawnFromChat(text, team)` goes through the real dispatcher and spawn command (no mocks; only the teleport is skipped). Every map test class inherits its checks (each spawn reachable, numbers consecutive, positions distinct, out-of-range and malformed input give `null`). Each provider has a `<Map>SpawnsTests` class: it sets `MapName` and adds `[DataRow]` positions checked with `AssertPosition`; a new map needs one too.
- The positions in `MapProvider/Providers` are the real spawns. The `[DataRow]` rows in a map's test class repeat them, so a changed spawn must be changed in both places.

## Conventions

Tabs, file-scoped namespaces, namespace matches the folder, one public type per file. A `Common/` folder holds a feature's shared interfaces and infrastructure, next to folders with its concrete implementations (`MapProvider/Common` + `MapProvider/Providers`, `Commands/Common` + `Commands/Spawn`).
