# F06 — The Watcher

**Audit:** DONE (2026-12-23, T-206, grok-e4c2). Every script in the scope table was read. `hub.unity` was read for
component wiring, including the Watcher's Inspector lists, the three hallway doors, and the jumpscare objects.
Play Mode was not run.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/` | `WatcherAI.cs`, `WatcherHeadAnimation.cs` † |
| `Alpha Test/Scripts/InGame Actions/` | `WatcherHallway.cs` †, `JumpscareCtrl.cs` |

† unused in the shipped scene flow (GUID search on 2026-12-23). `WatcherHeadAnimation` and `WatcherHallway` are
attached nowhere. The three code matches for the name `WatcherHallway` are fields, not the unused class. The hallway
behaviour that runs is inside `WatcherAI` and `roomCntrl`.

Callers that live in other features, read for this audit and not owned here: `clockCntrl.cs` (enables the Watcher),
`roomCntrl.cs` (starts and ends hallway mode), `room.cs` (spawn points), `LightMatch.cs` (`TurnOffLight`),
`CandleScript.cs` and `LightCandleGA.cs` (candles), `AbandonmentEffect.cs` (sets `abandonment`),
`sendMessage.cs` (`TriggerCreepyFont`), `HuntCheckSolved.cs` (shows the `Jumpscare` canvas),
`PlayerMovement.cs` (`myRoom`, `changeRoom`).

## How it works today

### Objects in `hub`

One `Watcher` object holds `WatcherAI`, a sprite, `WatcherFace` (`WatcherFace.controller`, triggers `Left`,
`Forward`, `Right`), `Circles` (`CircleAnimator.controller`), and the three message objects
`WatcherMessages1/2/3`. The scene saves `Watcher` active; `clockCntrl.Start` then hides it.

`WatcherAI` in `hub`:

| Field | Value |
|---|---|
| `coolDownTimer` | 13 seconds (`ovTimer` is copied from this in `Start`) |
| `currentRoom` | `KitchenRoom` (`roomName` `Kitchen`, floor 1) |
| `player` | `Player2` |
| `inventoryUI` | `Inventory Canvas` (starts inactive) |
| `floor1Rooms` | Library, LivingRoom, KitchenRoom — each has one spawn |
| `floor2Rooms` | NWBedroom, SWBathroom, LadderRoom, WatcherHallway — each has one spawn |
| `floor3Rooms` | **null**, MasterBedroom (MasterBedroom has one spawn) |
| `eastHallway` | `WatcherHallway` (assigned, never read) |
| `Spawns` | `Spawn1`–`Spawn6` under `WatcherHallway/HWSpawns` |
| `startPoint` | `EastHallwayEntrance` in `RoomBeforeHallway` |
| `roomBFHallway` | `RoomBeforeHallway` (`roomName` `SEBathroom`, floor 2, empty spawn list) |
| `Fade` | root `Fade` canvas, starts inactive, has a `CanvasGroup` and `Canvas.controller` (`fadeOut` / `fadeIn`) |
| `watchClip` | `WatcherJumpscare`, clip `WatcherAnimationV2.mp4` (0.80 s), `PlayOnAwake` 1, starts inactive |
| `Mask` / `maskStartPosition` | `Abandonment/MaskPosition/Mask` and `MaskPosition`. `Abandonment` sits at x 966.61, off the mansion |
| `message1/2/3` | the three Watcher message objects; `playOnlyOnce` 1 |
| `waitTime` | 30 |

`clockCntrl` on `Player2` holds the `Watcher` object and caches `WatcherAI`. `WatcherTime` is 240.

The live candles are 57 `Candle.prefab` instances driven by `LightCandleGA`. One unpacked `CandleScript` remains on
`UnlockablePath/Floor1Hubroom/Candle/Flame`. `WatcherAI` only looks for `CandleScript` (F02-17).

### When the Watcher is on

Each indoor frame, `clockCntrl` turns the Watcher on once `Clock >= 240`, or earlier while
`watcherAI.WatcherHallway` is true. Otherwise it turns the Watcher off (`clockCntrl.cs:139-150`). While the player
is `Outside`, that block does not run, so the Watcher keeps whatever active state it last had (F05).

`WatcherAI.Start` copies `floor1Rooms` into `Rooms`, reads `CandleScript` children of the current room, hides
`Circles`, stores the cooldown, finds `SanityManager` on the player, caches `playerRoom` from
`PlayerMovement.myRoom`, and finds `AudioManager`.

### Room mode

`Update` always runs `CheckRoom`, `UpdateFace`, and `CheckCandles`.

`CheckRoom` sets `playerInRoom` from `currentRoom == playerRoom`. `playerRoom` is written in `Start` and again only
inside `ChangeRoom`. If the floors differ it calls `ChangeFloor`, which swaps `Rooms` to that floor's list. Floor 0
(basement) and any other number fall through to floor 1 (`WatcherAI.cs:458-475`).

`UpdateFace` measures the angle from the Watcher's right vector to the player and sets `Left` (121–180),
`Forward` (61–120), or `Right` (0–60). It sets a trigger every frame.

`CheckCandles` rebuilds `CandlesOn` from `Candles` whose `flame` is active and enabled. `candlesOut` true means at
least one of those candles is on. Prefab candles never enter this list.

If the inventory canvas is active, a lit candle remains, and `timerLock` is true, it blows out one candle and
starts the cooldown. Independently, while not in hallway mode:

- lit candles and the player elsewhere: `BlowOutCandle` runs every frame, with no cooldown;
- no lit candles, player elsewhere, `timerLock`: `MoveWatcher`, then the cooldown starts.

The cooldown counts down while `timerLock` is false. At zero, `timerLock` becomes true and the timer resets to 13.

`MoveWatcher` (`:271-337`):

- `emptyRoomCount` 0, 1, or 2: pick a random room from the current floor list, among the rooms that exist, have a
  spawn, and are not the current room. If there are none, stay in the current room. (Since T-136; before that, three
  identical branches picked any slot, including the null `floor3Rooms[0]`.)
- `emptyRoomCount` 3 or more: if the player's room has a spawn, `ChangeRoom(playerRoom)` and play `"Watcher room"`.
  Otherwise (for example `F1HubRoom`) make an ordinary random jump; the miss count keeps growing. `ChangeRoom` refuses
  a missing or spawnless target with a warning.
- After the jump, a miss increments `emptyRoomCount`; landing in the player's room resets it to 0.

`ChangeRoom` refreshes `playerRoom`, teleports to `target.getWatcherSpawn()`, stores `currentRoom`, and rebuilds
`Candles`. `getWatcherSpawn` picks a random entry of that room's `watcherSpawn` list (`room.cs:28-34`). Eighteen
rooms have an empty list (F02-12). The random floor lists only contain rooms that have a spawn. The forced jump
to `playerRoom` does not.

While `playerInRoom`, distance bands drive sound: 1.25 `"Watcher Far"`, 0.6 `"Watcher Close"`, 0.4
`"Watcher Scream"`. Farther than 1.25 stops Far and Close. Scream is never stopped. Each band's "already playing"
flag flips off on the next frame, so `Play` is requested again; `AudioManager.Play` ignores a sound that is
already playing (F06-04). `"Watcher Far"` and `"Watcher Close"` loop in the `hub` sound list; `"Watcher Scream"`
and `"Watcher room"` do not.

Within 0.4 and not in hallway mode, sanity falls by `2 * Time.deltaTime` each frame (about 2 per second) and
`SendMessageInOrder` runs. The three messages play one per close contact, 30 seconds apart, in order, through
`TriggerCreepyFont`. The lines are "I did not believe it at first…", "I was blind to the truth…", and "Do you like
my paintings?…".

`BlowOutCandle` plays `"Candle Blow Out"` and calls `CandleToggle(false)` on a random entry of `CandlesOn`.

### Hallway sequence

Three auto doors start hallway mode. All three sit on the room side, not on the hallway side, and all three
point `WatcherHallway` at the `WatcherHallway` room (floor 2):

| Door | Parent room | Destination point |
|---|---|---|
| `Door(NEBathToEastHall)` | `NEBedroom2` | `EntPoint(NEBaEh)` |
| `Door(SEBathToEHallway)` | `RoomBeforeHallway` | `EntPoint(SEBaEh)` |
| `Door(NEBedToEastHall)` | `NEBedroom1` | `EntPoint(NEBeEh)` |

The matching returns, `Door(EastHallToNEBath)`, `Door(EastHallToSEBath)`, and `Door(EastHallToNEBed)`, sit on
`WatcherHallway` and have `WatchHallwayTrigger` 0.

Step by step, entering through one of the three trigger doors:

1. The player walks into the auto trigger. `ChangeRoom` writes `myRoom` to the destination at once and starts the
   fade (`roomCntrl.cs:160-187`).
2. After the 0.3 s fade-in and the 0.6 s wait, if `WatchHallwayTrigger` is set, `ActivateHallway(true)` runs:
   `watcher.WatcherHallway = true`, `Circles` is shown, `ChangeRoom(WatcherHallway)` teleports the Watcher onto
   the hallway spawn, and `LightMatch.TurnOffLight(false)` hides the player's match (`:183-234`).
3. If `Clock` is still below 240, the next indoor `clockCntrl` frame sees `WatcherHallway` and enables the Watcher
   (`clockCntrl.cs:143-146`).
4. While `WatcherHallway` is true, `WatcherAI.Update` skips room jumps and candle blow-outs and calls
   `MoveWatcherHW` every frame: pick the spawn closest to the player, teleport there, log the spawn name, and
   clear `timerLock` (`WatcherAI.cs:478-486`).
5. Distance bands still run when `playerInRoom`. In hallway mode the 0.4 band does not drain sanity. The first
   frame inside 0.4 starts `PlayJumpscare`. `"Watcher Scream"` plays. Within 1.25, `Circles` is shown; farther
   than 1.25 it is hidden.
6. `Jumpscare` enables `Fade`, triggers `fadeOut`, and waits until `CanvasGroup.alpha >= 0.9`. `WatchVideo` then
   enables `WatcherJumpscare` and waits until the `VideoPlayer` is prepared and no longer playing. It never calls
   `Play()`; playback depends on `PlayOnAwake`. After the wait it moves the player to `EastHallwayEntrance`,
   calls `changeRoom(roomBFHallway)`, subtracts 18.19 sanity, and hides the video (`:557-601`).
7. `Fade` is enabled again, `fadeIn` plays, and the coroutine waits until alpha is 0, then hides `Fade`, triggers
   the player's `wake` animation, and sets `tick` back to 0.

Leaving the hallway: `myRoom` changes as soon as a return door starts. Each of the three trigger doors runs
`Update` every frame; when `myRoom` is not `WatcherHallway` they call `ActivateHallway(false)`, which clears the
flag, hides `Circles`, and turns the match back on (`roomCntrl.cs:82-96, 236-240`). If `Clock` is still below 240,
`clockCntrl` then hides the Watcher.

`WatcherHallway.cs` is an older copy of this sequence. It is not on any object. Its `MoveWatcherHW` walked the
spawn list by facing angle instead of picking the closest spawn.

### Abandonment

While `AbandonmentEffect.Activate` is true and the Watcher object is active, it sets `watcher.abandonment`
(`AbandonmentEffect.cs:42-47`). Each `ChangeRoom` then flips a coin: heads moves the Watcher as usual; tails
moves `Mask` to the target spawn, parks the Watcher on `MaskPosition`, still writes `currentRoom` to the target,
and sets `Candles` to null (`WatcherAI.cs:412-428`). Distance and drain use the Watcher's transform, so a decoy
jump leaves the body off the map. Candle counting for the abandonment drain is F05-13, not this script.

### The other two scripts

`WatcherHeadAnimation` is `UpdateFace` copied onto its own component. Nothing attaches it. The live face turn is
`WatcherAI.UpdateFace`.

`JumpscareCtrl` sits on the root `Jumpscare` canvas, which starts inactive and plays `HunterJumpScare.mp4`
(2.80 s, `PlayOnAwake` 1). While that object is active, the script counts 3 seconds and then hides it
(`JumpscareCtrl.cs:17-24`). `HuntCheckSolved` turns `Jumpscare` on when the scavenger hunt is lost
(`HuntCheckSolved.cs:80-83, 240`). `WatcherAI` does not use this canvas or this script. `GameObject.Find("Jumpscare")`
in `HuntCheckSolved.Awake` does not find an inactive object; that belongs to F08.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F06-01 | P1 | CODE | The Watcher's idea of the player's room is stale. `playerRoom` is written in `Start` and again only in `ChangeRoom`. `CheckRoom` compares against it every frame. After the player walks out, `playerInRoom` stays true, so the drain, messages, and proximity sounds continue until the next jump. After the player walks in, they stay false until the next jump | `WatcherAI.cs:91, 393-407, 411`; `playerRoom` is assigned nowhere else |
| F06-02 | P2 | CODE | `FindPlayerRoom()` returns the last room that is **not** the player's, and its result is never used. The three `MoveWatcher` branches for 0, 1, and 2 missed rooms are the same pick-and-jump | `WatcherAI.cs:271-318, 378-391` |
| F06-03 | P2 | CODE | Work repeated every frame: `UpdateFace` sets an animator trigger, `CheckCandles` rebuilds a list, hallway mode teleports and logs, the three trigger doors call `ActivateHallway(false)` whenever the player is not in the hallway, and with the player elsewhere `BlowOutCandle` runs each frame with no cooldown | `WatcherAI.cs:98-136, 354-376, 439-456, 478-486`; `roomCntrl.cs:82-96` |
| F06-04 | P2 | CODE | The "is this sound playing" flags flip on alternate frames (`else isScreamPlaying = false`), so `Play` is requested again and again. It sounds right only because `AudioManager.Play` ignores a sound that is already playing. `"Watcher Scream"` is never stopped | `WatcherAI.cs:152-242`; `AudioManager.cs:60` |
| F06-05 | P2 | CODE | `BlowOutCandle` checks `Candles` for null and indexes `CandlesOn`. It is safe only because every caller checks `candlesOut` first, and `CheckCandles` fills `CandlesOn` earlier in the same `Update` | `WatcherAI.cs:340-352, 107, 114-116, 127-129` |
| F06-06 | P3 | CODE | 612 lines in one class mixing movement, audio, messages, candles, the hallway sequence, and the jump-scare; unused `using System.CodeDom.Compiler` and `System.Security`; `eastHallway` is assigned in `hub` and never read | `WatcherAI.cs:1-6, 54-55`; `hub` `WatcherAI.eastHallway` |
| F06-07 | P1 | CODE | After three missed jumps the Watcher calls `ChangeRoom(playerRoom)`. `ChangeRoom` always calls `getWatcherSpawn()`. The player starts in `F1HubRoom`, whose spawn list is empty, and many other live rooms are empty too, so that jump indexes `[0]` of an empty array. `ChangeFloor` also treats the basement as floor 1. The jump throw is fixed by T-136 (confirmed in Play Mode: `F1HubRoom.getWatcherSpawn()` throws `IndexOutOfRangeException`); the basement mapping is unchanged | `WatcherAI.cs:319-322, 409-435, 458-475`; `room.cs:28-34`; `hub` `F1HubRoom` `watcherSpawn: []`; F02-12 |
| F06-08 | P0 | CODE | `floor3Rooms` has two slots: `{fileID: 0}` and MasterBedroom. On floor 3, `Random.Range(0, 2)` can pick the null slot, and `ChangeRoom` then calls `getWatcherSpawn` on null. Fixed by T-136 in code; the null slot is still in the scene | `hub.unity` `WatcherAI.floor3Rooms`; `WatcherAI.cs:277-285, 417, 433` |
| F06-09 | P1 | CODE | The Watcher never sees a lit prefab candle, so it never blows candles out and never waits on them before jumping. Confirmed: `CheckCandles` reads `CandleScript.flame`; the 57 live candles are `LightCandleGA`. The leftover `CandleScript` starts off (`LeaveOn` 0) | `WatcherAI.cs:86, 354-376, 435`; `Candle.prefab`; leftover on `UnlockablePath/Floor1Hubroom/Candle/Flame`; F02-17 |
| F06-10 | P1 | CODE | If the inventory is open, a candle is lit, the player is elsewhere, and `timerLock` is true, `Update` calls `BlowOutCandle` twice in one frame: once from the inventory branch, once from the player-elsewhere branch. `candlesOut` is not recomputed between them | `WatcherAI.cs:112-130` |
| F06-11 | P1 | SUSPECT | `WatchVideo` never calls `Play()`. It enables `WatcherJumpscare` (`PlayOnAwake` 1) and waits until `isPrepared`, then while `isPlaying`. If playback has not started on the frame prepare finishes, the wait ends at once, the player is moved, and 18.19 sanity is removed with no video. Confirm in Play Mode | `WatcherAI.cs:582-601`; `hub` `WatcherJumpscare` `PlayOnAwake: 1`, clip length 0.80 s |
| F06-12 | P2 | SUSPECT | After the hallway jumpscare, `tick` is set back to 0. The player is moved to `EastHallwayEntrance`. If that point is still within 0.4 of the Watcher, or hallway mode has not yet cleared, the jumpscare can start again | `WatcherAI.cs:164-170, 579, 597-598`; `roomCntrl.cs:90-94` |
| F06-13 | P2 | CODE | On a decoy jump, abandonment still writes `currentRoom` to the target room and parks the Watcher on `MaskPosition`. `CheckRoom` then treats the player as sharing the room, while distance is measured to the body off the map, so the decoy neither drains nor screams | `WatcherAI.cs:412-428, 149-151`; `hub` `Abandonment` at x 966.61 |
| F06-14 | P2 | CODE | `clockCntrl` writes `watcher.SetActive` every indoor frame. Enabling the Watcher for a hallway visit before 240 s runs `Start`, which hides `Circles` after `ActivateHallway(true)` showed them | `clockCntrl.cs:139-150`; `WatcherAI.cs:88`; `roomCntrl.cs:231` |
| F06-15 | P3 | CODE | After 10 retries `MoveWatcher` can still jump to the current room. `Jumpscare` enables `Fade` a second time after the video. `eastHallway` is unused | `WatcherAI.cs:278-283, 559, 569` |
| F06-16 | P3 | CODE | `WatcherHeadAnimation` and `WatcherHallway` are unused. `JumpscareCtrl` is the scavenger-hunt canvas timer, not part of the Watcher jumpscare | GUID search 2026-12-23; `JumpscareCtrl.cs:17-24`; `HuntCheckSolved.cs:240`; `hub` object `Jumpscare` |

F06-01 was `SUSPECT`. The writes to `playerRoom` are only `Start` and `ChangeRoom`, so the stale compare is now `CODE`. Play Mode is still the way to watch the drain continue after a door.

## Tasks

### T-111 — Watcher correctness
- **Priority:** P1 · **Phase:** 1 · **Findings:** F06-01, F06-02, F06-05, F06-09, F06-10
- **Files:** `WatcherAI.cs`.
- **Done when:** The Watcher always knows the player's current room; leaving its room stops the sanity drain and the
  proximity sounds at once; the unused room-index code is gone; candle code cannot index an empty list; a lit
  `LightCandleGA` candle counts as lit and can be blown out; an open inventory blows at most one candle per cooldown.
- **Verify:** Watch `sanityValue` in the Inspector: stand next to the Watcher, leave through a door, wait five seconds.
  Light a prefab candle in the Watcher's room and wait with the player elsewhere: the candle should go out. Open the
  inventory in a room with two lit candles and confirm only one goes out per 13-second cooldown.
- **Notes:** Do not change cooldowns, distances, sanity amounts, or the 30-second message spacing. Needs T-122 so
  `LightCandleGA` can report lit. Read F02-17. The per-frame work (F06-03, F06-04) is T-138. Spawn throws are T-136.
  The hallway video is T-137.

### T-136 — Stop Watcher jumps from throwing on a null or empty spawn
- **Priority:** P0 · **Phase:** 1 · **Findings:** F06-07, F06-08
- **Problem:** A jump to the player's current room, or a floor-3 random jump, can throw and stop the Watcher for the rest of the run. The player starts in `F1HubRoom`, which has no spawn.
- **Files:** `WatcherAI.cs`; `room.cs` (one added read-only method, `HasWatcherSpawn`, added by T-136; `getWatcherSpawn` stays with F02-12). `hub.unity` only if the null `floor3Rooms` slot must be cleared in the Inspector (scene lock).
- **Done when:** After three misses, a player standing in `F1HubRoom` does not cause an exception; a floor-3 jump never reads a null room; a room with no spawn is skipped or given a safe fallback. Cooldown and the three-miss rule stay as they are.
- **Verify:** Play `hub`, set `clockCntrl.Clock` to 240, stand in `F1HubRoom` until the Watcher has jumped four times, and check the Console. Repeat on floor 3 in MasterBedroom and in StatueRoom.
- **Notes:** Prefer a code guard over adding spawns. Do not add rooms to the floor lists unless a jump still cannot land. F02-12 is the empty-list throw; this task is the Watcher call sites.

### T-137 — Make the hallway jumpscare play through once
- **Priority:** P1 · **Phase:** 1 · **Findings:** F06-11, F06-12
- **Problem:** The hallway hit depends on `PlayOnAwake` and a wait that can skip the clip, and `tick` resets while the player may still be in range.
- **Files:** `WatcherAI.cs`.
- **Done when:** Touching the hallway Watcher plays `WatcherAnimationV2` through, then moves the player to `EastHallwayEntrance` in `SEBathroom` and removes 18.19 sanity once; a second play cannot start until the player has left the 0.4 band or the hallway.
- **Verify:** Confirm F06-11 first: enter `WatcherHallway` after the Watcher is active, walk into the Watcher, and watch whether the 0.80 s clip is visible. Then confirm one sanity hit and one teleport.
- **Notes:** Confirm F06-11 and F06-12 before changing the wait. Do not change the 18.19 amount or the video clip. `JumpscareCtrl` is not this sequence.

### T-138 — Cut Watcher per-frame work and sound-flag flicker
- **Priority:** P2 · **Phase:** 1 · **Findings:** F06-03, F06-04
- **Problem:** Hallway mode logs and teleports every frame, face triggers fire every frame, and proximity sounds are re-requested every other frame.
- **Files:** `WatcherAI.cs`.
- **Done when:** Hallway mode writes no per-frame log; a face trigger is set only when the facing band changes; Far, Close, and Scream start once per band and stop when the band ends; candle blow-out with the player elsewhere is on the cooldown, not every frame.
- **Verify:** Enter the hallway and confirm the Console is quiet; walk through the three distance bands and listen for one start and one stop per sound.
- **Notes:** Do not change the 1.25 / 0.6 / 0.4 distances or the 13-second cooldown. Door `Update` spam on `roomCntrl` stays with F02 unless this task must touch it; if so, add `roomCntrl.cs` to Files first.

### T-206 — Audit F06
- **Priority:** P1 · **Phase:** 2
- **Files:** Read-only for project files. Edits this file.
- **Done when:** The three unread scripts are described; the hallway sequence is documented step by step across `WatcherAI`,
  `roomCntrl`, and `clockCntrl`; the Inspector values that define difficulty (cooldown, spawn lists per floor) are recorded; new tasks are on the board; `Audit: DONE` is set.

## Work log

### 2026-12-23 06:25 · T-206 · grok-e4c2 · DONE
- **Changed:** F06 now describes every in-scope script, the `hub` Inspector values, room mode, the hallway sequence
  across `WatcherAI`, `roomCntrl`, and `clockCntrl`, abandonment decoy jumps, and the three message lines. Existing
  findings were re-read; F06-01 is now `CODE`. New findings F06-07 to F06-16. New tasks T-136, T-137, T-138. T-111
  now also covers candles and the double blow-out.
- **Files:** `docs/plan/features/F06-watcher.md`, `docs/plan/BOARD.md`
- **Verified:** Read `WatcherAI.cs`, `JumpscareCtrl.cs`, `WatcherHallway.cs`, `WatcherHeadAnimation.cs`, and the
  hallway and clock callers, top to bottom. GUID search: `WatcherAI` once in `hub` (plus unused Noah test scenes);
  `JumpscareCtrl` once in `hub` on `Jumpscare`; `WatcherHallway` and `WatcherHeadAnimation` attached nowhere.
  Counted floor lists, hallway doors, and spawn objects in `hub.unity`. Clip lengths from `ffprobe`. **Not
  verified:** Play Mode, so F06-11 and F06-12 stay `SUSPECT`. Unity CLI is not installed on this machine.
- **Follow-ups:** T-136 (P0 spawn throws), T-137 (hallway video), T-138 (per-frame work). T-111 notes updated.

### 2026-12-23 09:20 · T-136 · opus-r7m2 · DONE
- **Changed:** Watcher jumps can no longer throw or stop the Watcher. Random jumps choose only among floor-list rooms that exist and have a spawn, other than the current room, so the null `floor3Rooms[0]` is never read. If none qualify, the Watcher stays put. The forced jump after three misses goes to the player's room only if it has a spawn. Otherwise it is an ordinary random jump, and the miss count keeps growing, so the forced jump fires as soon as the player stands in a room with a spawn. `ChangeRoom` (also called by `roomCntrl` for the hallway) refuses a missing or spawnless target with a warning instead of throwing. The three identical `emptyRoomCount` branches became one. The unused `FindPlayerRoom`, `randInd`, and `plyIndex` (none serialized) were removed. Cooldown (13 s), the three-miss rule, the `"Watcher room"` sound, abandonment decoys, and every distance are unchanged. No scene edit: the null slot stays in `hub`.
- **Files:** `3OclockHorror/Assets/Alpha Test/Scripts/WatcherAI.cs`; `3OclockHorror/Assets/Alpha Test/Scripts/Game Managers/room.cs` (added `HasWatcherSpawn()` only; added to the task's file list first, and no task held `room.cs`).
- **Verified:** Compile with method A (`unity recompile`, exit 0). Play Mode in `hub` through the Unity CLI, with a windowless editor I started and closed. (1) Live state matched the findings: player in `F1HubRoom` (`HasWatcherSpawn` false), `floor3Rooms` = `NULL, MasterBedroom`. (2) Natural path, player standing in `F1HubRoom`: set `clockCntrl.Clock` to 240 with `script eval`, forced `emptyRoomCount` to at least 3, and shortened `coolDownTimer` so jumps came every frame or two. The Watcher went live and jumped between Library, LivingRoom, and KitchenRoom, with misses climbing from 4 to 9 and no Watcher exception. (3) Floor 3, calling `MoveWatcher` directly 50 times per case, with every fifth call forced: player in `StatueRoom` (no spawn): 0 throws, never the null slot, misses kept growing; player in `MasterBedroom`: 0 throws, forced jumps landed in MasterBedroom and reset misses to 0. (4) `F1HubRoom.getWatcherSpawn()` throws `IndexOutOfRangeException`, the call the old forced jump made, which confirms F06-07 at runtime. Apart from the two `AstarUpdateChecker` startup errors and the `NotifCntrl` flood below, the Console had 0 errors. **What these steps tested:** the states were set with `script eval` and reflection, so this tests the jump code, not a player walking there; the player was not moved in the world. Not tested: the hallway sequence and abandonment decoy jumps (their code paths are unchanged apart from the guard).
- **Seen while testing, not caused by this task:** `NotifCntrl.Update` threw about 2,000 errors in 30 seconds of `hub` (LeanTween out of tween slots, then `NullReferenceException` at `NotifCntrl.cs:48`), starting a few seconds into Play Mode, before the clock was touched. F11-09 is now `RUNTIME` P1, and task T-167 was added. Opening `hub` in the editor also marked it dirty without any edit; the change was discarded on close, and the file on disk is unchanged.
- **Follow-ups:** T-167 (notification tween flood). The stale `playerRoom` seen on the first floor-3 call is F06-01, already T-111.
