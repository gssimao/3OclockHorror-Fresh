# 3 O'Clock Horror — Code Guide and Improvement Plan

This folder is the single shared source of truth for every agent (and human) improving the game.
It says how the code works today, what is wrong with it, what to do next, and who is doing what right now.

If you are an agent starting work: open [START_HERE.md](START_HERE.md) and follow it. It is the step-by-step procedure
for a session and sends you here for the rules in sections 4 to 6.

| Document | What it holds | Who edits it |
|---|---|---|
| [START_HERE.md](START_HERE.md) | The working procedure for one agent session, with every path and command. If it disagrees with this file, this file wins | Rarely; when the procedure changes |
| `README.md` (this file) | Purpose, roadmap, rules of engagement, safety rules, templates | Rarely; rule changes only |
| [BOARD.md](BOARD.md) | Every task with its status and owner. The only place status lives | Every agent, every time status changes |
| [BASELINE.md](BASELINE.md) | Measured facts about the project and how they were measured | When a measurement is redone |
| [features/](features/) | One file per feature: files it owns, how it works, findings, task details, work log | The agent working a task in that feature |

## 1. The project in one minute

- Unity **6000.3.5f2**, URP, 2D top-down horror game. Unity project root is `3OclockHorror/`; everything in this plan
  refers to paths under `3OclockHorror/Assets/` unless stated otherwise.
- Game code: **196 C# scripts, about 14,100 non-blank lines**, almost all under `Assets/Alpha Test/Scripts/`
  (23 more sit loose in `Assets/`). Third-party code: `AstarPathfindingProject/`, `LeanTween/`, `TextMesh Pro/`.
- Scene flow in the build: `Main_Menu_Alpha_(options)` → `hub` (the whole mansion, 1,739 GameObjects) →
  `End_Scene_Alpha` (game over) or `Ending` (three endings). `StartScene` (outdoor tutorial) is in the build list but disabled.
- The core loop: the player explores rooms against a clock that runs 5 PM → 3 AM, loses sanity to two enemies
  (the Watcher and the Blind Creep), collects items, solves puzzles, and reaches one of three endings.

Script file names are unique in this project, so findings cite `File.cs:line`. Each feature file lists the folder of every script it owns.

## 2. Where the plan stands

The plan is being built **feature by feature**. A feature is only fully understood once its audit task is done.
Until then its file says `Audit: PARTIAL` or `Audit: NOT STARTED`, and its findings are only what has been seen so far.
Do not treat an unaudited feature file as complete. The audit status of every feature is on the board.

Everything recorded so far comes from reading code and scene files, plus one Unity editor log.
**Nobody has yet verified any finding by playing the game for this plan.** Each finding carries a confidence label (section 6).

## 3. Roadmap

Work the phases in order. Inside a phase, take the highest priority open task.

| Phase | Goal | Leaves the phase when |
|---|---|---|
| 0. Foundations | Clean repository state and a repeatable way to check that the project compiles and runs | T-001 and T-002 are DONE |
| 1. Stability | Fix defects that crash, throw, or break the core loop | No P0 task is open; a full playthrough throws no exceptions |
| 2. Feature audits | Read every feature end to end, document it, and turn what is found into tasks | Every feature is `Audit: DONE` and its P1 tasks are closed |
| 3. Efficiency and structure | Remove bloat and duplicated systems, fix per-frame waste, tidy the layout | Phase 3 tasks are closed; baseline numbers are re-measured |
| 4. UI and UX | Menus, HUD, journal, inventory, feedback, readability, options | Defined after the F11 audit (T-401) |
| 5. Release readiness | Build settings, platforms, full QA of all endings | Defined after phase 4 |

Phases 1 and 2 overlap on purpose: auditing a feature is the safest time to fix its known defects.
Priorities: **P0** blocks play or throws at runtime, **P1** wrong behaviour, **P2** waste or fragile structure, **P3** polish.

## 4. Rules of engagement

### 4.1 The loop every agent follows

1. **Read** this file and [BOARD.md](BOARD.md).
2. **Pick one task** that is `OPEN` or `INACTIVE`, in the earliest phase, with the highest priority, whose files do not
   overlap a task that is `IN PROGRESS` (section 4.5).
