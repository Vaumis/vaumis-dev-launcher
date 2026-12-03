using System;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Runtime.InteropServices;

namespace VaumisDevLauncher
{
    internal sealed class ProbeResult
    {
        internal int ExitCode = -1;
        internal string Output = "";
        internal bool TimedOut;
        internal bool OutputComplete;
    }
    internal static class DiagnosticRunner
    {
        // Kill only our own diagnostic process tree, never a user's interactive session.
        // Job object is closed on every return; if assignment fails, do not proceed.
        [DllImport("kernel32.dll", SetLastError=true)] private static extern IntPtr CreateJobObject(IntPtr attributes, string name);
        [DllImport("kernel32.dll", SetLastError=true)] private static extern bool SetInformationJobObject(IntPtr job, int kind, IntPtr data, uint length);
        [DllImport("kernel32.dll", SetLastError=true)] private static extern bool AssignProcessToJobObject(IntPtr job, IntPtr process);
        [DllImport("kernel32.dll")] private static extern bool CloseHandle(IntPtr handle);
        [StructLayout(LayoutKind.Sequential)] private struct BasicLimits
        {
            public long PerProcessUserTimeLimit, PerJobUserTimeLimit;
            public uint LimitFlags;
            public UIntPtr MinimumWorkingSetSize, MaximumWorkingSetSize;
            public uint ActiveProcessLimit;
            public UIntPtr Affinity;
            public uint PriorityClass, SchedulingClass;
        }
        [StructLayout(LayoutKind.Sequential)] private struct IoCounters { public ulong A,B,C,D,E,F; }
        [StructLayout(LayoutKind.Sequential)] private struct ExtendedLimits
        {
            public BasicLimits Basic;
            public IoCounters Io;
            public UIntPtr ProcessMemoryLimit, JobMemoryLimit, PeakProcessMemoryUsed, PeakJobMemoryUsed;
        }
        private static IntPtr OpenJob()
        {
            IntPtr job = CreateJobObject(IntPtr.Zero, null);
            if (job == IntPtr.Zero) throw new InvalidOperationException("Diagnostic job creation failed.");
            ExtendedLimits limits = new ExtendedLimits();
            limits.Basic.LimitFlags = 0x2000; // JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE
            int size = Marshal.SizeOf(typeof(ExtendedLimits));
            IntPtr buffer = Marshal.AllocHGlobal(size);
            try
            {
                Marshal.StructureToPtr(limits, buffer, false);
                if (!SetInformationJobObject(job, 9, buffer, (uint)size))
                    throw new InvalidOperationException("Diagnostic job configuration failed.");
                return job;
            }
            catch { CloseHandle(job); throw; }
            finally { Marshal.FreeHGlobal(buffer); }
        }
        internal static ProbeResult Run(ProcessStartInfo psi, int timeout, CancellationToken token)
        {
            if (timeout <= 0) throw new ArgumentOutOfRangeException("timeout");
            token.ThrowIfCancellationRequested();
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            StringBuilder output = new StringBuilder();
            object gate = new object();
            int streamEnds = 0;
            bool truncated = false;
            DataReceivedEventHandler append = delegate(object s, DataReceivedEventArgs e)
            {
                if (e.Data == null) { Interlocked.Increment(ref streamEnds); return; }
                lock (gate)
                {
                    if (e.Data.Length > 2000 || output.Length + e.Data.Length + 2 > 24000) { truncated = true; return; }
                    output.AppendLine(e.Data);
                }
            };
            IntPtr job = OpenJob();
            using (Process child = new Process())
            {
                child.StartInfo = psi;
                child.OutputDataReceived += append;
                child.ErrorDataReceived += append;
                try
                {
                    if (!child.Start()) throw new InvalidOperationException("Diagnostic could not start.");
                    if (!AssignProcessToJobObject(job, child.Handle) && !child.HasExited)
                    {
                        try { child.Kill(); } catch { }
                        throw new InvalidOperationException("Diagnostic isolation unavailable.");
                    }
                    child.BeginOutputReadLine();
                    child.BeginErrorReadLine();
                    Stopwatch clock = Stopwatch.StartNew();
                    while (!child.WaitForExit(100))
                    {
                        token.ThrowIfCancellationRequested();
                        if (clock.ElapsedMilliseconds >= timeout) return new ProbeResult { TimedOut = true };
                    }
                    // Do not wait indefinitely for descendants holding a pipe.
                    CloseHandle(job); job = IntPtr.Zero;
                    Stopwatch drain = Stopwatch.StartNew();
                    while (Interlocked.CompareExchange(ref streamEnds, 0, 0) < 2 && drain.ElapsedMilliseconds < 1500)
                    {
                        token.ThrowIfCancellationRequested();
                        Thread.Sleep(20);
                    }
                    lock (gate) return new ProbeResult { ExitCode = child.ExitCode, Output = output.ToString(),
                        OutputComplete = !truncated && Interlocked.CompareExchange(ref streamEnds, 0, 0) == 2 };
                }
                finally
                {
                    if (job != IntPtr.Zero) CloseHandle(job);
                }
            }
        }
    }
}
