# F09 — Scene flow, pause menu, game over, and endings

**Audit:** DONE (2026-12-23, T-209, grok-f9a2). Every script in the scope table was read. The four shipped scenes
and `StartScene` were read for component wiring. Play Mode was not run.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/` | `MainMenu.cs`, `endScreenControl.cs`, `EndScreen.cs`, `EndingFade.cs`, `RighEndingNoDiamondSequence.cs`, `TryingToLeaveEndingRoom.cs` |
| `Alpha Test/Scripts/InGame Actions/` | `EscCntrl.cs`, `AltarCntrl.cs` |
| `Assets/` (loose) | `endScreenDisplay.cs`, `FadeController.cs`, `DiamondCntrl.cs`, `CoinEnding.cs`, `rightendingdoor.cs` |

Scenes: `Main_Menu_Alpha_(options)`, `hub`, `End_Scene_Alpha`, `Ending`. The scene flow diagram is in
[BASELINE.md](../BASELINE.md) section 3.

Callers that live in other features, read for this audit and not owned here: `SanityManager.cs` (`GameOver`, T-103),
`clockCntrl.cs` (`Gettime`, `StopTime`, commented time-out load), `invInput.cs` (`Esc` toggles `EscMenu`),
`PlayerMovement.cs` (`leftSide`, `Canvases`), `DoorTeleport.cs` (live basement ending door, T-119),
`SkullEnd.cs` / `UpdatePillarStage.cs` (activate the Library `Diamond`), `TableManager.cs` (shows `CoinEndScene`),
`sendMessage.cs` (ending and game-over lines), `AudioManager.cs` (the persistent manager).

GUID search on 2026-12-23: `MainMenu` once on the menu; `endScreenControl`, `AltarCntrl`, `DiamondCntrl`,
`TryingToLeaveEndingRoom`, `RighEndingNoDiamondSequence`, `CoinEnding`, and `rightendingdoor` once each in `hub`;
`EscCntrl` once in `hub` and once in `StartScene`; `EndScreen` once in `End_Scene_Alpha` and once in `Ending`;
`EndingFade` once in `Ending`; `endScreenDisplay` once in `End_Scene_Alpha`; `FadeController` once in `hub` and
once in `End_Scene_Alpha`. `rightendingdoor` on basement `Door` is `m_Enabled: 0`.

## How it works today

### Persistent objects

Two objects survive scene loads. `AudioManager.Awake` keeps the first manager and destroys later copies
(`AudioManager.cs:24-34`). The menu object is `AudioManager(Main)`. `hub` and `Ending` each have an `AudioManager`;
`End_Scene_Alpha` has none and relies on the persistent one.

`endScreenControl` sits on `hub` object `EndScreenController`. `Start` keeps the first instance, destroys a later
copy, and calls `DontDestroyOnLoad` on the survivor and again on `this` (`endScreenControl.cs:14-27`). It stores
`endMessage`, `endingCondition`, and `Finaltime`. `Player` is unassigned; `TriggerEnding` finds `"Player2"` if
needed (`:28-36`).

`volumeHolder` no longer uses `DontDestroyOnLoad`. T-102 writes `AudioListener.volume` and PlayerPrefs instead.

### Menu to game

`MainMenu` is on menu object `Main Menu`. `mMenuScene` is `hub`. `Awake` finds an `AudioManager`, stops every
sound, and plays `"Theme"` (`MainMenu.cs:25-30`). `Update` re-searches while the manager is missing (`:37-42`).
The unused wave fields (`material`, `amplitude` 0.25, `omega` 0.4) are never written.

**Start Button** calls `PlayGame`, which stops `"Theme"` and starts `LoadYourAsyncScene` (`:48-52, 59-81`):
activate `Fade`, trigger `fadeOut`, wait 0.5 s, load `hub` additively, wait until that load is done, unload the
menu. It does not wait for the fade to finish. **Quit** calls `Application.Quit`. `FadeBackground` tweens the
three menu images to alpha 0; the Start click also hides a menu object.

### Pause menu and game time

`invInput` on `Player2/Listener` listens to `PauseMenu` (`Esc`). `PauseGame` only toggles `EscMenu`
(`invInput.cs:112-122`). Nothing in that path sets `Time.timeScale`. `EscMenu` is not in
`PlayerMovement.Canvases` (`hub` lists Inventory Canvas, `BCKnockout`, `RedBook`, `Lock`, `CoinPuzzle`,
`PhotoPuzzle`). The clock adds `Time.deltaTime` while `stopTime` is false (`clockCntrl.cs:101-114`). Walking,
enemies, and the clock therefore continue behind the pause canvas. That is F01-07; T-117 owns the freeze.
F11 is not audited yet.

`EscMenu` starts inactive and holds `EscCntrl`. `Fade` is the `hub` `Fade` object (starts inactive, `CanvasGroup`
alpha 0). `CantScapeMessage` is `Esc Menu Leave message` (`"It is useless my son, you can't leave now."`).
`Awake` finds an `AudioManager` (`EscCntrl.cs:14-17`).

Restart (`ReloadGame`) reloads the active scene by name when `endingTriggered` is false (`:18-27`). Main menu
stops all sound twice, logs `"Main menu time"`, and starts `LoadYourAsyncScene` (`:29-45, 51-69`): activate
`Fade`, trigger `fadeOut`, load `Main_Menu_Alpha_(options)` additively, wait while the load is unfinished **and**
the fade alpha is not 1, then unload the current scene. The wait ends as soon as either the load or the fade
finishes (F09-01).

When `endingTriggered` is true, both buttons hide `EscMenu` and play `CantScapeMessage` with the creepy font.
The only caller that sets the flag true is `rightendingdoor.EndingComplete(true)` (`rightendingdoor.cs:77`).
That component is disabled, so the flag stays false for the whole shipped run (F09-11). `AltarCntrl` calls
`EndingComplete(false)` when an ending is chosen, which does not change the live flag.

`StartScene` also has `EscCntrl` on an inactive `EscMenu`, with `CantScapeMessage` unassigned. That scene is
disabled in the build (Q-03).

### Game over

`SanityManager.GameOver` (T-103, pending Play Mode) plays the death video, writes `"You went insane."` onto
`endScreenControl.endMessage`, loads `End_Scene_Alpha` additively, makes it active, and unloads `hub`
(`SanityManager.cs:206-242`). The commented `clockCntrl` path that would load scene index 2 and write
`"You ran out of time."` is unused (`clockCntrl.cs:131-136`; F05-11 / T-116). After 3 AM the clock still drains
sanity by 20 every 10 seconds, so a time-out death uses the same `"You went insane."` line.

`End_Scene_Alpha` has no `AudioManager` and no `EndScreenController`. `endScreenDisplay` on `Game Over Screen`
picks one of four `sendMessage` objects in `Awake` (`endScreenDisplay.cs:18-39`). All four objects start active
with `instaPlay`, so each also queues its line on load (F04-09 / T-124). `Start` finds `endScreenControl` and
writes `endMessage` onto `Time's Up`. If the text is exactly `"You ran out of time."` it also shows `3 AM`;
otherwise it hides `3 AM`. Both branches assign the same text (`:41-55`). `3 AM` and `Time's Up` start inactive.

