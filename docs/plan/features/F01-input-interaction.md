# F01 — Input and interaction framework

**Audit:** DONE (2026-12-23, T-201, grok-a7k2). Every script in the scope table was read. `hub.unity` and the live
prefabs were read for component wiring, including `Candle.prefab`, `Container.prefab`, and `NewWorkBench.prefab`
instances, which a GUID search of unpacked scene objects misses. Play Mode was not run.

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

† appears unused in the shipped scene flow (GUID search on 2026-12-23). ‡ attached only in `StartScene`, which is disabled in the build.

`GameActions` subclasses that live in other features are listed in the table below. Their behaviour belongs to those
feature files; this file records only how the trigger framework calls them.

## How it works today

### Input map

`UniversalControls` is the C# class Unity generates from `UniversalControls.inputactions`. There is no shared instance:
31 scripts each call `new UniversalControls()` and enable it. In `hub` that is **264 live creator components**, not the
earlier "about 140": 172 `GameActionTrigger` (47 unpacked + 57 `Candle.prefab` × 2 + 9 `Container.prefab` + 2
`NewWorkBench.prefab`), 53 `roomCntrl`, 16 leftover `ContainerControl`, and 23 other live creators. Bindings are in
BASELINE section 5. The live map has two action maps:

- **Player:** `MovePlayer` (WASD, arrows, gamepad left stick), `Interact` (`E`), `Light` (`E` with Hold), `PauseMenu`
  (`Esc`), and three unused touch actions (`TouchInput`, `TouchPosition`, `TouchPress`). No game code reads the
  `UniversalControls` touch actions.
- **UI:** `CursorPosition` (mouse, touch), `Select` (left mouse, tap), `OtherSelect` (right and middle mouse).

`Interact`, `Light`, and `PauseMenu` have no gamepad binding. `E` is both Interact and Light.

A second generated map, `InputTouch`, still exists as C#. Its source asset `InputTouch.inputactions` is gone, and
nothing in any scene attaches `InputManager`, the only script that constructs it.

### Game actions

`GameActions` is a `MonoBehaviour` with a public `delay` and a virtual `Action()`. Twenty-eight scripts derive from it.
A trigger does not call `Action()` directly: it starts a coroutine that, for each action in order, waits
`WaitForSeconds(delay)` and then calls `Action()`. Every live action wired in `hub` has `delay` 0.

`GameActionTrigger` holds two lists, `defaultAction` and `exitActions`, and a flag `bAutoTrigger`. In `Awake` it builds
and enables its own `UniversalControls`. There is no `OnDisable` or `OnDestroy`.

On `OnTriggerEnter2D`, with no tag or layer check:

1. It raises the static event `TriggerActive`.
2. If `bAutoTrigger`, it runs `defaultAction` at once.
3. Otherwise it subscribes `Execute` to `Player.Interact.started`. A second enter subscribes again.

On `OnTriggerExit2D`, again with no collider check:

1. It raises `TriggerInactive`.
2. If the trigger is not auto, it unsubscribes `Execute` once.
3. If `exitActions` is not empty, it runs that list.

`Execute` (the key callback) and the public `Execute()` (used by the skull puzzle) both start the same coroutine.
`UpdatePillarStage` calls `Candle1.Execute()` and friends so lighting a skull candle does not need the player to press `E`.

Most interactable notes in `hub` carry **two** unpacked triggers on the same object: an auto trigger that shows and hides
the interaction prompt, and a manual trigger that opens the note on `E`. Candles do the same on `Flame`.

### The listener, journal, and pause

`invInput` sits on the object named `Listener` in `hub`. Other scripts find it with `GameObject.Find("Listener")`.
In `Awake` it builds its own input object, enables it, and subscribes `Interact.performed` and `PauseMenu.performed`.
In `OnEnable` it subscribes to `GameActionTrigger.TriggerActive` and `TriggerInactive`. `OnDisable` unsubscribes those
and disables the input object, but `Awake` does not run again, so a disable/enable cycle leaves `Interact` and
`PauseMenu` deaf and the input object disabled.

`E` on the listener:

- If the journal is marked open, run `exitActions` (in `hub`: `HideJournal`, then `AllowPlayerMovementGA`).
- Else if `bTriggerActive` is false, run `defaultAction` (in `hub`: `FullyOpenJournal`, then `StopPlayerMovementGA`).
- Else do nothing: the player is treated as standing in a trigger, so `E` belongs to that trigger.

`bTriggerActive` is one boolean. Any trigger enter sets it true; any trigger exit sets it false.

