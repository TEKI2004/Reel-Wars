# Reel Wars

**Reel Wars** is a local two-player, real-time strategy game developed in Unity. Players take control of opposing movie studios, recruit iconic film-inspired characters, unlock new movie genres, and compete to destroy each other's studio.

The game combines automatic unit combat, resource management, branching progression, passive abilities, and interactive quick-time events (QTEs).

## Gameplay

Two players compete on a shared battlefield, each controlling a movie studio positioned on opposite sides of the arena.

The objective is simple: **destroy the opponent's studio before your own is destroyed.**

Players manage their resources and purchase units, which automatically advance toward the opposing studio, engage enemies, and attack targets within range.

Each player can independently develop their studio, choose new movie genres, and activate temporary advantages through special gameplay events.

### Core mechanics

#### Units and combat

Units are divided into three roles:

| Role | Description |
|---|---|
| **Melee** | Close-range units that engage enemies directly. |
| **Ranged** | Units capable of attacking from a greater distance. |
| **Heavy** | Generally more expensive units with distinct combat statistics, often emphasizing durability or damage. |

Every unit has configurable attributes, including cost, health, damage, attack range, attack cooldown, and movement speed.

Once spawned, units move and fight automatically. They detect nearby enemies, select targets, and attack according to their combat statistics.

Units can also receive special effects from their current movie genre.

#### Box Office – Economy

**Box Office** represents the player's available money.

Money is primarily used to purchase units. Players receive additional money by destroying enemy units and successfully completing Simon QTE challenges.

The amount awarded for defeating a unit depends on its cost and the configured reward multiplier.

Attempting to spawn units while the studio's spawn area is occupied results in a money penalty. The penalty scales with the player's current Popularity tier.

#### Popularity – Progression

**Popularity** represents the player's progression throughout the match.

Destroying enemy units and completing Simon QTE challenges awards Popularity points. Reaching predefined thresholds increases the player's tier and unlocks new movie genres.

Each player progresses independently.

Popularity is displayed through a vertical meter beside each studio, providing visual feedback about the current score, progression thresholds, and Oscar Season status.

#### Movie genres

Genres form a branching progression system. Each genre defines:

- Three available units: Melee, Ranged, and Heavy.
- A passive ability affecting combat or economy.
- The next genres available for selection.

When a new genre becomes available, the player selects one of two options through an animated selection interface.

The selection replaces the player's available unit lineup and updates their passive ability. Already spawned units retain the passive ability assigned when they were created.

### Genre progression

The default game configuration provides the following progression:

```text
Black & White
├── Classic
│   ├── Drama
│   └── Comedy
└── Modern
    ├── Action
    └── Sci-Fi
```

| Genre | Melee | Ranged | Heavy | Passive |
|---|---|---|---|---|
| Black & White | Chaplin | Cameraman | King Kong | None |
| Classic | Zorro | Columbo | Frankenstein | Death Refund |
| Modern | Indiana Jones | Rambo | Terminator | Critical Hit Chance |
| Drama | Forrest Gump | The Godfather | Titanic | Last Stand |
| Comedy | Mr. Bean | Jack Sparrow | Shrek | Dodge Chance |
| Action | Deadpool | John Wick | Hulk | Regeneration |
| Sci-Fi | Darth Vader | Neo | Thanos | First Attack Bonus |

An additional **Horror** genre is defined through the external configuration, featuring Chucky, Ghostface, Pennywise, and the Lifesteal passive ability.

With the current default maximum tier of 3, Horror is not reachable through normal genre progression. It can be selected as the starting genre or used in custom configurations.

### Passive abilities

Passive abilities introduce different strategic advantages.

| Ability | Effect |
|---|---|
| **Dodge Chance** | Provides a chance to avoid incoming damage entirely. |
| **Critical Hit Chance** | Provides a chance to deal double damage. |
| **First Attack Bonus** | Increases the damage of a unit's first attack. |
| **Lifesteal** | Restores health based on damage dealt. |
| **Regeneration** | Gradually restores health over time. |
| **Last Stand** | Restores a portion of maximum health after the first otherwise lethal hit. |
| **Death Refund** | Returns part of a unit's purchase cost when it dies. |

Passive abilities also apply to studios where relevant, with adjusted effects for balance.

For example, studio regeneration and Last Stand use reduced effectiveness compared to units. The First Attack Bonus passive gives the studio a special defensive effect: the first attacker is eliminated after its attack has been processed.

### Oscar Season

**Oscar Season** is a temporary power-up event activated when a player reaches maximum Popularity.

During the event:

