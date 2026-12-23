# F08 — Puzzles

**Audit:** PARTIAL (2026-12-23, T-208, grok-c584). Opener scripts and the first-pass dependency table are done.
Each puzzle's own logic is still unread in full; those audits are T-211 to T-218. Play Mode was not run.

## Scope

| Puzzle | Folder (under `Assets/`) | Scripts | Lines | In `hub` |
|---|---|---|---|---|
| Opening puzzles | `Alpha Test/Scripts/Action Scripts/Puzzle calls/` | `PuzzleOpenerGA.cs`, `PhotoPuzzleOpenerGA.cs` | 134 | 1 each |
| | `Alpha Test/Scripts/InGame Actions/` | `PuzzleOpenerScript.cs` | 144 | 1, on inactive `Photo Frame` |
| | `Alpha Test/Scripts/Puzzles and UI/` | `riddleOpener.cs` †, `mover.cs` † | 148 | 0 |
| | `Assets/` (loose) | `redbookOpener.cs` | 43 | 1 |
| Coin table | `Alpha Test/Scripts/Coin Puzzle/` | `TableManager.cs` | 1,123 | 1 |
| Pocket watch | `Alpha Test/Scripts/Clock Puzzle/` | `AnswerCheckPocketWatch.cs`, `RotationBigGear.cs`, `RotationMedGear.cs`, `RotationSmallGear.cs` | 553 | 1 each |
| | `Alpha Test/Scripts/Puzzles and UI/` | `WatchCtrl.cs`, `GearRotation.cs` | 122 | 1, 3 |
| Photo wall | `Alpha Test/Scripts/Inv2/ItemS/Photo Puzzle/` | `PhotoController.cs`, `LPhotoCntrl.cs` | 199 | 1, 6 |
| | `Alpha Test/Scripts/Puzzles and UI/` | `PicSlot.cs`, `PhotoPuzzle.cs` †, `photoTracker.cs` † | 137 | 6, 0, 0 |
| Drawing and red book | `Alpha Test/Scripts/Puzzles and UI/` | `drawingPuzzle.cs`, `DrawPoint.cs`, `DrawingHolder.cs`, `RedBookLineCntrl.cs` | 500 | 1, 128, 8, 1 |
| | `Assets/` (loose) | `symbolUpdater.cs`, `libupdaterfin.cs` | 35 | 4, 1 |
| Padlocks | `Alpha Test/Scripts/Puzzles and UI/` | `Padlock.cs`, `LockControl.cs` | 280 | 1, 4 |
| | `Alpha Test/Scripts/` | `LockUnlock.cs` † | 103 | 0 |
| Skull statues | `Alpha Test/Scripts/Action Scripts/Skull Puzlle Game Actions/` | `Turn1GA.cs`, `Turn2GA.cs`, `Turn3GA.cs`, `Turn4GA.cs`, `UpdatePillarStage.cs` | 173 | 1 each |
| | `Alpha Test/Scripts/InGame Actions/` | `SkullEnd.cs` | 24 | 1 |
| | `Assets/` (loose) | `pillarCntrl.cs` | 42 | 1 |
| Scavenger hunt | `Alpha Test/Scripts/Puzzles and UI/` | `HuntCheckSolved.cs` | 254 | 1 |
| Front door (tutorial) | `Assets/` (loose) | `FrontDoorPuzzle.cs` ‡ | 15 | 0 |
| | `Alpha Test/Scripts/InGame Actions/` | `EnterTheHouse.cs` ‡ | 127 | 0 |
| Amulet | `Alpha Test/Scripts/Amulet Puzzle/` | `BackImage.cs` †, `Combination.cs` † | 475 | 0 |

Lines are total lines including blanks. † appears unused (BASELINE section 7; GUID search on 2026-12-23 found no
attachment for `riddleOpener`, `mover`, `PhotoPuzzle`, `photoTracker`, or `LockUnlock`). ‡ attached only in
`StartScene`, which is disabled in the build. The Amulet puzzle exists only in
`Test Scenes/Amulet/Amulet Scene.unity`; see Q-06.

Callers that live in other features, read for T-208 and not owned here: `GameActionTrigger.cs` and `invInput.cs`
(F01), `ContainerItems.cs` (F03), `sendMessage.cs` (F04), `clockCntrl.cs` (F05), `DoorTeleport.cs` and
`PlayerMovement.cs` (F02), `AltarCntrl.cs` and `DiamondCntrl.cs` (F09).

