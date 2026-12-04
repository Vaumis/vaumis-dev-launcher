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


## December 4 live-device findings and follow-up

The latest user-device run showed Codex CLI HTTPS and official Doctor HTTP/WebSocket checks passing repeatedly during the observed four-minute window. This does not prove a model request or long-running interactive session. Codex Desktop's bundled-engine probe is separate from the running GUI session.

Claude Desktop registration succeeded but its integrity probe returned exit 97. In the previous implementation, non-Store package validation rejected any manifest with other than exactly one executable application entry, even if a single primary `Claude.exe` was present. The updated check selects exactly one `Claude.exe` entry among manifest applications, keeps package-root containment, Anthropic Authenticode signer, publisher equality, Windows package identity and content-integrity checks, and binds the returned Start menu ID to that manifest entry. Exit 97/99 now has a sanitized explanation. Unknown or ambiguous identities remain blocked; no trust check is bypassed.

Claude Code was not discovered, so no provider network check occurred. The user cancelled WinGet while its output indicated package download. Cancellation before the five-minute process timeout is not proof of installation failure. The launcher now enables WinGet verbose logs and passes the exact OS-resolved route to WinGet with `--proxy` or `--no-proxy`. It checks that the Windows route is consistent for the WinGet source and the official Claude Code download host; mixed routes are refused rather than silently bypassed. Windows App Installer writes verbose logs locally under:

`%LOCALAPPDATA%\Packages\Microsoft.DesktopAppInstaller_8wekyb3d8bbwe\LocalState\DiagOutputDir`

Do not paste raw logs: they may contain local paths, source URLs or machine-specific details. After cancellation, check whether the package was installed before starting another installation. The launcher must not infer success from a download-stage message; it verifies local discovery and `claude --version` after the installer exits.

Microsoft documents `--verbose-logs`, `--log`, and the default log directory in the WinGet install/troubleshooting documentation. Claude Code documents WinGet as a supported Windows installation method. These are installation/diagnostic paths, not proof of account or model access.


## Managed CLI root-exit diagnosis

The launcher observes the original CLI root process handle separately from Windows Job Object accounting. A root exit does not prove that the entire owned process tree has ended. When the root exits, diagnostics record its exit code, the number of still-running roots, active owned job trees, active owned processes, and whether an explicit Disconnect was pending. A Windows console-control exit (`0xC000013A`) does not identify who initiated the event.

Natural root exit never triggers an automatic restart or termination. Remaining descendants stay tracked in their owned job until they exit naturally or the user explicitly confirms Disconnect. Completed jobs are reaped only after job accounting reports zero active processes. Readiness expiry is separate from process lifetime and must not terminate an interactive CLI session.

The offline process-lifecycle tests start synthetic owned roots that exit while a child remains alive. They verify that the child stays in the owned job, that the exact observed Windows console-control status `0xC000013A` is classified without guessing its initiator, and that each job is reaped only after the child exits naturally. This does not certify the behavior of a live Codex account or a long-running provider session; those still require target-device acceptance.
