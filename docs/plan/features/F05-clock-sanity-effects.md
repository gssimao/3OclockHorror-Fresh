# F05 — Clock, sanity, and status effects

**Audit:** PARTIAL (2026-12-22). Read in full: `clockCntrl`, `SanityManager`. Not yet read: everything else in scope.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/InGame Actions/` | `clockCntrl.cs`, `ClockTick.cs` †, `sanityChanger.cs` †, `StatusController.cs` |
| `Alpha Test/Scripts/` | `SanityManager.cs`, `AnxEffect.cs`, `eyeCanvCntrl.cs` |
| `Assets/` (loose) | `AbandonmentEffect.cs`, `profaneEffect.cs`, `timePassAnimator.cs`, `timePausedShow.cs`, `smallEye.cs` |

† appears unused (BASELINE section 7).

## How it works today

- **Clock.** `clockCntrl` is on the player object. `Clock` counts seconds and advances only while the player's room is not
  named `"Outside"`. The night lasts 2,400 seconds: 5 PM to 3 AM at 240 seconds per game hour. The clock switches the enemies
  on by time (`WatcherTime` 240 s, `CreepTime` 480 s, `TrapTime` 1,680 s), rotates the watch hands, and at each hour plays a
  chime and a narrative message. After 3 AM it removes 20 sanity every 10 seconds. `Realtime` counts all elapsed play time and becomes the "final time" on the ending screen.
- **Sanity.** `SanityManager` is on the player object. `ChangeSanity` adjusts `sanityValue` and scales the player's light
  mask by the same amount divided by 100. Three bands trigger narrative messages. At zero it plays a death video, loads the
  game-over scene additively, and unloads the current scene.
- **Effects.** `AbandonmentEffect`, `profaneEffect`, and `AnxEffect` are set off by the drawing puzzle (F08) and change
  enemy behaviour or the clock. Not yet read.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F05-01 | P0 | CODE | The game-over sequence breaks on its first frame. `SanityManager.Awake` looks up the `AudioManager` only `if (manager != null)`, which is never true, so `manager` stays null. `GameOver()` then calls `manager.Play("Theme")` inside the scene-loading loop and throws. The coroutine dies: `hub` is never unloaded, the end message is never set, the cursor is never shown. The game-over scene ends up drawn over a `hub` that is still running. (Corrected by T-103: `escntrl` is not unassigned; `hub.unity` wires it to the `EndScreenController` object. The real second fault was ordering: the message was set after the load and the unload request, too late for `endScreenDisplay.Start`.) Fixed by T-103, pending Play Mode check | `SanityManager.cs:26, 32, 40-41, 200-222` (throws at `:213`, then `:220`) |
| F05-02 | P1 | CODE | Sanity messages fire every frame while sanity is inside a band, because `TriggerMessage()` ignores play-once (F04-01). Worse, the mid and mid-low guards read `.gameObject` on a component that destroys itself after its first message, which throws on every frame that sanity stays between 60 and 70 or between 30 and 50 | `SanityManager.cs:48-59`; both messages have `destroyMessage` set (`_sendmessage_report.md`) |
| F05-03 | P1 | CODE | Hour events are detected by checking whether `Clock` is inside a window one or two seconds wide. A Blind Creep hit adds 120 seconds at once and can jump a window, silently skipping the chime, the hour message, and the midnight event that breaks the pocket watch. Fixed by T-105, pending Play Mode check | `clockCntrl.cs:174-197`; `NPC.cs:196`; `WatchCtrl.cs:31` |
| F05-04 | P1 | CODE | `activateProfane()` sets the three enemy start times to `Time.realtimeSinceStartup`, the seconds since the application launched, and they are then compared with the game clock. Enemies switch on at a moment that depends on how long the game has been open. The profane branch also advances the clock while time is supposed to be stopped. Fixed by T-105, pending Play Mode check | `clockCntrl.cs:105-112, 234-240` |
| F05-05 | P2 | CODE | Confirmed by T-105: Inspector wiring is correct (`Message1am` → object `1 am`, `Message1amNoClock` → `1 am No pocketWatch`; same for 2 AM). The code played the NoClock messages when the watch was solved. Fixed by T-105, pending Play Mode check | `hub.unity` `clockCntrl` fields; objects `1 am`, `1 am No pocketWatch`, `2 am`, `2 am No pocketWatch`; `clockCntrl.cs:211-223` |
| F05-06 | P2 | CODE | `ResumeTime()` sets `stopTime = true`, the opposite of its name. Nothing calls it (the scene button with that name targets `DiamondCntrl.ResumeTime`), so it is both wrong and unused. Corrected by T-105 to set `stopTime = false` | `clockCntrl.cs:249-252` |
| F05-07 | P2 | CODE | Per-frame waste in `clockCntrl.Update`: two `GetComponent<RectTransform>()` calls, three `SetActive` calls on the enemies whether or not anything changed, and eleven copies of the same hour block | `clockCntrl.cs:103-104, 114-143, 146-258` |
| F05-08 | P2 | CODE | About 90 lines of `SanityManager` are unreachable: the effect queue (`playEffect`, `turnOffEffect`, `arrangeEffectCue`, `removeEffectCue`) is only called from commented-out code | `SanityManager.cs:70-91, 108-193` |
| F05-09 | P3 | CODE | `SanityManager.Awake` writes `_Flick` to a shared material asset, which edits the asset file when played in the editor | `SanityManager.cs:42` |
| F05-10 | P3 | CODE | Sanity has gaps where no message can fire (50 to 60, 20 to 30) and excludes the exact boundary values; `sanityValue` is never clamped | `SanityManager.cs:48-59, 95-97` |
| F05-11 | P2 | CODE | Running out of time is reported as "You went insane." After 3 AM the clock drains sanity, and `SanityManager.GameOver` is the only game-over path, but the line that set "You ran out of time." is commented out in `clockCntrl`. `endScreenDisplay` checks for exactly that text to show its "3 AM" element, so that branch never shows | `clockCntrl.cs:92-111`; `SanityManager.cs` `GameOver`; `endScreenDisplay.cs:45-49` |

## Tasks

### T-103 — Repair the game-over sequence
- **Priority:** P0 · **Phase:** 1 · **Findings:** F05-01
- **Problem:** Dying leaves the mansion scene loaded and running under the game-over screen.
- **Files:** `SanityManager.cs`.
- **Done when:** Reaching zero sanity plays the death video, loads the game-over scene, unloads `hub`, shows the cursor, and
  passes the end message, with no exception. Exactly one scene is loaded afterwards.
- **Verify:** In `hub`, set `sanityValue` to 1 in the Inspector and get hit. Check the Hierarchy for loaded scenes and the log for errors. Then press Restart and Main Menu on the game-over screen.
- **Notes:** Fixing the null check exposes code that has never run. `escntrl` (`:26`) is never assigned, and line `:220`
  runs after the scene that owns this coroutine has been asked to unload, so it may never execute at all. The game-over
  scene reads the message in `endScreenDisplay.Start` (F09), which can run before `:220` does: set the message before
  loading the scene. Read `endScreenDisplay.cs` and `endScreenControl.cs` before choosing the fix.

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