`EndScreen` on `Canvas` has `gameScene` `hub` and `menuScene` `Main_Menu_Alpha_(options)`. Restart finds an
`AudioManager`, stops all sound, loads `hub` by name, and hides the cursor (`EndScreen.cs:12-18`). Main menu
loads the menu scene and shows the cursor (`:19-23`). Restart and Return to Menu start active.

`FadeController` on game-over `Fade` has both fields unassigned. Its methods are empty (`FadeController.cs:24-32`).
The same empty component sits on `hub` `Main Camera`.

### Coin-table slideshow

Solving the coin table sets `TableManager.fin` and `endCanvTime` to now plus 2 seconds
(`TableManager.cs:1028-1032`). `Update` then activates `CoinEndScene` only while realtime is inside that
one-second window (`:186-189`). `CoinEndScene` starts inactive. `CoinEnding.Start` records realtime, shows
`chest1`, and schedules `chest2` at +2 s, `chest1` fade end at +4.5 s, and `ladder` at +6.5 s
(`CoinEnding.cs:30-46`). `Update` fades the images with `Time.deltaTime` and finally shows `Button`, which
hides `CoinEndScene` (`hub` Button `onClick`). Inactive `Photo Frame` still points `coinCanv` at
`CoinEndScene`; `PuzzleOpenerScript` never activates that field. T-211 owns the coin-table solve path.

