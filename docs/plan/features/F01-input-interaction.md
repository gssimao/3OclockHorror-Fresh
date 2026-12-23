# F01 — Input and interaction framework

**Audit:** DONE (2026-12-23, T-201, grok-782b). Every script in the scope table was read. `hub.unity` was read for
component wiring, including `Candle.prefab`, `Container.prefab`, and `NewWorkBench.prefab` instances, which a GUID
search of unpacked scene objects misses. Play Mode was not run.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Input System/` | `UniversalControls.cs` (generated from `UniversalControls.inputactions`; never edit by hand), `InputManager.cs` †, `PlayerTouchWalk.cs` ‡ |
| `Alpha Test/Input System/oldSystem/` | `InputTouch.cs` † |
| `Alpha Test/Scripts/Action Scripts/` | `GameActions.cs`, `GameActionTrigger.cs`, `DisableGameObjectGA.cs` †, `EnableGameObject.cs` † |
| `Alpha Test/Scripts/Action Scripts/Player Movement Game Action/` | `AllowPlayerMovementGA.cs`, `StopPlayerMovementGA.cs` |
| `Alpha Test/Scripts/Inv2/` | `invInput.cs` |
| `Alpha Test/Scripts/Test/` | `InteractibleTrigger.cs`, `DisableGameAction.cs` †, `MakeBig.cs` †, `TriggerGA.cs` † |
| `Alpha Test/Scripts/Android Only/` | `disableForAndroid.cs` |
| `Alpha Test/Scripts/Windows Only/` | `disableforWindows.cs` |
| `Alpha Test/Scripts/Game Managers/` | `CursorController.cs` |
| `Alpha Test/Scripts/InGame Actions/` | `CursorControl.cs` |

† unused in the shipped scene flow (GUID search on 2026-12-23). ‡ attached only in `StartScene`, which is disabled in the build.

`GameActions` is the base class. The 28 subclasses live in several features; the table under "How it works today" lists
each one. `TriggerGA` is not a subclass.

## How it works today

### Input map

`UniversalControls.inputactions` is the live action asset. `UniversalControls.cs` is the generated C# wrapper; its
embedded JSON matches the asset. There is no shared instance: 31 scripts each call `new UniversalControls()` and
`Enable()` it (search on 2026-12-23). Bindings:

| Map | Action | Bindings | Who reads it in the shipped flow |
|---|---|---|---|
| Player | `MovePlayer` | WASD, arrows, gamepad left stick | `PlayerMovement` |
| Player | `Interact` | `E` | `invInput` (`performed`), `GameActionTrigger` (`started`), `roomCntrl` (`performed`), `TryingToLeaveEndingRoom` (`triggered` in `Update`) |
| Player | `Light` | `E` with **Hold** | `LightMatch` (`performed`). F02-01 / T-108 |
| Player | `PauseMenu` | `Esc` | `invInput` |
| Player | `TouchInput`, `TouchPosition`, `TouchPress` | primary touch | nobody in project scripts |
| UI | `CursorPosition` | mouse, touch | nobody in project scripts |
| UI | `Select` | left mouse, tap | puzzles |
| UI | `OtherSelect` | right and middle mouse | puzzles |

`Interact`, `Light`, and `PauseMenu` have no gamepad binding. The gamepad stick composite is tagged `Keyboard&Mouse`.
The one control scheme has an empty device list. `activeInputHandler` is 2 (both input systems), which is why leftover
`Input.*` calls still compile.

Nine live legacy `Input.` calls remain, in five scripts: `InventoryManager.cs:144, 174`, `RotationBigGear.cs:161, 167`,
`GearRotation.cs:28, 34`, `WorkbenchDrawer.cs:22, 25` (StartScene only), `JournalFunction.cs:22` (unused).

### Game actions

`GameActions` is a `MonoBehaviour` with a public `delay` and a virtual `Action()` that does nothing
(`GameActions.cs:7-8`). A trigger or `invInput` runs a list of these in a coroutine: wait `delay` seconds, then call
`Action()`. The unpacked `GameActionTrigger` default-action references counted in `hub` all have `delay: 0`.

Twenty-eight scripts derive from `GameActions`:

| Class | Owner | What `Action()` does | Where it is used |
|---|---|---|---|
| `AllowPlayerMovementGA` | F01 | `PlayerMovement.ChangeCanMove(true)` | `hub`: `Player2`, `Listener`, coin-puzzle Exit, photo-puzzle Exit. Journal close uses the `Listener` copy |
| `StopPlayerMovementGA` | F01 | `ChangeCanMove(false)` | `hub`: `Player2`, `Listener`. Journal open uses the `Listener` copy |
| `DisableGameObjectGA` | F01 | `SetActive(false)` on a public field named `gameObject` | unused |
| `EnableGameObject` | F01 | `SetActive(true)` on this object | unused |
| `DisableGameAction` | F01 | `SetActive(false)` on this object | unused |
| `MakeBig` | F01 | `localScale = (2,2,2)` | unused |
| `ShowJournal` | F03 | raises `ShowJournal.Show` | `Container.prefab`, `NewWorkBench.prefab` |
| `HideJournal` | F03 | raises `HideJournal.Hide` | `hub` `Listener` exit list; both live container prefabs |
| `FullyOpenJournal` | F03 | raises `FullyOpenJournal.FullShow(-500)` | `hub` `Listener` open list |
| `ShowMend` / `HideMend` | F03 | raise mend UI events | `NewWorkBench.prefab` |
| `DrawerAnimationUpGA` / `DownGA` | F03 | LeanTween the interact drawer | 1 each in `hub` |
| `ContainerItems` | F03 | show container UI and listen for slot clicks | 3 unpacked in `hub` + 9 chests + 2 workbenches |
| `HideContainerItems` | F03 | raises `HideItems` | both live container prefabs |
| `OpenBenchGA` | F03 | toggle the unused slot-system workbench | `Workbench.prefab` only; that prefab is not in `hub` |
| `OpenNotesGA` | F04 | toggle the note panel and set `Time.timeScale` to 0 or 1 | 17 in `hub` |
| `DoorTeleport` | F02 | fade and teleport, with key and padlock checks | 4 in `hub` |
| `LightCandleGA` | F02 | toggle candle lights unless `EternalLight` | `Candle.prefab` (57 instances) |
| `PuzzleOpenerGA` | F08 | request journal container ID 1; open coin table or play a hint | 1 in `hub` |
| `PhotoPuzzleOpenerGA` | F08 | open photo wall if the journal holds the photos, else hint | 1 in `hub` |
| `Turn1GA`–`Turn4GA` | F08 | rotate skull statues | 1 each in `hub` |
| `UpdatePillarStage` | F08 | check skull solution stages and light candles | 1 in `hub` |
| `ShowInteractionGA` / `HideInteractionGA` | F11 | raise the "press E" prompt events | 19 unpacked each in `hub`, plus `Candle.prefab` |

`JournalToggle` on `Task_Inv` listens to `ShowJournal`, `FullyOpenJournal`, and `HideJournal`. `OnDisable` unsubscribes
`Show` and `Hide` and leaves `FullShow` subscribed (`JournalToggle.cs:17-20`). The journal object stays active the whole
time; opening it only tweens local X.

### Triggers

`GameActionTrigger` holds `defaultAction`, `exitActions`, and `bAutoTrigger`. `Awake` builds and enables its own
`UniversalControls` and never disables it (`GameActionTrigger.cs:17-21`). `OnTriggerEnter2D` raises the static
`TriggerActive` event, then either runs `Execute()` at once or subscribes `Execute` to `Interact.started`.
`OnTriggerExit2D` raises `TriggerInactive`, unsubscribes if it was not auto, and runs the exit list. There is no tag,
layer, or player check, and no `OnDisable`.

A second enter without an exit adds a second `Interact.started` subscription, so one `E` starts `TriggerAction` twice
(`GameActionTrigger.cs:22-28, 40-46`). `StartCoroutine(nameof(TriggerAction))` can run overlapping copies.

Most interactables carry **two** triggers on the same object: one auto trigger that shows and hides the `E` prompt, and
one press trigger that runs the real action. Notes, candles, the photo frame, and the coin table follow that pattern.
Containers and workbenches use a single auto trigger.

Live counts in `hub` (GUID search plus prefab instances, 2026-12-23):

| Source | `GameActionTrigger` |
|---|---|
| Unpacked objects in `hub.unity` | 50 GUID hits (includes 3 candle-prefab overrides) |
| 57 `Candle.prefab` instances × 2 | 114 |
| 9 `Container.prefab` instances × 1 | 9 |
| 2 `NewWorkBench.prefab` instances × 1 | 2 |

Unpacked triggers: 24 press-`E`, 23 auto, 3 prefab overrides. `F1HubRoom/Note (1)` has a press trigger whose
`defaultAction` list is empty (`hub.unity` object `Note (1)` under `F1HubRoom`).

The player has two colliders that both collide with trigger layers: `Player2` has a solid `BoxCollider2D` on layer
`player` (8), and child `PlayerTrigger` has a trigger `CircleCollider2D` plus its own `Rigidbody2D` on Default (0).
Physics2D lets layers 0 and 8 collide. `TheBlindCreep` has a `Rigidbody2D`. `Watcher` has a solid `BoxCollider2D`.
Whether one walk-in raises `OnTriggerEnter2D` twice is F01-12 (`SUSPECT` until Play Mode).

### The listener

`invInput` sits on `Player2/Listener`. `roomCntrl`, `CandleScript`, and `workbench_cntrl` find it with
`GameObject.Find("Listener")`. `Awake` builds input, enables it, and subscribes `Interact.performed` and
`PauseMenu.performed`. `OnEnable` subscribes the two trigger events. `OnDisable` disables input and unsubscribes
everything it added, but `Awake` is what subscribed the keys, so a disable/enable cycle leaves the keys dead
(`invInput.cs:46-75`).

`E` (`Interaction`): if `JournalActive`, run the exit list (close journal, allow movement). Else if `bTriggerActive` is
false, run the open list (`FullyOpenJournal` to x = -500, `StopPlayerMovementGA`). The serialized `Journal` field is
never read. `Esc` toggles `escCanv` (`EscMenu`) and does nothing else (`invInput.cs:112-122`).

`TriggerActive` / `TriggerInactive` set one boolean. Every trigger enter sets it true; every trigger exit sets it false.
Leaving one of two overlapping triggers therefore clears the flag while the player is still inside the other.

`PlayerMovement.Canvases` in `hub` lists Inventory Canvas, `BCKnockout`, `RedBook`, `Lock`, `CoinPuzzle`, and
`PhotoPuzzle`. It does not list `Journal` or `EscMenu`. Journal movement is stopped only by `StopPlayerMovementGA`.
The pause canvas does not stop movement.

### Prompt, cursor, platform, leftover touch

`InteractibleTrigger` on `Player2/PlayerTrigger` sets `Tooltip.Message` to `"E"` when a collider tagged `Interactible`
enters, and clears it on exit. It also raises `DisableJournal` / `EnableJournal`, which `invInput` no longer listens to
(`InteractibleTrigger.cs:8-24`; `invInput.cs:54-55`). `Tooltip` on `TuitorialPopup` shows that message when the player
is farther than 0.3 from the tooltip object.

`CursorControl` on `Player2` runs every frame. It shows the cursor if any object in its `UIs` list is active, otherwise
hides it. The list includes `Journal`, and `Journal` is active in the saved scene, so the hide branch never runs
(`CursorControl.cs:20-37`; `hub` `Journal` `m_IsActive: 1`). `CursorController` on the main-menu object `Cursor` sets
`cursorArrow` at `Start` and forces `Cursor.visible` every frame. Its `cursorDown` texture is unassigned (`fileID: 0`).
`SanityManager`, `clockCntrl`, and `EndScreen` also write `Cursor.visible`.

`disableForAndroid` on `Dialog Canvas/BlackTop/Press to Continue` turns that object off unless the platform is Android.
`disableforWindows` on `Mouse click image` turns that object off unless the platform is `WindowsPlayer`. In the Unity
editor the platform is `WindowsEditor`, so the mouse-click hint is off during editor Play Mode
(`disableforWindows.cs:8-11`).

The old touch path is unused in `hub`. `InputManager` is attached nowhere; it would `Find("Player2")` and call
`PlayerTouchWalk`. `PlayerTouchWalk` is only in `StartScene`. It subscribes to `PlayerMovement.EventOnPerformedTouch`,
which nothing raises. `GoToTarget` is empty. `InputTouch.cs` is generated from `Assets/Input System/InputTouch.inputactions`;
that `.inputactions` file is not in this project. The class embeds the JSON.

`TryingToLeaveEndingRoom` builds input in `Awake` and never disables it. It polls `Interact.triggered` in `Update`.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F01-01 | P2 | CODE | Every interactive component builds its own copy of the input map from JSON and enables it: 31 scripts. Prefab instances make the live `hub` count higher than the earlier "about 140" unpacked estimate (53 doors + unpacked triggers + 16 leftover containers + candles, chests, workbenches, and others) | search `new UniversalControls()` 2026-12-23; `GameActionTrigger.cs:19-20` |
| F01-02 | P1 | CODE | `GameActionTrigger` has no player check. Any collider that enters can auto-run the list or subscribe `Execute`. A second enter without an exit subscribes again, so one `E` runs the list twice. For a toggle such as `OpenNotesGA` that is open then close | `GameActionTrigger.cs:22-29, 40-46`. Whether the Watcher or Blind Creep actually enters a note or candle is still Play Mode (T-107) |
| F01-03 | P1 | CODE | `GameActionTrigger` and `TryingToLeaveEndingRoom` enable their input object and never disable or dispose it | `GameActionTrigger.cs:17-21`; `TryingToLeaveEndingRoom.cs:17-22` |
| F01-04 | P1 | CODE | "Is the player touching something" is one boolean fed by every trigger. Leaving one of two overlapping triggers clears it while the player is still inside the other, so `E` opens the journal. The remaining trigger is still subscribed, so the same press also runs that interaction | `GameActionTrigger.cs:14-15, 24, 32`; `invInput.cs:85-91, 126-133` |
| F01-05 | P2 | CODE | `E` has three meanings that depend on hidden state: interact, toggle the journal, and (held) shrink the light. See F02-01 | `invInput.cs:86-91`; `UniversalControls.inputactions` `Interact` and `Light` |
| F01-06 | P2 | CODE | `invInput` unsubscribes keys in `OnDisable` but subscribes them in `Awake`, so disabling and re-enabling `Listener` leaves `E` and `Esc` deaf | `invInput.cs:46-75` |
| F01-07 | P2 | CODE | The pause menu only toggles `EscMenu`. Nothing sets `Time.timeScale`, and `EscMenu` is not in `PlayerMovement.Canvases`, so the clock, enemies, and walking continue behind it. The only gameplay script that pauses time is `OpenNotesGA` | `invInput.cs:112-122`; `OpenNotesGA.cs:41, 49`; `hub` `PlayerMovement.Canvases` |
| F01-08 | P2 | CODE | Nine live calls to the legacy `Input` class remain, working only because both input systems are enabled | listed above |
| F01-09 | P3 | CODE | `Interact`, `Light`, and `PauseMenu` have no gamepad binding; movement does | `UniversalControls.inputactions` |
| F01-10 | P3 | CODE | A second, older touch path (`InputManager`, `InputTouch`, `PlayerTouchWalk`) exists beside `UniversalControls`. The live map's own touch actions are unread. Fate depends on Q-05 | `InputManager.cs:21-23`; `PlayerTouchWalk.cs:21, 40-48`; no project script reads `Player.Touch*` |
| F01-11 | P3 | CODE | `invInput` is the game-wide input listener but is named and filed as inventory code, and is located by `GameObject.Find("Listener")` in three scripts | `roomCntrl.cs:56`, `CandleScript.cs:24`, `workbench_cntrl.cs:28` |
| F01-12 | P1 | RUNTIME | `Player2` and `PlayerTrigger` each have a collider. In Play Mode a candle and a press door both recorded overlap 2 from one stand-in. Before T-107 that was the double-subscribe case in F01-02 | `hub` `Player2` / `PlayerTrigger`; T-107 Play Mode 2026-12-23 |
| F01-13 | P2 | CODE | `CursorControl` hides the cursor only when every listed UI is inactive. `Journal` is in that list and is active in `hub`, so the gameplay cursor never hides | `CursorControl.cs:23-36`; `hub` `Journal` active; `CursorControl` `UIs` list |
| F01-14 | P3 | CODE | `disableforWindows` keeps its object only on `WindowsPlayer`. Editor Play Mode on Windows reports `WindowsEditor`, so `Mouse click image` is hidden while testing | `disableforWindows.cs:8-11`; `hub` object `Mouse click image` |
| F01-15 | P3 | CODE | Main-menu `CursorController.cursorDown` is unassigned. `OnMouseEnter` would call `SetCursor` with a null texture | `CursorController.cs:9, 27-30`; menu object `Cursor` `cursorDown: {fileID: 0}` |
| F01-16 | P2 | CODE | `F1HubRoom/Note (1)` has a press `GameActionTrigger` with an empty `defaultAction` list, so `E` there runs nothing | `hub.unity` `F1HubRoom/Note (1)` |
| F01-17 | P3 | CODE | `JournalToggle.OnDisable` does not unsubscribe `FullyOpenJournal.FullShow` | `JournalToggle.cs:14, 17-20` |
| F01-18 | P3 | CODE | `InteractibleTrigger` still raises journal enable/disable events that nothing listens to. The live effect is only `Tooltip.Message` | `InteractibleTrigger.cs:8-24`; `invInput.cs:54-55` |

F01-02 was `SUSPECT`. The missing player check and the double subscribe are now `CODE`. Enemy walk-through is still
unconfirmed in Play Mode and stays on T-107.

## Tasks

### T-107 — Make interaction triggers respond only to the player and clean up after themselves
- **Priority:** P1 · **Phase:** 1 · **Findings:** F01-02, F01-03, F01-04, F01-12, F02-02
- **Problem:** Triggers and doors accept any collider and leak key subscriptions, which can double-fire actions,
  open the journal over an interaction, or leave a door unresponsive.
- **Files:** `GameActionTrigger.cs`, `TryingToLeaveEndingRoom.cs`, `roomCntrl.cs` (only `OnTriggerEnter2D`, `OnTriggerExit2D`, `OnDisable`), `invInput.cs` (only the trigger-active tracking).
- **Done when:** Only the player's collider activates a trigger or door; entering twice never subscribes twice; exit by a
  non-player collider changes nothing; disabling or destroying a trigger removes its subscription; the journal does not
  open while the player is inside any trigger.
- **Verify:** First confirm F01-02 and F01-12 in Play Mode: walk into a note and a candle and watch whether `E` opens
  then immediately closes the note, or lights then unlights the candle (two player colliders). Then stand in a door
  while the Blind Creep or Watcher crosses it and press `E`. Stand where two triggers overlap, step out of one, press `E`.
- **Notes:** Do not change which key does what; that is T-108 and Q-04. Keep the per-component input objects for now; T-301 replaces them.
  T-201 confirmed the player has two colliders on colliding layers; treat a double toggle on one walk-in as confirmation of F01-12.

### T-117 — Make the pause menu freeze the run
- **Priority:** P2 · **Phase:** 1 · **Findings:** F01-07
- **Problem:** `Esc` only shows `EscMenu`. Time, the clock, enemies, and walking continue.
- **Files:** `invInput.cs`. If movement must stop, `PlayerMovement.cs` only if `EscMenu` is added to `Canvases` by a scene edit — prefer stopping movement in code.
- **Done when:** While `EscMenu` is open, the player cannot walk, the clock does not advance, and closing the menu restores both. Opening a note still uses `timeScale` as it does today, or the two pauses are made to nest without leaving `timeScale` stuck.
- **Verify:** Open pause in `hub`, wait, walk, close pause. Open a note, open pause, close both, confirm time is running.
- **Notes:** Do not change pause layout or wording. Nested pause with `OpenNotesGA` is the trap.

### T-118 — Hide the gameplay cursor unless a puzzle or menu needs it
- **Priority:** P2 · **Phase:** 4 · **Findings:** F01-13, F01-15
- **Problem:** `CursorControl` never hides the cursor because `Journal` stays active. The menu hover texture is missing.
- **Files:** `CursorControl.cs`, `CursorController.cs`. Scene edits only if the `UIs` list must change; take the `hub` lock if so.
- **Done when:** In `hub` with no puzzle, journal, or pause open, the cursor is hidden; opening those UIs shows it; closing them hides it again. Menu hover does not clear the cursor texture.
- **Verify:** Play `hub`, confirm cursor hidden while walking; open journal, a puzzle, and pause; return to the menu and hover the cursor object.
- **Notes:** `JournalToggle` moves the journal; it does not deactivate it. Test `activeSelf` against that. Needs no Q-05 answer.

### T-201 — Audit F01
- **Priority:** P1 · **Phase:** 2
- **Problem:** The scripts listed as not yet read have not been examined, and the list of all 28 `GameActions` subclasses and what each does has not been written.
- **Files:** Read-only for project files. Edits this file.
- **Done when:** This file describes every script in scope, the table of all `GameActions` subclasses (owner feature, what it does,
  where it is used) is added, findings are complete, and new tasks are on the board. Set `Audit: DONE` at the top and on the board.

### T-301 — One shared input instance
- **Priority:** P2 · **Phase:** 3 · **Findings:** F01-01, F01-06, F01-08
- **Problem:** Independent input objects make input order unpredictable, waste memory and load time, and make
  "who handles `E` right now" impossible to reason about.
- **Files:** All 31 scripts that call `new UniversalControls()` (search for the call to list them), plus one new script for the shared access point.
- **Done when:** Exactly one `UniversalControls` instance exists at runtime, every script reaches it through one access point,
  every subscription has a matching unsubscription, and no live legacy `Input.` call remains.
- **Verify:** Search shows one `new UniversalControls()`; smoke test; every puzzle that uses `UI.Select` or `UI.OtherSelect` still responds.
- **Notes:** Touches files in F02, F03, F08, and F09, so it must not run while tasks on those files are in progress. Do it after the phase 1 fixes. Can be done in slices by feature if each slice leaves the game working.

## Work log

### 2026-12-23 02:24 · T-201 · grok-782b · DONE
- **Changed:** F01 now describes every in-scope script, the live input map, all 28 `GameActions` subclasses, trigger counts including prefab instances, cursor and platform scripts, and the leftover touch path. F01-02 is now `CODE` for the missing player check. New findings F01-12 through F01-18. T-107 notes updated. Added T-117 and T-118.
- **Files:** `docs/plan/features/F01-input-interaction.md`, `docs/plan/BOARD.md`
- **Verified:** Read every script in the F01 scope table and every `GameActions` subclass. GUID-searched scenes and prefabs. Parsed `hub.unity` wiring, player colliders, layers, and the Physics2D matrix. Re-counted `new UniversalControls()` (31) and live `Input.` calls (9). Did not run Play Mode, so F01-12 and enemy walk-through stay unconfirmed. Unity CLI was not installed on this machine.
- **Follow-ups:** T-117, T-118. T-107 notes updated. Play Mode steps for F01-12 are under T-107 Verify.

### 2026-12-23 09:51 · T-107 · grok-a4n8 · DONE
- **Changed:** `GameActionTrigger` and `roomCntrl` now treat a collider as the player when it is tagged `Player` or sits under `PlayerMovement`. Each keeps a player-overlap count, so the second player collider does not subscribe or fire again, and leaving one collider does not drop the interaction while the other is still inside. A non-player enter or exit is ignored. Disable or destroy unsubscribes `E` and, for triggers, raises `TriggerInactive`. `invInput` counts overlapping triggers instead of one boolean. `GameActionTrigger` and `TryingToLeaveEndingRoom` disable and dispose their input objects.
- **Files:** `GameActionTrigger.cs`, `TryingToLeaveEndingRoom.cs`, `invInput.cs`, `roomCntrl.cs` (trigger enter/exit/disable only)
- **Verified:** `unity recompile` clean. Play Mode in `hub`: F01-12 confirmed (`Flame` and `Door(HubToWestHall)` overlap 2). One `E` opened `Note` and left it open; a second `E` closed it. One `E` lit `Flame` and left it lit. A dummy collider entering and leaving the candle and the auto note changed nothing. Standing in `Container` and `Flame` together, then leaving `Container`, kept `triggerCount` at 2. After leaving every trigger, `E` opened the journal; inside a trigger it did not. Disabling the candle press trigger while inside cleared its subscription. `Door(HubToWestHall)` was enabled only for the test: Watcher and Blind Creep crossed and left, overlap stayed 2, then `E` moved the player from `F1HubRoom` to `F2HubRoom`. Did not Play-Mode test `TryingToLeaveEndingRoom`. Did not fix F02-18 locked auto doors (T-123). Old-code double toggle was not run before the fix.
- **Follow-ups:** T-123 still owns F02-18.
