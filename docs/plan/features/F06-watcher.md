# F06 — The Watcher

**Audit:** PARTIAL (2026-12-22). Read in full: `WatcherAI`. Not yet read: `JumpscareCtrl`, `WatcherHallway`, `WatcherHeadAnimation`.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/` | `WatcherAI.cs`, `WatcherHeadAnimation.cs` † |
| `Alpha Test/Scripts/InGame Actions/` | `WatcherHallway.cs` †, `JumpscareCtrl.cs` |

† appears unused (BASELINE section 7). The hallway script is never attached to anything; the hallway behaviour that runs is inside `WatcherAI` and `roomCntrl`.

## How it works today

The Watcher is one object in `hub` that teleports rather than walks. `clockCntrl` enables it once the clock passes 240 seconds.

- **Room mode.** On a cooldown it jumps to a random room on the player's floor. After three jumps that miss the player it
  jumps into the player's room. It does not jump away from a room that still has lit candles: it blows them out first
  (all of them while the player is elsewhere, one per cooldown while the player's inventory is open). While the player is
  within 0.4 units it drains 2 sanity per second and plays up to three red-text messages, 30 seconds apart. Three distance bands
  (1.25, 0.6, 0.4) drive the far, close, and scream sounds.
- **Hallway mode.** A door flagged `WatchHallwayTrigger` switches the Watcher into following the spawn point nearest the
  player in one hallway, and turns the player's light off. Touching it plays a jump-scare video, moves the player back,
  and removes 18.19 sanity.
- **Abandonment.** When the `abandonment` flag is set by a status effect (F05), half of its jumps move a decoy mask instead of the Watcher.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F06-01 | P1 | SUSPECT | The Watcher's idea of the player's room is stale. `playerRoom` is read in `Start` and again only when the Watcher itself changes room, but `CheckRoom()` compares against it every frame. Between jumps it can keep draining sanity after the player has left, or ignore a player who has entered | `WatcherAI.cs:91, 393-407, 411` |
| F06-02 | P2 | CODE | `FindPlayerRoom()` returns the last room that is **not** the player's, and its result is never used. The three branches of `MoveWatcher` for 0, 1, and 2 missed rooms are the same code pasted three times | `WatcherAI.cs:271-318, 378-391` |
| F06-03 | P2 | CODE | Work repeated every frame: `UpdateFace()` sets an animator trigger, `CheckCandles()` rebuilds a list, in hallway mode `MoveWatcherHW()` teleports and logs, and with the player elsewhere `BlowOutCandle()` runs each frame with no cooldown, so a room's candles go out within a few frames and the blow-out sound is requested each time | `WatcherAI.cs:98-136, 354-376, 439-456, 478-486` |
| F06-04 | P2 | CODE | The "is this sound playing" flags flip on alternate frames (`else isScreamPlaying = false`), so `Play` is requested again and again. It sounds right only because `AudioManager.Play` ignores a sound that is already playing | `WatcherAI.cs:152-242`; `AudioManager.cs:60` |
| F06-05 | P2 | CODE | `BlowOutCandle` checks one list for null and indexes another. It is safe only because every caller checks `candlesOut` first | `WatcherAI.cs:340-352` |
| F06-06 | P3 | CODE | 612 lines in one class mixing movement, audio, messages, candles, the hallway sequence, and the jump-scare; unused `using System.CodeDom.Compiler` and `System.Security` | `WatcherAI.cs:1-6` |

## Tasks

### T-111 — Watcher correctness
- **Priority:** P1 · **Phase:** 1 · **Findings:** F06-01, F06-02, F06-05
- **Files:** `WatcherAI.cs`.
- **Done when:** The Watcher always knows the player's current room; leaving its room stops the sanity drain and the
  proximity sounds at once; the unused room-index code is gone; candle code cannot index an empty list.
- **Verify:** Confirm F06-01 first: stand next to the Watcher, leave through a door, and watch `sanityValue` in the Inspector for five seconds. Record the result before changing code.
- **Notes:** Do not change cooldowns, distances, or sanity amounts. The per-frame work (F06-03, F06-04) is left for the audit to size.

### T-206 — Audit F06
- **Priority:** P1 · **Phase:** 2
- **Files:** Read-only for project files. Edits this file.
- **Done when:** The three unread scripts are described; the hallway sequence is documented step by step across `WatcherAI`,
  `roomCntrl`, and `clockCntrl`; the Inspector values that define difficulty (cooldown, spawn lists per floor) are recorded; new tasks are on the board; `Audit: DONE` is set.

## Work log

_No entries yet._
