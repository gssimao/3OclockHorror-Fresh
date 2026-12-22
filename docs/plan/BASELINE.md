# Baseline — measured facts

Measured on **2026-12-22** against commit `55dc47a` ("main menu assets in and scene working") on `main`.
These are measurements, not opinions. Re-measure and update this file when a phase closes.
All counts exclude `AstarPathfindingProject/`, `LeanTween/`, and `TextMesh Pro/` unless stated.

## 1. Project

| Item | Value |
|---|---|
| Unity version | 6000.3.5f2 (`ProjectSettings/ProjectVersion.txt`); installed at `D:\Unity\6000.3.5f2` |
| Render pipeline | URP 17.3.0 |
| Input | Input System 1.17.0, `activeInputHandler: 2` (both old and new input enabled) |
| Pathfinding | A* Pathfinding Project (in `Assets/`), plus `com.unity.ai.navigation` 2.0.9 in the manifest |
| Tweening | LeanTween (104 calls in 28 scripts) |
| Player settings | company `DefaultCompany`, product `3OclockHorror`, version `0.2`, default 1280×720 |
| Git remote | `https://github.com/gssimao/3OclockHorror-Fresh.git` |
| Tracked files | 2,899 (2,824 under `Assets/`, 31 under `Logs/`, 5 under `UserSettings/`) |

## 2. Size

| Folder | Size |
|---|---|
| `Assets/Alpha Test/Audio` | 130.8 MB in 61 files |
| `Assets/Alpha Test/Sprites` | 33.6 MB in 618 files |
| `Assets/Alpha Test/scenes` | 8.2 MB in 20 scenes |
| `Assets/GraphCaches` | 5.1 MB |
| `Assets/AstarPathfindingProject` | 3.6 MB |
| `Assets/TextMesh Pro` | 3.4 MB |
| `Assets/Alpha Test/Fonts` | 2.0 MB |
| `Assets/LeanTween` | 1.7 MB |
| `Assets/Alpha Test/Scripts` | 0.5 MB |

Project scripts: **196 files, about 14,100 non-blank lines.** 23 of them sit directly in `Assets/`.
Largest scripts by non-blank lines: `TableManager.cs` (868), `UniversalControls.cs` (620, generated), `WatcherAI.cs` (537),
`Combination.cs` (377), `drawingPuzzle.cs` (346), `NPC.cs` (327), `clockCntrl.cs` (272).

## 3. Scenes

| Scene | In build | Size | GameObjects | Project-script components |
|---|---|---|---|---|
| `Main_Menu_Alpha_(options)` | yes, index 0 | 337 KB | 78 | 12 |
| `hub` | yes, index 1 | 4,494 KB | 1,739 | 1,011 (124 distinct scripts) |
| `End_Scene_Alpha` | yes, index 2 | 76 KB | 27 | 9 |
| `Ending` | yes, index 3 | 102 KB | 36 | 9 |
| `StartScene` | listed but **disabled** | 812 KB | 244 | 100 |
| 15 scenes under `scenes/Test Scenes/` | no | about 2.3 MB total | — | — |

Seven of the fifteen unused scenes are under a folder named `Old File Scenes/Depreciated/`.

### Scene flow as wired today

```mermaid
flowchart LR
    Menu["Main_Menu_Alpha_(options)"] -->|"MainMenu: additive load, then unload menu"| Hub[hub]
    Hub -->|"SanityManager: sanity reaches 0"| Over[End_Scene_Alpha]
    Hub -->|"endScreenControl.TriggerEnding(1..3)"| Ending[Ending]
    Ending -->|"invalid ending number"| Over
    Over -->|"EndScreen buttons"| Hub
    Over --> Menu
    Ending --> Hub
    Ending --> Menu
    Hub -->|"EscCntrl: pause menu"| Menu
    Start["StartScene (disabled in build)"] -.->|"EnterTheHouse"| Menu
```

Scene names are passed as strings set in the Inspector or hard-coded (`"Ending"`, `"End_Scene_Alpha"`, `"Main_Menu_Alpha_(options)"`).

### Most common components in `hub`

