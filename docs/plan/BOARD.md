# Task board

**This file is the only place task status lives.** New here? Follow [START_HERE.md](START_HERE.md). Rules are in [README.md](README.md) section 4. Task details, evidence,
and work logs are in the feature file linked from each row.

Before you do anything else: find your task, set `Status`, `Owner`, and `Updated` on its row, and save this file.

- Statuses: `OPEN` · `IN PROGRESS` · `INACTIVE` (work started but not active; free to take, read the handoff note) · `BLOCKED` · `VERIFY` · `DONE`
- One task per agent. Never start a task that is `IN PROGRESS` under another owner unless its `Updated` time is more than 24 hours old (README 4.7).
- `Updated` is local time, `YYYY-MM-DD HH:MM`.
- Keep edits to this file small: change your own row, add new rows at the end of a phase block. Do not reorder or reformat.

## Start here

Recommended order for the first tasks. Each line can be taken by a different agent at the same time; their files do not overlap.

1. **T-001** and **T-002** (foundations), so every later task can be verified.
2. **T-203**, the inventory audit. It unblocks T-101, the most visible defect in the game.
3. **T-103**, **T-102**: the other two P0 defects.
4. Then phase 1 by priority, and the remaining audits.

The owner questions at the bottom block three tasks. Q-01, Q-04, and Q-07 are answered; Q-02 clears the most of what is left.

## Scene locks

Scene files cannot be merged by hand. Take the lock before editing a scene, release it when you finish or go inactive.

| Scene | Held by | Task | Since |
|---|---|---|---|
| `hub.unity` | — | — | — |
| `Main_Menu_Alpha_(options).unity` | — | — | — |
| `End_Scene_Alpha.unity` | — | — | — |
| `Ending.unity` | — | — | — |
| `StartScene.unity` | — | — | — |
| Prefabs and ScriptableObject assets | — | — | — |
| Unity editor (Play Mode, or a scene open in the editor) | — | — | — |

The prefabs row is one lock for any edit to a `.prefab` or `.asset` file. Name the files in the `Task` column.

The **Unity editor** row is for the one running editor all agents share. Take it before you enter Play Mode or open a
scene through the Unity CLI, and release it when you stop. Compiling and reading the Console do not need it. Rules in
README section 6.

## Features

| ID | Feature | File | Audit | Audit task |
|---|---|---|---|---|
| F00 | Project-wide: repository, structure, cross-cutting cleanup | [F00](features/F00-project-wide.md) | DONE | T-000 |
| F01 | Input and interaction | [F01](features/F01-input-interaction.md) | DONE | T-201 |
| F02 | Player, rooms, doors, light | [F02](features/F02-player-rooms-light.md) | DONE | T-202 |
| F03 | Inventory, containers, crafting | [F03](features/F03-inventory-containers-crafting.md) | DONE | T-203 |
| F04 | Messages, notes, narrative text | [F04](features/F04-messages-narrative.md) | DONE | T-204 |
| F05 | Clock, sanity, status effects | [F05](features/F05-clock-sanity-effects.md) | DONE | T-205 |
| F06 | The Watcher | [F06](features/F06-watcher.md) | DONE | T-206 |
| F07 | The Blind Creep and traps | [F07](features/F07-blind-creep-traps.md) | DONE | T-207 |
| F08 | Puzzles | [F08](features/F08-puzzles.md) | DONE | T-208 |
| F09 | Scene flow, pause menu, game over, endings | [F09](features/F09-scene-flow-endings.md) | DONE | T-209 |
| F10 | Audio | [F10](features/F10-audio.md) | DONE | T-210 |
| F11 | UI and UX | [F11](features/F11-ui-ux.md) | NOT STARTED | T-401 |

When an audit task is finished, change `Audit` here and at the top of the feature file.

## Phase 0 — Foundations

| ID | Task | Feature | Pri | Status | Owner | Updated | Notes |
|---|---|---|---|---|---|---|---|
| T-000 | Create the plan, the rules of engagement, and the baseline | [F00](features/F00-project-wide.md) | P0 | DONE | planning-session | 2026-12-22 15:45 | |
| T-001 | Stop tracking generated editor files (`Logs/`, `UserSettings/`) | [F00](features/F00-project-wide.md) | P1 | DONE | opus-r7m2 | 2026-12-22 18:20 | Removes 9 files from git, not from disk (was 36 before commit `44889e9`) |
| T-002 | Establish how work is verified (compile command, smoke test) | [F00](features/F00-project-wide.md) | P1 | VERIFY | grok-k7p2 | 2026-12-22 18:16 | Compile command recorded. Needs one Play Mode smoke run; see F00 work log |
| T-003 | Write the single start-here file for new agents | [F00](features/F00-project-wide.md) | P1 | DONE | planning-session | 2026-12-22 18:15 | Requested by the owner |
| T-004 | Install the Unity CLI, its MCP server, and Unity documentation access for agents | [F00](features/F00-project-wide.md) | P1 | DONE | planning-session | 2026-12-22 18:48 | Requested by the owner. Agents can compile, read the Console, run Play Mode, and read Unity docs with `unity`; see README section 6. `com.unity.pipeline` is pinned to 1.1.0 |

