# Release gates

Current status: buildable integration preview, unsigned, on a draft PR. [Build evidence](BUILD-EVIDENCE.md).

Completed at preview scope: Windows CI compilation, 149 offline assertions plus 12 isolated installation assertions and application control-state smoke test. Not a comprehensive security audit.

Required before stable:
- Full scope and license/provenance review and secret scan; reconcile previous offline prototype with current implementation.
- Windows 10/11, DPI, accessibility and repeated start/stop matrix.
- Stale and absent proxy, system proxy/PAC, authorized direct/OS-managed route, IPv4/IPv6 and reboot/reconnect scenarios.
- Real Codex CLI, Desktop and Claude Code user-authorized tests. Registered Desktop activation alone is not network validation; no claim of manual proxy inheritance.
- Stress tests for native process isolation, cancellation and parent job compatibility; independent security review.
- Production installer review, independently authenticated release integrity, signing, safe update design and maintainer approval. Hash-verified preview installation is implemented and CI-tested. In-app release discovery and gated signed download/staging code are implemented; production publisher enrollment, persistent activation, real signed-update tests and certificate rotation remain incomplete. Independent vector Launch Mark replaces the earlier provisional V-and-dot; owner approval and final visual verification remain pending.

Public CI must never use real user credentials. Do not promise account-ban prevention or bypass provider controls.
