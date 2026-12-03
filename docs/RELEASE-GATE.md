# Release gates

Current status: repository bootstrap; source import pending. No stable release or signed EXE.

Required before stable:
- Source import, license/provenance review and secret scan.
- Windows compilation and offline executable tests in CI.
- Windows 10/11 and DPI matrix, cancellation and repeated starts.
- Stale and absent proxy, system proxy/PAC, authorized direct/TUN, IPv4/IPv6 scenarios.
- Codex CLI, Desktop/MSIX and Claude Code real user-authorized tests, including reboot/reconnect.
- No stale success, no credential exposure, no unintended global configuration changes.
- Independent security review, signing and maintainer approval.

Public CI must never use real user credentials.
