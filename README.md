# 2048

A 2048 game built in Unity.

## Prerequisites

- [Unity Hub](https://unity.com/download)
- Unity Editor **6000.6.9f1** (Unity 6.6). Install it from Unity Hub. The project's version is pinned in
  `ProjectSettings/ProjectVersion.txt`, and opening it with a different editor upgrades or downgrades the
  project.
- Git, plus the [GitHub CLI](https://cli.github.com) (`gh`) for opening pull requests

After cloning, turn on the repo's git hooks. They block accidental pushes to `main`:

```bash
git config core.hooksPath .githooks
```

Open the project from Unity Hub (**Add → Add project from disk**, then pick the repo folder). The first open
rebuilds `Library/`, which takes a few minutes.

## Using an AI coding agent with the Unity CLI

Agents such as Claude Code, Codex or Copilot can drive the open Unity Editor through the
[Unity CLI](https://docs.unity.com/en-us/unity-cli). That includes editing scenes and GameObjects, running C# in
the editor, entering Play mode, taking screenshots and reading the console. The editor side is the
`com.unity.pipeline` package, which is already in this project.

### 1. Install the Unity CLI

macOS / Linux:

```bash
curl -fsSL https://unity.com/install.sh | bash
```

Windows (PowerShell):

```powershell
irm https://unity.com/install.ps1 | iex
```

Open a new terminal, then check it:

```bash
unity --version
```

The installer also offers to install Unity's agent skills into any coding agents it finds.

### 2. Set up your agent

Install the Unity plugin and skills for the agent you use:

```bash
unity setup claude     # Claude Code
unity setup codex      # Codex
unity setup copilot    # GitHub Copilot
unity setup all        # every agent found on this machine
```

The skills teach the agent how to use the CLI. Agents that can run shell commands should use `unity` commands
directly. The MCP server (`unity mcp configure <client>`) is only needed for clients that have no shell.

### 3. Open the project and connect

The CLI talks to a **running** editor, so keep the project open in Unity while the agent works. Then check the
connection:

```bash
unity status
```

You should see this project with state `ready`. Try a harmless command:

```bash
unity command console status
```

### Troubleshooting

- **`unity status` shows nothing.** The project isn't open, or the editor is still importing. Wait for it to
  finish loading.
- **Commands can't connect after a code change.** Compile errors put the editor in Safe Mode, where the
  pipeline package doesn't load. `unity status` lists the errors. Fix them and the editor reconnects.
- **More than one editor open.** Pass `--project-path <path to this repo>` so the CLI targets the right one.
- **The CLI is out of date.** Run `unity self-update --check`, and then `unity self-update`.

## Contributing

See [AGENTS.md](AGENTS.md) for the branch and pull request workflow. It applies to people and AI agents alike.