GUID search on 2026-12-23: `PuzzleOpenerGA`, `PhotoPuzzleOpenerGA`, `PuzzleOpenerScript`, `redbookOpener`,
`TableManager`, `WatchCtrl`, `Padlock`, `PhotoController`, `HuntCheckSolved`, `drawingPuzzle`, and
`UpdatePillarStage` each once in `hub`. `PuzzleOpenerScript` sits on inactive `Photo Frame`. `PhotoController` and
`HuntCheckSolved` also appear in `StartScene`. `TableManager`, `drawingPuzzle`, and `Padlock` also appear in unused
test scenes.

## How it works today

A puzzle is a UI panel inside `hub`. A world object shows the panel. The puzzle's own script then reads mouse
input, checks the answer, and usually grants an item or flips a flag another system reads. T-208 covers how each
panel is opened and how those flags connect. The solve logic of each puzzle is left to T-211 onwards.

`PlayerMovement.Canvases` on `Player2` lists Inventory Canvas, BCKnockout, `RedBook`, `Lock`, `CoinPuzzle`, and
`PhotoPuzzle` (`hub.unity` around line 112357). While any of those is active, `PlayerMovement.Update` sets
`canMove` false (`PlayerMovement.cs:68-77`). Close buttons and `AllowPlayerMovementGA` are what set it true again
(F02).

### Live openers in `hub`

| World object | Room | Script | Opens | Gate |
|---|---|---|---|---|
| `New PuzzleTable` | WestHallway | `PuzzleOpenerGA` | `CoinPuzzle` (starts inactive) | Journal `ContainerItems` ID 1 must hold Coin1–Coin4; those four items are then removed |
| `New Photo Frame` | LivingRoom | `PhotoPuzzleOpenerGA` | `PhotoPuzzle` (starts inactive) | Journal must hold Photo 2–5; those four items are then removed |
| `RedBook` | (world object, tag `Interactible`) | `redbookOpener` | `RedBook` canvas (starts inactive) | Distance `< 0.25` and `E`; no item check |
| `Door(HubToWestHall)` | hub to WestHallway | `DoorTeleport` with `RomanNumeralLocker` 1 | `Lock` canvas (starts inactive) | Padlock not yet solved (T-214) |
| `Clock` | UI root | `WatchCtrl` | child of `Clock` after midnight | `Clock.Clock >= 1680` and watch not solved (T-213) |
| Beartraps | various | `ActivateBeartrap` → `HuntCheckSolved.Activate` | `BeartrapPuzzle` | Traps enabled by `clockCntrl` (F07, T-217) |
| Skull statues | statue room | `Turn1GA`–`Turn4GA` | world statues, not a gated panel | T-216 |

`New PuzzleTable` and `New Photo Frame` each have two `GameActionTrigger`s. The auto one (`bAutoTrigger` 1) runs
`ShowInteractionGA` on enter and `HideInteractionGA` on exit. The press one (`bAutoTrigger` 0) runs the opener on
`E` (`GameActionTrigger.cs:22-38`). `New PuzzleTable` uses a `BoxCollider2D` trigger. `New Photo Frame` uses a
`PolygonCollider2D`.

`Photo Frame` (no "New") is inactive and still holds `PuzzleOpenerScript` with `PhotoPuzzle` 1, `coinPuzzle` 0,
empty `coins`, unassigned coin messages, and `plyInv` pointing at the empty slot inventory. It does not run.

### `PuzzleOpenerGA` (coin table)

`Action` starts coroutine `RecieveContainer` (`PuzzleOpenerGA.cs:27-30`). If `SolvedPuzzle` is already true, it
only shows the panel (`:42-45`). Otherwise it raises `ContainerRequest(1)` (`:48`). Every `ContainerItems` whose
`ID` is 1 answers by raising `ReceiveContainer` (`ContainerItems.cs:36-39`). The journal object
`Player2/Journal/Task_Inv` is that ID 1 container (`hub` fileID `625909797`).

