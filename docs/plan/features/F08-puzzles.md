# F08 — Puzzles

**Audit:** DONE (2026-12-23, T-208, grok-c584; coin table T-211, grok-e3c7; drawing and red book T-212,
grok-7b12; pocket watch T-213, grok-k9m4; photo wall T-215, grok-w3k8; padlock T-214, grok-n8q2; skull
statues T-216, grok-h4t9; scavenger hunt T-217, grok-q2m8; unused, tutorial, and amulet T-218, grok-p5n2).
Opener scripts, the first-pass dependency table, the coin table, the drawing puzzle, the pocket watch,
the photo wall, the padlock, the skull statues, the scavenger hunt, and the leftover scripts are done.
Play Mode was not run.

## Scope

| Puzzle | Folder (under `Assets/`) | Scripts | Lines | In `hub` |
|---|---|---|---|---|
| Opening puzzles | `Alpha Test/Scripts/Action Scripts/Puzzle calls/` | `PuzzleOpenerGA.cs`, `PhotoPuzzleOpenerGA.cs` | 134 | 1 each |
| | `Alpha Test/Scripts/InGame Actions/` | `PuzzleOpenerScript.cs` | 144 | 1, on inactive `Photo Frame` |
| | `Alpha Test/Scripts/Puzzles and UI/` | `riddleOpener.cs` †, `mover.cs` † | 148 | 0 |
| | `Assets/` (loose) | `redbookOpener.cs` | 43 | 1 |
| Coin table | `Alpha Test/Scripts/Coin Puzzle/` | `TableManager.cs` | 1,123 | 1 |
| | `Assets/` (loose) | `CoinEnding.cs` | 129 | 1, on `CoinEndScene` |
| Pocket watch | `Alpha Test/Scripts/Clock Puzzle/` | `AnswerCheckPocketWatch.cs`, `RotationBigGear.cs`, `RotationMedGear.cs`, `RotationSmallGear.cs` | 553 | 1 each |
| | `Alpha Test/Scripts/Puzzles and UI/` | `WatchCtrl.cs` | 61 | 1 |
| | | `GearRotation.cs` (hunt gears, T-217; not the watch) | 61 | 3 |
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

Lines are total lines including blanks. † unused: T-218 GUID search on 2026-12-23 found no attachment in any
`.unity`, `.prefab`, `.asset`, `.controller`, `.anim`, or `.playable` for `riddleOpener`, `mover`,
`PhotoPuzzle`, `photoTracker`, or `LockUnlock`, and no other project script names those classes.
‡ attached only in `StartScene`, which is disabled in the build. The Amulet puzzle exists only in
`Test Scenes/Amulet/Amulet Scene.unity`; see Q-06.

Callers that live in other features, read for T-208 and not owned here: `GameActionTrigger.cs` and `invInput.cs`
(F01), `ContainerItems.cs` (F03), `sendMessage.cs` (F04), `clockCntrl.cs` (F05), `DoorTeleport.cs` and
`PlayerMovement.cs` (F02), `AltarCntrl.cs` and `DiamondCntrl.cs` (F09).

GUID search on 2026-12-23: `PuzzleOpenerGA`, `PhotoPuzzleOpenerGA`, `PuzzleOpenerScript`, `redbookOpener`,
`TableManager`, `WatchCtrl`, `Padlock`, `PhotoController`, `HuntCheckSolved`, `drawingPuzzle`, and
`UpdatePillarStage` each once in `hub`. `PuzzleOpenerScript` sits on inactive `Photo Frame`. `PhotoController` and
`HuntCheckSolved` also appear in `StartScene`. `TableManager`, `drawingPuzzle`, and `Padlock` also appear in unused
test scenes. T-211 GUID search: `TableManager` once in `hub` on `CoinPuzzle/table`, and once in unused
`Test Scenes/Coin Puzzle/New Scene.unity`. `CoinEnding` once in `hub` on `CoinEndScene`.
T-216 GUID search: `Turn1GA`, `Turn2GA`, `Turn3GA`, `Turn4GA`, `UpdatePillarStage`, `SkullEnd`, and
`pillarCntrl` each once in `hub`, and nowhere else. Unused `Test Scenes/Statues Puzzle/Statue Puzzle.unity`
still holds an older four-skull controller.
T-217 GUID search: `HuntCheckSolved` once in `hub` on `BeartrapPuzzle/AnswerCheck`, and once in disabled
`StartScene` on `BeartrapPuzzle/AnswerCheck`. `GearRotation` three times in `hub` on `Gear1`–`Gear3`, and
three times in `StartScene`. Neither GUID appears in a prefab or asset.
T-218 GUID search (145 `.unity` / `.prefab` / `.asset` / `.controller` / `.anim` / `.playable` files):
`riddleOpener` `8d2752fc5de7c2f44a19617a7d5dca2a`, `mover` `91c22f5384b71c24abc601b5f5dff7c1`,
`PhotoPuzzle` `2853aa8e2445c3246919fe2fd245784a`, `photoTracker` `7ba527985a9ee2f48897b3404b1eb526`,
and `LockUnlock` `b33cff841cbc93246a63885a97e455b4` appear nowhere. `FrontDoorPuzzle`
`c5018f41bb4fb1749bddd644d9c0f711` once on disabled `StartScene` `BearTrap`. `EnterTheHouse`
`fdbeae8c7944eaf4392eed6d345622a3` once on `StartScene` `FrontDoor`. `BackImage`
`81a640371bd32ee4398fc27f65ac8dfe` three times and `Combination` `96885d86c38e2d94ab0c6676a3fa3f43`
once, both only in `Test Scenes/Amulet/Amulet Scene.unity`.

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
| `New PuzzleTable` | floor-2 `WestHallway` | `PuzzleOpenerGA` | `CoinPuzzle` (starts inactive) | Journal `ContainerItems` ID 1 must hold Coin1–Coin4; those four items are then removed |
| `New Photo Frame` | LivingRoom | `PhotoPuzzleOpenerGA` | `PhotoPuzzle` (starts inactive) | Journal must hold Photo 2–5; those four items are then removed |
| `RedBook` | `BasementMainRoom` | `redbookOpener` | `RedBook` canvas (starts inactive) | Distance `< 0.25` and `E`; no item check |
| `Door(HubToWestHall)` | `F2HubRoom` to floor-2 `WestHallway` | auto `GameActionTrigger` → `DoorTeleport` with `RomanNumeralLocker` 1 | `Lock` canvas (starts inactive) | Padlock not yet solved |
| `Clock` | UI root | `WatchCtrl` | hides HUD `Clock Base` after midnight; does not open the puzzle | `Clock.Clock >= 1680` and watch not solved |
| `Clock Puzzle` button | journal `Character Panel` / `Puzzle Opener` | `Button` `onClick` | `Pocketwatch Puzzle` | `WatchCtrl` hides it until `Clock` 1680, then shows it |
| Beartraps | 13 rooms listed below | `ActivateBeartrap` → `HuntCheckSolved.Activate` | `BeartrapPuzzle` (starts inactive) | `clockCntrl` enables `TrapControl` at `Clock` 1680 (F07) |
| Skull statues | `StatueRoom` | `Turn1GA`–`Turn4GA` on `E` | world statues, not a gated panel | floor 3; three ordered layouts |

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

The opener never hides `CoinPuzzle`. Closing is the coin panel's `Exit Button` (below). After the first successful
open, later `E` presses skip the item check because `SolvedPuzzle` stays true (`:42-45`).

### `PhotoPuzzleOpenerGA` (photo wall)

Same hint and consume pattern, without the container request. `Action` reads the serialized `containerItems`
directly (`PhotoPuzzleOpenerGA.cs:18-42`). `hub` wires that field to the same journal ID 1. `NecesseryItems` are
Photo 2, Photo 3, Photo 4, and Photo 5. Photo 1 is already on the wall; Photo 5 sits on the F1 hub workbench
(F03). Hints: `photoPuzzleIntro` two-line first hint, then the one-line `"I found the other photos..."`. Both
are `playOnlyOnce` 1 and both are played with `TriggerMessage`. F04-15 already records that the live opener never
plays `Message All Photo Found`.

`SolvedPuzzle` again skips the item check on later opens. The opener never hides `PhotoPuzzle`.

### `redbookOpener`

The world book is `BasementMainRoom/RedBook`, tag `Interactible`, local position about `(-0.86, -0.17)`. It has
a trigger `CircleCollider2D` of radius 0.295 and a solid `PolygonCollider2D`. There is no `GameActionTrigger`
and no interaction prompt. The basement is reached from `Outside` through auto door `Outside/OutsideToBasement`
(`roomCntrl`, destination `BasementMainRoom/BasementToOutside/OToR`). `RoomBeforeHallway/OutsideToBasement`
leads to `Outside`, not to the basement.

Each `Update`, if the player is within 0.25 of the world `RedBook` and `E` is triggered and the `RedBook` canvas
is inactive, it shows that canvas (`redbookOpener.cs:31-38`). The first open writes a task-list line about the
weird symbol (`:39-42`). `Listener` is assigned and never read. The script never hides the canvas. `RedBook` is
in `PlayerMovement.Canvases`, so opening it freezes movement (`PlayerMovement.cs:68-77`). `DrawingPanel` itself
starts active; it is hidden only because the parent `RedBook` canvas starts inactive.

### Drawing puzzle and red book

`RedBook` is a Screen Space Overlay canvas, sorting order 0, scaler 1280×720, and starts inactive (`hub` fileID
`1493573191`). Children: `RedBook Progression Message` (inactive), `Page3` (inactive), `Page1` (active),
`Answers` (active, anchored `x: 2587`, off the visible page), `Page2` (inactive), `Exit`, and `LinePrefab`
(active, also at `x: 2587`).

Page 1 holds the rules text signed `R.W.`, a hint that one working symbol lights a door, `DrawingPanel`, and
`NextPage`. Page 2 shows `Second Page drawings 1.png` on `Drawings`. Page 3 describes the three curse rituals:
anxiety (larger light, 30-second room limit), abandonment (fewer hauntings, sanity drain with no lit candles),
and profane (lose almost all sanity, extra time). `NextPage` / `PrevPage` swap those three pages with
`SetActive`.

`Exit` (`Close Book`) hides the `RedBook` canvas, shows `Page1`, hides `Page3`, activates
`Message Redbook Intro`, and calls `AllowPlayerMovementGA.Action` on `Player2` (`hub` Exit `onClick`). That
message is `instaPlay` and `playOnlyOnce` (`sendMessage.cs:17-22`). `RedBook Progression Message` is also
`instaPlay` and stays inactive; opening the book never starts it (F04-13, T-127). Close does not hide `Page2`
and does not reset the drawing.

#### Draw and check

`drawingPuzzle` and the live `DrawingHolder` sit on `RedBook/Page1/DrawingPanel`. The live board has 16
`DrawPoint`s: four `LeftLeft`, one `MidLeft`, six `Mid`, one `MidRight`, four `RightRight`. Each live point has
a raycast `Image` and a trigger `CircleCollider2D` of radius 11.39, and `PuzzleCntrl` points at `drawingPuzzle`.
The other 112 `DrawPoint`s are the seven answer boards under `Answers`. Those have `PuzzleCntrl` unassigned, no
collider, and the default UI sprite. They are the check keys, not a second playable grid.

Left click on a live point selects it and stores its `Image` (`DrawPoint.cs:26-33`). `Update` paints the
selected image red (`drawingPuzzle.cs:90-93`). A second left click on a different point calls `DrawLine`
(`DrawPoint.cs:34-36`). Clicking the already selected point does nothing. Right click / `UI.OtherSelect`
clears the selection (`drawingPuzzle.cs:85-87`). `DrawLine` ignores a pair that is already connected. Otherwise
it instantiates `LinePrefab` under `Line Parent`, rotates and stretches it between the two points, height 5,
and adds each point to the other's `connections` and sets both `isOn` (`:113-145, 148-172`).

`LinePrefab` is tagged `RedBookLine`. It has a kinematic `Rigidbody2D`, a non-trigger `BoxCollider2D`, and
`RedBookLineCntrl`, which after one frame sets that collider size to the line's rect (`RedBookLineCntrl.cs:12-20`).
Each live `DrawPoint.OnTriggerEnter2D` sets `isOn` when a `RedBookLine` overlaps and logs the point name
(`DrawPoint.cs:41-47`). A line can therefore light a point it crosses, not only its two endpoints.

`Check` calls `checkAnswer`. `Reset` destroys every child of `Line Parent`, clears live connections and `isOn`,
and drops the selection (`drawingPuzzle.cs:194-202`). A failed check plays `"Book fail"` and leaves the drawing.
A successful check plays `"Book success"`, writes one task-list line the first time, and resets the board
(`:290-305`). `Start` finds `AudioManager` with `FindObjectOfType` (`:77-80`). `Awake` builds
`UniversalControls`; `OnDisable` disables them; there is no `OnEnable` (`:67-75`). Hiding `Page1` or the
`RedBook` canvas disables `DrawingPanel`.

#### The seven answers

`compareBoards` walks the five columns in list order. A point fails if `isOn` differs from the answer, or if
the answer point is `ISCAP` and the live point has no connections (`drawingPuzzle.cs:308-381`). The line graph
itself is not compared. Extra lines between already-on points still match. `1` means `isOn`, `C` means `ISCAP`.
List order is the Inspector order on that board.

| Board | Field | Symbol light | leftLeft | midLeft | mid | midRight | rightRight |
|---|---|---|---|---|---|---|---|
| `SelfSymbol` | `answerOne` | `sym1` `Symbol 1` | 0 1 0 0 | 1C | 1 1C 1 1C 1 0 | 1C | 0 1 0 0 |
| `BlindCreepSymbol` | `answerTwo` | `sym2` `Symbol 2` | 0 0 1 1 | 1C | 1 1C 1 1 0 1 | 1 | 0 0 1 0 |
| `HunterSymbol` | `answerThree` | `sym3` `Symbol 3` | 0 1 1 0 | 1 | 1 1 0 1 1 0 | 1 | 1 1 0 0 |
| `WatcherSymbol` | `answerFour` | `sym4` `Symbol 4` | 1 1 1 1 | 1C | 1 1 1 1 1 1 | 1C | 1 1 1 1 |
| `AnxietyBoard` | `anxBoard` | none | 0 0 1 1 | 1C | 0 1 1 0 0 0 | 1C | 0 0 1 1 |
| `AbandonmentBoard` | `abanBoard` | none | 1 0 1 0 | 0 | 1 1C 1 1C 1 0 | 0 | 1 1 1 0 |
| `ProfaneBoard` | `profBoard` | none | 0 1 0 0 | 1C | 1 1 1C 1 1 0 | 0 | 0 1 1 0 |

A door-symbol match sets `symOne`–`symFour` and calls `symbolUpdater.UpdateSprite`, which swaps the basement
door sprite and sets `active` (`symbolUpdater.cs:12-16`). Those four flags stay true, so each door symbol
succeeds only once. The three curse flags `anx`, `abn`, and `prof` are never set true (`drawingPuzzle.cs:62-64,
262-288`), so the same curse can fire again (F05-15, T-132). Anxiety calls `activateAnxiety` (eye canvas and
`ChangeMaskSize(0.3)`). Abandonment sets `AbandonmentEffect.Activate`. Profane calls `activateProfane`, which
sets sanity to 20 and `clockCntrl.activateProfane` (`profaneEffect.cs:25-31`; `clockCntrl.cs:234-239`). First-fire
amounts stay as F05 recorded them.

One check can match more than one board, because each `if` is independent. After a door symbol succeeds, that
board is skipped; a curse board is never skipped.

#### Readers of the symbols and curses

`Symbol 1`–`Symbol 4` are children of `BasementMainRoom/Door`. The live door script is `DoorTeleport`, which
needs the Crucifix and does not read `symbolUpdater` (F02, F09, T-119). Disabled `rightendingdoor` on the same
door would require the Crucifix on empty slot inventory `PlyInventory` and `symbolUpdater.active` on Symbol 1–3
only (`rightendingdoor.cs:87-100`; `hub` `symbols` list). Symbol 4 is not in that list. Because the component is
disabled, the four lights currently change the door art and nothing else.

`libupdaterfin` is on `Library`. The only caller is **Stay** on `LeftEndScreen`, which swaps the library sprite
after the diamond ending (`hub` Stay `onClick`). It does not read the drawing puzzle.

`AllowPlayerMovementGA` on close sets `canMove` true (`AllowPlayerMovementGA.cs:8-11`). The next
`PlayerMovement.Update` sets it false again if any canvas in `Canvases` is still active.

### Coin table (`TableManager` and `CoinEnding`)

`CoinPuzzle` is a Screen Space Camera canvas, sorting order 5, and starts inactive (`hub` fileID `1525165273`).
Its children are `Table Background`, `table`, `Exit Button`, `Button Reset`, `TouchButtonsLeft`, and
`TouchButtonsRight`. `table` holds `TableManager`, a sprite, and a trigger `BoxCollider2D` of size 13.83 by 8.1.
`hub` wiring: `MoveSpeed` 0.5, `ExecutionTime` 0.03, `fin` 0, `endCanv` = `CoinEndScene`, coins and answer
sprites and three blocker squares assigned. `SelectPuzzle` starts 0 and is overwritten in `Start`.

The board is a 3-by-4 grid. `allCoinsPos[v, h]` holds 0 empty, 1–4 for the four coins, or 5 for a blocker.
Coins start on the bottom row. `tablePosition` 0, 1, 2, 3 is gravity toward the bottom, left, top, and right.
`TurnLeft` increments `tablePosition` and rotates `table` to 0/90/180/270. `TurnRight` decrements it. After each
turn, `cueCoinUpdate` orders coins so they stack toward the new gravity, `ManagePosition` slides each coin until
the next cell is occupied or the edge, and `checkAnswer` counts coins that sit on the matching answer cells.
Four matches set `fin`, set `endCanvTime` to realtime now plus 2 seconds, and return true. Both turn methods
then call `SendItem(2, 1)` (`TableManager.cs:275-278, 307-310`).

`Start` always picks `SelectPuzzle = Random.Range(1, 4)` and assigns that layout to `allCoinsPos` and
`puzzleAnswer` (`:160-181`). The three layouts and answers, with row 0 at the top:

| Puzzle | Start (blockers = 5) | Answer | Commented solution path |
|---|---|---|---|
| 1 | `{0,0,0,5} / {0,5,0,0} / {1,2,3,4}` | `{0,0,2,5} / {0,5,0,1} / {0,3,0,4}` | r,r,l,l,r,l,l,l,r,r,r,l,r,r,r |
| 2 | `{0,0,5,0} / {0,0,0,0} / {1,2,3,4}` | `{1,4,5,0} / {3,2,0,0} / {0,0,0,0}` | r,r,r,r,l,r,r,r,r,r,l,r,r,r,r,r,r,r,r,l,l,l,r,r,r,r,l,l,r |
| 3 | `{0,0,0,0} / {5,5,5,0} / {1,2,3,4}` | `{4,3,2,1} / {5,5,5,0} / {0,0,0,0}` | r,r,l,r,l,r,r,l,l,r,l,r,r,l,l,r,r,l |

Those paths are comments only (`:86-100`). `setPosition` places coins, blockers, and the four answer sprites
from the chosen layout (`:1039-1118`). Answer sprites sit on the same `table` object, so they rotate with it.

Input has two paths. `TouchButtonsLeft/Button` calls `TurnLeft`; `TouchButtonsRight/Button` calls `TurnRight`.
`OnMouseOver` also turns: left click / `UI.Select` is `TurnLeft`, right or middle click / `UI.OtherSelect` is
`TurnRight`, and only while `fin` is false (`:233-245`). The turn buttons do not read `fin`.
`LockTableMoviment` starts false and is never set true; the lock lines are commented out (`:139, 255-257, 286-288`).
`UnlockTable` is unused.