## Phase 1 — Stability

| ID | Task | Feature | Pri | Status | Owner | Updated | Notes |
|---|---|---|---|---|---|---|---|
| T-101 | Make world containers open and show their items | [F03](features/F03-inventory-containers-crafting.md) | P0 | BLOCKED | — | — | Needs Q-02. T-203 done: live chests are ID prefabs; leftovers still throw. Runtime exception, 8 times in the log |
| T-102 | Fix the volume slider | [F10](features/F10-audio.md) | P0 | DONE | opus-r7m2 | 2026-12-23 10:00 | Checked in Play Mode; see F10 log |
| T-103 | Repair the game-over sequence | [F05](features/F05-clock-sanity-effects.md) | P0 | DONE | opus-r7m2 | 2026-12-23 10:00 | Checked in Play Mode; see F05 log. Game-over scene still logs one exception per death (T-124) |
| T-104 | Make sanity threshold messages fire once and never throw | [F05](features/F05-clock-sanity-effects.md) | P1 | VERIFY | grok-a4n8 | 2026-12-22 18:25 | Compiles. Play Mode: set sanity to 65, 40, then 15; each message once, no exception. Steps in F05 work log |
| T-105 | Clock correctness (hour events, profane effect, `ResumeTime`) | [F05](features/F05-clock-sanity-effects.md) | P1 | VERIFY | grok-k7p2 | 2026-12-22 18:24 | Compiles. Play Mode steps in the F05 work log |
| T-106 | Blind Creep correctness (messages, transfer state, hit timer) | [F07](features/F07-blind-creep-traps.md) | P1 | VERIFY | grok-a4n8 | 2026-12-23 09:20 | Compiles. Play Mode: Clock 480, 60 s transfer, three hits, 3.3 s cooldown. Steps in F07 work log |
| T-107 | Interaction triggers respond only to the player and clean up | [F01](features/F01-input-interaction.md) | P1 | DONE | grok-a4n8 | 2026-12-23 09:51 | Play Mode: F01-12 overlap 2; note and candle toggle once; overlap count; enemy left door still took E. F02-18 remains T-123 |
| T-108 | Move the light mechanic off `E` and clamp the light | [F02](features/F02-player-rooms-light.md) | P1 | VERIFY | grok-k7p2 | 2026-12-23 09:46 | Compiles. Proposed key `Q`. Play Mode: hold E, interact, hold Q to min. Steps in F02 work log |
| T-109 | Fix container event subscriptions | [F03](features/F03-inventory-containers-crafting.md) | P1 | VERIFY | grok-k7p2 | 2026-12-23 11:07 | Compiles. F03-03 confirmed then fixed. Play Mode CLI: closed chests no longer steal journal clicks. Walk/click steps in F03 work log |
| T-110 | Make scene transitions safe (main menu, restart) | [F09](features/F09-scene-flow-endings.md) | P1 | VERIFY | grok-a4n8 | 2026-12-23 11:15 | Compiles. Play Mode: F09-01 fade then unload; Start waits for fade; restart clears ending state. Take-item with E still open. Steps in F09 work log |
| T-111 | Watcher correctness (stale player room, candles) | [F06](features/F06-watcher.md) | P1 | OPEN | — | — | T-206: F06-01 is CODE. Needs T-122. Also F06-09, F06-10. Spawn throws are T-136 |
| T-112 | Make message triggering consistent | [F04](features/F04-messages-narrative.md) | P2 | OPEN | — | — | Worth doing early: simplifies T-104. T-204: T-104 already guards the sanity callers; `TriggerMessage` still ignores play-once |
| T-113 | Stop recipes with no result from destroying items | [F03](features/F03-inventory-containers-crafting.md) | P0 | VERIFY | grok-a4n8 | 2026-12-22 18:22 | Compiles. Play Mode: coins survive Mend; crucifix and ladder still craft. Steps in F03 work log |
| T-114 | Craft only on the workbench that is open | [F03](features/F03-inventory-containers-crafting.md) | P1 | VERIFY | grok-a4n8 | 2026-12-23 11:17 | Compiles. Play Mode: Mend on one bench no longer crafts the other. Walk/click steps in F03 work log |
| T-115 | Stop WatchCtrl granting gears to the empty slot inventory | [F03](features/F03-inventory-containers-crafting.md) | P1 | VERIFY | grok-k7p2 | 2026-12-23 22:28 | Compiles. Grant dropped. Play Mode: Clock 1680 hid HUD, showed Clock Puzzle, journal stayed empty, no exception. Steps in F03 work log |
| T-116 | Report running out of time on the game-over screen | [F05](features/F05-clock-sanity-effects.md) | P2 | OPEN | — | — | Time-out deaths say "You went insane." Shares files with T-104 and T-105 |
| T-117 | Make the pause menu freeze the run | [F01](features/F01-input-interaction.md) | P2 | OPEN | — | — | Nested with note `timeScale`; see F01 T-117 |
| T-119 | Make `DoorTeleport` unlock and enter the ending room | [F02](features/F02-player-rooms-light.md) | P0 | VERIFY | grok-a4n8 | 2026-12-23 08:50 | Compiles. Play Mode: Fixed_Ladder on LadderToF3, Crucifix on basement Door; myRoom EndingRoom. Steps in F02 work log |
| T-120 | Keep `playerFloor` in step with the room the player entered | [F02](features/F02-player-rooms-light.md) | P1 | DONE | grok-a4n8 | 2026-12-23 22:31 | Stairs to F2 set `playerFloor` SecondFloor and 2nd-floor audio; down restored FirstFloor. See F02 log |
| T-121 | Play footsteps while walking | [F02](features/F02-player-rooms-light.md) | P1 | OPEN | — | — | F02-13. Journal stays active |
| T-122 | Point candle checks at the candles that actually light | [F02](features/F02-player-rooms-light.md) | P1 | OPEN | — | — | F02-17. T-111 must switch WatcherAI after this |
| T-123 | Door triggers ignore non-players and survive a second body in the doorway | [F02](features/F02-player-rooms-light.md) | P1 | OPEN | — | — | F02-02, F02-18. Confirm in Play Mode first |
| T-124 | Play one game-over message | [F04](features/F04-messages-narrative.md) | P1 | DONE | opus-r7m2 | 2026-12-23 11:30 | Checked in Play Mode; see F04 log |
| T-125 | Assign the Blind Creep message references | [F04](features/F04-messages-narrative.md) | P1 | OPEN | — | — | F04-12. Needs T-106. `hub.unity` lock |
| T-126 | Close a note when the player walks away | [F04](features/F04-messages-narrative.md) | P1 | OPEN | — | — | F04-10, F04-17. Confirm notes are visible in Play Mode first |
| T-127 | Start the ending and red-book messages that never activate | [F04](features/F04-messages-narrative.md) | P1 | OPEN | — | — | F04-13. `hub.unity` lock |
| T-128 | Play the statue-room enter message for the player | [F04](features/F04-messages-narrative.md) | P2 | OPEN | — | — | F04-14, F04-18 |
| T-129 | Play the live photo-frame and ladder hints | [F04](features/F04-messages-narrative.md) | P2 | OPEN | — | — | F04-15, F04-16. `hub.unity` lock |
| T-130 | Make abandonment trap shutdown safe | [F05](features/F05-clock-sanity-effects.md) | P0 | VERIFY | grok-k7p2 | 2026-12-23 08:50 | Compiles. Play Mode steps in the F05 work log |
| T-131 | Make abandonment see the candles that actually light | [F05](features/F05-clock-sanity-effects.md) | P1 | OPEN | — | — | F05-13. Needs T-122. Not with T-130 (`AbandonmentEffect.cs`) |
| T-132 | Make each drawing-puzzle curse fire once | [F05](features/F05-clock-sanity-effects.md) | P1 | OPEN | — | — | F05-15. `drawingPuzzle.cs`; do not change first-fire amounts |
| T-133 | Hide screen veins when sanity rises above 20 | [F05](features/F05-clock-sanity-effects.md) | P2 | OPEN | — | — | F05-19. Shares `SanityManager.cs` with T-103, T-104, T-116 |
| T-134 | Stop the post-3 AM drain while time is stopped | [F05](features/F05-clock-sanity-effects.md) | P2 | OPEN | — | — | F05-18. Shares `clockCntrl.cs` with T-105 and T-116 |
| T-135 | Confirm the death video and the Creep time-pass watch | [F05](features/F05-clock-sanity-effects.md) | P2 | OPEN | — | — | F05-22, F05-23. Play Mode first; steps in F05 |
| T-136 | Stop Watcher jumps from throwing on a null or empty spawn | [F06](features/F06-watcher.md) | P0 | DONE | opus-r7m2 | 2026-12-23 09:20 | Checked in Play Mode via the Unity CLI; see F06 log. F06-07, F06-08. `floor3Rooms[0]` is null. Player starts in `F1HubRoom` with no spawn |
| T-137 | Make the hallway jumpscare play through once | [F06](features/F06-watcher.md) | P1 | OPEN | — | — | F06-11, F06-12. Play Mode first; steps in F06 |
| T-138 | Cut Watcher per-frame work and sound-flag flicker | [F06](features/F06-watcher.md) | P2 | OPEN | — | — | F06-03, F06-04. Do not change distances or the 13 s cooldown |
| T-139 | Repair the Blind Creep floor grids and floor-3 entrances | [F07](features/F07-blind-creep-traps.md) | P1 | OPEN | — | — | F07-12. Needs T-106 and T-120. `hub.unity` lock |
| T-140 | Make patrol wait for a path before treating arrival | [F07](features/F07-blind-creep-traps.md) | P1 | OPEN | — | — | F07-11. Play Mode first; steps in F07 |
| T-141 | Make beartraps player-only and include the Dining trap | [F07](features/F07-blind-creep-traps.md) | P1 | OPEN | — | — | F07-14, F07-15. Confirm Dining in Play Mode first |
| T-142 | Point the coin summoners at the live chests | [F07](features/F07-blind-creep-traps.md) | P1 | OPEN | — | — | F07-13. Needs Q-02. `hub.unity` lock |
| T-143 | Confirm Creep patrol, chase, hit, and traps in Play Mode | [F07](features/F07-blind-creep-traps.md) | P2 | OPEN | — | — | F07-11, F07-03, F07-14, F07-15. Read-only; steps in F07 |
| T-144 | Make the coin-table opener stop waiting forever | [F08](features/F08-puzzles.md) | P1 | OPEN | — | — | F08-08, F08-10. Hint replay is T-112 |
| T-145 | Lock pause after the player enters the ending room | [F09](features/F09-scene-flow-endings.md) | P1 | OPEN | — | — | F09-11. Needs T-119. `DoorTeleport.cs` |
| T-146 | Set `leftSide` only when the diamond is taken | [F09](features/F09-scene-flow-endings.md) | P1 | OPEN | — | — | F09-10. `DiamondCntrl.cs` |
| T-147 | Make the no-diamond candle sequence turn the candles off | [F09](features/F09-scene-flow-endings.md) | P2 | OPEN | — | — | F09-12. Confirm the eight candles in Play Mode |
| T-148 | Zoom the ending 2 images that actually fade in | [F09](features/F09-scene-flow-endings.md) | P2 | OPEN | — | — | F09-13. `EndingFade.cs` |
| T-149 | Confirm pause, endings, game over, and restart in Play Mode | [F09](features/F09-scene-flow-endings.md) | P2 | OPEN | — | — | F09-01, F09-10, F09-11, F09-14, F09-16. Read-only; steps in F09 |
| T-150 | Point `Clock 12` at `Clock_12.mp3` | [F10](features/F10-audio.md) | P1 | OPEN | — | — | F10-14. Scene locks. Midnight clip GUID is missing |
| T-151 | Stop indoor music outdoors and guard a missing room | [F10](features/F10-audio.md) | P1 | OPEN | — | — | F10-15, F10-17, F10-21. `FloorAudioController.cs`, `ST_Cntrl.cs` |
| T-152 | Restore floor music when the hunt puzzle is closed unsolved | [F10](features/F10-audio.md) | P1 | OPEN | — | — | F10-16. `HuntCheckSolved.cs`. T-217 should read this |
| T-153 | Make `EndingFade` use the live `AudioManager` | [F10](features/F10-audio.md) | P1 | OPEN | — | — | F10-18. Not with T-148 (`EndingFade.cs`). F09-16 / T-149 |
| T-154 | Confirm soundtrack, chimes, typing, hunt music, and ending theme in Play Mode | [F10](features/F10-audio.md) | P2 | OPEN | — | — | F10-03, F10-14, F10-15, F10-16, F10-18, F10-20. Read-only; steps in F10 |
| T-155 | Make the coin table grant once and keep the slideshow up | [F08](features/F08-puzzles.md) | P1 | OPEN | — | — | F08-15, F08-16, F08-17, F08-18, F08-22, F08-23. Confirm F08-21 in T-156 before changing clicks |
| T-156 | Confirm the coin table, slideshow, and west-hall route in Play Mode | [F08](features/F08-puzzles.md) | P2 | OPEN | — | — | F08-15, F08-21, F08-24. Read-only; steps in F08 |
| T-157 | Keep red-book right-click working after a close or page turn | [F08](features/F08-puzzles.md) | P1 | OPEN | — | — | F08-25. `drawingPuzzle.cs` |
| T-158 | Close the red book onto one page | [F08](features/F08-puzzles.md) | P1 | OPEN | — | — | F08-29. `hub.unity` lock |
| T-159 | Confirm the red book, drawing check, and basement symbols in Play Mode | [F08](features/F08-puzzles.md) | P2 | OPEN | — | — | F08-25, F08-27, F08-28, F08-29, F08-31. Read-only; steps in F08 |
| T-160 | Let the player open the pocket watch after midnight | [F08](features/F08-puzzles.md) | P0 | VERIFY | grok-k7p2 | 2026-12-23 09:26 | Compiles. Play Mode: Clock 1680, journal Clock Puzzle, HUD stays hidden until solve. Steps in F08 work log |
| T-161 | Stop the pocket-watch answer picker hanging | [F08](features/F08-puzzles.md) | P0 | VERIFY | opus-r7m2 | 2026-12-23 09:55 | Picker fixed and tested in Play Mode. Numbers not visible until T-171 |
| T-171 | Put the pocket-watch panel on screen | [F08](features/F08-puzzles.md) | P0 | VERIFY | grok-a4n8 | 2026-12-23 09:56 | Centred and scaled to 0.78. Play Mode: watch, gears, numbers, Exit on screen at 16:9 and 4:3. Gear clicks still need a hand check |
| T-162 | Keep pocket-watch gears turning after a close | [F08](features/F08-puzzles.md) | P1 | OPEN | — | — | F08-36. Confirm F08-41 in T-164 before changing clicks |
| T-163 | Play watch success once and close without opening the journal | [F08](features/F08-puzzles.md) | P1 | OPEN | — | — | F08-37, F08-38, F08-42. `hub.unity` lock if Exit or Canvases change |
| T-164 | Confirm the pocket watch in Play Mode | [F08](features/F08-puzzles.md) | P2 | OPEN | — | — | F08-34, F08-35, F08-36, F08-37, F08-38, F08-41. Read-only; steps in F08 |
| T-165 | Snap a photo back when the closest slot is taken | [F08](features/F08-puzzles.md) | P1 | OPEN | — | — | F08-44, F08-48. `LPhotoCntrl.cs`. Do not change padlock numerals |
| T-166 | Confirm the photo wall shuffle, drag, and numerals in Play Mode | [F08](features/F08-puzzles.md) | P2 | OPEN | — | — | F08-12, F08-44, F08-45, F08-47, F08-52. Read-only; steps in F08 |
| T-167 | Slide the journal notification out once | [F11](features/F11-ui-ux.md) | P1 | DONE | opus-r7m2 | 2026-12-23 09:40 | Checked in Play Mode; see F11 log. F11-09 is RUNTIME: about 2,000 errors in 30 s of `hub` at an uncapped frame rate. `NotifCntrl.cs` |
| T-168 | Hide the padlock after a solve and restore movement | [F08](features/F08-puzzles.md) | P1 | OPEN | — | — | F08-54, F08-56. Confirm F08-55 in T-169 before changing Exit |
| T-169 | Confirm the padlock open, clicks, solve, and close in Play Mode | [F08](features/F08-puzzles.md) | P2 | OPEN | — | — | F08-12, F08-54, F08-55, F08-60, F08-61. Read-only; steps in F08 |
| T-170 | Show a journal entry that arrives while the notification is up | [F11](features/F11-ui-ux.md) | P3 | OPEN | — | — | F11-12. `NotifCntrl.cs`, `TaskListTracker.cs` |
| T-172 | Make each skull stage leave its candle lit | [F08](features/F08-puzzles.md) | P1 | OPEN | — | — | F08-66, F08-72. Confirm F08-66 in T-175 first if Play Mode is available |
| T-173 | Show the skull riddle for the current stage | [F08](features/F08-puzzles.md) | P1 | OPEN | — | — | F08-67. Owner may leave the riddles hidden |
| T-174 | Put the Library journal line on its own row | [F08](features/F08-puzzles.md) | P2 | OPEN | — | — | F08-68, F08-69. T-112 still owns `TriggerMessage` |
| T-175 | Confirm the skull statues in Play Mode | [F08](features/F08-puzzles.md) | P2 | OPEN | — | — | F08-66, F08-67, F08-71, F08-73. Read-only; steps in F08 |
| T-176 | Keep the hunt panel open on the first trap | [F08](features/F08-puzzles.md) | P0 | DONE | opus-r7m2 | 2026-12-23 22:26 | First trap leaves the panel open. Checked in Play Mode; see F08 log |
| T-177 | Keep the hunt solved after the answer button | [F08](features/F08-puzzles.md) | P0 | OPEN | — | — | F08-77, F08-81, F08-82. `hub.unity` lock if `AnswerButton` wiring changes |
| T-178 | Stop hunt rerolls while the panel is open and freeze movement | [F08](features/F08-puzzles.md) | P1 | OPEN | — | — | F08-78, F08-79, F08-83. Confirm F08-84 in T-180 before changing gear input |
| T-179 | Make a hunt timeout clear the live traps | [F08](features/F08-puzzles.md) | P1 | OPEN | — | — | F08-80. Do not change the basement teleport or the 3 s jumpscare |
| T-180 | Confirm the scavenger hunt in Play Mode | [F08](features/F08-puzzles.md) | P2 | OPEN | — | — | F08-76, F08-77, F08-78, F08-79, F08-80, F08-81, F08-84. Read-only; steps in F08 |
| T-181 | Confirm the StartScene front door, key, and hunt tutorial in Play Mode | [F08](features/F08-puzzles.md) | P2 | OPEN | — | — | F08-98, F08-99, F08-100, F08-104. Read-only. Only if Q-03 keeps `StartScene` |
| T-182 | Confirm the amulet stars and symbols in Play Mode | [F08](features/F08-puzzles.md) | P2 | OPEN | — | — | F08-101, F08-102. Read-only. Only if Q-06 keeps the puzzle |

