# F10 — Audio

**Audit:** DONE (2026-12-23, T-210, grok-d4k7). Every script in the scope table was read. The four shipped
scenes and `StartScene` were read for `AudioManager` lists and component wiring. Clip durations below were
measured with `ffprobe`. Play Mode was not run.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/Audio Manager Scripts/` | `AudioManager.cs` |
| `Alpha Test/Scripts/Game Managers/` | `Sound.cs` |
| `Alpha Test/Scripts/` | `FloorAudioController.cs` |
| `Alpha Test/Scripts/InGame Actions/` | `ST_Cntrl.cs`, `SetVolume.cs` ‡ |
| `Assets/` (loose) | `volumeHolder.cs` |

‡ attached only in `StartScene`, which is disabled in the build.

Callers that live in other features, read for this audit and not owned here: `PlayerMovement.cs` (footsteps,
F02-13 / T-121), `clockCntrl.cs` (hour chimes), `WatcherAI.cs`, `NPC.cs`, `roomCntrl.cs`, `CallHouseText.cs`
(`TypeWriter`), `HuntCheckSolved.cs` (`Hunter` and `StopSoundTrack`), `SanityManager.cs` (`StopSoundTrack`,
game-over `Theme`), `MainMenu.cs`, `EscCntrl.cs`, `EndScreen.cs`, `EndingFade.cs`, `AbandonmentEffect.cs`
(`Evil_Laugh`), and the puzzle scripts that play `Success`, `Lock Turn`, `Gear Turn`, `Book success`, and
`Book fail`.

GUID search on 2026-12-23: `AudioManager` once on the menu (`AudioManager(Main)`), once in `hub`, once in
`Ending`, twice in `StartScene`; none in `End_Scene_Alpha`. `FloorAudioController` and `ST_Cntrl` once each
on `hub` `Player2` and on `StartScene` `Player2`. `volumeHolder` once on menu `Volume holder`. `SetVolume`
once on a `StartScene` `AudioManager`. `Sound` is a serializable class, not a component.

## How it works today

### The manager and `Sound`

`AudioManager.Awake` keeps the first manager (`instance`, `DontDestroyOnLoad`) and destroys later copies
(`AudioManager.cs:24-34`). After that branch it still walks `sounds` and `AddComponent<AudioSource>()` for
every entry, including on the object it just destroyed (`:38-44`). Each source gets the clip, loop, pitch,
and the manager's `mixerGroup`. Per-sound `Sound.mixerGroup` is never read. `isTutorial` is never read.

`Sound` holds `name`, `clip`, `volume` (0–1), `pitch` (Inspector range 1–3), `loop`, unused `mixerGroup`,
and the runtime `source` (`Sound.cs:5-22`). `AudioFadeOut` is unused. If it ran, it would capture the
current volume on every call, subtract `startVolume * (dTime / timeToFade)`, and leave a finished or
stopped sound in `fadingSounds` forever (`:34-64`).

`Play(name, isRandom)` finds the **first** list entry with that name. A missing name logs
`"Sound: " + name` using the manager object's name, not the requested sound (`AudioManager.cs:52-56`).
If the source is already playing, `Play` does nothing. Otherwise it writes volume and pitch, then
`source.Play()`. `isRandom` true uses volume `s.volume ± 0.05` and pitch `0.9–1.1` (`:60-77`).
`Stop` logs the requested name when missing, and stops only if that source is playing (`:82-94`).
`StopAll` calls `Stop` once per list entry, sets `halt` true, and clears `halt` at end of frame
(`:148-167`). `ST_Cntrl` skips its `Update` while `halt` is true.

Dead methods with no caller: `StartFade` (throws on an unknown name), `doFade`, `recreateSounds`
(does not restore pitch), `updateVolume`, `updatePitch` (`:97-146, 169-186`). T-102 removed the last
`updateVolume` caller.

32 scripts call `FindObjectOfType<AudioManager>()` (34 calls: `MainMenu` and `EscCntrl` search twice).
`SanityManager` uses `AudioManager.instance`. `EndingFade` uses `GameObject.Find("AudioManager")`.
`LightMatch`, `FloorChanger`, `ClockTick`, and `EnterTheHouse` look the manager up and never play a sound.
`ClockTick` is unused; its play/stop lines are commented out.

### Which list is live

A normal session starts on the main menu, so the surviving manager is `AudioManager(Main)` with the
**54-sound menu list**. Every menu volume is `1`. `hub`'s 52-sound list has the authored mix (footsteps
0.45, `Game ST` 0.1, chimes 0.2, and so on) and routes sources to `Volume.mixer` group `Master`. The menu
and `Ending` copies leave `mixerGroup` unassigned. `hub` and `Ending` copies destroy themselves when the
menu manager already exists, so the hub mix and the mixer routing are unused in the shipped flow.

`End_Scene_Alpha` has no manager and relies on the persistent one. `StartScene` has two managers (54 and
52 sounds); that scene is disabled (Q-03).

`Door Open` appears twice on every list. `Array.Find` returns the first: clip
`door-open-squeak_Mk0sbs4O.mp3` (2.25 s) at volume 1. The second entry, `door-open-2_f1zclzVd.mp3`
(0.94 s) at volume 0.5 on `hub`, is never played. `Hunter Build up` also appears twice and is never
requested.

`Clock 12` on every shipped list points at GUID `7e2a98e77d052bb46843ed616e504779`. No `.meta` in the
project has that GUID. The file `Clock_12.mp3` exists; its meta GUID is
`c0cf2a5d098b27d468de416b38bb0d0e`. Midnight therefore has a named entry and a missing clip.

### Volume

The only volume slider is on the main menu. It calls `volumeHolder.OnSliderValueChanged`, which returns
immediately outside Play Mode, then writes `AudioListener.volume` and `PlayerPrefs` `MasterVolume`
(`volumeHolder.cs:34-49`). A `RuntimeInitializeOnLoadMethod` applies the saved value before the first
scene (`:14-19`). `Start` finds the slider whose persistent listener targets this component and sets it
without firing the event (`:22-32, 51-64`). There is no volume slider in `hub`. T-102 is waiting on Play
Mode (`VERIFY`).

`SetVolume` writes mixer parameter `MasterVol` and `PlayerPrefs` `MusicVolume` (`SetVolume.cs:13-25`).
The mixer exposes `GameVolume`, not `MasterVol` (`Volume.mixer`). `SetVolume` is only on `StartScene`.

### Floor tracks and hub ticks

`FloorAudioController` and `ST_Cntrl` sit on `hub` `Player2`. `FloorAudioController.Awake` finds the
manager. Every 0.5 s, while `player.myRoom.getName()` is not `"Outside"`, it reads `player.playerFloor`,
and on a floor change stops the previous floor's tracks (`FloorAudioController.cs:32-76, 79-111`).
Floor 1 plays `Drone` and `Game ST`. Floor 2 plays `Heavy Wind` when `player.myRoom` is one of the two
`Floor2A` rooms (`WatcherHallway`, and `RoomBeforeHallway` whose `roomName` is `SEBathroom`); otherwise
it plays `2nd Floor ST` (`:181-216`; `hub` `Floor2A`). Floor 3 plays `3rd Floor ST`. Basement plays
`Basement ST`. An unknown `playerFloor` logs and sets floor 20, which plays nothing (`:136-140, 234-241`).
Live floor changes do not write `playerFloor` (F02-14 / T-120), so after leaving the first floor this
controller keeps treating the player as still on floor 1.

While the room **is** `"Outside"`, the 0.5 s block does not run, so indoor tracks are not stopped.
`ST_Cntrl.Update` plays `Heavy Wind` outdoors and stops it on the way back in (`ST_Cntrl.cs:27-46`).
`Heavy Wind` is 71.6 s and `loop` is 0 on every list; `Play` is called every frame while outdoors, and
`Play` restarts a source only after it has stopped.

In `F1HubRoom`, while `clock.hourIsPlaying` is false, `ST_Cntrl` plays `Clock Tick` (`:35-38`). Leaving
that room, or an hour chime starting, stops it (`:47-55`). Hub `Clock Tick` is 8.07 s with `loop` 0, so
the tick restarts after each clip. `Ending`'s unused copy sets `Clock Tick` to loop. The final `else`
that logs `"AudioManager not found"` runs only for a state the earlier branches already handled
(`:51-58`). `huntTrap`, `myFloor`, `floorAudio`, and `StopALL` on `ST_Cntrl` are assigned in `hub` and
never read. `StartScene` `ST_Cntrl` has `clock` unassigned; `Update` would throw in `F1HubRoom`.

`StopSoundTrack` sets `StopALL` and calls `manager.StopAll()` (`FloorAudioController.cs:143-146`).
Callers: `SanityManager.GameOver`, and `HuntCheckSolved.Activate` when a beartrap puzzle opens.
A solve or a timeout sets `StopALL` false and calls `CheckFloor` (`HuntCheckSolved.cs:107-112, 227-233`).
`ExitPuzzle` closes the canvas and does not restore the soundtrack (`:140-149`). The hub exit button
calls `ExitPuzzle`.

`clockCntrl.Start` builds eleven hour rows: `Clock 5` through `Clock 12`, then `Clock 1`, `Clock 2`,
`Clock 3` (`clockCntrl.cs:83-96`). There is no `Clock 4`. `TryPlayDueHours` plays `hour.sound`
(`:193`). `clipOffset` for midnight is 40 s.

### Other play paths

Footsteps require `!Journal.activeSelf`. `Player2/Journal` stays active, so they never start (F02-13 /
T-121). `NotifCntrl` plays `Writing` once while the journal notification is up. Doors play `Door Open`
or `Locked Door`. Candles play `Candle Light`; the Watcher plays `Candle Blow Out`. The Blind Creep
plays footsteps, `BC Wander`, and `BC Chase` while it shares the player's room. `BCSummoner` and the
Watcher both play `Watcher room`. `AbandonmentEffect` loops `Evil_Laugh` (clip 4.94 s, `loop` 1) while
every candle in the room is out.

`CallHouseText` plays looping `TypeWriter` for each line and stops it when the line ends
(`CallHouseText.cs:79, 139-147`). `TypeWriter` is on the 54-sound lists and missing from `hub`'s list
(F04-02). After a menu start the menu list is live, so typing can play; playing `hub` directly is silent.

`MainMenu.Awake` stops everything and plays looping `Theme`. Start stops `Theme`. Game over plays
`Theme` while `End_Scene_Alpha` loads. `EndingFade.Awake` finds `"AudioManager"` and stops all sound,
then each ending coroutine plays `Theme` (`EndingFade.cs:38-39, 74, 104, 132`). After a menu start the
live object is named `AudioManager(Main)`, so that find cannot return it. It can only return `Ending`'s
own `AudioManager`, which `Awake` destroys when a persistent instance already exists. F09-16 records
the throw as `SUSPECT`; the name mismatch itself follows from the scene YAML.

### Sound names requested against each list

`M54` is the menu, `Ending`, and the first `StartScene` manager (same 54 names). `H52` is `hub`.
`S52` is the second `StartScene` manager. "Live" means a `Play` that is not commented out.

| Name | Requested by | M54 | H52 | S52 |
|---|---|---|---|---|
| Player Footsteps | `PlayerMovement` (blocked by F02-13) | yes | yes | yes |
| Snow Footsteps | `PlayerMovement` (same) | yes | yes | yes |
| Match Strike | never | yes | yes | yes |
| Candle Light | `CandleScript`, `LightCandleGA` | yes | yes | yes |
| Heavy Wind | `ST_Cntrl`, `FloorAudioController` floor 2A | yes | yes | yes |
| Door Open | `roomCntrl`; disabled `rightendingdoor` | yes (×2) | yes (×2) | yes (×2) |
| Candle Blow Out | `WatcherAI` | yes | yes | yes |
| Watcher Scream | `WatcherAI` | yes | yes | yes |
| Theme | `MainMenu`, `SanityManager`, `EndingFade` | yes | yes | yes |
| Clock Tick | `ST_Cntrl` | yes | yes | yes |
| Blind Creep Footsteps | `NPC` | yes | yes | yes |
| BC Wander | `NPC` | yes | yes | yes |
| Watcher Close | `WatcherAI` | yes | yes | yes |
| Watcher Far | `WatcherAI` | yes | yes | yes |
| Drone | `FloorAudioController` | yes | yes | yes |
| Game ST | `FloorAudioController` | yes | yes | yes |
| BC Chase | `NPC` | yes | yes | yes |
| Locked Door | `roomCntrl`; disabled `rightendingdoor` | yes | yes | yes |
| Lock Turn | `LockControl`, pocket-watch gears | yes | yes | yes |
| Writing | `NotifCntrl` | yes | yes | yes |
| Journal | `invInput` | yes | yes | yes |
| Success | hunt solve, padlock, pocket watch | yes | yes | yes |
| Fail | never | yes | yes | yes |
| Test | never (same clip as `Success`) | yes | yes | yes |
| 2nd Floor ST | `FloorAudioController` | yes | yes | yes |
| Gear Turn | `GearRotation` | yes | yes | yes |
| Hunter | `HuntCheckSolved` | yes | yes | **no** |
| Key pickup | `GiveKey` (`StartScene` only) | yes | yes | yes |
| Skull success | commented out in `UpdatePillarStage` | yes | yes | yes |
| Hunter Build up | never | yes (×2) | yes (×2) | yes (×3) |
| BC room | never | yes | yes | yes |
| Watcher room | `WatcherAI`, `BCSummoner` | yes | yes | yes |
| Clock 1 … Clock 3, Clock 5 … Clock 11 | `clockCntrl` | yes | yes | yes |
| Clock 12 | `clockCntrl` | yes, **clip GUID missing** | yes, **clip GUID missing** | yes, **clip GUID missing** |
| Book success | `drawingPuzzle` | yes | yes | yes |
| Book fail | `drawingPuzzle` | yes | yes | yes |
| 3rd Floor ST | `FloorAudioController` | yes | yes | yes |
| Basement ST | `FloorAudioController` | yes | yes | yes |
| Evil_Laugh | `AbandonmentEffect` | yes | yes | yes |
| Skull light | commented out in `UpdatePillarStage` | yes | yes | yes |
| Skull turn | never | yes | yes | **no** |
| TypeWriter | `CallHouseText` | yes | **no** | **no** |
| FinalRoom | never | yes | **no** | **no** |
| Skull rotate | never | **no** | **no** | yes |

Live code requests 43 distinct names. Every live name except `TypeWriter` is on both shipped lists that
a session can keep (`M54` after a menu start, `H52` when `hub` is played directly). `Clock 12` is on
every list and still cannot play until the clip GUID is repaired.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F10-01 | P0 | RUNTIME | Moving the volume slider threw `NullReferenceException` in `AudioManager.updateVolume`. **Root cause (T-102):** both throws were in edit mode. The slider listener is "Editor and Runtime" (`m_CallState: 1`). T-102 made the handler a no-op outside Play Mode and pointed the slider at `AudioListener.volume`. Checked in Play Mode | `volumeHolder.cs:34-42`; menu slider `m_CallState: 1`; T-102 work log |
| F10-02 | P1 | CODE | `updateVolume` still writes one value into every sound's own volume. Nothing calls it since T-102 | `AudioManager.cs:169-177` |
| F10-03 | P1 | CODE | The sound list exists in drifting scene copies. A menu start keeps the 54-sound list with every volume at 1. `hub`'s 52-sound mix (footsteps 0.45, `Game ST` 0.1, chimes 0.2) is discarded. `TypeWriter` and `FinalRoom` exist only on the 54-sound lists | Scene lists read 2026-12-23; `AudioManager.cs:24-34` |
| F10-04 | P2 | CODE | A duplicate manager calls `Destroy(gameObject)` and then still creates an `AudioSource` for every sound on the object being destroyed | `AudioManager.cs:24-44` |
| F10-05 | P2 | CODE | The "sound not found" warning prints the manager object's name instead of the sound that was asked for | `AudioManager.cs:55` |
| F10-06 | P2 | CODE | Every `Play` and `Stop` searches the list linearly by string; `StopAll` does that once per sound. Sound names are string literals spread over the caller scripts | `AudioManager.cs:52, 84, 148-156` |
| F10-07 | P2 | CODE | Dead code: `StartFade`, `doFade`, `recreateSounds`, `updatePitch`, `updateVolume`, and `isTutorial` have no callers. `StartFade` would throw on an unknown name. `Sound.mixerGroup` and `Sound.AudioFadeOut` are unused | `AudioManager.cs:13-14, 97-146, 178-186`; `Sound.cs:19, 34-64` |
| F10-08 | P2 | CODE | T-102 now saves master volume in `PlayerPrefs` `MasterVolume`. `SetVolume` still writes mixer `MasterVol` (not on the mixer) and `MusicVolume`, and is attached only in disabled `StartScene` | `volumeHolder.cs:7-19, 45-49`; `SetVolume.cs:13-25`; `Volume.mixer` `GameVolume` |
| F10-09 | P2 | CODE | 34 `FindObjectOfType<AudioManager>()` calls in 32 scripts, though `AudioManager.instance` already exists. `EndingFade` looks up the object named `"AudioManager"` instead | GUID/code search 2026-12-23; `EndingFade.cs:38` |
| F10-10 | P3 | CODE | `FloorAudioController` compares floor and room names as strings, logs `"Room: … passed"` for every matching `Floor2A` room, and carries an `// error here` comment on its main condition | `FloorAudioController.cs:35, 188, 236-239` |
| F10-11 | P3 | CODE | Old `volumeHolder` singleton test. Removed by T-102 | T-102 work log; current `volumeHolder.cs` |
| F10-12 | P1 | CODE | The slider used to die after the first menu visit because `volumeHolder` destroyed the new copy. Fixed by T-102; checked in Play Mode | T-102 work log |
| F10-13 | P2 | CODE | Only `hub`'s `AudioManager` routes sources to the `Volume` mixer. The menu copy that survives a normal session has `mixerGroup` unassigned, so game sounds skip the mixer. The mixer exposes `GameVolume`; `SetVolume` writes `MasterVol` | `mixerGroup: {fileID: 0}` on menu and `Ending`; `hub` mixer GUID `3262c371…`; `SetVolume.cs:23` |
| F10-14 | P1 | CODE | `Clock 12` on every `AudioManager` list references GUID `7e2a98e77d052bb46843ed616e504779`, which no `.meta` owns. `Clock_12.mp3` is in the project under GUID `c0cf2a5d098b27d468de416b38bb0d0e`. Midnight calls `Play("Clock 12")` | `hub.unity` Clock 12 clip; same GUID on menu, `Ending`, `StartScene`; `clockCntrl.cs:92, 193`; `Clock_12.mp3.meta` |
| F10-15 | P1 | CODE | Walking outdoors does not stop the indoor floor tracks. `FloorAudioController` skips its update while the room is `"Outside"`, and `ST_Cntrl` only adds `Heavy Wind` | `FloorAudioController.cs:35, 74-76`; `ST_Cntrl.cs:30-33` |
| F10-16 | P1 | CODE | Closing the scavenger-hunt puzzle with the exit button leaves floor music off. `Activate` calls `StopSoundTrack`; `ExitPuzzle` never clears `StopALL`. Solve and timeout do restore it | `HuntCheckSolved.cs:169-172, 140-149, 107-112, 227-233`; `hub` exit `onClick` `ExitPuzzle` |
| F10-17 | P1 | CODE | `FloorAudioController.Update` and the indoor branch of `ST_Cntrl.Update` call `player.myRoom.getName()` with no null check. A null `myRoom` (F02-16) throws every frame | `FloorAudioController.cs:35`; `ST_Cntrl.cs:35, 52` |
| F10-18 | P1 | CODE | After a menu start the live manager is named `AudioManager(Main)`. `EndingFade.Awake` finds `"AudioManager"`, which is only `Ending`'s copy, and that copy destroys itself when a manager already exists. F09-16 left the later `Play("Theme")` as `SUSPECT` | `EndingFade.cs:38, 74`; menu object `AudioManager(Main)`; `Ending` object `AudioManager`; `AudioManager.cs:24-34` |
| F10-19 | P2 | CODE | `Play` uses the first duplicate name. The second `Door Open` (different clip, hub volume 0.5) never plays | `AudioManager.cs:52`; hub list indices 4 and 16 |
| F10-20 | P2 | CODE | `Clock Tick` (8.07 s) and `Heavy Wind` (71.55 s) have `loop` 0 on the menu and hub lists. Callers `Play` every frame, so each clip restarts after it ends. `Hunter` is 15.05 s with `loop` 0 against a 15 s puzzle timer | `ffprobe` 2026-12-23; hub/menu `loop` flags; `ST_Cntrl.cs:32-38`; `HuntCheckSolved.cs:172` |
| F10-21 | P3 | CODE | `ST_Cntrl` logs `"AudioManager not found"` on a branch that runs when the manager is present. `StartScene` `ST_Cntrl.clock` is unassigned | `ST_Cntrl.cs:51-58`; `StartScene` `clock: {fileID: 0}` |
| F10-22 | P3 | CODE | Names on the lists that live code never plays: `Match Strike`, `Fail`, `Test`, `Hunter Build up`, `BC room`, `Skull turn`, `FinalRoom`. `Skull light` and `Skull success` are only in commented calls. `Skull success` uses clip `skull_rotate.mp3` | Table above; `UpdatePillarStage.cs:32, 41, 50` |

