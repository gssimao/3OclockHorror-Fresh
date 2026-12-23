# F11 — UI and UX

**Audit:** NOT STARTED (2026-12-22). This is the phase 4 feature. The scripts in scope are small and mostly unread; the
findings below are observations collected while reading other features. The real UI and UX plan is the output of T-401.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/InGame Actions/` | `journalCntrl.cs`, `page.cs`, `Tooltip.cs`, `NotifCntrl.cs`, `TaskListTracker.cs` |
| `Alpha Test/Scripts/Action Scripts/UI Animations/` | `JournalToggle.cs`, `FullyOpenJournal.cs`, `HideJournal.cs`, `ShowJournal.cs`, `InteractiveToggle.cs`, `ShowInteractionGA.cs`, `HideInteractionGA.cs` |
| `Alpha Test/Scripts/` | `OptionsMenu.cs`, `Blink.cs`, `SwitchPage.cs` †, `JournalFunction.cs` † |
| `Alpha Test/Scripts/Game Managers/` | `ScreenMode.cs` |

† appears unused (BASELINE section 7).

UI that belongs to another feature stays there: inventory and crafting panels (F03), the typewriter text box and notes (F04),
the clock and sanity displays (F05), puzzle panels (F08), menus and ending screens as scene flow (F09), the volume slider (F10).
This feature owns the journal, the task list, interaction prompts, notifications, the options panel, and the overall look, feel, and usability of all of it.

## What the UI is built from

| Scene | Canvases | Legacy `Text` | TextMeshPro texts | Buttons |
|---|---|---|---|---|
| `hub` | 25 | 97 | 0 | 56 |
| `Main_Menu_Alpha_(options)` | 3 | 11 | 0 | 8 |
| `End_Scene_Alpha` | 3 | 3 | 2 | 3 |
| `Ending` | 2 | 6 | 0 | 4 |

Counted from the scene files. All but two texts use the legacy `UnityEngine.UI.Text` component.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F11-01 | P1 | CODE | The pause menu does not pause. The only code that stops game time is reading a note. While the pause menu, the journal, the inventory, or a puzzle is open, the clock runs and the enemies move | `Time.timeScale` is written only in `OpenNotesGA.cs:41, 49` |
| F11-02 | P1 | CODE | One key does two jobs: `E` is Interact, and holding `E` is Light. See F01 and F02 for the defects this causes. The owner has decided the light gets its own key (Q-04, T-108) | BASELINE section 5 |
| F11-03 | P2 | CODE | No controller support beyond walking: Interact, Light, Pause, and all UI actions have no gamepad binding. Touch actions exist in the input map; whether the game is playable by touch has not been checked (Q-05) | `UniversalControls.inputactions`: 4 gamepad bindings, all on `MovePlayer` |
| F11-04 | P2 | CODE | Options are not remembered. Resolution, fullscreen, quality, and volume reset every launch, and the options script forces quality level 0 and hides the snow each time it starts | `OptionsMenu.cs:11-31`; no `PlayerPrefs` outside `SetVolume.cs` |
| F11-05 | P2 | SUSPECT | The resolution list is every mode the display reports, so the same size can appear once per refresh rate | `OptionsMenu.cs:13-28` |
| F11-06 | P2 | CODE | Player-facing text is hard-coded in scripts in places (door hints, the notification title, ending titles), which blocks consistent wording and any translation | `roomCntrl.cs:215`; `NotifCntrl.cs:19`; `EndingFade.cs:96, 126, 156` |
| F11-07 | P3 | CODE | Legacy `Text` is used for nearly all UI. It scales less cleanly than TextMeshPro, which is already installed | Table above |
| F11-08 | P3 | CODE | `Tooltip` recomputes distance and rewrites its text every frame, and its prompt text is one static string shared by everything | `Tooltip.cs:15, 24-41` |
| F11-09 | P1 | RUNTIME | `NotifCntrl` starts a new 1.5 s tween on every frame after four seconds until the first one completes, and clears `hasPlayed` every frame, so `"Writing"` is requested again each frame. At a high frame rate this exhausts LeanTween's tween pool: `moveY` returns null, `.setOnComplete` throws, `resetCanvas` never runs, and it throws every frame from then on. Seen during T-136: about 2,000 errors (half LeanTween "run out of available spaces", half `NullReferenceException` at `NotifCntrl.cs:48`) within 30 s of entering `hub` in a windowless editor with an uncapped frame rate. At a capped 60 fps it would start about 90 tweens per notification and may not overflow Fixed by T-167 | `NotifCntrl.cs:36-51` (before T-167); Unity Console during T-136 (F06 work log, 2026-12-23) |
| F11-10 | P3 | CODE | The ending screen shows "Final Time" twice (F09-07); message text has typos and stray characters (F04-07) | See those findings |
| F11-11 | P2 | SUSPECT | The opening narration after **Start Story** may not fit the screen at aspect ratios other than 16:9: in one capture the first words of each line were cut off at the left edge. Seen once, in an editor with no window whose Game view was 1078 by 823. Not checked at 16:9 or in a build | Play Mode capture during T-004 (F00 work log, 2026-12-22); check in T-401 |
| F11-12 | P3 | CODE | A journal entry that arrives while the notification is already on screen gets no showing of its own: `SetActive(true)` on an active canvas does nothing and the timer is not restarted, so the new text can vanish within moments and is then reset to the default. Seen during T-167: a message sent while the opening alert was sliding out disappeared with it | `TaskListTracker.cs:61-65, 87-97`; `NotifCntrl.cs` `OnEnable`, `resetCanvas` |

## Tasks

### T-170 — Show a journal entry that arrives while the notification is up
- **Priority:** P3 · **Phase:** 4 · **Findings:** F11-12
- **Problem:** A second entry can be on screen for a moment or not at all.
- **Files:** `NotifCntrl.cs`, `TaskListTracker.cs`.
- **Done when:** An entry sent while the notification is visible or sliding out is shown for the full four seconds.
- **Verify:** In Play Mode, call `TaskListTracker.DisplayMessage` twice, two and five seconds apart.
- **Notes:** How two entries should queue or replace each other is visible to the player: settle it with T-401 or the owner.

### T-167 — Slide the journal notification out once
- **Priority:** P1 · **Phase:** 1 · **Findings:** F11-09
- **Problem:** The "New Journal Entry!" notification starts a new slide-out tween every frame after four seconds. On a fast machine that floods the Console with errors, and the notification never resets.
- **Files:** `NotifCntrl.cs`.
- **Done when:** Each time the notification is shown, it slides in, stays four seconds, slides out with exactly one tween, resets, and plays `"Writing"` once. Entering `hub` produces no LeanTween or `NotifCntrl` error at an uncapped frame rate.
- **Verify:** Play `hub` in a windowless editor through the Unity CLI (uncapped frame rate) for 60 seconds; `unity command console get --level error` shows no `NotifCntrl` or LeanTween entry. Trigger a second journal entry and check that it shows and hides again.
- **Notes:** Keep the 4 s hold and the 1.5 s slide. A one-shot flag set when the slide-out starts, cleared in `resetCanvas` or `OnEnable`, is enough. Not a scene change.

### T-401 — UI and UX audit and plan
- **Priority:** P1 · **Phase:** 4
- **Problem:** There is no inventory of the game's screens and no agreed target for how they should look and behave.
- **Files:** Read-only for project files. Edits this file.
- **Done when:** This file contains (1) a screen-by-screen inventory of every canvas in the four build scenes with a
  screenshot or description, what opens it, and what closes it; (2) the player's first ten minutes written as a sequence,
  marking every point where the game fails to say what to do or what just happened; (3) findings for readability, feedback,
  consistency, navigation, and input, each with evidence; (4) a proposed set of phase 4 tasks on the board, ordered, each small enough for one agent.
- **Verify:** The owner reads the proposed tasks and confirms or reorders them before any is started.
- **Notes:** Needs the game to be playable end to end, so it follows phases 1 and 2. Needs an answer to Q-05.
  Screenshots need someone who can run the editor; without that, write descriptions from the scene files and set `VERIFY`.
  Decisions about look and feel are the owner's: propose, do not decide.

Message text cleanup (T-402) is specified in [F04](F04-messages-narrative.md).

## Work log

### 2026-12-23 09:40 · T-167 · opus-r7m2 · DONE
- **Changed:** The journal notification now starts exactly one slide-out per showing, so it can no longer flood LeanTween and throw, at any frame rate. `"Writing"` is requested once per showing (`hasPlayed` is cleared when the cycle ends, not every frame after four seconds). A slide-out interrupted by the canvas being hidden is cancelled on the next showing. The 4 s hold and 1.5 s slide are unchanged.
- **Files:** `3OclockHorror/Assets/Alpha Test/Scripts/InGame Actions/NotifCntrl.cs`
- **Verified:** `unity recompile` exit 0 (the build then included another agent's uncommitted Blind Creep edits). Play Mode in `hub`, windowless editor at about 288 fps, assembly reloads locked: ran 63 s and triggered `TaskListTracker.DisplayMessage` twice with `script eval`. The second showing slid in to y=50, held, slid out, deactivated the canvas, and reset the text, about 5.5 s in all. The full Editor log from the start of that run had one exception, the known `AstarUpdateChecker` one; no `NotifCntrl` frame and no LeanTween overflow. **Not verified:** that the sound is audible once (no audio check), a journal entry made by real play, or a windowed build.
- **Two traps for anyone testing in Play Mode:** (1) `unity command console get` returns only the newest 100 entries, so a flood hides everything else; search `%LOCALAPPDATA%\Unity\Editor\Editor.log` instead. (2) While agents share this folder, a saved script can make the editor reload assemblies mid-run, which nulls private fields and produces false `NullReferenceException`s (seen in `PlayerMovement`, `Writer`, `CallHouseText`). Run `UnityEditor.EditorApplication.LockReloadAssemblies()` through `script eval` for the duration, then `UnlockReloadAssemblies()`.
- **Follow-ups:** T-170 (entry arriving while the notification is up).
