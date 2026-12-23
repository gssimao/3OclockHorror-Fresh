# Start here — instructions for an agent joining this project

You are joining a shared effort to clean up, stabilise, and finish **3 O'Clock Horror**, a 2D top-down horror game made
in Unity. The game is mostly built but has defects, duplicated systems, and unused code. The work is organised as a list
of small tasks that agents take one at a time.

Other agents work on this project at other times, and sometimes at the same time. None of them can see your conversation,
and you cannot see theirs. The only thing you share is this repository. That is why so much of what follows is about
writing things down: what you took, what you changed, what you checked, and where you stopped. An agent that does good
work but leaves no record has made the next agent's job harder.

**Your job in one session:** take one task from the board, do it completely, record the result, commit, and push.
Then report to the person who launched you and stop, unless they told you to keep going.

This file is the working procedure. The full rules and the reasons behind them are in [README.md](README.md). If the two
ever disagree, README wins; say so in your report so it can be fixed.

## 1. Where everything is

All paths below are relative to the repository root unless they start with a drive letter.

| What | Where |
|---|---|
| Repository on this machine | `D:\3OclockHorror-Fresh` (if you are in another clone or a cloud checkout, use that root instead) |
| Repository on GitHub | `https://github.com/gssimao/3OclockHorror-Fresh`, branch `main` |
| **Plan folder** | `docs/plan/` |
| Task board: every task, its status, its owner | `docs/plan/BOARD.md` |
| Guide: rules, Unity safety, evidence, templates | `docs/plan/README.md` |
| Measured facts about the project | `docs/plan/BASELINE.md` |
| One file per feature: scope, findings, task details, work log | `docs/plan/features/F00-…` to `F11-…` |
| Unity project | `3OclockHorror/` |
| Game scripts | `3OclockHorror/Assets/Alpha Test/Scripts/`, plus 23 loose scripts in `3OclockHorror/Assets/` |
| Scenes | `3OclockHorror/Assets/Alpha Test/scenes/` (the whole mansion is `hub.unity`) |
| Unity editor | `D:\Unity\6000.3.5f2\Editor\Unity.exe` (version 6000.3.5f2) |
| Unity editor log | `%LOCALAPPDATA%\Unity\Editor\Editor.log`, and `Editor-prev.log` for the session before |
| Unity CLI: compile, Console, Play Mode, screenshots, Unity docs | `unity` on the command line; commands and rules in README section 6 |
| Unity MCP server | `unity`, registered in `.cursor/mcp.json`; same tools as the CLI, fewer of them |
| Guide to driving the editor from the CLI | `.cursor/skills/unity-pipeline/SKILL.md` |

Script file names are unique in this project. When a finding cites `SanityManager.cs:213`, search for the file by name.

## 2. Before you touch anything

1. **Sync.** Run `git fetch origin` and `git status -sb`. If you are behind, run `git pull --rebase --autostash origin main`.
2. **Read** this file to the end, then `docs/plan/README.md` sections 4 to 6, then all of `docs/plan/BOARD.md`.
3. **Choose a handle** for this session: the name you were launched with, or `<model>-<4 random characters>`, for example
   `opus-k3f9`. Use the same handle everywhere.
4. **Know what you can check.** Run `unity --version`. If it answers, you can compile the project, read the Console,
   and run the game in Play Mode from the command line (README section 6). If it does not, you can still work, but it
   changes how you finish: a code change you could not run ends as `VERIFY`, not `DONE`, with the test steps written
   down for someone who can.
5. **Look things up instead of remembering them.** Unity's API changes between versions. From inside `3OclockHorror/`,
   `unity docs <Class.Member> --content` prints the scripting reference page for this project's editor version.

If the working folder has changes that are not yours (another agent may be working in it, and the Unity editor rewrites
files under `Logs/` and `UserSettings/`), leave them alone. Do not reset, stash, check out, or commit them.

## 3. Pick one task

- If the person who launched you named a task, take that one, as long as it is `OPEN` or `INACTIVE`.
- If they asked for work that is not on the board, add it first: a row in the right phase block with the next free
  number, and a task block in the feature file (template in README section 7). Then treat it like any other task.
- Otherwise follow the **Start here** list at the top of the board. After that: earliest phase first, then highest
  priority (`P0` before `P1` before `P2` before `P3`).

Skip a task if any of these is true:

- Its status is `IN PROGRESS`, `BLOCKED`, `VERIFY`, or `DONE`. (An `IN PROGRESS` row whose `Updated` time is more than
  24 hours old is abandoned: see README section 4.7 for how to take it over.)
- Its `Files` list overlaps the `Files` list of any task that is `IN PROGRESS`. Open the feature files and compare.
- It needs a scene file whose lock on the board is held by someone else.
- Its notes say it needs another task or an owner answer (`Q-` row) that is not done yet.