## Tasks

### T-102 — Fix the volume slider
- **Priority:** P0 · **Phase:** 1 · **Findings:** F10-01, F10-02, F10-08
- **Problem:** The only audio option in the game throws, and when it does not throw it flattens the mix.
- **Files:** `AudioManager.cs` (`updateVolume` only), `volumeHolder.cs`. `SetVolume.cs` for reference.
- **Done when:** The root cause of the exception is written in the log; moving the slider never throws; it scales overall
  loudness while keeping each sound's relative level; the setting survives a scene change and a restart of the game.
- **Verify:** From the main menu and again from the pause menu in `hub`: move the slider with music and an effect playing, check the log, change scene, relaunch.
- **Notes:** Find the cause before fixing: log which sound has a null source and which scene's manager is live. Candidates:
  the list in use comes from another scene's copy; a duplicate manager's sources (F10-04); the slider firing before `Awake`
  has run. Prefer the mixer route `SetVolume` already uses, since every source is routed to `mixerGroup`; check that the
  mixer exposes a volume parameter. The slider's event is wired in the scene: if the target method changes, that is a
  scene edit in `Main_Menu_Alpha_(options).unity` and `hub.unity` (scene locks).

### T-210 — Audit F10
- **Priority:** P1 · **Phase:** 2
- **Files:** Read-only for project files. Edits this file.
- **Done when:** `Sound`, `ST_Cntrl`, and `FloorAudioController` are described; a table lists every sound name requested in
  code against the names present in each scene's list, marking the ones that are missing or never requested; new tasks are on the board; `Audit: DONE` is set.

