# F09 — Scene flow, pause menu, game over, and endings

**Audit:** PARTIAL (2026-12-22). Read in full: `MainMenu`, `EscCntrl`, `endScreenControl`, `endScreenDisplay`, `EndingFade`.
Not yet read: the eight scripts that run the ending sequences inside `hub`, and `EndScreen`.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/` | `MainMenu.cs`, `endScreenControl.cs`, `EndScreen.cs`, `EndingFade.cs`, `RighEndingNoDiamondSequence.cs`, `TryingToLeaveEndingRoom.cs` |
| `Alpha Test/Scripts/InGame Actions/` | `EscCntrl.cs`, `AltarCntrl.cs` |
| `Assets/` (loose) | `endScreenDisplay.cs`, `FadeController.cs`, `DiamondCntrl.cs`, `CoinEnding.cs`, `rightendingdoor.cs` |

Scenes: `Main_Menu_Alpha_(options)`, `End_Scene_Alpha`, `Ending`. The scene flow diagram is in [BASELINE.md](../BASELINE.md) section 3.

## How it works today

- **Menu to game.** `MainMenu.PlayGame` fades out, loads the scene named in its `mMenuScene` field additively, then unloads the menu.
- **Carrying results between scenes.** `endScreenControl` lives in `hub`, survives scene loads, and carries three values:
  the ending number, the final time, and the game-over message.
- **Game over.** `SanityManager.GameOver` loads `End_Scene_Alpha` (currently broken, F05-01). `endScreenDisplay` there shows
  one of four random messages and the reason stored on `endScreenControl`.
- **Endings.** Scripts in the ending room of `hub` (`AltarCntrl`, `DiamondCntrl`, `CoinEnding`, `rightendingdoor`, and two more)
  decide which ending applies and call `endScreenControl.TriggerEnding(1, 2, or 3)`, which loads `Ending`. `EndingFade`
  there plays one of three image sequences: 1 "The Night Robber", 2 "The Night Dweller", 3 "The Night Cleanser".
  Any other number falls through to the game-over scene.
- **Pause menu.** `EscCntrl` offers restart and main menu. Once an ending has been triggered both buttons refuse and play a red-text message instead.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F09-01 | P1 | SUSPECT | Returning to the main menu waits while the load is unfinished **and** the fade is unfinished, so it stops waiting as soon as either one completes. The current scene can be unloaded before the menu has loaded, or before the screen is black. The condition was probably meant to be "or" | `EscCntrl.cs:63` |
| F09-02 | P1 | CODE | Restart reloads `hub` in place. Objects kept across loads (`AudioManager`, `endScreenControl`, `volumeHolder`) and all static fields keep their old values, and `Item` assets keep whatever was written to them during the run (F03). A restarted game does not start from a clean state | `EscCntrl.cs:18-27`; README section 5 rule 7 |
| F09-03 | P2 | CODE | `endScreenControl` sets up its singleton in `Start`, not `Awake`, so anything reading `instance` in its own `Awake` or `Start` may get null. It calls `DontDestroyOnLoad(this)` even on the duplicate it has just destroyed, and finds the player by the name `"Player2"` | `endScreenControl.cs:14-27, 30-35` |
| F09-04 | P2 | CODE | The `Ending` scene cannot be opened on its own: `EndingFade.Awake` requires objects named `"EndScreenController"` and `"AudioManager"` to exist and throws without them. `endScreenDisplay` in the game-over scene has the same dependency | `EndingFade.cs:32, 38`; `endScreenDisplay.cs:44-45` |
| F09-05 | P2 | CODE | `MainMenu.Awake` uses the `AudioManager` without a null check, then `Update` re-searches for it every frame while it is missing. Which object's `Awake` runs first decides whether the menu throws | `MainMenu.cs:25-30, 37-42` |
| F09-06 | P2 | CODE | Three different ways of changing scene are in use (additive load then unload, direct `LoadScene`, reload of the active scene), and scene names are typed as strings in five places | `MainMenu.cs:73-80`; `EscCntrl.cs:21, 61-66`; `endScreenControl.cs:36`; `EndingFade.cs:64`; `SanityManager.cs:205-218` |
| F09-07 | P3 | CODE | The ending screen prints "Final Time" twice: once in the title text and again in the formatted time | `EndingFade.cs:96, 126, 156, 181` |
| F09-08 | P3 | CODE | The game-over reason is chosen by comparing the message text with the literal `"You ran out of time."`; both branches then do the same assignment | `endScreenDisplay.cs:45-54` |
| F09-09 | P3 | CODE | `EscCntrl.MainMenu` looks up the `AudioManager` again on each call, stops all sound twice, and leaves a debug log | `EscCntrl.cs:29-45` |

## Tasks

### T-110 — Make scene transitions safe
- **Priority:** P1 · **Phase:** 1 · **Findings:** F09-01, F09-02, F09-03
- **Problem:** Leaving or restarting a run can unload the wrong thing at the wrong time and carries state into the next run.
- **Files:** `EscCntrl.cs`, `endScreenControl.cs`. Read `SanityManager.cs:200-222` but leave it to T-103.
- **Done when:** Main menu from the pause menu always fades fully and ends with only the menu scene loaded; restart gives a
  run whose clock, sanity, inventory, and ending state match a fresh start from the menu; `endScreenControl` is ready before any other script's `Start`.
- **Verify:** Confirm F09-01 first and record what is seen. Then: play 60 seconds, take an item, restart, and compare clock,
  sanity, and containers with a fresh launch. Repeat through the main menu. Check the Hierarchy for duplicate persistent objects.
- **Notes:** Resetting `Item` assets is T-309; if restart cannot be made clean without it, finish the rest, list what still leaks, and set `VERIFY`.
  The three scene-loading styles (F09-06) are left for a later task raised by the audit.

### T-209 — Audit F09
- **Priority:** P1 · **Phase:** 2
- **Files:** Read-only for project files. Edits this file.
- **Done when:** The eight unread scripts are described; for each of the three endings this file lists the exact conditions
  that lead to it and the sequence of events in `hub`; the pause menu's effect on game time is stated (see F11); new tasks are on the board; `Audit: DONE` is set.

## Work log

_No entries yet._
