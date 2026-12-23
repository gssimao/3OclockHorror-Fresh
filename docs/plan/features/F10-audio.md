# F10 — Audio

**Audit:** PARTIAL (2026-12-22). Read in full: `AudioManager`, `volumeHolder`, `SetVolume`. Read in part: `FloorAudioController`.
Not yet read: `Sound`, `ST_Cntrl`.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/Audio Manager Scripts/` | `AudioManager.cs` |
| `Alpha Test/Scripts/Game Managers/` | `Sound.cs` |
| `Alpha Test/Scripts/` | `FloorAudioController.cs` |
| `Alpha Test/Scripts/InGame Actions/` | `ST_Cntrl.cs`, `SetVolume.cs` ‡ |
| `Assets/` (loose) | `volumeHolder.cs` |

‡ attached only in `StartScene`, which is disabled in the build.

## How it works today

- `AudioManager` holds a list of named `Sound` entries and creates one `AudioSource` per entry when it wakes. Everything else
  plays audio by name: `manager.Play("Watcher Far", false)`. A sound that is already playing is not restarted.
- Each build scene contains its own `AudioManager` with its own copy of the list. The first one to wake survives across
  scene loads and the later ones destroy themselves, so **the list in use is the one from whichever scene was opened first**.
  The copies differ (BASELINE section 9): for example `hub`'s copy lacks `"TypeWriter"`.
- 34 scripts find the manager with `FindObjectOfType<AudioManager>()` and keep their own reference.
- `FloorAudioController` picks ambient tracks from the player's floor and room. `ST_Cntrl` handles the soundtrack. Not yet read in full.
- Volume: the only volume slider is in the main menu's options. It calls `volumeHolder.OnSliderValueChanged`, which sets
  `AudioListener.volume` (a master volume over every sound) and saves it in `PlayerPrefs` under `MasterVolume`. The saved
  value is applied when the game launches, whatever scene starts first. There is no volume slider in `hub`'s pause menu.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F10-01 | P0 | RUNTIME | Moving the volume slider throws `NullReferenceException` in `AudioManager.updateVolume`. Seen twice in the editor log. **Root cause (T-102):** both throws happened in edit mode, not in play. The slider's listener in `Main_Menu_Alpha_(options)` is set to "Editor and Runtime" (`m_CallState: 1`), and `Slider.Rebuild` invokes `onValueChanged` in the editor. With no Play Mode, `AudioManager.Awake` has not run, so every `Sound.source` is the serialized empty reference (`{fileID: 0}` for all 54 menu sounds) and `set_volume` throws. Before throwing, it had already written `s.volume` into the scene's first sound. Fixed by T-102: the slider no longer calls `updateVolume` | `AudioManager.cs:174` ← `volumeHolder.cs:43` ← `Slider.Rebuild`; `Editor-prev.log` lines 554 (editor start) and 929 (after leaving Play Mode) |
| F10-02 | P1 | CODE | When the slider does work it writes the same value into every sound's own volume, erasing the per-sound mix for the rest of the session. It is a "set everything to X" control, not a master volume | `AudioManager.cs:169-177` |
| F10-03 | P1 | CODE | The sound list exists in four scene copies that have drifted apart. Which sounds exist depends on the scene the session started in, so a sound can work from the main menu and be missing when `hub` is played directly, or the reverse | BASELINE section 9; `AudioManager.cs:24-34` |
| F10-04 | P2 | CODE | A duplicate manager calls `Destroy(gameObject)` and then still creates an `AudioSource` for every sound on the object being destroyed | `AudioManager.cs:24-44` |
| F10-05 | P2 | CODE | The "sound not found" warning prints the manager object's name instead of the sound that was asked for, so missing sounds cannot be identified from the log | `AudioManager.cs:55` |
| F10-06 | P2 | CODE | Every `Play` and `Stop` searches the list linearly by string; `StopAll` does that once per sound. Sound names are string literals spread over 34 scripts with nothing to catch a typo | `AudioManager.cs:52, 84, 148-156` |
| F10-07 | P2 | CODE | Dead code: `StartFade`, `doFade`, `recreateSounds`, `updatePitch`, `updateVolume` (no caller since T-102), and the `isTutorial` field have no callers. `StartFade` would throw on an unknown name | `AudioManager.cs:13-14, 97-146, 178-186` |
| F10-08 | P2 | CODE | Volume is not saved between sessions. `SetVolume` already does it properly (audio mixer in decibels, saved in `PlayerPrefs`) but is attached only in the disabled `StartScene` | `volumeHolder.cs:34-44`; `SetVolume.cs:13-25` |
| F10-09 | P2 | CODE | 36 `FindObjectOfType<AudioManager>()` calls in 34 scripts, though `AudioManager.instance` already exists as a static | BASELINE section 4 |
| F10-10 | P3 | CODE | `FloorAudioController` compares floor and room names as strings, logs once per room, and carries an `// error here` comment on its main condition | `FloorAudioController.cs:35, 188, 236-239` |
| F10-11 | P3 | CODE | `volumeHolder` tests `instance != null && instance != null` and logs the instance. Removed by T-102 | `volumeHolder.cs:18-20` |
| F10-12 | P1 | CODE | The slider stopped working on every visit to the main menu after the first. `volumeHolder` was a keep-alive singleton, so the menu's fresh copy destroyed itself, and the slider's listener targets that scene copy; Unity skips listeners whose target is destroyed. Fixed by T-102 | old `volumeHolder.cs:16-28`; slider listener in `Main_Menu_Alpha_(options).unity` |
| F10-13 | P2 | CODE | Only `hub`'s `AudioManager` routes its sources to the `Volume` mixer. The main menu's and `Ending`'s copies have `mixerGroup` unassigned, and the menu's copy is the one that survives a normal session, so in practice no game sound goes through the mixer. The mixer exposes `GameVolume`; `SetVolume` (in `StartScene` only) writes `MasterVol`, which does not exist | `mixerGroup: {fileID: 0}` in `Main_Menu_Alpha_(options).unity` and `Ending.unity`; `Volume.mixer`; `SetVolume.cs:23` |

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

