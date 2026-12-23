# F04 — Messages, notes, and narrative text

**Audit:** DONE (2026-12-23, T-204, grok-c4e1). Every script in the scope table was read. Scene wiring was checked by
GUID in the five scenes that hold these components. Play Mode was not run.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/Message Scripts/` | `sendMessage.cs`, `CallHouseText.cs`, `Writer.cs`, `Message.cs` |
| `Alpha Test/Scripts/Action Scripts/` | `OpenNotesGA.cs` |
| `Alpha Test/Scripts/Game Managers/` | `ObjectRender.cs` |
| `Alpha Test/Scripts/References for Prefabs/` | `NoteGO.cs` |
| `Alpha Test/Scripts/Tutorial Scripts/` | `DeleteAfterInteract.cs` |
| `Alpha Test/Scripts/` | `DisableTutorialMessages.cs`, `DisplayTextTimer.cs` † |
| `Assets/` (loose) | `slideShowCntrl.cs` †, `ImagePopUp.cs` ‡ |

† unused: GUID search on 2026-12-23 found no attachment in any `.unity`, `.prefab`, `.asset`, `.controller`, `.anim`, or
`.playable`, and no other script names the class. ‡ attached only in `StartScene` (2 instances), which is disabled in the build.

**Content inventory.** Narrative lines live on scene objects, not in code. T-204 re-counted **55 `sendMessage`
components and 125 lines** and wrote the checked list to
[docs/plan/reference/sendmessage-inventory.md](../reference/sendmessage-inventory.md) and
[sendmessage-inventory.json](../reference/sendmessage-inventory.json). The older root files `_sendmessage_report.md`
and `_sendmessage_inventory.json` still match those counts. The new files add hierarchy path and reachability.

World notes are a second text path: **17** `OpenNotesGA` + `ObjectRender` pairs in `hub`, listed under How it works.

## How it works today

### Typewriter messages

`Message` is a serializable class, not a component: `nameID` plus a `messagesToWrite` string array (`Message.cs:5-12`).

A `sendMessage` holds one `Message`, a `CallHouse` object, and four flags: `instaPlay`, `playOnlyOnce` (default true),
`destroyMessage`, and unused `StatueRoomMessageTriger`. Counts on 2026-12-23: 43 in `hub`, 2 on the main menu, 4 in
`End_Scene_Alpha`, 4 in `Ending`, 2 in `StartScene`. Every `CallHouse` field in those scenes is assigned.

On `Awake`, `instaPlay` with `playOnlyOnce` calls `PlayOnlyOnceTrigger()`; `instaPlay` alone calls `TriggerMessage()`
(`sendMessage.cs:17-27`). Three public methods then hand the lines to `CallHouseText`:

| Method | Honours `playOnlyOnce` | Honours `destroyMessage` | Creepy font |
|---|---|---|---|
| `TriggerMessage()` | no | yes | no |
| `PlayOnlyOnceTrigger()` | yes | yes, even if the message did not play | no |
| `TriggerCreepyFont()` | yes | no | yes |

`OnTriggerEnter2D` calls `TriggerMessage()` when the other collider's tag is `Message`, then sets `active`. Exit clears
`active` for any collider (`sendMessage.cs:76-88`). `Player2` is tagged `Player`. In `hub` the only `sendMessage`
objects with a collider are `Message FinishPuzzle`, `'Message Enter Statue room '`, and inactive `Test`.

`CallHouseText` owns the shared text box. Each of the five scenes has one `CallHouseText` and one `Writer`. `Awake`
finds `AudioManager` with `FindObjectOfType`, clears the queue, hides the black bar and mouse icon, and disables the
advance button (`CallHouseText.cs:26-37`). `SetActivateAndGrabString` sets font and colour on the shared `Text`, shows
the bar, and either starts the first line or appends to a queue already playing (`:87-123`). A click on the wired
button, or the 35-second autoplay timer, calls `ShowNewMessage`: finish the current typewriter, or dequeue the next
line, or close the box (`:39-85, 125-138`). Autoplay uses `Time.deltaTime` and runs even when the box is closed.
`StartTypingSound` / `StopTypingSound` call `manager.Play("TypeWriter")` and `Stop` with no null check (`:139-148`).
`ChangeAutoPlayText` is never called from a scene or another script. `destroyBlackTop` is set only on the game-over
`CallHouseText`.

`Writer` stores a static `instance` in `Awake` and advances every active `TextWriterSingle` in `Update` with
`Time.deltaTime` (`Writer.cs:13-16, 52-72`). `AddWriter_Static` does not null-check `instance`. An empty line makes
`characterIndex` become 1 and `Substring(0, 1)` throw (`:103`). No inventoried line is empty.

Callers in the shipped flow:

| Caller | Method | What it plays |
|---|---|---|
| Main menu Start / Credits buttons | `TriggerMessage` | opening narration; credits |
| `clockCntrl.PlayHourMessage` | `TriggerMessage` | hour lines; 5–8 PM and 10 PM skip when tutorial notes are off |
| `SanityManager.Update` | `TriggerMessage` | three sanity bands, once each after T-104 |
| `WatcherAI.SendMessageInOrder` | `TriggerCreepyFont` | three Watcher lines |
| `NPC.SendMessageInOrder` | `TriggerMessage` | three Blind Creep lines — see F04-12 |
| `PuzzleOpenerGA` on `New PuzzleTable` | `TriggerMessage` | coin intro, then `Reminder` |
| `PhotoPuzzleOpenerGA` on `New Photo Frame` | `TriggerMessage` | no-photo intro, then the one-line with-photo intro |
| `UpdatePillarStage` | `TriggerMessage` | statue puzzle complete |
| `rightendingdoor` | `PlayOnlyOnceTrigger` | crucifix-door hint |
| `TryingToLeaveEndingRoom` | `PlayOnlyOnceTrigger` then `TriggerCreepyFont` | leaving the ending room |
| `AltarCntrl` | `TriggerCreepyFont` / `TriggerMessage` | diamond / no-diamond final lines |
| `EscCntrl` | `TriggerCreepyFont` | cannot leave after an ending |
| `endScreenDisplay.Awake` | `TriggerMessage` | one random game-over line |
| `EndingFade` | `PlayOnlyOnceTrigger` | start line, then the matching ending |
| Button `SetActive(true)` + `instaPlay` | `Awake` | padlock hint; red-book intro after the book closes |

`PickUpLadder.CoinHint` is assigned, but `PickUpLadder` is disabled on `LadderToF3`. `WatchCtrl.MessageBreakClock` is
never read. `HuntCheckSolved.NeedKeyMessage` is never called. `PhotoPuzzle.cs` is fully commented out except
`StartPhotoPuzzle`, which still looks up `"Photo Frame"`.

`instaPlay` objects that start inactive and are never activated are listed in F04-13. The full reachable / orphaned
table is the inventory file.

### World notes

Each of the 17 notes in `hub` has two `GameActionTrigger`s. The press-`E` trigger runs `OpenNotesGA`. The auto trigger
shows the interact prompt on enter and hides it on exit. `OpenNotesGA.exitActions` is empty on every note, so walking
away does not close the note.

`NoteGO` on `Player2` publishes `SetUpNote` in `Start` with `PopupImage`, `NoteText`, the paper sprite, and the
transparent sprite (`NoteGO.cs:16-19`). Each `OpenNotesGA` subscribes in `OnEnable` (`OpenNotesGA.cs:17-24`).
`Action` copies `ObjectRender.Note` (the serialized `Note` field on `OpenNotesGA` is unused except as a leftover on
`F1HubRoom/Note`), swaps the sprite, shows `NoteText`, and sets `Time.timeScale = 0`. A second `E` clears the text,
restores the transparent sprite, and sets `timeScale` back to 1 (`:32-50`). That is the only gameplay write of
`Time.timeScale` (F01-07, F11-01).

The note canvas object `Image` is saved with `localScale` 0 and a `CanvasScaler` in Scale With Screen Size mode.
`PopupImage` starts on the transparent sprite. Whether the scaler restores a visible scale is Play Mode (F04-17).

`F1HubRoom/Note` has `ObjectRender` disabled. `GetComponent<ObjectRender>()` still returns a disabled component, so the
text can still be read.

`timeScale = 0` also freezes `Writer` and `CallHouseText` autoplay, because both use `Time.deltaTime`.

### Tutorial and leftover text

`DisableTutorialMessages` (two objects in `hub`: `Tutorial Notes Options` and `DisableTurorialMessages`) finds
`Player2` and every object tagged `TutorialMessage` in `Awake`. The options toggle calls `SetTutorilText`, which
`SetActive`s those objects and `clockCntrl.StopTutorialNotes` (`DisableTutorialMessages.cs:10-23`). The five tagged
objects are the 5–8 PM and 10 PM message holders. Deactivating them does not by itself stop `TriggerMessage`; the
clock flag does.

`DeleteAfterInteract` in `hub` is only `BasementMainRoom/Door/DoorKeyHint`. All four use-flags are 0, so it fades the
sprite in on trigger enter and never marks `isDone`. `StartScene` has six more instances. `Awake` requires a
`SpriteRenderer`. It builds its own `UniversalControls` and disables it in `OnDisable`.

`DisplayTextTimer` would clear a `Text` after `timer` seconds. `slideShowCntrl` would fade two or three images, then
`SetActive` a `FinalMessage` object. Neither is attached anywhere. `slideShowCntrl.LoadImage3` tweens `imagetwo` after
already hiding it (`slideShowCntrl.cs:39-45`). `ImagePopUp` fades a sprite in, waits `timer` seconds, fades out, and
destroys itself; both instances are in `StartScene`.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F04-01 | P1 | CODE | The three trigger methods disagree. `TriggerMessage()` ignores `playOnlyOnce`; `PlayOnlyOnceTrigger()` honours it; `TriggerCreepyFont()` honours it but ignores `destroyMessage`. Most callers use `TriggerMessage()`. T-104 added caller-side guards on `SanityManager`, so F05-02 no longer fires every frame, but any other unguarded `TriggerMessage` caller can still replay a play-once line | `sendMessage.cs:46-74`; `SanityManager.cs:49-64` |
| F04-02 | P2 | CODE | `"TypeWriter"` is not in the `hub` copy of the sound list, so typing is silent when `hub` is played directly. `StartTypingSound` also has no null check, so a scene with no `AudioManager` (for example `End_Scene_Alpha` opened on its own) throws on the first line | `CallHouseText.cs:29, 139-147`; BASELINE section 9 |
| F04-03 | P2 | CODE | Font and colour are set on the shared text box when a message arrives, not per line. A creepy message arriving while normal lines are queued turns the rest of the queue red, and the reverse | `CallHouseText.cs:87-98` |
| F04-04 | P2 | CODE | `Writer.instance` is overwritten by whichever scene's `Writer` woke last, and its static methods do not check it. It works today only because of the order scenes load and unload in | `Writer.cs:9-26, 36-39` |
| F04-05 | P3 | CODE | The autoplay countdown runs every frame even when no message is showing, and every 35 seconds it "closes" an already closed box, starting a tween each time | `CallHouseText.cs:39-59, 61-75, 125-138` |
| F04-06 | P3 | CODE | Each `sendMessage` looks up `CallHouseText` with `GetComponent` on every trigger, and all 55 hold their own Inspector reference to the same object | `sendMessage.cs:48, 58, 71` |
| F04-07 | P3 | CODE | Text defects visible to the player: lines ending in stray `'` or `"` characters and carriage returns, a `Test` message object in `hub` ("test 1", "test 2", currently inactive), and duplicated message objects. Live photo lines sit on `New Photo Frame`; the inactive `Photo Frame` still holds a second copy of each | `_sendmessage_report.md`; `hub` objects `Test`, `Photo Frame`, `New Photo Frame` |
| F04-08 | P3 | CODE | Dead code: a commented-out timer prototype, the unused `dialogProgress` field, a leftover `Debug.Log("Triggered")`, and unused `StatueRoomMessageTriger` (set on the two statue-room messages, never read) | `sendMessage.cs:14, 30-44, 82`; `CallHouseText.cs:8`; `hub` `StatueRoomMessageTriger: 1` on those two objects |
| F04-09 | P1 | CODE | All four game-over `sendMessage` objects are active with `instaPlay` and `playOnlyOnce`. On load each `Awake` queues its line, then `endScreenDisplay.Awake` calls `TriggerMessage` on one of them again. The player is given every game-over line, plus a repeat, instead of one random line. Seen in Play Mode during T-103: each load of the game-over scene also logs a `NullReferenceException` (`sendMessage.Awake` → `CallHouseText.SetActivateAndGrabString:103`, because the text box has not run `Awake` yet) | `End_Scene_Alpha.unity` four objects `m_IsActive: 1`, `instaPlay: 1`; `sendMessage.cs:17-22`; `endScreenDisplay.cs:20-34` |
| F04-10 | P1 | CODE | Opening a note sets `Time.timeScale = 0`. The press-`E` trigger has empty `exitActions`, so walking away leaves the note open and the game frozen until the player comes back and presses `E` again | `OpenNotesGA.cs:41, 49`; all 17 note triggers in `hub` have `exitActions: []` |
| F04-11 | P2 | CODE | `Writer.Update` throws on an empty string: `characterIndex` becomes 1 and `Substring(0, 1)` is past the end. No current inventory line is empty | `Writer.cs:103-104` |
| F04-12 | P1 | CODE | The three Blind Creep messages never play. `TheBlindCreep`'s `NPC` has `BCMessage1/2/3` unassigned (`fileID: 0`), and F07-02 already records that `messageOrder` starts at 0 so `SendMessageInOrder` never enters its branches | `hub.unity` `TheBlindCreep` `NPC` fields; `NPC.cs:14, 226-243` |
| F04-13 | P1 | CODE | Three `instaPlay` messages never start. `RedBook Progression Message` stays inactive when `redbookOpener` opens the book. `Complete Ending Message` stays inactive when `AltarCntrl` activates `DiamondEnding`. `Diamond Ending message` is a child of inactive `ScreenTwo`; `DiamondCntrl` activates `LeftEndScreen`, and nothing in the scene references `ScreenTwo` | `redbookOpener.cs:36-38`; `AltarCntrl.cs:63-64`; `DiamondCntrl.cs:52`; `hub` objects named above, all `instaPlay: 1` |
| F04-14 | P2 | CODE | `'Message Enter Statue room '` only fires from `OnTriggerEnter2D` for tag `Message`. `Player2` is tagged `Player`, and no script calls that `sendMessage`. The statue-room enter line does not play for the player | `sendMessage.cs:76-81`; `hub` `Player2` tag `Player`; object `'Message Enter Statue room '` |
| F04-15 | P2 | CODE | Live `New Photo Frame` uses `PhotoPuzzleOpenerGA` with two hints and never plays `Message All Photo Found`. The leftover inactive `Photo Frame` still has `PuzzleOpenerScript` wired to the unused copies, including the all-photos line | `hub` `PhotoPuzzleOpenerGA.SendMessageList` fileIDs `706347108`, `2057724692`; `PuzzleOpenerScript` on inactive `Photo Frame` |
| F04-16 | P2 | CODE | `Message CoinHint` is only called from `PickUpLadder`, which is disabled on `LadderToF3`. The ladder-mending hint does not play in the shipped flow | `PickUpLadder.cs:56`; `hub` `LadderToF3` `PickUpLadder` `m_Enabled: 0` |
| F04-17 | P2 | SUSPECT | The note canvas `Image` is saved at `localScale` 0. `OpenNotesGA` changes the sprite and `NoteText` and never scales the canvas. A `CanvasScaler` may restore scale at runtime. Confirm in Play Mode that a note is actually visible | `hub` object `Image` `m_LocalScale: {x: 0, y: 0, z: 0}`; `OpenNotesGA.cs:36-41` |
| F04-18 | P3 | CODE | `OnTriggerExit2D` clears `active` for any collider, not only tag `Message`. A second body leaving the trigger re-arms it while the first is still inside | `sendMessage.cs:85-88` |
| F04-19 | P3 | CODE | `DeleteAfterInteract` on `DoorKeyHint` has every use-flag off, so the hint can fade in and never finish. `DisableTutorialMessages.Awake` uses `FindGameObjectsWithTag`, which skips inactive objects | `hub` `DoorKeyHint` flags; `DisableTutorialMessages.cs:13` |
| F04-20 | P3 | CODE | `slideShowCntrl.LoadImage3` fades `imagetwo` after hiding it, and `Ending` fades `imagetwo` again. Unused today (F04 unused list) | `slideShowCntrl.cs:39-55` |