`Button Reset` calls `ResetPuzzle` (`hub` around line 1887). That method zeros `tablePosition`, restores the
chosen start grid, tweens the four coins, and calls `setPosition` (`:208-231`). It does not clear `fin` or hide
`CoinEndScene`.

`Exit Button` sets `CoinPuzzle` inactive and calls `AllowPlayerMovementGA` on `Player2` (`hub` around
lines 11252-11274). `CoinPuzzle` is in `PlayerMovement.Canvases`, so opening it freezes movement until that
button. Closing does not reset the board. `TableManager.Awake` creates and enables its own `UniversalControls`;
`OnDisable` disables them (`:146-154`). There is no `OnEnable`.

**Reward.** Every `ContainerItems.Awake` subscribes `TableManager.SendItem` (`ContainerItems.cs:19`).
`VirtualContainer` in floor-2 `WestHallway` is ID 2, `bJournal` 0, and holds `BrokenLadder_B` in slot 0
(`hub` fileID `1626693561585030547`). `PuzzleReward` sends slot 0 to ID 1 (`ContainerItems.cs:138-141`).
The journal `Task_Inv` has five slots. `ReceiveItem` writes the item only if a slot is null
(`ContainerItems.cs:102-113`). After the first grant, `VirtualContainer` slot 0 is null, so a later
`SendItem(2, 1)` sends null and `ReceiveItem` returns (`:98`). Opening the table already removed the four coins,
which usually frees journal slots (F03-17).

**Slideshow.** `CoinEndScene` is a Screen Space Overlay canvas, starts inactive, and is not in
`PlayerMovement.Canvases`. `TableManager.Update` sets it active only while realtime is inside the one-second
window that starts two seconds after the solve (`:186-189`). It never sets it inactive. `CoinEnding.Start`
then shows `chest1` and schedules the later fades (`CoinEnding.cs:30-46`). The exit `Button` on that canvas
only hides `CoinEndScene` (`hub` around line 57889). If the player closes `CoinPuzzle` during the two-second
wait, `TableManager.Update` stops and the slideshow never starts. `BrokenLadder_B` is already granted at the
solve, not when the slideshow ends.

**How to solve it in Play Mode, from this file.** Collect Coin1–4. Reach floor-2 `WestHallway` (route below).
Press `E` at `New PuzzleTable`. Use the left and right turn buttons, matching the commented path for whichever
layout appeared, or turn until the four coins sit on the answer sprites. After the match, wait for
`CoinEndScene`, click through the chest and ladder images, and close that canvas. Close `CoinPuzzle` with
`Exit Button`. Confirm `BrokenLadder_B` is in the journal.

**WestHallway route, from `hub` wiring.** `New PuzzleTable` is a child of floor-2 `WestHallway`
(`floorNum` 2). The padlock door `Door(HubToWestHall)` sits on `F2HubRoom` and teleports to
`EntPoint(HubWh)` on `Door(WestHallToHub)` in that hallway. `Door(WestHallToHub)` is an unlocked auto
`roomCntrl` back to the floor-2 hub. Floor-2 west rooms (`NWBedroom`, `Child'sRoom`, `SWBedroom`,
`SWBathroom`) connect to that hallway and to each other. `Door(WestHallToNWBed)` lists `GreenKey`; F02 recorded
that every `hub` door has an empty `PlayerInvetory`, so that key check never runs. Floor-3 `WestHallway` is a
different room. `LadderToF3` needs `Fixed_Ladder`, which needs `BrokenLadder_B`, so the floor-3 hallway cannot
be the first route to the coin table. Scene files show the padlock as the floor-2 hub entrance. Play Mode still
has to confirm there is no collider gap (T-156).

### Pocket watch (`WatchCtrl`, gears, `AnswerCheckPocketWatch`)

The HUD clock and the repair panel share the root `Clock` canvas (Screen Space Camera, sorting order 5).
Child 0 is the `Clock Base` prefab instance, renamed in `hub`, and starts active. Child 1 is
`Pocketwatch Puzzle`, which starts inactive. `WatchCtrl` sits on `Clock`. `hub` wiring: `Clock` =
`clockCntrl` on `Player2`, `invCanv` = `Inventory Canvas`, `inv` = empty slot `PlyInventory`, `workbench`
unassigned, `Gear1`–`Gear3` = the three `Item` assets, `pwcheck` = `Answer check`, `MessageBreakClock`
unassigned.

`WatchCtrl.Start` clears `solved` and `disabled`, finds journal `Clock Puzzle` even while `Character Panel`
is inactive, and hides that button. Each frame, if `Clock.Clock >= 1680` and the watch is neither solved
nor already broken, it hides child 0 (`Clock Base`), sets `disabled`, shows `Clock Puzzle`, counts items
in `PlyInventory`, and tries to grant the three gears. Midnight no longer opens `Inventory Canvas`.
`PlyInventory.itemSlots` is empty, so `Count()` is 0 and the three `AddItem` calls run and fail (F03-18).
A later frame with `Clock.Clock > 1680` and `pwcheck.solved` shows `Clock Base` again and sets
`WatchCtrl.solved`. `clockCntrl` reads that flag for the 1 AM and 2 AM lines (`clockCntrl.cs:213-223`).
Nothing else reads `WatchCtrl.solved` or `pwcheck.solved`. While the watch is unsolved, `WatchCtrl` keeps
`Clock Puzzle` hidden before 1680 and shown from 1680 onward.

The repair panel is opened from journal `Clock Puzzle`. `Character Panel` holds `Puzzle Opener` with three
buttons: `Coin Puzzle`, `Photo Puzzle`, and `Clock Puzzle`. Each has `ButtonConttl`. Coin and Photo still
hide in `Start`. `Clock Puzzle` stays under `WatchCtrl`. Coin and photo play now open from world objects.
`Clock Puzzle` `onClick` still activates `Pocketwatch Puzzle` and hides `Inventory Canvas` and
`TuitorialPopup` (`hub` around lines 8571-8609). The leftover tutorial text on `TuitorialPopup` still
describes grabbing gears, crafting, and clicking Clock Puzzle.

`Pocketwatch Puzzle` children: `Solved!` (starts inactive), `Details Front` (arms, screws, rim),
`BackgroundPocketwatch`, `BigGear`, `SmallGear`, `Medgear`, `Answer check`, `Exit`, inactive `InstaSolve`,
and inactive `Message Padlock Hint` (`instaPlay` 1; F04 leftover). Gears are layer 0 sprites with trigger
circle colliders. Start rotations match slot 0 of the angle tables (`BigGear` local Z 2°).

Each gear builds its own `UniversalControls` in `Awake` and disables it in `OnDisable`. `OnMouseOver` turns
on left click (`UI.Select`) or right/middle click (`UI.OtherSelect`). One click steps every gear, then
LeanTween rotates them in 0.3 s. Slot counts: big 13 (angles 2, 25, …, 332), med 6 (0, 60, …, 300), small 3
(0, 120, 240). Deltas from the live `ControlBound` loops:

| Clicked gear | Left click (`Select`) | Right / middle (`OtherSelect`) |
|---|---|---|
| Big | big +1, med −3, small −2 | big −1, med +3, small +2 |
| Med | big −2, med +1, small +2 | big +2, med −1, small +1 |
| Small | big +1, med −2, small +1 | big −1, med +2, small −1 |

`Answer check` holds `AnswerCheckPocketWatch`. Because the panel starts inactive, `Start` runs on the first
open. It picks `answerBig` 0–11, `answerMed` 0–4, `answerSmall` 0–1, then rerolls until the three values
differ, and writes answer+1 onto `BigText`, `MedText`, and `SmallText` (`AnswerCheckPocketWatch.cs:40-59`).
The displayed targets are therefore big 1–12, med 1–5, small 1–2. `Update` compares the three movement
ints to those answers. A match sets `solved`, plays `Success`, and calls `startClock`, which shows `Solved!`,
activates `Clock Base`, and sets `endTriggered` (`:67-90`). `pInv` is `PlyInventory`; the old key grant is
commented out. Inactive `InstaSolve` would call `startClock` with no match.

`Exit` hides `Pocketwatch Puzzle` and shows `TuitorialPopup` and `Inventory Canvas`. The panel is not in
`PlayerMovement.Canvases`. Closing does not reset the gears. `GearRotation` is a different script on the
three hunt gears; T-217 owns it.

**How to solve it in Play Mode, from this file.** Reach midnight (`Clock` 1680) and confirm the HUD clock
hides. Open the journal. `Clock Puzzle` should be visible. Click `Clock Puzzle`. Read the three target
numbers. Left-click or right-click a gear to step the set, using the table above, until the three slots match answer = displayed
number − 1. `Solved!` should appear and the HUD clock should return. Close with `Exit`. At 1 AM, expect the
solved line if `WatchCtrl.solved` became true.

**Readers of `solved`.** `clockCntrl` 1 AM / 2 AM (`BrockenWatchSolved`). `WatchCtrl` itself, to restore
`Clock Base`. No door, ending, or inventory check reads the watch.

### Photo wall (`PhotoController`, `LPhotoCntrl`, `PicSlot`)

The wall is the `PhotoPuzzle` canvas: Screen Space Overlay, sorting order 6, scaler 1280×720, GraphicRaycaster
on, and starts inactive (`hub` fileID `1450514288`). Children are `PhotoInterface` and `Exit Button`.
`PhotoInterface` is scaled 1.4747 and holds six `PicSlot`s and six `LPhotoCntrl` photos. `hub` has an
`EventSystem`. Opening is `New Photo Frame` in `LivingRoom` (T-208): Photo 2–5 in the journal, then those four
items are removed. Journal button `Photo Puzzle` would show `PhotoPuzzle` and hide `Inventory Canvas` and
`TuitorialPopup`, but `ButtonConttl.Start` hides that button (`ButtonConttl.cs:12`; `hub` around lines
24071-24108). Live opens go through the world frame.

`PhotoController` sits on root `PhotoControllerHolder`, which starts active, so `Start` runs at scene load
even while `PhotoPuzzle` is closed (`PhotoController.cs:26-55`). `hub` wiring: `Photos` = Photo 1, Photo 2,
Photo 3, Photo 4; `LPhotos` = UI `Photo1`, `Photo2`, `Photo3`, `Photo4`; `padlock` = `PadLockBody`. Photo 5
and Photo 6 are not in that list. `Start` picks one of three date sets with `Random.Range(0, 3)`:

| Set | Dates written onto UI Photo1–4, in that order |
|---|---|
| `Dates1` | 1896, 1897, 1899, 1903 |
| `Dates2` | 1892, 1894, 1899, 1900 |
| `Dates3` | 1891, 1898, 1905, 1907 |

`DistPhotos` then, four times, picks a remaining photo at random, writes a unique numeral from `I`–`X`, writes
`SelectedDate[i]` onto that `Item`, and calls `LPhotos[i].InitLargePhoto` (`:57-75`). The date follows the UI
slot index, not the picture identity. The same loop assigns `padlock.Photo1`–`Photo4` to those four `Item`s
(`:77-96`). `Photos.Remove` empties the scene list. The writes land on the Photo 1–4 assets (F03-22, T-309).

UI `Photo1`–`Photo4` start with `myPhoto` unassigned and `interactable` 1, on the right of the board at about
`(320–425, -6 to -109)`. They are not in a slot. Each has child `Date` and `Numeral` texts, both enabled,
placeholder strings `Date` and `Numeral` until `InitLargePhoto`. UI `Photo5` sits on `Picture Slot` at
`(-160, 57.43)` with `myPhoto` = Photo 5, `interactable` 0. UI `Photo6` sits on `Picture Slot (5)` at
`(158.47, -73)` with `myPhoto` = Photo 6, `interactable` 0. Their `Numeral` texts are disabled; their `Date`
texts stay on and show the asset values 1890 and 1910 after `LPhotoCntrl.Start`. Those two numerals are never
shuffled.

The six slots, all `photo` null at load. Photo5 and Photo6 sit on two of those slots, but nothing writes
`PicSlot.photo` for them, so a drag can still snap onto an occupied-looking slot:

| Slot | Anchored position |
|---|---|
| `Picture Slot` | `(-160, 57.43)` — Photo5 |
| `Picture Slot (1)` | `(0, 50)` |
| `Picture Slot (2)` | `(166, 50)` |
| `Picture Slot (3)` | `(-160, -73)` |
| `Picture Slot (4)` | `(7, -73)` |
| `Picture Slot (5)` | `(158.47, -73)` — Photo6 |

`PicSlot` only stores the occupying `LPhotoCntrl`. It has empty `Start` and `Update` (`PicSlot.cs:12-21`).
Nothing else reads `PicSlot.photo`.

Drag uses the Event System. If `interactable`, `OnBeginDrag` clears the current slot, nudges by
`eventData.delta / lossyScale.x`, and raises the photo (`LPhotoCntrl.cs:40-54`). `OnDrag` keeps moving it
(`:57-63`). `OnEndDrag` picks the closest of the six slots by squared world distance, with no maximum
(`:65-96`). An empty closest slot takes the photo and snaps it. An occupied closest slot does nothing: the
photo stays where it was dropped, `currentSlot` is already null, and the old slot stays empty. Photo5 and
Photo6 cannot be dragged. `back` is assigned and never read.

There is no solve check, no solved flag, and no reader of dates or slot order. The padlock reads
`Photo1.numeral`–`Photo4.numeral` on the four `Item`s, not the wall layout (`Padlock.cs:46-49, 62-64`).
Dragging a photo moves the numeral with it and does not change the combination. `Lock` starts inactive, so
`Padlock.Start` runs on first open, after `PhotoController.Start` has assigned the four photos. `hub`
`Padlock` `Photo1`–`Photo4` start as `{fileID: 0}` (F08-12). The lock itself is documented below.

`Exit Button` hides `PhotoPuzzle` and calls `AllowPlayerMovementGA` on `Player2` (`hub` around lines
152642-152667). `PhotoPuzzle` is in `PlayerMovement.Canvases`, so opening it freezes movement until that
button. Close does not reset photo positions.

**How to read the numerals in Play Mode, from this file.** Collect Photo 2 from DiningRoom, Photo 3 from
LivingRoom, Photo 4 from the Library, and Photo 5 from the F1 hub workbench. Press `E` at `New Photo Frame`
in `LivingRoom`. Read the four roman numerals on the draggable photos (UI Photo1–4). Those four strings, in
that UI order, are the padlock combination. Dates are labels only. Photo5 and Photo6 stay put and do not show
numerals. Drag is optional. Close with `Exit Button`. Then open `Door(HubToWestHall)` and enter the four
numerals (T-214).

**Readers of the wall.** `Padlock` is the only reader of the shuffled numerals. No door, ending, or inventory
check reads slot occupancy or dates. `PhotoPuzzleOpenerGA.SolvedPuzzle` means the wall has been opened, not
that anything was arranged.

### Padlock (`Padlock`, `LockControl`, `Lock` canvas)

The lock is the root `Lock` canvas: Screen Space Overlay, sorting order 0, scaler 1280×720, GraphicRaycaster
on, Animator `Lock.controller`, and starts inactive (`hub` fileID `1628193632`). Children are `Loop` (the
shackle sprite), `PadLockBody`, `Exit`, and inactive `Text` labelled `Solved!`. `Padlock` sits on
`PadLockBody`. `hub` wiring: `doorTeleportControl` = `DoorTeleport` on `Door(HubToWestHall)`; `lock1`–`lock4`
= `1stRotor`–`4thRotor`; `doors` = the disabled `roomCntrl` on that same door; `Photo1`–`Photo4` start
unassigned; `isSolved` = the `Solved!` text; `lockAnim` = the `Lock` Animator. `solved` starts 0.

`Door(HubToWestHall)` is on `F2HubRoom`. It has a trigger `CircleCollider2D` radius 0.485, `DoorTeleport`
with `RomanNumeralLocker` 1, empty `Key`, destination `EntPoint(HubWh)`, and `GameActionTrigger` with
`bAutoTrigger` 1. Walking into the trigger calls `DoorTeleport.Action`. While `RomanNumeralLocker` is true,
that method shows `Lock` and returns without teleporting (`DoorTeleport.cs:24-27`). The other three `hub`
`DoorTeleport`s have `RomanNumeralLocker` 0. `Door(WestHallToHub)` is an unlocked auto `roomCntrl` back to
the floor-2 hub.

`Lock` is in `PlayerMovement.Canvases` (`hub` around line 112361). While it is active, `PlayerMovement.Update`
sets `canMove` false (`PlayerMovement.cs:68-77`). `resetState` does not restore `canMove`
(`PlayerMovement.cs:190-197`). Close is what sets it true again.

Because `Lock` starts inactive, `Padlock.Start` and each `LockControl.Start` run on the first open.
`PhotoControllerHolder` starts active, so `PhotoController.Start` has already written `padlock.Photo1`–
`Photo4` at scene load (`PhotoController.cs:77-96`). `Padlock.Start` then copies those four `Item.numeral`
strings into `pass1`–`pass4` and looks up `AudioManager` with `FindObjectOfType` (`Padlock.cs:43-50`).
`pass1`–`pass4` are never read again. `CheckAnswer` compares the live `Item.numeral` values
(`Padlock.cs:62-64`).

Each rotor is a `LockControl` with `numeral` `I` and three child Images `Left`, `Center`, and `Right`.
Those Images start with sprite `{fileID: 0}` and `raycastTarget` 1. The rotor object itself has no Graphic.
A click hits a child Image and bubbles to `LockControl.OnPointerClick`. `Start` paints left `X`, centre `I`,
right `II` (`LockControl.cs:44-50`). Right click calls `UpdateNumeral`, which steps the centre down
(`I` → `X` → `IX` …). Any other button, including left and middle, calls `UpdateNumeralReverse`, which
steps the centre up (`I` → `II` → `III` …) (`:52-67, 69-200`). Each successful click plays `Lock Turn` if
`manager` is set. Clicks still work after a solve; nothing disables `LockControl`.

`Padlock.Update` calls `CheckAnswer` every frame while `Lock` is active (`Padlock.cs:53-56`). A match
requires `solved` false and all four rotor strings equal to `Photo1.numeral`–`Photo4.numeral` in that UI
order. PhotoController picks four unique values from `I`–`X`, so a rotor whose answer is `I` already
matches at open. On a match the script sets `doors[0].locked` false, sets `solved`, clears
`RomanNumeralLocker`, fires Animator trigger `unlock`, and plays `Success` (`:59-75`). It does not hide
`Lock`, does not activate `isSolved`, and does not restore movement. `Lock.controller` default state is
`PadlockClosed`; `unlock` moves to `PadlockOpen`, which rotates `Loop` and `PadLockBody`. The Animator has
`KeepAnimatorControllerStateOnDisable` 0, so hiding `Lock` returns it to `PadlockClosed`. After a solve the
door no longer opens `Lock`.

Nothing else reads `Padlock.solved`. The live unlock is `RomanNumeralLocker`. The `doors` entry is a
disabled `roomCntrl` (`m_Enabled: 0`, `locked: 1`); writing `locked` on it does not open the door.

`Exit` is a Button whose Image is disabled (`m_Enabled: 0`). Child `Text` still says `Exit`, stays enabled,
and has `raycastTarget` 1, so a click on the word can reach the Button. `onClick` hides `Lock`, shows
`Message Padlock Hint`, and calls `AllowPlayerMovementGA` on `Player2` (`hub` around lines 84801-84838).
`Message Padlock Hint` is a child of inactive `Pocketwatch Puzzle`, starts inactive, and has `instaPlay` 1
and `playOnlyOnce` 1. `sendMessage.Awake` runs only when the object becomes active in the hierarchy
(`sendMessage.cs:17-21`). Showing a child under an inactive parent does not play that hint. Rotor positions
survive a close because `Lock` is only deactivated. Re-entering the door trigger shows `Lock` again until
the combination matches.