The coroutine waits one frame at a time until `bRecieved` is true (`PuzzleOpenerGA.cs:50-51`). `bRecieved` is
never set back to false. If `containerItems` is null it logs `"No container received."` and stops (`:53-56`).
`ContainsItem(NecesseryItems)` then decides (`ContainerItems.cs:65-92`). On success it sets `SolvedPuzzle`,
removes the four coins, and shows `CoinPuzzle` (`PuzzleOpenerGA.cs:58-62`). On failure it calls
`SendMessageList[messageCounter].TriggerMessage()` and advances the counter until the last hint, which then
replays (`:64-71`).

`hub` wiring on `New PuzzleTable`: `Puzzle` = `CoinPuzzle`; `NecesseryItems` = Coin1, Coin2, Coin3, Coin4;
`SolvedPuzzle` 0; `containerItems` already points at the journal, but the script still waits for the request.
Hints: `coinPuzzle into` (two lines, `playOnlyOnce` 1) then the reminder `"The box required 4 unique coins."`
(`playOnlyOnce` 1). Both hints call `TriggerMessage`, which ignores `playOnlyOnce` (F04-01, T-112).

The opener never hides `CoinPuzzle`. Closing is the coin panel's job (T-211). After the first successful open,
later `E` presses skip the item check because `SolvedPuzzle` stays true (`:42-45`).

### `PhotoPuzzleOpenerGA` (photo wall)

Same hint and consume pattern, without the container request. `Action` reads the serialized `containerItems`
directly (`PhotoPuzzleOpenerGA.cs:18-42`). `hub` wires that field to the same journal ID 1. `NecesseryItems` are
Photo 2, Photo 3, Photo 4, and Photo 5. Photo 1 is already on the wall; Photo 5 sits on the F1 hub workbench
(F03). Hints: `photoPuzzleIntro` two-line first hint, then the one-line `"I found the other photos..."`. Both
are `playOnlyOnce` 1 and both are played with `TriggerMessage`. F04-15 already records that the live opener never
plays `Message All Photo Found`.

`SolvedPuzzle` again skips the item check on later opens. The opener never hides `PhotoPuzzle`.

### `redbookOpener`

Each `Update`, if the player is within 0.25 of the world `RedBook` and `E` is triggered and the `RedBook` canvas
is inactive, it shows that canvas (`redbookOpener.cs:31-38`). The first open writes a task-list line about the
weird symbol (`:39-42`). `Listener` is assigned and never read. The script never hides the canvas. `RedBook` is
in `PlayerMovement.Canvases`, so opening it freezes movement. How the book closes, and how `DrawingPanel` inside
it is used, is T-212. `DrawingPanel` itself starts active; it is hidden only because the parent `RedBook` canvas
starts inactive.

### Leftover and unused openers

`PuzzleOpenerScript` is a distance/`E` toggle written for the slot inventory. In `hub` it lives on inactive
`Photo Frame`, so none of its `Update` runs. Its photo-intro fields still point at unused message objects
(F04-15). `havePhoto` and `allPhotoFounds` are written only by unused `PhotoPuzzle.cs`.

`riddleOpener` shows a riddle canvas when the player is within 0.45 and presses `E` (`riddleOpener.cs:31-41`).
GUID search found no attachment. `mover.cs` is entirely commented out. `PhotoPuzzle.cs` says it is no longer
needed; its remaining `StartPhotoPuzzle` looks up `"Photo Frame"` by name.

### First-pass dependency table

This table is enough to see the order. Solve rules, fail states, and close buttons belong to the per-puzzle
audits. Item locations are from F03.

