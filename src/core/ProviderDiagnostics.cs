using System;
using System.Text.RegularExpressions;
namespace VaumisDevLauncher
{
    internal static class ProviderDiagnostics
    {
        internal static bool CodexNetworkConfirmed(ProbeResult result)
        {
            if (result == null || result.TimedOut || !result.OutputComplete || result.ExitCode != 0) return false;
            string text = Regex.Replace(result.Output ?? "", @"\x1b\[[0-?]*[ -/]*[@-~]", "");
            // Intentionally conservative: unknown formats are not a positive result.
            bool ws = Regex.IsMatch(text, @"(?im)^[^\r\n]*\bwebsocket\s+connected\s+\(HTTP\s+101\b");
            bool http = Regex.IsMatch(text, @"(?im)^[^\r\n]*\breachability\s+active provider endpoints are reachable over HTTP\b");
            return ws && http;
        }
    }
}