## Tasks

### T-112 — Make message triggering consistent
- **Priority:** P2 · **Phase:** 1 · **Findings:** F04-01, F04-02, F04-03, F04-04
- **Problem:** Whether a message repeats depends on which method the caller happened to use, which is the root of several per-frame bugs elsewhere.
- **Files:** `sendMessage.cs`, `CallHouseText.cs`, `Writer.cs`.
- **Done when:** `playOnlyOnce` and `destroyMessage` behave the same whichever method is called; a message set to play once
  never plays twice even if its trigger is called every frame; font and colour apply to the lines of the message that asked
  for them; a missing `AudioManager` or sound produces one clear warning instead of an exception.
- **Verify:** Trigger a play-once message from two systems; queue a creepy message behind a normal one; open `End_Scene_Alpha` alone in the editor.
- **Notes:** Keep the three public method names, since 46 call sites and Inspector button events use them. Do this before
  T-104, which then needs less code. Changing the `hub` sound list is T-302, not this task. T-104 already guards the three
  sanity callers; this task still has to make `TriggerMessage` itself honour play-once.

### T-204 — Audit F04
- **Priority:** P1 · **Phase:** 2
- **Files:** Read-only for project files. Edits this file.
- **Done when:** Every script in scope is described; the `sendMessage` inventory is re-checked against the scenes and either
  moved into `docs/plan/reference/` or regenerated there; every message with no trigger ("Trigger: component" only in the
  report) is listed as reachable or orphaned; new tasks are on the board; `Audit: DONE` is set.