After a solve the player is still inside the door trigger, and `Lock` is still up, so movement stays frozen
until `Exit`. `GameActionTrigger` fires `DoorTeleport.Action` on enter only (`GameActionTrigger.cs:22-28`).
After `Exit`, the player must leave the trigger and walk in again. The second enter finds
`RomanNumeralLocker` false and empty `Key`, then teleports to `EntPoint(HubWh)`.

`LockUnlock.cs` is a distance/`E` door toggle with its own `UniversalControls`. T-218 GUID search found
no attachment. Unused `LockTest.unity` has a `Padlock` with empty serialized fields, and no `LockUnlock`.

**How to open and solve it in Play Mode, from this file.** Reach `F2HubRoom` and walk into
`Door(HubToWestHall)`. `Lock` should appear and movement should stop. Read UI Photo1–4 numerals on the
photo wall (T-215). Left-click a rotor to step that numeral up; right-click to step it down. Match
`1stRotor` to Photo1, `2ndRotor` to Photo2, `3rdRotor` to Photo3, `4thRotor` to Photo4. The shackle should
open and `Success` should play. Click `Exit`. Walk out of the doorway and back in. The player should
teleport to floor-2 `WestHallway`. Confirm the first open does not throw (F08-12) and that `Exit` can be
clicked (F08-55).

**Readers of the lock.** `DoorTeleport` on `Door(HubToWestHall)` reads `RomanNumeralLocker`. No inventory,
ending, or clock check reads `Padlock.solved`. The photo wall writes the four `Item`s the lock compares.

### Skull statues (`Turn1GA`–`Turn4GA`, `UpdatePillarStage`, `SkullEnd`, `pillarCntrl`)

The puzzle is four world skulls in floor-3 `StatueRoom` (`roomName: StatueRoom`, `floorNum` 3). They sit
under `SkullPuzObjects`. There is no puzzle canvas and no item gate. `PlayerMovement.Canvases` does not
list these skulls, so the player can walk while turning them.

**How to reach the room, from scene wiring.** Mend `Fixed_Ladder` from `BrokenLadder_A` and
`BrokenLadder_B`. Use `LadderToF3` in floor-2 `LadderRoom`. Its `DoorTeleport` needs `Fixed_Ladder`,
consumes it, and teleports to `F2LadderPoint` under floor-3 `WestHallway` (`hub` `LadderToF3`). T-119
already changed `CheckKey` so that unlock no longer throws; Play Mode is still VERIFY. From that
`WestHallway`, auto door `Door(WHToMBedroom)` goes to `EntPoint(WhMBe)` on `Door(MBedToWHall)`, which is
a child of `StatueRoom`. The return door is `Door(MBedToWHall)` to `EntPoint(MBeWh)`. Both doors are
unlocked auto `roomCntrl`s. Floor-3 `MasterBedroom` holds CrucifixB and is on the same floor.

**The four skulls.** Each is tagged `Interactible`, starts active, and has an Animator on
`Skull turning.controller`, a trigger `CircleCollider2D` radius 0.29 with offset `(0, -0.41)`, and one
`GameActionTrigger` with `bAutoTrigger` 0. `E` runs that skull's turn action, then `UpdatePillarStage`.
There is no separate prompt trigger on the skulls. Local positions under `SkullPuzObjects`:

| Object | Role | Local position | Turn action | Skulls that move |
|---|---|---|---|---|
| `Skull top left 1` | skull 1; also holds `UpdatePillarStage`, `SkullEnd`, `pillarCntrl` | `(-0.88, 0.66)` | `Turn1GA` | 1 |
| `Skull top right 2` | skull 2 | `(0.82, 0.66)` | `Turn2GA` | 2 and 4 |
| `Skull bot left 3` | skull 3 | `(-0.88, -0.29)` | `Turn3GA` | 1 and 4 |
| `Skull bot right 4` | skull 4 | `(0.82, -0.29)` | `Turn4GA` | 1, 3, and 4 |

Those collider centres are about 1.70 apart across and 0.95 apart down, so the four triggers do not
overlap. Each turn adds 1 to the listed `SkullPosition` values and wraps 4 back to 0
(`Turn1GA.cs:11-18`, `Turn2GA.cs:13-26`, `Turn3GA.cs:12-26`, `Turn4GA.cs:14-33`). Turns do nothing once
`stg3` is true. All four positions start at 0. Each turn writes `SkullPosition` on the Animators it
moved. No turn plays a sound.

**Stage check.** `UpdatePillarStage.Action` runs after every successful turn, and only while `stg3` is
false. The three layouts must be reached in order:

| Stage | Required `(1, 2, 3, 4)` | What happens |
|---|---|---|
| start | `(0, 0, 0, 0)` | four pillars show `Pillar.png` |
| 1 | `(2, 0, 2, 0)` | `stg1`; pillars become `Pillar1.png`; `Candle2` then `Candle1` `Execute` |
| 2 | `(1, 1, 3, 3)`, and `stg1` | `stg2`; pillars become `Pillar2.png`; `Candle2` then `Candle3` `Execute` |
| 3 | `(0, 2, 0, 2)`, and `stg1` and `stg2` | `stg3`; pillars become `Pillar3.png`; `Candle3` `Execute`; `SkullEnd.OpenLeftEnding`; `Message FinishPuzzle` |

A later layout reached before its stage flag does nothing. The player can keep turning and return to
the needed layout. One solution from the start, counting presses: skull 1 twice, skull 3 twice, skull 4
twice for stage 1; then each skull once for stage 2; then each skull once again for stage 3. Other
press counts that land on the same layout also work, because each skull has four facings.

**Candles.** `Candle1`, `Candle2`, and `Candle3` on `UpdatePillarStage` are the press
`GameActionTrigger`s on `Candle Left`, `Candle Mid`, and `Candle Right` in `StatueRoom`. Each of those
three `Candle.prefab` instances has `SkullCandle` 1, `EternalLight` 0, and its Flame collider disabled,
so the player cannot toggle them with `E`. `LightCandleGA.Action` lights a candle when `lightOn` is
false and turns it off when `lightOn` is true (`LightCandleGA.cs:18-47`). `SkullCandle` is never read.
`Candle Left` starts lit (`lightOn` 1, Flicker / light effect / mask active). `Candle Mid` and
`Candle Right` start dark. Because `Execute` toggles:

| Moment | Left | Mid | Right |
|---|---|---|---|
| start | on | off | off |
| after stage 1 | off | on | off |
| after stage 2 | off | off | on |
| after stage 3 | off | off | off |

**Solve reward.** `SkullEnd` is on skull 1. `OpenLeftEnding` appends
`Some sort of noise eminated from the Library - What could it be?` to the journal, swaps the Library
sprite to `Library_Room_Update.png`, and activates world `Diamond` (`SkullEnd.cs:18-23`). `Diamond` is
a child of floor-1 `Library`, tagged `Interactible`, and starts inactive. `UpdatePillarStage` then
calls `TriggerMessage` on `StatueRoom/Message FinishPuzzle`: "It was done. I heard a sound coming from
the first floor as if the old furniture squealed and moved. I went to check right away."
`TriggerMessage` ignores `playOnlyOnce` (F04 / T-112). After stage 3 the skulls stay locked. Nothing
resets `stg1`–`stg3`.

**Hints that never open.** Root canvas `SkullRiddleCanvas` starts inactive, with local scale 0.
Children `Riddle1`, `Riddle2`, and `Riddle3` also start inactive. Their texts describe facing the
light, north fire / south looking down, and hunting in darkness. The canvas `Button` only hides those
children and the canvas. No script and no other `hub` call activates the canvas or a riddle.
`CursorControl.UIs` lists `SkullRiddleCanvas`. `'Message Enter Statue room '` does not play for the
player (F04-14 / T-128).

**Animator.** All four skulls use `Skull turning.controller`. The scene sprite is the last frame of
`SkullPos0`. Default state is `Skull rotation`, whose clip is `SkullPos1`. `SkullPos0` leaves for
`SkullPos1` when `SkullPosition == 0` with no exit time. Whether each integer 0–3 shows a distinct
facing needs Play Mode (F08-71).

**How to solve it in Play Mode, from this file.** Reach floor 3 with `Fixed_Ladder`. Enter
`StatueRoom` from floor-3 `WestHallway`. Stand at one skull and press `E`. Confirm that skull, and any
coupled skulls, change facing, and that a second press turns again. Reach `(2, 0, 2, 0)`, then
`(1, 1, 3, 3)`, then `(0, 2, 0, 2)`. After each stage, write down the three statue-room candles and
the four pillar sprites. After stage 3, confirm the skulls no longer turn, the finish line plays, the
Library sprite changes, and Library `Diamond` is active. Confirm whether any riddle appears. Then take
the diamond in the Library (F09).

**Readers of the solve.** `DiamondCntrl` reads the active Library `Diamond`. `AltarCntrl` reads
`leftSide`. No inventory or clock check reads `stg1`–`stg3`. T-146 owns `leftSide` being set before
the diamond is taken.

### Scavenger hunt (`HuntCheckSolved`, `GearRotation`)

The hunt is a timed three-gear panel. Trap enable, Dining, and the missing player check live in F07.
This section is the panel, the gears, and what a solve or a fail does.

**When traps appear.** `clockCntrl` on `Player2` sets `TrapControl` active when `Clock >= 1680`
(`clockCntrl.cs:161-168`; `hub` `TrapTime: 1680`). `TrapController.Awake` collects tagged `Beartrap`
objects, hides them, and hides `TrapControl` (`TrapController.cs:57-65`). The first `Update` after
enable turns the collected traps on. `DeactivateTraps` hides that list and zeros `wait`. After about
120 s, inactive collected traps turn on again (F07-16). `Beartrap Dining` starts inactive, so it never
joins the list (F07-14 / T-141). `ActivateBeartrap.OnTriggerEnter2D` has no player check (F07-15).

**The 13 `hub` traps.** Each has tag `Beartrap`, a trigger `BoxCollider2D`, and `ActivateBeartrap`
pointing at `AnswerCheck` and `BeartrapPuzzle`.

| Trap | Parent object | `roomName` / floor | Starts |
|---|---|---|---|
| `Beartrap LivRoom` | `LivingRoom` | LivingRoom / 1 | active |
| `Beartrap Kitchen` | `KitchenRoom ` | Kitchen / 1 | active |
| `Beartrap Collection` | `CollectionsRoom ` | Collections / 1 | active |
| `Beartrap Hall` | `Hallway` | Hallway / 1 | active |
| `Beartrap Dining` | `DiningRoom ` | DiningRoom / 1 | inactive |
| `Beartrap B1` | `NEBedroom1` | NEBedroom / 2 | active |
| `Beartrap B2` | `NEBedroom2` | NEBathroom / 2 | active |
| `Beartrap B3` | `NEBedroom3` | SEBedroom / 2 | active |
| `Beartrap Child's` | `Child'sRoom` | Child's Room / 2 | active |
| `Beartrap SE` | `RoomBeforeHallway` | SEBathroom / 2 | active |
| `Beartrap Hub2` | `F2HubRoom` | F2HubRoom / 2 | active |
| `Beartrap 3FHallway Left` | floor-3 `WestHallway` | WestHallway / 3 | active |
| `Beartrap 3FHallway right` | `EastHallway` | EastHallway / 3 | active |

A step-in calls `HuntCheckSolved.Activate(Puzzle, this.gameObject)`, then `RestartingPuzzle`
(`ActivateBeartrap.cs:12-18`). `CanTrigger` starts true. A solve calls `ChangeTrigger(false, broken)`
on that one trap, which swaps the sprite and stops that trap from opening again
(`HuntCheckSolved.cs:107-109`; `ActivateBeartrap.cs:21-26`).

**Panel.** `BeartrapPuzzle` is a Screen Space Camera canvas on `Main Camera`, sorting order 5, scaler
1920×1080, and starts inactive (`hub` fileID `383886580`). Children: `Gear1`, `Gear2`, `Gear3`,
`Answer1`–`Answer3` (texts start `"1"`), `AnswerCheck`, `SolvedText` (`Puzzle Solved!`, Text component
`m_Enabled: 0`), `Timer` (starts `0:00`), inactive `Door`, `ExitButton`, `AnswerButton`, and world
sprite `Trap`. `AnswerCheck` holds `HuntCheckSolved`. Because the canvas starts inactive, `Awake` and
`Start` wait until the first `SetActive(true)`.

`hub` `HuntCheckSolved` fields: `Player` and `playermovement` are `Player2`; `TP` is
`BasementMainRoom/HunterTPPoint`; `basement` is `BasementMainRoom`; `TrapCtrl` is `Player2/TrapControl`;
`Gear1`–`Gear3` and the three answer texts are the panel children; `Solved` and `SolvedText` are both
`SolvedText`; `TimerText` is `Timer`; `JumpscareCanvas` is root `Jumpscare`; `broken` is assigned;
`SoundTrack` is `Player2`'s `FloorAudioController`; `isTutorial` 0; `timercheck` 1; `plyinv`,
`NeedKeyMessage`, `enterTheHouse`, and `KeyPopUp` are unassigned. `ST_Cntrl.huntTrap` points at
`AnswerCheck` and is never read (`ST_Cntrl.cs:9`).

**First open and `Awake`.** `Activate` sets `BeartrapPuzzle` active (`HuntCheckSolved.cs:158`). That
runs `AnswerCheck.Awake`. `Awake` finds `Timer`, `ExitButton`, `SolvedText`, and `BeartrapPuzzle`.
`GameObject.Find("Jumpscare")` misses because `Jumpscare` starts inactive, so the else branch shows
`ExitButton`. The last line hides `BeartrapPuzzle` again (`:74-91`). `SetActive(true)` therefore ends
with the canvas inactive. `Start` does not run while the object stays inactive. The trap still calls
`RestartingPuzzle`, which can run on the inactive component and writes the three answer texts.
`Activate` still calls `StopSoundTrack` and `Play("Hunter")` (`:169-172`). A later trap can
`SetActive(true)` again; `Awake` does not run twice, so that later open can stay up. Confirm the first
open in Play Mode (F08-76).

**Answers and the timer.** `RestartingPuzzle` calls `SetSolveToFalse`, rolls each answer with
`Random.Range(0, 5)` (0–4), and rerolls only while all three are equal (`:177-188`). Two matching
answers are allowed. Displayed texts are answer+1, so 1–5 (`:190-196`). If `TrapCtrl.triggered` is 0,
the timer is set to 15 s, then `triggered` increments (`:204-209`). Later calls leave a timer that is
still above 1. `SetSolveToFalse` sets `solved` and `lost` false and, outside the tutorial, sets
`timeractive` and `timercheck` true (`:130-138`). The serialized `timer` default is 10; the 15 s value
comes from `RestartingPuzzle`.

`Update` counts down only while `!lost && !solved && timercheck && timeractive` (`:221-226`). It writes
the remaining time to two decimals, hides `ExitButton`, and at `timer <= 0` runs the fail path.

**Gears.** Each gear is a UI-layer sprite with `GearRotation`, a non-trigger `CircleCollider2D`, and
start `movement` 0. Scale is about 290.75. Anchors: `Gear1` (−50, −173), `Gear2` (48, −353), `Gear3`
(149, −174). Right click (`GetMouseButtonUp(1)`) increments `movement`; left click decrements. Both
wrap 0–5 and LeanTween to 0°, 60°, 120°, 180°, 240°, or 300° in 0.3 s, then play `Gear Turn`
(`GearRotation.cs:26-39`). `UniversalControls` is created in `Awake` and disabled in `OnDisable`, and
is never read. `RestartingPuzzle` does not reset `movement` or the sprite rotation. Slot 5 is reachable
and is never an answer, because answers stop at 4. `Main Camera` has URP and Cinemachine components and
no `Physics2DRaycaster`. Whether a click turns a gear needs Play Mode (F08-84), same class of check as
F08-41.

**Answer button.** `AnswerButton` `onClick` calls `checkAnswer`, then `SetSolveToFalse` (`hub` around
lines 131946-131972). `checkAnswer` succeeds when the three `movement` values equal the three answers
and `!lost` (`:95-97`). Success sets the timer to 15, shows `ExitButton`, sets `solved`, activates
`SolvedText`, hides `BeartrapPuzzle`, and plays `Success`. Outside the tutorial it disables the trap
that opened the panel, stops `Hunter`, clears `StopALL`, and calls `CheckFloor` (`:100-113`). Hiding
the canvas means `Puzzle Solved!` does not stay on screen, and that Text component is disabled anyway.
The following `SetSolveToFalse` clears `solved` (`:130-133`). The next live trap can open the hunt
again. Other traps stay active; only the trap that opened this attempt is disabled, and only if
`checkAnswer` saw a match before `solved` was cleared.

**Exit.** `ExitButton` `onClick` calls `ExitPuzzle`, then `SetSolveToFalse` (`hub` around lines
105935-105960). `ExitPuzzle` calls `TrapCtrl.DeactivateTraps`, `RestartingPuzzle`, and hides the canvas
(`:140-148`). It does not clear `StopALL` (F10-16 / T-152). Solve and timeout do restore floor music.
`BeartrapPuzzle` is not in `PlayerMovement.Canvases` (`hub` around line 112357), so the player can walk
while the timer is running.

**Fail.** At timeout, outside the tutorial, `Update` stops `Hunter`, restores floor music, shows
`ExitButton`, sets `lost`, activates `Jumpscare`, moves `Player2` to `HunterTPPoint`, sets `myRoom` to
`BasementMainRoom`, re-enables `playermovement`, hides the canvas, and calls `RestartingPuzzle`
(`:227-245`). `RestartingPuzzle` immediately clears `lost`. `DeactivateTraps` on this path is commented
out, so the other traps stay live. `Jumpscare` is a Screen Space Overlay canvas with `JumpscareCtrl`,
a `VideoPlayer` (`PlayOnAwake` 1, no loop) targeting `Main Camera`. `JumpscareCtrl` hides the object
after 3 s (`JumpscareCtrl.cs:17-24`). The serialized `JumpscareCanvas` reference is what timeout uses;
`Awake` does not replace it when `Find` misses.

**Tutorial branch (`StartScene`, disabled in the build, Q-03).** `StartScene` `HuntCheckSolved` has
`isTutorial` 1, `timercheck` 0, null `TP` / `TrapCtrl` / `basement` / `SoundTrack` / `JumpscareCanvas`,
and assigned `enterTheHouse`, `KeyPopUp`, `NeedKeyMessage`, and `plyinv`. `Update` forces `timer` to 0
and skips the fail teleport (`:218-219, 229-241`). Solve does not touch traps or floor music. If the
journal lacks `enterTheHouse.key`, it shows `KeyPopUp`; otherwise it calls `TryToEnter`
(`:116-126`). `EnterTheHouse` opens `BTPuzzle` from the front door. Inactive `BearTrap` still has
`ActivateBeartrap`. Full tutorial wiring is in the T-218 section below. Do not decide Q-03 here.

**How to solve it in Play Mode, from this file.** Set `Clock` to 1680 and wait until a trap is
visible. Step on one trap. Write down whether `BeartrapPuzzle` stays open, whether `Hunter` plays, and
whether floor music stops. If the panel stays closed, step on a second trap. Read `Answer1`–`Answer3`.
Left-click and right-click each gear and write down whether it turns. Match each gear's slot to
displayed number − 1 (slot 0 is the start facing). Press `AnswerButton`. Write down whether the panel
closes, whether that trap's sprite changes, and whether a later trap opens the hunt again. On a fresh
attempt, press `ExitButton` without solving and listen for floor music (T-152). On another attempt, let
the timer reach 0 and confirm `Jumpscare`, the basement teleport, and whether traps stay live. Walk
while the panel is open.

**Readers of the solve.** Nothing outside this puzzle reads `HuntCheckSolved.solved` in `hub`.
`EnterTheHouse` reads it only in disabled `StartScene`. The hunt is not on the ending path.

### Leftover and unused openers

