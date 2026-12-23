# F05 — Clock, sanity, and status effects

**Audit:** DONE (2026-12-23, T-205, grok-a74f). Every script in the scope table was read. `hub.unity` and
`StartScene.unity` were read for component wiring. Prefab instances of `Clock Base.prefab` and `Candle.prefab`
were counted separately, because a GUID search of unpacked scene objects misses them. Play Mode was not run.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/InGame Actions/` | `clockCntrl.cs`, `ClockTick.cs` †, `sanityChanger.cs` †, `StatusController.cs` |
| `Alpha Test/Scripts/` | `SanityManager.cs`, `AnxEffect.cs`, `eyeCanvCntrl.cs` |
| `Assets/` (loose) | `AbandonmentEffect.cs`, `profaneEffect.cs`, `timePassAnimator.cs`, `timePausedShow.cs`, `smallEye.cs` |

† unused in the shipped scene flow (GUID search on 2026-12-23). `sanityChanger` is attached nowhere.
`ClockTick` appears only in unused `Test Scenes/Old File Scenes/Depreciated/Noah/hub 1.unity`, and its play/stop
sound calls are commented out.

Callers that live in other features, read for this audit and not owned here: `drawingPuzzle.cs` (starts the three
drawing effects), `WatcherAI.cs` and `NPC.cs` (drain sanity), `AltarCntrl.cs` and `DiamondCntrl.cs` (stop the clock
at an ending), `WatchCtrl.cs` (reads `Clock`), `DisableTutorialMessages.cs` (gates hour messages),
`BCKnockoutPlayer.cs` (starts the time-pass animation), `LightMatch.cs` (the mask `ChangeSanity` scales),
`OpenNotesGA.cs` (`Time.timeScale`), `endScreenDisplay.cs` (reads the game-over line).

## How it works today

### Clock

`clockCntrl` sits on `Player2` with `SanityManager`, `PlayerMovement`, `LightMatch`, and `FloorAudioController`.
`hub` starts `Clock` and `Realtime` at 0, `WatcherTime` 240, `CreepTime` 480, `TrapTime` 1680. `player` and
`sanity` point at the same `Player2`. Hands are the `Minutes hand` and `Hour hand` objects on the
`Clock Base.prefab` instance under the inventory Clock. Enemy objects are `Watcher`, `TheBlindCreep`, and
`TrapControl`. `BrockenWatchSolved` is the `WatchCtrl` on that same Clock object. Hour messages are wired:
`5 pm`, `6 pm`, `7 pm`, `8 pm`, `10pm`, `midnight`, `1 am`, `2 am`, `3 am`, `1 am No pocketWatch`,
`2 am No pocketWatch`. 9 PM and 11 PM chime with no message.

`Start` hides the Watcher and the Blind Creep, finds `AudioManager`, caches `WatcherAI`, and builds an eleven-row
hour table (`clockCntrl.cs:76-98`). `TrapControl` is left as the scene saved it; `TrapController.Awake` then
finds every `Beartrap` and disables `TrapControl`.

Each `Update` (`:101-172`):

- `Realtime` advances while `stopTime` is false, including outdoors.
- The indoor block runs only when `player.myRoom` is set and `getName()` is not `"Outside"`. `Player2.myRoom`
  starts as `F1HubRoom`.
- Indoors, while `stopTime` is false, `Clock` advances at `Time.deltaTime`, or at half that after the profane
  effect.
- At `Clock >= 2400` (3 AM) the hands stop and sanity drops by 20 every 10 seconds. That drain is **not** gated
  on `stopTime`. Before 3 AM the hour hand rotates `-0.25 * dt / 2` and the minute hand `-3 * dt / 2`.
- Watcher, Creep, and traps are `SetActive` from the three thresholds every indoor frame. The Watcher also stays
  on while `watcherAI.WatcherHallway` is true, even before 240 s.
- `TryPlayDueHours` plays the next due hour once `Clock` has reached its `at` value. Only one chime starts at a
  time: `hourIsPlaying` stays true until `Clock > clipLength - 2`, and `clipLength` is `clipOffset + Clock` at
  the moment the chime starts. A 120-second jump therefore still plays skipped hours, one after another, on
  later frames. Hour messages: 5–8 PM and 10 PM play only when `stopTutorialNotes` is false; midnight and 3 AM
  always play; 1 AM and 2 AM play `Message1am` / `Message2am` when `BrockenWatchSolved.solved`, otherwise the
  No pocketWatch objects.

The night is 2,400 seconds: 5 PM to 3 AM at 240 seconds per game hour. `Gettime()` returns `Realtime`, which
`endScreenControl` stores as the ending time. `adjustTime` adds to `Clock` and rotates the hands by the same
ratio (`:227-232`). `activateProfane` sets `profane` and writes the three enemy start times to the current
`Clock` (`:234-240`). `StopTime` writes `stopTime`. `ResumeTime` clears it (`:249-252`). `StopTutorialNotes`
writes `stopTutorialNotes`. The hub options toggle calls `DisableTutorialMessages.SetTutorilText`, which passes
the toggle into `StopTutorialNotes`.

While the player is Outside, the indoor block does not run, so enemies keep whatever active state they last had.

`StartScene` also has `clockCntrl` on `Player2`, with `sanity`, enemies, messages, and `escntrl` unassigned.
`Start` would throw on `watcher.SetActive(false)`. That scene is disabled in the build (Q-03).

### Sanity

`SanityManager` is on `Player2`. `hub` starts `sanityValue` at 100. Messages: `Mid sanity`, `Mid low sanity`,
`Low sanity`. `Screen Veins` starts inactive. `deathVP` is the `VideoPlayer` on inactive `DeathScreen`, clip
`DeathV4.mp4`, `PlayOnAwake` 1. `GameOverScene` is `End_Scene_Alpha`. `sound` is `Player2`'s
`FloorAudioController`. The serialized `lightMatch` field is empty; `Awake` fills it with
`GetComponent<LightMatch>()`. `Awake` also writes `_Flick` 0 onto shared material `sanityLost.mat`
(`SanityManager.cs:40-44`).

`ChangeSanity` adds the delta, scales the player mask by `changeValue/100` through `LightMatch.ChangeMaskSize`,
and turns `Screen Veins` on when sanity is 20 or below (`:101-112`). It never turns the veins off and never
clamps `sanityValue`. `LightMatch.Start` sets the mask to 0.85. Holding `Light` still shrinks the mask by 0.1
with no sanity change (F02-01).

`Update` plays each of the three band messages once per run (T-104): mid `60 < sanity < 70`, mid-low
`30 < sanity < 50`, low `0 < sanity < 20`. Exact 70, 60, 50, 30, 20, and 0, and the gaps 50–60 and 20–30, play
nothing (F05-10). At `sanityValue <= 0` it starts `GameOver` once (`:67-74`).

`GameOver` (T-103, pending Play Mode): stop the floor track, play the death video, set
`endScreen.endMessage` to `"You went insane."` and show the cursor, load `End_Scene_Alpha` additively, make it
active, unload the current scene (`:206-242`). `PlayDeathAnimation` activates `DeathScreen`, waits until
`deathVP.isPrepared`, then waits while `isPlaying` (`:244-257`). The commented clock path that would have set
`"You ran out of time."` is still unused (F05-11).

The effect queue (`playEffect`, `turnOffEffect`, `arrangeEffectCue`, `removeEffectCue`) is only reached from
commented-out `Update` code (`:80-98, 114-198`).

`StartScene` `SanityManager` has messages, `ScreenVeins`, `deathVP`, `sound`, and `GameOverScene` unassigned.

### Status text, pause label, unused scripts

`StatusController` is on `Task_Inv` in `hub` (and `StartScene`). `Start` finds `SanityManager`. Every frame it
writes one of six journal strings on `Status`, using `>` so the exact values 80, 60, 40, 20, and 0 fall into the
lower band (`StatusController.cs:27-50`). Several strings have typos.

`timePausedShow` is on the inventory `Clock`. Its `obj` is inactive `TimePaused`. It shows that object when
`Time.timeScale == 0` and hides it otherwise (`timePausedShow.cs:11-23`). The only gameplay writer of
`timeScale` is `OpenNotesGA` (F01-07). The pause menu does not set `timeScale`, so this label does not appear
for pause.

`ClockTick` and `sanityChanger` do not run in `hub`.

### Drawing-puzzle effects

`drawingPuzzle` on `DrawingPanel` holds the three effect components. A matching board calls the effect and sets
`passed`, but the flags `anx`, `abn`, and `prof` are never set true (`drawingPuzzle.cs:262-288`), so the same
symbol can fire again on a later check.

**Anxiety** (`AnxEffect` on `AnxEffect`, `hub`): `activateAnxiety` sets `anxActive`, shows `EyeCanv`, and
`FindObjectOfType<LightMatch>().ChangeMaskSize(0.3)` (`AnxEffect.cs:49-54`). While active, staying in the same
room for 30 seconds sets `timeUp`. After that, every 1 second `ChangeSanity(-5)` (`:21-46`). Changing rooms
resets the timers. Nothing turns anxiety off.

**Eye canvas** (`eyeCanvCntrl` on inactive `EyeCanv`): `Start` reads the canvas rect and places `BigEyeParent`.
While anxiety is active and `timeUp` is false, it destroys spawned eyes and stops the big-eye animator. After
`timeUp`, it animates the big eye and, with chance `perChance` (starts at 1, rises by `dt/2` up to 90),
instantiates `SmallEye` (`eyeCanvCntrl.cs:34-58`). `resetCanv` destroys the list entries and never clears the
list. `makeEye` uses `new Quaternion(0, 0, 0, 0)`.

**smallEye** (template `SmallEye` under the eye canvas): `Start` picks a fade time of 2 to 6 seconds.
`Update` lowers alpha with `new Color(255, 255, 255, a)`. Unity clamps those colour channels to 1, so the
sprite fades as white.

**Abandonment** (`AbandonmentEffect` on `Abandonment`): `drawingPuzzle` sets `Activate = true`. Each frame
while active, if the Watcher object is active it sets `watcher.abandonment`; if the Creep is active it sets
`BCIdleState.abandonment` on `IdleState.asset`; if `TrapControl` is active it calls `TurnOffBeartraps`
(`AbandonmentEffect.cs:42-57`). It then counts `CandleScript` with `lightOn` under
`player.myRoom.getRoomObject()`. Zero lit candles drains `ChangeSanity(-5 * dt / 2)` (2.5 per second) and
plays `"Evil_Laugh"` (`:59-76`). The 57 live candles are `LightCandleGA` on `Candle.prefab` (F02-17). The one
unpacked `CandleScript` is `UnlockablePath/Floor1Hubroom/Candle/Flame`, and `CandleScript.Awake` turns it off
unless `LeaveOn`. `hub` `beartraps` has 17 slots, 6 of them `{fileID: 0}`. `TurnOffBeartraps` reads
`beartrap.activeSelf` on every entry and picks `Random.Range(0, total)` where `total` is the count of currently
active traps, not the list length (`:97-117`). While `Activate` is false, every frame it writes
`abandonment = false` on the Watcher and on `IdleState.asset` (`:86-94`).

Watcher abandonment: half of `ChangeRoom` moves `WatcherMask` instead of the Watcher (`WatcherAI.cs:412-428`).
Creep abandonment: idle in the player's room, a move has a 1-in-3 chance to start chase (`idleState.cs:59-70`).

**Profane** (`profaneEffect` on `Profane`): `activateProfane` calls `clock.activateProfane()`, then
`ChangeSanity(20 - sanityValue)`, which sets sanity to 20, then sets `activated` and `active`
(`profaneEffect.cs:25-31`). `Update` also calls it if `active` is set and `activated` is still false. Drawing
the profane symbol again repeats the sanity write.

### Blind Creep hit and the time-pass watch

`NPC.hit` (`NPC.cs:183-217`): show `TimePass`, `timePasser.prepareAnimation()`, stop all audio,
`ChangeSanity(-10)`, `adjustTime(120)`, show `BCKnockout`, teleport Creep and player. `prepareAnimation`
shows `Watch (Not time-linked)`, copies hand rotations, sets `waitingToStart`, then hides `TimePass`
(`timePassAnimator.cs:109-117`). `BCKnockout` starts inactive. `BCKnockoutPlayer.Update` counts 2 seconds,
shows `TimePass` again, and calls `activateAnim` (`BCKnockoutPlayer.cs:16-26`). `activateAnim` tweens the
copy hands toward the live clock hands. After 0.76 s it tweens the copy minute hand onto the live minute
hand; after 2 s it triggers the player `wake` animator and hides `TimePass` (`timePassAnimator.cs:44-58,
81-107`). `PlayWakeAnimation` is never called. `Update` also hides `TimePass` when `Fade`'s animator
`normalizedTime >= 1` (`:62-67`). `Fade` starts inactive.

### Every sanity and clock change

| Source | What changes | Amount | Evidence |
|---|---|---|---|
| `WatcherAI` close contact, not hallway | sanity | `-2 * Time.deltaTime` per frame (~2/s) | `WatcherAI.cs:157` |
| `WatcherAI` hallway jump-scare | sanity | `-18.19` once after the video | `WatcherAI.cs:599` |
| `NPC.hit` | sanity and clock | `-10` sanity, `+120` seconds | `NPC.cs:195-196` |
| `clockCntrl` after 3 AM, indoors | sanity | `-20` every 10 s | `clockCntrl.cs:117-124` |
| `AnxEffect.activateAnxiety` | light mask | `+0.3` once per call | `AnxEffect.cs:53` |
| `AnxEffect` after 30 s in one room | sanity | `-5` every 1 s until the room changes | `AnxEffect.cs:39-42` |
| `AbandonmentEffect` with zero counted candles | sanity | `-5 * dt / 2` (~2.5/s) | `AbandonmentEffect.cs:71` |
| `profaneEffect.activateProfane` | sanity and clock | sanity set to 20; clock half speed; enemies start now | `profaneEffect.cs:27-29`; `clockCntrl.cs:234-240` |
| `AltarCntrl` / `DiamondCntrl` | clock | `StopTime(true)` when the ending UI opens; `StopTime(false)` when the ending is confirmed or the diamond canvas is dismissed | `AltarCntrl.cs:40, 47, 63, 69`; `DiamondCntrl.cs:33, 38, 53` |
| `LightMatch` Light action | light mask only | `-0.1` per press; sanity unchanged | `LightMatch.cs:40-43` |

`WatchCtrl` reads `Clock.Clock >= 1680` to break the pocket watch and `> 1680` with the puzzle solved to mark
it solved (`WatchCtrl.cs:31, 54`). T-105 already moved that off the old two-second window.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F05-01 | P0 | CODE | Game-over used to throw on a null `AudioManager` and leave `hub` loaded. T-103 rewrote `GameOver` to use `AudioManager.instance` / `endScreenControl.instance`, set the message before the load, and unload `hub`. Pending Play Mode | `SanityManager.cs:206-242` |
| F05-02 | P1 | CODE | Sanity messages used to fire every frame and throw after the message object destroyed itself. T-104 made each band play once. Band limits were left as they are. Pending Play Mode | `SanityManager.cs:47-65` |
| F05-03 | P1 | CODE | Hour events used to live in one- or two-second windows, so a Blind Creep `+120` jump could skip them. T-105 replaced that with a due-hour table. Pending Play Mode | `clockCntrl.cs:83-98, 174-197`; `NPC.cs:196` |
| F05-04 | P1 | CODE | `activateProfane()` used to write `Time.realtimeSinceStartup` into the enemy start times, and the profane branch ignored `stopTime`. T-105 starts enemies from the current `Clock` and honours `stopTime` while the clock is still before 3 AM. Pending Play Mode | `clockCntrl.cs:109-115, 234-240` |
| F05-05 | P2 | CODE | T-105 confirmed the 1 AM / 2 AM Inspector wiring and plays the solved lines when the watch is solved. Pending Play Mode | `hub` `clockCntrl` fields; `clockCntrl.cs:211-223` |
| F05-06 | P2 | CODE | `ResumeTime()` now clears `stopTime`. Nothing in code calls `clockCntrl.ResumeTime`; the hub button named `ResumeTime` targets `DiamondCntrl.ResumeTime` | `clockCntrl.cs:249-252`; `hub.unity` button `ResumeTime`; `DiamondCntrl.cs:35-38` |
| F05-07 | P2 | CODE | Remaining per-frame waste in `clockCntrl.Update`: two `GetComponent<RectTransform>()` calls and three enemy `SetActive` calls whether or not anything changed. The eleven pasted hour blocks are gone after T-105 | `clockCntrl.cs:128-129, 139-168` |
| F05-08 | P2 | CODE | About 90 lines of `SanityManager` are unreachable: the effect queue is only called from commented-out code | `SanityManager.cs:80-98, 114-198` |
| F05-09 | P3 | CODE | `SanityManager.Awake` writes `_Flick` to shared material `sanityLost.mat`, which dirties the asset in the editor | `SanityManager.cs:43`; `sanityLost.mat` guid `681daf5b…` |
| F05-10 | P3 | CODE | Sanity has gaps where no message can fire (50 to 60, 20 to 30) and excludes the exact boundary values; `sanityValue` is never clamped | `SanityManager.cs:51-61, 103` |
| F05-11 | P2 | CODE | Running out of time is reported as `"You went insane."` The line that set `"You ran out of time."` is still commented out, and `endScreenDisplay` looks for that exact text to show the 3 AM element | `clockCntrl.cs:131-136`; `SanityManager.cs:223`; `endScreenDisplay.cs:45-49` |
| F05-12 | P0 | CODE | `AbandonmentEffect.beartraps` in `hub` has six null entries. Once abandonment is on and `TrapControl` is active, `TurnOffBeartraps` reads `beartrap.activeSelf` and throws. Fixed by T-130, pending Play Mode check | `hub` `AbandonmentEffect.beartraps`; `AbandonmentEffect.cs:54-56, 104-107` |
| F05-13 | P1 | CODE | Abandonment counts `CandleScript.lightOn`. The 57 live candles are `LightCandleGA`, and the leftover `CandleScript` starts off, so every room counts as unlit. After the drawing, the player loses 2.5 sanity per second and `"Evil_Laugh"` plays until death, including in a fully lit room | `AbandonmentEffect.cs:59-76`; `Candle.prefab` (`LightCandleGA`, 57 instances); leftover `CandleScript` on `Floor1Hubroom/Candle/Flame`; F02-17 |
| F05-14 | P1 | CODE | `TurnOffBeartraps` counts active traps, then indexes the full list with `Random.Range(0, total)`. A pick can land on an already inactive or null slot and still decrement `total`, so more than five traps can stay on. The nulls also make F05-12 fire first. Fixed by T-130, pending Play Mode check | `AbandonmentEffect.cs:97-116` |
| F05-15 | P1 | CODE | `drawingPuzzle` never sets `anx`, `abn`, or `prof` true after a match. Drawing the same curse symbol again calls the effect again: anxiety adds another `+0.3` to the light mask, and profane writes sanity back to 20 | `drawingPuzzle.cs:62-64, 262-288`; `AnxEffect.cs:53`; `profaneEffect.cs:28-29` |
| F05-16 | P1 | CODE | Anxiety never ends. After 30 seconds in one room it removes 5 sanity every second until the player changes rooms. From 100 that is a death in about 20 seconds of standing still | `AnxEffect.cs:21-46` |
| F05-17 | P2 | CODE | `eyeCanvCntrl.resetCanv` destroys spawned eyes and leaves the destroyed references in `eyes`. `perChance` never resets. `makeEye` builds `new Quaternion(0, 0, 0, 0)` | `eyeCanvCntrl.cs:61-76` |
| F05-18 | P2 | CODE | After 3 AM the sanity drain still runs while `stopTime` is true. Ending UI that stops the clock does not stop a player who is already at 3 AM from being drained | `clockCntrl.cs:109-124` |
| F05-19 | P2 | CODE | `Screen Veins` turns on at sanity 20 or below and never turns off, including after profane or any later heal | `SanityManager.cs:106-109` |
| F05-20 | P2 | CODE | Abandonment writes `abandonment` onto `IdleState.asset`, a ScriptableObject. In the editor that dirties the asset, the same class of problem as F05-09 | `AbandonmentEffect.cs:12, 51, 89`; `IdleState.asset` |
| F05-21 | P2 | CODE | While `stopTime` is true, `Clock` does not advance, so `hourIsPlaying` cannot clear (`Clock > clipLength - 2`). Hours that come due during a stop wait until time runs again, which is correct for a freeze, but a jump plus a stop can stall the queue | `clockCntrl.cs:109-115, 179-180` |
| F05-22 | P2 | SUSPECT | `PlayDeathAnimation` waits while `!isPrepared`, then while `isPlaying`. If the clip never prepares, game-over hangs. If prepare finishes before playback starts, `isPlaying` is still false and the video is skipped. Not observed | `SanityManager.cs:244-257`; `hub` `DeathScreen` `PlayOnAwake: 1`, clip `DeathV4.mp4` |
| F05-23 | P2 | SUSPECT | `timePassAnimator.Update` hides `TimePass` whenever `Fade`'s animator reports `normalizedTime >= 1`. `Fade` starts inactive. Whether a Creep hit actually shows the spinning watch needs Play Mode | `timePassAnimator.cs:62-67`; `hub` `TimePass` inactive, `Fade` inactive; `NPC.cs:192-193`; `BCKnockoutPlayer.cs:21-25` |
| F05-24 | P3 | CODE | `StatusController` rewrites the journal status string every frame. Several lines are misspelled (`takng`, `Seeng`, `thbreating`…) | `StatusController.cs:21-50` |
| F05-25 | P3 | CODE | `StartScene` `clockCntrl` and `SanityManager` are missing the references `hub` has. `clockCntrl.Start` would throw. The scene is disabled in the build | `StartScene.unity` `Player2`; Q-03 |
| F05-26 | P3 | CODE | `ClockTick` and `sanityChanger` have no role in the shipped flow. Leave deletion to T-306 after a fresh GUID check | GUID search 2026-12-23; BASELINE section 7 |

## Tasks

### T-103 — Repair the game-over sequence
- **Priority:** P0 · **Phase:** 1 · **Findings:** F05-01
- **Problem:** Dying leaves the mansion scene loaded and running under the game-over screen.
- **Files:** `SanityManager.cs`.
- **Done when:** Reaching zero sanity plays the death video, loads the game-over scene, unloads `hub`, shows the cursor, and
  passes the end message, with no exception. Exactly one scene is loaded afterwards.
- **Verify:** In `hub`, set `sanityValue` to 1 in the Inspector and get hit. Check the Hierarchy for loaded scenes and the log for errors. Then press Restart and Main Menu on the game-over screen.
- **Notes:** T-103 is VERIFY. Play DeathAnimation hang/skip is F05-22, not this task.

### T-104 — Make sanity threshold messages fire once and never throw
- **Priority:** P1 · **Phase:** 1 · **Findings:** F05-02, F05-10
- **Files:** `SanityManager.cs` (only `Update` and the message fields).
- **Done when:** Each of the three sanity messages plays exactly once per run when its band is first entered, and holding sanity inside a band for ten seconds produces no exception.
- **Verify:** Set `sanityValue` to 65, 40, and 15 in turn in the Inspector during play; watch the log.
- **Notes:** Do T-112 first if possible. Do not change the band limits without the owner; note the gaps in the log instead.

### T-105 — Clock correctness
- **Priority:** P1 · **Phase:** 1 · **Findings:** F05-03, F05-04, F05-05, F05-06
- **Files:** `clockCntrl.cs`, `WatchCtrl.cs` (midnight window only; T-115 owns the gear-grant path). Read `profaneEffect.cs` but do not edit it.
- **Done when:** Every hour event fires exactly once no matter how the clock reaches it, including after a 120-second jump;
  `activateProfane()` starts enemies relative to the game clock; `ResumeTime()` is removed or corrected; F05-05 is confirmed or dismissed by checking the Inspector wiring.
- **Verify:** Set `Clock` to 230 and call `adjustTime(120)` (or get hit by the Blind Creep); the 6 PM chime and message must still play. Repeat across midnight with the pocket watch.
- **Notes:** Keep the 240-second hour and the chime timings. The eleven hour blocks can become a table here, since the fix needs one code path anyway.

### T-116 — Report running out of time on the game-over screen
- **Priority:** P2 · **Phase:** 1 · **Findings:** F05-11
- **Problem:** A player who survives to 3 AM and is drained to zero sees "You went insane.", and the game-over screen's 3 AM element never appears.
- **Files:** `SanityManager.cs` (`GameOver` only), `clockCntrl.cs`.
- **Done when:** Dying from the post-3 AM drain shows "You ran out of time." with the 3 AM element; dying any other way still shows "You went insane.".
- **Verify:** In `hub`, set `Clock` to 2395 and `sanityValue` to 20; wait for the drain. Then repeat with an enemy hit before 3 AM.
- **Notes:** Shares `SanityManager.cs` with T-104 and `clockCntrl.cs` with T-105: not at the same time. Restores text that already exists in the code, but confirm with the owner if in doubt.

### T-130 — Make abandonment trap shutdown safe
- **Priority:** P0 · **Phase:** 1 · **Findings:** F05-12, F05-14
- **Problem:** After the player draws abandonment, once traps are on, the effect walks a list with six nulls and throws. The same method can also leave more than five traps active.
- **Files:** `AbandonmentEffect.cs`. Read `hub` `AbandonmentEffect.beartraps`; change the scene only if a code skip of nulls is not enough, and take the scene lock first.
- **Done when:** Drawing abandonment after traps have appeared produces no exception, and at most five traps stay active. Traps already inactive stay inactive.
- **Verify:** In Play Mode, set `clockCntrl.Clock` to 1680, wait until traps appear, draw the abandonment symbol, and watch the Console. Count active `Beartrap` objects.
- **Notes:** Do not change the five-trap cap. F05-13 (candles) is T-131. T-122 does not edit this script.

### T-131 — Make abandonment see the candles that actually light
- **Priority:** P1 · **Phase:** 1 · **Findings:** F05-13
- **Problem:** Abandonment looks for `CandleScript`, so every room counts as dark and sanity drains at 2.5 per second even with prefab candles lit.
- **Files:** `AbandonmentEffect.cs`.
- **Done when:** A room with at least one lit `LightCandleGA` candle stops the abandonment drain and `"Evil_Laugh"`; a room with none still drains as it does today. The leftover `CandleScript` is not required.
- **Verify:** After T-122, light one prefab candle, draw abandonment, stand in that room for ten seconds, and watch `sanityValue`. Repeat in a room with every candle out.
- **Notes:** Needs T-122. Do not change the 2.5/s drain. T-111 owns the same candle query on `WatcherAI`. Not at the same time as T-130 (`AbandonmentEffect.cs`).

### T-132 — Make each drawing-puzzle curse fire once
- **Priority:** P1 · **Phase:** 1 · **Findings:** F05-15
- **Problem:** The drawing puzzle never records that anxiety, abandonment, or profane already fired, so redrawing the symbol repeats the effect.
- **Files:** `drawingPuzzle.cs`. Read `AnxEffect.cs` and `profaneEffect.cs`; add a guard on those scripts only if the puzzle flags are not enough, and list them here first.
- **Done when:** Each curse symbol starts its effect once per run. A second successful draw of the same symbol does not grow the light mask again and does not rewrite sanity to 20.
- **Verify:** Draw anxiety, note the mask scale, draw it again, confirm the scale is unchanged. Draw profane, raise sanity, draw profane again, confirm sanity is not forced back to 20.
- **Notes:** Do not change the first-fire amounts. F08 owns the rest of the drawing puzzle. Anxiety drain rate (F05-16) stays as it is unless the owner asks.

### T-133 — Hide screen veins when sanity rises above 20
- **Priority:** P2 · **Phase:** 1 · **Findings:** F05-19
- **Problem:** Veins appear at 20 sanity and stay on even if sanity later goes back above 20.
- **Files:** `SanityManager.cs` (`ChangeSanity` only).
- **Done when:** Veins show at 20 or below and hide when sanity is above 20. The show threshold stays 20.
- **Verify:** Set sanity to 15, confirm veins; set it to 25, confirm they hide.
- **Notes:** Shares `SanityManager.cs` with T-104, T-116, and T-103. Not at the same time as those.

### T-134 — Stop the post-3 AM drain while time is stopped
- **Priority:** P2 · **Phase:** 1 · **Findings:** F05-18
- **Problem:** After 3 AM, ending UI that calls `StopTime(true)` still lets the clock drain 20 sanity every 10 seconds.
- **Files:** `clockCntrl.cs`.
- **Done when:** With `Clock` already past 2400, `StopTime(true)` stops the drain; `StopTime(false)` resumes it. Hour length and the 20 / 10 s amounts stay the same.
- **Verify:** Set `Clock` to 2400, open the diamond or altar ending so time stops, wait 15 seconds, confirm `sanityValue` does not fall.
- **Notes:** Shares `clockCntrl.cs` with T-105 and T-116. Not at the same time as those.

### T-135 — Confirm the death video and the Creep time-pass watch
- **Priority:** P2 · **Phase:** 1 · **Findings:** F05-22, F05-23
- **Problem:** Game-over waits on the death `VideoPlayer`, and the Creep hit hides and shows `TimePass` through two scripts. Neither path has been watched in Play Mode.
- **Files:** Read-only unless a confirmed hang or skip needs `SanityManager.cs` or `timePassAnimator.cs`; add the file here before editing.
- **Done when:** F05-22 and F05-23 are confirmed or dismissed in the work log. A confirmed hang or a watch that never appears gets a follow-up fix task.
- **Verify:** Die once from `hub` and watch whether `DeathV4` plays through before `End_Scene_Alpha`. Get hit by the Blind Creep and watch whether the copy watch appears, the hands move, and the player wakes.
- **Notes:** Needs T-103 Play Mode first if game-over still fails for the old reason. Do not change video length or the 2-second knockout wait.

### T-205 — Audit F05
- **Priority:** P1 · **Phase:** 2
- **Files:** Read-only for project files. Edits this file.
- **Done when:** The ten unread scripts are described, including exactly what each status effect changes and what triggers it;
  every place that changes sanity or the clock is listed with its amount; new tasks are on the board; `Audit: DONE` is set.

## Work log

### 2026-12-22 18:35 · T-103 · opus-r7m2 · VERIFY
- **Changed:** Reaching zero sanity should now run the whole game-over sequence instead of dying on its first loading frame. In `SanityManager.GameOver`: the audio manager is taken from `AudioManager.instance` when the sequence starts (the old `Awake` lookup sat behind `if (manager != null)`, so it never ran, and `manager.Play("Theme")` threw). The end message and `Cursor.visible = true` are now set after the death video and **before** the game-over scene loads, so `endScreenDisplay.Start` reads the message and nothing depends on code running after `hub` is asked to unload. The game-over scene is made the active scene before `hub` is unloaded. The end-screen controller is taken from `endScreenControl.instance`, falling back to the Inspector field `escntrl`. After a Restart, the new `hub`'s own `EndScreenController` destroys itself, so the Inspector reference would point at a dead copy. `Play("Theme")` is null-guarded. No timing, text, or sound was changed: `Theme` exists in both the hub and main-menu managers, and `Play` ignores repeat calls while the sound is playing.
- **Root cause, confirmed in code:** `SanityManager.cs:40` (`if(manager != null)` guarding the lookup), then a `NullReferenceException` at the `manager.Play` line inside the load loop. Finding F05-01 was wrong on one point, now corrected: `escntrl` is assigned in `hub.unity` (component `1401158365` on the root object `EndScreenController`, which calls `DontDestroyOnLoad`).
- **Files:** `3OclockHorror/Assets/Alpha Test/Scripts/SanityManager.cs`
- **Verified:** Batch-mode compile using README section 6: exit 0, `CompileScripts: 6244 ms`, `Exiting batchmode successfully now!`, `return code 0`, no `error CS`. Read `endScreenDisplay.cs`, `endScreenControl.cs`, `EndScreen.cs`, `AudioManager.cs`, and the `SanityManager` and `EndScreenController` entries in `hub.unity`. **Not verified:** Play Mode. I could not drive the editor.
- **To verify:** (1) Start from `Main_Menu_Alpha_(options)`, start the game. In `hub`, select `Player2`, set `SanityManager.sanityValue` to 1, and get hit by an enemy (or call `ChangeSanity(-5)`). Expect: the death video plays; `End_Scene_Alpha` loads; the Hierarchy shows only `End_Scene_Alpha` plus `DontDestroyOnLoad`; the cursor is visible; the screen reads "You went insane."; the theme plays; the Console has no exception. (2) Press Restart, die again the same way: same result, and the message is still shown. (3) Press Main Menu: the menu loads without errors.
- **Corrected by the Play Mode check below:** the death video did not play in this version, and the game-over screen never shows the "You went insane." text.
- **Follow-ups:** T-116 (time-out deaths show the wrong message, F05-11). The restart state of `endScreenControl` is already T-110's.

### 2026-12-22 18:24 · T-105 · grok-k7p2 · VERIFY
- **Changed:** Hour events now fire from a table keyed by elapsed thresholds, so a 120-second jump still plays each skipped chime and message once, in order, without overlapping the previous chime. Midnight watch-break now runs on the first frame `Clock >= 1680`, including after a jump. `activateProfane()` sets Watcher, Creep, and trap start times to the current game `Clock`, so those enemies turn on immediately. Profane time no longer advances while `stopTime` is true. `ResumeTime()` now clears `stopTime`. F05-05 was confirmed in `hub.unity`: the solved branch now plays `1 am` / `2 am`, and the unsolved branch plays the No pocketWatch objects. Hour length stays 240 seconds; chime clip offsets are unchanged.
- **Files:** `clockCntrl.cs`, `WatchCtrl.cs` (midnight window only).
- **Verified:** Re-read `clockCntrl.cs`, `WatchCtrl.cs`, `profaneEffect.cs`, `NPC.cs:196`, and the four 1 AM / 2 AM message objects in `hub.unity`. Batch-mode compile (README section 6): exit 0, `CompileScripts: 3294.477ms`, `Exiting batchmode successfully now!`, return code 0, no `error CS`. **Not verified:** Play Mode.
- **To verify:** In `hub`, set `clockCntrl.Clock` to 230 and call `adjustTime(120)` (or get hit by the Blind Creep). Expect the 6 PM chime and 6 PM message. Repeat from 1670 across midnight: midnight chime and message play, and the pocket watch breaks. At 1 AM with the watch unsolved, expect the "I wish I had my pocket watch" lines; after solving, expect "It was 1 A.M when I started feeling sick." Trigger the drawing-puzzle profane effect and confirm Watcher, Creep, and traps enable without waiting on `Time.realtimeSinceStartup`. Pause time during profane (`StopTime(true)`) and confirm `Clock` does not advance.
- **Follow-ups:** none. T-115 still owns the WatchCtrl gear-grant path. T-116 still owns the 3 AM game-over text and shares `clockCntrl.cs`.

### 2026-12-22 18:25 · T-104 · grok-a4n8 · VERIFY
- **Changed:** Each sanity threshold message now plays once per run when its band is first entered. `Update` no longer calls `TriggerMessage` every frame, and the mid and mid-low checks use a Unity null test instead of `.gameObject`, so a message that destroyed itself cannot throw on later frames. Band limits are unchanged: mid is still `60 < sanity < 70`, mid-low `30 < sanity < 50`, low `0 < sanity < 20`. Gaps remain at 50–60 and 20–30, and the exact values 70, 60, 50, 30, 20, and 0 still fire nothing (F05-10). Those limits were left for the owner.
- **Files:** `3OclockHorror/Assets/Alpha Test/Scripts/SanityManager.cs` (`Update` and three play-once flags only). `GameOver` from T-103 was left as it was.
- **Verified:** Re-read `SanityManager.cs`, `sendMessage.cs`, and `_sendmessage_report.md` (Mid sanity, Mid low sanity, and Low sanity all have `playOnlyOnce=True` and `destroyMessage=True`). Batch-mode compile (README section 6, log `%TEMP%\3oh-t104-compile.log`): exit 0, `CompileScripts: 4800.779ms`, `Exiting batchmode successfully now!`, return code 0, no `error CS`. **Not verified:** Play Mode.
- **To verify:** Start from the main menu into `hub`. Select `Player2`. Set `SanityManager.sanityValue` to 65 and wait ten seconds: the mid sanity message plays once, and the Console shows no `MissingReferenceException`. Set it to 40 and wait ten seconds: the mid-low message plays once, no exception. Set it to 15 and wait ten seconds: the low message plays once, no exception. Raise sanity back into a band already seen and confirm that message does not play again. Confirm values 55 and 25 still play nothing.
- **Follow-ups:** none. F05-10 band gaps stay as they are until the owner decides.

### 2026-12-23 05:24 · T-205 · grok-a74f · DONE
- **Changed:** F05 now describes every in-scope script, hub wiring, the three drawing-puzzle effects, the Creep time-pass watch, and a table of every sanity and clock change with amounts. Existing findings F05-01 to F05-11 were re-read against current code: T-103, T-104, and T-105 fixes are recorded as pending Play Mode; F05-07 was narrowed to the waste that remains. New findings F05-12 to F05-26. Added T-130 through T-135.
- **Files:** `docs/plan/features/F05-clock-sanity-effects.md`, `docs/plan/BOARD.md`
- **Verified:** Read all 12 scripts in the scope table, plus the callers listed under Scope. GUID-searched every `.unity`, `.prefab`, `.asset`, `.controller`, `.anim`, and `.playable`. Parsed `hub.unity` for each F05 component and counted 57 `Candle.prefab` instances. Counted six nulls in `AbandonmentEffect.beartraps`. Did not run Play Mode. Unity CLI is not installed on this machine. F05-22 and F05-23 stay SUSPECT.
- **Follow-ups:** T-130, T-131, T-132, T-133, T-134, T-135. T-131 needs T-122. T-111 still owns Watcher candle checks. Anxiety drain amounts (F05-16) were documented and not tasked for a number change. F08-01 still describes the old midnight window; T-105 already changed `WatchCtrl.cs`. Unused `ClockTick` and `sanityChanger` stay with T-306.

### 2026-12-23 08:50 · T-130 · grok-k7p2 · VERIFY
- **Changed:** After abandonment is drawn and traps are on, `TurnOffBeartraps` skips null list slots, collects only traps that are currently active, and turns off random members of that active set until five remain. Already inactive traps stay inactive. The five-trap cap is unchanged. `hub` was not edited; the six null slots stay in the Inspector list and are ignored in code.
- **Files:** `3OclockHorror/Assets/AbandonmentEffect.cs`
- **Verified:** Re-read `AbandonmentEffect.cs` and `hub` `AbandonmentEffect.beartraps` (18 entries, six `{fileID: 0}`). `unity recompile` on the running editor: exit 0, no errors. `script recompile_status`: `up_to_date`, `failed: false`. Console error at editor start was the known A* `Insecure connection not allowed` check. **Not verified:** Play Mode. The Unity editor lock was held by T-136 (`opus-r7m2`).
- **To verify:** Take the Unity editor lock. Play `hub`. Set `clockCntrl.Clock` to 1680 and wait until traps appear. Set `AbandonmentEffect.Activate` true (or draw the abandonment symbol). Expect no exception in the Console. Count active objects tagged `Beartrap`: at most five. Confirm traps that were already off stay off.
- **Follow-ups:** none. T-131 still owns the candle query on this same script.

### 2026-12-23 10:00 · T-103 · opus-r7m2 · DONE (Play Mode check)
- **Changed:** A second fault found by the check and fixed: the death video was cut off after about two frames. The `VideoPlayer` reports `isPrepared` one frame before `isPlaying`, so `PlayDeathAnimation` fell through both waits and `hub` was unloaded. It now waits for playback to begin, then for it to end. The clip does not loop (`m_Looping: 0`).
- **Files:** `3OclockHorror/Assets/Alpha Test/Scripts/SanityManager.cs`
- **Verified:** Unity CLI, windowless editor, `unity recompile` exit 0. From the main menu (Start Button, then Enter house) into `hub`; sanity set to 1 and `ChangeSanity(-5)` called with `script eval`, so no enemy was involved. Death video played to 4.20 s of its 4.30 s and `hub` unloaded 4.50 s after the hit (screenshot showed it playing). Then only `End_Scene_Alpha` was loaded and active, the cursor was visible, `endMessage` was "You went insane.", and `Theme` was playing. **Restart** (`Restart Button.onClick`) gave a fresh `hub` with sanity 100; a second death behaved the same. There the Inspector `escntrl` reference was dead, as predicted, and the persistent instance was used. **Main Menu** (`Return to Menu button.onClick`) loaded the menu. No exception from `SanityManager`.
- **Not fully met:** "with no exception". Loading `End_Scene_Alpha` logs one `NullReferenceException` per death (`sendMessage.Awake` → `CallHouseText.SetActivateAndGrabString:103`, the message box not yet awake). That is the game-over scene's `instaPlay` setup, F04-09, owned by T-124, which was waiting on this task.
- **Not verified:** a built player, a windowed editor, audio by ear, a real enemy hit.
- **Note for F05-11 / T-116:** the `happened` text is a child of the `Time's Up` object, which `endScreenDisplay` deactivates for every message except "You ran out of time.", so "You went insane." is passed but never shown.