### T-124 — Play one game-over message
- **Priority:** P1 · **Phase:** 1 · **Findings:** F04-09
- **Problem:** The game-over scene queues all four `instaPlay` lines, then `endScreenDisplay` plays one of them again.
- **Files:** `endScreenDisplay.cs`, `End_Scene_Alpha.unity` (scene lock). Prefer turning `instaPlay` off on the four objects
  so `endScreenDisplay` remains the only trigger.
- **Done when:** Loading the game-over scene shows exactly one of the four lines, chosen at random, with no extra queued lines.
- **Verify:** Die or open `End_Scene_Alpha` after a normal menu → `hub` session. Click through the typewriter. Only one
  game-over sentence should appear. Repeat a few times and confirm more than one sentence can be chosen.
- **Notes:** T-103 must land first or the scene may never load cleanly. Do not rewrite the four sentences.

### T-125 — Assign the Blind Creep message references
- **Priority:** P1 · **Phase:** 1 · **Findings:** F04-12, F07-02
- **Problem:** Even after T-106 fixes `messageOrder`, the three hits still call null `BCMessage` fields.
- **Files:** `hub.unity` (scene lock). Read `NPC.cs`; do not edit it here.
- **Done when:** `TheBlindCreep` `NPC.BCMessage1/2/3` point at `TheBlindCreep/BCMessage1/2/3`.
- **Verify:** After T-106, get hit three times and confirm the three lines play in order, once each.
- **Notes:** Needs T-106. Do not take this while another task holds the `hub.unity` lock. T-106 does not list `hub.unity`.