`PuzzleOpenerScript` is a distance/`E` toggle written for the slot inventory. In `hub` it lives on inactive
`Photo Frame`, so none of its `Update` runs. Its photo-intro fields still point at unused message objects
(F04-15). `havePhoto` and `allPhotoFounds` are written only by unused `PhotoPuzzle.cs`. The live photo
opener is `PhotoPuzzleOpenerGA` on `New Photo Frame`.

### Unused scripts (`riddleOpener`, `mover`, `PhotoPuzzle`, `photoTracker`, `LockUnlock`)

T-218 read each file from top to bottom and searched every scene and asset by GUID on 2026-12-23. None of
these five is attached. No other project script names the class. Deletion waits for T-306 and a fresh GUID
check that day. Do not decide Q-03 or Q-06 here.

`riddleOpener` builds `UniversalControls` in `Awake` and disables them in `OnDisable`. Each `Update`, if
`player` is within 0.45, `E` shows `riddleCanv` and `riddle` (`riddleOpener.cs:29-41`). Nothing hides those
objects. `Listener` and `interactKey` are serialized and never read. A missing `player` would throw on the
distance line.

`mover` is an empty `MonoBehaviour`. The whole A* patrol body, including `Start`, `FixedUpdate`, and the
`Pathfinding` using, sits inside a block comment (`mover.cs:7-104`). Live creep patrol is F07.

`PhotoPuzzle` is marked `// no longer needed`. The only live method is `StartPhotoPuzzle`
(`PhotoPuzzle.cs:31-45`). Nothing calls it. If it ran, it would activate each `LPhotoCntrl` in `photos`,
`Find("Photo Frame")`, and set that object's `PuzzleOpenerScript.havePhoto` true. `GameObject.Find` skips
inactive objects, and `hub` `Photo Frame` starts inactive, so the find would return null and
`GetComponent` would throw. The loop also `RemoveAt(i)` while `i` advances, so it skips every other entry.
The old `Start` and `Update` that hid photos and consumed inventory items are commented out.

`photoTracker.Update` waits until every object in `photos` is active, then writes
`"\n -The photos appear to have some order to them, what could it be?"` once through `taskManager`
(`photoTracker.cs:16-34`). An empty list would count as all active and write the line on the first frame.
The live photo wall does not use this script (T-215).

`LockUnlock` is a second door lock, separate from `Padlock`. `Awake` builds `UniversalControls`. Each
`Update` measures `Vector3.Distance` to `player`. Inside 0.6 it writes `textBox` and, on `E`, unlocks or
re-locks (`LockUnlock.cs:36-90`). If `hasKey` is true, unlock also needs `haveKey`; this script never sets
`haveKey`. After 5 s the text clears (`:93-101`). It never opens or closes a door collider. `hub` uses
`Padlock` and `DoorTeleport` instead (T-214).

### Tutorial front door (`StartScene`, disabled in the build, Q-03)

`StartScene` is listed in the build and disabled (`EditorBuildSettings` enabled 0). Playing it in the
editor is the only way this path runs. `FrontDoor` is tag `Interactible`, local position about
`(0.814, -0.063)`, with `EnterTheHouse`, a disabled trigger `CircleCollider2D`, and an enabled trigger
`BoxCollider2D`. `EnterTheHouse` ignores those colliders and uses distance 0.5 to `player`
(`EnterTheHouse.cs:32, 54-62`).

`E` calls `TryToEnter` (`:59-62`). Four branches (`:65-91`):

| Hunt solved | Journal holds `Key (Tuitorial Room)` | What happens |
|---|---|---|
| no | no | `BTPuzzle` (`BeartrapPuzzle`) shown; `hintMessage` `Need Key Message` plays |
| no | yes | `BTPuzzle` shown; no hint |
| yes | no | `hint2Message` `Key Hint 2` plays; `Dark Key Sprite` shown |
| yes | yes | `Enterthehouse`: fade, additive load of `Main_Menu_Alpha_(options)`, unload `StartScene` |

`Need Key Message` lines: `"The front of the house was as welcoming as a cemetery."` then
`"I remember the front door was locked. The key, I found in one of the corpses in the front of the house."`
`playOnlyOnce` 0, `destroyMessage` 1. `Key Hint 2` repeats the second line only, `destroyMessage` 0.
Both use `TriggerMessage`, which ignores play-once (F04-01, T-112).

`GetlockSolved` copies `EntrancePuzzle.solved` into `lockSolved` and never clears that latch
(`:92-97`). `StartScene` `AnswerButton` calls only `checkAnswer`, so a match leaves `solved` true.
`hub` `AnswerButton` also calls `SetSolveToFalse` (F08-77); this scene does not.

`Enterthehouse` starts `LoadYourAsyncScene` (`:104-126`): show `Fade`, set `fadeOut`, wait
`GetCurrentAnimatorStateInfo(0).length` with no extra frame for the trigger to take, load
`sceneName` (`Main_Menu_Alpha_(options)`) additively, then unload the current scene. The shipped flow
starts at the menu and loads `hub` (F09). This tutorial would return to the menu, not enter the mansion.
`Start` finds `AudioManager` and never uses it. `Listener` is assigned and never read.

`GiveKey` on active `DeadGuy` grants the same key asset on `E` within 0.6, shows `Key Sprite`,
`UseInventory`, and inactive `DeadGuy But black and white`, and plays `"Key pickup"`
(`GiveKey.cs:46-58`). Each press calls `AddItem` again. The key asset `ItemName` is empty
(`Key (Tuitorial Room).asset`). The copy of `GiveKey` on `DeadGuy But black and white` is disabled and
has empty popup fields. `GiveKey` is group D in BASELINE section 7; T-218 read it only as the key source
for `EnterTheHouse`.

`FrontDoorPuzzle` sits on inactive `BearTrap` with the component disabled. `Update` is empty
(`FrontDoorPuzzle.cs:10-13`). `AnswerCheck` and `Puzzle` duplicate the live `ActivateBeartrap` on the
same object. `BearTrap` starts inactive, so stepping cannot open the hunt. The door opens
`BeartrapPuzzle` instead.

`StartScene` `HuntCheckSolved` is `isTutorial` 1, `timercheck` 0, null `TP` / `TrapCtrl` / `basement` /
`SoundTrack` / `JumpscareCanvas`, and assigned `enterTheHouse`, `KeyPopUp` (`Dark Key Sprite`, starts
inactive), `NeedKeyMessage`, and `plyinv`. `BeartrapPuzzle` starts inactive. `AnswerCheck` is its child,
so the first `SetActive(true)` runs `Awake`, which finds `BeartrapPuzzle` and hides it again
(`HuntCheckSolved.cs:74-91`), the same first-open hide as F08-76. There is no `Jumpscare` object, so
`Awake` takes the else branch and shows `ExitButton`. `Update` forces `timer` to 0 and, because
`timercheck` is 0, never runs the fail teleport (`:218-226`). Solve does not touch traps or floor music.
Without the key it shows `Dark Key Sprite`; with the key it calls `TryToEnter` (`:116-126`).
`ExitPuzzle` hides the canvas and, in the tutorial, skips `RestartingPuzzle` (`:140-148`).
`StartScene` `AnswerButton` does not call `SetSolveToFalse`. `ExitButton` calls only `ExitPuzzle`.

**How to walk it in Play Mode, from this file, only if Q-03 keeps the scene.** Open `StartScene` and
enter Play Mode. Press `E` at `FrontDoor` and write down whether `BeartrapPuzzle` stays open. If it
closes, open it again. Match the three gears and press `AnswerButton` with no key: write down whether
`Dark Key Sprite` appears. Take the key from `DeadGuy`, solve or re-enter, and confirm the fade loads
the main menu. Do not treat a skip of this scene as a shipped-game failure.

### Amulet (`BackImage`, `Combination`; test scene only, Q-06)

The puzzle lives only in unused `Test Scenes/Amulet/Amulet Scene.unity`. Three UI-layer stars sit under
`Canvas` (Screen Space Camera, `Main Camera`, plane distance 100): `Back` (`bigStar`, circle radius
2.715), `Middle` (`medStar`, 1.875), and `Front` (`smallStar`, 0.935). Each has `BackImage`, a
`SpriteRenderer`, and a non-trigger `CircleCollider2D`. All three start `StarLocation` 0 and point
`combination` at `Combination Holder`.

`BackImage.OnMouseOver` turns on `UI.OtherSelect` (right) by +1 and `UI.Select` (left) by −1, wraps 0–3,
LeanTweens `rotateZ` to 0°, 90°, 180°, or 270° in 1 s, and calls `combine.callImage`
(`BackImage.cs:28-55`). `Start` caches `Combination` from the assigned object (`:23-26`). A missing
`combination` throws on the first hover click. `Main Camera` is perspective, at about
`(661.42, 337.1, 23.76)`, with URP additional camera data and no `Physics2DRaycaster`. Whether a click
hits a star needs Play Mode (F08-102).

`Combination.Start` sets every one of the 24 `Image`s to alpha 0.1 (`Combination.cs:68-99`).
`callImage` reads the three `StarLocation`s and shows one symbol per star only when that symbol's
`*V` flag is true (`:101-108, 171-400`). Mapping:

| Star | 0 | 1 | 2 | 3 |
|---|---|---|---|---|
| Back | Player1 | Blind1 | Watcher1 | Hunter1 |
| Middle | Watcher2 | Hunter2 | Blind2 | Player2 |
| Front | Watcher3 | Player3 | Blind3 | Hunter3 |

A shown symbol uses alpha 1; a hidden one uses 0.1 (`:403-417`). All twelve `*V` flags start 0 in the
scene. `revelImage` is the only writer of those flags (`:110-167`). Nothing in any scene or script calls
`revelImage`; the only mention is a comment in `BackImage`. Blind cases are spelled `"Bind1"`,
`"Bind2"`, and `"Bind3"`. `callImage` ends with the comment `//test if that is the correct answer` and
does not test. There is no solved flag, door, item, or ending read. Spinning the stars in the current
scene cannot reveal a symbol.

**How to walk it in Play Mode, from this file, only if Q-06 keeps the scene.** Open `Amulet Scene` and
enter Play Mode. Hover each star, left-click and right-click, and write down whether it turns and
whether any symbol appears. Confirm `Combination.Start` does not throw.

**Readers.** Nothing in `hub` or the other build scenes reads `BackImage` or `Combination`. The drawing
puzzle's four door symbols are a separate leftover (T-212).

### First-pass dependency table

This table is enough to see the order. Solve rules, fail states, and close buttons belong to the per-puzzle
audits. Item locations are from F03.

| Step | Needs | Grants or unlocks | Read by |
|---|---|---|---|
| Collect Coin1–4 | NWBedroom, SWBathroom, LadderRoom, Child'sRoom chests | coins in the journal | `PuzzleOpenerGA` |
| Open and solve coin table | four coins; floor-2 `WestHallway` reachable | `BrokenLadder_B` via `TableManager.SendItem(2, 1)` (`TableManager.cs:277, 309`) | journal; later ladder mend |
| Collect Photo 2–5 | DiningRoom, LivingRoom, Library chests; F1 hub workbench | photos in the journal | `PhotoPuzzleOpenerGA` |
| Open photo wall | photos 2–5 | wall shows four shuffled photos with dates and numerals; drag does not change the lock | `Padlock` reads Photo 1–4 `numeral` |
| Solve padlock | numerals from the four wall photos | `Door(HubToWestHall).RomanNumeralLocker = false`; `Lock` stays up until `Exit` | west-hall `DoorTeleport` |
| Mend `Fixed_Ladder` | `BrokenLadder_A` (F2 workbench) + `BrokenLadder_B` | `Fixed_Ladder` | `DoorTeleport` on `LadderToF3` |
| Reach floor 3 | `Fixed_Ladder` on `LadderToF3` in floor-2 `LadderRoom` | lands at `F2LadderPoint` in floor-3 `WestHallway`. T-119 code no longer throws; Play Mode still VERIFY | skull statues, diamond |
| Solve skull statues | three ordered layouts: `(2,0,2,0)`, then `(1,1,3,3)`, then `(0,2,0,2)` | `SkullEnd.OpenLeftEnding` activates Library `Diamond` (starts inactive), swaps the Library sprite, and writes a journal line | `DiamondCntrl` |
| Take the diamond | statue puzzle done | `PlayerMovement.leftSide = true` as soon as `Diamond` is active (`DiamondCntrl.cs:56`; F09-10) | `AltarCntrl` ending branch |
| Mend `Crucifix` | CrucifixA (NEBedroom1) + CrucifixB (MasterBedroom) | `Crucifix` | basement ending `Door` |
| Enter ending room | `Crucifix`; T-119 code no longer throws, Play Mode still VERIFY | `EndingRoom` | altar / diamond endings |
| Drawing / red book | reach `BasementMainRoom` and open `RedBook` | four door sprites (`drawingPuzzle.cs:210-260`); three curse effects (F05-15) | leftover `rightendingdoor` (component disabled, F03; checks Symbol 1–3 only); live `DoorTeleport` ignores the symbols; status effects |
| Pocket watch | midnight (`Clock >= 1680`); journal `Clock Puzzle` button (shown from 1680) | `WatchCtrl.solved`; HUD `Clock Base`; 1 AM / 2 AM lines | `clockCntrl` (F05-05). Scene gears, not the Gear 1–3 items (F03-18, T-115). Open path is F08-34 |
| Scavenger hunt | `Clock` 1680; step on a live trap | first open currently hides the panel in `Awake`; a later open can show three gears and a 15 s timer. A match disables that one trap. Fail shows `Jumpscare` and teleports to `BasementMainRoom/HunterTPPoint`. `AnswerButton` then clears `solved` | Nothing in `hub` reads `solved`. Not on the ending path |

Endings, from F09 and the ending-room scripts (full ending audit is T-209):

| Ending | Condition in the ending room | Puzzle steps that gate it |
|---|---|---|
| 1 "The Night Robber" | `DiamondCntrl.triggerEnding1` after taking the diamond | coins → ladder → floor 3 → skulls → diamond; then crucifix door |
| 2 "The Night Dweller" | altar with `leftSide` false (`AltarCntrl.cs:67-71`) | crucifix door; diamond not taken |
| 3 "The Night Cleanser" | altar with `leftSide` true (`AltarCntrl.cs:61-65`) | same as ending 1 through taking the diamond, then the altar |

