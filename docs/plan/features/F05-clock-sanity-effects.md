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
| F05-01 | P0 | CODE | The game-over sequence breaks on its first frame. `SanityManager.Awake` looks up the `AudioManager` only `if (manager != null)`, which is never true, so `manager` stays null. `GameOver()` then calls `manager.Play("Theme")` inside the scene-loading loop and throws. The coroutine dies: `hub` is never unloaded, the end message is never set, the cursor is never shown. The game-over scene ends up drawn over a `hub` that is still running. A second fault waits behind the first: `escntrl` is declared but never assigned anywhere, so the line that sets the end message would throw too | `SanityManager.cs:26, 32, 40-41, 200-222` (throws at `:213`, then `:220`) |
| F05-02 | P1 | CODE | Sanity messages fire every frame while sanity is inside a band, because `TriggerMessage()` ignores play-once (F04-01). Worse, the mid and mid-low guards read `.gameObject` on a component that destroys itself after its first message, which throws on every frame that sanity stays between 60 and 70 or between 30 and 50 | `SanityManager.cs:48-59`; both messages have `destroyMessage` set (`_sendmessage_report.md`) |
| F05-03 | P1 | CODE | Hour events are detected by checking whether `Clock` is inside a window one or two seconds wide. A Blind Creep hit adds 120 seconds at once and can jump a window, silently skipping the chime, the hour message, and the midnight event that breaks the pocket watch | `clockCntrl.cs:146-258, 266-271`; `NPC.cs:196`; `WatchCtrl.cs:31` |
| F05-04 | P1 | CODE | `activateProfane()` sets the three enemy start times to `Time.realtimeSinceStartup`, the seconds since the application launched, and they are then compared with the game clock. Enemies switch on at a moment that depends on how long the game has been open. The profane branch also advances the clock while time is supposed to be stopped | `clockCntrl.cs:82-90, 273-279` |
| F05-05 | P2 | SUSPECT | The 1 AM and 2 AM messages look inverted: when the pocket-watch puzzle is solved the code plays the "no pocket watch" variant. It depends on which message object is assigned to which field in the Inspector | `clockCntrl.cs:225-232, 240-247`; `WatchCtrl.cs:54-57` |
| F05-06 | P2 | CODE | `ResumeTime()` sets `stopTime = true`, the opposite of its name. Nothing calls it (the scene button with that name targets `DiamondCntrl.ResumeTime`), so it is both wrong and unused | `clockCntrl.cs:288-291` |
| F05-07 | P2 | CODE | Per-frame waste in `clockCntrl.Update`: two `GetComponent<RectTransform>()` calls, three `SetActive` calls on the enemies whether or not anything changed, and eleven copies of the same hour block | `clockCntrl.cs:103-104, 114-143, 146-258` |
| F05-08 | P2 | CODE | About 90 lines of `SanityManager` are unreachable: the effect queue (`playEffect`, `turnOffEffect`, `arrangeEffectCue`, `removeEffectCue`) is only called from commented-out code | `SanityManager.cs:70-91, 108-193` |
| F05-09 | P3 | CODE | `SanityManager.Awake` writes `_Flick` to a shared material asset, which edits the asset file when played in the editor | `SanityManager.cs:42` |
| F05-10 | P3 | CODE | Sanity has gaps where no message can fire (50 to 60, 20 to 30) and excludes the exact boundary values; `sanityValue` is never clamped | `SanityManager.cs:48-59, 95-97` |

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
- **Files:** `clockCntrl.cs`; read `WatchCtrl.cs` and `profaneEffect.cs` but do not edit them unless added to this list.
- **Done when:** Every hour event fires exactly once no matter how the clock reaches it, including after a 120-second jump;
  `activateProfane()` starts enemies relative to the game clock; `ResumeTime()` is removed or corrected; F05-05 is confirmed or dismissed by checking the Inspector wiring.
- **Verify:** Set `Clock` to 230 and call `adjustTime(120)` (or get hit by the Blind Creep); the 6 PM chime and message must still play. Repeat across midnight with the pocket watch.
- **Notes:** Keep the 240-second hour and the chime timings. The eleven hour blocks can become a table here, since the fix needs one code path anyway.

### T-205 — Audit F05
- **Priority:** P1 · **Phase:** 2
- **Files:** Read-only for project files. Edits this file.
- **Done when:** The ten unread scripts are described, including exactly what each status effect changes and what triggers it;
  every place that changes sanity or the clock is listed with its amount; new tasks are on the board; `Audit: DONE` is set.

## Work log

_No entries yet._