### How the player reaches the ending room

The live basement door is `Door` in `BasementMainRoom`. It has an auto `GameActionTrigger` and enabled
`DoorTeleport` whose `Key` list holds the Crucifix (`guid: bc2b45ea7abecec46aed25b0aeb16af0`) and whose
destination is `EndingRoom/EntrancePoint`. Unlocking that door currently throws (F02-15), and a successful
entry writes `myRoom = null` (F02-16). T-119 owns both.

The same `Door` still holds disabled `rightendingdoor`. That script would require the Crucifix on the empty
slot inventory `PlyInventory` **and** all three `symbolUpdater`s active, then fade, teleport, set `myRoom` to
`EndingRoom`, play `"Door Open"`, and call `EndingComplete(true)` (`rightendingdoor.cs:56-85, 87-113`). A
failed check plays `Mesage Redbook hint locked Door` and `"Locked Door"`. Because the component is disabled,
none of that runs.

`EndingRoom` holds `Altar`, `EntrancePoint`, `Door (Ending to Main-Basement)`, candles, and the ending
messages. `TryingToLeaveEndingRoom` on the return door measures distance to `Player2`. Inside 0.5 and `E`,
it plays `Mesage Ending door` once, then `Trying to leave Father Message` with the creepy font
(`TryingToLeaveEndingRoom.cs:24-36`). It does not teleport. `Awake` builds input and never disables it
(`:17-22`).

### Diamond, `leftSide`, and the three endings

World object `Diamond` is a child of `Library`, tagged `Interactible`, and starts inactive. Solving the third
skull stage calls `SkullEnd.OpenLeftEnding`, which activates that object (`UpdatePillarStage.cs:45-53`;
`SkullEnd.cs:18-23`). T-216 owns the statue puzzle.

`DiamondCntrl.Update` runs only while that object is active and `diamondTaken` is false. Every such frame it
writes `PlayerMovement.leftSide = true`, even when the player is not in the Library (`DiamondCntrl.cs:41-57`).
Inside distance 1, `E` sets `diamondTaken`, shows `LeftEndScreen`, and stops the clock.

`LeftEndScreen` starts inactive. Child `ScreenOne` starts active; `ScreenTwo` starts inactive and nothing
activates it (F04-13). **Stay** hides `LeftEndScreen`, calls `libupdaterfin.updateSpriteFinal`, and
`DiamondCntrl.ResumeTime`. **Leave** calls `triggerEnding1` and has a second empty persistent call.
`triggerEnding1` stores ending 1 and `Realtime`, resumes the clock, and loads `Ending` (`:29-34`).

`AltarCntrl` on `Altar` finds `EndScreenController` in `Awake` and builds input (`AltarCntrl.cs:24-29`).
`OnDisable` disables that input. Inside distance 1, `E` activates root canvas `RightEnding` (starts inactive).
If `leftSide` is true it also activates child `DiamondEnding` and plays `With  Diamond Final message` with
the creepy font; otherwise it activates child `NoDimondEnding` and plays `Mesage No Diamond final message`
(`:51-74`). The clock is stopped either way. `Complete Ending Message` is a child of `DiamondEnding` and
starts inactive; activating the parent does not activate that child (F04-13 / T-127).

**Wear The mask** on `NoDimondEnding` calls `triggerEnding2`. **Give the Diamond** on `DiamondEnding` calls
`triggerEnding3`. Both store the ending number and `Realtime`, resume the clock, call `EndingComplete(false)`,
and load `Ending` (`:35-48`).

`RighEndingNoDiamondSequence` is on `NoDimondEnding`. Its eight candle fields are stripped `Candle.prefab`
roots. `Update` counts a 10-second timer and decreases `totalCandles`, but nothing calls `turnOffCandles`,
so the candles never go out (`RighEndingNoDiamondSequence.cs:25-78`).

Exact conditions:

| Ending | Title on `EndingFade` | Hub trigger | Required state |
|---|---|---|---|
| 1 | The Night Robber | `DiamondCntrl.triggerEnding1` from **Leave** | Library `Diamond` active (skull stage 3) and taken; player chooses Leave |
| 2 | The Night Dweller | `AltarCntrl.triggerEnding2` from **Wear The mask** | In `EndingRoom`; `leftSide` still false, so the Library diamond was never activated |
| 3 | The Night Cleanser | `AltarCntrl.triggerEnding3` from **Give the Diamond** | In `EndingRoom`; `leftSide` true, which today happens as soon as `Diamond` is active |

