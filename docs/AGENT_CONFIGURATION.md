# Agent configuration

AGENTS.md is canonical project guidance. CLAUDE.md and GEMINI.md import it;
.github/copilot-instructions.md supplies the repository entry point.
Keep filename casing exact.

Gemini CLI loads GEMINI.md and its `@AGENTS.md` import. Gemini Code Assist on
GitHub uses .gemini/config.yaml and .gemini/styleguide.md. Automatic pull-request
help, summary, and review are disabled in that separate configuration.

Repository guides apply to owned source. Vendored upstream files remain preserved
with their licenses, source history, and documented local changes.
