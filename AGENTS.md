# wizCrawl303 — Top-Down 2D Roguelike (DCSS-style)

> C# .NET 8 console roguelike in the style of Dungeon Crawl Stone Soup, built
> using the same architectural conventions as the Greyrose Wizard101 emulator.

## Build

- **Solution:** `WizCrawl303.sln` — 3 projects (client, tests, server)
- **Dependencies:** `RogueSharp` v4.2.0 (map management, FOV via shadowcasting, pathfinding)
- **Requires:** .NET SDK 8.0 or later
- **csproj quirks:** `ImplicitUsings` and `Nullable` are **disabled**
- **Build:** `dotnet build wizCrawl303/WizCrawl303.sln`
- **Run (solo):** `dotnet run --project wizCrawl303/WizCrawl303/WizCrawl303.csproj` — shows launcher menu (1 = solo, 2 = connect to server)
- **Run (server):** `dotnet run --project wizCrawl303/WizCrawl303.Server/WizCrawl303.Server.csproj`
- **Seed run:** `dotnet run --project wizCrawl303/WizCrawl303/WizCrawl303.csproj -- --seed 0xDEADBEEF`
- **Tests:** `dotnet test wizCrawl303/WizCrawl303.Tests/WizCrawl303.Tests.csproj`

## Architecture

- **Entrypoint:** `Program.cs` — launcher menu (solo / connect), CLI arg dispatch, game loop { render, input, process, worldReacts }
- **World** — static singleton holding map, player position, FOV, RNG, turn count (mirrors DCSS `env` + `you`)
- **Rng** — custom XorShift128+ for deterministic seeded generation
- **EnergySystem** — variable action-cost turn system (move=100, attack=150, etc.)
- **TurnEngine** — player action → world_reacts → monster moves → repeat
- **FovManager** — wraps RogueSharp `FieldOfView.ComputeFov()` with explored-set tracking
- **DungeonBuilder** — BSP room-and-corridor map generator
- **Renderer** — console ASCII render with FOV overlay, sidebar, message log
- **InputHandler** — keyboard → Command enum dispatcher (now also has `MapKey(ConsoleKeyInfo)` for server-side processing)
- **MessageLog** — ring buffer of colored game messages

## Subsystems

| Folder        | Contents                                    |
|---------------|---------------------------------------------|
| `Map/`        | `DungeonBuilder.cs` — room-corridor gen     |
| `Actors/`     | `Actor.cs`, `Player.cs` — entity base       |
| `Fov/`        | `FovManager.cs` — shadowcasting + explore   |
| `Input/`      | `InputHandler.cs`, `Command.cs` — key maps  |
| `Render/`     | `Renderer.cs`, `Colors.cs`, `MessageLog.cs` |
| `Combat/`     | Bump combat, d20+ATK vs 10+DEF, XP/level-up |
| `Items/`      | 6 categories, procedural loot, inventory, equipment |
| `Ai/`         | Pursue/wander/flee behaviors per monster type |
| `Networking/` | `GameClient.cs`, `GameProtocol.cs`, `RemoteRenderer.cs` — TCP client + frame render |
| `Data/`       | `Populator.cs` — monster/item level population |

## Multiplayer Architecture

| Component | Project | Description |
|-----------|---------|-------------|
| **Client** | `WizCrawl303` | Launcher menu → solo (local game loop) or connect (TCP client, receives remote frames) |
| **Server** | `WizCrawl303.Server` | Standalone console app, `GameServer.cs` + `ServerSession.cs`, accepts multiple clients |
| **Protocol** | `Networking/GameProtocol.cs` | Length-prefixed text messages over TCP; frame, keypress, gameover message types |
| **Frame format** | `ServerFrameBuilder.cs` | Server renders game state to a pipe-delimited string (cells, colors, sidebar, messages) |
| **Client render** | `RemoteRenderer.cs` | Parses incoming frame, renders to local console |

The server follows the Greyrose pattern: `TcpListener` accept loop → `ThreadPool.QueueUserWorkItem` per client → each `ServerSession` runs its own game loop with its own `World` instance. The server renders frames and sends them to clients as text; clients render the received frames. Clients send `ConsoleKeyInfo` back to the server.

## Testing

- **51 unit tests** across 6 test classes (Rng, DungeonBuilder, Combat, Items, Monster, ItemActions, EnergySystem)
- **Static analysis:** `.editorconfig` with naming conventions and code-quality rules
- **No parallelization:** `xunit.runner.json` sets `parallelizeTestCollections: false` due to shared static `World` state

## Key Conventions

- Static-heavy architecture, no DI, no interfaces — mirrors Greyrose/Wizard101 style
- Hardcoded constants in `DefaultGameData.cs`, `GameConfig.cs`
- Pulled-back scope ("Light Crawl"): map + combat + items. Magic/skills/save as stretch

## Phase Plan

1. **Phase 1 (done):** Map generation (BSP rooms+corridors), FOV (RogueSharp shadowcasting), turn-based movement, energy system, console ASCII render, message log
2. **Phase 2 (done):** 14 monster types with stat tables, bump-to-attack combat, pursue/wander/flee AI, monster population by depth, XP + level-up every 10 XP
3. **Phase 3 (done):** 6 item categories, procedural loot by depth, equipment with ATK/DEF bonuses, floor-item rendering, inventory screen, drop/equip/unequip commands, monster loot drops
4. **Phase 4 (done):** Testing — xUnit test project (51 tests), `.editorconfig` static analysis, launcher menu (solo vs. connect to server), TCP network layer, standalone server project

## Known Limitations

- Console render requires interactive console (no redirected stdin)
- Single dungeon branch only (depth increases, no branches yet)
- Energy system implemented but all actions currently cost 100
- Potions of poison don't have a remove-affliction mechanic
- Scroll of mapping reveals entire level (no gradual explore)
- Multiplayer: server generates independent world per client (not shared); no authentication, no persistent state
- Server uses synchronous blocking reads per session (ThreadPool per client — doesn't scale beyond ~100 concurrent)