### T-150 — Point `Clock 12` at `Clock_12.mp3`
- **Priority:** P1 · **Phase:** 1 · **Findings:** F10-14
- **Problem:** Midnight asks for `Clock 12`, and every list's clip GUID does not resolve, so the chime has no clip.
- **Files:** `hub.unity`, `Main_Menu_Alpha_(options).unity`, `Ending.unity`. `StartScene.unity` only if Q-03 keeps that scene.
- **Done when:** Each shipped list's `Clock 12` entry references `Clock_12.mp3` (GUID `c0cf2a5d098b27d468de416b38bb0d0e`). No other sound row changes.
- **Verify:** Play from the menu, jump or wait to midnight, and confirm the chime is heard. Repeat with `hub` opened directly.
- **Notes:** Scene locks for every scene edited. Do not retune volume. T-302 will later collapse the lists; this repair should still land on whichever list is live.

### T-151 — Stop indoor music outdoors and guard a missing room
- **Priority:** P1 · **Phase:** 1 · **Findings:** F10-15, F10-17, F10-21
- **Problem:** Outdoor walking keeps the last indoor soundtrack under the wind, and a null `myRoom` throws in both hub audio controllers.
- **Files:** `FloorAudioController.cs`, `ST_Cntrl.cs`
- **Done when:** Entering `Outside` stops the indoor floor tracks; returning indoors starts the current floor's tracks again; a null `myRoom` does not throw; the misleading `"AudioManager not found"` log in `ST_Cntrl` is gone.
- **Verify:** From `F1HubRoom`, walk to `Outside` and listen: `Drone` and `Game ST` stop, `Heavy Wind` plays. Walk back in: the first-floor tracks return. After T-120, repeat from floor 2.
- **Notes:** Do not change which rooms count as floor 2A. T-120 owns stale `playerFloor`. T-119 owns the ending-door null `myRoom`; this task still guards the audio reads.