## Phase 2 — Feature audits

Audits read code and write documentation. They do not edit project files, so any number can run at once.

| ID | Task | Feature | Pri | Status | Owner | Updated | Notes |
|---|---|---|---|---|---|---|---|
| T-201 | Audit F01 Input and interaction | [F01](features/F01-input-interaction.md) | P1 | DONE | grok-782b | 2026-12-23 02:24 | Play Mode steps for F01-12 are under T-107 |
| T-202 | Audit F02 Player, rooms, doors, light | [F02](features/F02-player-rooms-light.md) | P1 | DONE | grok-9b94 | 2026-12-23 03:25 | Play Mode steps for F02-05 are in the F02 work log |
| T-203 | Audit F03 Inventory, containers, crafting | [F03](features/F03-inventory-containers-crafting.md) | P0 | DONE | grok-a4n8 | 2026-12-22 18:18 | Keep ID system (Q-02). Play Mode steps in F03 for F03-02 leftovers and F03-03 |
| T-204 | Audit F04 Messages, notes, narrative text | [F04](features/F04-messages-narrative.md) | P1 | DONE | grok-c4e1 | 2026-12-23 04:25 | Inventory in `docs/plan/reference/`. Play Mode steps for F04-17 are under T-126 |
| T-205 | Audit F05 Clock, sanity, status effects | [F05](features/F05-clock-sanity-effects.md) | P1 | DONE | grok-a74f | 2026-12-23 05:25 | Play Mode steps for F05-22 and F05-23 are under T-135 |
| T-206 | Audit F06 The Watcher | [F06](features/F06-watcher.md) | P1 | DONE | grok-e4c2 | 2026-12-23 06:26 | Play Mode steps for F06-11 and F06-12 are under T-137 |
| T-207 | Audit F07 The Blind Creep and traps | [F07](features/F07-blind-creep-traps.md) | P1 | DONE | grok-b8d3 | 2026-12-23 07:22 | Play Mode steps for F07-11 are under T-140 and T-143 |
| T-208 | Audit F08 Puzzles | [F08](features/F08-puzzles.md) | P1 | DONE | grok-c584 | 2026-12-23 08:22 | Openers and dependency table done. Per-puzzle audits T-211 to T-218 are DONE. F08 Audit DONE |
| T-209 | Audit F09 Scene flow and endings | [F09](features/F09-scene-flow-endings.md) | P1 | DONE | grok-f9a2 | 2026-12-23 09:23 | Play Mode steps for F09-16 are under T-149 |
| T-210 | Audit F10 Audio | [F10](features/F10-audio.md) | P1 | DONE | grok-d4k7 | 2026-12-23 10:24 | Play Mode steps for F10-14, F10-15, F10-16, F10-18 are under T-154 |
| T-211 | Audit the coin table | [F08](features/F08-puzzles.md) | P1 | DONE | grok-e3c7 | 2026-12-23 11:22 | Play Mode steps for F08-15, F08-21, and F08-24 are under T-156 |
| T-212 | Audit the drawing puzzle and red book | [F08](features/F08-puzzles.md) | P1 | DONE | grok-7b12 | 2026-12-23 12:23 | Play Mode steps for F08-25, F08-27, F08-28, and F08-29 are under T-159 |
| T-213 | Audit the pocket watch | [F08](features/F08-puzzles.md) | P1 | DONE | grok-k9m4 | 2026-12-23 13:24 | Play Mode steps for F08-34, F08-35, F08-36, F08-37, F08-38, and F08-41 are under T-164 |
| T-214 | Audit the padlock | [F08](features/F08-puzzles.md) | P1 | DONE | grok-n8q2 | 2026-12-23 15:23 | Play Mode steps for F08-12, F08-54, F08-55, F08-60, and F08-61 are under T-169 |
| T-215 | Audit the photo wall | [F08](features/F08-puzzles.md) | P1 | DONE | grok-w3k8 | 2026-12-23 14:24 | Play Mode steps for F08-12, F08-44, F08-45, F08-47, and F08-52 are under T-166 |
| T-216 | Audit the skull statues | [F08](features/F08-puzzles.md) | P1 | DONE | grok-h4t9 | 2026-12-23 16:25 | Play Mode steps for F08-66, F08-67, F08-71, and F08-73 are under T-175 |
| T-217 | Audit the scavenger-hunt gear puzzle | [F08](features/F08-puzzles.md) | P1 | DONE | grok-q2m8 | 2026-12-23 17:21 | Play Mode steps for F08-76, F08-77, F08-78, F08-79, F08-80, F08-81, and F08-84 are under T-180 |
| T-218 | Audit unused, tutorial, and amulet puzzle scripts | [F08](features/F08-puzzles.md) | P2 | DONE | grok-p5n2 | 2026-12-23 18:25 | Play Mode steps for F08-98 to F08-102 are under T-181 and T-182. Q-03 and Q-06 still open |