| Step | Needs | Grants or unlocks | Read by |
|---|---|---|---|
| Collect Coin1–4 | NWBedroom, SWBathroom, LadderRoom, Child'sRoom chests | coins in the journal | `PuzzleOpenerGA` |
| Open and solve coin table | four coins; WestHallway reachable | `BrokenLadder_B` via `TableManager.SendItem(2, 1)` (`TableManager.cs:277, 309`) | journal; later ladder mend |
| Collect Photo 2–5 | DiningRoom, LivingRoom, Library chests; F1 hub workbench | photos in the journal | `PhotoPuzzleOpenerGA` |
| Open photo wall | photos 2–5 | wall can be used; `PhotoController.Start` writes random dates and numerals onto Photo 1–4 | `Padlock` |
| Solve padlock | numerals from the four wall photos | `Door(HubToWestHall).RomanNumeralLocker = false`; `Padlock.doors` unlock | west-hall `DoorTeleport` |
| Mend `Fixed_Ladder` | `BrokenLadder_A` (F2 workbench) + `BrokenLadder_B` | `Fixed_Ladder` | `DoorTeleport` on `LadderToF3` |
| Reach floor 3 | `Fixed_Ladder` | floor 3 rooms | skull statues, diamond |
| Solve skull statues | three ordered skull layouts (`UpdatePillarStage.cs:27-52`) | `SkullEnd.OpenLeftEnding` activates world `Diamond` (`hub` fileID `285560642`, starts inactive) | `DiamondCntrl` |
| Take the diamond | statue puzzle done | `PlayerMovement.leftSide = true` (`DiamondCntrl.cs:56`) | `AltarCntrl` ending branch |
| Mend `Crucifix` | CrucifixA (NEBedroom1) + CrucifixB (MasterBedroom) | `Crucifix` | basement ending `Door` |
| Enter ending room | `Crucifix`; T-119 currently throws on unlock | `EndingRoom` | altar / diamond endings |
| Drawing / red book | open `RedBook` | four door symbols (`drawingPuzzle.cs:210-260`); three curse effects (F05-15) | leftover `rightendingdoor` (component disabled, F03); status effects |
| Pocket watch | midnight (`Clock >= 1680`) | `WatchCtrl.solved`; 1 AM / 2 AM lines | `clockCntrl` (F05-05). Gears still go to the empty slot inventory (F03-18, T-115) |
| Scavenger hunt | beartrap step-in after trap time | disables that trap; fail teleports to basement | F07 traps. Not on the ending path from this first pass |

Endings, from F09 and the ending-room scripts (full ending audit is T-209):

| Ending | Condition in the ending room | Puzzle steps that gate it |
|---|---|---|
| 1 "The Night Robber" | `DiamondCntrl.triggerEnding1` after taking the diamond | coins → ladder → floor 3 → skulls → diamond; then crucifix door |
| 2 "The Night Dweller" | altar with `leftSide` false (`AltarCntrl.cs:67-71`) | crucifix door; diamond not taken |
| 3 "The Night Cleanser" | altar with `leftSide` true (`AltarCntrl.cs:61-65`) | same as ending 1 through taking the diamond, then the altar |

