# F04 — Messages, notes, and narrative text

**Audit:** PARTIAL (2026-12-22). Read in full: `sendMessage`, `CallHouseText`, `Writer`. Not yet read: `Message`, the notes
scripts, the tutorial scripts, `DisplayTextTimer`, `slideShowCntrl`, `ImagePopUp`.

## Scope

| Folder (under `Assets/`) | Scripts |
|---|---|
| `Alpha Test/Scripts/Message Scripts/` | `sendMessage.cs`, `CallHouseText.cs`, `Writer.cs`, `Message.cs` |
| `Alpha Test/Scripts/Action Scripts/` | `OpenNotesGA.cs` |
| `Alpha Test/Scripts/Game Managers/` | `ObjectRender.cs` |
| `Alpha Test/Scripts/References for Prefabs/` | `NoteGO.cs` |
| `Alpha Test/Scripts/Tutorial Scripts/` | `DeleteAfterInteract.cs` |
| `Alpha Test/Scripts/` | `DisableTutorialMessages.cs`, `DisplayTextTimer.cs` † |
| `Assets/` (loose) | `slideShowCntrl.cs` †, `ImagePopUp.cs` ‡ |

† appears unused (BASELINE section 7). ‡ attached only in `StartScene`, which is disabled in the build.

**Content inventory.** All narrative lines are data on scene objects, not in code. A full list of the 55 `sendMessage`
components and their 125 lines, with the script that triggers each, already exists at the repository root:
`_sendmessage_report.md` (readable) and `_sendmessage_inventory.json` (data). Both are tracked since commit `44889e9`.

## How it works today

- A `sendMessage` component (43 in `hub`, 55 in all build scenes) holds one `Message` (a list of lines) and a reference to
  the object that owns the text box. Other systems hold a reference to a specific `sendMessage` and call one of three
  methods on it: `TriggerMessage()` (33 call sites), `PlayOnlyOnceTrigger()` (6), `TriggerCreepyFont()` (7).
  It can also fire when a collider tagged `Message` enters it, or on `Awake` if `instaPlay` is set.
- `CallHouseText` owns the text box. It queues lines, shows the first one, and advances on a button click or after 35 seconds.
  The creepy variant switches the font and colours the text red.
- `Writer` is a static-access typewriter: it reveals one character at a time and reports completion.
- World notes are separate: `OpenNotesGA` (17 in `hub`) shows the text stored in an `ObjectRender` component and pauses
  the game with `Time.timeScale = 0` while the note is open.

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F04-01 | P1 | CODE | The three trigger methods disagree. `TriggerMessage()` ignores the `playOnlyOnce` flag; `PlayOnlyOnceTrigger()` honours it; `TriggerCreepyFont()` honours it but ignores `destroyMessage`. Most callers use `TriggerMessage()`, so "play only once" set in the Inspector is not enforced and each caller needs its own guard. Where a caller has none, the message fires every frame (F05-02) | `sendMessage.cs:46-74` |
| F04-02 | P2 | CODE | `"TypeWriter"` is not in the `hub` copy of the sound list, so typing is silent when `hub` is played directly. `StartTypingSound` also has no null check, so a scene with no `AudioManager` (for example `End_Scene_Alpha` opened on its own) throws on the first line | `CallHouseText.cs:139-147`; BASELINE section 9 |
| F04-03 | P2 | CODE | Font and colour are set on the shared text box when a message arrives, not per line. A creepy message arriving while normal lines are queued turns the rest of the queue red, and the reverse | `CallHouseText.cs:87-98` |
| F04-04 | P2 | CODE | `Writer.instance` is overwritten by whichever scene's `Writer` woke last, and its static methods do not check it. It works today only because of the order scenes load and unload in | `Writer.cs:9-26, 36-39` |
| F04-05 | P3 | CODE | The autoplay countdown runs every frame even when no message is showing, and every 35 seconds it "closes" an already closed box, starting a tween each time | `CallHouseText.cs:39-59, 61-75, 125-138` |
| F04-06 | P3 | CODE | Each `sendMessage` looks up `CallHouseText` with `GetComponent` on every trigger, and all 55 hold their own Inspector reference to the same object | `sendMessage.cs:48, 58, 71` |
| F04-07 | P3 | CODE | Text defects visible to the player: lines ending in stray `'` or `"` characters and carriage returns, a `Test` message object in `hub` ("test 1", "test 2"), and duplicated message objects (`Message All Photo Found` and `Message intro No Photo` each exist twice) | `_sendmessage_report.md` |
| F04-08 | P3 | CODE | Dead code: a commented-out timer prototype, the unused `dialogProgress` field, a leftover `Debug.Log("Triggered")` | `sendMessage.cs:30-44, 82`; `CallHouseText.cs:8` |

## Tasks

### T-112 — Make message triggering consistent
- **Priority:** P2 · **Phase:** 1 · **Findings:** F04-01, F04-02, F04-03, F04-04
- **Problem:** Whether a message repeats depends on which method the caller happened to use, which is the root of several per-frame bugs elsewhere.
- **Files:** `sendMessage.cs`, `CallHouseText.cs`, `Writer.cs`.
- **Done when:** `playOnlyOnce` and `destroyMessage` behave the same whichever method is called; a message set to play once
  never plays twice even if its trigger is called every frame; font and colour apply to the lines of the message that asked
  for them; a missing `AudioManager` or sound produces one clear warning instead of an exception.
- **Verify:** Trigger a play-once message from two systems; queue a creepy message behind a normal one; open `End_Scene_Alpha` alone in the editor.
- **Notes:** Keep the three public method names, since 46 call sites and Inspector button events use them. Do this before
  T-104, which then needs less code. Changing the `hub` sound list is T-302, not this task.

### T-204 — Audit F04
- **Priority:** P1 · **Phase:** 2
- **Files:** Read-only for project files. Edits this file.
- **Done when:** Every script in scope is described; the `sendMessage` inventory is re-checked against the scenes and either
  moved into `docs/plan/reference/` or regenerated there; every message with no trigger ("Trigger: component" only in the
  report) is listed as reachable or orphaned; new tasks are on the board; `Audit: DONE` is set.

### T-402 — Clean up message text
- **Priority:** P3 · **Phase:** 4 · **Findings:** F04-07
- **Files:** `hub.unity`, `Main_Menu_Alpha_(options).unity`, `Ending.unity`, `End_Scene_Alpha.unity` (scene locks), guided by `_sendmessage_report.md`.
- **Done when:** No line shows stray punctuation or control characters, the `Test` message is gone, and duplicated message objects are resolved.
- **Notes:** Wording changes beyond typos are the owner's call. List every edited line in the log so the owner can review the text.

## Work log

_No entries yet._
