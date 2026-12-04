# Client discovery and access boundaries

The user-device report showed a missing Claude CLI before any network probe. The launcher checks the current PATH and the documented native Windows user bin for Claude. Missing files are reported without contacting a provider. The launcher does not install clients automatically. A file being found does not authenticate its publisher. See https://support.claude.com/en/articles/14554922-claude-code-user-faq and https://code.claude.com/docs/en/cli-reference for official installation and auth status documentation.

HTTP 403 is an access denial of unknown cause; it is not evidence of nationality, location, or a suspended account. HTTP 429 is an endpoint rate limit, not necessarily a model quota. HTTP 451 is an access restriction. These responses stop the launcher check without automatic retry, identity changes, alternate routes or bypass attempts. A successful local authentication check does not imply account entitlement. No provider secrets or model prompts are used in automated tests.

Use the official clients only where authorized, and respect applicable provider access policies:
- https://help.openai.com/en/articles/7947663-chatgpt-and-openai-api-supported-countries-and-territories
- https://www.anthropic.com/legal/supported-regions

For users without access to a hosted service, a future independent local-model workspace may offer offline development without connecting to restricted providers. This is a separate potential feature, not currently implemented.

2.4.2 preview: official client setup links are available from the UI; the launcher never runs an installer. Claude auth status is parsed conservatively using documented JSON authMethod values and exit codes. Missing, invalid, timed-out, truncated, contradictory or unknown status does not authorize a one-click launch. Raw account fields are not shown or persisted by the launcher. No real Claude installation or authenticated service test has been performed. The official command is documented at https://code.claude.com/docs/en/cli-reference .

## Managed CLI lifecycle (Windows)

Normal launcher sessions use launcher-owned Windows Job Objects for Codex CLI and Claude CLI. The launcher tracks only process trees it created; it does not search for or terminate unrelated processes by executable name or PID. Each provider has an independent Disconnect action. Disconnect requests termination only after explicit user confirmation. Closing the launcher closes its owned job handles, which applies the configured kill-on-job-close policy to those owned process trees. A failed readiness refresh does not terminate an interactive CLI process.

Set `VAUMIS_MANAGED_CLI_PREVIEW=0` only as a temporary compatibility opt-out. Offline tests can explicitly override the setting without enabling live provider traffic.

CLI readiness checks are bounded, read-only local commands plus HTTPS probes. They do not send prompts or verify a running model conversation. Codex and Claude readiness can expire or become unconfirmed while an existing CLI process remains alive. The launcher must report these as separate facts.

Claude CLI can be opened after executable startup and route checks even when local authentication is not yet configured, so the user can complete sign-in in the official CLI. This does not claim that a subscription, entitlement or model request is available.

## Claude Desktop

Claude Desktop is a separate graphical application. The launcher checks the exact registered package identity, supported signature type, package integrity and Windows network route before offering activation. A successful HTTPS probe is not proof of Claude Code access or an authenticated Desktop session. The Desktop app uses its own Windows network settings; manual CLI proxy settings are not applied to it. “Stop monitoring” stops launcher diagnostics only; it does not close or disconnect the official Desktop app.

## Installation and live validation

Claude CLI setup is user-initiated from the official setup action and may require Windows App Installer/WinGet agreements and network access. Cancelling setup is not a successful installation. Re-run local discovery and `claude --version` after setup. Never paste API keys, OAuth tokens, raw auth output or account files into diagnostics.

Offline Windows CI validates compilation, process ownership fixtures, route/session guards, localization, UI rendering and packaging structure. It cannot certify live provider access, account eligibility, a real signed Claude Desktop package on a target machine, or long-running user sessions. Those require explicit Windows acceptance testing.