3. **Claim it** on the board before touching anything else (section 4.3).
4. **Work only that task.** Read its block in the feature file first; it names the files, the evidence, and what done means.
5. **Record the result** in the feature file's work log and update the board (section 4.4).
6. If you cannot finish, **release it as `INACTIVE`** with a handoff note (section 4.6). Never leave a task `IN PROGRESS` that nobody is working.

### 4.2 Statuses

| Status | Meaning | Who may change it |
|---|---|---|
| `OPEN` | Nobody has started | Anyone, by claiming |
| `IN PROGRESS` | One agent is actively working on it right now | Only its owner |
| `INACTIVE` | **Work started but not active.** Partly done, the agent stopped, and a handoff note says where things stand. Free to take | Anyone, by claiming |
| `BLOCKED` | Cannot proceed until something outside the task happens: an owner decision (a `Q-` item) or another task | Whoever clears the blocker |
| `VERIFY` | Implemented, but needs a check in Unity Play Mode that the agent could not do itself. The test steps are written down | The project owner, or an agent that can run the editor |
| `DONE` | Finished and verified. The log says what changed and how it was checked | Nobody; reopen with a new task instead |

### 4.3 Claiming a task

- **One task per agent, one agent per task.** Hold at most one `IN PROGRESS` task. Finish or release it before claiming another.
- To claim: on the task's board row set `Status` to `IN PROGRESS`, `Owner` to your handle, and `Updated` to the current
  local date and time (`YYYY-MM-DD HH:MM`). Save the board **before** you edit any project file.
- Your handle is a short name you keep for the whole session: the name you were launched with, or `<model>-<4 random characters>`.
- The claim must reach the shared branch before you start: commit and push the board change by itself first
  (section 4.8). If the push is rejected because someone else claimed the task, pick another.
- Starting a task whose row already says `IN PROGRESS` under another owner is never allowed, except as described in 4.7.

### 4.4 Finishing a task

1. Append an entry to the **Work log** at the bottom of the feature file (template in section 7). It must say what changed,
   which files, how it was verified, and anything the next person should know.
2. Set the board row to `DONE`, or to `VERIFY` if Play Mode confirmation is still needed. Update the timestamp. Keep your handle in `Owner`.
3. If you touched a scene file, release the scene lock on the board.
4. Anything you noticed but did not fix becomes a **new task row** (section 4.8). Do not fix it in passing.

### 4.5 No overlapping files

Two tasks that edit the same file must not be `IN PROGRESS` at the same time.
Every task block lists its files. Before claiming, compare that list with the file lists of all `IN PROGRESS` tasks.
If they overlap, choose a different task.

Scene and prefab files need more care because they cannot be merged by hand:
`hub.unity` and the other scenes each have a row in the **Scene locks** table on the board.
Take the lock before editing a scene, release it when you finish or go inactive. One holder per scene.

### 4.6 Stopping before the task is done

Whenever you must stop (out of context, blocked by an error you cannot solve, told to stop, session ending):

1. Leave the project in a state that compiles. If you cannot, say exactly what is broken in the handoff note.
2. Append a **handoff note** to the feature file's work log (template in section 7): what is finished, what is half done
   and in which files, what remains, what you learned that is not obvious, and how to check the work so far.
3. Set the board row to `INACTIVE`, clear nothing else, keep your handle in `Owner` so the history shows who started it, and update the timestamp.
4. Release any scene lock you hold.

The next agent claims an `INACTIVE` task exactly like an `OPEN` one, reads the handoff note, and continues from that point.

### 4.7 Abandoned claims

An agent that crashes cannot set `INACTIVE` itself. A task that is `IN PROGRESS` with an `Updated` time more than
**24 hours** old counts as abandoned. Anyone may then set it to `INACTIVE`, write a log entry stating that the claim was
stale and what state the files were found in, and claim it in the usual way.
Agents on long tasks should refresh their `Updated` time whenever they add to the log.

### 4.8 Scope discipline

- **Touch only the files your task lists.** If the task cannot be done without another file, add it to the task's file
  list on the feature page first, and re-check for overlap.
- **Cleanup tasks do not change gameplay.** Timings, difficulty, text, and balance stay as they are unless the task says otherwise.
  A change the player could notice needs an owner decision: add a `Q-` row and mark the task `BLOCKED`.
- **New findings become new tasks.** Add a row to the board in the right phase block with the next free number, status
  `OPEN`, and a task block in the feature file with evidence. Then carry on with your own task.
