# F03 — Inventory, containers, and crafting

**Audit:** PARTIAL (2026-12-22). Read in full: `Inventory`, `InventoryManager`, `ContainerControl`, `Item`, `ItemSlot`,
`CraftingRecipe`, `ContainerItems`, `OpenBenchGA`, and `PuzzleOpenerGA` (owned by F08). Everything else in scope is unread.

**This is the least healthy feature and the most connected one. Its audit (T-203) should be the first audit done.**

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/Inv2/` (slot system) | `Inventory.cs`, `InventoryManager.cs`, `ContainerControl.cs`, `Item.cs`, `ItemSlot.cs`, `ItemTooltip.cs`, `CraftingRecipe.cs`, `RecipieHolder.cs`, `InvRandomizer.cs`, `IItemContainer.cs`, `NoteStarter.cs` †, `ItemStash.cs` † |
| `Alpha Test/Scripts/Containers/` (ID system) | `ContainerItems.cs`, `ContainerUI.cs`, `HideContainerItems.cs` |
| `Alpha Test/Scripts/Inventory/` (oldest) | `InventoryOld.cs` †, `ItemOld.cs` †, `InvLoader.cs` †, `InvSlotTextController.cs`, `JournalSlotCntrl.cs`, `workbench_cntrl.cs`, `WorkbenchDrawer.cs` ‡ |
| `Alpha Test/Scripts/Action Scripts/` | `OpenBenchGA.cs` |
| `Alpha Test/Scripts/Action Scripts/UI Animations/` | `ShowMend.cs`, `HideMend.cs`, `MendTouggle.cs`, `DrawerAnimationUpGA.cs`, `DrawerAnimationDownGA.cs` |
| `Alpha Test/Scripts/References for Prefabs/` | `WorkbenchGO.cs` |
| `Alpha Test/Scripts/Puzzles and UI/` | `CloseBench.cs`, `ButtonConttl.cs` |
| `Alpha Test/Scripts/InGame Actions/` | `updateContainer.cs` |
| `Alpha Test/Scripts/` | `CallCraftDelegate.cs`, `GiveKey.cs` ‡, `ItemsTab.cs` †, `Tab.cs` † |
| `Assets/` (loose) | `BenchSlider.cs`, `invBlinkController.cs`, `invInitOpener.cs` † |

† appears unused (BASELINE section 7). ‡ attached only in `StartScene`, which is disabled in the build.

## How it works today

Two inventory systems are live in `hub` at the same time, sharing the same `Item` assets. A third, older one is dead code.
The commit history ("Inventory System Update", "inventories with IDs", "New coin replication bug") shows a migration from
the first to the second that was not finished.

**Slot system (`Inv2`).** An `Inventory` component holds a list of `Item`s and an array of `ItemSlot` UI elements.
`ContainerControl` (16 in `hub`) is a world container: every frame it measures its distance to the player, and on `E`
within range it calls `Inventory.OpenInv()`. `OpenBenchGA` does the same for workbenches through static events.
`InventoryManager` wires seven drag-and-drop events per inventory.
Game logic that asks "does the player have item X" through this system: locked doors (`roomCntrl.CheckKey`), `PlaceLadder`,
`PickUpLadder`, `WatchCtrl`, `AnswerCheckPocketWatch`, `rightendingdoor`, `HuntCheckSolved`, `PuzzleOpenerScript`, `EnterTheHouse`, `GiveKey`.

**ID system (`Containers`).** `ContainerItems` (3 in `hub`) is a game action holding an integer `ID` and a list of `Item`s.
Everything is connected by static events: `ShowUiSlotItems` tells `ContainerUI` what to draw, `ItemSlot.SendItem` fires when
a slot is clicked and every listening container decides whether to take the item, `PuzzleOpenerGA.ContainerRequest` asks
"container with this ID, identify yourself", and `TableManager.SendItem` delivers puzzle rewards. Each `Item` asset stores a
pointer back to the container holding it. `CraftingRecipe` mends items inside a `ContainerItems`.
Game logic that uses this system: `DoorTeleport`, `PuzzleOpenerGA`, `PhotoPuzzleOpenerGA`, `JournalToggle`, `RecipieHolder`.

**Unknown, and the first thing the audit must answer:** whether an item picked up through one system is visible to checks
made through the other. If not, a key collected through a `ContainerItems` container cannot open a `roomCntrl` door.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F03-01 | P0 | RUNTIME | Opening a world container throws `NullReferenceException`. `CloseInv()` sets `itemSlots = null`; `ContainerControl.Start` calls `CloseInv()`; the code that used to refill the slots is commented out. Seen 8 times in one session. After the throw, `active` is never set, so every further `E` press throws again | `Inventory.cs:204, 225` (and commented lines `:199, :216`); `ContainerControl.cs:54, 66-69, 82-90`; `Editor-prev.log` |
| F03-02 | P0 | SUSPECT | Removing the exception will probably not make those containers usable: in `hub.unity`, 19 of the 23 serialized `itemSlots` arrays are empty, so the world containers have no UI slots assigned at all | `hub.unity`, `itemSlots: []` |
| F03-03 | P1 | SUSPECT | Containers accumulate click subscriptions. `ContainerItems.Action()` adds a listener every time the container is opened, and the only code that removes it is `OnTriggerExit(Collider)`, the 3D callback, which never fires in a 2D game. A clicked item is then offered to every container ever opened, and ends in the last one that has room, which may not be the one on screen. This is a likely cause of items vanishing or appearing duplicated | `ContainerItems.cs:41-49, 95-114` |
| F03-04 | P1 | CODE | `ContainerItems` subscribes to four static events in `Awake` but unsubscribes in `OnDisable`. A container that is disabled and re-enabled never hears anything again | `ContainerItems.cs:16-35` |
| F03-05 | P1 | CODE | `Item` assets hold runtime state and scene references: `container`, `myInv`, `myDoor`, `isRead`, and a rewritten `desc`. In the editor, playing writes into the asset files. In a build, "restart" reloads the scene but not the assets, so a second run starts with notes already read and items pointing at destroyed containers | `Item.cs:12, 23, 26, 34, 61`; `EscCntrl.cs:21` |
| F03-06 | P1 | CODE | `PuzzleOpenerGA` always asks for container ID `1`, never resets its "answer received" flag (so from the second use it does not wait and reuses whichever container answered last), and waits forever if no container has ID 1 | `PuzzleOpenerGA.cs:17, 34, 48-51` |
| F03-07 | P2 | CODE | The drag-and-drop path cannot run. `Inventory.AddInvokers` and `RemoveInvokers` are empty and `ItemSlot` has no pointer handlers, so the seven events `InventoryManager` subscribes to are never raised. About 110 lines and the legacy `Input.mousePosition` calls inside them are dead | `Inventory.cs:229-236`; `InventoryManager.cs:61-88, 112-217`; `ItemSlot.cs` |
| F03-08 | P2 | CODE | 16 `ContainerControl` components each measure distance and read input twice every frame, each through its own input object | `ContainerControl.cs:60-80` |
| F03-09 | P2 | CODE | `CraftingRecipe.CanCraft` throws in exactly the case it tries to report: it reads `container.name` when `container` is null. Its two `Craft` overloads are identical and the `puzzleReady` parameter is ignored | `CraftingRecipe.cs:16, 21-44` |
| F03-10 | P2 | CODE | `Item.NextNoteInit` uses `nextNote.myInv` two lines before checking it for null | `Item.cs:34-36` |
| F03-11 | P3 | CODE | `Inventory.AddItem` calls `IsFull()` inside its loop and can show "Inventory is Full" once per slot; `countArrayItems()` counts with a loop instead of `items.Count` and is called every frame by 15 `invBlinkController`s | `Inventory.cs:74-104, 183-191`; `invBlinkController.cs` |
| F03-12 | P3 | CODE | `workbench_cntrl` shares 48 of its lines with `ContainerControl`; the oldest inventory folder is mostly unused | BASELINE sections 7 and 8 |

## Tasks

### T-203 — Audit F03
- **Priority:** P0 · **Phase:** 2 (do this first; T-101 and T-308 depend on it)
- **Problem:** Nobody can safely fix containers until it is known which objects use which system and how items cross between them.
- **Files:** Read-only for project files (scene YAML may be read). Edits this file.
- **Done when:** This file contains (1) a table of every container, workbench, and inventory object in `hub` with the system it
  uses, its ID or slot wiring, and whether it works; (2) for every script that queries items, which system it asks;
  (3) a plain answer to "can the player finish the game with items as wired today, and where does it break";
  (4) a description of every unread script in scope; (5) confirmation or dismissal of F03-02 and F03-03 in Play Mode, or `VERIFY` with steps;
  (6) a recommendation for Q-02 with the cost of each option. Then set `Audit: DONE`.

### T-101 — Make world containers open and show their items
- **Priority:** P0 · **Phase:** 1 · **Findings:** F03-01, F03-02
- **Problem:** Pressing `E` at any of the 16 `ContainerControl` containers throws and shows nothing.
- **Files:** Decided by T-203. At minimum `Inventory.cs`, `ContainerControl.cs`; probably `hub.unity` (scene lock).
- **Done when:** Every world container in `hub` opens, shows its items, lets the player take them, and closes, repeatedly, with no exception in the log.
- **Verify:** Open and close five different containers twice each; take an item from one; check the log.
- **Notes:** `BLOCKED` on T-203 and Q-02. If the answer to Q-02 is to move every container to the ID system, this task
  becomes that migration for the 16 containers, and the slot-system code is then removed by T-308.

### T-109 — Fix container event subscriptions
- **Priority:** P1 · **Phase:** 1 · **Findings:** F03-03, F03-04, F03-06
- **Problem:** Containers listen when they should not and stop listening when they should, so items go to the wrong place.
- **Files:** `ContainerItems.cs`, `ContainerUI.cs`, `PuzzleOpenerGA.cs` (owned by F08; do not run alongside an F08 task on that file).
- **Done when:** At any moment only the containers that are actually open receive a clicked item; opening a container ten times
  leaves one subscription; disabling and re-enabling a container leaves it working; `PuzzleOpenerGA` cannot wait forever.
- **Verify:** Confirm F03-03 first and log the steps that reproduce it. Then: open container A, close it, open container B, click an item, and confirm it goes to the player and nowhere else.
- **Notes:** Can proceed before Q-02 is answered, since the ID system is kept under either answer. Read T-203's results first if they exist.

### T-308 — Retire the inventory system that is not kept
- **Priority:** P1 · **Phase:** 3 · **Findings:** F03-07, F03-12
- **Problem:** Two live systems and one dead one for the same job.
- **Files:** Decided by Q-02 and T-203.
- **Done when:** One inventory system remains, every item query in the game goes through it, and the scripts of the others are deleted.
- **Notes:** `BLOCKED` on Q-02, T-203, and T-101.

### T-309 — Keep runtime state out of `Item` assets
- **Priority:** P2 · **Phase:** 3 · **Findings:** F03-05, F03-10
- **Files:** `Item.cs` and every script that reads or writes `container`, `myInv`, `myDoor`, `isRead`, or `desc` on an `Item`.
- **Done when:** Playing the game in the editor leaves every `Item` asset file unchanged, and restarting from the pause menu starts with fresh item state.
- **Verify:** `git status` after a play session shows no `.asset` changes; restart mid-run and check that a read note is unread again.
- **Notes:** Do after T-308 so the work is done once.

## Work log

_No entries yet._