### T-152 — Restore floor music when the hunt puzzle is closed unsolved
- **Priority:** P1 · **Phase:** 1 · **Findings:** F10-16
- **Problem:** Opening a beartrap puzzle stops the soundtrack. Leaving with the exit button never turns it back on.
- **Files:** `HuntCheckSolved.cs`
- **Done when:** Exit, solve, and timeout each leave `FloorAudioController.StopALL` false and the current floor tracks playing. `Hunter` still stops.
- **Verify:** Step on a live trap, open the gear puzzle, press exit without solving, and confirm floor music returns. Solve once and timeout once as well.
- **Notes:** T-217 is the hunt audit and should read this finding. Do not change the 15-second timer or the teleport on timeout.

### T-153 — Make `EndingFade` use the live `AudioManager`
- **Priority:** P1 · **Phase:** 1 · **Findings:** F10-18
- **Problem:** The ending scene looks up an object named `AudioManager`. After a menu start the surviving manager is `AudioManager(Main)`, and `Ending`'s copy destroys itself.
- **Files:** `EndingFade.cs`
- **Done when:** `EndingFade` stops and plays sound on the surviving manager after a normal menu start, with no missing-reference exception. Opening `Ending` alone still fails only if no manager exists (F09-04).
- **Verify:** Play from the menu through any ending and confirm `Theme` plays on the ending screen and the Console stays clear. Steps for F09-16 are also under T-149.
- **Notes:** Not with T-148 (`EndingFade.cs`). Prefer `AudioManager.instance` over a name lookup. Do not change ending timings or titles.

