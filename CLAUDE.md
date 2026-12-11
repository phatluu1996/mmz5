# MMZ5 repository rules

Fan game *Mega Man Zero 5: Kenosis*, Unity 6000.3.12f1. Read [docs/GDD.md](docs/GDD.md) for the game and [DECISION.md](DECISION.md) for what was decided and why.

Talk to the owner in Vietnamese. Write every file (code, comments, documents) in English.

## Workflow

1. **Ask first.** Before starting work, ask until nothing is unclear. Recommend an option for each question. Small fixes and fully specified tasks need no interview, but if one detail is ambiguous, ask about it.
2. **Three versions for anything new.** For a new feature, UI, player behaviour or similar, publish one web artifact that showcases **three playable or viewable versions** with their trade-offs. Build nothing in Unity until the owner picks one. Bug fixes and cleanup are exempt. The owner may waive the rule for a task.
3. **Stay in scope.** Do not add features, packages or deletions that were not requested. Propose them instead.
4. **Record it.** Every change to a feature, design or architecture gets an entry in `DECISION.md`. Small fixes get one line in its change log. Update `docs/GDD.md` when the design changes.
5. **Credit it.** Every sprite, sound or piece of code from outside is listed in `CREDITS.md` with its source and license.

## Definition of done

A task is done only when all of these hold:

- It compiles with no console errors.
- All tests in `MMZ5.Tests` pass, and new logic has tests.
- It has been run in Unity.
- `DECISION.md`, and `docs/GDD.md` if affected, are up to date.

Say plainly what could not be verified, such as how the controls feel.

## Git

- One branch per feature: `feature/<name>` or `fix/<name>`.
- Commit only when the owner agrees. Never push without being asked.
- `backup/` and Unity's generated folders are never committed.

## Code

- **SOLID.** One responsibility per class. Depend on small interfaces (`ICharacterMotor`, `IIntentSource`, `IDamageable`), not on concrete classes.
- **Name the pattern** in the class summary when one is used (State, Observer...). Do not add a pattern without a need.
- **English identifiers.** `PascalCase` for types, methods and properties; `camelCase` for fields and locals; `I` prefix for interfaces. No abbreviations that are not standard.
- **Document everything**: an XML `<summary>` on every type, method and field; `[Tooltip]` on every serialized field. Comments explain why, not what.
- **No magic numbers.** Balance values live in ScriptableObjects; others are named constants.
- Gameplay runs at a fixed 120 steps per second (`GameClock`). Write every duration and speed in seconds, never in frames. 1 unit = 16 pixels.
- **No mutable static fields or static events** without a reset: scripts are not reloaded when entering play mode (D-017).
- New code is original. Do not copy from the old MgmZEngine project.

## Asset names

`PREFIX_Subject_Detail_NN`, in PascalCase, using the official English names from the Mega Man Zero 1-4 wikis.

| Prefix | Used for | Example |
|---|---|---|
| `SPR_` | Character, enemy and object sprites | `SPR_Zero_TripleRod_01` |
| `FX_` | Effects and projectiles | `FX_BusterShot_Plasma` |
| `TILE_` | Tilesets | `TILE_DebugRoom` |
| `UI_` | Interface | `UI_HUD_LifeGauge` |
| `REF_` | Reference only, not used in game | `REF_Zero_Palettes` |
| `PF_` | Prefabs | `PF_Zero` |
| `SO_` | ScriptableObjects | `SO_Zero_Tuning` |
| `SCN_` | Scenes | `SCN_Sandbox` |

Weapons: Z-Saber, Buster Shot, Triple Rod, Shield Boomerang, Chain Rod, Recoil Rod, Zero Knuckle.

Move or rename assets together with their `.meta` file, so references survive.