The coin table sits in floor-2 `WestHallway`. Scene wiring puts the padlock on `Door(HubToWestHall)` from
`F2HubRoom`. Floor-3 `WestHallway` is a separate room and needs the ladder that the coin reward unlocks.
T-156 still confirms in Play Mode that no collider gap skips the padlock. The drawing-puzzle symbols were the
old key for `rightendingdoor`; that component is disabled, and the live ending door is the crucifix
`DoorTeleport` (F02, F03). The red book itself is in `BasementMainRoom` and is not on the path that unlocks
that door.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F08-01 | P1 | CODE | T-105 already replaced the two-second midnight window. `WatchCtrl` now hides HUD `Clock Base` when `Clock.Clock >= 1680` and shows it again when `pwcheck.solved` is true after `Clock > 1680`. Remaining watch defects are F08-34 to F08-42 and the empty-inventory gear grant (F03-18) | `WatchCtrl.cs:31-58`; F05 T-105 work log |
| F08-02 | P2 | CODE | `TableManager` is 1,123 lines (853 non-blank) in one class, the largest script in the project. It contains 16 `Debug.Log` strings; 14 are commented out and 2 live calls log an out-of-bounds `tablePosition` | `TableManager.cs`; count on 2026-12-23 |
| F08-03 | P2 | CODE | Three gear scripts share most of their code and differ mainly in which neighbours they turn | `RotationBigGear.cs`, `RotationMedGear.cs`, `RotationSmallGear.cs`; BASELINE section 8 |
| F08-04 | P2 | CODE | `GearRotation` still reads mouse buttons with `Input.GetMouseButtonUp` (3 hunt instances in `hub`). The `RotationBigGear` `Input.mousePosition` lines sit inside a comment block and do not run. Live watch gears read `UI.Select` and `UI.OtherSelect` | `GearRotation.cs:28, 34`; `RotationBigGear.cs:38, 50, 157-167` |
| F08-05 | P2 | CODE | `HuntCheckSolved` makes 10 live scene-wide lookups by name or type, four of them for `"BeartrapPuzzle"`. Two more `Find` calls sit in comments | `HuntCheckSolved.cs:77-91, 104, 148, 244`; commented `:214, 248` |
| F08-06 | P2 | CODE | `hub` has 128 `DrawPoint` objects. 16 are the live board: each has `PuzzleCntrl`, a trigger circle, and click handling. The other 112 are answer keys under off-screen `Answers`: no collider, `PuzzleCntrl` unassigned. Live points still log every `RedBookLine` overlap | GUID count 2026-12-23; `DrawPoint.cs:41-47`; `hub` `RedBook/Answers` anchored `x: 2587` |
| F08-07 | P3 | CODE | Nine of the 39 scripts are unused or tutorial-only, and four `Turn` actions are near copies. T-218 GUID search: `riddleOpener`, `mover`, `PhotoPuzzle`, `photoTracker`, and `LockUnlock` are unattached; `FrontDoorPuzzle` and `EnterTheHouse` only in disabled `StartScene`; `BackImage` and `Combination` only in the amulet test scene. T-216 confirmed `Turn1GA`–`Turn4GA`, `UpdatePillarStage`, `SkullEnd`, and `pillarCntrl` each once in `hub` | BASELINE sections 7 and 8; GUID search 2026-12-23 |
| F08-08 | P1 | CODE | `PuzzleOpenerGA.RecieveContainer` waits until `bRecieved` is true and never times out. `bRecieved` is never cleared. If the ID 1 container never answers, `E` on the coin table starts a coroutine that waits forever. A later press starts another. If a reply arrives with a null container, the next press skips the wait because `bRecieved` is already true and logs `"No container received."` again | `PuzzleOpenerGA.cs:32-56` |
| F08-09 | P2 | CODE | Both live openers play hints with `TriggerMessage`, which ignores `playOnlyOnce`. The first hint is marked play-once in `hub` and can still replay after the counter advances, and the last hint is written to replay | `PuzzleOpenerGA.cs:66`; `PhotoPuzzleOpenerGA.cs:34`; `sendMessage.cs:46-52`; `hub` hint objects `playOnlyOnce: 1`. Same cause as F04-01 / T-112 |
| F08-10 | P2 | CODE | `PhotoPuzzleOpenerGA` calls `containerItems.ContainsItem` and `RemoveItem` with no null check. `hub` currently assigns the journal, so this throws only if that field is cleared | `PhotoPuzzleOpenerGA.cs:26, 46-49`; `hub` `New Photo Frame` `containerItems` fileID `625909797` |
| F08-11 | P2 | CODE | `redbookOpener` shows the `RedBook` canvas and never hides it. `Exit` / `Close Book` is the close path: it hides the canvas, shows `Page1`, hides `Page3`, starts `Message Redbook Intro`, and calls `AllowPlayerMovementGA` | `redbookOpener.cs:31-43`; `hub` `RedBook/Exit` `onClick` |
| F08-12 | P2 | SUSPECT | T-214: `PhotoControllerHolder` starts active and `Lock` starts inactive, so `PhotoController.Start` assigns `Photo1`–`Photo4` before `Padlock.Start` can run. `hub` `Padlock` photos still start as `{fileID: 0}`. `Start` copies those numerals into unused `pass1`–`pass4`; `CheckAnswer` compares live `Item.numeral` every frame while `Lock` is open. Confirm in Play Mode that the first open does not throw and that the four wall numerals match the rotors | `Padlock.cs:43-56, 62-64`; `PhotoController.cs:57-96`; `hub` `Lock` `m_IsActive: 0`; `hub` `PhotoControllerHolder` `m_IsActive: 1`; `hub` `Padlock` photos `{fileID: 0}` |
| F08-13 | P3 | CODE | Inactive `Photo Frame` still holds `PuzzleOpenerScript` wired to the slot inventory and unused photo messages. Live opens go through `New Photo Frame` | `hub` `Photo Frame` `m_IsActive: 0`; `PuzzleOpenerScript.cs:66-108` |
| F08-14 | P3 | CODE | `WatchCtrl.MessageBreakClock` is unassigned in `hub`. T-213 confirmed nothing in `WatchCtrl` reads it. The midnight break message that does play is `clockCntrl` `MessageMidnight` | `hub` `Clock` `WatchCtrl.MessageBreakClock: {fileID: 0}`; `WatchCtrl.cs:20`; F04 |
| F08-15 | P1 | CODE | After a solve, `TableManager.Update` activates `CoinEndScene` only while realtime is inside a one-second window that starts two seconds later. It never hides that canvas. Closing `CoinPuzzle` during the two-second wait stops `Update`, so the slideshow never starts. `BrokenLadder_B` is already granted at the solve | `TableManager.cs:186-189, 1028-1032`; `CoinEndScene` starts inactive; F09 coin-table slideshow notes |
| F08-16 | P1 | CODE | `OnMouseOver` stops turning when `fin` is true, but the left and right UI buttons still call `TurnLeft` and `TurnRight`. A later return to the answer calls `SendItem(2, 1)` again. After the first grant, `VirtualContainer` slot 0 is null, so the second send is a no-op unless that slot is filled again | `TableManager.cs:235-245, 275-278, 307-310`; `hub` turn-button `onClick`; `ContainerItems.cs:98, 138-141` |
| F08-17 | P1 | CODE | `TableManager.OnDisable` disables its `UniversalControls`, and there is no `OnEnable` to turn them back on. After the first close, `OnMouseOver` turns stop. The UI turn buttons do not use that input object, so they still work | `TableManager.cs:146-154, 233-245`; `CoinPuzzle` starts inactive |
| F08-18 | P1 | CODE | `ResetPuzzle` restores the start grid and does not clear `fin` or hide `CoinEndScene`. After a solve, reset leaves mouse turns locked. The reset also writes `coin*Pos` with the axes swapped, then `setPosition` snaps the coins from the grid | `TableManager.cs:208-231, 235`; `hub` `Button Reset` |
| F08-19 | P2 | CODE | `Start` always overwrites `SelectPuzzle` with `Random.Range(1, 4)`, so the Inspector value is unused. `allCoinsPos = puzzle1` (or 2 or 3) assigns the serialized array by reference, and play then mutates that layout until `ResetPuzzle` allocates a new array | `TableManager.cs:160-178, 194-205` |
| F08-20 | P2 | CODE | `LockTableMoviment` is never set true. Turns can be stacked while the 0.5 s LeanTween is still running. `UnlockTable` has no caller | `TableManager.cs:139, 248-257, 286-288` |
| F08-21 | P2 | SUSPECT | A left click on a turn button may also hit `OnMouseOver` on `table`, because `UI.Select` is the left mouse button and the table collider is large. That would turn twice. Confirm in Play Mode before changing input | `TableManager.cs:237-243`; `UniversalControls.inputactions` `Select` = `<Mouse>/leftButton`; `hub` `table` `BoxCollider2D` 13.83 by 8.1 |
| F08-22 | P2 | CODE | `CoinEnding.Start` runs only the first time `CoinEndScene` activates. Tick 1 shows `chest2` and `ladder` together, then fades `chest1` again. The slideshow exit hides only `CoinEndScene`; `CoinPuzzle` stays open until its own `Exit Button` | `CoinEnding.cs:30-46, 82-126`; `hub` `CoinEndScene` exit `onClick` |
| F08-23 | P1 | CODE | If the journal has no null slot when the table is solved, `ReceiveItem` leaves `BrokenLadder_B` in `VirtualContainer`. Opening the table removes the four coins first, which usually frees slots. A full journal still drops the reward | `ContainerItems.cs:102-113`; `Task_Inv` five slots; F03-17 |
| F08-24 | P1 | CODE | Scene wiring: the coin table is in floor-2 `WestHallway`. The floor-2 hub entrance is padlock `Door(HubToWestHall)`. Floor-3 `WestHallway` is a different room and needs `Fixed_Ladder`. A Play Mode walk is still required to rule out a collider gap | `hub` `New PuzzleTable` parent `WestHallway` `floorNum` 2; `Door(HubToWestHall)` `RomanNumeralLocker` 1; `LadderToF3` |
| F08-25 | P1 | CODE | `drawingPuzzle.OnDisable` disables its `UniversalControls`, and there is no `OnEnable`. After the first close, or after leaving Page 1, right-click deselect stops. Left-click drawing uses the Event System and still works | `drawingPuzzle.cs:67-75, 85-87`; `DrawPoint.cs:26-37`; `hub` `Page1` / `RedBook` start state |
| F08-26 | P2 | CODE | `compareBoards` matches the `isOn` pattern and requires each answer `ISCAP` point to have at least one connection. It does not compare which points are joined. A different line graph with the same lit points succeeds | `drawingPuzzle.cs:308-381` |
| F08-27 | P2 | SUSPECT | Live points are triggers and lines are kinematic non-triggers, so a line can set `isOn` on a point it crosses. An `ISCAP` point lit only by a crossing still fails the connection check. Confirm in Play Mode whether a correct-looking drawing can fail, or a loose drawing can pass, because of crossings | `DrawPoint.cs:41-47`; `hub` live `CircleCollider2D` `m_IsTrigger: 1`; `LinePrefab` `BoxCollider2D` `m_IsTrigger: 0`; `drawingPuzzle.cs:318-320` |
| F08-28 | P2 | SUSPECT | Instantiated lines keep `Image.raycastTarget` 1. A line may sit on top of a point and eat the next click. Confirm in Play Mode before changing raycasts | `hub` `LinePrefab` Image `m_RaycastTarget: 1`; `drawingPuzzle.cs:152-171` |
| F08-29 | P1 | CODE | `Exit` shows `Page1` and hides `Page3`, and does not hide `Page2`. Closing from page 2 leaves Page 1 and Page 2 both active. Close also leaves the current drawing in place | `hub` `RedBook/Exit` `onClick`; `Page2` starts inactive |
| F08-30 | P2 | CODE | The 112 answer `DrawPoint`s have `PuzzleCntrl` unassigned. They sit on `Answers` at `x: 2587`, off the 1280-wide canvas, so a click is unlikely. A click that reached one would call `getSelected` on a null puzzle | `DrawPoint.cs:29-36`; `hub` answer `PuzzleCntrl: {fileID: 0}` |
| F08-31 | P2 | CODE | Disabled `rightendingdoor` checks `symbolUpdater.active` on Symbol 1–3 only. Symbol 4 / Watcher is never required by that leftover. Live `DoorTeleport` reads none of the four | `rightendingdoor.cs:94-99`; `hub` `Door` `symbols` three entries; `DoorTeleport` enabled |
| F08-32 | P3 | CODE | `checkAnswer` logs `"Correct"` on each door-symbol match, and each live `DrawPoint` logs every line overlap | `drawingPuzzle.cs:218, 231, 244, 257`; `DrawPoint.cs:43` |
| F08-33 | P2 | CODE | A failed check leaves the drawing. There is no undo for one line; `Reset` is the only clear. Clicking the selected point again does not deselect it | `drawingPuzzle.cs:302-305`; `DrawPoint.cs:29-36` |
| F08-34 | P0 | CODE | After midnight the HUD clock hides, and the only live opener is journal button `Clock Puzzle`. T-160 stops `ButtonConttl` hiding that button and has `WatchCtrl` show it from `Clock` 1680. Pending Play Mode | `ButtonConttl.cs`; `WatchCtrl.cs`; `hub` `Clock Puzzle` `onClick` still opens `Pocketwatch Puzzle` |
| F08-35 | P0 | CODE | `AnswerCheckPocketWatch.Start` requires the three answers to be pairwise different, then rerolls `answerSmall` with `Random.Range(0, 2)`. If big and med already occupy both 0 and 1, that loop never ends. `Start` runs the first time `Pocketwatch Puzzle` is enabled | `AnswerCheckPocketWatch.cs:40-51`; `Pocketwatch Puzzle` starts inactive |
| F08-36 | P1 | CODE | Each watch gear `OnDisable` disables its `UniversalControls`, and there is no `OnEnable`. `Pocketwatch Puzzle` starts inactive, so the first open works. After `Exit`, a later open leaves the gears deaf | `RotationBigGear.cs:21-28`; `RotationMedGear.cs:19-26`; `RotationSmallGear.cs:19-25`; `hub` `Exit` sets the puzzle inactive |
| F08-37 | P1 | CODE | While the three gears match, `Update` sets `solved` and calls `Play("Success")` every frame. `solved` is never cleared if the gears later leave the answer. `startClock` also runs from inactive `InstaSolve` and marks the watch solved with no gear check | `AnswerCheckPocketWatch.cs:67-90`; `hub` `InstaSolve` `m_IsActive: 0` |
| F08-38 | P1 | CODE | `Pocketwatch Puzzle` is not in `PlayerMovement.Canvases`, so the player can walk while it is open. `Exit` hides the puzzle, shows `TuitorialPopup`, and shows `Inventory Canvas` | `PlayerMovement.cs:68-77`; `hub` `Player2` `Canvases`; `hub` `Pocketwatch Puzzle/Exit` `onClick` |
| F08-39 | P1 | CODE | T-160 stopped the midnight `Inventory Canvas` flash. `inv.Count()` on empty `PlyInventory` is still 0, so the grant still takes the `AddItem` branch. The `workbench` branch would throw: `workbench` is `{fileID: 0}`. T-115 still owns the grant | `WatchCtrl.cs`; `hub` `WatchCtrl` `inv` / `workbench`; `Inventory.cs:145-156` |
| F08-40 | P2 | CODE | Big, med, and small answers are drawn from 0–11, 0–4, and 0–1, while the gears have 13, 6, and 3 slots. Slot 12, 5, and 2 can be reached and are never the displayed answer. Displayed numbers are answer+1 | `AnswerCheckPocketWatch.cs:40-59`; `RotationBigGear.cs:11-15`; `hub` start `Bigmovement`/`Medmovement`/`Smallmovement` 0 |
| F08-41 | P2 | SUSPECT | Watch gears are layer 0 sprites with trigger `CircleCollider2D`s and `OnMouseOver`. `Main Camera` has no `Physics2DRaycaster`. Confirm in Play Mode that a click on a gear turns that gear and its neighbours | `hub` `BigGear` / `Medgear` / `SmallGear`; `RotationBigGear.cs:35-60`; `Main Camera` components |
| F08-42 | P2 | CODE | Left click on `BigGear` or `Medgear` calls `manager.Play("Lock Turn")` with no null check, then `playSound`. `SmallGear` only uses `playSound`, which does check. `AnswerCheckPocketWatch.Update` also calls `manager.Play` with no null check | `RotationBigGear.cs:40, 139-144`; `RotationMedGear.cs:37`; `RotationSmallGear.cs:127-132`; `AnswerCheckPocketWatch.cs:70` |
| F08-43 | P3 | CODE | `WatchCtrl` logs the empty-inventory count and which grant branch ran. `ClockRecipie` still lists Gear 1–3 and has no `result`. T-113 already stops Mend from eating pieces when `result` is missing | `WatchCtrl.cs:37-50`; `ClockRecipie.asset`; F03 T-113 |
| F08-44 | P1 | CODE | Dropping a photo on a closest slot whose `PicSlot.photo` is set does nothing. `OnBeginDrag` already cleared the old slot, so the photo stays at the drop point, unslotted. Photo5 and Photo6 sit on two slots and cannot be dragged, but they never write `PicSlot.photo`, so a drag can still snap onto those two slots and overlap the fixed photos | `LPhotoCntrl.cs:44-51, 91-96`; `hub` Photo5 / Photo6 `interactable: 0`; all six `PicSlot.photo: {fileID: 0}` |
| F08-45 | P1 | CODE | Nothing reads slot occupancy, dates, or photo order. The wall has no solved flag. Dragging moves a numeral with its photo and does not change `Padlock` Photo1–4. Dates are display only | `PicSlot.cs:9`; `LPhotoCntrl.cs:65-96`; `Padlock.cs:62-64`; GUID / code search 2026-12-23 |
| F08-46 | P2 | CODE | `DistPhotos` writes `date` and `numeral` onto the Photo 1–4 assets and empties the scene `Photos` list. Same asset-state issue as F03-22 / T-309 | `PhotoController.cs:63-72`; Photo 1–4 `.asset` |
| F08-47 | P2 | CODE | Photo5 and Photo6 stay on the wall. Their numeral texts are disabled. Their dates stay at the asset values 1890 and 1910. The first hint says six photos and two already in place | `hub` Photo5 / Photo6 `Numeral` `m_Enabled: 0`; `Photo 5.asset` / `Photo 6.asset`; `photoPuzzleIntro` |
| F08-48 | P2 | CODE | `GetClosestObject` has no maximum distance. A drop anywhere snaps to the nearest empty slot among the six | `LPhotoCntrl.cs:73-96` |
| F08-49 | P2 | CODE | `DistPhotos` rolls an unused `Random.Range(0, 3)`. The `Photos == null` check does not catch an empty list. `LPhotos.Count != 4` logs and continues. A missing `padlock` throws when Photo1 is assigned | `PhotoController.cs:28-35, 62-64, 77-96` |
| F08-50 | P2 | CODE | Journal `Photo Puzzle` would open `PhotoPuzzle` with no item check. `ButtonConttl.Start` hides that button, same leftover as the watch opener | `hub` `Photo Puzzle` `onClick`; `ButtonConttl.cs:12` |
| F08-51 | P3 | CODE | `PhotoRecipie` lists Photo 4, Photo 2, Photo 5, and Photo 1, and omits Photo 3. The live opener consumes Photo 2–5. The recipe sits on the journal button and `NewWorkBench` | `PhotoRecipie.asset`; `hub` `Photo Puzzle` `myRecipie`; `NewWorkBench.prefab` |
| F08-52 | P2 | SUSPECT | `Date` and `Numeral` texts have `raycastTarget` 1. Confirm in Play Mode that a drag starting on the label still moves the photo | `hub` Photo1 `Date` / `Numeral` `m_RaycastTarget: 1`; `LPhotoCntrl` drag handlers |
| F08-53 | P2 | CODE | `StartScene` `PhotoController` has four null `LPhotos` and a null `padlock`. `StartScene` is disabled in the build. Playing it would throw in `DistPhotos` | `StartScene.unity` `PhotoController`; `EditorBuildSettings` StartScene enabled 0; `PhotoController.cs:74-80` |
| F08-54 | P1 | CODE | A match clears `RomanNumeralLocker` and plays the unlock animation, and leaves `Lock` active. `Lock` is in `PlayerMovement.Canvases`, so the player stays frozen until `Exit`. `isSolved` is assigned and never shown. After close, the auto door trigger fires only on enter, so the player must leave and re-enter to teleport | `Padlock.cs:59-75`; `PlayerMovement.cs:68-77, 190-197`; `GameActionTrigger.cs:22-28`; `hub` `Lock` in `Canvases`; `hub` `Solved!` `m_IsActive: 0` |
| F08-55 | P2 | SUSPECT | `Lock` `Exit` has its Button Image disabled. Child `Text` still says `Exit` and has `raycastTarget` 1, so a click on the word may still close the lock. Confirm in Play Mode that `Exit` is visible and clickable | `hub` `Lock/Exit` Image `m_Enabled: 0`; `hub` `Lock/Exit/Text` `m_Text: Exit`, `m_RaycastTarget: 1` |
| F08-56 | P2 | CODE | `Exit` also activates `Message Padlock Hint`. That object sits under inactive `Pocketwatch Puzzle`, starts inactive, and uses `instaPlay` 1. Activating a child of an inactive parent does not run `sendMessage.Awake`, so the hint does not play | `hub` `Lock/Exit` `onClick`; `hub` `Message Padlock Hint` parent `Pocketwatch Puzzle` `m_IsActive: 0`; `sendMessage.cs:17-21` |
| F08-57 | P2 | CODE | `Padlock.solved` is never read. `pass1`–`pass4` are written in `Start` and never read. The live gate is `DoorTeleport.RomanNumeralLocker` | `Padlock.cs:10, 37-40, 46-49, 70-71`; code search 2026-12-23 |
| F08-58 | P2 | CODE | `Padlock.doors` holds the `roomCntrl` on `Door(HubToWestHall)`, and that component is disabled. Solve writes `locked = false` on it. The live path is `DoorTeleport`, whose `roomCntrl` never runs | `Padlock.cs:66-69`; `hub` `Door(HubToWestHall)` `roomCntrl` `m_Enabled: 0` |
| F08-59 | P2 | CODE | `Padlock.Start` and `CheckAnswer` use `Photo1`–`Photo4` and `manager.Play` with no null check. `LockControl.OnPointerClick` does check `manager`. A missing photo throws on first open and every frame the lock stays open | `Padlock.cs:45-49, 62-64, 74`; `LockControl.cs:63-66` |
| F08-60 | P2 | CODE | Right click steps a rotor down (`I` to `X`). Left or middle click steps it up (`I` to `II`). All four rotors start at `I` | `LockControl.cs:9, 52-67`; `hub` four `LockControl.numeral: I` |
| F08-61 | P2 | SUSPECT | Rotor `Left` / `Center` / `Right` Images start with sprite `{fileID: 0}` until `LockControl.Start`. The rotor object has no Graphic. Confirm in Play Mode that a click on a numeral turns that rotor | `hub` `1stRotor/Left` sprite `{fileID: 0}`, `m_RaycastTarget: 1`; `LockControl.cs:7, 44-48` |
| F08-62 | P2 | CODE | `Door(HubToWestHall)` `GameActionTrigger` is auto and does not check the Player tag. Any entering collider opens `Lock` or, after a solve, starts the teleport | `GameActionTrigger.cs:22-28`; `hub` `Door(HubToWestHall)` `bAutoTrigger: 1` |
| F08-63 | P3 | CODE | `Lock` Animator `KeepAnimatorControllerStateOnDisable` is 0, so hiding `Lock` returns it to `PadlockClosed`. After a solve the door no longer opens `Lock`. `Lock.controller` also has an unused transition with no condition and `HasExitTime` 0 | `hub` `Lock` Animator; `Lock.controller` |
| F08-64 | P3 | CODE | `LockUnlock` has no scene attachment. Unused `LockTest.unity` holds a `Padlock` with empty fields and no `LockUnlock`. T-218 re-checked the GUID | GUID search 2026-12-23; BASELINE section 7 |
| F08-65 | P0 | PLAY | `Pocketwatch Puzzle` is anchored bottom-left at (978.54, 540) under the `Clock` canvas, which is about 978 × 550 at 16:9, so the panel is centred on the top-right corner of the screen. Only an edge of the watch shows; the target numbers and most of the gears are off screen. Centring it in Play Mode brought all three numbers on screen | `hub` `Clock/Pocketwatch Puzzle` RectTransform; T-161 work log |
| F08-66 | P1 | CODE | Stage candles toggle. `Candle Left` starts lit. Stage 1 turns Left off and lights Mid. Stage 2 turns Mid off and lights Right. Stage 3 turns Right off. After the solve all three statue candles are dark. Their Flame colliders are disabled, so the player cannot light them by hand | `UpdatePillarStage.cs:33-34, 42-43, 51`; `LightCandleGA.cs:18-47`; `hub` `Candle Left` `lightOn: 1`; `Candle Mid` / `Candle Right` `lightOn: 0`; Flame collider `m_Enabled: 0` |
| F08-67 | P1 | CODE | `SkullRiddleCanvas` and `Riddle1`–`Riddle3` start inactive. Nothing activates them. The canvas Button only hides them. The three stage hints never appear | `hub` `SkullRiddleCanvas` `m_IsActive: 0`, scale 0; `Riddle1`–`Riddle3` `m_IsActive: 0`; Button `onClick` only `SetActive` false; GUID / code search 2026-12-23 |
| F08-68 | P2 | CODE | `SkullEnd` appends the Library line with no newline, so the journal reads `- Explore the houseSome sort of noise...` | `SkullEnd.cs:20`; `TaskListTracker.cs:58, 79` |
| F08-69 | P2 | CODE | Stage 3 calls `TriggerMessage`, which ignores `playOnlyOnce`. `Message FinishPuzzle` is marked play-once. `stg3` stops a second `Action`, so a replay needs that flag cleared | `UpdatePillarStage.cs:53`; `sendMessage.cs:46-52`; `hub` `Message FinishPuzzle` `playOnlyOnce: 1`. Same cause as T-112 |
| F08-70 | P2 | CODE | Turns play no sound. `Skull light` and `Skull success` calls are commented out. `Skull turn` is on the live lists and is never played | `Turn1GA.cs`–`Turn4GA.cs`; `UpdatePillarStage.cs:32, 41, 50`; F10-22 |
| F08-71 | P2 | SUSPECT | Animator default state `Skull rotation` uses the `SkullPos1` clip. `SkullPos0` exits to `SkullPos1` when `SkullPosition == 0` with no exit time. Confirm in Play Mode that start matches facing 0 and that each turn shows a distinct facing | `Skull turning.controller`; `hub` skull sprite last frame of `SkullPos0`; `Turn1GA.cs:18` |
| F08-72 | P2 | CODE | `LightCandleGA.SkullCandle` is set on the three statue candles and never read | `LightCandleGA.cs:7`; `hub` three statue candles `SkullCandle: 1` |
| F08-73 | P2 | SUSPECT | Each `E` starts a new `TriggerAction` coroutine. A second press before the first finishes can turn twice. Confirm in Play Mode before changing input | `GameActionTrigger.cs:124-143`; skull `delay: 0` |
| F08-74 | P3 | CODE | Each stage logs a debug line. `pillarCntrl.updatePilar` is misspelled. The script folder is named `Skull Puzlle Game Actions` | `UpdatePillarStage.cs:31, 40, 49`; `pillarCntrl.cs:18` |
| F08-75 | P3 | CODE | Unused `Statue Puzzle.unity` still has an older four-skull controller. The live scripts are attached only in `hub` | GUID search 2026-12-23; `Statue Puzzle.unity` |
| F08-76 | P0 | CODE | `AnswerCheck` is a child of inactive `BeartrapPuzzle`, so `HuntCheckSolved.Awake` runs on the first open. `Awake` finds `BeartrapPuzzle` and sets it inactive. The first trap therefore opens the canvas and `Awake` closes it in the same call. `Activate` still stops floor music and plays `Hunter`. A later trap can open the canvas because `Awake` does not run twice | `HuntCheckSolved.cs:74-91, 152-173`; `hub` `BeartrapPuzzle` `m_IsActive: 0`; `AnswerCheck` father `BeartrapPuzzle` |
| F08-77 | P0 | CODE | `AnswerButton` calls `checkAnswer` and then `SetSolveToFalse`. A match sets `solved` and hides the panel; `SetSolveToFalse` clears `solved` on the next call in the same click. The next live trap can open the hunt again | `hub` `AnswerButton` `onClick`; `HuntCheckSolved.cs:95-113, 130-138` |
| F08-78 | P1 | CODE | Every trap step-in calls `RestartingPuzzle`, including while the panel is already open. That rerolls the three answers and increments `TrapCtrl.triggered`. After the first restart, the timer is reset to 15 only when it is already below 1 | `ActivateBeartrap.cs:16-17`; `HuntCheckSolved.cs:177-209` |
| F08-79 | P1 | CODE | `BeartrapPuzzle` is not in `PlayerMovement.Canvases`, so the player can walk during the 15 s timer and step on another trap | `PlayerMovement.cs:68-77`; `hub` `Player2` `Canvases`; `BeartrapPuzzle` fileID `383886580` |
| F08-80 | P1 | CODE | Timeout teleports to `HunterTPPoint`, sets `myRoom` to `BasementMainRoom`, and shows `Jumpscare`. `RestartingPuzzle` then clears `lost`. `DeactivateTraps` on this path is commented out, so the other traps stay live | `HuntCheckSolved.cs:227-245`; `hub` `HunterTPPoint` parent `BasementMainRoom` |
| F08-81 | P1 | CODE | A match activates `SolvedText` and immediately hides `BeartrapPuzzle`, so `Puzzle Solved!` never stays up. The `SolvedText` Text component is also disabled | `HuntCheckSolved.cs:102-104`; `hub` `SolvedText` Text `m_Enabled: 0`, `m_Text: Puzzle Solved!` |
| F08-82 | P1 | CODE | A solve disables only the trap that opened the panel. The other collected traps stay active | `HuntCheckSolved.cs:107-109`; `ActivateBeartrap.cs:21-26` |
| F08-83 | P2 | CODE | Each gear has six slots, 0–5. Answers are `Random.Range(0, 5)`, so slot 5 (300°) is never required. Displayed numbers are answer+1 (1–5). `RestartingPuzzle` does not reset `movement` or the gear rotation | `GearRotation.cs:7-8, 41-59`; `HuntCheckSolved.cs:180-196`; `hub` three gears `movement: 0` |
| F08-84 | P2 | SUSPECT | Hunt gears use `OnMouseOver` and a `CircleCollider2D`. `Main Camera` has no `Physics2DRaycaster`. Confirm in Play Mode that a left or right click on a gear turns it | `GearRotation.cs:26-39`; `hub` `Gear1`–`Gear3`; `Main Camera` components |
| F08-85 | P2 | CODE | The answer reroll repeats only while all three values are equal. Two gears can share a target | `HuntCheckSolved.cs:180-188` |
| F08-86 | P2 | CODE | `GameObject.Find("Jumpscare")` misses because `Jumpscare` starts inactive. `Awake` then takes the else branch and shows `ExitButton`. Timeout still uses the serialized `JumpscareCanvas` | `HuntCheckSolved.cs:80-89, 240`; `hub` `Jumpscare` `m_IsActive: 0`; `HuntCheckSolved.JumpscareCanvas` assigned |
| F08-87 | P2 | CODE | `GearRotation` builds `UniversalControls` and never reads it. Turns use `Input.GetMouseButtonUp`. `manager.Play("Gear Turn")` has no null check | `GearRotation.cs:11-20, 28-38` |
| F08-88 | P2 | CODE | `hub` leaves `plyinv`, `NeedKeyMessage`, `enterTheHouse`, and `KeyPopUp` unassigned. `HunterTrapActive` is set true and then false in the same `Activate` call. `ST_Cntrl.huntTrap` is assigned and never read | `hub` `AnswerCheck` fields; `HuntCheckSolved.cs:157, 175`; `ST_Cntrl.cs:9` |
| F08-89 | P3 | CODE | `Activate` logs `"False TimerCheck"` or `"True TimerCheck"` on every open | `HuntCheckSolved.cs:160-167` |
| F08-90 | P3 | CODE | Disabled `StartScene` holds the tutorial branch: `isTutorial` 1, no timer fail, key popup or `EnterTheHouse.TryToEnter`. Inactive `BearTrap` still has `ActivateBeartrap`. Fate depends on Q-03. T-218 recorded the front-door wiring | `StartScene` `AnswerCheck` `isTutorial: 1`; `HuntCheckSolved.cs:116-126, 218-219`; `EditorBuildSettings` StartScene enabled 0 |
| F08-91 | P3 | CODE | `riddleOpener`, `mover`, `PhotoPuzzle`, `photoTracker`, and `LockUnlock` have no attachment in any scene, prefab, or asset, and no other project script names those classes. T-306 deletes unused scripts after a fresh GUID check | GUID search 2026-12-23, 145 asset files; class-name search |
| F08-92 | P3 | CODE | `mover` is an empty `MonoBehaviour`. The A* patrol body is entirely commented out | `mover.cs:7-104` |
| F08-93 | P3 | CODE | Nothing calls `PhotoPuzzle.StartPhotoPuzzle`. If it ran, `Find("Photo Frame")` would miss inactive `hub` `Photo Frame` and throw. The loop `RemoveAt`s while the index advances, so it skips entries | `PhotoPuzzle.cs:31-45`; `hub` `Photo Frame` `m_IsActive: 0` |
| F08-94 | P3 | CODE | `photoTracker` writes a journal line when every listed photo is active. An empty list would fire on the first frame. The live photo wall does not use it | `photoTracker.cs:16-34` |
| F08-95 | P3 | CODE | `riddleOpener` shows `riddleCanv` and `riddle` on `E` within 0.45 and never hides them. `Listener` and `interactKey` are unused | `riddleOpener.cs:11-16, 29-41` |
| F08-96 | P3 | CODE | `LockUnlock` toggles `isLocked` on `E` within 0.6 and writes `textBox` for 5 s. It never sets `haveKey` and never opens a door collider | `LockUnlock.cs:36-101` |
| F08-97 | P3 | CODE | `FrontDoorPuzzle` is attached once on inactive `StartScene` `BearTrap`, component disabled, `Update` empty. Live open of `BeartrapPuzzle` is `EnterTheHouse`, not this script and not the inactive trap | `StartScene` `BearTrap` `m_IsActive: 0`; `FrontDoorPuzzle` `m_Enabled: 0`; `FrontDoorPuzzle.cs:10-13` |
| F08-98 | P2 | CODE | `EnterTheHouse.TryToEnter` needs both a solved hunt and `Key (Tuitorial Room)`. Success fades and loads `Main_Menu_Alpha_(options)`, not `hub`. `GetlockSolved` latches. `manager` and `Listener` are unused. Fate depends on Q-03 | `EnterTheHouse.cs:65-97, 104-126`; `StartScene` `FrontDoor` `sceneName: Main_Menu_Alpha_(options)` |
| F08-99 | P2 | CODE | First `StartScene` open of inactive `BeartrapPuzzle` would run `HuntCheckSolved.Awake`, which hides that canvas, same cause as F08-76. `AnswerButton` calls only `checkAnswer`. Tutorial `ExitPuzzle` skips `RestartingPuzzle`. `timercheck` 0 so the fail path never runs | `StartScene` `BeartrapPuzzle` `m_IsActive: 0`; `AnswerButton` `onClick` only `checkAnswer`; `HuntCheckSolved.cs:74-91, 116-126, 140-148, 218-226` |
| F08-100 | P2 | CODE | Hunt solve without the key shows `Dark Key Sprite`. `GiveKey` on `DeadGuy` shows a different object, `Key Sprite`, and `AddItem`s the key on every `E`. The key asset `ItemName` is empty. Disabled `GiveKey` on `DeadGuy But black and white` has empty popups | `HuntCheckSolved.cs:118-121`; `GiveKey.cs:46-58`; `StartScene` `Dark Key Sprite` / `Key Sprite`; `Key (Tuitorial Room).asset` `ItemName` empty |
| F08-101 | P2 | CODE | Amulet `revelImage` is never called, and every `*V` flag starts 0, so `callImage` always hides every symbol. There is no answer check, solved flag, or reader in a build scene. Fate depends on Q-06 | `Combination.cs:46-60, 101-108, 110-167`; `Amulet Scene` all `*V: 0`; GUID / code search 2026-12-23 |
| F08-102 | P2 | SUSPECT | Amulet stars use `OnMouseOver` and `CircleCollider2D` on layer 5. `Main Camera` is perspective and has no `Physics2DRaycaster`. Confirm in Play Mode that a click turns a star, if Q-06 keeps the scene | `BackImage.cs:28-55`; `Amulet Scene` `Back` / `Middle` / `Front`; `Main Camera` components |
| F08-103 | P3 | CODE | `revelImage` cases for the Blind symbols are spelled `"Bind1"`, `"Bind2"`, and `"Bind3"`. `callImage` ends with a comment to test the answer and does not test | `Combination.cs:107, 119, 135, 151` |
| F08-104 | P3 | CODE | `EnterTheHouse.LoadYourAsyncScene` waits the current animator state's length immediately after `SetTrigger("fadeOut")`, with no extra frame for the trigger to take. `StartScene` is disabled, so a build never runs this | `EnterTheHouse.cs:111-116`; `EditorBuildSettings` StartScene enabled 0 |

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
- **Notes:** Needs T-208 and T-215 for the numeral source. T-215: Lock starts inactive, so Padlock.Start
  should run after PhotoController.Start. Confirm F08-12 in Play Mode before writing a fix. Wall numerals
  are UI Photo1–4, in that order. Audit done by T-214; Play Mode confirmation is T-169.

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

