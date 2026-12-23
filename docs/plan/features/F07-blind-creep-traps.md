# F07 — The Blind Creep and traps

**Audit:** DONE (2026-12-23, T-207, grok-b8d3). Every script in the scope table was read. `hub.unity` was read for
component wiring, including the three floor grids, 353 patrol points, four summoners, 13 beartraps, and the trap
controller. Play Mode was not run.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/Game Managers/` | `NPC.cs`, `ArrayLayout.cs` |
| `Alpha Test/Scripts/FSM/` | `FiniteStateMachine.cs`, `abstractFSMState.cs` |
| `Alpha Test/Scripts/FSM/States/` | `idleState.cs`, `patrolState.cs`, `chaseState.cs`, `transferState.cs`, `waitState.cs`, `LockedState.cs` |
| `Alpha Test/Scripts/FSM/Patrol Things/` | `patrolPoint.cs`, `connectedPatrolPoint.cs` |
| `Alpha Test/Scripts/Blind Creep/` | `BCSummoner.cs`, `BCKnockoutPlayer.cs` |
| `Alpha Test/Scripts/Editor/` | `CustPropertyDrawer.cs` (Inspector drawer for `ArrayLayout`) |
| `Alpha Test/Scripts/Puzzles and UI/` | `TrapController.cs`, `ActivateBeartrap.cs` |

State assets, read for this audit: `IdleState.asset`, `PatrolState.asset`, `ChaseState.asset`, `TransferState.asset`,
`waitState.asset`, `LockedState.asset` under `Alpha Test/Scripts/FSM/States/`.

Callers that live in other features, read for this audit and not owned here: `clockCntrl.cs` (enables the Creep and
`TrapControl`), `room.cs` (`getEntrancePoint`), `TeleportPoint.cs`, `PlayerMovement.cs` (`myRoom`, `movement`,
`playerFloor`), `timePassAnimator.cs`, `AbandonmentEffect.cs` (`IdleState.abandonment`, trap shutdown),
`HuntCheckSolved.cs` (opens the beartrap puzzle; the gear puzzle itself is F08), `ContainerControl.cs` (summoner
watch), `sendMessage.cs` (the three Creep lines).

Third-party dependency: A* Pathfinding Project. `hub` object `A* Grid` holds `AstarPath`, `cacheStartup` 1,
`scanOnStartup` 1, cache file `GraphCaches/GraphCache1.bytes`. `Assets/GraphCaches/` also holds unused
`GraphCache.bytes`.

GUID search on 2026-12-23: `NPC` and `FiniteStateMachine` once each in `hub` (plus unused Noah test scenes);
`connectedPatrolPoint` 353 in `hub`; `BCSummoner` 4 in `hub`; `BCKnockoutPlayer` 1 in `hub`; `TrapController` 1 in
`hub`; `ActivateBeartrap` 13 in `hub` and 1 inactive `BearTrap` in `StartScene`. `patrolPoint`, `ArrayLayout`,
`abstractFSMState`, and `CustPropertyDrawer` are not attached as scene components.

## How it works today

### Objects in `hub`

`TheBlindCreep` starts active. Components: `SpriteRenderer`, `Rigidbody2D` (dynamic, gravity 0, freeze rotation),
A* `Seeker`, `Animator`, `FiniteStateMachine`, `NPC`. No `NavMeshAgent`. `clockCntrl.Start` then hides her.
`clockCntrl` on `Player2` holds `creep` = `TheBlindCreep`, `TrapCtrl` = `Player2/TrapControl`, `CreepTime` 480,
`TrapTime` 1680.

`NPC` in `hub`:

| Field | Value |
|---|---|
| `BCMessage1/2/3` | `{fileID: 0}`. Children `TheBlindCreep/BCMessage1/2/3` exist and hold the three lines |
| `player` | `Player2` |
| `anim` | the Creep's `Animator` |
| `curPoint` | `Library/Library Points/PatrolPoint` |
| `myRoom` | `Library` |
| `nWPD` | 0.1 (script default 0.25) |
| `playerTPPoint` | `DiningRoom /PlayerTPPoint` (`myRoom` DiningRoom) |
| `BCTPPoint` | `KitchenRoom /BCTPPoint` (`myRoom` Kitchen) |
| `BCAnimationCanvas` | `BCKnockout` (starts inactive) |
| `timePasser` / `TimePasserCanv` | `TimePass` (starts inactive) |
| `InvCanv` / `InvManager` | `Inventory Canvas` / `Character Panel` |
| `Fade` | `{fileID: 0}` (never read) |

`FiniteStateMachine` in `hub`: `startingState` `IdleState`; `validStates` Idle, Patrol, Chase, Transfer, wait,
Locked; `player` is `Player2`'s `PlayerMovement`.

State asset values: Idle `duration` 5; Patrol `speed` 0.5; Chase `speed` 1; wait `duration` 15; Locked `duration` 15
(the script default is 30). `IdleState.gracePeriod` 0.3 and `abandonment` false come from the script defaults.
`AbandonmentEffect` writes `IdleState.abandonment`.

### When the Creep and the traps are on

Each indoor frame, `clockCntrl` sets `TheBlindCreep` active when `Clock >= 480`, and `TrapControl` active when
`Clock >= 1680` (`clockCntrl.cs:152-168`). While the player is `Outside`, that block does not run, so both keep
whatever active state they last had.

`NPC.Awake` caches the FSM, `Seeker`, `Rigidbody2D`, `AudioManager`, and the player's `PlayerMovement`. If `curPoint`
is null it logs a warning. `NPC.Update` only decrements `hitTmr` when it is above 0.

### State machine

`FiniteStateMachine.Awake` writes the FSM, the `NPC`, a `NavMeshAgent` (null on this object), and `player` onto every
asset in `validStates`, then indexes them by `StateType`. `Start` enters `IdleState`. `Update` calls
`currentState.updateState()` and logs `State: …` every frame (`FiniteStateMachine.cs:42-49`).

```mermaid
stateDiagram-v2
    [*] --> IDLE: FSM.Start
    IDLE --> PATROL: idle for 5 s, and transfer did not fire
    IDLE --> TRANSFER: pTime >= 30 s and Creep room != player room
    IDLE --> CHASE: after 0.3 s grace, player moving in the same room\n(abandonment: 1-in-3 chance)
    PATROL --> IDLE: move() false and Rigidbody2D speed < 0.1
    CHASE --> LOCKED: path finished, same room, hit succeeds
    CHASE --> WAIT: player left the room while the path is still running
    CHASE --> IDLE: path finished and player left, or other leftover branch
    CHASE --> CHASE: path finished, same room, hit fails (too far or cooldown)
    WAIT --> IDLE: waited 15 s
    WAIT --> CHASE: player is back in the Creep's room
    LOCKED --> IDLE: locked for 15 s
    TRANSFER --> IDLE: next Update, after teleport or reset
