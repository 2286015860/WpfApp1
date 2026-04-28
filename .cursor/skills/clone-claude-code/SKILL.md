---
name: clone-claude-code
description: Clone the Anthropics Claude Code repository with a standard git command. Use when the user asks to clone Claude Code, fetch anthropics/claude-code, or set up that repository locally.
---

# Clone Claude Code

## Purpose

Use this skill to clone the `anthropics/claude-code` repository with one reliable command.

## When To Use

- User asks to clone Claude Code.
- User provides `https://github.com/anthropics/claude-code`.
- User asks to set up the Claude Code repository locally.

## Workflow

1. Confirm the current working directory is the location where the repo should be created.
2. Run this command exactly:

```bash
git clone https://github.com/anthropics/claude-code
```

3. If the folder already exists, do not overwrite it. Tell the user and ask whether to:
   - remove the folder, or
   - clone into a different directory name.
4. After cloning, share:
   - the created folder path, and
   - the next command to enter the repo:

```bash
cd claude-code
```

## Output Expectations

- Report whether clone succeeded or failed.
- If failed, include the key error and one concrete next step.