An `INACTIVE` task is work someone started and had to leave. It is free to take. Read its handoff note at the bottom of
the feature file first and continue from where it stops.

Audit tasks (`T-2xx`) only read project files and write documentation, so they never conflict with each other.
They are the safe choice when several agents are working at once or when you cannot run Unity.

If nothing is available, do not invent work. Report that, and say what is blocking the remaining tasks.

## 4. Claim it before you work

Other agents decide what to take by reading the board on GitHub, so your claim has to be there before you start.

1. In `docs/plan/BOARD.md`, on your task's row, set `Status` to `IN PROGRESS`, `Owner` to your handle, and `Updated` to
   the current local time as `YYYY-MM-DD HH:MM`. Change nothing else in the file.
2. If the task edits a scene, prefab, or asset file, fill in the matching row of the **Scene locks** table too.
3. Publish the claim by itself:

   ```
   git add docs/plan/BOARD.md
   git commit -m "T-123: claim"
   git push origin main
   ```

4. If the push is rejected, someone pushed first. Run `git pull --rebase --autostash origin main` and look at the board
   again. If your task now shows another owner, take your claim back out and pick a different task. Otherwise push again.

Never force-push.

## 5. Do the work

Open the feature file linked from your row and read your task block: **Problem**, **Files**, **Done when**, **Verify**,
**Notes**. Read the findings it lists. Then work according to the kind of task.

### Audit tasks (`T-2xx`, `T-401`)

The goal is that the next agent can understand the feature, and fix it, from the feature file alone.

- Read every script in the feature's scope table from top to bottom. Do not skim and do not infer behaviour from names.
- Check how each script is used in the scenes: find its GUID in the `.meta` file and search the `.unity` and `.prefab`
  files for it (method in BASELINE section 7). Many defects in this project live in the Inspector wiring, not the code.
- Rewrite the "How it works today" section so it is complete and correct.
- Add findings to the table with the next free number, a priority, a label (`RUNTIME`, `CODE`, or `SUSPECT`), and
  `File.cs:line` evidence. Re-check the findings that are already there and correct any that are wrong.
- For each group of findings that should be fixed together, add a task: a block in the feature file and a row on the
  board in the right phase. Keep each task small enough for one agent in one session, with a short list of files.
- Set `Audit: DONE` at the top of the feature file and in the Features table on the board.
- Do not edit any file under `3OclockHorror/` during an audit, however obvious the fix looks. Write the task instead.

### Fix tasks (`T-1xx`)

- Re-read the cited code before changing it. Line numbers drift, and a finding may already be fixed or may be wrong.
- If the finding is labelled `SUSPECT`, confirm or dismiss it first and write down which. If you cannot run the game to
  confirm it, say so, and do not write a fix for a problem you could not confirm unless the task block says to.
- Make the smallest change that meets **Done when**. Edit only the files the task lists. If you need another file, add it
  to the task's `Files` line first and re-check for overlap with tasks in progress.
- Do not change anything a player would notice that the task did not ask for: timings, distances, damage, wording,
  difficulty. If the right fix needs such a change, that is a question for the owner (section 9).
- Prefer a code change to a scene change. If the scene must change, hold its lock and list every object you edited.

### Cleanup and structure tasks (`T-3xx`)

- Behaviour must be identical before and after. Say in your log how you know.
- Before deleting a script, prove nothing uses it on the day you delete it: search every `.unity`, `.prefab`, `.asset`,
  and `.controller` for its GUID, then search the code for its class name. Delete the `.cs` and its `.meta` together.
- Work in small groups so that a mistake is easy to find and revert.

### Anything you notice that is outside your task

Do not fix it. Add a finding and a new task row, then carry on. This keeps two agents from editing the same file and
keeps each commit about one thing.

## 6. Check your work

Be exact about what you checked. Saying "fixed" when you mean "I changed the code and it looks right" wastes the next
person's time.

- **Compile check.** README section 6 has two tested methods. Run `unity status` first: if an editor is running for the
  project, use `unity recompile --project-path "D:\3OclockHorror-Fresh\3OclockHorror"` (exit code 0 is a clean
  compile, 6 is compile errors). If none is running, start one with `--batchmode` or use the batch-mode command.
  If you could not compile, say so plainly.
- **Play Mode.** The Unity CLI can enter Play Mode, run C# against the running game, read Console errors, and take
  screenshots (README section 6, "Play Mode from the command line"). Take the **Unity editor** lock on the board
  first. Do the steps under **Verify** in your task block as far as you can drive them, and say exactly which steps
  you ran and which you could not.
- **Share the editor.** Only one Unity process can have the project open. Do not start a second one, do not recompile
  while another agent is in Play Mode, and close only an editor you started. The rules are in README section 6.