```

`idleState` adds `Time.deltaTime` to both its own timer and `NPC.pTime`. Transfer is checked before the 5-second
patrol timeout. The listen check still runs in the same frame after a state change is requested
(`idleState.cs:47-101`). With abandonment on, a move in the same room starts chase only when `Random.Range(0, 3)`
is 0; otherwise it logs `"Must have been the wind."`

`patrolState.enterState` calls `NPC.setDestination()`. The first visit (`pointsVisited == 0`) paths to the current
point. Later visits ask `curPoint.nextWaypoint(prevPoint)` for a neighbour that is not the previous point.
`updateState` adds to `pTime`, calls `move(0.5)`, and returns to idle when `move` is false and
`rb.linearVelocity.magnitude < 0.1` (`patrolState.cs:42-50`). `move` returns false when `path` is still null
(`NPC.cs:155-157`). Paths are requested with `Seeker.StartPath` and arrive in `OnPathComplete`.

`chaseState.enterState` forces `speed` to 1 if it is not already 1, then paths to the player. Every 0.5 s it
repaths. If `move` returns false and the player is still in the same room, it calls `NPC.hit`. A successful hit
enters Locked. If the player left while `move` is still true, she enters Wait. Any other finished-path case enters
Idle (`chaseState.cs:55-72`).

`waitState` returns to Idle after 15 s, or to Chase as soon as `myRoom` matches the player's room
(`waitState.cs:40-49`). `LockedState` does nothing for 15 s, then Idle (`LockedState.cs:37-42`).

`transferState.enterState` calls `NPC.changeRoomList()` then `ChooseRoom()`. `changeRoomList` copies `FirstFloor`,
`SecondFloor`, or `ThirdFloor` from `PlayerMovement.playerFloor`. Live floor changes never write `playerFloor`
(F02-14), so this almost always stays `"FirstFloor"`. A hit also forces `"FirstFloor"` (`NPC.cs:213`).
`ChooseRoom` finds the player's room on that grid, collects the four orthogonal neighbours, and picks one.
`updateState` then teleports her to `ChosenRoom.getEntrancePoint()` and returns to Idle, or stays put if no room
was chosen (`transferState.cs:36-54`).

### Movement, hit, and sounds

`NPC.move` walks `path.vectorPath` with `transform.Translate(dir * speed * Time.deltaTime)` and advances a waypoint
when closer than `nWPD` (`NPC.cs:153-180`). The `Rigidbody2D` is not used for the step.

A hit needs `clockCntrl` and `SanityManager` on the target, distance `<= 0.4`, and `hitTmr == 0`. It shows
`TimePass`, calls `prepareAnimation()`, `AudioManager.StopAll()`, removes 10 sanity, adds 120 seconds, sets
`hitTmr` to 200 frames, closes the workbench inventory, hides `Inventory Canvas`, shows `BCKnockout`, teleports
the Creep to `BCTPPoint` (Kitchen) and the player to `PlayerTPPoint` (DiningRoom), sets `playerFloor` to
`"FirstFloor"`, and calls `SendMessageInOrder` (`NPC.cs:183-217`). `BCKnockoutPlayer` then waits 2 seconds, shows
`TimePass` again, and calls `activateAnim` (`BCKnockoutPlayer.cs:16-26`). The rest of the watch sequence is F05.

`SendMessageInOrder` plays message 1, then 2, then 3, but `messageOrder` starts at 0 and nothing else writes it
(`NPC.cs:14, 226-243`). The three `sendMessage` children use `playOnlyOnce` and `destroyMessage`. Lines:
1. "I never should have come here, I miss my family even though they are dead."
2. "I have no use of my eyes anymore, I live inside my head dreaming of them all the time."
3. The four-line moon rhyme.

`UpdateAnimation` sets left/right walk bools in Patrol and left/right run bools in Chase. There are no up/down
bools. Footsteps play `"Blind Creep Footsteps"` while walking or running in the same room as the player.
`"BC Wander"` plays when not chasing and in the same room; `"BC Chase"` plays while chasing. Leaving the room
stops both (`NPC.cs:311-348`).

### Patrol points

353 `connectedPatrolPoint` objects, all active. Every point uses `connectivityRadius` 1. Tags match the GameObject
tag:

| Tag | Count |
|---|---|
| `WaypointF1` | 90 |
| `WaypointF2` | 199 |
| `WaypointF3` | 64 |

`Start` rebuilds `connections` by `FindGameObjectsWithTag(waypointTag)` and keeping other points within the radius
(`connectedPatrolPoint.cs:16-31`). Measured from scene transforms on 2026-12-23: every point has at least one
same-tag neighbour within 1 unit (nearest-neighbour max 0.91). Connection count per point: min 1, median 4, max 9,
mean 3.81. No connection crosses a room root, so patrol stays inside one room. Floor changes need transfer, a hit,
or a summoner.

`nextWaypoint` returns the only neighbour when that neighbour is the previous point. With no connections it logs
and returns null (`connectedPatrolPoint.cs:42-66`). `patrolPoint` only draws gizmos.

### Room grids

`ArrayLayout` is a serializable 2-row grid. `CustPropertyDrawer` always draws 2×4 and forces each row length to 4.
`NPC.rooms` in the scene still holds a leftover third row; `changeRoomList` replaces `rooms` before a transfer.

First floor (`FirstFloor`):

|  | col 0 | col 1 | col 2 | col 3 |
|---|---|---|---|---|
| row 0 | LivingRoom | Hallway | **MasterBedroom** (floor 3) | — |
| row 1 | Library | — | DiningRoom | — |

Second floor (`SecondFloor`):

|  | col 0 | col 1 | col 2 | col 3 |
|---|---|---|---|---|
| row 0 | NWBedroom | Child's Room | NEBedroom | — |
| row 1 | SWBathroom | LadderRoom | — | — |

Third floor (`ThirdFloor`):

|  | col 0 | col 1 | col 2 | col 3 |
|---|---|---|---|---|
| row 0 | StatueRoom | — | — | — |
| row 1 | — | — | — | — |

Rooms with a `room` component that are **not** on their floor's grid: floor 1 Kitchen, Collections, F1HubRoom,
Outside; floor 2 F2HubRoom, NEBathroom, SEBathroom, SEBedroom, WatcherHallway, WestHallway; floor 3 MasterBedroom,
EastHallway, HubRoom (`UnlockablePath`), Study, WestHallway. Basement rooms are on no grid.

`getEntrancePoint()` is null on Outside, BasementMainRoom, EndingRoom, SEBedroom (`NEBedroom3`), and every floor-3
room: MasterBedroom, StatueRoom, Study, EastHallway, WestHallway, UnlockablePath. Transfer and a hit both call
`getEntrancePoint()` and then use the result (`transferState.cs:42-43`; `NPC.cs:209`).

The player starts in `F1HubRoom`, which is missing from the first-floor grid. The Creep starts in Library, which is
on the grid.

### Summoners

Four `BCSummoner`s sit on leftover inactive slot containers: `NWBedroom/NWBedroomCnt` (Coin1),
`SWBathroom/SWBathroomCnt` (Coin2), `LadderRoom/SWBedroomCnt1` (Coin3), `Child'sRoom/ChildsRoomCnt` (Coin4). Each
holds `TheBlindCreep`, a destination room, an `EntPoint(…)` object, that leftover `ContainerControl`, the matching
coin `Item`, and `Player2`.

