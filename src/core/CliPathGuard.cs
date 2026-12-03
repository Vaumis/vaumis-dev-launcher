using System;
using System.Diagnostics;
using System.IO;

namespace VaumisDevLauncher
{
    // PATH entries are user-controlled trust inputs. Never search the project/CWD.
    // This is a path-resolution guard, not a publisher/signature verifier.
    internal static class CliPathGuard
    {
        internal static string Resolve(string tool, string path, string excludedDirectory)
        {
            if (tool != "codex" && tool != "claude") throw new ArgumentException("Unsupported tool", "tool");
            if (String.IsNullOrEmpty(path)) return null;
            string excluded = NormalizeDirectory(excludedDirectory);
            string cwd = NormalizeDirectory(Environment.CurrentDirectory);
            foreach (string entry in path.Split(';'))
            {
                string dir = NormalizeDirectory(entry);
                if (dir == null || Within(dir, excluded) || String.Equals(dir, cwd, StringComparison.OrdinalIgnoreCase)) continue;
                foreach (string ext in new string[] { ".exe", ".cmd" })
                {
                    string candidate = Path.Combine(dir, tool + ext);
                    if (ext == ".cmd" && !SafeBatchPath(candidate)) continue;
                    if (File.Exists(candidate)) return candidate;
                }
            }
            return null;
        }

        // Local installation discovery only. No installation, proxy changes or provider access.
        internal static string ResolveInstalled(string tool, string project, string path, string home)
        {
            string found=Resolve(tool,path,project);
            if(found!=null)return found;
            if(tool!="claude")return null;
            string root=NormalizeDirectory(home);
            if(root==null||root.IndexOf(';')>=0)return null;
            return Resolve(tool,Path.Combine(root,@".local\bin"),project);
        }

        private static string NormalizeDirectory(string raw)
        {
            if (String.IsNullOrWhiteSpace(raw)) return null;
            try
            {
                string p = Environment.ExpandEnvironmentVariables(raw.Trim().Trim('"'));
                // Fully qualified local drive only; reject relative, drive-relative and UNC.
                if (p.Length < 3 || !Char.IsLetter(p[0]) || p[1] != ':' ||
                    (p[2] != '\\' && p[2] != '/')) return null;
                return Path.GetFullPath(p).TrimEnd('\\', '/') + "\\";
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is NotSupportedException || ex is IOException ||
                    ex is System.Security.SecurityException) return null;
                throw;
            }
        }

        private static bool Within(string path, string root)
        {
            return root != null && path.StartsWith(root, StringComparison.OrdinalIgnoreCase);
        }

        private static bool SafeBatchPath(string path)
        {
            return path.IndexOfAny(new char[] { '%', '!', '"', '\r', '\n', '&', '|', '<', '>', '^' }) < 0;
        }

        // Arguments are an exact allowlist of fixed diagnostics; never user shell text.
        internal static ProcessStartInfo Create(string executable, string command, bool interactive, string folder)
        {
            if (String.IsNullOrEmpty(executable) || !File.Exists(executable)) throw new FileNotFoundException("CLI not found");
            if (NormalizeDirectory(Path.GetDirectoryName(executable)) == null || !Path.GetFullPath(executable).Equals(executable, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Expected a fully qualified local CLI path");
            string filename = Path.GetFileName(executable).ToLowerInvariant();
            if (filename != "codex.exe" && filename != "claude.exe" && filename != "codex.cmd" && filename != "claude.cmd")
                throw new ArgumentException("Unexpected CLI filename");
            if (!Allowed(command, interactive)) throw new ArgumentException("Unsupported command");
            if (!Directory.Exists(folder)) throw new DirectoryNotFoundException("Working directory is missing");
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.UseShellExecute = false;
            psi.WorkingDirectory = folder;
            if (filename.EndsWith(".cmd", StringComparison.Ordinal))
            {
                if (!SafeBatchPath(executable)) throw new ArgumentException("Unsafe batch path");
                psi.FileName = Path.Combine(Environment.SystemDirectory, "cmd.exe");
                psi.Arguments = "/d /v:off /s " + (interactive ? "/k " : "/c ") +
                    "\"\"" + executable + "\"" + (command.Length == 0 ? "" : " " + command) + "\"";
            }
            else
            {
                psi.FileName = executable;
                psi.Arguments = command;
            }
            // Prevent cmd's implicit CWD lookup, including in npm shim fallback commands.
            psi.EnvironmentVariables["NoDefaultCurrentDirectoryInExePath"] = "1";
            return psi;
        }

        private static bool Allowed(string command, bool interactive)
        {
            if (interactive) return command == "";
            switch (command)
            {
                case "--version":
                case "login status":
                case "auth status":
                case "doctor --network-only --summary --no-color":
                case "doctor --summary":
                case "doctor":
                case "features list":
                case "features enable respect_system_proxy":
                case "features disable respect_system_proxy":
                    return true;
                default:
                    return false;
            }
        }
    }
}