### T-302 — One AudioManager, one sound list, one access point
- **Priority:** P2 · **Phase:** 3 · **Findings:** F10-03, F10-04, F10-05, F10-06, F10-07, F10-09, F10-13
- **Problem:** Four drifting copies of the sound list and 34 private lookups make audio behave differently depending on how the session started. Also settle F10-13: route the single manager to the mixer, or drop the mixer.
- **Files:** `AudioManager.cs`, `Sound.cs`; a prefab or asset to hold the single list; the four build scenes (scene locks); then the 34 scripts that look the manager up.
- **Done when:** There is one sound list; every scene gets the same manager however the session starts; lookups by name use
  a dictionary built once; a missing sound logs its own name once; dead methods are removed.
- **Verify:** Start a session from each build scene in turn and confirm the same sounds play. Use the table from T-210 as the checklist.
- **Notes:** Needs T-210 first. Replacing 34 lookups overlaps many files: do the manager and the list in this task, and
  leave the call sites to T-304 so the file lists stay small.

## Work log

### 2026-12-22 18:50 · T-102 · opus-r7m2 · VERIFY
- **Changed:** The volume slider is now a true master volume that remembers its setting. `volumeHolder.OnSliderValueChanged` sets `AudioListener.volume`, which scales every sound while keeping their relative levels, and saves the value in `PlayerPrefs` (`MasterVolume`, default 1). A `RuntimeInitializeOnLoadMethod` applies the saved value at launch whatever scene starts first; `AudioListener.volume` carries across scene loads by itself. On `Start`, the slider wired to this component is moved to the saved value without firing its event (found through its own persistent listener, not by name). The handler does nothing outside Play Mode, so the editor can no longer call it. The keep-alive singleton was removed, which also fixes F10-12: the slider now works on every visit to the main menu, not only the first. The slider no longer calls `AudioManager.updateVolume`, so per-sound volumes are never overwritten (F10-02).
- **Root cause:** see F10-01. The exception came from the editor invoking the slider's "Editor and Runtime" listener while not playing, when no `AudioSource` exists. It was not a runtime fault in the built game. The runtime faults were F10-02 (the mix was flattened), F10-08 (nothing was saved), and F10-12 (the slider was dead after the first menu visit).
- **Why not the mixer route the notes suggested:** only `hub`'s `AudioManager` routes to the mixer (F10-13). A mixer fix would have needed scene edits to the main menu and `Ending`, and would still miss sounds that do not go through the manager.
- **Files:** `3OclockHorror/Assets/volumeHolder.cs`. `AudioManager.cs` was not changed: `updateVolume` now has no caller and is listed as dead code in F10-07 for T-302. No scene was edited. The slider's wiring, method name, and serialized `volume` field are unchanged. The unused serialized `manager` field was dropped, which Unity ignores harmlessly.
- **Verified:** Batch-mode compile using README section 6: exit 0, `Exiting batchmode successfully now!`, `return code 0`, no `error CS`. That compile included other agents' uncommitted edits in this shared folder (`clockCntrl.cs`, `WatchCtrl.cs`, `SanityManager.cs`), and it still passed. Root cause established from `Editor-prev.log` (both stack traces start in `Slider.Rebuild`, at editor start and after leaving Play Mode) and from the scene YAML (`m_CallState: 1`, all `source: {fileID: 0}`). **Not verified:** Play Mode, a build, or how the slider feels.
- **To verify:** (1) Open `Main_Menu_Alpha_(options)` in the editor without playing and check that the Console shows no `updateVolume` exception. (2) Play from the main menu, open Options, and move the slider with the menu music playing: the music gets quieter and louder, with no error. (3) Start the game: `hub` music and effects play at the reduced level, still balanced against each other. (4) Return to the main menu (die, then Main Menu) and move the slider again: it still works. (5) Stop Play Mode, play again: the slider opens at the saved position and the volume matches. Do the same in a Windows build to check it survives a relaunch. The task's step "from the pause menu in `hub`" does not apply, because `hub` has no volume slider.
- **Follow-ups:** none new on the board. F10-12 is fixed here; F10-13 was added to T-302.