The live coins sit on `Container.prefab` chests (F03). Those chests are not the summoner targets.

`Update` waits until `ItemContainer.getActive()` is true and the Creep is active, then when the container later
reports the trigger item missing, calls `TPBlindCreep` (`BCSummoner.cs:37-53`). That forces Idle, writes `myRoom`,
and moves her to `TPPoint`. It does not write `curPoint`. If the player is in the destination room it plays
`"Watcher room"` (`BCSummoner.cs:55-68`). The leftover container objects start inactive, so these `Update` methods
do not run unless something activates them. `ContainerControl` is the leftover slot system (F03).

### Traps

`TrapControl` is a child of `Player2` and starts active. `TrapController.Awake` finds objects tagged `Beartrap`,
disables each one, then disables `TrapControl` itself (`TrapController.cs:57-65`).
`FindGameObjectsWithTag` skips inactive objects. `DiningRoom /Beartrap Dining` starts inactive, so it never enters
the trap list. The other 12 tagged traps start active and are collected.

When `clockCntrl` enables `TrapControl` at 1680 s, `Start` looks for `clockCntrl` on `TrapControl` itself (it lives
on `Player2`, so that field stays null and unused). The first `Update` calls `ActivateTraps`, which enables every
object in the collected list (`TrapController.cs:24-29, 67-76`). After that, while `wait` is between 120 and 122
seconds, it re-enables inactive traps unless every collected trap is already active (`TrapController.cs:31-54`).
`DeactivateTraps` disables the collected list and zeros `wait`.