`Esc` only toggles `escCanv` (`EscMenu` in `hub`). It does not set `Time.timeScale`, stop the clock, or block movement
by itself. `PlayerMovement` does freeze the player while any object in its `Canvases` list is active, and `EscMenu` is
on `CursorControl`'s UI list, so the pause canvas can still stop walking and show the cursor. The clock and enemies
keep running. The only game script that writes `Time.timeScale` is `OpenNotesGA`.

The serialized `Journal` field on `invInput` is unused. Opening the journal is entirely the two action lists.

### Prompt, tooltip, and leftover touch path

`InteractibleTrigger` sits on `PlayerTrigger`, a child of `Player2`. That child has a trigger `CircleCollider2D`
(radius 0.2) and its own dynamic `Rigidbody2D`. When a collider tagged `Interactible` enters, it sets
`Tooltip.Message` to `"E"` and raises unused events `DisableJournal` / `EnableJournal` (`invInput` has those
subscriptions commented out). On exit it clears the message. `hub` has 106 objects tagged `Interactible`.
`Tooltip` itself is a world-space label that shows `Message` when the player is farther than 0.3 units from it.

`Player2` also has a non-trigger `BoxCollider2D` (about 0.16 × 0.12, tag `Player`, layer 8). Layer 8 collides with
layer 0, which is where most triggers sit. So one walk into a trigger can deliver **two** enter events: the body and
the child. `GameActionTrigger` treats both as a valid enter.

The Watcher has a non-trigger `BoxCollider2D` and can enter triggers. The Blind Creep has no `Collider2D` on herself
or her children, so she cannot fire `OnTriggerEnter2D`.

The older touch path is unfinished. `InputManager` is attached nowhere. `PlayerTouchWalk` is on `Player2` only in
`StartScene`; its `GoToTarget` body is commented out, and `InputManager` looks for `PlayerTouchWalk` on `Player2`.
`PlayerMovement` still declares unused touch events.

### Cursor and platform toggles

`CursorController` is on the main menu. `Start` sets the arrow texture; `Update` forces `Cursor.visible` true;
`OnMouseEnter` / `OnMouseExit` swap to a pressed texture.

`CursorControl` is on `Player2` in `hub`. Every frame it shows the cursor if any object in its `UIs` list is
`activeSelf`, otherwise it hides the cursor. The list includes `Journal`, and `Journal` is active in the scene
(`JournalToggle` slides it with LeanTween and does not deactivate it). So in `hub` the cursor stays visible for the
whole session.

`disableForAndroid` deactivates its object unless the player is Android. In `hub` it sits on `Press to Continue`.
`disableforWindows` deactivates its object unless `Application.platform == RuntimePlatform.WindowsPlayer`. In `hub`
it sits on `Mouse click image`. The editor reports `WindowsEditor`, so that object turns itself off during an editor
Play Mode session and stays on in a Windows standalone build.

### Movement gates used by this feature

`AllowPlayerMovementGA` and `StopPlayerMovementGA` call `PlayerMovement.ChangeCanMove`. In `hub` the copies on
`Listener` are the ones `invInput` runs. Extra copies also sit on `Player2` and on two `Exit Button` objects.
`PlayerMovement.Update` also sets `canMove` false while any listed canvas is active, and never sets it back to true
except through `ChangeCanMove`.

## GameActions subclasses