WestHallway is behind the padlock door, and the coin table sits in WestHallway, so the photo wall and padlock
come before the coin table unless another route into WestHallway exists. T-211 and T-214 should confirm that
route in Play Mode. The drawing-puzzle symbols were the old key for `rightendingdoor`; that component is
disabled, and the live ending door is the crucifix `DoorTeleport` (F02, F03).

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F08-01 | P1 | CODE | T-105 already replaced the two-second midnight window. `WatchCtrl` now breaks the watch when `Clock.Clock >= 1680` and restores it when the puzzle is solved after that. Remaining watch defects are the empty-inventory gear grant (F03-18) and whatever T-213 finds in the gear scripts | `WatchCtrl.cs:31, 54`; F05 T-105 work log |
| F08-02 | P2 | CODE | `TableManager` is 1,123 lines in one class with 16 log calls, the largest script in the project | `TableManager.cs` |
| F08-03 | P2 | CODE | Three gear scripts share most of their code and differ mainly in which neighbours they turn | `RotationBigGear.cs`, `RotationMedGear.cs`, `RotationSmallGear.cs`; BASELINE section 8 |
| F08-04 | P2 | CODE | The old input API is still used next to the new one: `GearRotation` reads mouse buttons with `Input.GetMouseButtonUp` (3 instances in `hub`) and `RotationBigGear` reads `Input.mousePosition` | `GearRotation.cs:28, 34`; `RotationBigGear.cs:161, 167` |
| F08-05 | P2 | CODE | `HuntCheckSolved` makes 12 scene-wide lookups by name or type, four of them for `"BeartrapPuzzle"` | `HuntCheckSolved.cs` |
| F08-06 | P2 | CODE | The drawing board is 128 `DrawPoint` objects in `hub`. How much work they do has not been measured | `hub.unity` component count |
| F08-07 | P3 | CODE | Nine of the 39 scripts are unused or tutorial-only, and four `Turn` actions are near copies. T-208 confirmed `riddleOpener`, `mover`, and `PhotoPuzzle` are unattached | BASELINE sections 7 and 8; GUID search 2026-12-23 |
| F08-08 | P1 | CODE | `PuzzleOpenerGA.RecieveContainer` waits until `bRecieved` is true and never times out. `bRecieved` is never cleared. If the ID 1 container never answers, `E` on the coin table starts a coroutine that waits forever. A later press starts another. If a reply arrives with a null container, the next press skips the wait because `bRecieved` is already true and logs `"No container received."` again | `PuzzleOpenerGA.cs:32-56` |
| F08-09 | P2 | CODE | Both live openers play hints with `TriggerMessage`, which ignores `playOnlyOnce`. The first hint is marked play-once in `hub` and can still replay after the counter advances, and the last hint is written to replay | `PuzzleOpenerGA.cs:66`; `PhotoPuzzleOpenerGA.cs:34`; `sendMessage.cs:46-52`; `hub` hint objects `playOnlyOnce: 1`. Same cause as F04-01 / T-112 |
| F08-10 | P2 | CODE | `PhotoPuzzleOpenerGA` calls `containerItems.ContainsItem` and `RemoveItem` with no null check. `hub` currently assigns the journal, so this throws only if that field is cleared | `PhotoPuzzleOpenerGA.cs:26, 46-49`; `hub` `New Photo Frame` `containerItems` fileID `625909797` |
| F08-11 | P2 | CODE | `redbookOpener` shows the `RedBook` canvas and never hides it. Closing has to come from a button or another script; T-212 must name that path | `redbookOpener.cs:31-43` |
| F08-12 | P2 | SUSPECT | `Padlock.Start` copies `Photo1.numeral`–`Photo4.numeral`. `PhotoController.Start` writes those numerals. If `Padlock.Start` runs first, the stored pass strings are empty or stale. `CheckAnswer` compares against the live `Item.numeral`, so the lock may still open; the copied `pass1`–`pass4` fields would still be wrong | `Padlock.cs:43-49, 62-64`; `PhotoController.cs:57-75`; `hub` `Padlock` photos start as `{fileID: 0}` |
| F08-13 | P3 | CODE | Inactive `Photo Frame` still holds `PuzzleOpenerScript` wired to the slot inventory and unused photo messages. Live opens go through `New Photo Frame` | `hub` `Photo Frame` `m_IsActive: 0`; `PuzzleOpenerScript.cs:66-108` |
| F08-14 | P2 | CODE | `WatchCtrl.MessageBreakClock` is unassigned in `hub`. Nothing in the current `WatchCtrl` body calls it, so this is unused wiring unless T-213 finds a caller | `hub` `Clock` `WatchCtrl.MessageBreakClock: {fileID: 0}`; `WatchCtrl.cs:20` |

## Tasks

### T-208 — Audit F08 openers and the dependency table
- **Priority:** P1 · **Phase:** 2
- **Problem:** Nothing is known about whether each puzzle can be completed, what it grants, or what breaks it.
  The feature is too large for one session, so this task covers the opener scripts and a first-pass dependency
  table, and splits the rest.
- **Files:** Read-only for project files. Edits this file and `BOARD.md`.
- **Done when:** Every opener in the scope table is described, including unused ones; `hub` wiring for the live
  openers is recorded; a dependency table shows the order puzzles must be solved in to reach each ending; one
  audit task per remaining puzzle is on the board; `Audit: PARTIAL` is set. `Audit: DONE` waits until T-211
  through T-218 finish.
- **Verify:** Another agent can open the coin table, photo wall, and red book in Play Mode using only this file,
  and can see which later audit owns each puzzle.
- **Notes:** Split done by T-208. Per-puzzle order by size and risk: T-211 coin table, T-212 drawing and red
  book, T-213 pocket watch, T-214 padlocks, T-215 photo wall, T-216 skull statues, T-217 scavenger hunt, T-218
  unused / tutorial / amulet.

### T-144 — Make the coin-table opener stop waiting forever
- **Priority:** P1 · **Phase:** 1 · **Findings:** F08-08, F08-10
- **Problem:** A missed journal reply leaves `PuzzleOpenerGA` waiting forever, and a later press can skip the
  wait. The photo opener throws if its journal field is empty.
- **Files:** `PuzzleOpenerGA.cs`, `PhotoPuzzleOpenerGA.cs`
- **Done when:** A coin-table `E` press either opens the puzzle, plays a hint, or logs once and returns; it
  never leaves a coroutine waiting. A missing photo-journal reference logs and returns instead of throwing.
