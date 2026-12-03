# Architecture

The initial source import retains the existing Windows WinForms prototype. Planned extraction boundaries: route discovery, bounded probes, provider adapters, child-process lifecycle, desktop launch adapters, redaction and UI state. These are design targets, not claims of existing modules.

Network path selection must respect user-configured settings. Direct/TUN reachability is not proof of VPN use. Preserve existing authentication and project data. Scope network environment to child processes; require explicit consent for persistent configuration changes. Desktop MSIX activation may not inherit the launcher's environment.

Provider checks are separate from actual authenticated inference. Avoid sending inference prompts in unattended diagnostics. Maintain bounded cancellation, clear error states, and no secret-bearing logs.
