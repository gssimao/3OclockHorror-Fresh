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
| F11-09 | P1 | RUNTIME | `NotifCntrl` starts a new 1.5 s tween on every frame after four seconds until the first one completes, and clears `hasPlayed` every frame, so `"Writing"` is requested again each frame. At a high frame rate this exhausts LeanTween's tween pool: `moveY` returns null, `.setOnComplete` throws, `resetCanvas` never runs, and it throws every frame from then on. Seen during T-136: about 2,000 errors (half LeanTween "run out of available spaces", half `NullReferenceException` at `NotifCntrl.cs:48`) within 30 s of entering `hub` in a windowless editor with an uncapped frame rate. At a capped 60 fps it would start about 90 tweens per notification and may not overflow | `NotifCntrl.cs:36-51`; Unity Console during T-136 (F06 work log, 2026-12-23) |
| F11-10 | P3 | CODE | The ending screen shows "Final Time" twice (F09-07); message text has typos and stray characters (F04-07) | See those findings |
| F11-11 | P2 | SUSPECT | The opening narration after **Start Story** may not fit the screen at aspect ratios other than 16:9: in one capture the first words of each line were cut off at the left edge. Seen once, in an editor with no window whose Game view was 1078 by 823. Not checked at 16:9 or in a build | Play Mode capture during T-004 (F00 work log, 2026-12-22); check in T-401 |

## Tasks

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

_No entries yet._
