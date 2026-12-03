# User-device acceptance procedure

Status: NOT EXECUTED. Do not mark as passed on the basis of CI.

Use a supported Windows device, authorized network and official clients in a supported service region. Review the source and verify the build's SHA256SUMS.txt against the executable. CI artifacts are unsigned previews; keep Windows security features enabled. No credentials or raw CLI output should be submitted to a public issue.

Record Windows version, launcher source SHA, client versions, route type, and pass/fail for each case. Redact project paths, proxy names and account details. Do not share token or configuration contents.

| ID | Scenario | Required outcome |
|---|---|---|
| A01 | Clean start with no saved settings | No launch without a new check |
| A02 | Save, close and reopen | Preferences restored, verification invalid |
| A03 | Configured local proxy stopped | Check fails, actionable explanation, no alternate route |
| A04 | Same authorized proxy restarted | Fresh check can succeed; no global changes |
| A05 | Disconnect or change network during check | Stale result never enables launch |
| A06 | Sleep/resume and physical reboot | Prior success not reused; selected settings restored only |
| A07 | Official Codex CLI local auth and doctor | Accurate result, no model prompt until user initiates |
| A08 | User-authorized minimal Codex request | Official client succeeds without unrelated settings change |
| A09 | Official Claude Code and authorized minimal request | Correct auth and real client readiness assessed separately |
| A10 | Registered Codex Desktop activation | Activation distinguished from connectivity; manual scoped proxy not claimed |
| A11 | Cancel and close during checks | No orphan diagnostic process; existing sessions unaffected |
| A12 | Repeat 20 checks and starts | No uncontrolled accumulation or stale result |
| A13 | Windows 10/11, 100/125/150/200% DPI, keyboard navigation | Controls remain reachable and readable |
| A14 | Forget preferences | File deleted; no stored verification |
| A15 | Compare global proxy settings before and after | No launcher-initiated global mutation |
| A16 | Signature, installer and update review | Pending signed release infrastructure; not satisfied by checksum alone |

For A08/A09 use a benign prompt inside the official client's interface, after explicit user authorization and awareness of possible usage charges. Do not use CI secrets or share outputs containing personal information.

A failure must be logged, corrected and retested. A successful local test is evidence for that device and configuration, not a universal stability guarantee.
