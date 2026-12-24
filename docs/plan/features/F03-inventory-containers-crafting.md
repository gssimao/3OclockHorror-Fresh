# F03 — Inventory, containers, and crafting

**Audit:** DONE (2026-12-22, T-203, grok-a4n8). Every script in the scope table was read. `hub.unity` was read for
component wiring, including `Container.prefab` and `NewWorkBench.prefab` instances, which a GUID search of unpacked
scene objects misses. Play Mode was not run.

**Q-02 recommendation:** keep the ID-based system (`ContainerItems`) and retire the slot-based one (`Inv2`). The live
pickups, journal, puzzles, workbenches, and ending door in `hub` already use `ContainerItems`. Details at the end of
this file.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/Inv2/` (slot system) | `Inventory.cs`, `InventoryManager.cs`, `ContainerControl.cs`, `Item.cs`, `ItemSlot.cs`, `ItemTooltip.cs`, `CraftingRecipe.cs`, `RecipieHolder.cs`, `InvRandomizer.cs`, `IItemContainer.cs`, `invInput.cs`, `NoteStarter.cs` †, `ItemStash.cs` † |
| `Alpha Test/Scripts/Containers/` (ID system) | `ContainerItems.cs`, `ContainerUI.cs`, `HideContainerItems.cs` |
| `Alpha Test/Scripts/Inventory/` (oldest) | `InventoryOld.cs` †, `ItemOld.cs` †, `InvLoader.cs` †, `InvSlotTextController.cs`, `JournalSlotCntrl.cs`, `workbench_cntrl.cs`, `WorkbenchDrawer.cs` ‡ |
| `Alpha Test/Scripts/Action Scripts/` | `OpenBenchGA.cs` † in `hub` (only on unused `Workbench.prefab`) |
| `Alpha Test/Scripts/Action Scripts/UI Animations/` | `ShowMend.cs`, `HideMend.cs`, `MendTouggle.cs`, `DrawerAnimationUpGA.cs`, `DrawerAnimationDownGA.cs` |
| `Alpha Test/Scripts/References for Prefabs/` | `WorkbenchGO.cs` |
| `Alpha Test/Scripts/Puzzles and UI/` | `CloseBench.cs`, `ButtonConttl.cs` |
| `Alpha Test/Scripts/InGame Actions/` | `updateContainer.cs` |
| `Alpha Test/Scripts/` | `CallCraftDelegate.cs`, `GiveKey.cs` ‡, `ItemsTab.cs` †, `Tab.cs` † |
| `Assets/` (loose) | `BenchSlider.cs`, `invBlinkController.cs`, `invInitOpener.cs` † |
| Prefabs | `Alpha Test/Prefabs/Container.prefab`, `NewWorkBench.prefab`, `Workbench.prefab` (unused in `hub`) |

† unused in the shipped scene flow (GUID search on 2026-12-22). ‡ attached only in `StartScene`, which is disabled in the build.
`invInput.cs` was missing from the earlier scope table; it lives on `Listener` in `hub` and opens the journal.

Item assets live under `Inv2/ItemS/`. `Item.cs` is shared by both live systems.

## How it works today

Two inventory systems are still in the project. In `hub`, **the path the player actually uses is the ID system**.
The slot system is leftover wiring: 16 unpacked `ContainerControl` objects, a player `Inventory` with no UI slots, and
an inactive Inventory Canvas. A third, oldest generation is commented-out or unused code.

The earlier partial audit counted 3 `ContainerItems` in `hub` because it searched unpacked objects. The nine world
chests and two workbenches are prefab instances, so the live count is **14** `ContainerItems` (3 unpacked + 9
`Container.prefab` + 2 `NewWorkBench.prefab`).

### ID system (live)

`ContainerItems` extends `GameActions`. It holds an integer `ID` and a `List<Item>`. Empty slots are `null`.
On `Awake` it writes itself onto each item's `container` field (`ContainerItems.cs:23-27`).

**Player inventory** is `Player2/Journal/Task_Inv`: `ContainerItems` ID **1**, `bJournal = 1`, five slots, all empty
at start. Because `bJournal` is set, it subscribes to `ItemSlot.SendItem` in `Awake` and stays subscribed
(`ContainerItems.cs:21-22`). `JournalToggle` redraws it when the journal opens (`JournalToggle.cs:25-32`).
The five journal slots' buttons call `ItemSlot.Send`.

**World chests** are nine `Container.prefab` instances. Each has `GameActionTrigger` (`bAutoTrigger: 1`),
`ContainerItems` ID **0**, three slots, `HideContainerItems`, and drawer up/down actions. Walking into the trigger
runs `ContainerItems.Action()`, which raises `ShowUiSlotItems` and subscribes to `ItemSlot.SendItem`
(`ContainerItems.cs:41-45`). `ContainerUI` ID 0 on `Dialog Canvas/InteractDrawer` draws the three slots
(`ContainerUI.cs:26-38`). Leaving the trigger runs `HideContainerItems`.

**Workbenches** are two `NewWorkBench.prefab` instances, also ID 0. Opening one also shows the Mend UI (`ShowMend`).
The Mend button calls `CallCraftDelegate.CraftClick`, which raises `CallCraftDelegate.Craft`. Every enabled
`RecipieHolder` then tries every recipe against its own container (`RecipieHolder.cs:21-26`).

**Moving an item.** Clicking a slot calls `ItemSlot.Send`, which raises `SendItem(item, item.container.ID)`
(`ItemSlot.cs:44-47`). A listening container ignores the event when `incomingID == ID` (same container) and otherwise
puts the item in its first empty slot, then asks the source to remove it (`ContainerItems.cs:95-113`). So a click in
a world chest (ID 0) is taken by the journal (ID 1). A click in the journal (ID 1) is taken by whichever ID 0
container is still listening.

**Puzzle rewards.** `TableManager` raises `SendItem(2, 1)` when the coin table is solved (`TableManager.cs:277, 309`).
`VirtualContainer` ID 2 in WestHallway holds `BrokenLadder_B` and, on that event, sends slot 0 to the journal
(`ContainerItems.cs:138-147`).

**Checks that read the journal (`Task_Inv` / ID 1):**
`PuzzleOpenerGA` (coin table; asks for container ID 1), `PhotoPuzzleOpenerGA` (photos 2–5),
`DoorTeleport` on `LadderToF3` (needs `Fixed_Ladder`) and on the basement ending `Door` (needs `Crucifix`).

### Slot system (leftover)

`Inventory` stores items on an `ItemSlot[]`. In `hub` every one of the 19 `Inventory` components has `itemSlots: []`.
The 23 `ItemSlot` objects in the scene belong to the ID-system UI, the crafting window, and the drag ghost, not to
these arrays.

`ContainerControl.Start` calls `myInv.CloseInv()`, which writes the current slots back to `items` and then sets
`itemSlots = null` (`Inventory.cs:213-226`, `ContainerControl.cs:54`). The next `OpenInv` logs "Slots not found" and
throws on `itemSlots.Length` (`Inventory.cs:200-204`). `openInventory` sets `active = true` only after `OpenInv`, so
every later `E` throws again (`ContainerControl.cs:82-86`). That is the exception seen 8 times in `Editor-prev.log`.

`PlyInventory` is the leftover player inventory (`PInv: 1`, no slots). `Inventory.ContainsItem` / `AddItem` walk
`itemSlots`, so with an empty array `ContainsItem` is always false and `AddItem` always fails.

Four leftover containers are still active and tagged `Interactible`: Kitchen, Collections Room `Spare Room`,
F2 hub `Container` (holds `Coin4`), UnlockablePath `Container`. Twelve more sit inactive in rooms. The leftover
`Workbench` is inactive and still lists Note 1 and the three gears.

`PickUpLadder`, `PlaceLadder`, and `rightendingdoor` still point at `PlyInventory`, but those three components are
disabled. The live ladder and ending door use `DoorTeleport` and the journal.

### Item queries, by system

| Script | System | What it asks | Live in `hub`? |
|---|---|---|---|
| `PuzzleOpenerGA` | ID, journal ID 1 | four coins | yes, New PuzzleTable |
| `PhotoPuzzleOpenerGA` | ID, journal | Photo 2, 3, 4, 5 | yes, New Photo Frame |
| `DoorTeleport` | ID, journal | `Fixed_Ladder` or `Crucifix` | yes, LadderToF3 and basement Door |
| `CraftingRecipe` / `RecipieHolder` | ID, workbench container | recipe pieces | yes, two NewWorkBenches |
| `roomCntrl.CheckKey` | slot, `PlayerInvetory` | door key | code is live, but every `hub` door has `PlayerInvetory: {fileID: 0}`. Yellow/Green `MyKey` are set on two unlocked doors, so the key check never runs |
| `WatchCtrl` | slot, `PlyInventory` | adds three gears at midnight | yes. `AddItem` fails because `PlyInventory` has no slots |
| `rightendingdoor` | slot, `PlyInventory` | Crucifix | component disabled |
| `PickUpLadder` / `PlaceLadder` | slot, `PlyInventory` | broken / fixed ladder | both disabled |
| `PuzzleOpenerScript` | slot, `PlyInventory` | coins / photos | Photo Frame object inactive; live openers are the GA scripts |
| `EnterTheHouse` / `GiveKey` / `HuntCheckSolved` tutorial branch | slot | tutorial key | `StartScene` only |
| `PhotoPuzzle` | slot | photos | unused; live photo wall is `PhotoController` |

An item picked up through a live `Container.prefab` chest goes into the journal list. Slot-system checks never see
that list. In `hub` the remaining enabled slot-system grant is `WatchCtrl`; the doors and puzzles that still matter
read the journal.

### Where the progression items sit

| Item | Live holder in `hub` | Also listed on leftover slot container |
|---|---|---|
| Coin1 | NWBedroom `Container.prefab` | NWBedroomCnt (inactive) |
| Coin2 | SWBathroom `Container.prefab` | SWBathroomCnt (inactive) |
| Coin3 | LadderRoom `Container.prefab` | SWBedroomCnt1 (inactive) |
| Coin4 | Child'sRoom `Container.prefab` | ChildsRoomCnt (inactive) **and** F2 hub leftover `Container` (active) |
| Photo 2 | DiningRoom `Container.prefab` | — |
| Photo 3 | LivingRoom `Container.prefab` | — |
| Photo 4 | Library `Container.prefab` | — |
| Photo 5 | F1 hub `NewWorkBench` | — |
| Photo 1 | `PhotoController.Photos` (puzzle wall, not a pickup) | — |
| Photo 6 | a `LPhotoCntrl` only | — |
| CrucifixA | NEBedroom1 `Container.prefab` | NEBEdCnt (inactive) |
| CrucifixB | MasterBedroom `Container.prefab` | MstrBed (inactive) |
| BrokenLadder_A | F2 hub `NewWorkBench (1)` | — |
| BrokenLadder_B | `VirtualContainer` ID 2 | — |
| Gears 1–3, Note 1 | leftover inactive Workbench `Inventory.items` | — |
| Amulet | leftover inactive Statue Room `Spare Room` | not on any prefab chest |
| Notes 2–6, Russle Key, tutorial items | not referenced in `hub` | — |

`PhotoController.Start` shuffles Photo 1–4 onto the wall and writes `date` and `numeral` onto those `Item` assets
(`PhotoController.cs:57-75`). The photo opener still asks the journal for Photo 2–5, so Photo 5 on the workbench is
required and Photo 1 is not a world pickup.

### Can the player finish with items as wired today?

**Not reliably, and several required steps cannot succeed on the current wiring.**

What can work in principle, if ID transfer works in Play Mode: walk into a prefab chest, see the three drawer slots,
click an item, and have the journal take it; open the coin table or photo frame with the journal check; solve the
coin table and receive `BrokenLadder_B`; put ladder halves or crucifix halves on a workbench and mend them; use
`Fixed_Ladder` on LadderToF3 and `Crucifix` on the basement door.

Where it breaks:

1. Four leftover `ContainerControl` objects are active. Walking up and pressing `E` throws `NullReferenceException`
   (`Inventory.OpenInv`). The 2026-12-22 editor log matches this.
2. Every world chest and both workbenches use ID 0. Combined with subscriptions that are never removed (F03-03), a
   click can be offered to every container opened so far.
3. The journal has five slots. Four coins fill most of it. A full journal silently refuses a new item
   (`ContainerItems.ReceiveItem` only writes into a `null` slot).
4. Mend runs every recipe on every enabled workbench. Clock, Coin, and Photo recipes have **no `result`**. `Craft`
   still removes the pieces, then `MendItem(null)` returns (`CraftingRecipe.cs:28-32`, `ContainerItems.cs:115-117`).
   Putting coins or photos on a bench and pressing Mend destroys them.
5. `WatchCtrl` tries to put the three gears into `PlyInventory`, which cannot hold them. The pocket-watch puzzle
   itself uses scene gear objects, not these items; the clock recipe would consume the gear items if they ever
   reached a bench.
6. The Amulet is only on an inactive leftover container. Notes 2–6 are not placed in `hub`. Neither is required by
   the live ID-system checks listed above.

Play Mode was not run, so (2) and the drawer UI itself are still `SUSPECT` at runtime. The slot-system throw is
already `RUNTIME`.

### Script notes (every file in scope)

**Inv2.** `Inventory` — slot list API; `OpenInv`/`CloseInv` assume `itemSlots` stays assigned; `AddInvokers` is empty.
`InventoryManager` — drag-and-drop handlers for events that are never raised; `ActivateInventory` still used by
`ContainerControl`. Lives on inactive Character Panel. `ContainerControl` — distance + `E` to open a slot inventory;
16 copies in `hub`. `Item` — shared ScriptableObject; runtime fields `container`, `myInv`, `myDoor`, `isRead`, `desc`.
`ItemSlot` — ID-system slot: `UpdateSlot` / `ClearSlot` / `Send`. The `Item` member is a field, not a property, so
slot-system writes do not refresh the icon. `ItemTooltip` — show/hide; follow-mouse is commented out.
`CraftingRecipe` — `CanCraft` logs `container.name` when `container` is null; two identical `Craft` overloads.
`RecipieHolder` — crafts every listed recipe on `CallCraftDelegate.Craft`. `InvRandomizer` — empty lists on inactive
Character Panel. `IItemContainer` — interface implemented by `Inventory` and unused `ItemStash`. `invInput` — `E`
opens/closes the journal via GameActions; Esc toggles pause canvas. `NoteStarter` — unused note-chain setup that
writes `Item.myInv`. `ItemStash` — unimplemented interface, unused.

**Containers.** `ContainerItems` — live storage and transfer. `ContainerUI` — draws matching ID; hide tween calls
`StopListening`, which nothing subscribes to. `HideContainerItems` — raises `HideItems`.

**Oldest Inventory folder.** `InventoryOld` / `ItemOld` — fully commented out. `InvLoader` — unused boot that opens
every `ContainerControl`. `InvSlotTextController` — on Task_Inv; all five `slots` are `{fileID: 0}`, so it never
writes text. `JournalSlotCntrl` — Start null-check only; Update commented out. `workbench_cntrl` — leftover slot
workbench, inactive. `WorkbenchDrawer` — StartScene / old test scenes.

**Actions and UI.** `OpenBenchGA` — slot-system bench opener; only on unused `Workbench.prefab`. `ShowMend` /
`HideMend` — raise mend UI events; used by NewWorkBench. `MendTouggle` — tweens the Mend object.
`DrawerAnimationUpGA` / `DownGA` — tween `InteractDrawer`. `WorkbenchGO` — publishes canvas, tooltip, player for
`OpenBenchGA`. `CloseBench` — on-screen control with empty path, on inactive Inventory Canvas. `ButtonConttl` —
hides three puzzle objects at Start; recipe button wiring is commented out. `updateContainer` — swaps filled/empty
sprites from leftover `ContainerControl.getItemCount` (MstrBed, Dining Room). `CallCraftDelegate` — Mend button.
`GiveKey` — StartScene slot pickup. `ItemsTab` / `Tab` — unused. `BenchSlider` — Mend animation; `slideSlider` is
wired on a different button, Craft uses `CallCraftDelegate`. `invBlinkController` — 15 copies; `Start` takes
`Inventory` from the parent, which prefab chests do not have, so it disables itself. `invInitOpener` — fully
commented out.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F03-01 | P0 | RUNTIME | Opening a leftover `ContainerControl` throws `NullReferenceException`. `CloseInv()` sets `itemSlots = null`; `Start` calls `CloseInv()`; refill code is commented out. Seen 8 times. After the throw, `active` is never set, so every further `E` throws again | `Inventory.cs:204, 225`; `ContainerControl.cs:54, 66-69, 82-90`; `Editor-prev.log` |
| F03-02 | P0 | CODE | Corrected: **all 19** `Inventory.itemSlots` arrays in `hub` are empty, including `PlyInventory`. The 23 `ItemSlot` objects are ID-system UI, not these arrays. The earlier "19 of 23" count mixed the two. Live pickups are prefab `ContainerItems`, not these slot inventories. Four leftover `ContainerControl` objects are still active and can throw F03-01 | `hub.unity` every `Inventory.itemSlots: []`; active leftovers: Kitchen, Collections `Spare Room`, F2 hub `Container`, UnlockablePath `Container` |
| F03-03 | P1 | RUNTIME | Confirmed 2026-12-23 in Play Mode, then fixed in T-109. Before the fix, opening Coin1 then Coin2 left both chests subscribed; a journal click sent Coin2 into the closed Coin2 chest. After the fix, leaving a chest drops its click subscription and a journal click stays in the journal | Pre-fix: `ContainerItems.cs` `Action()` / `OnTriggerExit(Collider)`; post-fix: `ContainerItems.cs` `StartClickListening` / `StopClickListening`; `ContainerUI.cs` `HideContainerUI` |
| F03-04 | P1 | CODE | Fixed in T-109. `ContainerItems` now subscribes in `OnEnable` and unsubscribes in `OnDisable`, so disable then enable leaves it working | `ContainerItems.cs` `OnEnable` / `OnDisable` |
| F03-05 | P1 | CODE | `Item` assets hold runtime state: `container`, `myInv`, `myDoor`, `isRead`, rewritten `desc`. Play Mode writes the assets. Restart reloads the scene, not the assets | `Item.cs:12, 23, 26, 34, 61` |
| F03-06 | P1 | CODE | Fixed in T-109. `PuzzleOpenerGA` resets `bRecieved` and `containerItems`, waits up to 1 s, then logs `No container received.` if ID 1 never answers | `PuzzleOpenerGA.cs` `RecieveContainer` |
| F03-07 | P2 | CODE | Slot-system drag-and-drop cannot run. `AddInvokers` / `RemoveInvokers` are empty and `ItemSlot` has no pointer handlers | `Inventory.cs:229-236`; `InventoryManager.cs:61-88`; `ItemSlot.cs` |
| F03-08 | P2 | CODE | 16 leftover `ContainerControl` components each poll distance and input every frame through their own input object | `ContainerControl.cs:60-80` |
| F03-09 | P2 | CODE | `CraftingRecipe.CanCraft` reads `container.name` when `container` is null. The two `Craft` overloads are identical; `puzzleReady` is ignored | `CraftingRecipe.cs:16, 21-44` |
| F03-10 | P2 | CODE | `Item.NextNoteInit` uses `nextNote.myInv` two lines before the null check | `Item.cs:34-36` |
| F03-11 | P3 | CODE | `Inventory.AddItem` can show "Inventory is Full" once per slot; `countArrayItems` counts with a loop | `Inventory.cs:74-104, 183-191`; `invBlinkController.cs:26` |
| F03-12 | P3 | CODE | `workbench_cntrl` shares 48 of its lines with `ContainerControl`; the oldest inventory folder is mostly unused | BASELINE sections 7 and 8 |
| F03-13 | P0 | CODE | Live world containers are 9 `Container.prefab` + 2 `NewWorkBench.prefab` instances, all `ContainerItems` ID **0**. A GUID search of unpacked `hub` objects finds only 3 `ContainerItems` and misses them. T-101 cannot treat "16 ContainerControls" as the live pickup path | `Container.prefab`; `NewWorkBench.prefab`; nine + two prefab instances in `hub.unity` |
| F03-14 | P1 | CODE | Clock, Coin, and Photo recipes have no `result`. `Craft` removes the pieces, then `MendItem(null)` returns. Mend on a bench that holds coins or photos destroys them. Crucifix and Ladder recipes do have results | `ClockRecipie.asset`, `CoinRecipie.asset`, `PhotoRecipie.asset`; `CraftingRecipe.cs:28-32`; `ContainerItems.cs:115-117`; NewWorkBench recipe list |
| F03-15 | P1 | CODE | Both workbenches' `RecipieHolder` subscribe to the same `Craft` event, so one Mend click crafts on every enabled bench | `RecipieHolder.cs:10-26`; two NewWorkBench instances |
| F03-16 | P1 | CODE | `ReceiveItem` calls `tempContainer.RemoveItem` with no null check. `ItemSlot.Send` reads `localItem.container.ID`. An item whose `container` was never set throws | `ContainerItems.cs:100-108`; `ItemSlot.cs:46-47` |
| F03-17 | P1 | CODE | The journal has five slots. `ReceiveItem` drops nothing and takes nothing when no slot is null, so a full journal silently refuses items. Four coins already use four slots | `Task_Inv` `ContainerItemList` size 5; `ContainerItems.cs:102-113` |
| F03-18 | P1 | CODE | Fixed in T-115. The midnight grant is gone. The live pocket watch uses scene gears, so Gear 1–3 are not added to `PlyInventory` or the journal | `WatchCtrl.cs` midnight branch; F08 T-213 |
| F03-19 | P1 | CODE | The same `Item` assets are listed on leftover slot containers and on live prefab chests (all four coins, both crucifix halves). `ContainerItems.Awake` points `item.container` at the prefab; the leftover still holds the same asset | leftover `ContainerControl.Items` vs prefab `ContainerItemList` overrides in `hub.unity` |
| F03-20 | P2 | CODE | Fixed in T-109. Every `ContainerItems` now subscribes to `ContainerUI.StopListening`; hiding the drawer unsubscribes closed world containers from clicks | `ContainerItems.cs` `OnEnable`; `ContainerUI.cs:42` |
| F03-21 | P2 | CODE | `ItemSlot.Item` is a field. Slot-system code that sets `slot.Item` never calls `UpdateSlot`, so even a repaired slot array would not refresh icons | `ItemSlot.cs:17, 21-36`; `Inventory.cs:65, 88` |
| F03-22 | P2 | CODE | `PhotoController.DistPhotos` writes `date` and `numeral` onto Photo 1–4 assets | `PhotoController.cs:69-70` |
| F03-23 | P3 | CODE | `InvSlotTextController` on Task_Inv has five null slot references, so journal slot text never updates | `hub.unity` Task_Inv `InvSlotTextController.slots` all `{fileID: 0}` |
| F03-24 | P3 | CODE | `invBlinkController` on prefab chests looks for a parent `Inventory`, finds none, and disables itself. Blink children on those prefabs stay unused | `invBlinkController.cs:14-20`; `Container.prefab` |

## Q-02 recommendation

**Keep the ID-based system (`ContainerItems`) and retire `Inv2` slot inventories.**

Why: in `hub` the journal, nine chests, two workbenches, coin and photo openers, ladder door, and ending door already
use `ContainerItems`. The slot-system player inventory cannot hold an item. The remaining enabled slot grant
(`WatchCtrl`) is already broken. Reversing the migration would mean moving every live chest and both workbenches
back onto `Inventory`/`ContainerControl`, then rewriting every ID-system check.

| Option | What it costs | What it leaves broken until done |
|---|---|---|
| **Keep ID system (recommended)** | Disable or delete 16 leftover `ContainerControl` objects and the empty `PlyInventory` path (T-101). Fix ID subscriptions, recipes, and workbench craft (T-109, T-113, T-114). Point `WatchCtrl` at the journal or stop granting gear items (T-115). Then T-308 deletes unused slot scripts | F03-03, F03-14, F03-15 until those tasks land. Prefab chests themselves already open through `GameActionTrigger` |
| Keep slot system | Re-wire 19 empty `itemSlots` arrays, restore `CloseInv`/`OpenInv`, give `PlyInventory` real slots, convert 9 prefab chests and 2 workbenches back to `ContainerControl`, rewrite `PuzzleOpenerGA`, `PhotoPuzzleOpenerGA`, `DoorTeleport`, `RecipieHolder`, `TableManager` rewards, and journal UI | The whole live pickup path, until that rewrite is finished. Larger scene edit, needs the `hub` lock |

T-101 should follow the recommended option unless the owner answers Q-02 the other way.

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
- **Verify (Play Mode, not run in this audit):**
  1. Start `hub`. Open the Console. Walk into Kitchen leftover `ContainerControl` and press `E`. Expect `NullReferenceException` at `Inventory.OpenInv` (F03-01 / F03-02 leftovers).
  2. Walk into a prefab chest (for example NWBedroom Coin1). Expect the InteractDrawer to show the coin, with no exception.
  3. Click the coin. Open the journal. Expect the coin in a journal slot.
  4. F03-03: open chest A, leave, open chest B, click the item in B, and see whether it also moves because A is still listening. Then click a journal item and see whether it jumps to a closed chest.

### T-101 — Make world containers open and show their items
- **Priority:** P0 · **Phase:** 1 · **Findings:** F03-01, F03-02, F03-13
- **Problem:** Four leftover `ContainerControl` objects in `hub` still throw on `E`. The live chests are ID-system prefabs.
- **Files:** `hub.unity` (scene lock). Code only if Q-02 rejects the recommendation: `Inventory.cs`, `ContainerControl.cs`.
- **Done when:** No leftover `ContainerControl` throws; every live prefab chest opens, shows its items, lets the player take them into the journal, and closes, repeatedly, with no exception in the log.
- **Verify:** Open and close five different prefab chests twice each; take an item from one into the journal; walk the four leftover spots named in F03-02; check the log.
- **Notes:** `BLOCKED` on Q-02. T-203 recommends keeping the ID system: this task then disables or removes the leftover
  slot containers rather than repairing `Inventory.OpenInv`. If the owner chooses the slot system instead, this task
  becomes that migration. Do not run with T-109 if both edit `hub.unity`.

### T-109 — Fix container event subscriptions
- **Priority:** P1 · **Phase:** 1 · **Findings:** F03-03, F03-04, F03-06, F03-20
- **Problem:** Containers listen when they should not and stop listening when they should, so items go to the wrong place.
- **Files:** `ContainerItems.cs`, `ContainerUI.cs`, `PuzzleOpenerGA.cs` (owned by F08; do not run alongside an F08 task on that file).
- **Done when:** At any moment only the containers that are actually open receive a clicked item; opening a container ten times
  leaves one subscription; disabling and re-enabling a container leaves it working; `PuzzleOpenerGA` cannot wait forever.
- **Verify:** Confirm F03-03 first (T-203 Play Mode step 4). Then: open container A, close it, open container B, click an item, and confirm it goes to the journal and nowhere else.
- **Notes:** Can proceed before Q-02 is answered, since the ID system is kept under either answer. Hide currently does not unsubscribe (`StopListening` has no listeners).

### T-113 — Stop recipes with no result from destroying items
- **Priority:** P0 · **Phase:** 1 · **Findings:** F03-14, F03-09
- **Problem:** Mend removes Clock, Coin, and Photo pieces and produces nothing, so those items can vanish from the workbench.
- **Files:** `CraftingRecipe.cs`. Recipe assets only if a result must be assigned: take the prefab/asset lock.
- **Done when:** A recipe with no result does not remove pieces; `CanCraft` does not throw when the container is null; Crucifix and Ladder still mend.
- **Verify:** Put the four coins on a workbench, press Mend, confirm the coins are still there. Repeat with crucifix halves and confirm a Crucifix appears.
- **Notes:** P0 because it can destroy progression items. Independent of Q-02.

### T-114 — Craft only on the workbench that is open
- **Priority:** P1 · **Phase:** 1 · **Findings:** F03-15
- **Problem:** One Mend click runs every enabled `RecipieHolder`, including the other workbench.
- **Files:** `RecipieHolder.cs`, `CallCraftDelegate.cs`
- **Done when:** Mend crafts only against the workbench the player opened.
- **Verify:** Put crucifix halves on one bench and ladder halves on the other; open one bench, Mend, and confirm only that bench's recipe completes.

### T-115 — Stop `WatchCtrl` granting gears to the empty slot inventory
- **Priority:** P1 · **Phase:** 1 · **Findings:** F03-18
- **Problem:** At midnight `WatchCtrl` calls `PlyInventory.AddItem` for the three gears. That inventory has no slots, so the grants fail.
- **Files:** `WatchCtrl.cs`
- **Done when:** Either the gears appear in the journal, or the grant is removed because the pocket-watch puzzle uses scene gears and does not need the items. Do not change midnight timing.
- **Verify:** Reach the WatchCtrl window (`Clock.Clock` 1680–1682) and confirm no exception; if items are kept, they show in the journal.
- **Notes:** Read F08 before choosing keep vs remove. `workbench` on this component is unassigned (`fileID: 0`).

### T-308 — Retire the inventory system that is not kept
- **Priority:** P1 · **Phase:** 3 · **Findings:** F03-07, F03-12, F03-13, F03-19
- **Problem:** Two live systems and one dead one for the same job.
- **Files:** Decided by Q-02 and T-203. Under the recommended answer: leftover `Inv2` container objects in `hub.unity`, then unused slot scripts.
- **Done when:** One inventory system remains, every item query in the game goes through it, and the scripts of the others are deleted.
- **Notes:** `BLOCKED` on Q-02, T-203, and T-101. T-203 is done; still needs Q-02 and T-101.

### T-309 — Keep runtime state out of `Item` assets
- **Priority:** P2 · **Phase:** 3 · **Findings:** F03-05, F03-10, F03-22
- **Files:** `Item.cs` and every script that reads or writes `container`, `myInv`, `myDoor`, `isRead`, `desc`, `date`, or `numeral` on an `Item`.
- **Done when:** Playing the game in the editor leaves every `Item` asset file unchanged, and restarting from the pause menu starts with fresh item state.
- **Verify:** `git status` after a play session shows no `.asset` changes; restart mid-run and check that a read note is unread again.
- **Notes:** Do after T-308 so the work is done once.

## Work log

### 2026-12-22 18:18 · T-203 · grok-a4n8 · DONE
- **Changed:** F03 now describes the live ID-system prefab chests and workbenches, the leftover slot-system objects, every item query, whether a run can finish, every previously unread script, a corrected F03-02, and a Q-02 recommendation to keep `ContainerItems`.
- **Files:** `docs/plan/features/F03-inventory-containers-crafting.md`, `docs/plan/BOARD.md`
- **Verified:** Read every in-scope script. Counted unpacked components and prefab instances in `hub.unity`. Matched item GUIDs to holders. Re-checked F03-01 through F03-12 against the source. Did not run Play Mode, so F03-03 is still `SUSPECT` and the drawer take/put loop is not runtime-confirmed. F03-02 as originally written is corrected from scene YAML, not from Play Mode.
- **Follow-ups:** T-113, T-114, T-115. T-101 notes updated. Play Mode steps for F03-02 leftovers and F03-03 are under T-203 Verify.

### 2026-12-22 18:22 · T-113 · grok-a4n8 · VERIFY
- **Changed:** Mend no longer removes pieces when a recipe has no `result`. `CanCraft` returns false on a null container instead of reading `container.name` and throwing. Crucifix and Ladder recipes still have results, so they still consume pieces and add the crafted item.
- **Files:** `CraftingRecipe.cs`
- **Verified:** Re-read `CraftingRecipe.cs`, `RecipieHolder.cs`, and the five recipe assets. Clock, Coin, and Photo recipes still have no `result`; Crucifix and Ladder still do. Batch-mode compile: exit 0, `CompileScripts` present, no `error CS`. Play Mode was not run.
- **To verify:** Start `hub`. Put the four coins on a workbench, press Mend, and confirm the coins are still on the bench. Put CrucifixA and CrucifixB on a workbench, press Mend, and confirm a Crucifix appears and the halves are gone. Repeat with BrokenLadder_A and BrokenLadder_B for Fixed_Ladder. Check the Console for exceptions.
- **Follow-ups:** none

### 2026-12-23 11:07 · T-109 · grok-k7p2 · VERIFY
- **Changed:** World containers subscribe to item clicks only while open, and only once. Hiding the drawer unsubscribes them. The journal stays subscribed while enabled. Persistent container events subscribe in `OnEnable` and unsubscribe in `OnDisable`. `PuzzleOpenerGA` resets its wait flags and gives up after 1 s if no ID 1 container answers.
- **Files:** `ContainerItems.cs`, `PuzzleOpenerGA.cs`. `ContainerUI.cs` already raised `StopListening` on hide; no edit was needed there.
- **Verified:** Pre-fix Play Mode in `hub` confirmed F03-03: after opening Coin1 and Coin2, both chests stayed subscribed; clicking journal Coin2 moved it into the closed Coin2 chest at (975.79, 47.76). `unity recompile` exit 0. Post-fix Play Mode, driven by teleport and `ItemSlot.SendItem` / `Action()`, not by walking or clicking slot buttons: start listeners were journal only; opening Coin1 added one chest listener and opened the drawer; leaving dropped back to journal only and closed the drawer; opening Coin2 and clicking Coin2 put it in `Task_Inv`; leaving and clicking journal Coin2 left Coin2 in the journal with the drawer closed. Opening Coin1 ten times left one chest subscription. Disable/enable of `Task_Inv` restored the journal listener, and Coin1 then moved into the journal. Disable/enable of the Coin1 chest restored `ContainerRequest`, and putting Coin1 back from the journal worked. With `Task_Inv` disabled, `PuzzleOpenerGA.Action` logged `No container received.` after the timeout; with the journal restored, the opener received ID 1 and showed the missing-coins hint. Did not walk with WASD or click the drawer/journal slot buttons.
- **To verify:** Start `hub`. Walk into the Coin1 chest, leave, walk into the Coin2 chest, click Coin2 in the drawer, and confirm it appears in the journal and nowhere else. Leave, open the journal, click Coin2, and confirm it stays in the journal. Open and close one chest several times, then take and put an item. Disable and re-enable a chest if you can, then confirm it still takes items. Interact with the coin table without the four coins and confirm a hint appears rather than a hang.
- **Follow-ups:** none

### 2026-12-23 11:17 · T-114 · grok-a4n8 · VERIFY
- **Changed:** Mend crafts only on the workbench whose item list was last shown. `RecipieHolder` listens to `ShowUiSlotItems` and `HideItems`, matches the open bench by list instance because both benches share ID 0, and returns from `Craft` when that bench is not open. `CallCraftDelegate.cs` did not need a change.
- **Files:** `RecipieHolder.cs`, `docs/plan/features/F03-inventory-containers-crafting.md`, `docs/plan/BOARD.md`
- **Verified:** Pre-fix Play Mode in `hub`: wrote CrucifixA/B onto `NewWorkBench` and BrokenLadder_A/B onto `NewWorkBench (1)`, opened the first bench, called `CraftClick`. First bench became Crucifix and the closed second bench became Fixed_Ladder (F03-15). `unity recompile` exit 0. After the fix, the same setup: opening `NewWorkBench` and Mend left Crucifix on the first bench and the ladder halves on the second; opening `NewWorkBench (1)` and Mend left the crucifix halves on the first bench and Fixed_Ladder on the second; hiding the drawer and Mend left both sets of halves in place. **Not verified:** walking to each bench, placing the halves by clicking slots, or pressing the Mend button by hand. `BenchSlider.slideSlider` still calls `Craft` on one serialized holder; that path was not retested.
- **To verify:** Start `hub`. Put crucifix halves on one bench and ladder halves on the other by clicking. Open the first bench, press Mend, and confirm only the Crucifix appears. Close it, open the second bench, press Mend, and confirm only Fixed_Ladder appears. Check the Console for exceptions.
- **Follow-ups:** none

### 2026-12-23 22:28 · T-115 · grok-k7p2 · VERIFY
- **Changed:** At midnight `WatchCtrl` still hides HUD `Clock Base` and shows journal `Clock Puzzle`. It no longer counts `PlyInventory` or grants Gear 1–3 to the player or the unassigned workbench. The live watch keeps using the scene gears. Midnight timing is unchanged. Serialized `inv`, `workbench`, and `Gear1`–`Gear3` fields stay so `hub` wiring is not lost.
- **Files:** `WatchCtrl.cs`
- **Verified:** Read F08 pocket-watch notes: the repair panel uses scene gears, not the Gear 1–3 items. `unity recompile` exit 0. Play Mode in `hub`: start `Clock.Clock` about 6.9, `PlyInventory.Count()` 0, journal empty, `Clock Puzzle` hidden. Set `Clock.Clock` to 1680 by eval. After Update, `Clock` was 1683.6, HUD `Clock Base` hidden, `Clock Puzzle` shown, `PlyInventory.Count()` still 0, journal still empty, Console had no errors. Did not wait for the clock to reach 1680 on its own, and did not open the pocket watch.
- **To verify:** Start `hub`. Let the clock reach 1680, or set `Clock.Clock` to 1680. Confirm no exception, HUD clock hides, journal `Clock Puzzle` appears, and Gear 1–3 do not appear in the journal. Open the pocket watch from that button and confirm the scene gears are still there.
- **Follow-ups:** none