### T-154 — Confirm soundtrack, chimes, typing, hunt music, and ending theme in Play Mode
- **Priority:** P2 · **Phase:** 1 · **Findings:** F10-03, F10-14, F10-15, F10-16, F10-18, F10-20
- **Problem:** The audit read code, scene YAML, and clip lengths only.
- **Files:** Read-only. Record results in this file.
- **Done when:** The work log says, for each step below, what happened.
- **Verify:** Start from the menu. Confirm `Theme` on the menu and silence after Start. In `F1HubRoom`, confirm `Clock Tick`, `Drone`, and `Game ST`. Walk to `Outside` and note whether indoor tracks continue (F10-15). Open a typewriter line and note whether `TypeWriter` plays (F10-03 / F04-02). Open and exit a hunt puzzle if traps are up (F10-16). At midnight, note whether `Clock 12` is silent (F10-14). Reach an ending and watch the Console (F10-18). Repeat `hub` opened directly and compare loudness with the menu-start run (F10-03).
- **Notes:** Does not change code. T-102 Play Mode steps stay in the T-102 log. Footsteps are T-121.

### T-302 — One AudioManager, one sound list, one access point
- **Priority:** P2 · **Phase:** 3 · **Findings:** F10-03, F10-04, F10-05, F10-06, F10-07, F10-09, F10-13, F10-19, F10-22
- **Problem:** Four drifting copies of the sound list and 32 private lookups make audio behave differently depending on how the session started. Also settle F10-13: route the single manager to the mixer, or drop the mixer.
- **Files:** `AudioManager.cs`, `Sound.cs`; a prefab or asset to hold the single list; the four build scenes (scene locks); then the scripts that look the manager up.
- **Done when:** There is one sound list; every scene gets the same manager however the session starts; lookups by name use
  a dictionary built once; a missing sound logs its own name once; dead methods are removed.
