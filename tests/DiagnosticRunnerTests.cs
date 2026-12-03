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
            if (args[0] == "--instant") { Console.WriteLine("INSTANT"); return 0; }
            Thread.Sleep(250);
            if (args[0] == "--ok") { Console.WriteLine("SYNTHETIC OUT"); Console.Error.WriteLine("SYNTHETIC ERR"); return 0; }
            if (args[0] == "--wait") { Thread.Sleep(15000); return 0; }
            if (args[0] == "--child") { using (Process child = Process.Start(Child("--wait"))) { Console.WriteLine(child.Id); Console.Out.Flush(); } return 0; }
            if (args[0] == "--long-line") { Console.Write(new string('x', 100000)); return 0; }
            if (args[0] == "--large") { for (int i=0;i<30;i++) Console.WriteLine(new string('x', 1500)); return 0; }
            return 7;
        }
        ProbeResult instant = DiagnosticRunner.Run(Child("--instant"), 5000, CancellationToken.None);
        Check(instant.ExitCode == 0 && instant.OutputComplete && instant.Output.Contains("INSTANT"), "immediate exit captured");
        ProbeResult tree = DiagnosticRunner.Run(Child("--child"), 5000, CancellationToken.None);
        int descendant;
        Check(tree.ExitCode == 0 && Int32.TryParse(tree.Output.Trim(), out descendant), "descendant pid captured");
        descendant = Int32.Parse(tree.Output.Trim());
        bool ended = false;
        try { using (Process p = Process.GetProcessById(descendant)) ended = p.WaitForExit(3000); } catch (ArgumentException) { ended = true; }
        Check(ended, "owned descendant terminated after parent exits");
        ProbeResult longLine = DiagnosticRunner.Run(Child("--long-line"), 5000, CancellationToken.None);
        Check(!longLine.OutputComplete && longLine.Output.Length <= 24000, "unbounded line capped");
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
