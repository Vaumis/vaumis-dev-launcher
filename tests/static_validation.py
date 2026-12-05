from pathlib import Path
root = Path(__file__).resolve().parents[1]
required = ["src/Dashboard.cs", "src/core/RouteSessionGuard.cs", "src/core/CliPathGuard.cs", "src/core/RouteProfile.cs", "src/core/DiagnosticRunner.cs", "scripts/build.ps1", "tests/RouteProfileTests.cs"]
for name in required:
    assert (root / name).is_file(), name
source = "\n".join((root / p).read_text(encoding="utf-8-sig") for p in required if p.endswith(".cs"))
windows_ci = (root / ".github/workflows/windows-ci.yml").read_text(encoding="utf-8-sig")
assert "-ExpectedSha256 $hash -RunSelfTest" not in windows_ci, "CI readiness inventory must not repeat installed-copy self-test"
assert "Check clean development deliverable inventory" in windows_ci, "CI must reject extra package files"
assert "          path: dist/\n" not in windows_ci, "never upload the whole development directory"

build_script = (root / "scripts/build.ps1").read_text(encoding="utf-8-sig")
install_test = (root / "tests/InstallPreview.Tests.ps1").read_text(encoding="utf-8-sig")
validation_script = (root / "scripts/Validate-Development.ps1").read_text(encoding="utf-8-sig")
assert "internal static readonly string Source" in build_script and "internal const string Source" not in build_script, "local source identity must not produce unreachable C# code"
assert "Start-Process -FilePath $temp -ArgumentList '--self-test'" not in build_script, "candidate self-test must not be duplicated"
assert "Start-Process -FilePath $target -ArgumentList '--self-test'" in install_test, "hash-verified installed copy must run the full self-test"
assert "-ExpectedSha256 $hash -RunSelfTest" not in validation_script, "readiness inventory must not run a third full self-test"
assert "$readiness.LauncherSelfTest -ne 'Not executed'" in validation_script, "readiness inventory must remain read-only"
for forbidden in ["ServerCertificateValidationCallback =", "EnvironmentVariableTarget.User", "EnvironmentVariableTarget.Machine", "danger-full-access"]:
    assert forbidden not in source, forbidden
print("PASS: source inventory and selected forbidden-pattern checks; not a security audit")
