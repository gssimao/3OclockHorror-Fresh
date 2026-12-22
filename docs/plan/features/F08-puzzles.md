# F08 — Puzzles

**Audit:** NOT STARTED (2026-12-22). Only `PuzzleOpenerGA` has been read. Everything below the scope table is measured
by script (line counts, instance counts, text searches), not by reading the logic. This is the largest unread area of the game.

## Scope

| Puzzle | Folder (under `Assets/`) | Scripts | Lines | In `hub` |
|---|---|---|---|---|
| Opening puzzles | `Alpha Test/Scripts/Action Scripts/Puzzle calls/` | `PuzzleOpenerGA.cs`, `PhotoPuzzleOpenerGA.cs` | 134 | 1 each |
| | `Alpha Test/Scripts/InGame Actions/` | `PuzzleOpenerScript.cs` | 144 | 1 |
| | `Alpha Test/Scripts/Puzzles and UI/` | `riddleOpener.cs` †, `mover.cs` † | 148 | 0 |
| Coin table | `Alpha Test/Scripts/Coin Puzzle/` | `TableManager.cs` | 1,123 | 1 |
| Pocket watch | `Alpha Test/Scripts/Clock Puzzle/` | `AnswerCheckPocketWatch.cs`, `RotationBigGear.cs`, `RotationMedGear.cs`, `RotationSmallGear.cs` | 553 | 1 each |
| | `Alpha Test/Scripts/Puzzles and UI/` | `WatchCtrl.cs`, `GearRotation.cs` | 122 | 1, 3 |
| Photo wall | `Alpha Test/Scripts/Inv2/ItemS/Photo Puzzle/` | `PhotoController.cs`, `LPhotoCntrl.cs` | 199 | 1, 6 |
| | `Alpha Test/Scripts/Puzzles and UI/` | `PicSlot.cs`, `PhotoPuzzle.cs` †, `photoTracker.cs` † | 137 | 6, 0, 0 |
| Drawing and red book | `Alpha Test/Scripts/Puzzles and UI/` | `drawingPuzzle.cs`, `DrawPoint.cs`, `DrawingHolder.cs`, `RedBookLineCntrl.cs` | 500 | 1, 128, 8, 1 |
| | `Assets/` (loose) | `redbookOpener.cs`, `symbolUpdater.cs`, `libupdaterfin.cs` | 78 | 1, 4, 1 |
| Padlocks | `Alpha Test/Scripts/Puzzles and UI/` | `Padlock.cs`, `LockControl.cs` | 280 | 1, 4 |
| | `Alpha Test/Scripts/` | `LockUnlock.cs` † | 103 | 0 |
| Skull statues | `Alpha Test/Scripts/Action Scripts/Skull Puzlle Game Actions/` | `Turn1GA.cs`, `Turn2GA.cs`, `Turn3GA.cs`, `Turn4GA.cs`, `UpdatePillarStage.cs` | 173 | 1 each |
| | `Alpha Test/Scripts/InGame Actions/` | `SkullEnd.cs` | 24 | 1 |
| | `Assets/` (loose) | `pillarCntrl.cs` | 42 | 1 |
| Scavenger hunt | `Alpha Test/Scripts/Puzzles and UI/` | `HuntCheckSolved.cs` | 254 | 1 |
| Front door (tutorial) | `Assets/` (loose) | `FrontDoorPuzzle.cs` ‡ | 15 | 0 |
| | `Alpha Test/Scripts/InGame Actions/` | `EnterTheHouse.cs` ‡ | 127 | 0 |
| Amulet | `Alpha Test/Scripts/Amulet Puzzle/` | `BackImage.cs` †, `Combination.cs` † | 475 | 0 |

Lines are total lines including blanks. † appears unused (BASELINE section 7). ‡ attached only in `StartScene`, which is disabled in the build.
The Amulet puzzle exists only in a test scene (`Test Scenes/Amulet/Amulet Scene.unity`); see Q-06.

## What is known so far

- A puzzle is a UI panel inside `hub`. A world object with `PuzzleOpenerGA` or `PuzzleOpenerScript` shows the panel; the
  puzzle's own script reads mouse input, checks the answer, and usually grants an item or flips a flag another system reads.
- Other features read puzzle state directly: `clockCntrl` reads `WatchCtrl` for the 1 AM and 2 AM messages (F05-05), and
  the drawing puzzle starts the status effects (F05).

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F08-01 | P1 | CODE | The pocket watch breaks at midnight only if `Update` runs during a two-second window of the game clock. A Blind Creep hit that jumps the clock across it means the watch never breaks (same cause as F05-03) | `WatchCtrl.cs:31` |
| F08-02 | P2 | CODE | `TableManager` is 1,123 lines in one class with 16 log calls, the largest script in the project | `TableManager.cs` |
| F08-03 | P2 | CODE | Three gear scripts share most of their code and differ mainly in which neighbours they turn | `RotationBigGear.cs`, `RotationMedGear.cs`, `RotationSmallGear.cs`; BASELINE section 8 |
| F08-04 | P2 | CODE | The old input API is still used next to the new one: `GearRotation` reads mouse buttons with `Input.GetMouseButtonUp` (3 instances in `hub`) and `RotationBigGear` reads `Input.mousePosition` | `GearRotation.cs:28, 34`; `RotationBigGear.cs:161, 167` |
| F08-05 | P2 | CODE | `HuntCheckSolved` makes 12 scene-wide lookups by name or type, four of them for `"BeartrapPuzzle"` | `HuntCheckSolved.cs` |
| F08-06 | P2 | CODE | The drawing board is 128 `DrawPoint` objects in `hub`. How much work they do has not been measured | `hub.unity` component count |
| F08-07 | P3 | CODE | Nine of the 39 scripts are unused or tutorial-only, and four `Turn` actions are near copies | BASELINE sections 7 and 8 |

## Tasks

### T-208 — Audit F08
- **Priority:** P1 · **Phase:** 2
- **Problem:** Nothing is known about whether each puzzle can be completed, what it grants, or what breaks it.
- **Files:** Read-only for project files. Edits this file.
- **Done when:** For every puzzle in the scope table this file records: how the player opens it, the input it takes, the
  solution and where it is stored, what solving it grants or changes, which other features read its state, and its defects
  with evidence. A table shows the order puzzles must be solved in to reach each ending. New tasks are on the board; `Audit: DONE` is set.
- **Verify:** Another agent can solve each puzzle in Play Mode using only this file.
- **Notes:** This is too large for one session. The first agent should split it: keep T-208 for the opener scripts and the
  dependency table, and add one audit task per puzzle (`T-211` onwards) to the board before starting. Suggested order by
  size and risk: coin table, drawing and red book, pocket watch, padlocks, photo wall, skull statues, scavenger hunt.
  The pocket-watch fix for F08-01 belongs with T-105 if that is still open; otherwise raise a new task.

## Work log

_No entries yet._
