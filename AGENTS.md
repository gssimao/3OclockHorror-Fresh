# Instructions for agents

This repository holds **3 O'Clock Horror**, a Unity 6000.3.5f2 game. The Unity project is in `3OclockHorror/`.

All improvement work is coordinated through one shared plan in `docs/plan/`. Read it before changing anything:

1. [docs/plan/START_HERE.md](docs/plan/START_HERE.md) — **open this first.** The step-by-step procedure for a session: where everything is, how to pick, claim, do, check, record, and push one task.
2. [docs/plan/README.md](docs/plan/README.md) — the guide: roadmap, rules of engagement, Unity safety rules, templates.
3. [docs/plan/BOARD.md](docs/plan/BOARD.md) — every task, its status, and who holds it. The only place status lives.
4. The feature file linked from your task's row — evidence, files, what done means, and the work log.

## The rules in short

- **One task per agent.** Pick one `OPEN` or `INACTIVE` task from the board, in the earliest phase, at the highest priority.
- **Claim before you work.** Set the row to `IN PROGRESS` with your handle and the time, and save the board, before touching any project file.
- **Stay inside the task.** Edit only the files its block lists. Anything else you find becomes a new task row, not a drive-by fix.
- **No overlapping files.** Do not take a task whose files overlap one that is `IN PROGRESS`. Take the scene lock before editing any `.unity` file.
- **Record the result where everyone can see it.** Append a work log entry to the feature file, then set the row to `DONE`, or `VERIFY` if it still needs a Play Mode check.
- **If you have to stop, say so.** Write a handoff note in the work log and set the row to `INACTIVE` (work started but not active) so another agent can continue from that point. Never leave a task `IN PROGRESS` that nobody is working.
- **Commit and push, one task per commit.** Start the message with the task ID (`T-104: ...`). Stage files by name; never commit `Library/`, `Logs/`, or `UserSettings/`; never force-push.
- **Never separate a file from its `.meta`**, and never rename a script class or serialized field casually. See README section 5.
- **Say what you verified and what you did not.** "Compiles" is not "works".

If the user gives you a specific task directly, do it, and still record it on the board so other agents know.
