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
- Volume: the options slider calls `volumeHolder.OnSliderValueChanged`, which calls `AudioManager.updateVolume`.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F10-01 | P0 | RUNTIME | Moving the volume slider throws `NullReferenceException` in `AudioManager.updateVolume`. Seen twice in the editor log. The line dereferences `s.source`, so some sound in the list in use has no `AudioSource`; why has not been established | `AudioManager.cs:174` ← `volumeHolder.cs:43`; `Editor-prev.log` |
| F10-02 | P1 | CODE | When the slider does work it writes the same value into every sound's own volume, erasing the per-sound mix for the rest of the session. It is a "set everything to X" control, not a master volume | `AudioManager.cs:169-177` |
| F10-03 | P1 | CODE | The sound list exists in four scene copies that have drifted apart. Which sounds exist depends on the scene the session started in, so a sound can work from the main menu and be missing when `hub` is played directly, or the reverse | BASELINE section 9; `AudioManager.cs:24-34` |
| F10-04 | P2 | CODE | A duplicate manager calls `Destroy(gameObject)` and then still creates an `AudioSource` for every sound on the object being destroyed | `AudioManager.cs:24-44` |
| F10-05 | P2 | CODE | The "sound not found" warning prints the manager object's name instead of the sound that was asked for, so missing sounds cannot be identified from the log | `AudioManager.cs:55` |
| F10-06 | P2 | CODE | Every `Play` and `Stop` searches the list linearly by string; `StopAll` does that once per sound. Sound names are string literals spread over 34 scripts with nothing to catch a typo | `AudioManager.cs:52, 84, 148-156` |
| F10-07 | P2 | CODE | Dead code: `StartFade`, `doFade`, `recreateSounds`, `updatePitch`, and the `isTutorial` field have no callers. `StartFade` would throw on an unknown name | `AudioManager.cs:13-14, 97-146, 178-186` |
| F10-08 | P2 | CODE | Volume is not saved between sessions. `SetVolume` already does it properly (audio mixer in decibels, saved in `PlayerPrefs`) but is attached only in the disabled `StartScene` | `volumeHolder.cs:34-44`; `SetVolume.cs:13-25` |
| F10-09 | P2 | CODE | 36 `FindObjectOfType<AudioManager>()` calls in 34 scripts, though `AudioManager.instance` already exists as a static | BASELINE section 4 |
| F10-10 | P3 | CODE | `FloorAudioController` compares floor and room names as strings, logs once per room, and carries an `// error here` comment on its main condition | `FloorAudioController.cs:35, 188, 236-239` |
| F10-11 | P3 | CODE | `volumeHolder` tests `instance != null && instance != null` and logs the instance | `volumeHolder.cs:18-20` |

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
- **Priority:** P2 · **Phase:** 3 · **Findings:** F10-03, F10-04, F10-05, F10-06, F10-07, F10-09
- **Problem:** Four drifting copies of the sound list and 34 private lookups make audio behave differently depending on how the session started.
- **Files:** `AudioManager.cs`, `Sound.cs`; a prefab or asset to hold the single list; the four build scenes (scene locks); then the 34 scripts that look the manager up.
- **Done when:** There is one sound list; every scene gets the same manager however the session starts; lookups by name use
  a dictionary built once; a missing sound logs its own name once; dead methods are removed.
- **Verify:** Start a session from each build scene in turn and confirm the same sounds play. Use the table from T-210 as the checklist.
- **Notes:** Needs T-210 first. Replacing 34 lookups overlaps many files: do the manager and the list in this task, and
  leave the call sites to T-304 so the file lists stay small.

## Work log

_No entries yet._
