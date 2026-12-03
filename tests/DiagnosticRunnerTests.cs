using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using VaumisDevLauncher;
internal static class DiagnosticRunnerTests
{
    private static int count;
    private static void Check(bool ok, string description) { if (!ok) throw new Exception(description); count++; }
    private static ProcessStartInfo Child(string arg)
    {
        return new ProcessStartInfo(Assembly.GetExecutingAssembly().Location, arg) { WorkingDirectory = Path.GetTempPath(), UseShellExecute = false };
    }
    private static int Main(string[] args)
    {
        if (args.Length != 0)
        {
            Thread.Sleep(250);
            if (args[0] == "--ok") { Console.WriteLine("SYNTHETIC OUT"); Console.Error.WriteLine("SYNTHETIC ERR"); return 0; }
            if (args[0] == "--wait") { Thread.Sleep(15000); return 0; }
            if (args[0] == "--large") { for (int i=0;i<30;i++) Console.WriteLine(new string('x', 1500)); return 0; }
            return 7;
        }
        ProbeResult ok = DiagnosticRunner.Run(Child("--ok"), 5000, CancellationToken.None);
        Check(ok.ExitCode == 0 && !ok.TimedOut, "real process exit");
        Check(ok.OutputComplete && ok.Output.Contains("SYNTHETIC OUT") && ok.Output.Contains("SYNTHETIC ERR"), "both output streams drained");
        Check(DiagnosticRunner.Run(Child("--fail"), 5000, CancellationToken.None).ExitCode == 7, "nonzero preserved");
        Stopwatch sw = Stopwatch.StartNew();
        Check(DiagnosticRunner.Run(Child("--wait"), 500, CancellationToken.None).TimedOut, "timeout");
        Check(sw.ElapsedMilliseconds < 5000, "bounded timeout");
        using (CancellationTokenSource c = new CancellationTokenSource())
        {
            c.CancelAfter(500);
            bool cancelled = false;
            try { DiagnosticRunner.Run(Child("--wait"), 10000, c.Token); } catch (OperationCanceledException) { cancelled = true; }
            Check(cancelled, "cancellation");
        }
        ProbeResult large = DiagnosticRunner.Run(Child("--large"), 5000, CancellationToken.None);
        Check(!large.OutputComplete && large.Output.Length <= 24000, "truncation cannot be interpreted as complete");
        var report = new ProbeResult { ExitCode=0, OutputComplete=true, Output="  websocket connected (HTTP 101 Switching Protocols)\n  reachability active provider endpoints are reachable over HTTP" };
        Check(ProviderDiagnostics.CodexNetworkConfirmed(report), "confirmed positive");
        report.ExitCode = 1; Check(!ProviderDiagnostics.CodexNetworkConfirmed(report), "failed exit");
        report.ExitCode = 0; report.OutputComplete = false; Check(!ProviderDiagnostics.CodexNetworkConfirmed(report), "incomplete output");
        report.OutputComplete = true; report.Output = "websocket failed\nreachability active provider endpoints are reachable over HTTP"; Check(!ProviderDiagnostics.CodexNetworkConfirmed(report), "missing handshake");
        Console.WriteLine("PASS: " + count + " diagnostic-runner assertions");
        return 0;
    }
}