Each of the 13 `hub` traps has `ActivateBeartrap`, a trigger `BoxCollider2D`, and tag `Beartrap`.
`OnTriggerEnter2D` does not check the collider's tag. It calls `HuntCheckSolved.Activate` and `RestartingPuzzle`
(`ActivateBeartrap.cs:12-18`). All 13 point at `AnswerCheck` and `BeartrapPuzzle`.

`HuntCheckSolved` (F08) opens `BeartrapPuzzle`, starts a 15-second timer on the first trigger, and on timeout shows
`Jumpscare`, moves the player to `BasementMainRoom/HunterTPPoint`, and sets `myRoom` to `BasementMainRoom`. A solve
calls `ChangeTrigger(false, broken)` on the trap that opened the puzzle. `ExitPuzzle` calls
`TrapController.DeactivateTraps`. `HuntCheckSolved.plyinv` is unassigned. `StartScene` has one inactive `BearTrap`
with `ActivateBeartrap`; that scene is disabled in the build.

`AbandonmentEffect` can later disable traps from its own list of 17 slots, six of them null (F05-12, T-130).

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F07-01 | P1 | CODE | `FiniteStateMachine.Update` writes a log line every frame, and reads `currentState` outside the null check just above it | `FiniteStateMachine.cs:42-49` |
| F07-02 | P1 | CODE | The Blind Creep's three narrative messages can never play. `messageOrder` starts at 0, the method only handles 1, 2, and 3, and nothing else writes it. If it started at 1, all three would fire in one call because the checks are not chained with `else` | `NPC.cs:14, 226-243` |
| F07-03 | P1 | CODE | Room transfer throws on entry. `Rooms` is declared and never created, so `Rooms.Clear()` is a `NullReferenceException`. The east neighbour add uses `pCol++`, which stores the player's own room. The two `while` loops can spin forever if every listed room is hers or the player's. `ChosenRoom` is not cleared when the player is missing from the grid | `transferState.cs:17, 65, 116, 157-161, 173-177, 181-184` |
| F07-04 | P2 | CODE | The hit cooldown is counted in frames (200), so it is about 3.3 seconds at 60 fps and 1.4 seconds at 144 fps | `NPC.cs:110-115, 197` |
| F07-05 | P2 | CODE | Each of 353 patrol points searches the whole scene by tag in `Start` and calls `GetComponent` on every result. Connections never change at runtime and could be stored in the scene | `connectedPatrolPoint.cs:16-31` |
| F07-06 | P2 | CODE | State assets hold the state of a running game (`enteredState`, timers, the chosen room, a reference to the NPC). They work for exactly one NPC, and values persist between play sessions in the editor. `chaseState` overwrites `speed` with 1 whenever it is not already 1. The shipped `ChaseState.asset` already stores 1, so that error log does not fire until someone changes the asset | `abstractFSMState.cs:26-34`; `chaseState.cs:35-39`; `ChaseState.asset` `speed: 1`; `transferState.cs:17-18` |
| F07-07 | P2 | CODE | She moves with `transform.Translate` although she has a `Rigidbody2D`, which bypasses collision | `NPC.cs:153-180` |
| F07-08 | P3 | CODE | `abstractFSMState.enterState` assigns `success` twice so the first check is discarded; the FSM fetches a `NavMeshAgent` that movement never uses (see F00-09) | `abstractFSMState.cs:40-47`; `FiniteStateMachine.cs:24` |
| F07-09 | P3 | CODE | `NPC.hit` calls `manager.StopAll()` with no null check; `idleState` repeats the same chase check for x and y movement in two variants; footstep flags flip every frame as in F06-04 | `NPC.cs:194, 311-326`; `idleState.cs:57-101` |
| F07-10 | P3 | CODE | Four `BCSummoner`s poll a container every frame | `BCSummoner.cs:37-53` |
| F07-11 | P1 | SUSPECT | Patrol treats a missing path as arrival. `move` returns false while `path` is null, and `patrolState` then returns to Idle if the unused `Rigidbody2D` speed is under 0.1. Confirm in Play Mode whether she ever walks a patrol leg | `NPC.cs:155-157`; `patrolState.cs:46-50`; `NPC.cs:169` uses `Translate`, not the body |
| F07-12 | P1 | CODE | The floor grids do not match the mansion. MasterBedroom sits on the first-floor grid. Most rooms, including the start room `F1HubRoom`, are missing. Floor 3 lists only StatueRoom. Every floor-3 `entrancePoint` is null, so a transfer onto that grid throws when it reads `.gameObject` | `hub` `NPC` grids; `room.cs:36-38`; `transferState.cs:42`; ten rooms with null `entrancePoint` |
| F07-13 | P1 | CODE | The four summoners watch inactive leftover `ContainerControl` objects. The live coins are on `Container.prefab`. The leftover objects start inactive, so the summoner `Update` does not run. A summon also leaves `curPoint` on the old room | `hub` summoner fields; F03 coin table; `BCSummoner.cs:37-68` |
| F07-14 | P1 | CODE | `Beartrap Dining` starts inactive, and `FindGameObjectsWithTag` skips inactive objects, so that trap never enters `TrapController.Traps` and is never enabled at 1680 s | `TrapController.cs:59-62`; `hub` `'DiningRoom '/Beartrap Dining` `m_IsActive: 0` |
| F07-15 | P1 | CODE | `ActivateBeartrap.OnTriggerEnter2D` has no player check. Any collider that enters an active trap opens the puzzle | `ActivateBeartrap.cs:12-18`; all 13 `hub` traps are triggers |
| F07-16 | P2 | CODE | Trap reactivation runs only while `wait` is greater than 120 and less than 122. A hitch that skips that two-second window leaves solved or disabled traps off until something else resets `wait` | `TrapController.cs:31-54` |
| F07-17 | P2 | CODE | `clockCntrl` writes Creep and `TrapControl` `SetActive` every indoor frame, the same pattern as F06-14 | `clockCntrl.cs:152-168` |
| F07-18 | P2 | CODE | A hit always sends the player to DiningRoom and the Creep to Kitchen, and writes `playerFloor = "FirstFloor"`, whichever floor the hit happened on | `NPC.cs:207-213`; `hub` `PlayerTPPoint` / `BCTPPoint` |
| F07-19 | P2 | CODE | `transferState.ChooseRoom` returns without clearing `ChosenRoom` when the player is not on the current grid. A later transfer can reuse the previous room | `transferState.cs:17-18, 181-184` |
| F07-20 | P2 | CODE | `BCSummoner.TPBlindCreep` plays `"Watcher room"` instead of a Creep cue | `BCSummoner.cs:65-67` |
| F07-21 | P3 | CODE | `waitState` can request Idle and then Chase in the same frame when the timer ends on the frame the player re-enters. Chase wins | `waitState.cs:40-49` |
| F07-22 | P3 | CODE | `CustPropertyDrawer` always draws a 2×4 grid and forces row length 4. `NPC.rooms` in `hub` still stores a leftover third row that `changeRoomList` overwrites | `CustPropertyDrawer.cs:15-19`; `hub` `NPC.rooms` |
| F07-23 | P3 | CODE | `TrapController.Start` reads `clockCntrl` from `TrapControl`, which does not have that component. The field is unused after that | `TrapController.cs:9, 18`; `hub` `Player2/TrapControl` |
| F07-24 | P3 | CODE | `patrolPoint` is attached nowhere. `StartScene` still has one inactive `BearTrap` with `ActivateBeartrap`. `NPC.Fade` is unassigned and unread | GUID search 2026-12-23; `hub` `NPC.Fade: {fileID: 0}` |