`TriggerEnding` writes `endingCondition` and `Finaltime` from `clockCntrl.Gettime()`, which returns `Realtime`
(wall time since `hub` loaded, including outdoor time), then `LoadScene("Ending")` (`endScreenControl.cs:28-36`).
`hub` unloads. The persistent `AudioManager` and `EndScreenController` remain.

Entering `EndingRoom` does not by itself choose an ending. The crucifix door is the gate (T-119). Ending 2
needs the player to reach the altar without the skull reward. Endings 1 and 3 need floor 3 and the statues
(T-119, T-216).

### The `Ending` scene

`EndingFade` is on `Ending Manager`. `Awake` finds `"EndScreenController"` and `"AudioManager"` by name,
copies `endingCondition` and `Finaltime`, plays `Start Message` (`"Today I rest with the knowledge of what
happened that night."`), and stops all sound (`EndingFade.cs:29-39`). Condition 1, 2, or 3 starts the matching
coroutine. Any other number logs an error and loads `End_Scene_Alpha` (`:47-66`).

Each coroutine plays `"Theme"`, fades and zooms house images, waits, plays `EndingMessage1/2/3`, then shows
`Leave Button` and writes the title plus `CalculateEndTime` (`:72-159`). `CalculateEndTime` formats
`Final Time {minutes}m:{seconds}s`, and the title already ends in `"Final Time:"` (F09-07).
`ProgresButtons` is `Leave Button`, which starts inactive. Restart, Return to Menu, and
`ComgratualionScrean` also start inactive. **Leave** activates the congratulations screen, Restart, and
Return to Menu, then hides itself.

Ending 2 fades `HouseFarWithMask` (`TheMaskBackGround`) but zooms it from `HouseFar`'s scale, then fades
`MasksBackground` and zooms `HouseFar` (`:113-116`). `BigMask` is assigned and never read.

`EndScreen` on `Ending` `Canvas` uses the same `hub` / menu names as the game-over screen. Restart and
Return to Menu start inactive until Leave is pressed.

`Ending` also contains an `AudioManager`. After a normal run the persistent manager already exists, so that
copy destroys itself in `Awake`. `EndingFade.Awake` then finds whichever object named `AudioManager` is still
alive. Script execution order is not set in `ProjectSettings`.

### Restart and leftover state