- **Do not reorganise or rewrite the plan while working a task.** Proposals to change rules or the roadmap go in the Owner decisions table.
- **Commits.** The owner's standing policy (Q-07) is **commit and push, one task per commit**, unless whoever launched you
  says otherwise. The message starts with the task ID (`T-104: ...`). Stage only the files your task lists plus the board
  and the feature file: add paths by name, never `git add -A`. Never include `Library/`, `Logs/`, `UserSettings/`, or
  unrelated files. Pull before you push; if the push is rejected, pull with rebase and try again, and never force-push.
  A claim is a commit of its own (`T-104: claim`) so other agents see it before the work lands.

## 5. Unity safety rules

Breaking these produces damage that is silent and hard to undo.

1. **Never separate a file from its `.meta`.** Move, rename, and delete them together. Never let a `.meta` be regenerated:
   its GUID is how every scene and prefab refers to the asset.
2. **Do not rename or move a `MonoBehaviour` or `ScriptableObject` class, or change its file name, casually.**
   The file name must match the class name. Renaming a serialized field loses its Inspector value in every scene unless
   you add `[FormerlySerializedAs("oldName")]`. Changing a field's type loses the value outright.
3. **Before deleting a script, prove nothing uses it.** Take the GUID from its `.meta` and search every `.unity`, `.prefab`,
   `.asset`, and `.controller` for `guid: <that guid>`. Then search the code for the class name. Method in [BASELINE.md](BASELINE.md) section 7.
4. **Prefer code changes to scene changes.** When a fix needs an Inspector change, either describe the exact steps in the
   log for a human to do in the editor (and set the task to `VERIFY`), or edit the YAML with the scene lock held and list every object changed.
5. **Do not hand-edit a scene the Unity editor may have open with unsaved changes.** If unsure, ask the owner.
6. **Leave third-party and generated folders alone:** `AstarPathfindingProject/`, `LeanTween/`, `TextMesh Pro/`, `Library/`,
   `Logs/`, `UserSettings/`, and `UniversalControls.cs` (regenerated from `UniversalControls.inputactions`).
7. **`Item` and FSM state assets are ScriptableObjects that hold runtime state.** Values written during Play Mode in the
   editor are saved into the asset files. Do not commit asset changes that only came from playing.
8. **Every subscription needs a matching unsubscription in the mirrored callback** (`OnEnable`/`OnDisable`, or `Awake`/`OnDestroy`).
   Many current defects come from static events and input callbacks that are never released.

## 6. Evidence and verification

Every finding in a feature file carries one label:

| Label | Meaning |
|---|---|
| `RUNTIME` | Seen in a Unity log while the game ran. The strongest evidence |
| `CODE` | Follows unambiguously from the source, but not yet observed while running |
| `SUSPECT` | Plausible from the source; depends on scene setup or timing. Confirm in Play Mode before fixing |

Rules for agents:

- Cite `File.cs:line` for every claim. Line numbers drift, so re-read the code before acting on a finding.
- Say plainly what you verified and how. "Compiles" is not "works". If you could not run the game, set the task to `VERIFY` and write the test steps.
- A `SUSPECT` finding is confirmed or dismissed first, and the result goes in the log either way.

How to check work today:

### Unity tools for agents: the Unity CLI (T-004)

Unity's official command-line tool, `unity` (version 1.4.0), is installed on this machine. It lets an agent compile,
read the Console, enter Play Mode, run C# in the editor, take screenshots, and read the Unity documentation for this
project's editor version. The project side is the package `com.unity.pipeline`, pinned to **1.1.0** in
`3OclockHorror/Packages/manifest.json`; it runs a small local server inside the editor (ports 7800 to 7849) that the
CLI talks to.

Every command below takes `--project-path "D:\3OclockHorror-Fresh\3OclockHorror"`, or is run from inside
`3OclockHorror/`. Add `--json` for output a script can parse.

