# Verified build evidence

## 2026-12-03 integration preview

Source commit: `e30ff1fa5636fd9e767ddd462b0913ba243a48e4`

Windows CI run: [47117979572](https://github.com/Vaumis/vaumis-dev-launcher/actions/runs/47117979572)

Observed in job 144294051316:
- Source inventory and selected forbidden-pattern checks passed.
- Route-session: 17 assertions passed.
- CLI-path: 17 assertions passed, including a real synthetic CMD shim.
- Route-profile: 16 assertions passed.
- Diagnostic-runner: 11 assertions passed, including process exit, bounded timeout, cancellation, output drain and conservative Codex network report classification.
- Windows application compilation, executable self-test, offline Dashboard control/theme smoke test and artifact upload succeeded.

Total harness assertions: 61. The executable self-test is additional; it is not a real display, accessibility or provider test.

Artifact ID: 15727219144 (unsigned-development-build). GitHub reports digest sha256:9c9877ee589604085a3a1c7a6a9e9776d082a22e3096ad88a4eafa965583a8dc and expiry 2026-12-10T13:39:43Z. This digest identifies the uploaded artifact archive, not the inner EXE. The archive contains SHA256SUMS.txt for the executable.

Not established: runtime behavior on an end-user device; live account/model access; VPN behavior; Desktop/MSIX activation; UI visual/DPI matrix; fully race-free process isolation; signing. No stable release or account-safety guarantee.