### T-126 — Close a note when the player walks away
- **Priority:** P1 · **Phase:** 1 · **Findings:** F04-10, F04-17
- **Problem:** A note pauses the game and stays open if the player leaves the trigger, so the run can freeze with no prompt.
- **Files:** `OpenNotesGA.cs`. Confirm F04-17 in Play Mode before changing canvas scale.
- **Done when:** Leaving the note trigger, or pressing `E` again, hides the note and restores `Time.timeScale` to 1. Opening
  a note shows the paper and the text.
- **Verify:** Open each of two notes, walk away without pressing `E`, and confirm time runs and the note is gone. Then open
  one and close it with `E`. If the note never appears, record F04-17 as confirmed and stop for a follow-up.
- **Notes:** Nested pause with the pause menu is T-117. Do not change note wording. `GameActionTrigger` player checks stay with T-107.

### T-127 — Start the ending and red-book messages that never activate
- **Priority:** P1 · **Phase:** 1 · **Findings:** F04-13
- **Problem:** Three `instaPlay` lines are never shown: red-book progression, complete ending, and diamond ending.
- **Files:** `hub.unity` (scene lock). Read `redbookOpener.cs`, `AltarCntrl.cs`, `DiamondCntrl.cs`; change those scripts only
  if activating the existing object is not enough, and add the script to this list first.