| Script | Instances | Has `Update()` | Creates its own input object |
|---|---|---|---|
| `connectedPatrolPoint` | 353 | no (but heavy `Start`) | no |
| `DrawPoint` | 128 | no | no |
| `roomCntrl` (doors) | 53 | yes | yes |
| `GameActionTrigger` | 50 | no | yes |
| `sendMessage` | 43 | no | no |
| `FlickLight` | 35 | yes | no |
| `room` | 27 | no | no |
| `ItemSlot` | 23 | no | no |
| `Inventory` | 19 | no | no |
| `ContainerControl` | 16 | yes | yes |
| `invBlinkController` | 15 | yes | no |

## 4. Code patterns

| Pattern | Hits | Files | Why it matters |
|---|---|---|---|
| `void Update()` (live, not commented out) | 76 | 76 | 39% of scripts run every frame |
| `new UniversalControls()` | 31 | 31 | Each component builds and enables its own copy of the whole input map. In `hub` that is roughly 140 live copies (53 doors + 50 triggers + 16 containers + about 23 others) |
| `FindObjectOfType` and relatives | 41 | 38 | Scene-wide search, mostly for `AudioManager` |
| `GameObject.Find("...")` | 31 | 16 | Breaks silently when an object is renamed. Most used: `"Player2"` ×6, `"BeartrapPuzzle"` ×4, `"TransitionPanel"` ×4, `"EndScreenController"` ×3, `"Listener"` ×3 |
| `FindWithTag` / `FindGameObjectsWithTag` | 10 | 8 | |
| `GetComponent` | 208 | 65 | Several inside `Update()` |
| `Debug.Log*` | 145 | 62 | One is in `FiniteStateMachine.Update()` and prints every frame |
| Public fields (rough count) | 640 | 141 | Almost no encapsulation; any script can write any state |
| Static `Action` events | 27 | 20 | Global wiring between systems; lifetimes are not managed consistently |
| Static `instance` fields | 5 | 5 | `AudioManager`, `endScreenControl`, `volumeHolder`, `Writer`, `pim` |
| `DontDestroyOnLoad` (live) | 4 | 3 | `AudioManager`, `endScreenControl` (twice), `volumeHolder` |
| Legacy `Input.*` calls still live | 9 | 5 | `InventoryManager`, `RotationBigGear`, `GearRotation`, `WorkbenchDrawer`, `JournalFunction` |
| `PlayerPrefs` | 2 | 1 | Only `SetVolume.cs`. No other setting or progress is saved |
| `try` / `catch` | 0 | 0 | |
| `TODO` / `FIXME` | 0 | 0 | Known problems are not marked in code |
| Commented-out code lines under `Scripts/` (rough) | about 150 | — | |

## 5. Input bindings (`UniversalControls.inputactions`)

| Map | Action | Bindings |
|---|---|---|
| Player | `MovePlayer` | WASD, arrow keys, gamepad left stick |
| Player | `Interact` | `E` |
| Player | `Light` | `E` with a **Hold** interaction |
| Player | `PauseMenu` | `Esc` |
| Player | `TouchInput`, `TouchPosition`, `TouchPress` | primary touch |
| UI | `CursorPosition` | mouse, touchscreen |
| UI | `Select` | left mouse, touch tap |
| UI | `OtherSelect` | right and middle mouse |

`Interact` and `Light` share the `E` key. `Interact`, `Light`, and `PauseMenu` have no gamepad binding.

## 6. Runtime evidence

Source: `%LOCALAPPDATA%\Unity\Editor\Editor-prev.log`, a session with this project on 2026-12-22 that entered Play Mode.

| Count | Exception | Where |
|---|---|---|
| 8 | `NullReferenceException` | `Inventory.OpenInv()` `Inventory.cs:204`, called from `ContainerControl.openInventory()` `:85`, from `ContainerControl.Update()` `:68` |
| 2 | `NullReferenceException` | `AudioSource.set_volume` in `AudioManager.updateVolume()` `AudioManager.cs:174`, from `volumeHolder.setVolume()` `:43`, from the volume slider |
| 2 | `InvalidOperationException: Insecure connection not allowed` | `AstarUpdateChecker` (third-party, editor only, harmless) |

The same log shows no compiler errors or warnings. No other play session has been examined.

## 7. Scripts that appear unused

Method: read the GUID from each script's `.meta`; search every `.unity`, `.prefab`, `.asset`, `.controller`, `.anim`, and
`.playable` under `Assets/` for `m_Script: {fileID: 11500000, guid: <guid>}`; then search all other project scripts for the class name.
This finds components attached in scenes and prefabs. It would miss a project script added with `AddComponent<T>()` or by
reflection; project code only ever adds `AudioSource` and `LineRenderer` that way. Treat every entry as a **candidate**: repeat the check before deleting anything.

