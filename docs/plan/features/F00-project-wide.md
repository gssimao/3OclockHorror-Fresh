# F00 — Project-wide: repository, structure, cross-cutting cleanup

**Audit:** DONE for repository and structure (2026-12-22). Cross-cutting tasks here draw on every other feature.

This file owns no scripts. It covers the repository, project settings, packages, scenes that are not in the build,
folder layout, and cleanup work that spans several features. Numbers come from [BASELINE.md](../BASELINE.md).

## Findings

| ID | Pri | Label | Finding | Evidence |
|---|---|---|---|---|
| F00-01 | P1 | CODE | Generated editor files are tracked by git: 31 under `3OclockHorror/Logs/`, 5 under `3OclockHorror/UserSettings/`. Opening the editor dirties 30 of them, which hides real changes in `git status`. Commit `44889e9` (2026-12-22) committed those deletions, leaving 4 and 5 tracked; the folders are still not ignored, so new logs will be picked up again | `.gitignore` has no rule for either folder; `git status` at baseline |
| F00-02 | P1 | CODE | No repeatable way to check that the project compiles or runs without a person opening the editor | No test assemblies, no build script, `com.unity.test-framework` installed but unused |
| F00-03 | P2 | CODE | 40 of 196 scripts (20%) have no role in the shipped scene flow | BASELINE section 7 |
| F00-04 | P3 | CODE | 15 of 20 scenes are not in the build (about 2.3 MB), seven under a folder named `Depreciated` | BASELINE section 3 |
| F00-05 | P2 | CODE | Roughly 140 live copies of the input map in `hub`; 72 scene-wide object searches by name or type in code; 76 scripts with `Update()` | BASELINE section 4 |
| F00-06 | P3 | CODE | 145 `Debug.Log*` calls ship in gameplay code, one of them every frame | BASELINE section 4; `FiniteStateMachine.cs:48` |
| F00-07 | P3 | CODE | Near-duplicate scripts: three gear scripts, four `Turn` actions, eight one-event action classes, two cursor controllers | BASELINE section 8 |
| F00-08 | P3 | CODE | Layout: 23 scripts loose in `Assets/`; all game content under a folder named `Alpha Test`; folders `Inventory` and `Inv2` for two generations of one system; `Scripts/Test/InteractibleTrigger.cs` is used in production scenes; misspelt folder and file names (`Skull Puzlle Game Actions`, `Depreciated`, `MendTouggle`, `ButtonConttl`, `RecipieHolder`) | Folder listing |
| F00-09 | P3 | SUSPECT | Packages that may be unused: `com.unity.multiplayer.center`, `com.unity.collab-proxy`, `com.unity.connect.share`, `com.unity.postprocessing` (the project is on URP), `com.unity.ai.navigation` (movement uses A*; only `FiniteStateMachine.cs:24` touches `NavMeshAgent`), and three IDE packages | `Packages/manifest.json` |
| F00-10 | P3 | CODE | Audio is 130.8 MB of the 176.6 MB of game assets. Import settings have not been looked at | BASELINE section 2 |
| F00-11 | P3 | CODE | Player settings still say company `DefaultCompany`, version `0.2` | `ProjectSettings/ProjectSettings.asset` |
| F00-12 | P3 | RUNTIME | `AstarUpdateChecker` throws `InvalidOperationException: Insecure connection not allowed` when the editor starts. Third-party, editor only, harmless | `Editor-prev.log` |
| F00-13 | P3 | CODE | `README.md` at the repository root is two lines and does not say how to open or run the project | `README.md` |

## Tasks

### T-000 — Create the plan, the rules of engagement, and the baseline
- **Priority:** P0 · **Phase:** 0
- **Done when:** `docs/plan/` holds the guide, board, baseline, and one file per feature; `AGENTS.md` points agents to it.

### T-001 — Stop tracking generated editor files
- **Priority:** P1 · **Phase:** 0 · **Findings:** F00-01
- **Problem:** `Logs/` and `UserSettings/` are committed, so every editor session produces dozens of meaningless changes.
- **Files:** `.gitignore`; git index only (`git rm -r --cached 3OclockHorror/Logs 3OclockHorror/UserSettings`, plus `3OclockHorror/3OclockHorror.slnx` and `3OclockHorror/UpgradeLog.htm` per the note below). No file is deleted from disk.
- **Done when:** Both folders are ignored and untracked; `git status` after opening and closing the editor shows no changes under them.
- **Verify:** `git ls-files 3OclockHorror/Logs 3OclockHorror/UserSettings` prints nothing; `git check-ignore` matches a file in each.
- **Notes:** This changes the index, so it needs a commit (allowed by Q-07). Also decide whether
  `3OclockHorror/UpgradeLog.htm`, `.vsconfig`, and `3OclockHorror.slnx` should stay tracked (`*.sln` is ignored, `*.slnx` is not).