F07-03 was `SUSPECT`. `Rooms` is never assigned, so the throw on `Clear()` is now `CODE`. Play Mode is still the way
to watch the Console after 30 seconds in different rooms.

## Tasks

### T-106 — Blind Creep correctness
- **Priority:** P1 · **Phase:** 1 · **Findings:** F07-01, F07-02, F07-03, F07-04, F07-19
- **Files:** `NPC.cs`, `FiniteStateMachine.cs`, `transferState.cs`.
- **Done when:** No per-frame logging; her three messages play one per hit, in order; entering the transfer state never
  throws or hangs and moves her to a room adjacent to the player's when one exists; a failed room search clears the
  previous choice; the hit cooldown is measured in seconds.
- **Verify:** Set `clockCntrl.Clock` to 480, stand in a different room from the Creep for 60 seconds, and record the
  Console. Then get hit three times and check the three messages after T-125. Test the transfer with the player in a
  corner room and in a room with one neighbour.
- **Notes:** Keep the cooldown near its current feel at 60 fps (about 3.3 seconds) and say so in the log. T-207
  confirmed F07-03 is `CODE`: `Rooms` is never created. Message wiring is T-125. Floor grids and null entrances are
  T-139. `BCSummoner` depends on leftover containers (F07-13); do not try to verify summoning until T-142.
  Patrol arrival is T-140.