| To do this | Run |
|---|---|
| See whether an editor is running for the project | `unity status` |
| Start an editor with no window (about 10 s) | `unity open "<project>" --batchmode --until-ready` |
| Start an editor with a window | `unity open "<project>" --until-ready` |
| Close the editor you started | `unity close "<project>"` |
| Compile and list errors and warnings | `unity recompile --project-path "<project>"` |
| Editor state (compiling, Play Mode, unsaved scene) | `unity command editor status` |
| Console errors, with stack traces | `unity command console get --level error` |
| Open a scene | `unity command scene open --path "Assets/Alpha Test/scenes/hub.unity"` |
| Enter and leave Play Mode | `unity command editor.playmode start` and `... stop` |
| Run C# in the editor or the running game | `unity command script eval "return UnityEngine.Time.timeScale;"`, or `--file code.cs` |
| Screenshot of the Game view | `unity command capture game_view --output-path "<file>.png"` |
| Send a key or a click to the running game | `unity command runtime simulate_key --key E`, `unity command runtime simulate_pointer --x 525 --y 650` |
| List every command group, or one group's commands | `unity command`, `unity command <group>` |
| Scripting API page for editor 6000.3, as Markdown | `unity docs AudioSource.Play --content` (run inside `3OclockHorror/`) |
| Package documentation link | `unity docs --package com.unity.inputsystem --url` |
| The CLI's own guide for agents | `unity skill show`; the editor-control guide is `.cursor/skills/unity-pipeline/SKILL.md` |

**MCP.** The same tools are available as an MCP server named `unity`, registered in `.cursor/mcp.json` at the repository
root. Its editor tools appear only while an editor is running for the project; with none running it offers a single
status tool. The shell commands above do more than the MCP tools, so prefer them when you can run a shell.

**Rules for sharing one editor.** Only one Unity process can have the project open, and every agent in this folder
shares it.

- Run `unity status` before anything else. If an editor is already running, use it; do not start a second one, and do
  not run the batch-mode command below (it will fail).
- Any agent may compile, read the Console, and read editor status at any time, except while someone else is in Play Mode:
  a recompile ends their session. Check `playMode` in `unity command editor status` first, and wait if it is not `stopped`.
- Before you enter Play Mode or open a scene in the editor, take the **Unity editor** row in the locks table on the
  board. Release it when you stop.
- Close only an editor you started, and only when `playMode` is `stopped` and `sceneDirty` is `false`. An editor with a
  window that you did not start is probably the owner's: leave it open.
- Never save a scene through the CLI (`scene save`, `--save`) without the scene's lock. `script eval` can change or
  delete anything the editor can; use it to read state and to set up a test, not to edit assets.

**Do not upgrade the package.** `com.unity.pipeline` 1.2.0 does not compile on editor 6000.3.5f2
(`RuntimeHitTest.cs(104): error CS1061: 'PanelSettings' does not contain a definition for 'renderMode'`), and a package
that fails to compile stops every script in the project from compiling. `unity pipeline upgrade` and
`unity pipeline install` without `--version 1.1.0` both install the latest version. Leave the pin alone until the
editor itself is upgraded.

**Another machine or another clone.** Install the CLI with `winget install Unity.CLI` (Windows), run `unity auth login`
once, then `unity mcp configure cursor --local --project-path "<that clone>\3OclockHorror"`. `.cursor/mcp.json` holds
absolute paths for this machine; do not commit the version that command writes for a different one.

### Compile check

Say which of the two methods you used.

**Method A: an editor is running, or you start one.** Works at any time, and is the only method that works while an
editor has the project open.

```powershell
$project = "D:\3OclockHorror-Fresh\3OclockHorror"
unity status                                        # is an editor already running for this project?
unity open $project --batchmode --until-ready       # only if none is running
unity recompile --project-path $project; "EXIT=$LASTEXITCODE"
unity close $project                                # only if you started it
```

Exit code `0` means the scripts compiled; the output lists warnings only. Exit code `6` means compile errors; each one
is a row starting with `error`, with file, line, and column. Exit code `12` means no editor is running for the project.
Read `$LASTEXITCODE` straight after the command: piping the output through `Select-Object -First` loses it.
Measured 2026-12-22: 4 to 9 seconds per run; a clean run reports 61 warnings, all of them present before this plan
started, so do not use `--strict`. A deliberately broken probe script was reported as `error CS0029` with exit code 6,
and the next run after deleting it returned 0.

**Method B: batch mode, no editor running.**

Unity is installed at `D:\Unity\6000.3.5f2\Editor\Unity.exe`. Close the Unity editor first: batch mode cannot open a
project the editor already has open. On Windows, `Unity.exe` is a GUI-subsystem program, so a plain call from
PowerShell returns immediately and does **not** wait. Use `Start-Process -Wait`.