### T-002 — Establish how work is verified
- **Priority:** P1 · **Phase:** 0 · **Findings:** F00-02
- **Problem:** Agents cannot currently prove a change compiles, and "verified" means nothing without an agreed procedure.
- **Files:** `docs/plan/README.md` section 6 (documentation only). No project files.
- **Done when:** (1) A batch-mode command using `D:\Unity\6000.3.5f2\Editor\Unity.exe` that compiles the project and exits
  with a useful log has been run successfully and is written into README section 6, with its limits (it cannot run while
  the editor has the project open; first run reimports). (2) The Play Mode smoke test in README section 6 is extended to
  cover one action per feature. (3) One full smoke run has been done and its exceptions are added to BASELINE section 6.
- **Verify:** Another agent can follow README section 6 from scratch and get the same result.
- **Notes:** Item 3 needs someone who can drive the editor. If the agent cannot, finish items 1 and 2 and set `VERIFY`.

### T-003 — Write the single start-here file for new agents
- **Priority:** P1 · **Phase:** 0
- **Problem:** A new agent had to piece the working procedure together from the guide, the board, and `AGENTS.md`.
- **Files:** `docs/plan/START_HERE.md` (new), `AGENTS.md`, `docs/plan/README.md`, `docs/plan/BOARD.md`. Documentation only.
- **Done when:** One file takes an agent from a cold start to a pushed, recorded task, with every path and command it needs, and the other documents point to it.

### T-004 — Install the Unity CLI, its MCP server, and Unity documentation access for agents
- **Priority:** P1 · **Phase:** 0 · **Findings:** F00-02
- **Problem:** Agents could not drive the Unity editor or look up the API for this editor version, so every gameplay fix ended as `VERIFY` and API details came from memory.
- **Files:** `3OclockHorror/Packages/manifest.json`, `3OclockHorror/Packages/packages-lock.json`, `.cursor/mcp.json`, `.cursor/skills/unity-pipeline/` (new), `docs/plan/README.md` section 6, `docs/plan/START_HERE.md`, `docs/plan/BOARD.md`.
- **Done when:** An agent in this repository can compile, read Console errors, enter Play Mode, and read Unity documentation for editor 6000.3 from the command line or through MCP; the project still compiles; README section 6 and START_HERE say how, and what the limits are.
- **Notes:** Requested by the owner. Uses Unity's official CLI rather than a community MCP server.

### T-303 — Remove per-frame waste in the most common components
- **Priority:** P2 · **Phase:** 3 · **Findings:** F00-05, F02-04, F02-09, F03-08, F05-07, F07-05
- **Problem:** A few scripts with many instances do work every frame, or heavy work at load, that is not needed.
- **Files:** `roomCntrl.cs` (53 instances run `Update`), `ContainerControl.cs` (16 poll distance and input), `FlickLight.cs` (35 write one
  material), `connectedPatrolPoint.cs` (353 run a tag search at start), `clockCntrl.cs` (`GetComponent` and `SetActive` every frame),
  `invBlinkController.cs` (15 count a list every frame).
- **Done when:** Each listed script does no per-frame work when nothing has changed, behaviour is identical, and the before and after are recorded in the log.
- **Verify:** Unity Profiler capture in `hub` before and after, same spot, 10 seconds. Record scripts' total ms per frame.
- **Notes:** Do after T-301 (shared input) and after the phase 1 fixes in the same files. Split by file if several agents want to help.

### T-304 — Replace object lookups by name and type
- **Priority:** P2 · **Phase:** 3 · **Findings:** F00-05, F02-03, F09-03, F09-04, F10-09
- **Problem:** 31 `GameObject.Find("...")` and 41 `FindObjectOfType` calls tie the code to object names and make scenes fail when opened on their own.
- **Files:** The 16 and 38 files listed by searching for those calls. Start with `"Player2"` (6), `"BeartrapPuzzle"` (4), `"TransitionPanel"` (4), `"EndScreenController"` (3), `"Listener"` (3), and `FindObjectOfType<AudioManager>()` (36 calls in 34 scripts).
- **Done when:** No gameplay script finds another object by string name; shared services are reached through one documented access point each.
- **Verify:** Search shows zero `GameObject.Find(` in project code; smoke test passes; each build scene opens alone in the editor without exceptions.
- **Notes:** Needs T-302 (audio access point) first. Inspector references need scene edits: take the scene lock.