- **Verify:** Start a session from each build scene in turn and confirm the same sounds play. Use the table from T-210 as the checklist.
- **Notes:** Needs T-210 first. Replacing the lookups overlaps many files: do the manager and the list in this task, and
  leave the call sites to T-304 so the file lists stay small. Keep the hub mix, not the menu's all-1 volumes, unless the owner says otherwise. Drop unused names only after confirming T-210's table. Repair `Clock 12` here if T-150 has not already.

## Work log

### 2026-12-22 18:50 · T-102 · opus-r7m2 · VERIFY
- **Changed:** The volume slider is now a true master volume that remembers its setting. `volumeHolder.OnSliderValueChanged` sets `AudioListener.volume`, which scales every sound while keeping their relative levels, and saves the value in `PlayerPrefs` (`MasterVolume`, default 1). A `RuntimeInitializeOnLoadMethod` applies the saved value at launch whatever scene starts first; `AudioListener.volume` carries across scene loads by itself. On `Start`, the slider wired to this component is moved to the saved value without firing its event (found through its own persistent listener, not by name). The handler does nothing outside Play Mode, so the editor can no longer call it. The keep-alive singleton was removed, which also fixes F10-12: the slider now works on every visit to the main menu, not only the first. The slider no longer calls `AudioManager.updateVolume`, so per-sound volumes are never overwritten (F10-02).
- **Root cause:** see F10-01. The exception came from the editor invoking the slider's "Editor and Runtime" listener while not playing, when no `AudioSource` exists. It was not a runtime fault in the built game. The runtime faults were F10-02 (the mix was flattened), F10-08 (nothing was saved), and F10-12 (the slider was dead after the first menu visit).
- **Why not the mixer route the notes suggested:** only `hub`'s `AudioManager` routes to the mixer (F10-13). A mixer fix would have needed scene edits to the main menu and `Ending`, and would still miss sounds that do not go through the manager.
- **Files:** `3OclockHorror/Assets/volumeHolder.cs`. `AudioManager.cs` was not changed: `updateVolume` now has no caller and is listed as dead code in F10-07 for T-302. No scene was edited. The slider's wiring, method name, and serialized `volume` field are unchanged. The unused serialized `manager` field was dropped, which Unity ignores harmlessly.
- **Verified:** Batch-mode compile using README section 6: exit 0, `Exiting batchmode successfully now!`, `return code 0`, no `error CS`. That compile included other agents' uncommitted edits in this shared folder (`clockCntrl.cs`, `WatchCtrl.cs`, `SanityManager.cs`), and it still passed. Root cause established from `Editor-prev.log` (both stack traces start in `Slider.Rebuild`, at editor start and after leaving Play Mode) and from the scene YAML (`m_CallState: 1`, all `source: {fileID: 0}`). **Not verified:** Play Mode, a build, or how the slider feels.
- **To verify:** (1) Open `Main_Menu_Alpha_(options)` in the editor without playing and check that the Console shows no `updateVolume` exception. (2) Play from the main menu, open Options, and move the slider with the menu music playing: the music gets quieter and louder, with no error. (3) Start the game: `hub` music and effects play at the reduced level, still balanced against each other. (4) Return to the main menu (die, then Main Menu) and move the slider again: it still works. (5) Stop Play Mode, play again: the slider opens at the saved position and the volume matches. Do the same in a Windows build to check it survives a relaunch. The task's step "from the pause menu in `hub`" does not apply, because `hub` has no volume slider.
- **Follow-ups:** none new on the board. F10-12 is fixed here; F10-13 was added to T-302.