Pause restart, game-over Restart, and ending Restart all `LoadScene("hub")` (or the active scene name).
`AudioManager` and `endScreenControl` survive. `endScreenControl.endingCondition`, `Finaltime`, and
`endMessage` keep the last run's values until something overwrites them. Static fields and `Item` assets
also keep play-mode values (F03, README section 5 rule 7). T-110 owns a clean restart. T-309 owns `Item`
assets.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F09-01 | P1 | CODE | Returning to the main menu waits while the load is unfinished **and** the fade is unfinished, so it stops waiting as soon as either one completes. The current scene can be unloaded before the menu has loaded, or before the screen is black. The condition was meant to keep waiting until both are done. The boolean is unambiguous; Play Mode is still needed to see which race appears | `EscCntrl.cs:63-68`; `hub` `Fade` `CanvasGroup` starts alpha 0 |
| F09-02 | P1 | CODE | Restart reloads `hub` in place from the pause menu, the game-over screen, and the ending screen. `AudioManager` and `endScreenControl` survive, static fields keep their old values, and `Item` assets keep whatever was written during the run. A restarted game does not start from a clean state. `volumeHolder` is no longer one of the survivors | `EscCntrl.cs:18-21`; `EndScreen.cs:12-17`; `endScreenControl.cs:14-27`; README section 5 rule 7 |
| F09-03 | P2 | CODE | `endScreenControl` sets up its singleton in `Start`, not `Awake`, so anything reading `instance` in its own `Awake` or `Start` may get null. It calls `DontDestroyOnLoad(this)` even on the duplicate it has just destroyed, and finds the player by the name `"Player2"` | `endScreenControl.cs:14-27, 30-35`; `hub` `Player` `{fileID: 0}` |
| F09-04 | P2 | CODE | The `Ending` scene cannot be opened on its own: `EndingFade.Awake` requires objects named `"EndScreenController"` and `"AudioManager"` to exist and throws without them. `endScreenDisplay` in the game-over scene has the same dependency on `endScreenControl`. `End_Scene_Alpha` has no `AudioManager` of its own | `EndingFade.cs:32, 38`; `endScreenDisplay.cs:44-45`; scene GUID search 2026-12-23 |
| F09-05 | P2 | CODE | `MainMenu.Awake` uses the `AudioManager` without a null check, then `Update` re-searches for it every frame while it is missing. Which object's `Awake` runs first decides whether the menu throws | `MainMenu.cs:25-30, 37-42` |
| F09-06 | P2 | CODE | Three different ways of changing scene are in use (additive load then unload, direct `LoadScene`, reload of the active scene), and scene names are typed as strings in several places | `MainMenu.cs:73-80`; `EscCntrl.cs:21, 61-68`; `endScreenControl.cs:36`; `EndingFade.cs:64`; `EndScreen.cs:16, 21`; `SanityManager.cs:227-240` |
| F09-07 | P3 | CODE | The ending screen prints "Final Time" twice: once in the title text and again in the formatted time | `EndingFade.cs:96, 126, 156, 181` |
| F09-08 | P3 | CODE | The game-over reason is chosen by comparing the message text with the literal `"You ran out of time."`; both branches then do the same assignment. The 3 AM object is the only difference | `endScreenDisplay.cs:45-54`; `End_Scene_Alpha` `3 AM` and `Time's Up` |
| F09-09 | P3 | CODE | `EscCntrl.MainMenu` looks up the `AudioManager` again on each call, stops all sound twice, and leaves a debug log | `EscCntrl.cs:29-45` |
| F09-10 | P1 | CODE | `DiamondCntrl` writes `leftSide = true` every frame the Library `Diamond` is active, before the player takes it. After skull stage 3 the altar always takes the diamond branch, so ending 2 can no longer be chosen even if the diamond was never picked up | `DiamondCntrl.cs:41-57`; `SkullEnd.cs:22`; `AltarCntrl.cs:61-72`; `hub` `Diamond` starts inactive |
| F09-11 | P1 | CODE | The pause lock after an ending never engages. `EndingComplete(true)` is only called from `rightendingdoor`, and that component is disabled on basement `Door`. Live entry is `DoorTeleport`, which does not set the flag. Restart and Main Menu from pause still work in `EndingRoom` | `rightendingdoor.cs:77`; `hub` `Door` `rightendingdoor` `m_Enabled: 0`; `DoorTeleport` enabled; `EscCntrl.cs:18-44` |
| F09-12 | P2 | CODE | The no-diamond candle sequence never turns a candle off. `turnOffCandles` is never called; `Update` only advances a timer and decrements `totalCandles` | `RighEndingNoDiamondSequence.cs:25-78`; `hub` `NoDimondEnding` |
| F09-13 | P2 | CODE | Ending 2 zooms the wrong images. `HouseFarWithMask` is scaled from `HouseFar`'s `localScale`, then `HouseFar` is zoomed after `MasksBackground` fades in. `BigMask` is assigned and unused | `EndingFade.cs:113-116, 20`; `Ending` objects `TheMaskBackGround`, `HouseBack`, `Mask background`, `Big Mask` |
| F09-14 | P2 | CODE | Pause does not freeze the run. `Esc` only toggles `EscMenu`. `Time.timeScale` stays 1, `EscMenu` is not in `PlayerMovement.Canvases`, and `clockCntrl` keeps adding `Time.deltaTime`. Same defect as F01-07 | `invInput.cs:112-122`; `clockCntrl.cs:101-114`; `hub` `PlayerMovement.Canvases` |
| F09-15 | P2 | CODE | `MainMenu.LoadYourAsyncScene` waits 0.5 s after `fadeOut` and then unloads the menu as soon as `hub` has loaded. It never reads the fade alpha, so the menu can disappear before the screen is black | `MainMenu.cs:64-80`; menu `Fade` starts active |
| F09-16 | P2 | SUSPECT | `Ending` ships its own `AudioManager`. After a normal run the persistent manager already exists, so the scene copy destroys itself. `EndingFade.Awake` finds `"AudioManager"` by name. If that `Awake` runs before the duplicate is destroyed, `manager` can point at the object that is about to die, and the later `Play("Theme")` throws | `EndingFade.cs:38, 74`; `AudioManager.cs:24-34`; `Ending.unity` object `AudioManager`; no custom script execution order |
| F09-17 | P3 | CODE | `FadeController` is attached in `hub` and `End_Scene_Alpha` with both fields empty. `PlayFadeOut` and `PlayFadeOutFadeIn` do nothing. The static `FadeOut` action is never invoked | `FadeController.cs:8-32`; GUID search 2026-12-23 |
| F09-18 | P3 | CODE | `TryingToLeaveEndingRoom` builds `UniversalControls` in `Awake` and never disables it. `DiamondCntrl` and `AltarCntrl` disable theirs in `OnDisable` | `TryingToLeaveEndingRoom.cs:17-22`; `DiamondCntrl.cs:25-28`; `AltarCntrl.cs:30-33` |
| F09-19 | P3 | CODE | **Leave** on `LeftEndScreen` has a second persistent call with a null target and an empty method name | `hub` Button `Leave` `onClick`; `DiamondCntrl.cs:29` |
| F09-20 | P2 | CODE | `EndScreen.RestartGame` uses `FindObjectOfType<AudioManager>()` with no null check. A game-over or ending scene opened without the persistent manager throws on Restart | `EndScreen.cs:12-17`; `End_Scene_Alpha` has no `AudioManager` |