- **Verify:** In Play Mode, press `E` at `New PuzzleTable` with and without the four coins. Temporarily clear
  the photo opener's `containerItems` in a throwaway session and confirm no exception. Do not commit that
  Inspector clear.
- **Notes:** Do not change which items are required or that a successful open consumes them. Hint replay is
  T-112.

### T-211 — Audit the coin table
- **Priority:** P1 · **Phase:** 2
- **Problem:** `TableManager` is the largest script in the project and the source of `BrokenLadder_B`. Its
  solve rule, close path, and repeat-reward behaviour are unread.
- **Files:** Read-only. `TableManager.cs`, `hub.unity` coin panel wiring. Edits this file.
- **Done when:** This file records how the table is used after `PuzzleOpenerGA` opens it, the answer layouts,
  what solving grants, whether `SendItem(2, 1)` can fire more than once, how the panel closes, and defects with
  evidence. New tasks are on the board.
- **Verify:** Another agent can solve the coin table in Play Mode using only this file.
- **Notes:** Needs T-208. Confirm whether WestHallway is reachable only through the padlock door.

### T-212 — Audit the drawing puzzle and red book
- **Priority:** P1 · **Phase:** 2
- **Problem:** The red book holds 128 draw points, four door symbols, and three curse boards. Close path and
  symbol wiring are unread.
- **Files:** Read-only. `drawingPuzzle.cs`, `DrawPoint.cs`, `DrawingHolder.cs`, `RedBookLineCntrl.cs`,
  `redbookOpener.cs`, `symbolUpdater.cs`, `libupdaterfin.cs`. Edits this file.
- **Done when:** Open, draw, check, reset, close, the four symbols, the three curses, and every reader of those
  flags are recorded with evidence. New tasks are on the board.
- **Verify:** Another agent can open the book, draw one matching symbol, and close it using only this file.
- **Notes:** Needs T-208. Curse re-fire is already F05-15 / T-132. Do not change first-fire amounts.

### T-213 — Audit the pocket watch
- **Priority:** P1 · **Phase:** 2
- **Problem:** Midnight break, gear rotation, and the solved flag are only partly known from F03 and F05.
- **Files:** Read-only. `WatchCtrl.cs`, `AnswerCheckPocketWatch.cs`, `RotationBigGear.cs`,
  `RotationMedGear.cs`, `RotationSmallGear.cs`. Edits this file.
- **Done when:** Break, open, rotate, solve, and every reader of `solved` are recorded. F08-01 and F08-14 are
  re-checked. New tasks are on the board.
- **Verify:** Another agent can reach midnight, open the watch, and solve it using only this file.
- **Notes:** Needs T-208. Gear grant is T-115. Clock window is already T-105.

### T-214 — Audit the padlock
- **Priority:** P1 · **Phase:** 2
- **Problem:** The west-hall door stays locked until the roman-numeral padlock matches the photo wall.
- **Files:** Read-only. `Padlock.cs`, `LockControl.cs`, `hub` `Lock` canvas and `Door(HubToWestHall)`. Edits
  this file.
- **Done when:** Open, click direction, answer check, unlock targets, close path, and F08-12 are recorded.
  New tasks are on the board.
- **Verify:** Another agent can open the lock from the west-hall door and enter the combination using only
  this file.
- **Notes:** Needs T-208 and T-215 for the numeral source. Confirm F08-12 in Play Mode before writing a fix.

### T-215 — Audit the photo wall
- **Priority:** P1 · **Phase:** 2
- **Problem:** The wall shuffles photos and writes the padlock numerals. Drag, slots, and solve state are
  unread.
- **Files:** Read-only. `PhotoController.cs`, `LPhotoCntrl.cs`, `PicSlot.cs`. Edits this file.
- **Done when:** Shuffle, drag, slot rules, what "solved" means, and how the player reads the numerals are
  recorded. New tasks are on the board.
- **Verify:** Another agent can open the wall and read the four numerals using only this file.
- **Notes:** Needs T-208. Photo 5 is required to open the wall and is not one of the four shuffled photos
  (F03).

### T-216 — Audit the skull statues
- **Priority:** P1 · **Phase:** 2
- **Problem:** Three ordered skull layouts unlock the diamond that splits ending 1 from ending 2.
- **Files:** Read-only. `Turn1GA.cs`–`Turn4GA.cs`, `UpdatePillarStage.cs`, `SkullEnd.cs`, `pillarCntrl.cs`.
  Edits this file.