```powershell
$log = Join-Path $env:TEMP "3oh-compile.log"
if (Test-Path $log) { Remove-Item $log -Force }
$unity = "D:\Unity\6000.3.5f2\Editor\Unity.exe"
$project = "D:\3OclockHorror-Fresh\3OclockHorror"
$p = Start-Process -FilePath $unity -ArgumentList @(
  "-batchmode", "-nographics", "-quit", "-accept-apiupdate",
  "-projectPath", $project, "-logFile", $log
) -Wait -PassThru -NoNewWindow
Write-Host "EXIT=$($p.ExitCode)"
Select-String -Path $log -Pattern "error CS|Scripts have compiler errors|Exiting batchmode successfully|return code"
```

A successful compile has all of the following:

- Process exit code `0`.
- The log contains `Exiting batchmode successfully now!` and `return code 0`.
- The log contains no `error CS` and no `Scripts have compiler errors`.
- The log contains `CompileScripts:` (scripts were actually compiled, not skipped).

Measured on this machine on 2026-12-22, with `Library/` already present: first run 17 seconds (script compile 6.6 s),
second run 8 seconds (script compile 1.1 s). Both exited 0. A first run on a machine with no `Library/` reimports
every asset and takes much longer.

Limits:

- Cannot run while the editor has this project open.
- `-nographics` turns console log output off; `-logFile` is required or there is no log to read.
- `-accept-apiupdate` is required in batch mode; without it the API updater does not run and scripts can fail to compile.
- This command compiles scripts. It does not enter Play Mode and does not prove the game runs.
- Harmless lines that appeared in the successful logs: licensing-client validation noise; YAML GUID parser warnings on
  `Transparent.mat.meta` and `RoomLayout.prefab.meta`; a TextMesh Pro font message on quit. None of those are compile
  failures.

If the editor is already open, use method A.

### Runtime errors

The editor writes to `%LOCALAPPDATA%\Unity\Editor\Editor.log` (and `Editor-prev.log` for the previous session).
Search it for `Exception` after a play session. This is where the `RUNTIME` findings came from.

With an editor running, `unity command console get --level error --json` returns the same errors with stack traces and
a count, without reading the log file. Two `InvalidOperationException: Insecure connection not allowed` errors from
`AstarUpdateChecker` appear every time the editor starts (F00-12). They are not caused by game code; subtract them.

### Play Mode from the command line

An agent can run the game itself. What was tried on 2026-12-22, and how far it got:

```powershell
cd D:\3OclockHorror-Fresh\3OclockHorror
unity open . --batchmode --until-ready
unity command scene open --path "Assets/Alpha Test/scenes/Main_Menu_Alpha_(options).unity"
unity command editor.playmode start
unity command capture game_view --output-path "$env:TEMP\menu.png"
unity command script eval 'UnityEngine.GameObject.Find("Start Button").GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); return "ok";'
unity command console get --level error --json
unity command editor.playmode stop
unity close .
```

- The menu ran and rendered, with and without an editor window, and the screenshot showed it.
- Invoking the Start button's `onClick` moved the game on to the opening narration. `runtime simulate_pointer` at the
  button's screen position did not; why was not investigated. Until someone finds out, drive UI buttons through
  `onClick.Invoke()` and treat simulated clicks as unproven in this project.
- Not tried: reaching `hub`, `runtime simulate_key` for movement and `E`, or any step of the smoke test below.
- An editor started with `--batchmode` opens an empty scene, so open the scene you need first. Its Game view was
  1078 by 823, not 16:9, so judge layout only from a windowed editor with the Game view set to 16:9.
- The editor keeps running the game while it is in the background (`runInBackground: true` during Play Mode).

A task may move from `VERIFY` to `DONE` on a check made this way, as long as the work log says exactly which steps
were run and what was seen. A state set with `script eval` (for example writing a sanity value) tests the code that
reacts to it, not the way a player reaches it; say which one you did.

### Play Mode smoke test

Do this after any gameplay change, and after any change that could affect a scene load. Start from a closed editor,
open `3OclockHorror/` in Unity 6000.3.5f2, open `Main_Menu_Alpha_(options)`, and enter Play Mode. One action per
feature is listed so a regression in any feature has a chance to show up. Known defects that already throw or fail
are marked; record them, and treat any **new** exception as a failure of the change under test.

