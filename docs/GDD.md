# Game Design Document
## Mega Man Zero 5: Kenosis

| | |
|---|---|
| Genre | 2D action platformer |
| Engine | Unity 6000.3.12f1, URP 2D |
| Platform | Windows PC, keyboard and gamepad |
| Scope | 17 stages and a playable epilogue |
| Status | Pre-production. Movement prototype playable |
| Nature | Non-commercial fan game. Mega Man Zero belongs to Capcom |

Each system below is marked **Built**, **Designed** or **Open**. Story details live in the [story](02-story-zero-5.en.md) and the [act script](03-act-script.en.md); this document does not repeat them.

---

## 1. Vision

**Pitch.** Three years after Zero's sacrifice, the world worships him and has stopped defending itself. Zero, awakened in a failing body, must teach people to live without him.

**The player should feel:** fast and precise in Zero's hands, then proud to hand his strength to others.

### Pillars

1. **Precise and instant.** Zero answers every input at once. Failure is always the player's own.
2. **Giving is a choice with a price.** Passing a skill on weakens Zero now and changes the world later.
3. **Maps tell the story.** Every stage and boss answers the same question: how do we make sure no one dies waiting?

When two ideas conflict, the higher pillar wins.

---

## 2. Core loop

```
 Choose a stage ─► Cross the map ─► Beat the boss ─► Gain its EX Skill
       ▲                                                   │
       └──── The town changes ◄──── Keep it or pass it on ◄┘
```

---

## 3. Controls (Built)

| Action | Keyboard | Gamepad |
|---|---|---|
| Move | WASD or arrow keys | D-pad or left stick |
| Main weapon (Z-Saber at the start) | J | West button |
| Sub weapon (Buster Shot at the start) | U | North button |
| Swap main and sub | Q | Select |
| Next weapon on the main button | E | Left shoulder |
| Next weapon on the sub button | R | Left trigger |
| Point a rod | Hold up or down (with a side for a diagonal) while pressing its button | Same |
| Charge | Hold a weapon button, let go | Same |
| Jump | K | South button |
| Dash | Hold L, or double tap left/right and hold | Right shoulder |
| Drop through a platform | Down + jump | Down + jump |
| Crouch | Hold down | Hold down |
| Climb a ladder | Up or down on it; jump lets go | Same |
| Enter a door | Up in a doorway | Same |

EX Skill, weapon menu and pause controls: **Open**, decided with their features.

---

## 4. Zero

### 4.1 Movement (Built; values from the original games, D-015)

Sizes are in units; 1 unit = 16 pixels, and Zero's collision box is 0.9 x 2.

| Move | Rule | Value now |
|---|---|---|
| Run | Starts, stops and turns instantly | 7.5 units/s |
| Dash | Ground only, while held | 13.1 units/s, up to 0.48 s |
| Jump | Stops rising when released | Up to about 3.3 units |
| Dash jump | Keeps dash speed until landing; dash may be pressed up to 0.08 s into the jump | 13.1 units/s |
| Wall slide | Push against a wall while falling | 5.6 units/s down |
| Wall jump | Carried away from the wall, facing it, with no steering while jump is held; then ordinary air control. Jump and direction keys are ignored for the first 2 frames | 8.25 units/s, up to 0.12 s |
| Wall dash jump | Dash held while kicking: the same with its own push speed, facing away | Set in `SO_Zero_Tuning`, up to 0.12 s |
| Kick from a slide | Steps off the wall first, so the way back to it is longer | 5.5 pixels |
| Wall jump push | Both wall jumps rise at once but start moving away from the wall one frame later | From the 2nd frame |
| Kick without sliding | A jump press in the air kicks off a wall close on either side | Within 2 pixels |
| Slopes | Walked on up to 60 degrees; steeper ones are walls | |
| Landing | Short animation; never blocks control | 3 frames |
| Dash end | Short brake animation; never blocks control | 2 frames |
| Dash dust | A burst where a grounded dash starts, then small round puffs behind | A puff every 0.15 s |
| Crouch | No movement; lower collision box | 1 unit tall |
| Ladder | Climb up and down. Zero steps off once a third of the body is above the top, and steps back on at that same height | 5.6 units/s (estimate) |
| Door | Walk in, come out of the linked door | About 1.4 s |
| Teleport | Arrive at the start of a stage, leave at its end | 0.83 s each |
| Late jump | Still jumps just after leaving an edge | 0.08 s |
| Early press | A press just before it is possible still counts | 0.1 s |

Moving platforms carry and push Zero (D-014).

