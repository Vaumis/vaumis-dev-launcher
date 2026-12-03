# VAUMIS Dev Launcher

**Unified AI development launcher for Windows**

Independent, open-source, local-first connectivity diagnostics and launcher for the official OpenAI Codex and Anthropic Claude Code clients.

> Development preview. No stable release or signed executable has been published. The existing source is being prepared for import into this repository.

## Goals
- Detect configured network routes and diagnose connection failures without changing global proxy settings by default.
- Keep official authentication and existing project files intact.
- Separate network reachability, authentication, and actual tool readiness.
- Provide clear, privacy-preserving diagnostics and a professional desktop interface.

## Scope
Windows 10/11 first; Codex CLI/Desktop and Claude Code CLI first. Other tools are planned, not supported yet. This is not a VPN, proxy provider, account-unblocking service, or mechanism for bypassing service restrictions. Use authorized networks and supported service regions.

## Development
See [architecture](docs/ARCHITECTURE.md), [release gates](docs/RELEASE-GATE.md), [security](SECURITY.md), and [contributing](CONTRIBUTING.md). Source import and Windows CI are pending.

## License
MIT. Official clients retain their own licenses. Independent project, not affiliated with OpenAI or Anthropic.