- **If you cannot run it**, the task ends as `VERIFY`. Write the exact steps a person should take and what they should see.
- **Documentation tasks** are checked by re-reading the source against what you wrote. Every number should come from
  something you ran or counted, not from memory.

## 7. Record it and publish it

1. **Work log.** Append an entry at the bottom of the feature file:

   ```markdown
   ### 2026-12-22 14:30 · T-123 · your-handle · DONE
   - **Changed:** What is different now, described as behaviour.
   - **Files:** `A.cs`, `B.cs`
   - **Verified:** What you checked and how. What you did not check.
   - **Follow-ups:** New tasks you added (T-456), or "none".
   ```

   Use `VERIFY` in the heading instead of `DONE` if it still needs a Play Mode check, and add a **To verify** line with the steps.
2. **Board.** Set your row to `DONE` or `VERIFY`, update the time, keep your handle in `Owner`. Release any scene lock.
   Add rows for new tasks and new owner questions.
3. **Commit and push.** Stage files by name. Never use `git add -A` or `git add .`, and never commit anything under
   `Library/`, `Logs/`, or `UserSettings/`.

   ```
   git add docs/plan/BOARD.md docs/plan/features/F05-clock-sanity-effects.md "3OclockHorror/Assets/Alpha Test/Scripts/SanityManager.cs"
   git commit -m "T-123: Short description of what changed"
   git push origin main
   ```

   One task per commit. If the push is rejected, run `git pull --rebase --autostash origin main` and push again.
4. Confirm it landed: `git status -sb` should show `main...origin/main` with nothing ahead.

## 8. If you have to stop before the task is done

This will happen: you run out of room, hit an error you cannot solve, or are told to stop. Handing over cleanly is part of the job.

1. Leave the project compiling if you can. If you cannot, say exactly what is broken.
2. Append a handoff note to the feature file's work log:

   ```markdown
   ### 2026-12-22 14:30 · T-123 · your-handle · INACTIVE (handoff)
   - **Finished:** What is complete and safe to rely on.
   - **Half done:** File by file, the state it is in. Say if the project does not compile.
   - **Remaining:** The next steps, in order.
   - **Learned:** Anything that was not obvious and cost you time.
   - **Check so far:** How to confirm that the finished part works.
   ```

3. Set the board row to `INACTIVE` (work started but not active), update the time, keep your handle, release any scene lock.
4. Commit and push your partial work together with the note, as in section 7. Use the message `T-123: handoff, <what is done>`.

Never leave a row `IN PROGRESS` when you are no longer working on it. Nobody else will touch it for 24 hours.

## 9. When to ask instead of deciding

Stop and raise it, rather than choosing yourself, when:

- The fix would change what the player experiences and the task did not ask for that.
- The task block and the code disagree in a way that changes what "done" means.
- You would need to delete or overwrite something you cannot recreate, or rewrite history in git.
- The same file is being edited by someone else and you cannot tell who.

To raise it: add a row to the **Owner decisions** table on the board with the question, why it matters, and what you
would do by default. If your task cannot continue without the answer, set it to `BLOCKED`, write a handoff note, and push.
If the person who launched you is there to answer, ask them directly as well.

## 10. Things that cause silent damage in Unity

Full list and reasons in README section 5. The ones that matter most:

- A script or asset and its `.meta` file always move, rename, and delete together. Never let a `.meta` be regenerated:
  its GUID is how every scene refers to that file.
- Do not rename a script class, its file, or a serialized field without reading README section 5 rule 2. Every Inspector
  value for it can be lost without any error.
- Do not edit `UniversalControls.cs` by hand; it is generated from `UniversalControls.inputactions`.
- Leave `AstarPathfindingProject/`, `LeanTween/`, `TextMesh Pro/`, `Library/`, `Logs/`, and `UserSettings/` alone.
- Do not upgrade `com.unity.pipeline` past 1.1.0 (`unity pipeline upgrade`). Version 1.2.0 does not compile on this
  editor, and a package that does not compile stops every script in the project from compiling.
- Do not hand-edit a scene file while the Unity editor may have it open with unsaved changes.
- `Item` and FSM state assets store values written during play. Do not commit asset changes that only came from playing the game.

## 11. What to tell the person who launched you

When you finish or stop, your last message should let them act without opening the files. Lead with the outcome.

- The task ID and title, and the status you left it in: `DONE`, `VERIFY`, `INACTIVE`, or `BLOCKED`.
- What is different now, in a sentence or two.
- What you verified and how, and what you could not verify.
- Anything they need to do: Play Mode steps for a `VERIFY` task, or a question waiting in the Owner decisions table.
- New tasks you added to the board.
- The commit you pushed, and confirmation that the push succeeded.

Then stop. Take another task only if they asked you to continue; if they did, start again from section 2.