### T-305 — Logging cleanup
- **Priority:** P3 · **Phase:** 3 · **Findings:** F00-06
- **Files:** The 62 files with `Debug.Log*`.
- **Done when:** No log call runs every frame; remaining logs are warnings or errors that report a real fault, with a message that names the object.
- **Notes:** The per-frame log in `FiniteStateMachine.cs:48` is fixed earlier by T-106.

### T-306 — Delete scripts that nothing uses
- **Priority:** P2 · **Phase:** 3 · **Findings:** F00-03
- **Files:** The candidates in BASELINE section 7, groups A to C (33 scripts), with their `.meta` files. Group D waits for Q-03. `BackImage` and `Combination` wait for Q-06.
- **Done when:** Each deleted script was re-checked by GUID and by class name on the day it was deleted, the project compiles, and the log lists every file removed.
- **Verify:** Compile check; open every build scene and confirm no "missing script" components.
- **Notes:** README section 5 rule 3. Delete in small groups so a mistake is easy to revert. T-218
  re-checked the F08 subset on 2026-12-23: `riddleOpener`, `mover`, `PhotoPuzzle`, `photoTracker`,
  and `LockUnlock` still have no attachment; `FrontDoorPuzzle` and `EnterTheHouse` only in disabled
  `StartScene`; `BackImage` and `Combination` only in the amulet test scene. Repeat the GUID check
  on the day of deletion. Do not delete group D or the amulet scripts until Q-03 and Q-06.

### T-307 — Remove or archive scenes that are not in the build
- **Priority:** P3 · **Phase:** 3 · **Findings:** F00-04
- **Files:** `Alpha Test/scenes/Test Scenes/**`.
- **Done when:** The owner has said which test scenes to keep (some may be useful puzzle test beds); the rest are deleted with their `.meta` files.
- **Notes:** `BLOCKED` until the owner answers Q-03 and Q-06, since `StartScene` and the Amulet scene are part of those questions. T-218 recorded `StartScene` front-door wiring and `Amulet Scene` star wiring. Keep or cut those scenes with the owner answers; do not treat the YAML notes as a decision.

### T-310 — Merge near-duplicate scripts
- **Priority:** P3 · **Phase:** 3 · **Findings:** F00-07
- **Files:** `RotationBigGear.cs`, `RotationMedGear.cs`, `RotationSmallGear.cs`; `Turn1GA.cs` to `Turn4GA.cs`; `CursorController.cs`, `CursorControl.cs`.
- **Done when:** One parameterised script replaces each group and every scene object that used the old scripts works as before.
- **Notes:** Replacing a component type on scene objects loses its serialized values. Plan the scene edit, take the scene lock, and do this only after the F08 audit (T-208).

### T-311 — Project layout and naming
- **Priority:** P3 · **Phase:** 3 · **Findings:** F00-08
- **Done when:** Scripts are grouped by feature (the F01 to F11 split is a ready-made layout), no scripts are loose in `Assets/`, and folder names are spelt correctly.
- **Notes:** Moving files with their `.meta` is safe; renaming classes is not (README section 5 rule 2). Do this last in phase 3, when no other task is in progress, because it touches every path in this plan. Update the scope tables in all feature files in the same task.

### T-312 — Package audit
- **Priority:** P3 · **Phase:** 3 · **Findings:** F00-09
- **Files:** `3OclockHorror/Packages/manifest.json`, `packages-lock.json`.
- **Done when:** Each package in F00-09 is either shown to be used or removed, and the project compiles and plays.

### T-313 — Asset import audit
- **Priority:** P3 · **Phase:** 3 · **Findings:** F00-10
- **Done when:** Audio clips have load type and compression suited to their use (music streamed, short effects decompressed), sprite import sizes are justified, and the build size before and after is recorded.

### T-501 — Build and player settings
- **Priority:** P2 · **Phase:** 5 · **Findings:** F00-11, F00-13
- **Notes:** Outline only. Company and product name, version, icon, target platforms (Q-05), scene list (Q-03), root `README.md`.