- **Done when:** Opening the red book, finishing the complete ending, and taking the diamond each play the matching
  `instaPlay` message once.
- **Verify:** Open the red book and confirm the progression lines. Reach the diamond ending and the complete ending and
  confirm those lines. Do not change the sentences.
- **Notes:** Scene lock required. `ScreenTwo` also holds the diamond-ending UI; say in the log whether that screen appeared.

### T-128 — Play the statue-room enter message for the player
- **Priority:** P2 · **Phase:** 1 · **Findings:** F04-14, F04-18
- **Problem:** The statue-room enter line waits for a collider tagged `Message`. The player is tagged `Player`.
- **Files:** `sendMessage.cs`.
- **Done when:** Walking into `'Message Enter Statue room '` plays that line once for the player, and a non-player collider
  does not fire it. Exit only re-arms the trigger for the same tag.
- **Verify:** Enter the statue room and confirm the line. Leave and re-enter: play-once / destroy flags on that object
  should keep it from repeating (`destroyMessage` is set).
- **Notes:** Do not retag `Player2`. `Message FinishPuzzle` also has a `Message`-tag trigger; the puzzle already calls
  `TriggerMessage` from `UpdatePillarStage`.

### T-129 — Play the live photo-frame and ladder hints
- **Priority:** P2 · **Phase:** 1 · **Findings:** F04-15, F04-16
- **Problem:** Finding every photo never plays `Message All Photo Found`, and the ladder hint never plays because
  `PickUpLadder` is disabled.