## Phase 3 — Efficiency and structure

Do not start these until the feature they touch has `Audit: DONE` and its phase 1 tasks are closed.

| ID | Task | Feature | Pri | Status | Owner | Updated | Notes |
|---|---|---|---|---|---|---|---|
| T-301 | One shared input instance (replaces about 140 copies) | [F01](features/F01-input-interaction.md) | P2 | OPEN | — | — | Touches 31 scripts: run alone |
| T-302 | One AudioManager, one sound list, one access point | [F10](features/F10-audio.md) | P2 | OPEN | — | — | Needs T-210. Use the T-210 name table. Keep the hub mix. Clock 12 is T-150 |
| T-303 | Remove per-frame waste in the most common components | [F00](features/F00-project-wide.md) | P2 | OPEN | — | — | After T-301 |
| T-304 | Replace object lookups by name and type | [F00](features/F00-project-wide.md) | P2 | OPEN | — | — | Needs T-302 |
| T-305 | Logging cleanup | [F00](features/F00-project-wide.md) | P3 | OPEN | — | — | |
| T-306 | Delete scripts that nothing uses (33 candidates) | [F00](features/F00-project-wide.md) | P2 | OPEN | — | — | Re-check each by GUID on the day. T-218: F08 leftovers still unattached; tutorial and amulet wait for Q-03 and Q-06 |
| T-307 | Remove or archive scenes that are not in the build | [F00](features/F00-project-wide.md) | P3 | BLOCKED | — | — | Needs Q-03 and Q-06. T-218 recorded StartScene and Amulet Scene wiring |
| T-308 | Retire the inventory system that is not kept | [F03](features/F03-inventory-containers-crafting.md) | P1 | BLOCKED | — | — | Needs T-101 and Q-02. T-203 recommends retiring Inv2 |
| T-309 | Keep runtime state out of `Item` assets | [F03](features/F03-inventory-containers-crafting.md) | P2 | OPEN | — | — | |
| T-310 | Merge near-duplicate scripts | [F00](features/F00-project-wide.md) | P3 | OPEN | — | — | F08 Audit DONE. Still wait until F08 phase 1 tasks are closed |
| T-311 | Project layout and naming | [F00](features/F00-project-wide.md) | P3 | OPEN | — | — | Last in phase 3; run alone |
| T-312 | Package audit | [F00](features/F00-project-wide.md) | P3 | OPEN | — | — | |
| T-313 | Asset import audit (audio is 130.8 MB) | [F00](features/F00-project-wide.md) | P3 | OPEN | — | — | |