### T-165 — Snap a photo back when the closest slot is taken
- **Priority:** P1 · **Phase:** 1 · **Findings:** F08-44, F08-48
- **Problem:** A drop onto a taken closest slot leaves the photo floating and empty-handed. Photo5 and
  Photo6 sit on slots without claiming them, so a drag can overlap those fixed photos.
- **Files:** `LPhotoCntrl.cs`
- **Done when:** A failed drop returns the photo to its previous slot or start position. A drag cannot land
  on the slots Photo5 and Photo6 already occupy. Padlock numerals stay unchanged.
- **Verify:** In Play Mode, open the wall, drag one photo onto Photo5, then onto another photo already in a
  slot. The dragged photo should return, and the four numerals should still match the padlock.
- **Notes:** Do not add a solve check or change which photos shuffle. Confirm F08-52 in T-166 first if a
  label drag fails.

### T-166 — Confirm the photo wall shuffle, drag, and numerals in Play Mode
- **Priority:** P2 · **Phase:** 1 · **Findings:** F08-12, F08-44, F08-45, F08-47, F08-52
- **Problem:** Shuffle, drag, and the padlock numeral order have been read from code and `hub` YAML only.
- **Files:** Read-only.
- **Done when:** Play Mode notes record the four numerals, whether drag changes the lock, occupied-slot
  drops, Photo5/Photo6 labels, and whether the first lock open throws.
- **Verify:** Collect Photo 2–5. Open `New Photo Frame`. Write down UI Photo1–4 numerals and dates. Drag one
  photo onto an empty slot, onto Photo5, and onto another placed photo. Start a drag on a Date label. Close
  with Exit. Open `Door(HubToWestHall)` and confirm the lock accepts Photo1–4 numerals in that order.
- **Notes:** Read-only. T-214 still owns the padlock click path.

### T-216 — Audit the skull statues
- **Priority:** P1 · **Phase:** 2
- **Problem:** Three ordered skull layouts unlock the diamond that splits ending 1 from ending 2.
- **Files:** Read-only. `Turn1GA.cs`–`Turn4GA.cs`, `UpdatePillarStage.cs`, `SkullEnd.cs`, `pillarCntrl.cs`.
  Edits this file.
- **Done when:** Turn input, the three layouts, candle side effects, diamond activation, and defects are
  recorded. New tasks are on the board.
- **Verify:** Another agent can reach the statues and complete the three stages using only this file.
- **Notes:** Needs T-208. Floor 3 access is the ladder (`Fixed_Ladder`, T-119). Done 2026-12-23 by
  grok-h4t9. Play Mode steps are under T-175.

### T-217 — Audit the scavenger-hunt gear puzzle
- **Priority:** P1 · **Phase:** 2
- **Problem:** Beartraps open a timed three-gear puzzle. Fail teleports the player to the basement.
- **Files:** Read-only. `HuntCheckSolved.cs`, `GearRotation.cs`. Read `ActivateBeartrap.cs` and
  `TrapController.cs` without editing them. Edits this file.
- **Done when:** Open, timer, answer, solve, fail, and tutorial branch are recorded. New tasks are on the
  board.
- **Verify:** Another agent can step on a live trap and either solve or fail the gear puzzle using only this
  file.
- **Notes:** Needs T-208. Trap enable time is F07. Tutorial branch depends on Q-03. Done 2026-12-23 by
  grok-q2m8. Play Mode steps are under T-180.

### T-155 — Make the coin table grant once and keep the slideshow up
- **Priority:** P1 · **Phase:** 1 · **Findings:** F08-15, F08-16, F08-17, F08-18, F08-22, F08-23
- **Problem:** Solving the coin table can miss the slideshow, lose mouse turns after a close, keep turning
  after the solve, and drop `BrokenLadder_B` if the journal is full.
- **Files:** `TableManager.cs`, `CoinEnding.cs`
- **Done when:** A solve grants `BrokenLadder_B` once; `CoinEndScene` stays up until its exit button; closing
  and reopening `CoinPuzzle` still turns the table; reset after a solve leaves a playable unsolved board, or
  the table stays locked after the first solve; a full journal does not silently lose the ladder half.
- **Verify:** In Play Mode, solve the table, wait for the slideshow, close it, and confirm the ladder half is
  in the journal. Close and reopen `CoinPuzzle` and turn with both the buttons and the mouse. Press Reset
  after a solve and confirm the recorded **Done when** behaviour. Fill the journal and solve again in a
  throwaway session.
- **Notes:** Do not change the three layouts, answers, or the four-coin open cost. Confirm F08-21 in T-156
  before changing click handling. Journal capacity is also F03-17.

### T-156 — Confirm the coin table, slideshow, and west-hall route in Play Mode
- **Priority:** P2 · **Phase:** 1 · **Findings:** F08-15, F08-21, F08-24
- **Problem:** The coin-table audit was done from scripts and `hub` YAML. Double turns, the slideshow window,
  and a possible padlock bypass still need a play session.
- **Files:** Read-only.
- **Done when:** The work log records whether floor-2 `WestHallway` can be entered without the padlock,
  whether one click on a turn button turns once, whether `CoinEndScene` appears and stays, and whether
  `BrokenLadder_B` arrives after a solve.
- **Verify:** From `F1HubRoom`, take `Stairs` to `F2HubRoom` and try `Door(HubToWestHall)` before the padlock.
  Walk the floor-2 west rooms and look for another entrance. Open the coin table with the four coins, click
  each turn button once, solve it, and watch the slideshow. Close `CoinPuzzle` during the two-second wait on
  a second solve if the table can be solved again.
- **Notes:** Read-only. T-214 owns the padlock itself. T-155 should wait for the F08-21 result if that click
  path is part of the fix.

### T-157 — Keep red-book right-click working after a close or page turn
- **Priority:** P1 · **Phase:** 1 · **Findings:** F08-25
- **Problem:** Hiding the drawing panel disables the puzzle input object and nothing turns it back on, so
  right-click deselect dies after the first close or page turn.
- **Files:** `drawingPuzzle.cs`
- **Done when:** After closing and reopening the book, and after leaving Page 1 and returning, right-click
  still clears the selected point. Left-click drawing still works. Do not change the seven answer patterns.
- **Verify:** In Play Mode, open the book, select a point, right-click to deselect. Close and reopen, then
  turn to page 2 and back, and confirm right-click still deselects.
- **Notes:** Same missing `OnEnable` pattern as T-155 / F08-17. Curse re-fire stays T-132.

### T-158 — Close the red book onto one page
- **Priority:** P1 · **Phase:** 1 · **Findings:** F08-29
- **Problem:** `Close Book` from page 2 shows Page 1 and leaves Page 2 active, so both pages stay up.
- **Files:** `hub.unity` (scene lock). Add a small close script only if button wiring cannot hide Page 2, and
  list that script here first.
- **Done when:** Closing from page 1, 2, or 3 leaves only Page 1 active the next time the book opens, and the
  canvas is hidden. Do not change the intro message or the movement restore.
- **Verify:** Open the book, go to page 2, close, reopen, and confirm only Page 1 is visible. Repeat from
  page 3.
- **Notes:** Scene lock required. Whether close should also reset the drawing is not decided; leave the
  drawing as it is unless the owner asks.

