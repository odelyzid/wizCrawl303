# wizCrawl303

A top-down 2D roguelike in the style of **Dungeon Crawl Stone Soup** — built as a spin-off / tech demo alongside the Greyrose Wizard101 emulator. Same C# .NET 8 architecture, no dependencies beyond RogueSharp.

## Features

- **ASCII console render** — 80×25 terminal, FOV shadowcasting, sidebar stats, 5-line message log
- **BSP dungeon generation** — rooms + corridors, stairs, deterministic seed support
- **14 monster types** — rat → dragon, each with stat table, depth range, and AI behavior (pursue / flee / wander)
- **Bump-to-attack combat** — d20+ATK vs 10+DEF, damage, death, XP, level-up (+5 HP / +1 ATK / +1 DEF)
- **Full item system** — 6 categories (weapons, armor, shields, potions, scrolls, gold), procedural loot by depth, equip with ATK/DEF bonuses
- **Inventory management** — 26-slot pack, `i` for inventory screen, equip/unequip/drop/quaff/read
- **Turn-based** — energy system (move=100, attack=150, pickup=50)
- **Multiplayer ready** — launcher menu (solo / connect to server), standalone TCP server with per-client game loops

## Quick Start

```bash
# Build
dotnet build WizCrawl303.sln

# Run solo
dotnet run --project WizCrawl303/WizCrawl303.csproj

# Run with seed
dotnet run --project WizCrawl303/WizCrawl303.csproj -- --seed 0xDEADBEEF

# Start server (for multiplayer)
dotnet run --project WizCrawl303.Server/WizCrawl303.Server.csproj

# Run tests
dotnet test WizCrawl303.Tests/WizCrawl303.Tests.csproj
```

## Controls

| Key | Action |
|-----|--------|
| Arrow keys / Numpad | Move (8 directions) |
| `5` / `.` / `s` | Wait |
| `g` | Pick up item |
| `d` | Drop item |
| `i` | Inventory (select to use/equip) |
| `e` | Equip from inventory |
| `u` | Unequip (w)eapon / (a)rmor / (s)hield |
| `?` | Help |
| `q` | Quit |

## Architecture

```
Program.cs              → Launcher (solo / connect)
  ├── World             → Static singleton (map, player, monsters, items, FOV, RNG)
  ├── TurnEngine        → Player action → world reacts → monster AI → repeat
  ├── Renderer          → Console ASCII render (FOV overlay, sidebar, message log)
  ├── InputHandler      → Keyboard → Command enum
  ├── DungeonBuilder    → BSP room-and-corridor generator
  ├── CombatSystem      → d20+ATK vs 10+DEF, XP, level-up
  ├── ItemActions       → Pickup, drop, equip, unequip, quaff, read
  └── FovManager        → RogueSharp shadowcasting + explored-set tracking

WizCrawl303.Server/
  ├── GameServer        → TcpListener accept loop
  └── ServerSession     → Per-client game loop (own World, send frame, receive key)
```

## Testing

51 unit tests across 7 classes — RNG determinism, map generation, combat formulas, item creation, equipment, inventory, monster stats, energy system, item actions. Run with `dotnet test`.

## Project Structure

| Directory | Contents |
|-----------|----------|
| `WizCrawl303/` | Game client (entrypoint, world, actors, items, combat, AI, render, input, networking) |
| `WizCrawl303.Tests/` | xUnit test project (51 tests) |
| `WizCrawl303.Server/` | Standalone TCP server for multiplayer mode |

## Dependencies

- [RogueSharp](https://github.com/FaronBracy/RogueSharp) v4.2.0 — map management, FOV, pathfinding
- .NET SDK 8.0+
- No other external dependencies

## License

Same as Greyrose — see parent repository.