## Phase 4 — UI and UX

| ID | Task | Feature | Pri | Status | Owner | Updated | Notes |
|---|---|---|---|---|---|---|---|
| T-401 | UI and UX audit and plan | [F11](features/F11-ui-ux.md) | P1 | OPEN | — | — | Produces the rest of this phase. Needs Q-05 |
| T-402 | Clean up message text | [F04](features/F04-messages-narrative.md) | P3 | OPEN | — | — | Scene edits. Use `docs/plan/reference/sendmessage-inventory.md` |
| T-118 | Hide the gameplay cursor unless a puzzle or menu needs it | [F01](features/F01-input-interaction.md) | P2 | OPEN | — | — | Journal stays active; CursorControl never hides |

## Phase 5 — Release readiness

| ID | Task | Feature | Pri | Status | Owner | Updated | Notes |
|---|---|---|---|---|---|---|---|
| T-501 | Build and player settings | [F00](features/F00-project-wide.md) | P2 | OPEN | — | — | Outline only. Needs Q-03 and Q-05 |
| T-502 | Full QA pass of all endings | [F00](features/F00-project-wide.md) | P1 | OPEN | — | — | Outline only |
| T-503 | Propose the Steam achievement list and where each one unlocks | [F00](features/F00-project-wide.md) | P2 | OPEN | — | — | Requested by the owner. Documentation only; can start now. The owner approves the list |
| T-504 | Integrate Steamworks and unlock the achievements | [F00](features/F00-project-wide.md) | P2 | OPEN | — | — | Requested by the owner. Needs T-503 approved and Q-09. No Steam code exists in the project yet |

