# F01 — Input and interaction framework

**Audit:** PARTIAL (2026-12-22). Read in full: `GameActionTrigger`, `GameActions`, `invInput`, `InputManager`, the action map.
Not yet read: `PlayerTouchWalk`, `InputTouch`, the cursor scripts, the platform scripts, `Scripts/Test/*`, the four small actions.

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

† appears unused (BASELINE section 7). ‡ attached only in `StartScene`, which is disabled in the build.

## How it works today

- **Input.** `UniversalControls` is the C# class Unity generates from the action map. There is no shared instance:
  31 scripts each call `new UniversalControls()` in `Awake` and enable it. Bindings are in BASELINE section 5.
- **Game actions.** `GameActions` is a base class with a `delay` and a virtual `Action()`. Twenty-eight scripts derive from it
  (open a puzzle, teleport through a door, show a UI element, and so on). They are small components placed on scene objects.
- **Triggers.** `GameActionTrigger` (50 in `hub`) holds two lists of actions. On `OnTriggerEnter2D` it either runs the first
  list at once (`bAutoTrigger`) or subscribes the list to the `Interact` key; on exit it unsubscribes and runs the exit list.
  Actions run one after another in a coroutine, each after its own delay.
- **The listener.** `invInput` sits on an object named `Listener`, which other scripts find by name. It owns two global
  reactions: `Esc` toggles the pause canvas, and `E` opens or closes the journal when the player is not inside any
  `GameActionTrigger`. It learns that from two static events, `GameActionTrigger.TriggerActive` and `TriggerInactive`.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F01-01 | P2 | CODE | Every interactive component builds its own copy of the input map from JSON and enables it: 31 scripts, roughly 140 live copies in `hub`. All of them listen to the same keys | BASELINE section 4; e.g. `GameActionTrigger.cs:19-20`, `roomCntrl.cs:59-60`, `CandleScript.cs:25-26` |
| F01-02 | P1 | SUSPECT | `GameActionTrigger` reacts to anything that enters it, not just the player. An enemy or a second collider can run auto-trigger actions, and each extra entry subscribes `Execute` again, so one key press runs the action list twice. For toggling actions such as `OpenBenchGA` that means open then close | `GameActionTrigger.cs:22-29`, no tag or layer check |
| F01-03 | P1 | CODE | `GameActionTrigger` and `TryingToLeaveEndingRoom` enable their input object and never disable or dispose it. If the object is disabled or destroyed while the player stands in it, the key callback still fires into a dead component | `GameActionTrigger.cs:17-21` (no `OnDisable`); BASELINE section 4 |
| F01-04 | P1 | CODE | "Is the player touching something" is one boolean fed by events from all 50 triggers. Leaving one of two overlapping triggers clears it while the player is still inside the other, so `E` opens the journal on top of an interaction | `GameActionTrigger.cs:14-15, 24, 32`; `invInput.cs:37, 85-91, 126-133` |
| F01-05 | P2 | CODE | `E` has three meanings that depend on hidden state: interact, toggle the journal, and (held) shrink the light. See F02-01 | `invInput.cs:86-91`; BASELINE section 5 |
| F01-06 | P2 | CODE | `invInput` unsubscribes in `OnDisable` but subscribes in `Awake`, so disabling and re-enabling the object leaves it deaf | `invInput.cs:46-53, 64-75` |
| F01-07 | P2 | CODE | The pause menu is only a canvas toggle. Nothing sets `Time.timeScale` or stops the clock, so the game keeps running behind it. The only script that pauses time is `OpenNotesGA` | `invInput.cs:112-122`; `Time.timeScale` appears only in `OpenNotesGA.cs:41, 49` |
| F01-08 | P2 | CODE | Nine calls to the legacy `Input` class remain, working only because the project enables both input systems | BASELINE section 4 |
| F01-09 | P3 | CODE | `Interact`, `Light`, and `PauseMenu` have no gamepad binding; movement does | BASELINE section 5 |
| F01-10 | P3 | CODE | A second, older touch input path (`InputManager`, `InputTouch`, `PlayerTouchWalk`) exists beside `UniversalControls`. Its fate depends on Q-05 | `InputManager.cs:21-23` |
| F01-11 | P3 | CODE | `invInput` is the game-wide input listener but is named and filed as inventory code, and is located by `GameObject.Find("Listener")` in three scripts | `roomCntrl.cs:56`, `CandleScript.cs:24` |

## Tasks

### T-107 — Make interaction triggers respond only to the player and clean up after themselves
- **Priority:** P1 · **Phase:** 1 · **Findings:** F01-02, F01-03, F01-04, F02-02
- **Problem:** Triggers and doors accept any collider and leak key subscriptions, which can double-fire actions,
  open the journal over an interaction, or leave a door unresponsive.
- **Files:** `GameActionTrigger.cs`, `TryingToLeaveEndingRoom.cs`, `roomCntrl.cs` (only `OnTriggerEnter2D`, `OnTriggerExit2D`, `OnDisable`), `invInput.cs` (only the trigger-active tracking).
- **Done when:** Only the player's collider activates a trigger or door; entering twice never subscribes twice; exit by a
  non-player collider changes nothing; disabling or destroying a trigger removes its subscription; the journal does not
  open while the player is inside any trigger.
- **Verify:** First confirm F01-02 in Play Mode (does the player object have more than one collider? does the Blind Creep
  walk through triggers?) and record the answer. Then: stand in a door while the Blind Creep crosses it and press `E`;
  stand where two triggers overlap, step out of one, press `E`.
- **Notes:** Do not change which key does what; that is T-108 and Q-04. Keep the per-component input objects for now; T-301 replaces them.

### T-201 — Audit F01
- **Priority:** P1 · **Phase:** 2
- **Problem:** The scripts listed as not yet read have not been examined, and the list of all 28 `GameActions` subclasses and what each does has not been written.
- **Files:** Read-only for project files. Edits this file.
- **Done when:** This file describes every script in scope, the table of all `GameActions` subclasses (owner feature, what it does,
  where it is used) is added, findings are complete, and new tasks are on the board. Set `Audit: DONE` at the top and on the board.

### T-301 — One shared input instance
- **Priority:** P2 · **Phase:** 3 · **Findings:** F01-01, F01-06, F01-08
- **Problem:** Roughly 140 independent input objects make input order unpredictable, waste memory and load time, and make
  "who handles `E` right now" impossible to reason about.
- **Files:** All 31 scripts that call `new UniversalControls()` (search for the call to list them), plus one new script for the shared access point.
- **Done when:** Exactly one `UniversalControls` instance exists at runtime, every script reaches it through one access point,
  every subscription has a matching unsubscription, and no live legacy `Input.` call remains.
- **Verify:** Search shows one `new UniversalControls()`; smoke test; every puzzle that uses `UI.Select` or `UI.OtherSelect` still responds.
- **Notes:** Touches files in F02, F03, F08, and F09, so it must not run while tasks on those files are in progress. Do it after the phase 1 fixes. Can be done in slices by feature if each slice leaves the game working.

## Work log

_No entries yet._