### T-139 — Repair the Blind Creep floor grids and floor-3 entrances
- **Priority:** P1 · **Phase:** 1 · **Findings:** F07-12
- **Problem:** Transfer looks up the player on a 2×4 grid that omits the start room, puts MasterBedroom on floor 1, and
  lists only StatueRoom on floor 3. Every floor-3 room has a null entrance point, so a successful pick throws.
- **Files:** `hub.unity` (scene lock). Read `NPC.cs` and `transferState.cs`; do not edit them here.
- **Done when:** Each indoor room the player can stand in is on that floor's grid or the transfer code skips a missing
  room without throwing; MasterBedroom is not on the first-floor grid; every room the Creep can transfer into has a
  non-null `entrancePoint`.
- **Verify:** After T-106, set `playerFloor` to each floor, stand in `F1HubRoom`, MasterBedroom, and StatueRoom, wait
  30 seconds with the Creep elsewhere, and confirm the Console stays clear.
- **Notes:** Needs T-106 and T-120 (`playerFloor`). Take the `hub.unity` lock. Do not add basement rooms unless a
  transfer must land there. T-106 does not list `hub.unity`.

### T-140 — Make patrol wait for a path before treating arrival
- **Priority:** P1 · **Phase:** 1 · **Findings:** F07-11
- **Problem:** Patrol can return to Idle on the first frames because `path` is still null and the body speed stays near 0.
- **Files:** `patrolState.cs`, `NPC.cs`.
- **Done when:** A patrol leg does not end until a path has arrived and the Creep has reached the destination, or the
  path request failed. Idle still follows a finished leg.