**A. Not attached anywhere and not referenced by other code (23):**
`InputManager`, `DisableGameObjectGA`, `EnableGameObject`, `DisplayTextTimer`, `sanityChanger`, `ItemStash`, `InventoryOld`,
`InvLoader`, `ItemOld`, `ItemsTab`, `JournalFunction`, `LockUnlock`, `mover`, `photoTracker`, `riddleOpener`, `StairTransition`,
`SwitchPage`, `DisableGameAction`, `MakeBig`, `TriggerGA`, `WatcherHeadAnimation`, `invInitOpener`, `slideShowCntrl`.

**B. Attached only in scenes that are not in the build (5):** `FloorChanger`, `ClockTick`, `SightScript`, `BackImage`, `Combination`.

**C. Reachable only through A or B, or never attached (5):** `InputTouch` (used only by `InputManager`), `Tab` (base class of `ItemsTab`),
`WatcherHallway` (never attached; the three code matches are fields that share its name), `PhotoPuzzle` (a field type in
`PuzzleOpenerScript`, never attached), `NoteStarter` (a field type in `InventoryManager`, attached only in non-build scenes).

**D. Attached only in `StartScene`, which is disabled in the build (7):** `EnterTheHouse`, `GiveKey`, `FrontDoorPuzzle`, `ImagePopUp`,
`PlayerTouchWalk`, `WorkbenchDrawer`, `SetVolume`. Their fate depends on owner decision Q-03.

That is 40 of 196 scripts (20%) with no role in the shipped scene flow.

## 8. Near-duplicate code

| Files | Shared lines |
|---|---|
| `RotationBigGear.cs` / `RotationMedGear.cs` | 119 of 147 |
| `RotationMedGear.cs` / `RotationSmallGear.cs` | 119 of 135 |
| `Turn2GA.cs` / `Turn3GA.cs` (and `Turn1GA`, `Turn4GA`) | 21 of 27 |
| `ShowJournal`, `HideJournal`, `ShowMend`, `HideMend`, `ShowInteractionGA`, `HideInteractionGA`, `FullyOpenJournal`, `HideContainerItems` | eight classes of about 12 lines, each raising one static event |
| `CursorController.cs` / `CursorControl.cs` | 20 of 36 |
| `ContainerControl.cs` / `workbench_cntrl.cs` | 48 of 133 |

Three generations of inventory code exist side by side: `Scripts/Inventory/` (oldest, mostly unused), `Scripts/Inv2/`
(slot-based, 19 `Inventory` and 16 `ContainerControl` components in `hub`), and `Scripts/Containers/` (newest, ID-based,
3 `ContainerItems` and 3 `ContainerUI` components in `hub`). See [F03](features/F03-inventory-containers-crafting.md).

## 9. Audio data

`AudioManager` keeps its sound list as serialized data on a scene object, and that object is copied into four scenes:

| Scene | `AudioManager` objects | Sounds in the list |
|---|---|---|
| `Main_Menu_Alpha_(options)` | 1 | 54 |
| `hub` | 1 | 52 |
| `StartScene` | 2 | 54 and 52 |
| `Ending` | 1 | 54 |

The first `AudioManager` to load survives (`DontDestroyOnLoad`) and later ones destroy themselves, so **which list is live
depends on which scene the session started in.** Code plays 45 distinct sound names. `"TypeWriter"` is missing from the
`hub` list, so the typewriter sound is silent when `hub` is played directly in the editor.
In the `hub` list, `Door Open` and `Hunter Build up` appear twice, and `BC room`, `Fail`, `Hunter Build up`, `Match Strike`,
`Skull turn`, and `Test` are never played by code.

## 10. Repository state

- `git status` shows 30 modified or deleted files under `Logs/` and `UserSettings/` that are only editor noise;
  `.gitignore` has no rule for either folder. See T-001.
- Two untracked files sit at the repository root: `_sendmessage_report.md` and `_sendmessage_inventory.json`, an inventory
  of all 55 `sendMessage` components and their 125 lines of narrative text. Referenced from [F04](features/F04-messages-narrative.md).
- `.cursor/mcp.json` configures a Godot MCP server pointing at `D:/3AM Godot/3oCH`. It has nothing to do with this Unity project. See Q-01.