### T-159 — Confirm the red book, drawing check, and basement symbols in Play Mode
- **Priority:** P2 · **Phase:** 1 · **Findings:** F08-25, F08-27, F08-28, F08-29, F08-31
- **Problem:** The drawing audit was done from scripts and `hub` YAML. Line crossings, line raycasts, close
  from page 2, and whether the four door lights do anything still need a play session.
- **Files:** Read-only.
- **Done when:** The work log records whether the book opens in the basement, whether one matching door
  symbol lights one door sprite, whether a curse symbol fires, whether lines block clicks, whether crossed
  points count as on, and whether close from page 2 leaves two pages visible.
- **Verify:** From `Outside`, take `OutsideToBasement` into `BasementMainRoom`. Stand at the world `RedBook`
  and press `E`. Draw one door symbol from page 2 or 3, press Check, and look at the basement door. Draw one
  curse and watch the matching effect. Draw a line across a point without using it as an endpoint. Click a
  point under a drawn line. Close from page 2 and reopen. Close, reopen, and try right-click deselect.
- **Notes:** Read-only. T-157 and T-158 should wait for this result if the click or close path is part of
  the fix. T-127 still owns `RedBook Progression Message`. T-132 still owns curse re-fire. T-119 still owns
  the crucifix door.

### T-160 — Let the player open the pocket watch after midnight
- **Priority:** P0 · **Phase:** 1 · **Findings:** F08-34, F08-39
- **Problem:** Midnight hides the HUD clock. The journal `Clock Puzzle` button is hidden at Start and never
  shown again, and `WatchCtrl` does not open `Pocketwatch Puzzle`. The midnight grant also flashes the
  inventory canvas.
- **Files:** `WatchCtrl.cs`, `ButtonConttl.cs`. Add `hub.unity` only if the button cannot be shown from
  those scripts, and take the scene lock first.
- **Done when:** After midnight the player can open `Pocketwatch Puzzle` without a throwaway Inspector
  enable; the HUD clock stays hidden until the watch is solved; midnight does not leave `Inventory Canvas`
  open. Do not change the 1680 break time.
- **Verify:** Reach `Clock` 1680, open the journal, open the watch, close it, and confirm the HUD clock is
  still hidden. Solve the watch and confirm the HUD clock returns.
- **Notes:** T-115 still owns whether Gear 1–3 are granted. The live puzzle uses scene gears. Coin and Photo
  journal buttons are leftovers; do not re-enable those unless the owner asks.

### T-161 — Stop the pocket-watch answer picker hanging
- **Priority:** P0 · **Phase:** 1 · **Findings:** F08-35, F08-40
- **Problem:** The uniqueness loop can reroll `answerSmall` forever when big and med already use both 0 and 1.
- **Files:** `AnswerCheckPocketWatch.cs`
- **Done when:** Opening the watch always finishes `Start` and shows three target numbers. Keep the current
  displayed ranges (big 1–12, med 1–5, small 1–2) unless a later task changes the gear slot counts.
- **Verify:** Open the watch many times in Play Mode, including after setting answers that previously hung,
  and confirm the three numbers appear and the editor does not freeze.
- **Notes:** Needs T-160 or a throwaway enable of `Clock Puzzle` to reach the panel. Do not change gear
  coupling.

### T-162 — Keep pocket-watch gears turning after a close
- **Priority:** P1 · **Phase:** 1 · **Findings:** F08-36
- **Problem:** Closing `Pocketwatch Puzzle` disables each gear's `UniversalControls`, and nothing enables
  them on the next open.
- **Files:** `RotationBigGear.cs`, `RotationMedGear.cs`, `RotationSmallGear.cs`
- **Done when:** After close and reopen, left and right click still turn the gears. Do not change the
  coupling table or the 0.3 s tween.
- **Verify:** Open the watch, turn one gear, close, reopen, and turn again with both mouse buttons.
- **Notes:** Same missing `OnEnable` pattern as T-155 / T-157. Confirm F08-41 in T-164 before changing
  colliders or raycasts.

### T-163 — Play watch success once and close without opening the journal
- **Priority:** P1 · **Phase:** 1 · **Findings:** F08-37, F08-38, F08-42
- **Problem:** A match plays `Success` every frame, `solved` stays true after the gears move, `Exit` opens
  the inventory and tutorial popup, and the player can walk while the panel is open.
- **Files:** `AnswerCheckPocketWatch.cs`, `RotationBigGear.cs`, `RotationMedGear.cs`. Add `hub.unity` if
  `Exit` or `PlayerMovement.Canvases` must change, and take the scene lock first.
- **Done when:** A match plays `Success` once; leaving the answer clears the match unless the watch is
  already finished; `Exit` hides the panel and does not open `Inventory Canvas` or `TuitorialPopup`;
  walking is frozen while the panel is open. Null `AudioManager` does not throw.
- **Verify:** Solve the watch and listen for one success sting. Close with `Exit` and confirm the journal
  stays closed. Walk while the panel is open and confirm the player stays put.
- **Notes:** Leave inactive `InstaSolve` inactive. T-162 owns gear input after close.

### T-164 — Confirm the pocket watch in Play Mode
- **Priority:** P2 · **Phase:** 1 · **Findings:** F08-34, F08-35, F08-36, F08-37, F08-38, F08-41
- **Problem:** The watch audit was done from scripts and `hub` YAML. Open, click, hang, close, and HUD
  restore still need a play session.
- **Files:** Read-only.
- **Done when:** The work log records whether midnight hides the HUD clock, whether `Clock Puzzle` is
  visible in the journal, whether opening the panel freezes or shows targets, whether a gear click turns
  the set, whether close and reopen still turn, and whether a solve restores the HUD clock.
- **Verify:** Set `clockCntrl.Clock` to 1670 and wait or jump past 1680. Open the journal and look for
  `Clock Puzzle`. If it is hidden, enable it in that throwaway session only. Open the watch, turn each
  gear both ways, close, reopen, solve, and watch 1 AM with the watch solved and unsolved.
- **Notes:** Read-only. T-160 to T-163 should wait for this result if the click or open path is part of
  the fix. T-115 still owns the gear grant. T-105 still owns midnight timing.

### T-168 — Hide the padlock after a solve and restore movement
- **Priority:** P1 · **Phase:** 1 · **Findings:** F08-54, F08-56
- **Problem:** A correct combination unlocks the west-hall door and leaves the `Lock` canvas up. The player
  stays frozen until `Exit`. `Exit` also tries to play a padlock hint that sits under an inactive parent.
- **Files:** `Padlock.cs`
- **Done when:** A match hides `Lock` (or otherwise lets the player move) and the west-hall door can be
  entered. The unused `Solved!` text may appear; do not change the four-numeral answer. The padlock hint
  stays unplayed unless a later message task asks for it.
- **Verify:** In Play Mode, open the lock, enter the four wall numerals, and confirm movement returns and
  `Door(HubToWestHall)` can be entered after leaving and re-entering the trigger. Close with `Exit` on a
  failed attempt and confirm movement returns.
- **Notes:** Confirm F08-55 in T-169 before changing the `Exit` button. Do not change click direction or
  the photo-wall numerals. `hub.unity` lock only if the close path must change in the scene.

### T-169 — Confirm the padlock open, clicks, solve, and close in Play Mode
- **Priority:** P2 · **Phase:** 1 · **Findings:** F08-12, F08-54, F08-55, F08-60, F08-61
- **Problem:** The padlock audit was done from scripts and `hub` YAML. First open, rotor clicks, `Exit`,
  and the west-hall teleport still need a play session.
- **Files:** Read-only.
- **Done when:** The work log records whether the first lock open throws, whether left and right clicks
  step the rotors, whether `Exit` closes the lock, whether a match unlocks the door, and whether the
  player must leave and re-enter after close.
- **Verify:** Open the photo wall and write down UI Photo1–4 numerals. Walk into `Door(HubToWestHall)`.
  Click each rotor with left and right mouse. Enter the combination. Click `Exit`. Leave the doorway and
  walk in again. Confirm arrival in floor-2 `WestHallway`.
- **Notes:** Read-only. T-156 still owns a possible collider bypass of this door. T-166 still owns the
  photo-wall numeral read.

### T-172 — Make each skull stage leave its candle lit
- **Priority:** P1 · **Phase:** 1 · **Findings:** F08-66, F08-72
- **Problem:** Completing a skull stage calls `LightCandleGA`, which toggles. `Candle Left` starts lit,
  so stage 1 turns it off. Stage 2 turns Mid off. Stage 3 turns Right off. After the solve the room is
  dark.
- **Files:** `UpdatePillarStage.cs`. `hub.unity` only if a candle must start dark or `EternalLight`
  must change. Scene lock if the scene changes.
- **Done when:** After stage 1, Left and Mid are lit and Right is dark. After stage 2, all three are
  lit. After stage 3, all three stay lit. The three layouts and the diamond reward stay the same.
- **Verify:** Reach `StatueRoom`. Write down the three candles. Solve each stage and write them down
  again. Confirm the skulls still lock after stage 3.
- **Notes:** Do not change the three layouts or the coupled turns. Confirm F08-66 in T-175 first if
  Play Mode is available. `LightCandleGA.SkullCandle` can stay unread.

### T-173 — Show the skull riddle for the current stage
- **Priority:** P1 · **Phase:** 1 · **Findings:** F08-67
- **Problem:** The three riddle texts are in `hub` and never appear. The player gets no hint for the
  three layouts.
- **Files:** `UpdatePillarStage.cs`, and `hub.unity` if the canvas or riddles must be shown. Scene lock
  if the scene changes.
- **Done when:** Entering the statue room or completing a stage shows the matching riddle, and the
  close button still hides it. The three layouts stay the same.
- **Verify:** Enter `StatueRoom`. Confirm a riddle can be read. Close it. Solve stage 1 and confirm
  the next riddle. Repeat through stage 3.
- **Notes:** Showing these texts changes what the player sees. If the owner wants them left hidden,
  close this task with that decision instead. Do not change the riddle wording.

### T-174 — Put the Library journal line on its own row
- **Priority:** P2 · **Phase:** 1 · **Findings:** F08-68, F08-69
- **Problem:** The stage-3 journal line is glued onto `- Explore the house`. The finish message uses
  `TriggerMessage`, which ignores play-once.
- **Files:** `SkullEnd.cs`, `UpdatePillarStage.cs`
- **Done when:** The journal shows the Library line on its own row. The finish line plays once.
- **Verify:** Solve stage 3. Open the journal and confirm the new line is separate. Confirm the finish
  message plays once.
- **Notes:** T-112 still owns `TriggerMessage` in general. T-170 owns a journal entry that arrives
  while the notification is up. Do not change the line text.

### T-175 — Confirm the skull statues in Play Mode
- **Priority:** P2 · **Phase:** 1 · **Findings:** F08-66, F08-67, F08-71, F08-73
- **Problem:** The statue audit was done from scripts and `hub` YAML. Turns, facings, candles, riddles,
  and the diamond still need a play session.
- **Files:** Read-only.
- **Done when:** The work log records the four start facings, one coupled turn, the three stage
  layouts, the candle state after each stage, whether a riddle appears, whether a double press turns
  twice, and whether Library `Diamond` activates.
- **Verify:** Reach floor 3 with `Fixed_Ladder` and enter `StatueRoom` from floor-3 `WestHallway`.
  Press `E` on each skull once and write down which skulls move. Reach `(2,0,2,0)`, `(1,1,3,3)`, and
  `(0,2,0,2)`. After stage 3, walk to the Library and confirm `Diamond` is active.
- **Notes:** Read-only. T-119 still owns the ladder Play Mode check. T-146 still owns `leftSide`.
  T-128 still owns the statue-room enter message.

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
  Done 2026-12-23 by grok-p5n2. Play Mode of the disabled tutorial and the amulet test scene is T-181
  and T-182.

### T-181 — Confirm the StartScene front door, key, and hunt tutorial in Play Mode
- **Priority:** P2 · **Phase:** 1 · **Findings:** F08-98, F08-99, F08-100, F08-104
- **Problem:** The tutorial audit was done from scripts and `StartScene` YAML. First open, key grant,
  solve, and the menu load still need a play session, and only if Q-03 keeps the scene.
- **Files:** Read-only.
- **Done when:** The work log records whether the first door open leaves `BeartrapPuzzle` up, whether
  a solve without the key shows `Dark Key Sprite`, whether `DeadGuy` grants the key, and whether a
  solved door with the key fades to the main menu. If Q-03 cuts the scene, close this with that note.
- **Verify:** Open `StartScene` in the editor and enter Play Mode. Press `E` at `FrontDoor`. If the
  panel is closed, open it again. Solve with no key. Take the key from `DeadGuy`. Solve or re-enter
  and watch the fade.
- **Notes:** Read-only. Do not decide Q-03. Do not enable `StartScene` in the build. T-180 still owns
  the `hub` hunt Play Mode check.

### T-182 — Confirm the amulet stars and symbols in Play Mode
- **Priority:** P2 · **Phase:** 1 · **Findings:** F08-101, F08-102
- **Problem:** The amulet audit was done from scripts and the test-scene YAML. Star clicks and symbol
  visibility still need a play session, and only if Q-06 keeps the puzzle.
- **Files:** Read-only.
- **Done when:** The work log records whether left and right click turn each star, and whether any
  symbol appears. If Q-06 cuts the puzzle, close this with that note.
- **Verify:** Open `Test Scenes/Amulet/Amulet Scene.unity` and enter Play Mode. Hover `Back`,
  `Middle`, and `Front`. Left-click and right-click each. Write down turns and whether a symbol
  becomes fully visible.
- **Notes:** Read-only. Do not decide Q-06. Nothing in `hub` uses this puzzle.

### T-176 — Keep the hunt panel open on the first trap
- **Priority:** P0 · **Phase:** 1 · **Findings:** F08-76, F08-86
- **Problem:** The first beartrap opens `BeartrapPuzzle`, then `HuntCheckSolved.Awake` hides it again.
  Floor music stops and `Hunter` plays with no panel on screen.
- **Files:** `HuntCheckSolved.cs`
- **Done when:** The first live trap leaves `BeartrapPuzzle` active; `Awake` does not hide the canvas it
  sits on; a later trap still opens the panel; `Jumpscare` can still be shown on timeout.
- **Verify:** Set `Clock` to 1680, step on the first live trap, and confirm the gear panel stays open.
  Step on a second trap after closing and confirm it opens again. Let one attempt time out and confirm
  `Jumpscare` appears.
- **Notes:** Confirm F08-76 in T-180 first if Play Mode is available. Do not change the 15-second timer
  or the fail teleport. T-152 still owns exit music.

### T-177 — Keep the hunt solved after the answer button
- **Priority:** P0 · **Phase:** 1 · **Findings:** F08-77, F08-81, F08-82
- **Problem:** `AnswerButton` clears `solved` in the same click that solves the hunt, so a later trap
  opens the panel again. The solved line never stays on screen.
- **Files:** `HuntCheckSolved.cs`. `hub.unity` only if the `AnswerButton` `onClick` list must change
  (scene lock).
- **Done when:** A match leaves `solved` true; later traps do not reopen the hunt; the trap that opened
  the attempt stays disabled; the player can see that the attempt succeeded, or the panel closes with
  that trap broken and no second open.
- **Verify:** Solve one hunt, walk onto another live trap, and confirm the panel stays closed. Confirm
  the solved trap sprite changed. Confirm whether `Puzzle Solved!` is visible.
- **Notes:** Do not change the three answer ranges. T-176 must land first if the first open still hides
  the panel. Other traps staying active after a solve is F08-82; disable the rest only if the owner
  wants the hunt to end after one solve.

### T-178 — Stop hunt rerolls while the panel is open and freeze movement
- **Priority:** P1 · **Phase:** 1 · **Findings:** F08-78, F08-79, F08-83
- **Problem:** The player can walk during the timer, and stepping on another trap rerolls the answers
  mid-attempt. Closing and reopening can keep a leftover timer and leftover gear facings.
- **Files:** `HuntCheckSolved.cs`, `GearRotation.cs`. `hub.unity` if `BeartrapPuzzle` is added to
  `PlayerMovement.Canvases` (scene lock).
- **Done when:** While `BeartrapPuzzle` is open, walking does not move the player and a second trap does
  not reroll the answers; a new open starts from 15 s with the three gears at slot 0, or the leftover
  state is written down as intended.
- **Verify:** Open the hunt, try to walk, and step onto a second trap if movement still works. Close
  with `ExitButton`, wait a few seconds, open again, and write down the timer and the three gear
  facings.
- **Notes:** Confirm F08-84 in T-180 before changing gear input. Do not change the 15-second length.
  T-141 still owns the player check on the trap collider.

### T-179 — Make a hunt timeout clear the live traps
- **Priority:** P1 · **Phase:** 1 · **Findings:** F08-80
- **Problem:** A timeout teleports the player to the basement and leaves the other traps active, so the
  hunt can start again at once.
- **Files:** `HuntCheckSolved.cs`
- **Done when:** After a timeout, the collected traps are inactive until `TrapController` turns them on
  again, or the current leave-them-on behaviour is written down as intended. The basement teleport and
  `Jumpscare` still happen.
- **Verify:** Let the timer reach 0. Confirm `Jumpscare`, the move to `HunterTPPoint`, and whether a
  remaining trap can still open the panel before the 120 s refresh.
- **Notes:** Do not change the teleport destination or the 3 s jumpscare hide. Trap refresh timing stays
  F07-16.

### T-180 — Confirm the scavenger hunt in Play Mode
- **Priority:** P2 · **Phase:** 1 · **Findings:** F08-76, F08-77, F08-78, F08-79, F08-80, F08-81, F08-84
- **Problem:** The hunt audit was done from scripts and `hub` YAML. First open, gear clicks, solve,
  exit music, and timeout still need a play session.
- **Files:** Read-only.
- **Done when:** The work log records whether the first trap leaves the panel open, whether gear clicks
  turn, whether a solve stays solved, whether exit restores floor music, and whether timeout jumpscares
  and teleports.
- **Verify:** Set `Clock` to 1680. Step on one live trap and write down the panel, `Hunter`, and floor
  music. If the panel is closed, step on a second trap. Click each gear with left and right. Solve with
  `AnswerButton` and try another trap. On a new attempt, exit without solving and listen for music. On
  another attempt, wait out the timer. Walk while the panel is open.
- **Notes:** Read-only. T-141 still owns Dining and the player check. T-152 still owns exit music.
  T-143 still owns Creep and trap Play Mode.

### T-171 — Put the pocket-watch panel on screen
- **Priority:** P0 · **Phase:** 1 · **Findings:** F08-65
- **Problem:** The open watch is centred on the top-right corner of the screen, so the player cannot read the
  numbers or reach the gears.
- **Files:** `hub.unity` (`Clock/Pocketwatch Puzzle` RectTransform and, if needed, its scale). Scene lock.
- **Done when:** At 16:9 and one other aspect ratio, the watch, all three gears, the three numbers and `Exit`
  are on screen and the gears can be clicked.
- **Verify:** Open it from the journal after midnight in Play Mode.
- **Notes:** The panel is 868 × 479 at scale 1.42, larger than the 978 × 550 canvas, so centring alone may clip it.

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

### 2026-12-23 11:22 · T-211 · grok-e3c7 · DONE
- **Changed:** F08 now records how the coin table is used after the opener, the three layouts and answers,
  the reward path, close and reset, the slideshow, and the floor-2 west-hall route from scene wiring.
  F08-02 was corrected: 14 of the 16 log strings are commented out. New findings F08-15 to F08-24. F08
  stays PARTIAL until T-212 to T-218 finish.