- The studio's Oscar trophy moves onto the battlefield.
- An animated timer displays the remaining duration.
- The player's units receive increased movement and attack speed.
- Additional Popularity gains are temporarily disabled.

Once Oscar Season ends, the temporary bonuses are removed, the trophy returns to its original position, and Popularity is reset to the configured threshold.

Each player has an independent Oscar Season controller, allowing both studios to experience the event separately.

### Simon QTE

The game features a Simon-style quick-time event system designed to introduce additional player interaction during automatic combat.

At configurable intervals, each player receives a sequence of four directional inputs to memorize and reproduce.

The sequence is displayed before the player can enter it. Each input must be completed within the configured time limit.

An incorrect input or timeout causes the sequence to be replayed, allowing another attempt.

Successfully completing the sequence awards Box Office money and Popularity points.

The system also adapts the frequency of challenges based on the players' relative economic and progression states. Players at a disadvantage can receive challenges sooner, and players without units can receive them more frequently.

Simon QTE supports both keyboard and mouse interaction.

## Controls

Both players share a single keyboard. Gameplay buttons can also be clicked with the mouse.

| Action | Player 1 (Left) | Player 2 (Right) |
|---|---|---|
| Spawn Melee | `1` | `←` |
| Spawn Ranged | `2` | `↓` |
| Spawn Heavy | `3` | `→` |
| Choose upper genre | `W` | `Right Shift` |
| Choose lower genre | `S` | `Right Ctrl` |
| Simon QTE – Up | `W` | `Numpad 8` |
| Simon QTE – Right | `D` | `Numpad 6` |
| Simon QTE – Down | `S` | `Numpad 5` |
| Simon QTE – Left | `A` | `Numpad 4` |

**Pause / Resume:** `Esc`, `Enter`, `Numpad Enter`, or `Space`.

The game can also be resumed using the on-screen button. After a match ends, the result screen displays the winner and match duration and provides a rematch option.

The current gameplay input bindings are keyboard-based; native gamepad gameplay bindings are not configured.

## User interface

The interface uses Unity UI Toolkit alongside world-space visual elements.

Main components include:

- **Clapperboard HUD:** Displays each player's name, current genre, passive ability, available units, unit costs, and Box Office balance.
- **Genre selection:** An animated two-option interface for choosing the next genre.
- **Popularity meters:** World-space indicators showing progression and Oscar Season status.
- **Oscar Season timer:** Displays the remaining duration of the temporary power-up.
- **Simon QTE panels:** Present directional sequences, input feedback, and time limits.
- **Combat feedback:** Floating damage-related effects, monetary rewards, Popularity rewards, and passive ability indicators.
- **Game screens:** Loading, pause, and match-result screens.

The interface provides visual feedback for unsuccessful purchases, blocked spawn areas, and changes to game resources.

## Technology

| Component | Technology |
|---|---|
| Game engine | Unity 6 (6000.4.0f1) |
| Programming language | C# |
| Rendering | Universal Render Pipeline (URP) |
| User interface | Unity UI Toolkit, TextMesh Pro |
| Input | Unity Input System |
| Configuration | JSON, Newtonsoft.Json, ScriptableObjects |
| External 3D models | glTFast (GLB) |
| Inspector tooling | Odin Inspector |

The game is designed primarily for local, two-player desktop gameplay.

## Getting started

### Requirements

- Unity Hub
- Unity Editor **6000.4.0f1**
- Git
- Required project packages and dependencies

### Open the project

Clone the repository and switch to the active development branch:

```bash
git clone -b features https://github.com/TEKI2004/Reel-Wars.git
```

Open the cloned directory through Unity Hub using the specified Unity Editor version.

Allow Unity to import the assets and restore the packages. Ensure that any required third-party dependencies, including Odin Inspector, are available.

Open the main scene:

```text
Assets/Scenes/MainScene.unity
```

Press **Play** to start a match.

The scene is included in the project's build settings.

### Building

Use Unity's Build Profiles to create a desktop build for the desired supported platform.

For Windows builds, the project's post-build script automatically copies the `Config` directory next to the executable.

The resulting directory structure should include:

```text
Reel Wars/
├── Reel Wars.exe
├── Reel Wars_Data/
└── Config/
    ├── game-config.json
    ├── Icons/
    └── Models/
```

Keep the `Config` directory beside the executable if external configuration or additional assets are required.

## Configuration

Reel Wars supports external configuration without modifying or recompiling the game's C# code.

The main configuration file is:

```text
Config/game-config.json
```

Configuration settings are loaded when the game starts. Restart the game after editing the file to apply changes.

### Quick configuration guide