### T-502 — Full QA pass
- **Priority:** P1 · **Phase:** 5
- **Notes:** Outline only. Play all three endings and the game-over path from the main menu in a build, with the log open.

### T-503 — Propose the Steam achievement list and where each one unlocks
- **Priority:** P2 · **Phase:** 5
- **Problem:** The owner wants Steam achievements (requested 2026-12-23). There is no list of achievements, and nothing in the code marks the moments they would unlock.
- **Files:** `docs/plan/reference/steam-achievements.md` (new). Documentation only; no project file.
- **Done when:** The file holds a table with one row per proposed achievement: an API name (`ACH_...`), the display name, the description, whether it is hidden, the exact unlock condition, and the `File.cs:line` where that condition becomes true in the code today. It covers at least the three endings, each puzzle, and the game-over paths, and says which proposed achievements cannot be detected without new code. The owner has approved or edited the list.
- **Verify:** Every cited line was re-read against the source. Each unlock point is reached in the shipped scene flow, not only in a scene that is out of the build.
- **Notes:** Read F08 (puzzles) and F09 (endings) first. Do not propose achievements for content that Q-03 or Q-06 may cut. The wording is player-facing text, so the owner decides it; offer a default for each. End the task as `VERIFY` until the owner has approved the list.

### T-504 — Integrate Steamworks and unlock the achievements
- **Priority:** P2 · **Phase:** 5
- **Problem:** The project has no Steam integration: no Steamworks package, no `steam_appid.txt`, and no code that mentions Steam (checked 2026-12-23).
- **Files:** To be fixed when the task is claimed, from the T-503 table: the package manifest or a plugin folder for the Steamworks wrapper, one new script that owns Steam start-up and achievement unlocking, and the scripts T-503 names as unlock points. List them here before starting and check for overlap.
- **Done when:** The game starts Steam once and keeps it across scene loads; each approved achievement unlocks at its condition and is stored; the game still runs, with no exception, when Steam is not running or the build is not from Steam; nothing about Steam runs per frame beyond the callback pump the wrapper needs.
- **Verify:** With the Steam client running and the real App ID, trigger each achievement and see it in the Steam overlay; reset and repeat once. Then start the game with Steam closed and play to an ending with a clean Console.
- **Notes:** Needs T-503 approved and Q-09 (the App ID, and the achievements entered and published on the Steamworks site under the same API names). Choose the wrapper in this task and say why; look up its current install steps and API instead of relying on memory. Keep every Steam call behind one class so the rest of the game calls something like `Achievements.Unlock(id)` and never the Steam API directly. Do this after the phase 1 fixes to the endings and game over (F09, F05), or the unlock points will move. Touches the same settings as T-501; do not run the two at once.

## Work log

### 2026-12-22 15:45 · T-000 · planning-session · DONE
- **Changed:** Created `docs/plan/` (guide, board, baseline, twelve feature files) and `AGENTS.md` at the repository root.
- **Files:** Documentation only. No project file was modified.
- **Verified:** Every number in BASELINE was produced by a script run against commit `55dc47a`; every cited line was
  checked against the source. Scope tables were checked so that each of the 196 scripts belongs to exactly one feature.
  Nothing was run in Unity; `RUNTIME` findings come from an existing editor log.
- **Follow-ups:** All tasks on the board.

### 2026-12-22 18:15 · T-003 · planning-session · DONE
- **Changed:** Added `docs/plan/START_HERE.md`, the step-by-step procedure for one agent session: where everything is, how to pick, claim, do, check, record, and push one task, how to hand over, when to ask the owner, and what to report. `AGENTS.md`, the guide, and the board now point to it first.
- **Files:** `docs/plan/START_HERE.md`, `AGENTS.md`, `docs/plan/README.md`, `docs/plan/BOARD.md`. Documentation only.
- **Verified:** Every link and every path named in the file exists on this machine. The claim, commit, and push commands are the ones used to publish this task. Not verified: no other agent has yet followed the file from a cold start.
- **Follow-ups:** none.

