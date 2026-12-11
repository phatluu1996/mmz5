# Decisions

Newest first. Every change to a feature, design or architecture gets an entry; small fixes go in the [change log](#change-log).

Status: **Accepted**, **Proposed** (waiting for the owner), **Superseded** (replaced by a later entry), **Dropped**.

| ID | Decision | Status |
|---|---|---|
| D-032 | Animations and attacks are kept in `content.json`, which `ContentBuilder` rebuilds them from | Accepted |
| D-031 | Animation Viewer: an editor window to play and edit sprite clips without entering Play mode, laid out as a classic timeline | Accepted |
| D-030 | Triple Rod (as in Zero 1) and Recoil Rod (as in Zero 3): animations, aiming and their own movement; two keys step through the weapons | Accepted |
| D-029 | Z-Saber and Buster Shot animations in every posture, main and sub weapon, charging | Accepted |
| D-028 | Wall jumps start pushing on their 2nd frame | Accepted |
| D-027 | Parallax grid background for the test room: drifting grid with pulses | Accepted |
| D-026 | Wall jumps push a little faster and ignore input for their first 2 frames | Accepted |
| D-025 | Wall kick: room left after the push, and the kick animation, follow Zero 3 | Accepted |
| D-024 | Wall jump follows the Zero 3 decompilation | Accepted |
| D-023 | A dash makes a burst and round puffs; wider view (its wall jump part is superseded by D-024) | Accepted |
| D-022 | Ten more actions for Zero, with a door, a ladder and spikes to try them | Accepted |
| D-021 | No landing dust; dashing leaves dust; landing cuts an air slash | Accepted |
| D-020 | The game simulates and draws at 120 per second | Accepted |
| D-019 | Wall-slide sprites sit 4 pixels closer to the wall | Accepted |
| D-018 | Landing: animation, dust, and finishing an air slash | Partly superseded by D-021 |
| D-017 | Faster entry into play mode | Accepted |
| D-016 | Camera shows 10 units of height, like the GBA | Accepted |
| D-015 | Movement feel: match the original games | Accepted |
| D-014 | Physics based on Sebastian Lague's controller | Accepted |
| D-013 | Repository rules and documents | Accepted |
| D-012 | Asset naming convention | Accepted |
| D-011 | Input mapping | Accepted |
| D-010 | Scope: 17 stages with Zero, built in milestones | Accepted |
| D-009 | New code base; sprites only from MgmZEngine | Accepted |
| D-008 | Import MgmZEngine as the base | Superseded by D-009 |
| D-007 | Nul and Keno sprites | Dropped for now |
| D-006 | Pixel art style test | Superseded by D-009 |
| D-005 | Unity as the engine | Accepted |
| D-004 | Intro, penultimate and final stages | Accepted |
| D-003 | Story told act by act through bosses and maps | Accepted |
| D-002 | Story: *Kenosis* | Accepted |
| D-001 | Canon research comes first | Accepted |

---

## D-032 Animations and attacks are kept in a content file
2026-12-11 · Accepted

- **Asked for:** the owner edits animations by hand, and `ContentBuilder` used to write its own numbers over them on every build, so each edit had to be copied into the builder's code. The owner asked for the edits to go to a JSON file that the builder loads, for the attack data as well.
- **Decided:** `Assets/Game/Content/content.json` holds every animation (sheet, sprites by name, fps, loop, loop start) and every attack (clip, damage, hit area, active frames, chain frame).
  - Saving a clip or an attack asset rewrites the file by itself (`ContentAutoExport`), whether the edit was made in the Animation Viewer or the Inspector.
  - A build ends by making the assets what the file says (`ContentStore.ApplyAll`). The numbers in `ContentBuilder` now only start a new animation or attack off; once it is in the file, the file decides.
  - A build first writes down assets with unsaved changes, so those are not lost either.
  - To change an existing animation or attack outside Unity, edit the file and build, or use `MMZ5/Content Data/Apply JSON to Assets`.
- **Mind:** sprites are written by name. After renaming or re-cutting a sheet the file must follow; a build reports the sprites it cannot find and leaves that clip as it is.
- **Not covered:** `SO_Zero_Tuning` (the builder never overwrote it), `SO_Zero_Visuals` and the prefabs (still built from code).
- **Checked:** 111 edit mode tests pass (5 new). In Unity: the file was written with 94 clips and 14 attacks; a value changed in the file was taken by the build in place of the builder's own; with the file put back, two builds left every asset and the file unchanged. Not checked: the automatic rewrite after a save made by hand in the editor.

## D-031 Animation Viewer editor window
2026-12-11 · Accepted

- **Asked for:** the game plays `SpriteClip` assets with its own animator, so Unity's Animation window cannot show them. The owner wants an editor window that does: play, pause, step, change speed, edit fps, loop and loop start, and add, remove and reorder sprites.
- **Owner's choices so far:** view and edit (no gun, blade or hit area overlays); a window of its own, not an Inspector panel; three layouts to choose from first.
- **Three layouts,** working in `docs/showcase/D-031-animation-viewer/index.html` with the 20 clips of the base sheet:
  - **A, classic timeline:** clip list, preview, properties, and a timeline whose frames are as wide as they last. Closest to the Animation window; needs a wide window.
  - **B, filmstrip:** frames as large cards that wrap; easiest to reorder; lengths are read as numbers only.
  - **C, narrow column:** 330 pixels wide, docks beside the Inspector, scrubs with a slider; the tightest for editing.
- **Chosen:** A, the classic timeline.
- **Built as:** `MMZ5/Animation Viewer` (`Editor/AnimationViewer`).
  - `AnimationViewerWindow` draws the window: searchable clip list, preview on a ground line at a whole-pixel zoom, the clip's values, and a timeline where each sprite is as wide as it lasts, with the looping part marked.
  - `ClipFrames` holds the changes to a clip's sprite list (move, insert, duplicate, replace, remove) and `ClipPlayback` the preview clock; both are plain logic with tests. The preview asks `SpriteClip.FrameAt` for the sprite, so it shows what the game shows.
  - Changes are written into the asset with undo. Sprites are added from the object picker or dragged in from the Project window. Space plays, the arrow keys step, Delete removes.
  - `MMZ5.Tests` now also references `MMZ5.Editor`.
- **Left out:** the gun, blade and hit area overlays (owner's choice); marks on the timeline for the frames that `AttackData` and the rods depend on.
- **Mind when editing clips:** nothing is attached to a frame as an event. The sword reads frame numbers from its `AttackData` (`activeFrames`, `chainFrame`), so adding or removing sprites before those frames moves the hit and the chain; the rods use a share of the clip's length, which follows any change.
- **Checked:** 106 edit mode tests pass (8 new). Opened in Unity and captured while playing a clip. Not checked by hand: dragging sprites on the timeline, dropping from the Project window, the object picker and undo.

## D-030 Triple Rod and Recoil Rod
2026-12-11 · Accepted

- **Asked for:** the Triple Rod and the Recoil Rod. The owner chose: animations plus each rod's own movement, no damage yet; two keys that step through the weapons; the three-version rule waived, following the originals (Zero 1 for the Triple Rod, whose sprites are of that kind, and Zero 3 for the Recoil Rod).
- **Buttons:** E puts the next weapon on the main button and R on the sub button (left shoulder and left trigger on a gamepad), each passing over the weapon the other button holds. Q still swaps the two. These stand in for a weapon menu.
- **Aiming:** up or down held when the button is pressed points the rod; with a side held as well, or where the rod has no straight thrust, it goes diagonally. `AimSet<T>` holds one animation per aim and falls back to the nearest aim it has.
- **Recoil Rod, from the Zero 3 decompilation (facts only, our own code):**
  - Plain thrust: ahead, diagonally up or diagonally down, on the ground and in the air; ahead only on a ladder or a wall (away from the wall). On the ground Zero stands still, and walking or dashing stops. 18 frames; the other arm's thrust 20 (16 diagonally down). A press at any time during a thrust is remembered and starts the other arm's thrust from frame 14, pointed anew.
  - Charged thrust (full charge only, same 120 frames as the sword; half a charge is a plain thrust): ahead, straight up or straight down. 28 frames, 26 ahead in the air.
  - Straight down it launches Zero at 7 pixels per frame, against 5 for a jump, so nearly twice as high (measured in play: 6.2 units against 3.1). Standing, the ground under him is enough; in the air it takes an enemy under the rod. The check comes at frame 8.
  - Ahead and up the original gives Zero no push; `recoilPushSpeed` is there at 0 for the owner to try one.
- **Triple Rod, from public descriptions of Zero 1 (no decompilation exists; nothing here is from code):** eight aims, straight down only in the air; pressing again during a thrust makes it reach further, up to three times, along the same line; the charged attack is a spin; pointed straight down in the air it bounces off an enemy.
- **Our own guesses for the Triple Rod:** every length (3 frames of the original per sprite), when the next reach may start (half-way), that Zero stands still while thrusting on the ground, the bounce speed (16 units/s), and that it bounces off enemies only. All three reaches are open from the start; the original unlocks them by weapon level.
- **Built as:**
  - `RodThrustState` for thrusts with the feet planted, with the chain; thrusts in the air, on a wall or on a ladder are a cover in `PlayerWeapons`, like the sword's, so the body stays free.
  - `RodKick` reads the aim and does the launch and the bounce: a ray from the body along the aim, `rodReach` long.
  - `RodVisuals` in `PlayerVisuals` holds each rod's animations; `ContentBuilder` fills them from the two sheets.
- **Left out:** damage; the 1000 Slash EX skill; the Recoil Rod using the other arm when a new thrust follows within 16 frames of the last (only the chain alternates); the push the charged thrust gives enemies and blocks; weapon levels; the Triple Rod's hanging sprites (`SPR_Zero_TripleRod_02`, no bars in the game yet). The last two sprites of the Triple Rod's first forward thrust are not cut out of the sheet, so that thrust ends two sprites early.
- **Checked:** 98 edit mode tests pass (9 new). Stepped through in Play mode and captured: the three reaches, the upward thrust, the downward thrust in the air, the Recoil Rod plain, charged and charged down (`docs/showcase/D-030-rods-check.png`). Not checked: how it feels with real key presses, the wall and ladder thrusts, the bounce on a real enemy in the test room.

## D-029 Z-Saber and Buster Shot animations in every posture, main and sub weapon, charging
2026-12-11 · Accepted

- **Asked for:** bring all the sword and gun animations into the game. Animations only, no damage yet; charging for both weapons; main and sub weapon as in the original. The three-version rule was waived: follow the original.
- **Buttons:** J is the main weapon and U the sub weapon, each used directly (the original's attack mode B). Q swaps the two, standing in for a weapon menu. The Z-Saber starts as main, so J still slashes.
- **Rules taken from the Zero 3 decompilation (facts only, our own code):**
  - Each button charges by itself: half at 40 frames, full at 120. Nothing gathers while that weapon's own attack is showing. Letting go below half does nothing.
  - Buster Shot: 4.75, 6 and 7 pixels per frame for plain, half and full shots; at most 3 flying, charged ones included; the next shot is taken after about 6 frames; the pose lasts about 24 frames and restarts with each shot. Shooting never stops movement, except on a ladder, where Zero also turns to the held direction first. Shots appear at the original's offsets.
  - Z-Saber: standing is the combo, as before. Running keeps running with one slash. Out of a dash the slash ends the dash and slides from dash speed to run speed over 16 frames. In the air and on a wall movement stays free; on a ladder the climb stops. Half a charge swings as usual; a full charge gives the charged slash, which plants the feet when standing, running or dashing.
- **How it is built:**
  - `PlayerWeapons` reads both buttons and decides. Attacks that leave the body free are a cover: an animation shown over the one the state asked for, which goes on underneath and comes back at the right place. Every state reports a `Posture`; `PostureSet<T>` holds one animation, swing or muzzle point per posture.
  - `GroundSlashState` (State pattern) is the swing that takes control: the charged ground slash and the dash slash.
  - `ChargeMeter` and `WeaponLoadout` are plain classes. `BusterLauncher` creates `Projectile`s behind `IShotLauncher`, so tests record shots instead.
  - `PlayerEffects` draws the running slash's blade, the charge glow and the gun as extra sprites.
  - The Buster Shot sheet draws Zero's bare fist; the gun is a sprite of its own (sprites 3 to 5: flash, recoil, rest). It is laid over the fist while a shooting pose shows. `PlayerVisuals.busterGrips` holds where it sits on each of the 45 body sprites, found by matching the fist's pixels; the flash plays again with every shot.
  - Shooting poses were first assigned to sprites by eye and several were wrong. They are now settled by matching every sprite of the Buster Shot sheet against the base sheet: run 41 then 13 to 22, dash 23 to 27 (new; it keeps the dash's stride), air 6 to 9 for both the way up and the way down (the sheet has one air pose), ladder 34 to 36, wall 30 to 33 and 47, crouch 44 to 46. Not used yet: 10 to 12 (landing), 28 and 29 (end of a dash), 37 to 40 (hanging from a bar), 42 and 43 (crouching down).
  - The blade of the running slash grows from the hilt in Zero's raised hand, behind the shoulder, and follows that hand sprite by sprite (`PlayerVisuals.runSlashGrips`, same `HandGrip` data as the gun). It is drawn behind the body so Zero stays readable; that order is our choice.
  - The charge glow is centred on the body: 24 pixels above the feet, 16 while crouching or dashing (owner's numbers).
- **Our own, not in the original:** crouching slash, crouching charged slash and crouching shot (the sprites exist; the original has no crouch); the delay before the glow shows; how long a shot lives; where the running blade and the crouching muzzle sit.
- **Landing during an air charged slash** (asked for after the first build): it carries on as the ground charged slash, as in the original. It starts as far along as the air one was, and plants the feet. How the original lines the two animations up was not read; matching their progress is our choice.
- **Simplified:** Dash shooting has no pose of its own in our sheets, so only the shot appears. Zero does not flash while charging.
- **Sprites left unused:** `SPR_Zero_ZSaber_03`; in the charge sheet the upward slash (59-68), the rolling slash (34-42, a cyber-elf move in the original) and a second ladder slash (43-50); the gun pieces of the Buster sheet (3-5); `FX_ZSaber_BladeOverlay`, `FX_BusterShot_ElementBullets`, `FX_BusterShot_Plasma`, `FX_ChargeParticle`.
- **Open:** damage and hits for everything new; which row is which was read by eye; the standing combo keeps its old timing (the original: 18, 24 and 34 frames).

## D-028 Wall jumps start pushing on their 2nd frame
2026-12-11 · Accepted

- **Asked for:** both the plain wall jump and the one with dash held start pushing the player on frame 2.
- **Decision:** the rise starts on the frame jump is pressed, with no sideways speed; the push away from the wall starts one frame later. The wait is set in seconds, separately for each kind: `wallJumpPushDelay` and `wallDashJumpPushDelay`, both 1/60 s. The time without steering is the wait plus the 7 frames of push.
- **Our reading:** only the sideways push waits. The rise, the 5.5 pixel step off the wall (D-025) and the pose all start on frame 1.
- **Note:** a jump cut short before the push starts gets no push.

## D-027 Parallax grid background for the test room: drifting grid with pulses
2026-12-11 · Accepted

- **Chosen:** version C. Built into `SCN_Sandbox` by `ContentBuilder`.
- **How it is built:**
  - `ParallaxGrid` draws one tiled sprite that is kept under the view and aligned to the grid's own pattern space. Its depth says how much of the level's movement shows; its drift slides it by itself. Positions snap to a pixel.
  - `GridPulses` moves streaks of light along the lines of a grid, in that grid's pattern space, and restarts those that leave the view. Its random choices are seeded.
  - Layers: far (3-unit cells, depth 0.25) and near (1.5-unit cells, every fourth line stronger, depth 0.6), with 7 streaks on the near one. Values are those of the showcase.
  - Sprites `TILE_GridFar`, `TILE_GridNear` and `FX_GridPulse` are generated by `ContentBuilder`; they are ours, so `CREDITS.md` is unchanged.
- **Open:** whether this becomes a reusable background for stages; how strong the lines should be once real tiles are in.

The proposal as it was shown:

- **Asked for:** a background effect in the form of a parallax grid.
- **Showcase:** `docs/showcase/D-027-parallax-grid/index.html`, published at https://claude.ai/artifact/RbTpxP9G5GCtZ1EMMj2sHR. Nothing is built in Unity until the owner picks one.

| Version | What it is | Gain | Cost |
|---|---|---|---|
| A, one layer | One grid of 2-unit cells at half the camera's speed | Clean; a usable ruler for tuning physics | Little depth |
| B, three layers | Grids of 4, 2 and 1 units; the farther, the fainter and slower | Strongest depth; still when Zero is still | More lines on screen |
| C, drifting with pulses | Two grids drifting slowly, with streaks of light running along the lines | Liveliest | Moves while standing still; poor as a ruler; needs an extra effect layer |


## D-026 Wall jumps push a little faster and ignore input for their first 2 frames
2026-12-11 · Accepted

Asked for by the owner after trying D-025. Both points depart from Zero 3 on purpose.

- **Speed:** a plain wall jump pushes away at 8.25 units/s (`wallJumpPushSpeed`), 10% above run speed, for its 7 frames; afterwards steering is at run speed as before. The 10% is our reading of "a little". The wall jump with dash held has its own push speed (`wallDashJumpPushSpeed`), equal to dash speed by default; after the push Zero steers at dash speed.
- **Lock:** for the first 0.033 s (2 frames) of every wall jump, set in seconds and separately for the plain one (`wallJumpInputLock`) and the one with dash held (`wallDashJumpInputLock`), the jump button and the direction keys do nothing: releasing jump does not end the rise or the push, and pressing jump does not kick again. From the 3rd frame the rules of D-024 apply. A press made during the lock is still remembered by the input buffer for 0.1 s.
- **Reach:** a jump press in the air now kicks off a wall only within 2 pixels (`wallKickReach`), down from the original's 8, at the owner's request.
- **Effect on distance:** with the faster push, a kick from a slide now leaves about 21 pixels to the wall instead of the 19.5 of D-025.

## D-025 Wall kick: room left after the push, and the kick animation, follow Zero 3
2026-12-11 · Accepted

- **Why:** after D-024 the owner still found the push distance and the animation unlike Zero 3.
- **Source:** mmzret/rmz3: the posture boxes in `src/player/zero/util.c`, `PushoutWallX` in `src/player.c`, and the wall animation sequences. Facts only; the code is ours.
- **Distance:** in the original the collision box hugs the wall while sliding and takes its normal shape at the kick, which leaves 5.5 pixels before the push starts. After the 7 frames there are 19.5 pixels of room, and holding toward the wall takes 10 frames to touch it again; ours had 14 pixels and 7 frames. A plain kick from a slide now first steps `wallKickGap` (5.5 pixels) off the wall. A kick from the air, or with dash held, does not.
- **Animation**, with the sprites of the base sheet matched to the original sequences by eye:

| Clip | Sprites | Timing |
|---|---|---|
| Plain kick | 52, then 53 held | 52 for 4 frames |
| Turn, when Zero turns away after the push | 54 | 4 frames, then the ordinary jump |
| Kick with dash held | 55, then 56 to 58 looping | 4 frames each; shown while holding away, otherwise the ordinary jump |

- **Open:** sprite 51 is no longer used; it looks like one more wall-slide pose. The original shifts no position at the kick, only the box, so the 5.5 pixel step may show as a small jump of the sprite. The match of sprites to sequences is a judgement, not a fact.

## D-024 Wall jump follows the Zero 3 decompilation
2026-12-11 · Accepted

- **Why:** the owner found the wall jump of D-023 unlike the original in its path and its lock time, and chose the original's numbers over the ones given for D-023. This entry replaces the wall jump part of D-023.
- **Source:** mmzret/rmz3, `src/player/zero/update.c`, `util.c` and `input/input.c`. Only the facts were taken; the code is ours.
- **Plain wall jump:** 4.75 pixels per frame up and run speed (2 pixels per frame) away from the wall. For 7 frames there is no steering and Zero keeps facing the wall. After that it is ordinary air control: holding toward the wall returns to it, holding away turns Zero around.
- **Releasing jump** stops the rise at once and ends the 7 frames, with no minimum time.
- **With dash held:** dash speed away from the wall, the same 7 frames, and Zero faces away from the wall at once.
- **Kick without sliding (new):** a jump press in the air kicks off a wall within 8 pixels (`wallKickReach`, 0.5 units) on either side, rising or falling, with no direction held and no wait after the last kick. `ICharacterMotor` gained `WallWithin` for this.
- **Removed:** `wallJumpPushSpeed`, `wallJumpLockTime` and `wallJumpCutTime` from `PlayerTuning`.
- **Not copied from the original:** converting a plain kick to a dash kick during its first 4 frames, snapping flush to the wall on a dash kick, the narrower collision box while sliding, the 16-frame kick animation (ours still shows sprites 51 and 52), and the kick effect and sound.

## D-023 A dash makes a burst and round puffs; wider view
2026-12-11 · Accepted

Asked for by the owner as adjustments to existing behaviour, so no three-version showcase. Frames below are original frames of 1/60 s, counted from the kick.

- **Plain wall jump:** superseded by D-024.
- **Dash dust**, replacing the rhythm of D-021: one burst where a grounded dash starts (`FX_DashDust` 0 to 5), then a small round puff behind Zero every 0.15 s (`FX_DashDust` 6 to 9, new prefab `PF_FX_DashPuff`). This also closes the open point of D-021.
- **Camera:** orthographic size 8, so the view is 16 units tall instead of 10.
- **Not checked by eye:** where the puff sits (0.5 units behind, 0.25 above the ground) and its playback speed (12 per second) are guesses.

## D-022 Ten more actions for Zero, with a door, a ladder and spikes to try them
2026-12-11 · Accepted

- **Process:** The owner waived the three-version rule for this batch; the original games are the reference. Values without a source are marked as estimates and live in `SO_Zero_Tuning`.
- **Actions:** each is one state (State pattern) or one clip:

| Action | How it works | Sprites of the base sheet |
|---|---|---|
| Enter a door | Press up in a doorway: walks in, fades, comes out of the linked door. Control is locked | 101 to 107, reversed on the way out |
| Worn-out stance | Replaces idle at 4 hit points or fewer of 16 (estimate) | 6 to 9 |
| Crouch | Hold down. No movement; the box is 1 unit tall instead of 2. Jump, dash and slash leave it, unless there is no room to stand | 35 to 37 |
| Dash end | Short brake when a dash ends. Cosmetic, like landing | 43, 44 |
| Wall jump | Own pose; another while dash is held | 51, 52 and 53 to 58 |
| Ladder | Up at its foot or in the air, down from the floor above. Jump lets go | 59 to 67 |
| Teleport out and in | In is out played backwards. Zero now arrives this way at the start | 81 to 100 |
| Hurt | Pushed back at 1 pixel per frame (original) for 0.4 s, then 1.5 s of safety with blinking (estimates) | 68 to 70 |
| Defeat | 2 s, then back at the start with full health (estimate). Lives come later | 71, 108, 109 |
| Paralysis | Same animation as defeat; ends by itself and does not protect from hits | 71, 108, 109 |

- **Architecture:** `Health` is now on Zero and announces hits; `PlayerController` reacts. `PlayerEffects` blinks the sprite. `ICharacterMotor` gained `Height` and `HasRoomFor`. Up became a buffered press.
- **Test room:** two linked doors, a ladder with a ledge, spikes, and `SandboxDebug`, which prints health and state and offers H (take a hit), P (paralyse) and T (teleport out and back).
- **Left for later:** crouch slash, attacking on a ladder, dying on spikes at once, lives and Game Over.

## D-021 No landing dust; dashing leaves dust; landing cuts an air slash
2026-12-11 · Accepted

- **Decision:** Landing no longer makes dust. A grounded dash leaves a puff at the feet every 3 original frames (0.05 s), mirrored to trail behind, as the Zero 3 decompilation does it.
- **Decision:** Landing cancels an air slash, reversing that part of D-018. `ComboState` is the plain combo again.
- **Open:** the original also makes one effect when a dash starts; it is not built because its sprite is unknown.

## D-020 The game simulates and draws at 120 per second
2026-12-11 · Accepted

- **Decision:** `GameClock` sets 120 simulation steps per second, caps drawing at 120 and turns vertical sync off.
- **Consequence:** Speeds are unchanged, since tuning is in seconds. A full jump is about 1 pixel lower than in the original (51 instead of 52), because gravity is applied in smaller steps.
- **Consequence:** Tests still count time in original frames; each is two steps.
- **Risk:** on a 60 Hz screen, no vertical sync can show tearing.

## D-019 Wall-slide sprites sit 4 pixels closer to the wall
2026-12-10 · Accepted

- **Context:** The owner set the pivot x of the six base wall-slide sprites to 0.4375, which is 4 pixels off centre in a 64-pixel cell, and asked for the same on every weapon.
- **Decision:** All 69 wall-slide sprites of the Z-Saber, Buster Shot, Triple Rod, Recoil Rod, Chain Rod and Shield Boomerang had their pivot moved by the same 4 pixels. In 128-pixel cells that is 0.46875, so Zero does not jump sideways when a wall attack starts. Sprites whose pivot was already off centre kept their offset.
- **Consequence:** The earlier `.meta` files are in `backup/meta-before-wall-pivot`.

## D-018 Landing: animation, dust, and finishing an air slash
2026-12-10 · Accepted

- **Context:** Landing had no feedback, and an air slash was cut off on touching the ground.
- **Versions offered:** A cosmetic only; B a three-frame pause before running; C only after a hard fall. The owner chose **A** directly, so no artifact was made.
- **Decision:** On touching down from the air or a wall, a three-frame landing animation plays. It never blocks control: running skips it, and jumping, dashing or slashing cut it.
- **Decision:** A puff of dust appears at the feet. `PlayerController.Landed` announces the landing and `PlayerEffects` spawns the dust (Observer), so the hero's logic knows nothing about effects.
- **Decision:** An air slash still going on landing finishes on the ground with its hitbox, as part of `ComboState`. Zero stands still for the rest of it, like a grounded slash, and can cancel with a jump or dash. No landing animation plays in that case.
- **Open:** which dust sprites the original uses for landing is a guess (`FX_DashDust` 6 to 9).

## D-017 Faster entry into play mode
2026-12-10 · Accepted

- **Context:** Pressing Play took 4.5 to 9 seconds, spent reloading every script.
- **Decision:** Entering play mode reloads the scene but not the scripts (`EnterPlayModeOptions.DisableDomainReload`).
- **Decision:** Removed three unused packages: Visual Scripting, Version Control and Multiplayer Center. Unity AI Assistant stays, because Claude controls the editor through it.
- **Consequence:** Static fields keep their values between plays. New code must not rely on mutable static fields, or must reset them with `RuntimeInitializeOnLoadMethod(SubsystemRegistration)`. Static events must be unsubscribed.
- **Consequence:** Editing a script still reloads everything.

## D-016 Camera shows 10 units of height, like the GBA
2026-12-10 · Accepted

- **Context:** The GBA screen is 160 pixels tall, which is 10 units. The test room showed 14, so the same speed looked slower.
- **Decision:** The test room camera shows 10 units. Stages may override it.

## D-015 Movement feel: match the original games
2026-12-10 · Accepted

- **Context:** Replacing the physics changes how Zero feels. The owner asked for the three-version rule to apply to this task.
- **Process:** Three playable versions were published. The owner then asked which was closest to the original. Version A was, but none matched, so the owner chose the original values.
- **Versions:** A Standard (close to the current feel, recommended), B Fast, C Heavy. [Artifact](https://claude.ai/artifact/5a45J8kjwn5YBwyChMzrKA), source in `docs/showcase/D-015-movement`.
- **Decision:** `PlayerTuning` defaults follow the GBA games, converted at 60 frames per second and 16 pixels per unit:

| | Pixels per frame | Units | Seen in |
|---|---|---|---|
| Run | 2 | 7.5 per second | Zero 1, 2, 3 |
| Dash | 3.5, for 29 frames | 13.125 per second, 0.48 s | Speed: Zero 1, 2, 3. Length: Zero 3 |
| Jump | 5, reaching about 50 pixels | 18.75 per second | Zero 1, 3 |
| Gravity | 0.25 per frame | 56.25 per second squared | Zero 1, 3 |
| Fastest fall | 7 | 26.25 per second | Zero 3 |
| Wall slide | 1.5 | 5.625 per second | Zero 3 |
| Wall jump | 4.75 up, pushed away up to 7 frames | 17.8 per second | Zero 1 |
| Releasing jump | Stops rising at once, and ends the wall push | | Zero 1 |
| Late dash | Dash pressed up to 5 frames into a jump still counts | | Zero 1 |

- **Sources:** TASVideos notes for [Zero 1](https://tasvideos.org/5497S) and [Zero 2](https://tasvideos.org/5781S); constants read in the unfinished [Zero 3 decompilation](https://github.com/mmzret/rmz3). Only numbers were used, no code. Nothing was found for Zero 4.
- **Kept different on purpose:** running starts instantly (the original takes about 5 frames), and early presses and late jumps are forgiven.

## D-014 Physics based on Sebastian Lague's controller
2026-12-10 · Accepted

- **Context:** The owner wants the collision handling from Lague's 2D platformer series. The current motor has no slopes or moving platforms.
- **Decision:** Keep his algorithm (raycasts, slopes, moving platforms, gravity derived from jump height and time to apex). Split it into SOLID classes behind `ICharacterMotor`, document it, and run it at the fixed 60 steps per second.
- **Decision:** Running starts, stops and turns instantly, like Zero. His acceleration time becomes a tunable that defaults to 0.
- **Built as:** `RaycastBox` (ray origins), `SlopeSolver` (slopes), `CharacterMotor2D` (the character) and `MovingPlatform` with `IPlatformPassenger`. `BodyMotor2D` was removed.
- **Changed from his version:** one-way platforms use a layer instead of a tag; walls can be checked on either side at will; platforms move before the hero through execution order.
- **Consequence:** The code is MIT licensed, so his notice ships in `mmz5/Assets/Game/ThirdParty`.

## D-013 Repository rules and documents
2026-12-10 · Accepted

- **Decision:** `CLAUDE.md` holds the rules, `docs/GDD.md` the design, this file the decisions, `CREDITS.md` the sources. All files are in English; conversation stays in Vietnamese.
- **Decision:** Git is initialised locally with no commit yet. The sprites show Capcom characters, so nothing is pushed.

## D-012 Asset naming convention
2026-12-10 · Accepted

- **Decision:** Type prefix plus PascalCase, with official English names: Baton became Recoil Rod, Chain became Chain Rod, Lance became Triple Rod, Shield became Shield Boomerang, Buster became Buster Shot, Saber became Z-Saber.
- **Consequence:** 61 files and their sliced sprites were renamed. Sprite ids were kept, so references survive. Enemy names that could not be confirmed are listed in `CREDITS.md`.

## D-011 Input mapping
2026-12-10 · Accepted

- **Decision:** Move: WASD or arrows. Slash: J. Jump: K. Dash: L held, or double tap left or right and hold. Drop through a platform: down + jump. Gamepad stays supported. The earlier keys (Z, X, C, Space, Shift) were removed.
- **Decision:** A dash lasts at most 0.45 s, ends on release, and works only on the ground. A jump out of it keeps the speed.
- **Consequence:** Other keys are decided when their features are built.

## D-010 Scope: 17 stages with Zero, built in milestones
2026-12-10 · Accepted

- **Context:** The full story is very large for a small team, and Zero is Capcom's character.
- **Decision:** The GDD covers the whole game with Zero as the hero. Milestone 1 is only the intro and Selkie's stage; its real cost decides what follows.

## D-009 New code base; sprites only from MgmZEngine
2026-12-10 · Accepted

- **Context:** The owner wanted only the art, with code reorganised from scratch and not based on the old code.
- **Decision:** Everything but sprites was moved out to `backup/`. New code lives in `mmz5/Assets/Game`: kinematic motor, state machine for the hero, data in ScriptableObjects, sprite clips instead of Animator graphs.
- **Consequence:** Physics runs at 60 steps per second instead of 1000. Art can be replaced through `SO_Zero_Visuals`.

## D-008 Import MgmZEngine as the base
2026-12-10 · Superseded by D-009

- **Decision:** Copy the whole engine into the new Unity 6 project and fix what broke.

## D-007 Nul and Keno sprites
2026-12-10 · Dropped for now

- **Context:** Nul is the rival; Keno was an original hero proposed in place of Zero.
- **Decision:** After several revisions of Nul's idle pose, the owner chose to return to story and game. The drafts remain in `art/`.

## D-006 Pixel art style test
2026-12-10 · Superseded by D-009

- **Decision:** 8-bit and 16-bit drafts of Keno were compared. The existing 16-bit style sprites are used instead.

## D-005 Unity as the engine
2026-12-10 · Accepted

- **Decision:** Unity 6000.3.12f1 with the Universal Render Pipeline (2D). Work starts with placeholder blocks, and art replaces them later.

## D-004 Intro, penultimate and final stages
2026-12-10 · Accepted

- **Decision:** Added *Three Minutes* (intro), *Area Zero Stands* (penultimate, played as the townspeople) and *Three More Minutes* (final), plus the playable epilogue *The Meadow*. The intro and the final stage mirror each other.

## D-003 Story told act by act through bosses and maps
2026-12-10 · Accepted

- **Decision:** Four acts. Each boss is a wrong answer to one question: how do we make sure no one dies waiting?

## D-002 Story: *Kenosis*
2026-12-10 · Accepted

- **Decision:** Three years after Zero 4, the world worships Zero and waits to be saved. Zero teaches people to live without him. The *Pass It On* mechanic carries the theme.
- **Open:** the owner has not confirmed that Zero leaves for good at the end.

## D-001 Canon research comes first
2026-12-10 · Accepted

- **Decision:** Summarise Zero 1-4 and the link to ZX before writing. Points that could not be verified are marked in the research document.

---

## Change log

Small fixes that needed no decision.

- 2026-12-10: Split `IDamageable`, `ICharacterMotor` and `ActionBuffer` out of existing classes; documented all code except the motor's internals, which D-014 replaces.
- 2026-12-10: Added tests for the double-tap dash.
- 2026-12-10: The test room gained a ramp and a moving platform.
- 2026-12-10: Fixed falling for a moment when walking over the crest of a slope: the motor now snaps down to walkable ground it was just standing on. Ledges are still fallen from.
- 2026-12-10: Fixed drifting uphill when standing still at the foot of a slope: a walkable slope is no longer treated as a wall.
- 2026-12-11: Renamed the content folders so they are not mixed up, at the owner's request: `Clips` is now `Animations` (files `SO_Anim_...`) and `Attacks` is now `AttackData` (files `SO_AttackData_...`: hit areas, damage and timing).
- 2026-12-11: The owner retimed getting on a ladder (sprites 11, 66, 64 at 12 fps) and off it (14 fps) by hand; `ContentBuilder` now builds them that way.
- 2026-12-11: The owner reworked the wall jump animation by hand (sprites 51, 52, 52, 53); `ContentBuilder` now builds it that way, so a rebuild keeps it.
- 2026-12-11: Ladders, at the owner's request: Zero steps off the top as soon as a third of the body is above it, instead of climbing until the feet reach it. Stepping on from above now starts at that same height (it was 0.4 units below the top), so both ways meet; that half is our choice. The share is `ladderTopShare` in `SO_Zero_Tuning`.
- 2026-12-11: Fixed the running slash's blade, which sat about 18 pixels in front of the hand, and the wrong sprites in the dash, air and ladder shooting poses (see D-029).
- 2026-12-11: The owner also retimed the dash end (sprites 43, 43, 44, 44) and the wall jump (18 fps) by hand; `ContentBuilder` builds them that way. New menu item "MMZ5/Build Player Only" rebuilds the hero without recreating the test room.
- 2026-12-11: The Buster Shot gun was missing from Zero's hand and the charge glow sat off the body; both fixed (see D-029).