1. **F09 Scene flow.** The menu loads. Theme music plays. Click **Start Button**. `hub` loads and the menu unloads.
2. **F10 Audio.** On the menu, open Options and move the Volume slider. Known: this currently throws
   `NullReferenceException` in `AudioManager.updateVolume` (F10-01). After Start, walking indoors should play footsteps.
3. **F01 Input.** WASD or arrow keys move the player. `E` interacts. `Esc` opens the pause menu. Close it with `Esc`.
4. **F02 Rooms, doors, light.** Walk through two doors. The screen fades, the player appears in the next room, and the
   light mask is visible. Do not hold `E`: that currently shrinks the light (F02-01).
5. **F03 Inventory.** Stand at a world container and press `E`. Known: `ContainerControl` containers currently throw
   `NullReferenceException` in `Inventory.OpenInv` (F03-01). If a container UI does open, move one item.
6. **F04 Messages and notes.** Let a typewriter message play to the end, or click through it. Open a world note with
   `E` and close it. Time should pause while the note is open.
7. **F05 Clock and sanity.** The clock is visible and advances while the player is indoors. After about 4 minutes of
   indoor time the Watcher can appear; after about 8 minutes the Blind Creep can appear. Do not rely on dying as a
   smoke step: game over is currently broken (F05-01).
8. **F06 Watcher.** If the Watcher is active, enter a room with candles and confirm the Watcher can blow them out or
   drain sanity when close. If the session is too short for the Watcher to spawn, write that down.
9. **F07 Blind Creep.** If the Blind Creep is active, walk in the same room so she can hear movement. If traps are
   active (about 28 minutes of indoor time), do not treat an untested trap as a pass.
10. **F08 Puzzles.** Open one puzzle the current inventory allows (the coin table or photo wall if you can reach it)
    and close it. Solving a puzzle is not required for the smoke test.
11. **F11 UI.** With the player not standing in an interaction trigger, press `E` to open the journal, turn a page if
    you can, and close it. Confirm the pause menu still opens with `Esc`.

Then stop Play Mode, open the Console, and search `%LOCALAPPDATA%\Unity\Editor\Editor.log` for `Exception`. Write
down every exception, including the known ones, with counts.

T-002 item 3 (one recorded full smoke run, with exceptions copied into BASELINE section 6) is still waiting on a
Play Mode session. Until that run is logged, treat the list above as the procedure, not as a result.

## 7. Templates

### Task block (in a feature file, under `## Tasks`)

```markdown
### T-000 — Short imperative title
- **Priority:** P1 · **Phase:** 1 · **Findings:** F03-02, F03-05
- **Problem:** What is wrong and why it matters, in two or three sentences.
- **Files:** `A.cs`, `B.cs` (and `hub.unity` if a scene change is unavoidable)
- **Done when:** Observable conditions, not activities.
- **Verify:** How to check it, including Play Mode steps.
- **Notes:** Constraints, dependencies (`needs T-000`, `needs Q-00`), traps.
```

### Work log entry (appended at the bottom of the feature file)

```markdown
### 2026-12-22 14:30 · T-000 · handle · DONE
- **Changed:** What was done, in terms of behaviour.
- **Files:** `A.cs`, `B.cs`
- **Verified:** What was checked and how. What was not checked.
- **Follow-ups:** New tasks created (T-000), or "none".
```

### Handoff note (same place, when stopping early)

```markdown
### 2026-12-22 14:30 · T-000 · handle · INACTIVE (handoff)
- **Finished:** What is complete and safe to rely on.
- **Half done:** File by file, what state it is in. Say if the project does not compile.
- **Remaining:** The concrete next steps, in order.
- **Learned:** Anything non-obvious discovered along the way.
- **Check so far:** How to confirm that the finished part works.
```

## 8. Numbering

- Features: `F00` to `F11`. Findings: `F03-01`, `F03-02`, ... numbered within the feature.
- Tasks: `T-0xx` foundations, `T-1xx` stability, `T-2xx` audits, `T-3xx` efficiency and structure, `T-4xx` UI and UX,
  `T-5xx` release. Take the next free number in the block. Never reuse or renumber an ID.
- Owner decisions: `Q-01`, `Q-02`, ... on the board.