### 2026-12-22 18:20 · T-001 · opus-r7m2 · DONE
- **Changed:** Git no longer tracks or picks up editor-generated files. `.gitignore` now ignores `3OclockHorror/Logs/` and `3OclockHorror/UserSettings/` (anchored to the Unity project root, like the existing `Library/` rule, so the sprite folder `Assets/.../First Floor/Library/` is unaffected), plus `*.slnx` and `UpgradeLog*.htm`. The 9 remaining tracked files under `Logs/` (4) and `UserSettings/` (5) were removed from the index. On the note's open question: `3OclockHorror.slnx` is regenerated by Unity's IDE package exactly like the already-ignored `*.sln` and only lists `.csproj` files that are ignored, so it was untracked and ignored; `UpgradeLog.htm` is a Visual Studio project-upgrade report, so it was untracked and ignored; `.vsconfig` stays tracked because it tells Visual Studio to install the game-development workload.
- **Files:** `.gitignore`; index only for `3OclockHorror/Logs/**`, `3OclockHorror/UserSettings/**`, `3OclockHorror/3OclockHorror.slnx`, `3OclockHorror/UpgradeLog.htm`. Every file is still on disk.
- **Verified:** `git ls-files 3OclockHorror/Logs 3OclockHorror/UserSettings` prints nothing. `git check-ignore -v` matches a file in each folder and both untracked files to the new rules, and does not match `.vsconfig` or a sprite under `First Floor/Library/`. Writing a new file into `Logs/` and `UserSettings/` produced no `git status` output. Not done: opening and closing the Unity editor itself; the probe files stand in for that, and since both folders are wholly ignored and untracked, editor writes there cannot show up.
- **Follow-ups:** none. Note for other clones: pulling this commit deletes the 11 untracked files from that clone's disk (git removes files a pulled commit stops tracking, if they were unmodified). That is harmless: Unity recreates `Logs/` and `UserSettings/` on the next editor start (window layout and editor preferences reset to defaults), and the `.slnx` is regenerated when scripts are opened from the editor.
- **Commit attribution:** Two other agents (T-002, T-203) were committing from this same working folder at the same moment. The index removals for this task were staged when `grok-k7p2` committed, so they landed in commit `5dbb151` ("T-002: claim"), not in `c34c02e` (this task's commit, which holds `.gitignore`, the log, and the board). The end state on `main` is correct; history was not rewritten. See Q-08.

### 2026-12-22 18:16 · T-002 · grok-k7p2 · VERIFY
- **Changed:** README section 6 now records a tested batch-mode compile command, how to read success from the log, the
  limits of that command, and a Play Mode smoke test with one action per feature (F01–F11). No project file was edited.
- **Files:** `docs/plan/README.md`, `docs/plan/BOARD.md`, `docs/plan/features/F00-project-wide.md`.
- **Verified:** Ran the documented command twice with the editor closed. Both runs exited 0. First run: 17 s, log 36,255
  bytes, `CompileScripts: 6618.297ms`, `Exiting batchmode successfully now!`, return code 0, no `error CS`. Second run:
  8 s, `CompileScripts: 1106.498ms`, same success lines. Re-read README section 6 against those logs. Not verified:
  Play Mode smoke run (item 3). BASELINE section 6 was not updated.
- **To verify:** Open the project in the editor, follow the Play Mode smoke test in README section 6 from the main menu
  through one action per feature, then search the editor log for `Exception` and copy the counts into BASELINE section 6.
  After that, T-002 can move from `VERIFY` to `DONE`.
- **Follow-ups:** none. Claim commit `5dbb151` also contained T-001's already-staged index removals because this working
  folder is shared; see T-001's log and Q-08. Later commits for this task name paths explicitly.

### 2026-12-22 18:48 · T-004 · planning-session · DONE
- **Changed:** Agents can now drive the Unity editor and read Unity's documentation from the command line. Installed
  Unity's official CLI (`unity` 1.4.0, through `winget install Unity.CLI`, signed in to the owner's Unity account) and
  added the package `com.unity.pipeline` 1.1.0 to the project, which is the editor-side server the CLI talks to.
  Registered the CLI's MCP server as `unity` in `.cursor/mcp.json`, next to the existing `godot` entry, which was left
  as it was. Added Unity's editor-control guide for agents at `.cursor/skills/unity-pipeline/`. README section 6 now
  has the command table, the rules for sharing one editor, a second compile method (`unity recompile`), and how far
  Play Mode from the command line was taken; START_HERE sections 1, 2, 6, and 10 point to it. The board's locks table
  has a new **Unity editor** row.
- **Files:** `3OclockHorror/Packages/manifest.json`, `3OclockHorror/Packages/packages-lock.json`, `.cursor/mcp.json`,
  `.cursor/skills/unity-pipeline/SKILL.md` and `SECURITY.md`, `docs/plan/README.md`, `docs/plan/START_HERE.md`,
  `docs/plan/BOARD.md`, `docs/plan/features/F11-ui-ux.md` (one finding). No script, scene, prefab, or asset was changed.
  Outside the repository: the CLI itself, and a `unity` entry in the owner's user-level `C:\Users\gsall\.cursor\mcp.json`.