| Class | Owner | What `Action()` does | Where it is used (GUID, 2026-12-23) |
|---|---|---|---|
| `AllowPlayerMovementGA` | F01 | `PlayerMovement.ChangeCanMove(true)` | 4 in `hub`: `Listener`, `Player2`, two `Exit Button`s |
| `StopPlayerMovementGA` | F01 | `PlayerMovement.ChangeCanMove(false)` | 2 in `hub`: `Listener`, `Player2` |
| `DisableGameObjectGA` | F01 | Deactivates a referenced object. The field is named `gameObject` and hides `MonoBehaviour.gameObject` | unused |
| `EnableGameObject` | F01 | Activates **this** object | unused |
| `DisableGameAction` | F01 | Deactivates this object | unused |
| `MakeBig` | F01 | Sets local scale to `(2,2,2)` | unused |
| `DoorTeleport` | F02 | Key / roman-lock check, then fade and teleport `Player2` | 4 in `hub` (pathways, ending door, ladder) |
| `LightCandleGA` | F02 | Toggles candle mask, flicker, and effect; `EternalLight` refuses to turn off | `Candle.prefab` (57 instances in `hub`) |
| `OpenNotesGA` | F04 | Shows the note text and sets `Time.timeScale` to 0; second press hides it and restores 1 | 17 in `hub` |
| `OpenBenchGA` | F03 | Toggles the old slot-system workbench | only on unused `Workbench.prefab` |
| `ShowJournal` / `HideJournal` | F03 | Raise `Show` / `Hide` for `JournalToggle` | `ShowJournal` on container and workbench prefabs; `HideJournal` on those prefabs and on `Listener` |
| `FullyOpenJournal` | F03 | Raises `FullShow` with a local X position | `Listener` in `hub` |
| `ShowMend` / `HideMend` | F03 | Raise mend-panel events | `NewWorkBench.prefab` |
| `DrawerAnimationUpGA` / `DrawerAnimationDownGA` | F03 | LeanTween the interact drawer | 1 each in `hub`, on one `Note (1)`; not referenced by that object's trigger lists |
| `ShowInteractionGA` / `HideInteractionGA` | F11 | Raise the interact-prompt events | 19 unpacked in `hub` + `Candle.prefab` |
| `ContainerItems` | F03 | Shows this container's items on the shared UI | 3 unpacked in `hub` + container and workbench prefabs |
| `HideContainerItems` | F03 | Raises `HideItems` | container and workbench prefabs |
| `PuzzleOpenerGA` | F08 | Asks container ID 1 for the needed items, then opens the puzzle or plays a hint | 1 in `hub` (`New PuzzleTable`) |
| `PhotoPuzzleOpenerGA` | F08 | Same idea with a direct container reference | 1 in `hub` (`New Photo Frame`) |
| `Turn1GA` … `Turn4GA` | F08 | Rotate one or more skulls unless stage 3 is done | 1 each in `hub` |
| `UpdatePillarStage` | F08 | Checks the skull combination, advances the pillar, and calls `GameActionTrigger.Execute()` on candles | 1 in `hub`; also listed on each skull trigger |

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F01-01 | P2 | CODE | Every interactive component builds its own copy of the input map from JSON and enables it: 31 scripts, **264 live copies in `hub`** once prefab instances are counted (172 triggers, 53 doors, 16 leftover containers, 23 others). All of them listen to the same keys | BASELINE section 4; GUID count of `hub.unity` plus `Candle.prefab` × 57, `Container.prefab` × 9, `NewWorkBench.prefab` × 2; e.g. `GameActionTrigger.cs:19-20`, `roomCntrl.cs:59-60` |
| F01-02 | P1 | SUSPECT | `GameActionTrigger` reacts to anything that enters it, not just the player. `Player2` has a body collider **and** a child `PlayerTrigger` collider, so one walk-in can subscribe `Execute` twice and one `E` press can run the action list twice. The Watcher has a collider and can do the same. The Blind Creep has no `Collider2D`, so she cannot. For toggling actions such as `OpenNotesGA` a double fire opens and closes in one press | `GameActionTrigger.cs:22-29`; `hub` `Player2` `BoxCollider2D` and child `PlayerTrigger`; Watcher `BoxCollider2D`; Blind Creep components have no collider |
| F01-03 | P1 | CODE | `GameActionTrigger` and `TryingToLeaveEndingRoom` enable their input object and never disable or dispose it. If the object is disabled or destroyed while the player stands in it, the key callback still fires into a dead component | `GameActionTrigger.cs:17-21` (no `OnDisable`); `TryingToLeaveEndingRoom.cs:17-22` |
| F01-04 | P1 | CODE | "Is the player touching something" is one boolean fed by events from every trigger. Leaving one of two overlapping triggers clears it while the player is still inside the other, so `E` opens the journal on top of an interaction. Live `hub` has 172 triggers, and notes and candles stack two triggers on one object | `GameActionTrigger.cs:14-15, 24, 32`; `invInput.cs:37, 85-91, 126-133` |
| F01-05 | P2 | CODE | `E` has three meanings that depend on hidden state: interact, toggle the journal, and (held) shrink the light. See F02-01 | `invInput.cs:86-91`; BASELINE section 5 |
| F01-06 | P2 | CODE | `invInput` unsubscribes in `OnDisable` and disables its input object, but subscribes `Interact` and `PauseMenu` in `Awake`, so disabling and re-enabling `Listener` leaves journal and pause deaf | `invInput.cs:46-53, 64-75` |
| F01-07 | P2 | CODE | The pause menu is only a canvas toggle. Nothing sets `Time.timeScale` or stops the clock, so the game keeps running behind it. The only script that pauses time is `OpenNotesGA` | `invInput.cs:112-122`; `Time.timeScale` appears only in `OpenNotesGA.cs:41, 49` |
| F01-08 | P2 | CODE | Nine calls to the legacy `Input` class remain, working only because the project enables both input systems | BASELINE section 4 |
| F01-09 | P3 | CODE | `Interact`, `Light`, and `PauseMenu` have no gamepad binding; movement does | BASELINE section 5 |
| F01-10 | P3 | CODE | A second, older touch input path (`InputManager`, `InputTouch`, `PlayerTouchWalk`) exists beside `UniversalControls`. `InputManager` is attached in no scene. `InputTouch.cs` is generated from `Assets/Input System/InputTouch.inputactions`, and that asset is not in the project. `PlayerTouchWalk.GoToTarget` is empty. Fate depends on Q-03 and Q-05 | `InputManager.cs:21-23`; `InputTouch.cs:1`; `PlayerTouchWalk.cs:40-48`; GUID search |
| F01-11 | P3 | CODE | `invInput` is the game-wide input listener but is named and filed as inventory code, and is located by `GameObject.Find("Listener")` in three scripts | `roomCntrl.cs:56`, `CandleScript.cs:24`, `workbench_cntrl.cs:28` |
| F01-12 | P2 | CODE | `CursorControl` hides the cursor only when every listed UI object is inactive. `Journal` stays active in `hub` and is only slid off-screen, so the cursor never hides during play | `CursorControl.cs:20-37`; `hub` `Journal` `m_IsActive: 1`; `JournalToggle.cs:22-38` |
| F01-13 | P2 | CODE | `disableforWindows` keeps its object only when `Application.platform` is `WindowsPlayer`. In the editor the platform is `WindowsEditor`, so `Mouse click image` turns itself off in an editor Play Mode session | `disableforWindows.cs:8-11`; `hub` object `Mouse click image` |
| F01-14 | P3 | CODE | `InteractibleTrigger` still runs on `PlayerTrigger` and writes `Tooltip.Message`, but its journal events are commented out of `invInput`. The live "player is in a trigger" flag is `GameActionTrigger`, not this script | `InteractibleTrigger.cs:11-26`; `invInput.cs:54-55, 69-70` |
| F01-15 | P3 | CODE | One `Note (1)` in `hub` has a third `GameActionTrigger` whose action lists are empty. Entering it still raises `TriggerActive`, so `E` will not open the journal there | `hub.unity` object `Note (1)` fileID 724388503, trigger fileID 724388513 |
| F01-16 | P3 | CODE | `PlayerTrigger` carries its own dynamic `Rigidbody2D` in addition to the player's body. That second body is what lets the child collider raise trigger events independently | `hub` `PlayerTrigger` components |
| F01-17 | P2 | SUSPECT | Action coroutines wait with `WaitForSeconds`, which stops while `Time.timeScale` is 0. Opening a note sets time scale to 0. Live delays are 0 today, so a one-action list still finishes, but any later action on the same list, or a journal open while a note is open, would stall until the note restores time | `GameActionTrigger.cs:52-66`; `invInput.cs:93-110`; `OpenNotesGA.cs:41, 49` |
| F01-18 | P3 | CODE | `GameActionTrigger` listens to `Interact.started`; `invInput` and `roomCntrl` listen to `Interact.performed`. A single `E` press notifies both phases, which is why standing in a manual trigger can run the trigger and still be ignored by the journal | `GameActionTrigger.cs:28`; `invInput.cs:51`; `roomCntrl.cs:124` |