- **Files:** `docs/plan/features/F08-puzzles.md`, `docs/plan/BOARD.md`
- **Verified:** Read `TableManager.cs`, `CoinEnding.cs`, `PuzzleOpenerGA.cs`, `ContainerItems.cs`,
  `AllowPlayerMovementGA.cs`, `DoorTeleport.cs`, `Padlock.cs`, and `roomCntrl.cs` auto-door path. GUID
  search of `TableManager` and `CoinEnding`. Read `hub` YAML for `CoinPuzzle`, `table`, turn buttons,
  `Button Reset`, `Exit Button`, `CoinEndScene`, `VirtualContainer` ID 2, `Task_Inv`, `New PuzzleTable`,
  `Door(HubToWestHall)`, `Door(WestHallToHub)`, floor-2 and floor-3 `WestHallway`, `Pathway(HubToWH)`,
  `Pathway(WHToHub)`, and `LadderToF2` / `LadderToF3`. Unity CLI is not installed. **Not verified:** Play
  Mode solve, double-click turns (F08-21), slideshow timing, or a collider bypass of the padlock.
- **Follow-ups:** T-155 (solve, close, reset, reward), T-156 (Play Mode confirmation). T-144 still owns the
  opener wait. T-214 still owns the padlock. F03-17 still owns the five-slot journal.

### 2026-12-23 12:23 · T-212 · grok-7b12 · DONE
- **Changed:** F08 now records how the basement red book opens, draws, checks, resets, pages, and closes; the
  seven answer patterns; the four door lights; the three curse calls; and every reader of those flags.
  F08-06 and F08-11 were corrected. New findings F08-25 to F08-33. F08 stays PARTIAL until T-213 to T-218
  finish.
- **Files:** `docs/plan/features/F08-puzzles.md`, `docs/plan/BOARD.md`
- **Verified:** Read `drawingPuzzle.cs`, `DrawPoint.cs`, `DrawingHolder.cs`, `RedBookLineCntrl.cs`,
  `redbookOpener.cs`, `symbolUpdater.cs`, `libupdaterfin.cs`, `rightendingdoor.cs`, `AnxEffect.cs`,
  `AbandonmentEffect.cs`, `profaneEffect.cs`, `clockCntrl.activateProfane`, `AllowPlayerMovementGA.cs`,
  `PlayerMovement.cs` canvas freeze, `TaskListTracker.updateList`, and `sendMessage` `instaPlay`. GUID
  search of the seven in-scope scripts plus `rightendingdoor`. Read `hub` YAML for world `RedBook`, the
  `RedBook` canvas, three pages, `Exit`, `Check`, `Reset`, `LinePrefab`, 16 live points, seven answer
  boards, four door symbols, basement doors, `Library` `libupdaterfin`, and `PlayerMovement.Canvases`.
  Unity CLI is not installed. **Not verified:** Play Mode open, draw, check, line clicks, curse fire, or
  close from page 2.
- **Follow-ups:** T-157 (right-click after close), T-158 (close from page 2), T-159 (Play Mode
  confirmation). T-127 still owns the progression message. T-132 still owns curse re-fire. T-119 still owns
  the crucifix door.

### 2026-12-23 13:24 · T-213 · grok-k9m4 · DONE
- **Changed:** F08 now records midnight break, the hidden journal opener, gear clicks and coupling, answer
  ranges, solve, HUD restore, close, and every reader of `solved`. F08-01, F08-04, and F08-14 were
  re-checked. New findings F08-34 to F08-43. F08 stays PARTIAL until T-214 to T-218 finish.
- **Files:** `docs/plan/features/F08-puzzles.md`, `docs/plan/BOARD.md`
- **Verified:** Read `WatchCtrl.cs`, `AnswerCheckPocketWatch.cs`, `RotationBigGear.cs`, `RotationMedGear.cs`,
  `RotationSmallGear.cs`, `GearRotation.cs`, `ButtonConttl.cs`, `Inventory.Count` / `AddItem`,
  `clockCntrl` 1 AM / 2 AM, `PlayerMovement` canvas freeze, and `CraftingRecipe` / `ClockRecipie.asset`.
  GUID search of the five watch scripts plus `GearRotation` and `ButtonConttl`. Read `hub` YAML for `Clock`,
  `Clock Base`, `Pocketwatch Puzzle`, three gears, `Answer check`, `Exit`, `InstaSolve`, journal
  `Clock Puzzle`, `PlyInventory`, `PlayerMovement.Canvases`, and `Main Camera`. Unity CLI is not installed.
  **Not verified:** Play Mode open, click, hang, close, or HUD restore.
- **Follow-ups:** T-160 (open after midnight), T-161 (answer hang), T-162 (gear input after close), T-163
  (success, close, movement), T-164 (Play Mode confirmation). T-115 still owns the gear grant. T-105 still
  owns midnight timing. T-217 still owns `GearRotation`.

### 2026-12-23 14:24 · T-215 · grok-w3k8 · DONE
- **Changed:** F08 now records photo-wall shuffle, date sets, drag and slot rules, the missing solve check,
  how the player reads the four numerals, close, and every reader of those numerals. F08-12 was corrected:
  `Lock` starts inactive, so `Padlock.Start` runs after `PhotoController.Start`. New findings F08-44 to
  F08-53. F08 stays PARTIAL until T-214 and T-216 to T-218 finish.
- **Files:** `docs/plan/features/F08-puzzles.md`, `docs/plan/BOARD.md`
- **Verified:** Read `PhotoController.cs`, `LPhotoCntrl.cs`, `PicSlot.cs`, `PhotoPuzzleOpenerGA.cs`,
  `Padlock.cs`, `LockControl.cs`, `Item.cs`, `InventoryManager.cs` photo drop, `PhotoPuzzle.cs`,
  `ButtonConttl.cs`, and Photo 1–6 / `PhotoRecipie` assets from top to bottom. GUID search of
  `PhotoController`, `LPhotoCntrl`, `PicSlot`, and `PhotoPuzzleOpenerGA` in `.unity` / `.prefab` /
  `.asset`. Read `hub` YAML for `PhotoPuzzle`, `PhotoInterface`, six photos, six slots, `Exit Button`,
  `PhotoControllerHolder`, `New Photo Frame`, journal `Photo Puzzle`, `Lock` / `PadLockBody`, and
  `PlayerMovement.Canvases`. Read `StartScene` `PhotoController` wiring. Unity CLI is not installed.
  **Not verified:** Play Mode open, shuffle, drag, label clicks, or padlock match.
- **Follow-ups:** T-165 (snap back / fixed-slot overlap), T-166 (Play Mode confirmation). T-214 still owns
  the padlock. T-144 still owns the opener null check. T-309 still owns Item asset runtime state. T-129 /
  F04-15 still own the unused all-photos hint.

### 2026-12-23 15:23 · T-214 · grok-n8q2 · DONE
- **Changed:** F08 now records how the west-hall padlock opens, how each rotor steps, how the four photo
  numerals are checked, what a match unlocks, how `Exit` closes the canvas, and every reader of the lock.
  F08-12 was re-checked: `Lock` starts inactive and `PhotoControllerHolder` starts active, so
  `PhotoController.Start` assigns the photos before `Padlock.Start`. New findings F08-54 to F08-64. F08
  stays PARTIAL until T-216 to T-218 finish.
- **Files:** `docs/plan/features/F08-puzzles.md`, `docs/plan/BOARD.md`
- **Verified:** Read `Padlock.cs`, `LockControl.cs`, `LockUnlock.cs`, `DoorTeleport.cs`,
  `GameActionTrigger.cs`, `PhotoController.cs`, `PlayerMovement.cs` canvas freeze, `AllowPlayerMovementGA.cs`,
  `sendMessage.cs` `instaPlay`, `roomCntrl.cs` lock path, `AudioManager.Play`, `Item.cs` numeral, and
  `Lock.controller` / `PadlockOpen.anim` / `PadlockClosed.anim` from top to bottom. GUID search of
  `Padlock`, `LockControl`, and `LockUnlock` in `.unity` / `.prefab` / `.asset`. Read `hub` YAML for `Lock`,
  `PadLockBody`, four rotors, `Loop`, `Exit`, `Solved!`, `Door(HubToWestHall)`, `DoorTeleport`
  `RomanNumeralLocker`, disabled `roomCntrl`, `Message Padlock Hint`, `PhotoControllerHolder`,
  `PlayerMovement.Canvases`, and the live `AudioManager` sound names `Lock Turn` and `Success`. Unity CLI
  is not installed. **Not verified:** Play Mode open, rotor clicks, first-open throw, `Exit` click, solve,
  or west-hall teleport.
- **Follow-ups:** T-168 (hide lock after solve), T-169 (Play Mode confirmation). T-166 still owns the
  photo-wall numeral read. T-156 still owns a collider bypass of the padlock door. T-218 still owns
  unused `LockUnlock`.

### 2026-12-23 09:26 · T-160 · grok-k7p2 · VERIFY
- **Changed:** After midnight the journal `Clock Puzzle` button stays available, so the player can open
  `Pocketwatch Puzzle` without an Inspector enable. `ButtonConttl` still hides leftover `Coin Puzzle` and
  `Photo Puzzle`. `WatchCtrl` finds `Clock Puzzle` even while `Character Panel` is inactive, hides it
  before `Clock` 1680, and shows it from 1680 until the watch is solved. Midnight no longer opens
  `Inventory Canvas`. The 1680 break time and the Gear 1–3 grant are unchanged.
- **Files:** `3OclockHorror/Assets/Alpha Test/Scripts/Puzzles and UI/WatchCtrl.cs`,
  `3OclockHorror/Assets/Alpha Test/Scripts/Puzzles and UI/ButtonConttl.cs`,
  `docs/plan/features/F08-puzzles.md`, `docs/plan/BOARD.md`
- **Verified:** `unity recompile --project-path "D:\3OclockHorror-Fresh\3OclockHorror"` exit 0 after Play
  Mode on the shared editor had stopped. Console compile flag was clear. **Not verified:** Play Mode.
  The Unity editor lock was held by T-167, and that session was in Play Mode again before this task could
  take the lock.
- **To verify:** From a new `hub` run, confirm `Clock Puzzle` is hidden in the journal before midnight.
  Set `clockCntrl.Clock` to 1680. Confirm HUD `Clock Base` hides and `Inventory Canvas` stays closed.
  Open the journal and confirm `Clock Puzzle` is visible while Coin and Photo stay hidden. Click
  `Clock Puzzle` and confirm `Pocketwatch Puzzle` opens. Close it and confirm the HUD clock is still
  hidden. Solve the watch and confirm the HUD clock returns. Opening the watch can still hang on
  F08-35 / T-161.
- **Follow-ups:** none. T-161 still owns the answer hang. T-115 still owns the gear grant. T-164 still
  owns the full pocket-watch Play Mode pass.

### 2026-12-23 09:55 · T-161 · opus-r7m2 · VERIFY
- **Changed:** `Start` now redraws all three answers together until they differ, so it always finishes. Displayed
  ranges are unchanged (big 1–12, med 1–5, small 1–2). Gear coupling untouched.
- **Files:** `3OclockHorror/Assets/Alpha Test/Scripts/Clock Puzzle/AnswerCheckPocketWatch.cs`,
  `docs/plan/features/F08-puzzles.md`, `docs/plan/BOARD.md`
- **Verified:** Compiles. Play Mode in `hub`: set `Clock` to 1680, invoked the journal `Clock Puzzle` button;
  `Start` finished and filled the three texts. The old loop, replayed with a 1000-iteration cap, got stuck on 50 of
  3000 seeds. The new `Start` ran on all 3000 seeds, including those, with no duplicates and every value in each
  range seen.
- **Not verified:** The numbers cannot be seen on screen: the whole panel is placed off the top-right corner
  (F08-65, new task T-171). No mouse clicks on the gears.
- **To verify:** After T-171, open the watch and confirm the three numbers show.

### 2026-12-23 09:56 · T-171 · grok-a4n8 · VERIFY
- **Changed:** `Clock/Pocketwatch Puzzle` is now anchored to the canvas centre at (0, 0) and scaled to 0.78, so the panel fits the `Clock` canvas at 16:9 and 4:3.
- **Files:** `3OclockHorror/Assets/Alpha Test/scenes/hub.unity`
- **Verified:** Play Mode in `hub`: set `Clock` to 1680 and opened `Pocketwatch Puzzle`. At 1280×720 and 800×600 the panel, `BigGear`, `Medgear`, `SmallGear`, the three answer texts (`10`, `4`, `2`), and `Exit` were inside the screen. Game-view captures at 1280×720 showed the watch, gears, numbers, and `Exit`. A Unity save of the scene rewrote unrelated YAML, so that save was discarded and only the RectTransform lines were edited.
- **Not verified:** CLI pointer clicks reached `BigGear` and `UI.Select` went to Performed, but `Bigmovement` stayed 0. `OnMouseOver` never saw `Select.triggered` from the simulated click.
- **To verify:** Open the watch after midnight, left-click and right-click each gear, and confirm the gears turn.
- **Follow-ups:** none. T-164 still owns the full pocket-watch Play Mode pass.

### 2026-12-23 16:25 · T-216 · grok-h4t9 · DONE
- **Changed:** F08 now records how the four skulls turn, the three ordered layouts, candle toggles,
  hidden riddles, the Library diamond reward, and every reader of the solve. New findings F08-66 to
  F08-75. F08-07 now notes that the live skull scripts are attached in `hub`. F08 stays PARTIAL until
  T-217 and T-218 finish.
- **Files:** `docs/plan/features/F08-puzzles.md`, `docs/plan/BOARD.md`
- **Verified:** Read `Turn1GA.cs`–`Turn4GA.cs`, `UpdatePillarStage.cs`, `SkullEnd.cs`, `pillarCntrl.cs`,
  `LightCandleGA.cs`, `GameActionTrigger.cs`, `sendMessage.cs` `TriggerMessage`, and
  `TaskListTracker.cs` `Start` / `updateList` from top to bottom. GUID search of the seven skull
  scripts in `.unity` / `.prefab` / `.asset`. Read `hub` YAML for the four skulls, `SkullPuzObjects`,
  `Candle Left` / `Mid` / `Right`, `SkullRiddleCanvas`, `Riddle1`–`Riddle3`, `Message FinishPuzzle`,
  Library `Diamond`, `StatueRoom`, `LadderToF3`, `F2LadderPoint`, and `Door(WHToMBedroom)` /
  `Door(MBedToWHall)`. Unity CLI is not installed. **Not verified:** Play Mode turns, facings, candles,
  riddles, double press, or diamond activation.
- **Follow-ups:** T-172 (stage candles stay lit), T-173 (show riddles; owner may leave them hidden),
  T-174 (journal line and finish message), T-175 (Play Mode confirmation). T-119 still owns the ladder
  Play Mode check. T-146 still owns `leftSide`. T-128 still owns the statue-room enter message. T-112
  still owns `TriggerMessage`.

### 2026-12-23 17:21 · T-217 · grok-q2m8 · DONE
- **Changed:** F08 now records how a beartrap opens the hunt, the first-open `Awake` hide, gear input,
  the 15 s timer, the answer button, exit, timeout, and the disabled tutorial branch. New findings
  F08-76 to F08-90. F08-05 now counts 10 live lookups. F08 stays PARTIAL until T-218 finishes.
- **Files:** `docs/plan/features/F08-puzzles.md`, `docs/plan/BOARD.md`
- **Verified:** Read `HuntCheckSolved.cs`, `GearRotation.cs`, `ActivateBeartrap.cs`, `TrapController.cs`,
  `JumpscareCtrl.cs`, `ST_Cntrl.cs`, `EnterTheHouse.cs`, `FrontDoorPuzzle.cs`, `clockCntrl.cs` trap
  enable, `FloorAudioController.cs` `StopSoundTrack` / `CheckFloor`, and `PlayerMovement.cs` `Canvases`
  from top to bottom. GUID search of `HuntCheckSolved` and `GearRotation` in `.unity` / `.prefab` /
  `.asset`. Read `hub` YAML for `BeartrapPuzzle`, `AnswerCheck`, `Gear1`–`Gear3`, `Answer1`–`Answer3`,
  `AnswerButton`, `ExitButton`, `Timer`, `SolvedText`, `Jumpscare`, `TrapControl`, `HunterTPPoint`,
  `BasementMainRoom`, all 13 traps, `Player2` `Canvases`, and `Main Camera`. Read `StartScene`
  `AnswerCheck`, inactive `BearTrap`, and `EditorBuildSettings`. Unity CLI is not installed. **Not
  verified:** Play Mode first open, gear clicks, solve, exit music, timeout, or walking during the timer.
- **Follow-ups:** T-176 (first open stays up), T-177 (solve stays solved), T-178 (no mid-open reroll,
  freeze movement), T-179 (timeout clears traps), T-180 (Play Mode confirmation). T-152 still owns exit
  music. T-141 still owns Dining and the player check. T-218 still owns unused tutorial scripts. Q-03
  still decides `StartScene`.

### 2026-12-23 18:25 · T-218 · grok-p5n2 · DONE
- **Changed:** F08 now records the five unattached puzzle leftovers, the disabled `StartScene` front
  door and hunt tutorial, and the amulet test-scene stars. New findings F08-91 to F08-104. F08-07,
  F08-64, and F08-90 were re-checked. F08 `Audit: DONE`. Nothing under `3OclockHorror/` was edited.
  Q-03 and Q-06 were not decided.
- **Files:** `docs/plan/features/F08-puzzles.md`, `docs/plan/features/F00-project-wide.md`,
  `docs/plan/BOARD.md`
- **Verified:** Read `riddleOpener.cs`, `mover.cs`, `PhotoPuzzle.cs`, `photoTracker.cs`,
  `LockUnlock.cs`, `FrontDoorPuzzle.cs`, `EnterTheHouse.cs`, `BackImage.cs`, and `Combination.cs`
  from top to bottom. Also read `PuzzleOpenerScript.cs`, `HuntCheckSolved.cs`, `ActivateBeartrap.cs`,
  `GiveKey.cs`, and `ImagePopUp.cs` where the tutorial path uses them. GUID search of the nine T-218
  scripts across 145 `.unity` / `.prefab` / `.asset` / `.controller` / `.anim` / `.playable` files,
  then a class-name search. Read `StartScene` YAML for `FrontDoor`, `BearTrap`, `BeartrapPuzzle`,
  `AnswerCheck`, `AnswerButton`, `ExitButton`, `Need Key Message`, `Key Hint 2`, `Dark Key Sprite`,
  `DeadGuy`, and `Fade`. Read `Amulet Scene` YAML for `Back`, `Middle`, `Front`,
  `Combination Holder`, and `Main Camera`. Read `EditorBuildSettings` and
  `Key (Tuitorial Room).asset`. Unity CLI is not installed. **Not verified:** Play Mode of
  `StartScene` or the amulet scene. Those steps are T-181 and T-182.
- **Follow-ups:** T-181 (StartScene Play Mode, only if Q-03 keeps the scene), T-182 (amulet Play Mode,
  only if Q-06 keeps the puzzle). T-306 still deletes unused scripts after a fresh GUID check.
  T-307 still waits on Q-03 and Q-06.

### 2026-12-23 22:26 · T-176 · opus-r7m2 · DONE
- **Changed:** The first beartrap now leaves `BeartrapPuzzle` open. `Awake` no longer hides the canvas it sits on.
  `Jumpscare` is taken from the Inspector reference, because `Find` misses it while it is inactive. The 15-second
  timer and the fail teleport are unchanged.
- **Files:** `3OclockHorror/Assets/Alpha Test/Scripts/Puzzles and UI/HuntCheckSolved.cs`,
  `docs/plan/features/F08-puzzles.md`, `docs/plan/BOARD.md`
- **Verified:** Before the change, Play Mode confirmed F08-76: clock 1680, first trap left the panel closed, a second
  trap opened it. After the change, compiles. First trap left the panel open with the timer counting (screenshot).
  `ExitPuzzle` closed it. A later trap opened it again. Shortening the remaining timer showed `Jumpscare` and
  moved the player to the basement point. No exceptions in the new log lines.
- **Not verified:** Traps were opened by calling `Activate`, not by walking onto them. The second trap was turned
  back on by hand because exit deactivates every trap. Music was not checked by ear. `StartScene` was not played.