1. Open `Config/game-config.json` in a text editor.
2. Modify values in `stats`, `units`, or `genres`. Existing entries may specify only the fields that need to be overridden.
3. Save the file and restart the game.

For example, to change the starting money and studio health, the JSON can contain:

```json
{
  "schemaVersion": 1,
  "stats": {
    "startingMoney": 300,
    "baseHealth": 2500
  }
}
```

The main configuration sections are:

| Section | Purpose |
|---|---|
| `stats` | Studio health, starting money, rewards, Popularity, spawn penalties, Oscar Season, and Simon QTE settings. |
| `units` | Unit costs, damage, health, attack range, attack cooldown, and movement speed. |
| `genres` | Genre names, passive abilities, available units, and progression branches. |

**Adding custom content**

New units and genres can also be defined in JSON. Each new unit requires a unique ID, complete statistics, a role, and model settings. Its additional assets must follow these paths:

```text
Config/Models/<unit-id>.glb
Config/Icons/Units/<unit-id>.png
Config/Icons/Genres/<genre-id>.png
```

New genres must reference valid unit IDs and define their progression children. The genre selection system currently expects either zero or two children per genre.

The configuration loader validates the supplied settings before applying them. If loading, validation, or external asset creation fails, the game logs the problem and falls back to its built-in default configuration.

See [`Config/game-config.json`](Config/game-config.json) for the complete configuration and [`Config/_partial-game-config.json`](Config/_partial-game-config.json) for an additional example.

## Project architecture

The project separates game logic, combat entities, configuration, and presentation into dedicated components.

```text
Assets/
├── Scenes/                 Main game scene
├── Scripts/
│   ├── Bases/              Studio behavior and health
│   ├── Config/             Runtime configuration and asset loading
│   ├── Core/               Game state, players, economy, combat
│   ├── Features/           Genres, HUD, Oscar Season, Simon QTE, screens
│   ├── Input/              Generated input actions
│   ├── Shared/             Reusable presentation components
│   └── Units/              Units, targeting, movement, combat
├── Resources/              Default game configuration and assets
├── Prefabs/                Reusable GameObjects
├── Models/                 Included 3D models
└── UI Toolkit/             UXML, USS, UI resources

Config/
├── game-config.json        External game configuration
├── _partial-game-config.json
├── Icons/                  External unit and genre icons
└── Models/                 External GLB models
```

### Main systems

**Game management**

`GameManager` coordinates initialization, configuration loading, player setup, pausing, and match completion.

`Player` maintains each player's economic state, Popularity, current genre, and progression choices.

**Economy and progression**

`BoxOffice` manages money and purchases, while `Popularity` handles points and tier progression.

Genre definitions are represented by `GenreNode` ScriptableObjects.

**Units and combat**

`BaseBehaviour` manages unit spawning and studio interactions.

`UnitBehaviour` controls unit movement, attack timing, and combat interactions.

`UnitTargeting` maintains detected enemies and movement-blocking entities. `Health`, `UnitHealth`, and `BaseHealth` encapsulate health-related behavior.

**Special gameplay systems**

The Oscar Season system is divided into controller and presentation components.

The Simon QTE system separates its event scheduling and input coordination (`SimonQTEController`), individual challenge state (`SimonQTESession`), and visual presentation (`SimonQTEView`).

**Configuration**

The configuration layer consists of several specialized components:

- `ConfigLoader` reads and deserializes external JSON.
- `ConfigValidator` checks configuration values and references.
- `ConfigBuilder` creates runtime configurations and entities.
- `DefaultAssetRegistry` collects built-in units and genres.
- `ExternalAssetLoader` loads additional PNG and GLB assets.

Built-in ScriptableObjects provide default values, while external configuration can override them or introduce additional content.

This separation allows gameplay balancing and content customization without changing the core source code.

## Third-party assets and attribution

Reel Wars includes third-party 3D models and other visual assets.

The sources, original creators, and recorded licenses for the documented 3D models are listed in:

**[ASSET_CREDITS.md](ASSET_CREDITS.md)**

The asset credits document covers the recorded sources and licenses; it does not automatically grant rights to the underlying film characters, trademarks, or other protected intellectual property.

Third-party assets remain subject to their respective licensing terms. The credits inventory should be checked against the current project files before redistribution, especially when models are added, removed, or replaced.

## Project status

Reel Wars is a playable game project with its principal gameplay systems implemented.

The current development work focuses on testing, balance adjustments, stability, documentation, and release preparation.

The `features` branch contains the actively developed version of the project.

---

**Reel Wars** — A local two-player strategy game where movie genres, characters, and competing studios meet on the battlefield.
