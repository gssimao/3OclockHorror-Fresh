# F02 — Player, rooms, doors, and light

**Audit:** PARTIAL (2026-12-22). Read in full: `PlayerMovement`, `room`, `roomCntrl`, `LightMatch`, `CandleScript`, `FlickLight`,
`Match`, `pim`, `TeleportPoint`, `DestroyMask`. Not yet read: `DoorTeleport`, `FloorChanger`, `StairTransition`, `SightScript`,
`LightCandleGA`, `PlaceLadder`, `PickUpLadder`, `SnowParticleControl`.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/` | `PlayerMovement.cs`, `LightMatch.cs`, `Match.cs`, `FlickLight.cs`, `CandleScript.cs`, `DestroyMask.cs`, `FloorChanger.cs` †, `StairTransition.cs` †, `SightScript.cs` † |
| `Alpha Test/Scripts/Game Managers/` | `room.cs`, `roomCntrl.cs`, `pim.cs` |
| `Alpha Test/Scripts/Action Scripts/Door Teleport/` | `DoorTeleport.cs` |
| `Alpha Test/Scripts/Action Scripts/` | `LightCandleGA.cs` |
| `Alpha Test/Scripts/InGame Actions/` | `TeleportPoint.cs`, `PlaceLadder.cs` |
| `Assets/` (loose) | `PickUpLadder.cs`, `SnowParticleControl.cs` |

† appears unused (BASELINE section 7).

## How it works today

- **Player.** `PlayerMovement` sits on an object named `Player2`, which six scripts find by that name. The same object also
  carries `SanityManager`, `clockCntrl`, and `LightMatch`. Movement is read from the input map in `Update` and applied with
  `Rigidbody2D.MovePosition` in `FixedUpdate`. Movement is blocked while any canvas in its `Canvases` list is active.
  It stores the current `room` in `myRoom` and the floor as a string in `playerFloor` (`"FirstFloor"`, `"SecondFloor"`, ...).
- **Rooms.** `room` (27 in `hub`) is a data holder: name, floor number, camera point, Watcher spawn points, Blind Creep entrance point.
  There is no room manager. "Which room is the player in" is whatever was last written to `PlayerMovement.myRoom`.
  Room names are compared as strings in several systems (`"Outside"` in the clock, audio, and footsteps).
- **Doors.** `roomCntrl` (53 in `hub`) is a door. It reads its own room from its parent and its destination from the
  grandparent of `entrancePointRoom`. Walking into it, or pressing `E` inside it, fades a full-screen panel, moves the
  player to the entrance point, and sets `myRoom`. Locked doors check the slot-system `Inventory` for a key item (see F03),
  or open a padlock canvas. Enemies passing through a door have their room swapped as well.
  `DoorTeleport` (4 in `hub`) is a newer door written as a game action.
- **Light.** `LightMatch` scales a sprite mask around the player; the mask size is the player's field of view.
  `SanityManager.ChangeSanity` shrinks or grows it with sanity. `CandleScript` toggles a candle's light and mask.
  `FlickLight` (35 in `hub`) animates mask cutoff and a material property every frame.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F02-01 | P1 | CODE | Holding `E` shrinks the player's light by 0.1 each time, permanently, with no lower limit. `E` is also the interact key. The handler is named `LosingSanity` but does not change sanity. The owner confirmed the mechanic is intended but wants it on its own key (Q-04); the tutorial script calls the same action `UseQ` | `LightMatch.cs:26, 40-43`; `Light` bound to `<Keyboard>/e` with Hold; `DeleteAfterInteract.cs:8, 44` |
| F02-02 | P1 | CODE | A door drops its `E` subscription when **any** collider leaves it. An enemy walking out while the player stands in the doorway makes the door stop responding until the player steps out and back in | `roomCntrl.cs:144-147` |
| F02-03 | P2 | CODE | Each of the 53 doors runs four scene-wide searches in `Awake` (one by type, three by name). If `Player2`, `Listener`, or `TransitionPanel` is renamed or inactive at load, every door throws | `roomCntrl.cs:52-58` |
| F02-04 | P2 | CODE | All 53 doors run `Update` every frame, though only doors with `WatchHallwayTrigger` set do anything in it | `roomCntrl.cs:81-97` |
| F02-05 | P2 | SUSPECT | Opening an unlocked door calls `manager.Play` with no null check, unlike other call sites. If the door's cached `AudioManager` was the duplicate that destroyed itself (F10-04), the door throws | `roomCntrl.cs:76` |
| F02-06 | P2 | SUSPECT | A door sets `myRoom` to the destination immediately but moves the player 0.3 s later. In between, enemies, audio, and the clock see the player in a room they have not entered. Nothing prevents a second transition starting during the first | `roomCntrl.cs:160-187` |
| F02-07 | P2 | CODE | The lit-room mask has no clamp. Sanity changes and F02-01 can push its scale to zero or below | `LightMatch.cs:48-52`; `SanityManager.cs:98` |
| F02-08 | P2 | CODE | Each candle builds and enables an input object it never reads, and searches for `Listener` to fill a field used only in commented-out code | `CandleScript.cs:17-26` |
| F02-09 | P2 | SUSPECT | Each of 35 `FlickLight` components writes `_LightWave` to its material every frame. If they share one material, the last writer wins and all lights flicker in step; in the editor this also edits the material asset on disk | `FlickLight.cs:30` |
| F02-10 | P3 | CODE | Footstep logic resets its own "is playing" flag every frame, so `AudioManager.Play` is called every frame while walking indoors. It only sounds right because `Play` ignores a sound that is already playing | `PlayerMovement.cs:107-120` |
| F02-11 | P3 | CODE | Fragile constants: `getJournal()` returns `Canvases[2]` by position; the floor is a string read or written by four other scripts (`NPC`, `FloorAudioController`, `PlaceLadder`, `FloorChanger`); `"Outside"` is compared as a string in four scripts | `PlayerMovement.cs:20, 180`; `clockCntrl.cs:80` |
| F02-12 | P3 | CODE | `room.getWatcherSpawn()` logs on every call | `room.cs:33` |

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

### T-202 — Audit F02
- **Priority:** P1 · **Phase:** 2
- **Problem:** Eight scripts are unread; the two door implementations (`roomCntrl`, `DoorTeleport`) and how floors change have not been compared; F02-05, F02-06, and F02-09 are unconfirmed.
- **Files:** Read-only for project files. Edits this file.
- **Done when:** Every script in scope is described, the SUSPECT findings are confirmed or dismissed, the door types in `hub` are
  counted by kind (auto, press `E`, key-locked, padlock, `DoorTeleport`), new tasks are on the board, and `Audit: DONE` is set.

## Work log

_No entries yet._