- **Done when:** Turn input, the three layouts, candle side effects, diamond activation, and defects are
  recorded. New tasks are on the board.
- **Verify:** Another agent can reach the statues and complete the three stages using only this file.
- **Notes:** Needs T-208. Floor 3 access is the ladder (`Fixed_Ladder`, T-119).

### T-217 — Audit the scavenger-hunt gear puzzle
- **Priority:** P1 · **Phase:** 2
- **Problem:** Beartraps open a timed three-gear puzzle. Fail teleports the player to the basement.
- **Files:** Read-only. `HuntCheckSolved.cs`, `GearRotation.cs`. Read `ActivateBeartrap.cs` and
  `TrapController.cs` without editing them. Edits this file.
- **Done when:** Open, timer, answer, solve, fail, and tutorial branch are recorded. New tasks are on the
  board.
- **Verify:** Another agent can step on a live trap and either solve or fail the gear puzzle using only this
  file.
- **Notes:** Needs T-208. Trap enable time is F07. Tutorial branch depends on Q-03.

### T-218 — Audit unused, tutorial, and amulet puzzle scripts
- **Priority:** P2 · **Phase:** 2
- **Problem:** Nine scripts are unused or live only in disabled `StartScene` or the amulet test scene. Their
  fate depends on Q-03 and Q-06.
- **Files:** Read-only. `riddleOpener.cs`, `mover.cs`, `PhotoPuzzle.cs`, `photoTracker.cs`, `LockUnlock.cs`,
  `FrontDoorPuzzle.cs`, `EnterTheHouse.cs`, `BackImage.cs`, `Combination.cs`. Edits this file.
- **Done when:** Each script is confirmed unused or tutorial/amulet-only by GUID on the day, behaviour is
  summarised, and T-306 / T-307 notes are updated. `Audit: DONE` is set only if T-211 to T-217 are also done.
- **Verify:** GUID search of every listed script, recorded in the work log.
- **Notes:** Needs T-208. Do not delete anything; deletion is T-306. Do not decide Q-03 or Q-06.

## Work log

### 2026-12-23 08:22 · T-208 · grok-c584 · DONE
- **Changed:** F08 now describes every opener, the live `hub` wiring, and a first-pass table from puzzle steps
  to the three endings. F08-01 was corrected: T-105 already removed the two-second midnight window. New
  findings F08-08 to F08-14. Split the rest of the audit into T-211 to T-218. Added fix task T-144. F08
  `Audit` is PARTIAL until those puzzle audits finish.
- **Files:** `docs/plan/features/F08-puzzles.md`, `docs/plan/BOARD.md`
- **Verified:** Read `PuzzleOpenerGA.cs`, `PhotoPuzzleOpenerGA.cs`, `PuzzleOpenerScript.cs`, `riddleOpener.cs`,
  `mover.cs`, `redbookOpener.cs`, `PhotoPuzzle.cs`, `ContainerItems.cs`, `GameActionTrigger.cs`,
  `WatchCtrl.cs`, `Padlock.cs`, `LockControl.cs`, `PhotoController.cs`, `HuntCheckSolved.cs`,
  `drawingPuzzle.cs`, `UpdatePillarStage.cs`, `SkullEnd.cs`, `pillarCntrl.cs`, `DoorTeleport.cs`,
  `AltarCntrl.cs`, and `DiamondCntrl.cs` from top to bottom or through the grant and ending paths named above.
  GUID search of the opener and puzzle scripts in `.unity` / `.prefab` / `.asset`. Read the matching `hub`
  YAML for `New PuzzleTable`, `New Photo Frame`, inactive `Photo Frame`, world `RedBook`, `CoinPuzzle`,
  `PhotoPuzzle`, `RedBook` canvas, `Lock`, `Clock` `WatchCtrl`, `Padlock`, and `PlayerMovement.Canvases`.
  Unity CLI is not installed on this machine. **Not verified:** Play Mode, close buttons, WestHallway
  alternate routes, or any per-puzzle solve rule beyond the first-pass table.
- **Follow-ups:** T-144, T-211, T-212, T-213, T-214, T-215, T-216, T-217, T-218. T-112 still owns hint
  replay. T-115 still owns the watch gear grant. T-119 still owns the crucifix and ladder doors.