F01-02 stays `SUSPECT` until Play Mode confirms that both player colliders actually enter the same trigger. The scene
file shows both colliders exist and the trigger does not filter them.

## Tasks

### T-107 — Make interaction triggers respond only to the player and clean up after themselves
- **Priority:** P1 · **Phase:** 1 · **Findings:** F01-02, F01-03, F01-04, F01-16, F02-02
- **Problem:** Triggers and doors accept any collider and leak key subscriptions, which can double-fire actions,
  open the journal over an interaction, or leave a door unresponsive.
- **Files:** `GameActionTrigger.cs`, `TryingToLeaveEndingRoom.cs`, `roomCntrl.cs` (only `OnTriggerEnter2D`, `OnTriggerExit2D`, `OnDisable`), `invInput.cs` (only the trigger-active tracking).
- **Done when:** Only the player's collider activates a trigger or door; entering twice never subscribes twice; exit by a
  non-player collider changes nothing; disabling or destroying a trigger removes its subscription; the journal does not
  open while the player is inside any trigger.
- **Verify:** First confirm F01-02 in Play Mode. Scene read on 2026-12-23: `Player2` has a body `BoxCollider2D` and a
  child `PlayerTrigger` with its own trigger circle and `Rigidbody2D`; the Watcher has a collider; the Blind Creep has
  none. Record which of those actually fire enter. Then: stand in a door while the Watcher crosses it and press `E`;
  walk into one note and press `E` once, and confirm the note does not open and close in the same press; stand where
  two triggers overlap, step out of one, press `E`.