## Tasks

### T-110 — Make scene transitions safe
- **Priority:** P1 · **Phase:** 1 · **Findings:** F09-01, F09-02, F09-03, F09-15, F09-20
- **Problem:** Leaving or restarting a run can unload the wrong thing at the wrong time and carries state into the next run.
- **Files:** `EscCntrl.cs`, `endScreenControl.cs`, `EndScreen.cs`, `MainMenu.cs`. Read `SanityManager.cs:200-242` but leave it to T-103.
- **Done when:** Main menu from the pause menu always fades fully and ends with only the menu scene loaded; Start from the menu waits until the fade is done or documents why 0.5 s is enough; restart from pause, game over, and the ending screen gives a run whose clock, sanity, inventory, and ending state match a fresh start from the menu; `endScreenControl` is ready before any other script's `Start`; Restart does not throw if the audio manager is missing.
- **Verify:** Confirm F09-01 first and record what is seen. Then: play 60 seconds, take an item, restart, and compare clock, sanity, and containers with a fresh launch. Repeat through the main menu, through game-over Restart, and through ending Restart. Check the Hierarchy for duplicate persistent objects.
- **Notes:** Resetting `Item` assets is T-309; if restart cannot be made clean without it, finish the rest, list what still leaks, and set `VERIFY`. The three scene-loading styles (F09-06) are left for a later task. T-209: `volumeHolder` is no longer persistent; include `EndScreen.RestartGame`.

### T-145 — Lock pause after the player enters the ending room
- **Priority:** P1 · **Phase:** 1 · **Findings:** F09-11
- **Problem:** The shipped basement door never calls `EndingComplete(true)`, so pause Restart and Main Menu still work in `EndingRoom`.
- **Files:** `DoorTeleport.cs`. Read `EscCntrl.cs` and `rightendingdoor.cs`; do not re-enable `rightendingdoor` unless the owner asks.
- **Done when:** After a successful crucifix-door entry, pause Restart and Main Menu hide the menu and play `CantScapeMessage`; before that entry they still work.
- **Verify:** Needs T-119 so the door can open. Enter `EndingRoom`, open pause, press Restart and Main Menu, and confirm the refuse line. Before entering, confirm both buttons still work.
- **Notes:** Needs T-119 (`DoorTeleport.cs`). Do not change the crucifix requirement or the destination. The return door still only plays messages.