### 4.2 Z-Saber (Built)

| Swing | Damage | Note |
|---|---|---|
| Slash 1, 2 | 2 | Press again late in a swing to chain |
| Slash 3 | 4 | Ends the combo |
| Air slash | 2 | Movement stays free; landing cancels it |

Each swing hurts a target once. Dashing or jumping cancels a grounded swing.

Shown but hitting nothing yet (D-029):

| Swing | What the body does |
|---|---|
| Running slash | Keeps running |
| Dash slash | Ends the dash, sliding down to run speed |
| Wall slide slash | Keeps sliding; swings away from the wall |
| Ladder slash | Stops climbing |
| Crouching slash | Stays crouched |
| Charged slash (hold 2 s) | Plants the feet on the ground; free in the air and on a wall; also on a ladder and crouching. Landing during the air one carries it on as the ground one |

### 4.3 Buster Shot (Built, animations only; D-029)

| | Value |
|---|---|
| Plain, half charged, fully charged shot | 17.8, 22.5, 26.3 units/s |
| Half charge, full charge | Hold 0.67 s, 2 s |
| Shots flying at once | 3 |
| Shooting pose | 0.4 s, restarted by each shot |
| Gun | Drawn in the hand during the pose, with a flash at each shot |
| Charge glow | Centred 24 px above the feet, 16 px while crouching or dashing |

Shooting never stops movement, except on a ladder. On a wall the shot goes away from the wall. Shots hurt nothing yet.

### 4.4 Triple Rod and Recoil Rod (Built, animations and movement only; D-030)

| | Triple Rod (as in Zero 1) | Recoil Rod (as in Zero 3) |
|---|---|---|
| Aims on the ground | Ahead, diagonally up, straight up, diagonally down | Ahead, diagonally up, diagonally down |
| Aims in the air | All of those and straight down | The same three |
| On a ladder or a wall | Ahead only | Ahead only |
| On the ground | Stands still | Stands still; 0.3 s |
| Pressing again | Reaches further, up to three times, along the same line | The other arm thrusts, pointed anew |
| Charged attack (hold 2 s) | Spin | Thrust ahead, straight up or straight down |
| Its own movement | Pointed straight down in the air, bounces off an enemy | Charged straight down, launches Zero about twice as high as a jump: from the ground when standing, from an enemy when in the air |

The Recoil Rod's numbers are from the original. The Triple Rod's lengths and bounce are estimates. Neither hurts anything yet.

### 4.5 Other weapons (Open)

Sprites exist for Shield Boomerang and Chain Rod. Whether they appear in the game is undecided.

### 4.6 Health (Built; numbers are estimates, D-022)

| | |
|---|---|
| Hit points | 16 |
| Worn-out stance | At 4 or fewer |
| Hit | Pushed back for 0.4 s without control, then 1.5 s of blinking safety |
| Defeat | After 2 s Zero teleports back to the start with full health |
| Paralysis | Helpless for a set time; can still be hit |

Zero's body cannot repair itself (story). How this affects pickups, lives and retries is **Open**.

---

## 5. Pass It On (Designed)

The signature system. After each of the eight Vow bosses, Zero has a new EX Skill.

| | Keep | Pass it on |
|---|---|---|
| Right away | Zero has the skill | Zero loses it for good |
| In the town | Nothing changes | A shortcut opens, a character is saved, the scenery changes |
| Stage 12 | Zero fights that boss's Echo | The recipient fights it for him |
| Stage 13 | The skill burns out | The recipient helps once against Nul |
| Stage 14 | That character is unarmed and takes a harder route | That character has the skill |
| Stage 15 | Nothing | One burst of recovery |

Passing on all eight unlocks the secret scene. Every stage must be beatable either way.

| Boss | EX Skill | Recipient |
|---|---|---|
| Selkie Narvalance | Hyōga | Rouge |
| Salam Brasero | Engetsu | Cerveau |
| Argus Paonneur | Raigan | Neige |
| Tortugard Golem | Gōheki | Ashen militia |
| Hamelin Rattengard | Kyūsen | Aube |
| Nue Mirageon | Gen'ei | Alouette |
| Kirin Sylvestre | Tenkō | Harpuia |
| Charon Vulturne | Mumyō | Ciel |

**Open:** can the player see what a gift will change before deciding?

---

## 6. Stages