- **Verify:** Confirm F07-11 first: enable the Creep, watch one Idle-to-Patrol cycle in Library, and record whether she
  moves. Then confirm she walks to another Library point and returns to Idle.
- **Notes:** Confirm F07-11 in Play Mode before changing the arrival test. Do not change patrol speed 0.5 or `nWPD` 0.1.

### T-141 — Make beartraps player-only and include the Dining trap
- **Priority:** P1 · **Phase:** 1 · **Findings:** F07-14, F07-15
- **Problem:** The Dining trap never joins the trap list, and any body that touches a live trap opens the puzzle.
- **Files:** `TrapController.cs`, `ActivateBeartrap.cs`. `hub.unity` only if Dining must start active so the tag search
  can see it (scene lock).
- **Done when:** After 1680 s, `Beartrap Dining` can appear with the other traps; a Watcher or Creep overlap does not
  open `BeartrapPuzzle`; the player still opens it.
- **Verify:** Set `Clock` to 1680, walk DiningRoom and confirm whether the trap is visible. Walk a live trap with the
  Creep in the same room if she can reach it.
- **Notes:** Confirm the Dining trap in Play Mode first. Do not change the 15-second puzzle timer or the fail teleport.
  The gear puzzle is F08. Abandonment nulls stay T-130.

### T-142 — Point the coin summoners at the live chests
- **Priority:** P1 · **Phase:** 1 · **Findings:** F07-13, F07-10, F07-20
- **Problem:** Taking a coin from a live `Container.prefab` chest cannot wake the matching summoner, because each
  summoner watches an inactive leftover `ContainerControl`.
- **Files:** `BCSummoner.cs`. `hub.unity` (scene lock) to retarget the four summoners.
- **Done when:** Removing Coin1, Coin2, Coin3, or Coin4 from the live chest teleports the Creep to that summoner's
  point, writes `myRoom` and `curPoint`, and does not throw. The leftover containers stay unused.
- **Verify:** After the live chests open (T-101 / Q-02), take each coin and watch the Creep. Confirm `curPoint` is a
  point in the destination room.
- **Notes:** Needs Q-02. Do not revive `ContainerControl` for this. Play `"Watcher room"` can stay until T-302 unless
  a Creep cue is already in the sound list. Polling can become an event if that stays inside this file list.

