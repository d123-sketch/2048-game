# Working in this repo

Instructions for AI coding agents and the people driving them. `CLAUDE.md` imports this file, so Claude Code
reads it too.

This is a 2048 game in Unity 6.6 (6000.6.9f1) with 2D URP. Setup is in [README.md](README.md).

## One-time setup per clone

Turn on the repo's git hooks:

```bash
git config core.hooksPath .githooks
```

`.githooks/pre-push` refuses any push to `main`. GitHub can't enforce branch protection on this private repo
without a paid plan, so this hook is the guard. Check whether it's on with `git config core.hooksPath`, which
should print `.githooks`. If it prints nothing, turn it on before your first push. Never bypass it with
`--no-verify`.

## Branches

- **Never commit to `main`.** All work happens on a branch, and `main` changes only through merged pull
  requests.
- Start every branch from the latest `main`:

  ```bash
  git fetch origin
  git switch -c <type>/<short-description> origin/main
  git branch --unset-upstream   # don't track main: a plain `git push` would push to it
  ```

- Name branches `<type>/<short-description>`. The types are `feature/`, `fix/`, `chore/` and `docs/`, for
  example `feature/tile-merge` or `fix/score-reset`.
- Keep one idea per branch. Unrelated changes go on their own branch.

## Commits

- Write short imperative subjects, such as "Add tile merge animation", with a body when the reason isn't obvious.
- Commit every asset with its `.meta` file. A missing or orphaned `.meta` breaks references for everyone else.
- Save scenes and prefabs in Unity before committing, and check `git status` for unexpected changes.
  Unity sometimes rewrites settings files, and those belong in their own commit.
- Never commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, or IDE and solution files. `.gitignore` already
  covers them.

## Pushing and pull requests

Push the branch and open a pull request against `main`:

```bash
git push -u origin <branch>
gh pr create --base main --fill
```

Who reviews depends on who is opening the PR. Check the GitHub account `gh` is using:

```bash
gh api user --jq .login
```

| Account | What to do |
| --- | --- |
| `Gdschaf` (Garrett) | Open the PR without requesting a reviewer. Garrett reviews his own PRs and adds Lucas when needed. |
| `d123-sketch` (Lucas) or anyone else | Open the PR and request Garrett: `gh pr create --base main --fill --reviewer Gdschaf` |

- **Agents never merge pull requests.** The human who owns the PR merges it after review.
- Describe in the PR what changed and how to test it in the editor. Mention any scene or prefab changes,
  because they're hard to review as diffs.

## Driving Unity with the Unity CLI

When the Unity CLI is installed (see the README), agents should make editor changes through it rather than by
hand-editing `.unity`, `.prefab` or `.asset` files.

- Confirm the editor is connected first: `unity status` should show this project as `ready`.
- Save the console cursor before you start (`unity command console status`). Check for errors from that cursor
  when you finish.
- Never run `console clear`, because it deletes the user's own console entries.
- If more than one editor is open, pass `--project-path` with the full path to this repo.