- **Verified:**
  - Compile, batch mode (README method B) with the package at 1.1.0: exit 0 in 42 s, `CompileScripts: 13031.523ms`,
    `Exiting batchmode successfully now!`, no `error CS`.
  - Compile, `unity recompile` against a running editor: exit 0 with 61 warnings and no errors. With a deliberately
    broken probe script in `Assets/` it reported `error CS0029` on the right line and exited 6; after the probe and its
    `.meta` were deleted it exited 0 again. With no editor running it exits 12.
  - Editor control, with a window and with `--batchmode`: `editor status`, `console get --level error`, `scene open`,
    `editor.playmode start` and `stop`, `script eval`, `capture game_view`. The main menu ran in Play Mode and the
    screenshot showed it. Invoking the Start button's `onClick` through `script eval` moved the game to the opening
    narration. The scene was not dirty afterwards and `git status` showed no project file changed.
  - Documentation: `unity docs SceneManager.LoadSceneAsync --content` and `unity docs AudioSource.Play --content`
    returned the 6000.3 scripting reference as Markdown; `unity docs --package com.unity.inputsystem --url` returned
    the 1.17 manual link.
  - MCP: a direct handshake with `unity mcp --tool-groups --project-path ...` returned server `unity-mcp 1.4.0` and 42
    tools while an editor was running. In this agent session the `unity` server connected and its status tool
    reported the editor as connected.
- **Not verified:**
  - Calling an editor tool through MCP from inside an agent session. The tool list in this session did not refresh
    after the editor connected, so only the status tool was called that way. The shell commands were used instead.
  - `runtime simulate_pointer`: a simulated click at the Start button's screen position did nothing. Cause not looked
    into. `runtime simulate_key` was not tried.
  - Anything past the opening narration: `hub` was not reached, and no step of the README smoke test was run. T-002
    item 3 is still open, but an agent can now attempt it.
  - Another machine, another clone, or an agent client that does not read `.cursor/mcp.json`.
- **What went wrong:**
  - The first install took the latest package, 1.2.0, which does not compile on editor 6000.3.5f2
    (`RuntimeHitTest.cs(104,26): error CS1061` and `(104,40): error CS0122`). From about 18:26 to 18:37 the project in
    this folder did not compile. Any compile check another agent ran in that window would have failed for this reason
    and not because of its own change. The other compile logs in `%TEMP%` (`3oh-compile.log` 18:22, `-t103` 18:18,
    `-t102` 18:24) are all from before it. Replaced with 1.1.0 and recorded the pin in README section 6 and START_HERE
    section 10.
  - The editor was open for this task from about 18:38 to 18:46, in three sessions. Batch-mode compile checks by other
    agents would have failed during those minutes.
  - Claim commit `c771ad2` ("T-004: claim") carries T-105's board status change and not this task's row, which went
    out in `d71a587` ("T-105: ..."). Same cause as Q-08: one shared folder. The board content on `main` was correct
    throughout. This task's final commit names its paths.
- **Learned:**
  - `Get-Process Unity` also matches the CLI (`unity.exe mcp`). To find real editors, use `unity status`, or filter
    processes by `ExecutablePath -like 'D:\Unity\*'`.
  - After a failed batch compile a `dotnet.exe` child of Unity can stay alive and make `Start-Process -Wait` hang.
  - `unity docs` has no `--project-path`; run it from inside `3OclockHorror/` or pass `--editor-version 6000.3`.
  - An editor started with `--batchmode` opens an empty scene and a Game view of 1078 by 823.
  - The CLI's usage data collection is off (`unity analytics status`: `optedIn false`).
- **Considered and not installed:** community MCP servers for Unity (CoplayDev/unity-mcp, IvanMurzak/Unity-MCP,
  CoderGamester/mcp-unity) and third-party documentation servers (Context7, Codeturion/unity-api-mcp). The official CLI
  covers both jobs with one package and no extra runtime. Unity's own in-editor MCP (`com.unity.ai.assistant`) is
  deprecated in favour of the CLI.
- **Follow-ups:** none added as tasks. F11-11 added (opening narration looked clipped in a headless capture; `SUSPECT`).
  Worth the owner's attention: the six tasks now in `VERIFY` could be checked by an agent using README section 6.