- **Files:** `hub.unity` (scene lock). Read `PhotoPuzzleOpenerGA.cs` and `PickUpLadder.cs`. Add a script to this list before editing it.
- **Done when:** Collecting every photo and closing the live photo puzzle plays the all-photos line once. The ladder hint
  plays when the player first learns the ladder is needed, without re-enabling a disabled pickup unless that is already
  the live path.
- **Verify:** Open `New Photo Frame` with no photos, with some photos, and after all photos are placed. Confirm which
  lines play. Walk the ladder room and record whether any ladder hint appears.
- **Notes:** F08 owns the photo puzzle itself. This task only restores the missing narrative calls. Leave the inactive
  `Photo Frame` copies for T-402 / cleanup.

### T-402 — Clean up message text
- **Priority:** P3 · **Phase:** 4 · **Findings:** F04-07
- **Files:** `hub.unity`, `Main_Menu_Alpha_(options).unity`, `Ending.unity`, `End_Scene_Alpha.unity` (scene locks), guided by
  `docs/plan/reference/sendmessage-inventory.md`.
- **Done when:** No line shows stray punctuation or control characters, the `Test` message is gone, and duplicated message objects are resolved.
- **Notes:** Wording changes beyond typos are the owner's call. List every edited line in the log so the owner can review the text.

## Work log

### 2026-12-23 04:25 · T-204 · grok-c4e1 · DONE
- **Changed:** F04 now describes every in-scope script, the typewriter path, the 17 world notes, and tutorial leftovers.
  The 55 `sendMessage` components and 125 lines were re-counted and written to `docs/plan/reference/`. Messages that the
  old report marked "Trigger: component" only are listed as reachable or orphaned. Existing findings F04-01 to F04-08
  were re-checked; F04-01 still holds, with a note that T-104 guards the sanity callers. New findings F04-09 to F04-20.
  Added T-124 through T-129.
- **Files:** `docs/plan/features/F04-messages-narrative.md`, `docs/plan/BOARD.md`,
  `docs/plan/reference/sendmessage-inventory.md`, `docs/plan/reference/sendmessage-inventory.json`
- **Verified:** Read all 12 scripts in the scope table. GUID-searched scenes and prefabs. Parsed the five scenes for
  every `sendMessage`, `CallHouseText`, `Writer`, note, and tutorial component, plus caller fields and button events.
  Counted 55 components and 125 lines. Did not run Play Mode, so F04-17, note visibility, and the live game-over queue
  stay unobserved. Unity CLI was not installed on this machine.
- **Follow-ups:** T-124, T-125, T-126, T-127, T-128, T-129. T-106 still owns `NPC.messageOrder`; T-125 assigns the
  `hub` references. T-112 should still make `TriggerMessage` honour play-once.

### 2026-12-23 11:30 · T-124 · opus-r7m2 · DONE
- **Changed:** `instaPlay` is off on `GameOverMessage1`–`4`, so only `endScreenDisplay` plays a line. Its random pick
  moved from `Awake` to `Start`, after the text box has set itself up. Sentences unchanged.
- **Files:** `3OclockHorror/Assets/endScreenDisplay.cs`,
  `3OclockHorror/Assets/Alpha Test/scenes/End_Scene_Alpha.unity` (four `instaPlay` values),
  `docs/plan/features/F04-messages-narrative.md`, `docs/plan/BOARD.md`
- **Verified:** Compiles. Play Mode: died by setting sanity to 0 in `hub`, then Restart, ten times in one session,
  after eight earlier deaths. Each load showed one sentence with nothing queued, one advance closed the box, all
  four sentences appeared, and the log had no exceptions (the earlier `sendMessage.Awake` error is gone).
- **Not verified:** Advancing was done by calling `ShowNewMessage`, not by clicking. Not entered through the main
  menu, and no player build.