| # | Stage | Boss | Unlocks | Signature idea |
|---|---|---|---|---|
| 0A | Three Minutes | None | Start | A race that cannot be won |
| 0B | Abandoned Lab | Pantheon Titan | After 0A | Cut down your own statue |
| 1 | Stilltide Harbor | Selkie Narvalance | After 0B | Rising and falling tide |
| 2 | Foundry of Ten Thousand Bodies | Salam Brasero | After 0B | Conveyors, rising metal |
| 3 | Tower of a Hundred Eyes | Argus Paonneur | After 0B | Searchlights |
| 4 | The Wall | Harpuia, Tortugard Golem | After 0B | A map in two halves |
| 5 | Area Zero Under Siege | Nul (scripted loss) | After 1-4 | The base becomes a battlefield |
| 6 | Cathedral of Parousia | The Three Faceless | After 5 | Descends instead of climbing |
| 7 | Neo Arcadia Sewers | Hamelin Rattengard | After 6 | Follow the flute |
| 8 | Cyberspace of Lost Voices | Nue Mirageon | After 7 | Your own echo |
| 9 | Burning Forest | Kirin Sylvestre | After 7 | A wall of fire; the boss can be spared |
| 10 | Graveyard of Falling Stars | Charon Vulturne | After 8, 9 | Flipping gravity |
| 11 | Stairway of Prayers | The Idol | After 10 | Platforms made of prayer |
| 12 | The White Corridor | The Eight Echoes | After 11 | Pass It On pays off |
| 13 | Summit of Parousia | Nul, Nul W | After 12 | Sword duel |
| 14 | Area Zero Stands | Cohorte Blanche | After 13 | Play as the townspeople |
| 15 | Three More Minutes | Hatred W | After 14 | The intro again, and this time you make it |
| – | The Meadow | None | After 15 | Let go of the button |

---

## 7. Enemies (Designed)

Sprites exist for eight: Pantheon Hunter, Pantheon Guardian, Pantheon Warrior, Condoroid, Spiking, Spinner, Telly and VClaw. Behaviours are **Open**.

## 8. Interface (Designed)

Sprites exist for a life gauge, weapon icons and a pause menu. Layout is **Open** and follows the three-version rule. The dialogue system is **Open**.

## 9. Art and sound

- **Art:** 16-bit style pixel art, 16 pixels per unit, 160 pixels of visible height like the GBA. Placeholder blocks until a stage is approved.
- **Bosses, story characters and 12 or so tilesets have no art yet.** This is the largest cost.
- **Sound:** none yet. Roughly 20 to 25 tracks and 80 to 100 effects are expected.

## 10. Technology

| Part | Approach |
|---|---|
| Simulation | Fixed 120 steps per second, drawn at up to 120 frames |
| Movement | Raycasts, adapted from Sebastian Lague, behind `ICharacterMotor` |
| Hero | State pattern: ground, air, dash, wall slide, combo, ground slash, crouch, climb, door, teleport, hurt, down |
| Input | `IIntentSource`, so devices, replays and tests are interchangeable |
| Data | ScriptableObjects for tuning, animations and attacks |
| Background | `ParallaxGrid` layers that follow the view by their depth and drift by themselves, with `GridPulses` running along the lines (D-027). In the test room only, for now |
| Weapons | `PlayerWeapons` lays weapon animations over the state's own, picked by posture; `GroundSlashState` for swings that take control |
| Tools | `MMZ5/Animation Viewer` plays and edits sprite clips in the editor, without Play mode (D-031); `ContentBuilder` builds the content assets; animations and attacks follow `content.json`, which is rewritten whenever one is saved (D-032) |
| Tests | 111 edit mode tests |

---

## 11. Milestones

| | Contents | Done when |
|---|---|---|
| **M0 Movement** (current) | Zero's movement in a test room | The owner approves the feel |
| **M1 First playable** | Stages 0A and 1, Selkie, Pass It On for one skill | Both can be finished from start to end |
| **M2 Decide the scope** | Measure what M1 cost | Full game, or cut to four bosses |
| **M3 Production** | Remaining stages | Playable from start to end |
| **M4 Polish** | Balance, sound, bugs | Ready to release |

## 12. Risks

| Risk | Response |
|---|---|
| Too large for the team | M2 is a real decision point; the fallback is four bosses |
| Capcom asks for removal | Non-commercial, kept local for now, art replaceable through data |
| Stage 14 needs seven playable characters | One shared controller, with a different sprite and one skill each |
| Movement does not feel right | M0 comes before any content |

## 13. Open questions

1. Does Zero leave for good at the end?
2. Which weapons besides the Z-Saber are in the game?
3. How do health, pickups and retries work?
4. Does Pass It On show its consequences in advance?
5. Is the team one person or more?
