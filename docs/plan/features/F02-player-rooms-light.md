# F02 — Player, rooms, doors, and light

**Audit:** DONE (2026-12-23, T-202, grok-9b94). Every script in the scope table was read. `hub.unity` was read for
component wiring, including 57 `Candle.prefab` instances, which a GUID search of unpacked scene objects misses.
Play Mode was not run.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/` | `PlayerMovement.cs`, `LightMatch.cs`, `Match.cs` †, `FlickLight.cs`, `CandleScript.cs`, `DestroyMask.cs`, `FloorChanger.cs` †, `StairTransition.cs` †, `SightScript.cs` † |
| `Alpha Test/Scripts/Game Managers/` | `room.cs`, `roomCntrl.cs`, `pim.cs` |
| `Alpha Test/Scripts/Action Scripts/Door Teleport/` | `DoorTeleport.cs` |
| `Alpha Test/Scripts/Action Scripts/` | `LightCandleGA.cs` |
| `Alpha Test/Scripts/InGame Actions/` | `TeleportPoint.cs`, `PlaceLadder.cs` |
| `Assets/` (loose) | `PickUpLadder.cs`, `SnowParticleControl.cs` |
| Prefabs | `Alpha Test/Prefabs/Candle.prefab` (57 instances in `hub`) |

† unused in the shipped scene flow (GUID search on 2026-12-23). `Match` and `StairTransition` are attached nowhere.
`FloorChanger` and `SightScript` appear only in unused test scenes. `PlaceLadder` and `PickUpLadder` are still on
`LadderToF3` in `hub`, but both components are disabled.

## How it works today

### Player

`PlayerMovement`, `LightMatch`, `SanityManager`, `clockCntrl`, and `pim` sit on `Player2` (tag `Player`). Six other
scripts find that object by the name `"Player2"`. `pim` is a singleton with `DontDestroyOnLoad` commented out; nothing
reads `pim.instance`.

Movement is read from `MovePlayer` in `Update` and applied with `Rigidbody2D.MovePosition` in `FixedUpdate`
(`PlayerMovement.cs:80-91, 123-129`). `moveSpeed` is 1.5. Movement is blocked while any object in `Canvases` is active:
Inventory Canvas, BCKnockout, RedBook, Lock, CoinPuzzle, PhotoPuzzle (`hub` `PlayerMovement.Canvases`). `Update` sets
`canMove` false when a canvas is active and never sets it true again; close buttons and `AllowPlayerMovementGA` call
`ChangeCanMove(true)`. The journal is **not** in that list. `Journal` on `Player2` stays active the whole run;
`JournalToggle` only tweens local X (F01). Footsteps require `!Journal.activeSelf`, so they never start (F02-13).

`myRoom` starts as `F1HubRoom`. `playerFloor` starts as `"FirstFloor"`. `getJournal()` returns `Canvases[2]`, which is
RedBook, and nothing calls it. Diagonal input sets both a horizontal and a vertical walk bool.

The camera does not use `room.cameraPoint`. `hub` has a Cinemachine camera whose Follow target is `Player2`'s transform.
No project script reads `getCameraPoint` or `GetCameraPoint`.

### Rooms

There are 27 `room` components in `hub`. Each holds `roomName`, `floorNum` (0 basement, 1 first, 2 second, 3 third),
`roomObject`, `cameraPoint`, optional Watcher spawn points, and an unused `entrance` collider. There is no room manager.
"Which room is the player in" is whatever was last written to `PlayerMovement.myRoom`.

Several `roomName` values do not match the GameObject name: `SEBathroom` lives on `RoomBeforeHallway`, `SEBedroom` on
`NEBedroom3`, `NEBathroom` on `NEBedroom2`, `NEBedroom` on `NEBedroom1`, `HubRoom` on `UnlockablePath`. Two rooms are
named `WestHallway` (floors 2 and 3). `Collections`, `Kitchen`, and `DiningRoom` sit on objects whose names end in a
space. Clock, audio, and footsteps compare `"Outside"` and `"F1HubRoom"` as strings.

Eighteen rooms have an empty `watcherSpawn` list. `getWatcherSpawn()` calls `Random.Range(0, 0)` and indexes `[0]`,
which throws (`room.cs:28-34`). The Watcher's current floor lists only use rooms that do have a spawn, so this stays a
trap for any later jump into those rooms. `ChangeFloor` treats floor 0 as unknown and falls back to floor 1
(`WatcherAI.cs:458-475`).

### Floors

`room.floorNum` is what the Watcher uses. `PlayerMovement.playerFloor` is what `FloorAudioController` and
`NPC.changeRoomList` use. In `hub` the live floor changes are eleven `roomCntrl` doors (stairs, ladders, outside and
basement exits) plus `DoorTeleport` on `LadderToF3`. None of those write `playerFloor`. The only writers in the shipped
flow are disabled `PlaceLadder` and the Blind Creep hit, which forces `"FirstFloor"` (`NPC.cs:213`). After the player
climbs the stairs, floor audio and the Blind Creep's room grid stay on the first floor (F02-14).

### Doors in `hub` (counted 2026-12-23)

`roomCntrl` (53): current room is `GetComponentInParent<room>()`; destination is the `room` on the grandparent of
`entrancePointRoom` (`roomCntrl.cs:47-50`). Walking into a player-tagged collider either starts the fade at once
(`transitionOnOff`) or subscribes `Interact.performed`. Auto doors never read `locked`. `OnTriggerExit2D` drops the
`E` subscription for **any** collider. Enemies with an `NPC` component swap `myRoom` between the two sides.

| Kind | Count | Notes |
|---|---|---|
| Auto (`transitionOnOff` 1) | 51 | Includes 11 cross-floor stairs, ladders, and outside/basement doors |
| Press `E` (`transitionOnOff` 0) | 2 | `Pathway(EHToHub)` is inactive; `Door(HubToWestHall)` has `roomCntrl` disabled |
| `locked` 1 | 3 | `Pathway(WHToHub)` is auto, so the lock is ignored; the other two are the inactive path and the disabled padlock `roomCntrl` |
| Key assigned, `locked` 0 | 2 | `Door(MirrorToEHall)` has `YellowKey`; `Door(WestHallToNWBed)` has `GreenKey`. `PlayerInvetory` is empty on every door |
| Padlock canvas | 1 | `Door(HubToWestHall)` `lockCanv` → `Lock`; that `roomCntrl` is disabled |
| `WatchHallwayTrigger` | 3 | `Door(NEBathToEastHall)`, `Door(SEBathToEHallway)`, `Door(NEBedToEastHall)` |
| Component disabled | 2 | `Pathway(HubToDining)`, `Door(HubToWestHall)` — both now run `DoorTeleport` instead |
| GameObject inactive | 1 | `Pathway(EHToHub)` |

`DoorTeleport` (4), all with `GameActionTrigger.bAutoTrigger` 1, all reading journal `ContainerItems` ID 1:

| Object | Role |
|---|---|
| `Pathway(HubToDining)` | Auto walk-through to DiningRoom. Same destination wiring as a normal door |
| `Door(HubToWestHall)` | Padlock. `RomanNumeralLocker` 1 opens `Lock`. `Padlock` sets the flag false when solved |
| `LadderToF3` | Needs `Fixed_Ladder` in the journal, then teleports to floor 3. Disabled `PlaceLadder` / `PickUpLadder` are leftovers |
| `Door` in `BasementMainRoom` | Needs `Crucifix`, then teleports to `EntrancePoint` in `EndingRoom` |

`DoorTeleport` takes the destination room from `DestinationRoomObject.transform.parent.parent`
(`DoorTeleport.cs:43`). That is correct when the entrance point is a child of a door which is a child of the room.
`EndingRoom/EntrancePoint` is a direct child of `EndingRoom`, whose parent is the `Basement` `RoomLayout` prefab root,
which has no `room`. After a successful crucifix check, `myRoom` is set to null (F02-16). `CheckKey` removes items from
the `Key` list while foreach is walking it, which throws (`DoorTeleport.cs:76-80`, F02-15). A failed key check returns
with no sound and no message.

The fade is the same on both door types: set `myRoom` immediately, fade `TransitionPanel` in over 0.3 s, move the
player, wait 0.6 s, fade out over 0.6 s. Nothing blocks a second transition during the first. `DoorTeleport` does not
play `"Door Open"`. `TeleportPoint` (2) only stores a `room` for the Blind Creep hit teleport.

### Light and candles

`DestroyMask` on `MasterSpriteMask` destroys that object in `Start`. 395 sprite renderers in `hub` use
`MaskInteraction` 1 (visible inside a mask), so after that destroy the mansion is visible only inside the remaining
masks: the player's `CircleLightMask`, candle masks, window masks, and exit masks.

`LightMatch.Start` sets the player mask scale to 0.85. Holding `Light` (`Q` with Hold) calls `ChangeMaskSize(-0.1)`.
`ChangeMaskSize` clamps the scale to 0.15–1.15. `SanityManager.ChangeSanity` scales the same mask by `changeValue/100`.
`AnxEffect` adds 0.3. Hallway mode calls `TurnOffLight`, which toggles `MatchBox`. `Light.performed` is never
unsubscribed.

Live candles are 57 `Candle.prefab` instances. Each has two `GameActionTrigger`s (auto prompt, press `E`),
`LightCandleGA`, and `FlickLight` on `CircleLightMask`. `LightCandleGA.Action` toggles the mask, flicker, and light
effect objects. It does not touch the `Light 2D` sprite, and it never reads its `Light` field. One unpacked
`CandleScript` remains, on `UnlockablePath/Floor1Hubroom/Candle/Flame`. `WatcherAI` and `AbandonmentEffect` still
search for `CandleScript` (`WatcherAI.cs:86, 435`; `AbandonmentEffect.cs:59`), so they do not see the prefab candles
(F02-17). `CandleScript.Awake` builds an unused input object and finds `Listener` for commented-out trigger code.

`FlickLight` (35 unpacked, plus one on each candle prefab) writes `SpriteMask.alphaCutoff` every frame and
`SetFloat("_LightWave", …)` on `lightEffect`. All 35 unpacked components and the candle prefab share
`SpriteShader.mat`. That material has `_Flick`, not `_LightWave` (`SpriteShader.mat` lines 93). The mask cutoff still
flickers per object. `FlickLight.Start` overwrites the serialized `spriteMask` with `GetComponent<SpriteMask>()`.
Two unpacked window flickers share one mask reference in the Inspector; at runtime each uses its own mask.

`SnowParticleControl` is on inactive `LivingRoom/Particle Control`. Its body is commented out; `SnowParticle` is
unassigned.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F02-01 | P1 | CODE | T-108 moved `Light` from `E` Hold to `Q` Hold. `E` is Interact only. The handler is still named `LosingSanity` and still does not change sanity. Pending Play Mode and owner confirmation of `Q` | `LightMatch.cs`; `UniversalControls.inputactions` `Light` `<Keyboard>/q` Hold; `DeleteAfterInteract.cs` `UseQ` |
| F02-02 | P1 | CODE | A door drops its `E` subscription when **any** collider leaves it. An enemy walking out while the player stands in the doorway makes the door stop responding until the player steps out and back in | `roomCntrl.cs:144-147` |
| F02-03 | P2 | CODE | Each of the 53 doors runs four scene-wide searches in `Awake` (one by type, three by name). If `Player2`, `Listener`, or `TransitionPanel` is renamed or inactive at load, every door throws | `roomCntrl.cs:52-58` |
| F02-04 | P2 | CODE | All 53 doors run `Update` every frame, though only doors with `WatchHallwayTrigger` set do anything in it | `roomCntrl.cs:81-97` |
| F02-05 | P2 | SUSPECT | Opening an unlocked door calls `manager.Play` with no null check, unlike other call sites. If the door's cached `AudioManager` was the duplicate that destroyed itself (F10-04), the door throws. Still unconfirmed: Play Mode was not run | `roomCntrl.cs:76` |
| F02-06 | P2 | CODE | A door sets `myRoom` to the destination immediately but moves the player 0.3 s later. In between, enemies, audio, and the clock see the player in a room they have not entered. Nothing prevents a second transition starting during the first. The early write is unambiguous in code; overlapping fades were not observed in Play Mode | `roomCntrl.cs:160-187`; `DoorTeleport.cs:46-67` |
| F02-07 | P2 | CODE | T-108 clamps `LightMatch.ChangeMaskSize` to 0.15–1.15, so sanity changes and the light key cannot push the mask to zero or below. Pending Play Mode | `LightMatch.cs`; `SanityManager.cs:104` |
| F02-08 | P2 | CODE | Each candle builds and enables an input object it never reads, and searches for `Listener` to fill a field used only in commented-out code. Only one `CandleScript` is live in `hub` | `CandleScript.cs:17-26` |
| F02-09 | P2 | CODE | Confirmed: all 35 unpacked `FlickLight`s and `Candle.prefab` share `SpriteShader.mat`. They write `_LightWave`, which that material does not have (`_Flick` is the property it stores). The shared write cannot drive the authored flicker; each mask's `alphaCutoff` still animates on its own. In the editor `SetFloat` can still dirty the material asset | `FlickLight.cs:30`; `hub` and `Candle.prefab` `lightEffect` guid `42ed5379…`; `SpriteShader.mat:93` |
| F02-10 | P3 | CODE | Footstep logic resets its own "is playing" flag every frame, so `AudioManager.Play` would be called every frame while walking. It never gets that far: F02-13 returns first | `PlayerMovement.cs:107-120` |
| F02-11 | P3 | CODE | Fragile constants: `getJournal()` returns `Canvases[2]` (RedBook, not Journal) and is unused; the floor is a string read by `FloorAudioController` and `NPC`; `"Outside"` is compared as a string in four scripts. Several `roomName` values do not match the GameObject name | `PlayerMovement.cs:20, 180`; `clockCntrl.cs:107`; `hub` room objects listed above |
| F02-12 | P3 | CODE | `room.getWatcherSpawn()` logs on every call. Eighteen rooms have an empty spawn list, and the same method indexes `[0]` after `Random.Range(0, 0)` | `room.cs:28-34`; `hub` rooms with no `watcherSpawn` |
| F02-13 | P1 | CODE | Footsteps never play. The condition requires `!Journal.activeSelf`, and `Player2/Journal` stays active for the whole run (`JournalToggle` only moves it) | `PlayerMovement.cs:107, 112`; `hub` Journal `m_IsActive: 1`; `JournalToggle.cs:22-38` |
| F02-14 | P1 | CODE | Live floor changes never write `playerFloor`. Stairs, ladders, basement doors, and `DoorTeleport` update `myRoom` only. `FloorAudioController` and `NPC.changeRoomList` keep using `"FirstFloor"` after the player leaves that floor. `PlaceLadder`, the only `hub` writer besides the Blind Creep hit, is disabled | `roomCntrl.cs:163`; `DoorTeleport.cs:49`; `PlaceLadder.cs:97` (`enabled: 0`); `FloorAudioController.cs:81-132`; `NPC.cs:360-370`; eleven cross-floor `roomCntrl` doors in `hub` |
| F02-15 | P0 | CODE | `DoorTeleport.CheckKey` removes items from `Key` while foreach is enumerating it. Unlocking `LadderToF3` (`Fixed_Ladder`) or the basement ending `Door` (`Crucifix`) throws `InvalidOperationException` and never starts the fade | `DoorTeleport.cs:76-80`; `hub` `LadderToF3` and basement `Door` `Key` lists |
| F02-16 | P0 | CODE | The basement ending `Door` resolves the destination room with `parent.parent`. `EntrancePoint`'s parent is `EndingRoom`, whose parent is the `Basement` prefab root, which has no `room`. A successful entry writes `myRoom = null`; the next footstep, clock, or Watcher read throws | `DoorTeleport.cs:43`; `hub` `EntrancePoint` father `EndingRoom`, `EndingRoom` father stripped `RoomLayout` transform |
| F02-17 | P1 | CODE | The 57 live candles are `LightCandleGA` on `Candle.prefab`. `WatcherAI.CheckCandles` and `AbandonmentEffect` look for `CandleScript`. The Watcher never sees a lit prefab candle, so it will not blow them out; abandonment counts zero candles in every room except the one unpacked `CandleScript` | `LightCandleGA.cs:16-47`; `Candle.prefab`; `WatcherAI.cs:86, 363-366, 435`; `AbandonmentEffect.cs:59-66` |
| F02-18 | P1 | CODE | Auto doors ignore `locked`. `Pathway(WHToHub)` is `locked: 1` and `transitionOnOff: 1`, so walking in still teleports to `HubRoom` | `roomCntrl.cs:117-120`; `hub` `Pathway(WHToHub)` |
| F02-19 | P2 | CODE | The two `roomCntrl` doors that still have a key (`YellowKey`, `GreenKey`) have `locked: 0` and an empty `PlayerInvetory`, so the keys are never checked. The live key doors are the two `DoorTeleport`s | `hub` `Door(MirrorToEHall)`, `Door(WestHallToNWBed)`; `roomCntrl.cs:193-208` |
| F02-20 | P2 | CODE | `LightMatch.OnDisable` disables input and leaves `Light.performed` subscribed. `PlayerMovement.OnDisable` likewise never re-enables input in `OnEnable` | `LightMatch.cs:26-31`; `PlayerMovement.cs:40-47` |
| F02-21 | P3 | CODE | `LightCandleGA` never uses its `Light` field and never toggles the prefab's `Light 2D` sprite. Lighting a candle only activates the mask, flicker, and light-effect objects | `LightCandleGA.cs:8, 16-47`; `Candle.prefab` `Light 2D` |

## Tasks

### T-108 — Move the light mechanic off `E` and clamp the light
- **Priority:** P1 · **Phase:** 1 · **Findings:** F02-01, F02-07
- **Problem:** A player who holds the interact key loses field of view for the rest of the run, with no feedback and no way back.
- **Owner decision (Q-04, 2026-12-22):** Shrinking the light is an intended mechanic. It stays, but on its own key, not `E`.
- **Files:** `LightMatch.cs`; `UniversalControls.inputactions` and the regenerated `UniversalControls.cs`.
- **Done when:** `E` only interacts; the light action has its own key; the mask scale can never leave a sensible range.
- **Verify:** Hold `E` ten times in `hub` and confirm the mask does not change; interact with a door, a container, and a
  note; use the new key until the light reaches its minimum and confirm it stops there.
- **Notes:** The owner has not named the key. Propose `Q`: the tutorial script already calls this action `UseQ`
  (`DeleteAfterInteract.cs:8, 44`), which suggests `Q` was the original binding, and `Q` is unbound today (BASELINE section 5).
  State the key in the log and finish as `VERIFY` so the owner can confirm it. Do not change how much the light shrinks
  or add a way to restore it; what the mechanic should cost and give the player is a question for T-401.
  `UniversalControls.cs` is generated: change the `.inputactions` asset and regenerate, do not hand-edit (README section 5 rule 6).
  `UniversalControls.inputactions` is also edited by T-301: not at the same time.

### T-119 — Make `DoorTeleport` unlock and enter the ending room
- **Priority:** P0 · **Phase:** 1 · **Findings:** F02-15, F02-16
- **Problem:** Using the fixed ladder or the crucifix door throws while consuming the key. Even if that is skipped, the
  ending door writes a null `myRoom`, and the next clock or footstep read throws.
- **Files:** `DoorTeleport.cs`. A `hub` entrance-point reparent needs the scene lock; prefer fixing the room lookup in code
  (`GetComponentInParent<room>()`).
- **Done when:** With `Fixed_Ladder` in the journal, `LadderToF3` consumes it and moves the player to floor 3 with no
  exception. With `Crucifix`, the basement `Door` consumes it, `myRoom` becomes `EndingRoom`, and walking afterward
  throws nothing.
- **Verify:** Play `hub`, put the two items in the journal (or craft them), use both doors, watch the Console.
- **Notes:** Do not change which items the doors require. Failed key checks can stay silent unless a later task asks for feedback.

### T-120 — Keep `playerFloor` in step with the room the player entered
- **Priority:** P1 · **Phase:** 1 · **Findings:** F02-14
- **Problem:** After stairs or a ladder, floor music and the Blind Creep's room grid stay on the first floor.
- **Files:** `roomCntrl.cs`, `DoorTeleport.cs`, `PlayerMovement.cs`.
- **Done when:** Entering a room writes `playerFloor` from that room's `floorNum` (`0` → `Basement`, `1` → `FirstFloor`,
  `2` → `SecondFloor`, `3` → `ThirdFloor`). Climbing to floor 2 changes the floor audio.
- **Verify:** From `F1HubRoom`, take `Stairs` to `F2HubRoom` and confirm `playerFloor` in the Inspector; go down again.
- **Notes:** Do not change which tracks play. T-119 also edits `DoorTeleport.cs`: not at the same time.

### T-121 — Play footsteps while walking
- **Priority:** P1 · **Phase:** 1 · **Findings:** F02-13, F02-10
- **Problem:** Walking is silent because footsteps wait for the journal object to be inactive, and it never is.
- **Files:** `PlayerMovement.cs`.
- **Done when:** Walking indoors plays `"Player Footsteps"`; walking in `Outside` plays `"Snow Footsteps"`; opening the
  journal, a blocking canvas, or standing still stops them. `isPlaying` is not cleared on the same frame `Play` ran.
- **Verify:** Play `hub` from the menu, walk in the hub room and outside, open and close the journal.
- **Notes:** Do not change volume or clip choice. T-108 does not edit this file.

### T-122 — Point candle checks at the candles that actually light
- **Priority:** P1 · **Phase:** 1 · **Findings:** F02-17, F02-08, F02-21
- **Problem:** The Watcher and abandonment look for `CandleScript`, but `hub` lights candles through `LightCandleGA`.
- **Files:** `LightCandleGA.cs`, `CandleScript.cs`. `WatcherAI.cs` and `AbandonmentEffect.cs` belong to T-111 / F05: do
  not edit them here; leave a note for those tasks to read `LightCandleGA.lightOn` (or a shared query).
- **Done when:** A lit prefab candle reports as lit through one query both enemy scripts can use, without changing how
  `E` lights a candle.
- **Verify:** Light a candle in `hub`, confirm `lightOn`; the Watcher blow-out itself is checked under T-111.
- **Notes:** Needs T-111 to switch `WatcherAI` over, or the query will sit unused. Candle.prefab edits need the prefab lock.

### T-123 — Door triggers ignore non-players and survive a second body in the doorway
- **Priority:** P1 · **Phase:** 1 · **Findings:** F02-02, F02-18
- **Problem:** Any collider leaving a door unsubscribes `E`. Auto doors also ignore `locked`, so `Pathway(WHToHub)` opens
  while flagged locked.
- **Files:** `roomCntrl.cs`.
- **Done when:** Only the player collider can subscribe or unsubscribe a press-`E` door; an enemy leaving while the player
  stays does not kill `E`; an auto door with `locked` set does not teleport.
- **Verify:** Confirm F02-02 in Play Mode first: stand in a press-`E` doorway if one is live, or temporarily use a door
  with `transitionOnOff` off. Walk into `Pathway(WHToHub)` and confirm whether it currently teleports.
- **Notes:** There is no live press-`E` `roomCntrl` in `hub` today (`Pathway(EHToHub)` is inactive). If Play Mode shows
  every live `roomCntrl` is auto, still fix the exit handler and the auto-lock path. Do not unlock `Pathway(WHToHub)` in
  the scene unless the owner says that path should stay open.

### T-202 — Audit F02
- **Priority:** P1 · **Phase:** 2
- **Problem:** Eight scripts are unread; the two door implementations (`roomCntrl`, `DoorTeleport`) and how floors change have not been compared; F02-05, F02-06, and F02-09 are unconfirmed.
- **Files:** Read-only for project files. Edits this file.
- **Done when:** Every script in scope is described, the SUSPECT findings are confirmed or dismissed, the door types in `hub` are
  counted by kind (auto, press `E`, key-locked, padlock, `DoorTeleport`), new tasks are on the board, and `Audit: DONE` is set.

## Work log

### 2026-12-23 03:24 · T-202 · grok-9b94 · DONE
- **Changed:** F02 now describes every in-scope script, the 27 rooms, both door implementations, candle prefabs, light
  masks, and floor tracking. Door kinds in `hub` are counted. F02-06 and F02-09 were rechecked from code and scene
  wiring. F02-05 stays `SUSPECT`. New findings F02-13 through F02-21. Added T-119 through T-123.
- **Files:** `docs/plan/features/F02-player-rooms-light.md`, `docs/plan/BOARD.md`
- **Verified:** Read all 18 scripts in the scope table. GUID-searched scenes and prefabs. Parsed `hub.unity` for every
  `room`, `roomCntrl`, and `DoorTeleport`, plus player, journal, mask, padlock, and candle-prefab wiring. Counted 57
  `Candle.prefab` instances. Did not run Play Mode, so F02-05, overlapping door fades, and the live look of
  `DestroyMask` stay unobserved. Unity CLI was not installed on this machine.
- **Follow-ups:** T-119, T-120, T-121, T-122, T-123. T-111 should read F02-17 before changing Watcher candle code.
  Play Mode still needed for F02-05: open an unlocked door with the Console visible and see whether `manager.Play` throws.

### 2026-12-23 08:50 · T-119 · grok-a4n8 · VERIFY
- **Changed:** Unlocking `LadderToF3` or the basement crucifix `Door` no longer removes keys from `Key` while foreach is walking that list. After a successful check the required items are removed from the journal and `Key` is cleared, so the door stays open. The destination room is taken with `GetComponentInParent<room>()` on the entrance point, so `EndingRoom/EntrancePoint` writes `myRoom` to `EndingRoom` instead of null. A missing room is left unchanged rather than written as null. Required items are unchanged: `Fixed_Ladder` and `Crucifix`. Failed key checks stay silent.
- **Files:** `3OclockHorror/Assets/Alpha Test/Scripts/Action Scripts/Door Teleport/DoorTeleport.cs`
- **Verified:** Re-read `DoorTeleport.cs` and the four `hub` `DoorTeleport` wirings. `LadderToF3` destination `F2LadderPoint` sits under floor-3 `WestHallway`. Basement `Door` destination `EntrancePoint` is a child of `EndingRoom`, which has `room` (`roomName: EndingRoom`). The other two destinations (`EntPoint(HubWh)`, `EntPoint(HD)`) still have a `room` on an ancestor. Batch-mode compile (README section 6, log `%TEMP%\3oh-t119-compile.log`): exit 0, `CompileScripts: 19952.701ms`, `Exiting batchmode successfully now!`, return code 0, no `error CS`. **Not verified:** Play Mode. The Unity editor lock was held by T-136.
- **To verify:** Play `hub` from the main menu. Put `Fixed_Ladder` in the journal, use `LadderToF3`, and confirm the ladder is consumed, the player arrives on floor 3, and the Console has no `InvalidOperationException`. Put `Crucifix` in the journal, use the basement `Door`, and confirm the crucifix is consumed, `PlayerMovement.myRoom` is `EndingRoom`, and walking afterward throws nothing. Also open one unlocked `DoorTeleport` (padlock door after it is solved, or a door with an empty `Key`) and confirm the fade still lands in the destination room.
- **Follow-ups:** none. T-120 still owns writing `playerFloor` on floor changes and also edits `DoorTeleport.cs`.

### 2026-12-23 09:46 · T-108 · grok-k7p2 · VERIFY
- **Changed:** `E` only interacts. The light shrink stays on its own key: `Q` with the same Hold
  interaction. Proposed `Q` because `DeleteAfterInteract` already treats the Light action as `UseQ`,
  and `Q` was unbound. Holding `Q` still shrinks the mask by 0.1. `ChangeMaskSize` now clamps the
  player mask to 0.15–1.15, so it cannot reach zero or grow without bound. Shrink amount is unchanged.
  There is still no restore key.
- **Files:** `3OclockHorror/Assets/Alpha Test/Scripts/LightMatch.cs`,
  `3OclockHorror/Assets/Alpha Test/Input System/UniversalControls.inputactions`,
  `3OclockHorror/Assets/Alpha Test/Input System/UniversalControls.cs`,
  `docs/plan/features/F02-player-rooms-light.md`, `docs/plan/BOARD.md`
- **Verified:** Reimport of the old wrapper failed because the July generated header did not match
  the current Input System marker. `InputActionCodeGenerator.GenerateWrapperCode` then wrote
  `UniversalControls.cs` from the updated asset. Generated bindings: Interact `<Keyboard>/e`, Light
  `<Keyboard>/q` Hold. `unity recompile` exit 0. **Not verified:** Play Mode. The Unity editor lock
  was held by T-107. Owner still needs to confirm `Q`.
- **To verify:** Play `hub`. Hold `E` ten times and confirm the mask does not change. Interact with a
  door, a container, and a note using `E`. Hold `Q` until the light reaches its minimum and confirm
  it stops at the small size. Confirm `Q` does not open doors or notes.
- **Follow-ups:** none. T-401 still owns what the light mechanic should cost and give the player.

### 2026-12-23 22:31 · T-120 · grok-a4n8 · DONE
- **Changed:** `PlayerMovement.changeRoom` now writes `playerFloor` from the destination room's `floorNum`
  (`0` → `Basement`, `1` → `FirstFloor`, `2` → `SecondFloor`, `3` → `ThirdFloor`). A null room leaves
  `playerFloor` unchanged. `roomCntrl` and `DoorTeleport` call `changeRoom` when they enter a room, so stairs,
  ladders, basement doors, and `DoorTeleport` keep floor audio and the Blind Creep room grid on the floor the
  player actually entered. Track choice in `FloorAudioController` is unchanged. `FloorChanger` and the disabled
  `PlaceLadder` already wrote `playerFloor` and were left alone.
- **Files:** `3OclockHorror/Assets/Alpha Test/Scripts/PlayerMovement.cs`,
  `3OclockHorror/Assets/Alpha Test/Scripts/Game Managers/roomCntrl.cs`,
  `3OclockHorror/Assets/Alpha Test/Scripts/Action Scripts/Door Teleport/DoorTeleport.cs`,
  `docs/plan/features/F02-player-rooms-light.md`, `docs/plan/BOARD.md`
- **Verified:** `unity recompile` exit 0 with no compiler errors. Play Mode on the already-open `hub` (scene was
  dirty before this task; it was not saved). Start: `F1HubRoom`, `playerFloor` `FirstFloor`,
  `FloorAudioController.floor` 1, `Drone` and `Game ST` playing. Moved the player onto `Stairs`: arrived in
  `F2HubRoom` (`floorNum` 2), `playerFloor` `SecondFloor`, `FloorAudioController.floor` 2, `2nd Floor ST`
  playing, first-floor tracks stopped. Moved onto `StairsLeft`: arrived in `F1HubRoom`, `playerFloor`
  `FirstFloor`, `FloorAudioController.floor` 1, `Drone` and `Game ST` playing again. Console had only the known
  Astar `Insecure connection not allowed` error. The player was placed on the stair triggers with `script eval`;
  walking was not used. **Not verified:** a live `DoorTeleport` (LadderToF3 / basement Door). Those now call the
  same `changeRoom` path.
- **Follow-ups:** T-121 still edits `PlayerMovement.cs`. Blind Creep hit still forces `playerFloor` to
  `FirstFloor` in `NPC.cs` after `changeRoom`.