- **Notes:** Do not change which key does what; that is T-108 and Q-04. Keep the per-component input objects for now; T-301 replaces them.
  A player-only check must decide whether the child `PlayerTrigger` counts as the player. Checking `CompareTag("Player")`
  alone ignores the child, which is untagged. Checking the rigidbody's root or `GetComponentInParent<PlayerMovement>()`
  sees both.

### T-117 — Hide the gameplay cursor unless a real UI is open
- **Priority:** P2 · **Phase:** 1 · **Findings:** F01-12
- **Problem:** `CursorControl` treats `Journal` as open for the whole session because the journal object stays active
  while it is slid off-screen, so the cursor never hides in `hub`.
- **Files:** `CursorControl.cs`. `JournalToggle.cs` only if the journal must report open/closed instead of `activeSelf`.
- **Done when:** In `hub`, with no puzzle, pause menu, note, or journal on screen, the cursor is hidden; opening any of
  those shows it; closing them hides it again.
- **Verify:** Start `hub`, confirm the cursor is hidden while walking; open the journal with `E`, confirm the cursor
  appears; close the journal, confirm it hides; open pause with `Esc` and confirm the cursor appears.
- **Notes:** Do not change which canvases count as UI except to stop using `Journal.activeSelf` as the open test.
  `CursorController` on the main menu is a different script and should keep the menu cursor visible.

### T-118 — Keep Windows-only UI visible in the editor
- **Priority:** P3 · **Phase:** 1 · **Findings:** F01-13
- **Problem:** `disableforWindows` turns `Mouse click image` off in the editor, so an editor Play Mode session does not
  match a Windows build.
- **Files:** `disableforWindows.cs`
- **Done when:** The object stays active in the Windows editor and in a Windows player, and still turns off on Android
  if that platform is ever built.
- **Verify:** Enter Play Mode on `hub` in the editor and confirm `Mouse click image` stays active. No player-facing
  change on a Windows build.
- **Notes:** `disableForAndroid` is the opposite check and is working as written for a Windows editor.

### T-201 — Audit F01
- **Priority:** P1 · **Phase:** 2
- **Problem:** The scripts listed as not yet read have not been examined, and the list of all 28 `GameActions` subclasses and what each does has not been written.
- **Files:** Read-only for project files. Edits this file.
- **Done when:** This file describes every script in scope, the table of all `GameActions` subclasses (owner feature, what it does,
  where it is used) is added, findings are complete, and new tasks are on the board. Set `Audit: DONE` at the top and on the board.

### T-301 — One shared input instance
- **Priority:** P2 · **Phase:** 3 · **Findings:** F01-01, F01-06, F01-08
- **Problem:** 264 independent input objects in `hub` make input order unpredictable, waste memory and load time, and make
  "who handles `E` right now" impossible to reason about.
- **Files:** All 31 scripts that call `new UniversalControls()` (search for the call to list them), plus one new script for the shared access point.
- **Done when:** Exactly one `UniversalControls` instance exists at runtime, every script reaches it through one access point,
  every subscription has a matching unsubscription, and no live legacy `Input.` call remains.
- **Verify:** Search shows one `new UniversalControls()`; smoke test; every puzzle that uses `UI.Select` or `UI.OtherSelect` still responds.
- **Notes:** Touches files in F02, F03, F08, and F09, so it must not run while tasks on those files are in progress. Do it after the phase 1 fixes. Can be done in slices by feature if each slice leaves the game working.
  Count prefab instances: 57 candles carry two `GameActionTrigger`s each. Needs F01 `Audit: DONE` (this audit).

## Work log

### 2026-12-23 01:28 · T-201 · grok-a7k2 · DONE
- **Changed:** F01 now describes every in-scope script, the live trigger counts including prefabs, the 28 `GameActions`
  subclasses, corrected F01-01 and F01-02 evidence, and findings F01-12 through F01-18. `Audit: DONE`.
- **Files:** `docs/plan/features/F01-input-interaction.md`, `docs/plan/BOARD.md`
- **Verified:** Read every script in the scope table and every `GameActions` subclass. Matched GUIDs in `.meta` files
  against `.unity`, `.prefab`, and `.asset` files. Counted unpacked components and prefab instances in `hub.unity`.
  Re-read F01-01 through F01-11 against the source. Did not run Play Mode, so F01-02 and F01-17 stay `SUSPECT`.
  Unity CLI is not installed in this environment (`unity --version` failed).
- **Follow-ups:** T-117, T-118. T-107 verify notes and T-301 live-count notes updated.
