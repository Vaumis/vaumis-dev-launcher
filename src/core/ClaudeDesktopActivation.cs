using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace VaumisDevLauncher
{
    // Independent Claude Desktop adapter. No Codex or embedded CLI invocation.
    internal static class ClaudeDesktopActivation
    {
        private static readonly Regex Id=new Regex(@"\AClaude_pzs8sxrjxfjjc![A-Za-z0-9][A-Za-z0-9._-]{0,127}\z",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
        internal static bool IsSupportedId(string value){return value!=null&&Id.IsMatch(value);}
        internal static string SelectId(ProbeResult result)
        {
            if(result==null||result.TimedOut||!result.OutputComplete||result.ExitCode!=0)return null;
            var ids=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach(string raw in (result.StandardOutput??result.Output??"").Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries))
            {
                string id=raw.Trim();if(!IsSupportedId(id))return null;ids.Add(id);
            }
            if(ids.Count!=1)return null;
            foreach(string id in ids)return id;
            return null;
        }
        internal static ProcessStartInfo Discovery()
        {
            const string script="$ErrorActionPreference='Stop'; $p=@(Get-AppxPackage -Name 'Claude' | Where-Object { $_.PackageFamilyName -eq 'Claude_pzs8sxrjxfjjc' }); if ($p.Count -ne 1 -or [string]$p[0].Status -ne 'Ok') { exit 91 }; Get-StartApps | Where-Object { $_.AppID -like 'Claude_pzs8sxrjxfjjc!*' } | ForEach-Object { $_.AppID }";
            return new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,@"WindowsPowerShell\v1.0\powershell.exe"),"-NoLogo -NoProfile -NonInteractive -EncodedCommand "+Convert.ToBase64String(System.Text.Encoding.Unicode.GetBytes(script))){UseShellExecute=false,WorkingDirectory=Environment.SystemDirectory};
        }
        [ComImport,Guid("2E941141-7F97-4756-BA1D-9DECDE894A3D"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IApplicationActivationManager
        {
            [PreserveSig] int ActivateApplication([MarshalAs(UnmanagedType.LPWStr)]string id,[MarshalAs(UnmanagedType.LPWStr)]string args,uint options,out uint pid);
        }
        internal static Task<uint> RequestAsync(string id,CancellationToken token)
        {
            if(!IsSupportedId(id))throw new ArgumentException("Unsupported Claude package identity.");
            var completion=new TaskCompletionSource<uint>(TaskCreationOptions.RunContinuationsAsynchronously);
            var worker=new Thread(delegate()
            {
                object instance=null;
                try
                {
                    token.ThrowIfCancellationRequested();
                    instance=Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("45BA127D-10A8-46EA-8AB7-56EA9078943C"),true));
                    token.ThrowIfCancellationRequested();
                    uint pid;int hr=((IApplicationActivationManager)instance).ActivateApplication(id,null,0,out pid);
                    if(hr<0)Marshal.ThrowExceptionForHR(hr);
                    completion.TrySetResult(pid);
                }
                catch(OperationCanceledException){completion.TrySetCanceled();}
                catch(Exception ex){completion.TrySetException(ex);}
                finally{if(instance!=null&&Marshal.IsComObject(instance))Marshal.ReleaseComObject(instance);}
            });
            worker.IsBackground=true;worker.SetApartmentState(ApartmentState.STA);worker.Start();return completion.Task;
        }
    }
}