### T-143 — Confirm Creep patrol, chase, hit, and traps in Play Mode
- **Priority:** P2 · **Phase:** 1 · **Findings:** F07-11, F07-03, F07-14, F07-15
- **Problem:** The audit read code and `hub.unity` only. Several player-facing steps still need a running game.
- **Files:** Read-only. Record results in this file.
- **Done when:** The work log says, for each step below, what happened.
- **Verify:** Play `hub` from the menu. Set `Clock` to 480. Watch Library patrol. Leave her room for 30 seconds and
  watch the Console. Walk in her room and let her chase. Take one hit and watch the time-pass watch (also T-135).
  Set `Clock` to 1680 and step on a trap, including DiningRoom. Note any exception.
- **Notes:** Does not change code. T-106, T-140, and T-141 still own the fixes.

### T-207 — Audit F07
- **Priority:** P1 · **Phase:** 2
- **Files:** Read-only for project files. Edits this file.
- **Done when:** The unread scripts are described, including the full trap feature; the state machine is drawn as a diagram with the
  condition on every transition; the patrol point tags and the room grids per floor are recorded; new tasks are on the board; `Audit: DONE` is set.

## Work log

### 2026-12-23 07:22 · T-207 · grok-b8d3 · DONE
- **Changed:** F07 now describes every in-scope script, the six state assets, the `hub` Inspector values, the state
  diagram, patrol tags and measured connectivity, the three floor grids, summoners, and the trap loop through
  `TrapController`, `ActivateBeartrap`, and `HuntCheckSolved`. Existing findings were re-read; F07-03 is now `CODE`.
  F07-06 now notes that `ChaseState.asset` already stores speed 1. New findings F07-11 to F07-24. New tasks T-139 to
  T-143. T-106 now also clears a stale transfer choice.
- **Files:** `docs/plan/features/F07-blind-creep-traps.md`, `docs/plan/BOARD.md`
- **Verified:** Read all 17 scripts in the scope table, the six state assets, and the callers listed under Scope, top
  to bottom. GUID-searched every `.unity`, `.prefab`, `.asset`, `.controller`, `.anim`, and `.playable`. Parsed
  `hub.unity` for Creep, FSM, grids, 353 patrol points, four summoners, 13 traps, `TrapControl`, and `clockCntrl`.
  Measured patrol neighbour distances from scene transforms. **Not verified:** Play Mode, so F07-11 stays `SUSPECT`.
  Unity CLI is not installed on this machine.
- **Follow-ups:** T-139 (grids and floor-3 entrances), T-140 (patrol path wait), T-141 (Dining trap and player check),
  T-142 (summoners on live chests), T-143 (Play Mode confirmation). T-106 notes updated.

### 2026-12-23 09:20 · T-106 · grok-a4n8 · VERIFY
- **Changed:** The Creep FSM no longer logs `State:` every frame. A hit now plays one Creep message, in order, starting at the first line; missing `BCMessage` refs are skipped so a hit does not throw before T-125. The hit cooldown is 200/60 seconds (about 3.3 s), counted with `Time.deltaTime` instead of 200 frames. Transfer creates its room list, adds the east neighbour with `pCol + 1`, skips the player's room and the Creep's room, and clears `ChosenRoom` when the player is not on the grid or no adjacent room is usable. A chosen room with a null entrance stays put instead of throwing. Floor grids and null floor-3 entrances are still T-139.
- **Files:** `NPC.cs`, `FiniteStateMachine.cs`, `transferState.cs`
- **Verified:** Re-read the three scripts. `unity recompile` on the running editor: no errors or warnings. **Not verified:** Play Mode. The Unity editor lock was held by T-167.
- **To verify:** Set `clockCntrl.Clock` to 480. Stand in a different room from the Creep for 60 seconds and confirm the Console has no per-frame `State:` lines and no transfer `NullReferenceException`. After T-125, get hit three times and confirm the three lines play one per hit. Test transfer with the player in a corner room and in a room with one neighbour: she moves to an adjacent room when one exists, and a failed search does not reuse the previous room. Confirm a second hit within about 3.3 seconds fails, and a hit after that succeeds.
- **Follow-ups:** none. T-125 still assigns the three message objects. T-139 still repairs the grids and floor-3 entrances.