### T-146 — Set `leftSide` only when the diamond is taken
- **Priority:** P1 · **Phase:** 1 · **Findings:** F09-10
- **Problem:** Activating the Library diamond is enough to force the altar onto the diamond branch, so ending 2 disappears even if the player never picked the diamond up.
- **Files:** `DiamondCntrl.cs`
- **Done when:** `leftSide` stays false until the player takes the diamond with `E`; after Stay or Leave it stays true; ending 2 is still reachable after skull stage 3 if the diamond was not taken.
- **Verify:** Solve the statues (or activate `Diamond` in the Inspector), do not take it, enter the ending room, use the altar, and confirm the no-diamond canvas. Then take the diamond, Stay, use the altar, and confirm the diamond canvas.
- **Notes:** Do not change ending numbers, distances, or the Stay/Leave buttons. Skull activation stays T-216. Floor 3 entry stays T-119.

### T-147 — Make the no-diamond candle sequence turn the candles off
- **Priority:** P2 · **Phase:** 1 · **Findings:** F09-12
- **Problem:** The no-diamond ending canvas never calls `turnOffCandles`, so the eight assigned candles stay as they were.
- **Files:** `RighEndingNoDiamondSequence.cs`
- **Done when:** While `NoDimondEnding` is active, the eight candles turn off one by one on the existing 10-second timer, in the order the current `turnOffCandles` branches already describe.
- **Verify:** Reach ending 2's altar canvas and watch the candles. Confirm a restart still shows them in their starting state.
- **Notes:** Do not change the 10-second interval or which objects are assigned. Confirm in Play Mode that those eight objects are the ending-room candles.

### T-148 — Zoom the ending 2 images that actually fade in
- **Priority:** P2 · **Phase:** 1 · **Findings:** F09-13
- **Problem:** Ending 2 scales `HouseFarWithMask` from the wrong transform and then zooms `HouseFar` instead of the mask background.
- **Files:** `EndingFade.cs`
- **Done when:** Ending 2 zooms `HouseFarWithMask` from its own scale and zooms `MasksBackground` (or `BigMask` if that is the image that fades). Endings 1 and 3 keep their current zooms.
- **Verify:** Reach ending 2 and watch the cinematic. Repeat ending 1 and ending 3 and confirm those sequences still play.
- **Notes:** Do not change wait times, titles, or message order. `BigMask` can stay unused if the fade target is `MasksBackground`.

### T-149 — Confirm pause, endings, game over, and restart in Play Mode
- **Priority:** P2 · **Phase:** 1 · **Findings:** F09-01, F09-10, F09-11, F09-14, F09-16
- **Problem:** The audit read code and scene files only. Several player-facing steps still need a running game.
- **Files:** Read-only. Record results in this file.
- **Done when:** The work log says, for each step below, what happened.
- **Verify:** From the menu, Start, open pause, wait, walk, close pause, and note whether the clock moved (F09-14). Pause to Main Menu and watch the fade (F09-01). Die once and confirm the game-over line (T-103 / T-124). Restart from game over and compare with a fresh Start (F09-02). If T-119 is done, enter `EndingRoom` and try pause Restart (F09-11). Reach ending 2 and watch the Console on `Ending` load (F09-16). After skull stage 3, check `leftSide` before taking the diamond (F09-10).
- **Notes:** Does not change code. T-110, T-145, T-146, and T-117 still own the fixes.

### T-209 — Audit F09
- **Priority:** P1 · **Phase:** 2
- **Files:** Read-only for project files. Edits this file.
- **Done when:** The eight unread scripts are described; for each of the three endings this file lists the exact conditions that lead to it and the sequence of events in `hub`; the pause menu's effect on game time is stated (see F11); new tasks are on the board; `Audit: DONE` is set.

## Work log

### 2026-12-23 09:23 · T-209 · grok-f9a2 · DONE
- **Changed:** F09 now describes every in-scope script, the persistent objects, menu and pause flow, game over, the coin slideshow, the live ending-room door, the diamond / `leftSide` branch, the three ending conditions, the `Ending` cinematic, and restart leftovers. Pause does not freeze time (F09-14, same as F01-07 / T-117). Existing findings F09-01 to F09-09 were re-read: F09-01 is now `CODE`; F09-02 no longer lists `volumeHolder`. New findings F09-10 to F09-20. New tasks T-145 to T-149. T-110 notes and files updated.
- **Files:** `docs/plan/features/F09-scene-flow-endings.md`, `docs/plan/BOARD.md`
- **Verified:** Read all 13 scripts in the scope table and the callers listed under Scope, top to bottom. GUID-searched every `.unity`, `.prefab`, `.asset`, `.controller`, `.anim`, and `.playable`. Parsed the four shipped scenes and `StartScene` for Inspector wiring, button `onClick` lists, and active flags. **Not verified:** Play Mode, so F09-16 stays `SUSPECT`. Unity CLI is not installed on this machine.
- **Follow-ups:** T-145 (pause lock in the ending room), T-146 (`leftSide` only when the diamond is taken), T-147 (no-diamond candles), T-148 (ending 2 zooms), T-149 (Play Mode confirmation). T-110 notes updated. T-117 still owns the pause freeze. T-119 still owns the crucifix door. T-211 should confirm the one-second `CoinEndScene` window on `TableManager`.