## Owner decisions

Questions only the project owner can answer. Agents add rows; the owner fills in `Answer`. When an answer unblocks a
task, whoever records it sets that task back to `OPEN`.

| ID | Question | Why it matters | Default if unanswered | Blocks | Answer |
|---|---|---|---|---|---|
| Q-01 | Which copy of the project is the real one? This repository (last commit 2026-07-21), `D:\3OH\3Oclock` (last commit 2026-01-27, and the copy the Unity editor last had open), or the Godot project at `D:/3AM Godot/3oCH` that `.cursor/mcp.json` points to | Work done on the wrong copy is wasted | This repository | Everything | **This repository.** (owner, 2026-12-22) |
| Q-02 | Inventory direction: finish the move to the ID-based container system (`ContainerItems`) and retire the slot-based one (`Inv2`), or the reverse? | Two systems are live at once and the container exception sits between them | Recommended: keep the ID-based system. Confirm after T-203 | T-101, T-308 | |
| Q-03 | `StartScene` (outdoor tutorial) is disabled in the build. Restore it, or delete it with its seven scripts? | Decides whether tutorial code is maintained or removed | Leave untouched | T-307, part of T-306, T-501 | |
| Q-04 | Holding `E` shrinks the player's light permanently. Intended mechanic, or leftover? | `E` is also Interact, so players trigger it by accident | None: the task waits | — | **Intended mechanic, but move it off `E` to a different key.** The key is not chosen yet; T-108 proposes one. (owner, 2026-12-22) |
| Q-05 | Target platforms: Windows only, or also Android or others? The input map has touch actions | Decides controller and touch work, and build settings | Windows only | T-401, T-501 | |
| Q-06 | The Amulet puzzle exists only in a test scene. Cut it or integrate it? | 475 lines kept or deleted | Leave untouched | T-307, part of T-306 | |
| Q-07 | May agents commit and push on their own, and is 24 hours the right limit before a silent claim counts as abandoned? | Sets how claims are shared between agents working in separate clones | No commits without being told to; 24 hours | — | **Commit and push, one task per commit.** The 24-hour limit stands until changed. (owner, 2026-12-22) |
| Q-08 | Several agents are running in the same folder (`D:\3OclockHorror-Fresh`) at once. They share one git index and one copy of `BOARD.md`, so one agent's `git commit` sweeps up another's staged files (T-001's removals landed in "T-002: claim") and board edits mix. Should each agent get its own clone or `git worktree`? | Commits end up under the wrong task ID, and a half-saved board can be committed | Each concurrent agent works in its own clone or worktree; until then, commit with `git commit -m "..." -- <paths>` so only named paths are included | — | |
| Q-09 | Steam achievements: does the game have a Steam App ID yet (a Steamworks partner app), and who enters the achievements on the Steamworks site? Agents cannot do that part | Achievements are defined per app on the Steamworks site; the game code can only unlock ones that exist there | T-503 goes ahead; T-504 waits | T-504 | |