### 2026-12-23 10:24 · T-210 · grok-d4k7 · DONE
- **Changed:** F10 now describes `Sound`, `ST_Cntrl`, `FloorAudioController`, volume, and which list survives a scene load. The name table covers every requested sound against the menu/Ending/`StartScene` 54-sound lists, `hub`'s 52-sound list, and `StartScene`'s second 52-sound list. Existing findings were re-read against current code: F10-01, F10-08, F10-11, and F10-12 now record T-102; F10-09 is 34 calls in 32 scripts. New findings F10-14 through F10-22. `Audit: DONE`.
- **Files:** `docs/plan/features/F10-audio.md`, `docs/plan/BOARD.md`. No file under `3OclockHorror/` was edited.
- **Verified:** Read every F10 script in full. GUID search of `.unity` / `.prefab` / `.asset` for the six scripts. Parsed every `AudioManager` list in the four scenes that have one. Confirmed `Clock 12` GUID `7e2a98e7…` is absent from every `.meta`, while `Clock_12.mp3.meta` is `c0cf2a5d…`. Measured clip lengths with `ffprobe`. **Not verified:** Play Mode, so F10-14 silence, F10-18 throw-or-silence, F10-15 outdoor mix, and F10-20 restart gaps were not heard. Unity CLI is not installed on this machine.
- **Follow-ups:** T-150 (`Clock 12` clip), T-151 (outdoor floor music and null `myRoom`), T-152 (hunt exit restores music), T-153 (`EndingFade` live manager), T-154 (Play Mode confirmation). T-302 notes now point at the T-210 table.

### 2026-12-23 10:00 · T-102 · opus-r7m2 · DONE (Play Mode check)
- **Changed:** Nothing; `volumeHolder.cs` is as committed on 2026-12-22.
- **Verified:** Unity CLI, windowless editor. (1) With the menu scene open and not playing, calling `Slider.Rebuild(Prelayout)`, the path of both logged exceptions, logged nothing. (2) In Play Mode from the menu, setting the slider to 0.4 gave `AudioListener.volume` 0.4 and saved it, while the playing `Theme` source kept its own volume. (3) `hub`, reached through the Start and Enter house buttons, ran at 0.4 with each source at its own level. (4) After death, Restart, another death, and Main Menu, moving the slider to 0.7 on the second menu visit worked. (5) In a later Play Mode session the value was applied at launch and the slider showed it once Options was opened. `volumeHolder` sits inside the closed Options menu, so its `Start` runs only then. No exception from audio or volume code. The `MasterVolume` key did not exist before testing and was deleted afterwards. **Not verified:** by ear, or in a built player across a relaunch.
- **Follow-ups:** none.