### 2026-12-23 11:15 · T-110 · grok-a4n8 · VERIFY
- **Changed:** Pause → Main Menu now waits until the menu has loaded **and** the hub fade alpha is at least 0.999, then unloads `hub` and drops the persistent `endScreenControl`. Menu Start does the same wait; the old 0.5 s delay is gone because `FadeOut.anim` is 0.67 s and `Canvas.controller` plays it at speed 0.5 (about 1.33 s). `endScreenControl` sets the singleton in `Awake`, returns before `DontDestroyOnLoad` on a duplicate, and clears `instance` in `OnDestroy`. Restart from pause, game over, and the ending screen, and Return to Menu, call `ReleasePersistent()` so the next `hub` creates a fresh controller. `EndScreen.RestartGame` skips `StopAll` when no `AudioManager` is present.
- **Files:** `EscCntrl.cs`, `endScreenControl.cs`, `EndScreen.cs`, `MainMenu.cs`, `docs/plan/features/F09-scene-flow-endings.md`, `docs/plan/BOARD.md`
- **Verified:** `unity recompile` exit 0. Play Mode, CLI:
  - F09-01 before the fix: pause `MainMenu()` started the additive menu load; at the next samples `hub` was already gone and the menu fade was at 0.924 and falling. Hub fade never reached black.
  - After the fix: menu loaded while `hub` stayed; hub fade rose 0.000 → 0.098 → 0.323 → 0.599 → 0.853 → 0.990; then only the menu remained, one `AudioManager`, zero `endScreenControl`.
  - `MainMenu.PlayGame()`: both scenes stayed loaded while menu fade rose 0.000 → 0.389 → 0.670 → 0.899; then only `hub`. Clock started near 0, sanity 100, one of each persistent object.
  - Fresh `hub`: clock ~6–9 after a few seconds, sanity 100, 14 `ContainerItems`, list length 41, `VirtualContainer` held `BrokenLadder_B`. Played 60 s: clock 20.69 → 84.82, sanity stayed 100.
  - Pause Restart after writing endingCondition 2 / Finaltime 99 / message `leak-check` and sanity 42: clock 6.67, sanity 100, ending state cleared, 14 containers / 41 slots, one of each persistent object.
  - Took `Photo 2` by `VirtualContainer.ReceiveItem` (not a player click). Restart put `Photo 2` back in a chest and `VirtualContainer` back to `BrokenLadder_B` only.
  - Sanity set to 0 loaded `End_Scene_Alpha` with message `You went insane.` Destroyed every `AudioManager`, called `EndScreen.RestartGame`: no throw, `hub` reloaded, clock 6.07, sanity 100, a new `AudioManager` from `hub`.
  - `TriggerEnding(1)` loaded `Ending` with condition 1 and time 8.58 still on the surviving controller. Ending Restart reloaded `hub`: clock 8.19, sanity 100, endingCondition 0, one of each persistent object.
  - **Not verified:** taking an item with `E` / a slot click; a full walkthrough to the altar; Item asset values after leaving Play Mode (T-309). CLI `E` near a chest opened the journal path and logged `JournalToggle` `MissingReferenceException` (outside this task). Scene unloads also logged existing `UniversalControls` finalize asserts.
- **To verify:** From the menu, Start, play, take an item with `E`, pause Restart, and confirm the item is back in its chest and not in the inventory. Repeat Main Menu → Start, game-over Restart, and ending Restart. After leaving Play Mode, check whether any `Item` asset stayed dirty (T-309).
- **Follow-ups:** T-309 still owns Item asset reset. T-149 still owns the remaining Play Mode pass. The `JournalToggle` exception from `E` was not filed as a new task here.
