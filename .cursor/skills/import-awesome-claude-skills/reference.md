# Source Reference

## Upstream Repository

- URL: https://github.com/ComposioHQ/awesome-claude-skills
- Repository intent: curated Claude skill collection and resources.

## Mapping Notes For Cursor

- Treat each upstream skill folder as an input candidate, not a drop-in output.
- Convert each candidate to a Cursor-compatible `SKILL.md` with:
  - strict frontmatter (`name`, `description`)
  - explicit trigger language ("Use when ...")
  - concise workflow instructions
- Keep supporting files optional and one-level deep from `SKILL.md`.

## Minimal Conversion Checklist

1. Identify upstream skill name and objective.
2. Rewrite `description` in third person with trigger terms.
3. Keep a short, executable workflow in numbered steps.
4. Remove stale or platform-specific assumptions.
5. Validate naming and location under `.cursor/skills/`.
