# Repository instructions for coding agents

Read README.md, SECURITY.md and docs/RELEASE-GATE.md. Keep this public repository independent from private VAUMIS projects. Never include user-specific paths, credentials, config dumps or private logs.

Use official client commands and authentication. No anti-detection or access-control evasion. Do not auto-launch or kill existing user development sessions; keep routes scoped to each tool; do not overwrite global proxy settings automatically. Separate network health, auth state and actual inference readiness. Do not claim a test passed unless executed; Windows runtime tests cannot be inferred from static checks. Use small reviewed changes and keep release status accurate.
