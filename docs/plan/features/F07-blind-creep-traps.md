# F07 — The Blind Creep and traps

**Audit:** PARTIAL (2026-12-22). Read in full: `NPC`, `FiniteStateMachine`, `abstractFSMState`, `idleState`, `chaseState`,
`transferState`, `connectedPatrolPoint`, `BCSummoner`. Not yet read: `patrolState`, `waitState`, `LockedState`, `patrolPoint`,
`BCKnockoutPlayer`, `ArrayLayout`, `CustPropertyDrawer`, and both trap scripts.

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

Third-party dependency: A* Pathfinding Project (`Seeker`, `Path`), with cached graphs in `Assets/GraphCaches/` (5.1 MB).

## How it works today

- The Blind Creep is one object with `NPC` and `FiniteStateMachine`. `clockCntrl` enables it once the clock passes 480 seconds.
- **States** are ScriptableObject assets: idle, patrol, chase, transfer, wait, locked. Idle listens: if the player moves
  while in the same room, she chases. After 5 seconds idle she patrols. After 30 seconds without the player in her room
  she tries to transfer to a room next to the player's, using a grid of rooms per floor (`ArrayLayout`).
- **Movement** follows A* paths between `connectedPatrolPoint` objects (353 in `hub`). Each point finds its neighbours when
  the scene starts, by tag and distance.
- **A hit** (within 0.4 units at the end of a chase) removes 10 sanity, adds 120 seconds to the clock, closes any open
  inventory, teleports both her and the player, and plays a "time passes" animation.
- `BCSummoner` (4 in `hub`) teleports her to a spot when a specific item is taken out of a specific container.
- **Traps.** One `TrapController` and 13 `ActivateBeartrap` components in `hub`; the clock enables the traps at 1,680 seconds. Not yet read.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F07-01 | P1 | CODE | `FiniteStateMachine.Update` writes a log line every frame, and reads `currentState` outside the null check just above it | `FiniteStateMachine.cs:42-49` |
| F07-02 | P1 | CODE | The Blind Creep's three narrative messages can never play. `messageOrder` starts at 0, the method only handles 1, 2, and 3, and nothing else writes it. If it started at 1, all three would fire in one call because the checks are not chained with `else` | `NPC.cs:14, 226-243` |
| F07-03 | P1 | SUSPECT | Room transfer is probably broken. The state's `Rooms` list is declared but never created, so `Rooms.Clear()` should throw when the state is entered. One neighbour lookup uses `pCol++`, which adds the player's own room instead of the room to the east. Two `while` loops pick random rooms until one is neither hers nor the player's, and can spin forever if no such room is in the list | `transferState.cs:17, 65, 116, 157-161, 173-177` |
| F07-04 | P2 | CODE | The hit cooldown is counted in frames (200), so it is about 3.3 seconds at 60 fps and 1.4 seconds at 144 fps | `NPC.cs:110-115, 197` |
| F07-05 | P2 | CODE | Each of 353 patrol points searches the whole scene by tag in `Start` and calls `GetComponent` on every result. Connections never change at runtime and could be stored in the scene | `connectedPatrolPoint.cs:16-31` |
| F07-06 | P2 | CODE | State assets hold the state of a running game (`enteredState`, timers, the chosen room, a reference to the NPC). They work for exactly one NPC, and values persist between play sessions in the editor. `chaseState` overwrites its own serialized speed with 1 and logs an error | `abstractFSMState.cs:26-34`; `chaseState.cs:35-39`; `transferState.cs:17-18` |
| F07-07 | P2 | CODE | She moves with `transform.Translate` although she has a `Rigidbody2D`, which bypasses collision | `NPC.cs:153-180` |
| F07-08 | P3 | CODE | `abstractFSMState.enterState` assigns `success` twice so the first check is discarded; the FSM fetches a `NavMeshAgent` that movement never uses (see F00-09) | `abstractFSMState.cs:40-47`; `FiniteStateMachine.cs:24` |
| F07-09 | P3 | CODE | `NPC.hit` calls `manager.StopAll()` with no null check; `idleState` repeats the same chase check for x and y movement in two variants; footstep flags flip every frame as in F06-04 | `NPC.cs:194, 311-326`; `idleState.cs:57-101` |
| F07-10 | P3 | CODE | Four `BCSummoner`s poll a container every frame | `BCSummoner.cs:37-53` |

## Tasks

### T-106 — Blind Creep correctness
- **Priority:** P1 · **Phase:** 1 · **Findings:** F07-01, F07-02, F07-03, F07-04
- **Files:** `NPC.cs`, `FiniteStateMachine.cs`, `transferState.cs`.
- **Done when:** No per-frame logging; her three messages play one per hit, in order; entering the transfer state never
  throws or hangs and moves her to a room adjacent to the player's when one exists; the hit cooldown is measured in seconds.
- **Verify:** Confirm F07-03 first by watching the log for 60 seconds with her in a different room from the player, and record what happens.
  Then get hit three times and check the three messages. Test the transfer with the player in a corner room and in a room with one neighbour.
- **Notes:** Keep the cooldown near its current feel at 60 fps (about 3.3 seconds) and say so in the log. `BCSummoner` depends on
  `ContainerControl` (F03), which currently throws; do not try to verify summoning until T-101 is done.

### T-207 — Audit F07
- **Priority:** P1 · **Phase:** 2
- **Files:** Read-only for project files. Edits this file.
- **Done when:** The unread scripts are described, including the full trap feature; the state machine is drawn as a diagram with the
  condition on every transition; the patrol point tags and the room grids per floor are recorded; new tasks are on the board; `Audit: DONE` is set.

## Work log

_No entries yet._
