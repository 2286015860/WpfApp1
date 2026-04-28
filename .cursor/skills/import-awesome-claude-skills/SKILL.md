---
name: import-awesome-claude-skills
description: Import and adapt skills from ComposioHQ/awesome-claude-skills into Cursor skill format. Use when the user mentions awesome-claude-skills, external skill repositories, GitHub skill packs, or asks to convert a Claude skill into a Cursor skill.
---

# Import Awesome Claude Skills

## Purpose

Use this skill to turn external skills from `ComposioHQ/awesome-claude-skills` into local Cursor-ready skills with clean metadata, concise instructions, and project-safe structure.

## When To Use

- User asks to use `awesome-claude-skills`
- User provides a GitHub repo with skill folders
- User asks to "convert/import/adapt" a Claude skill to Cursor
- User wants a repeatable way to build local skills from community collections

## Workflow

1. Collect the source:
   - If a repo URL is provided, clone it locally.
   - If only rendered page text is available, extract skill names and structure from that text.
2. Pick the target:
   - Default target location is `.cursor/skills/<skill-name>/`.
   - Do not place user-created skills in `~/.cursor/skills-cursor/`.
3. Normalize each skill:
   - Keep the skill name lowercase with hyphens.
   - Write a third-person description with both WHAT and WHEN trigger terms.
   - Keep instructions practical and concise.
4. Create files:
   - Required: `SKILL.md`
   - Optional: `reference.md` when extra context is needed.
5. Verify quality:
   - `SKILL.md` stays concise (under 500 lines).
   - Terminology is consistent.
   - Any linked files are one level deep from `SKILL.md`.

## SKILL.md Template

```markdown
---
name: <lowercase-hyphenated-name>
description: <what it does>. Use when <trigger terms>.
---

# <Readable Skill Title>

## Purpose
<One short paragraph>

## When To Use
- <trigger 1>
- <trigger 2>

## Workflow
1. <step>
2. <step>

## Output Expectations
- <what good output looks like>
```

## Adaptation Rules

- Keep user-provided wording verbatim when explicitly requested.
- Remove platform-specific references that do not apply to Cursor.
- Prefer one clear default over many optional paths.
- Preserve attribution and source links in `reference.md`.

## Additional Resources

- For source extraction and mapping notes, see [reference.md](reference.md).
