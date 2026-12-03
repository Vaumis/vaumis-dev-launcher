# Upstream reuse

- [OpenAI Codex](https://github.com/openai/codex): use installed official commands; do not reimplement provider auth.
- [Claude Code](https://github.com/anthropics/claude-code): use official client and network settings; do not redistribute proprietary code.
- [.NET runtime](https://github.com/dotnet/runtime): use platform network and process APIs.
- [CliWrap](https://github.com/Tyrrrz/CliWrap) and [Polly](https://github.com/App-vNext/Polly): candidates for process lifecycle and bounded resilience; not integrated. Review terms and dependencies before adoption.
- GitHub Actions: planned pinned build and artifact actions.

No third-party source is incorporated by this bootstrap commit.
