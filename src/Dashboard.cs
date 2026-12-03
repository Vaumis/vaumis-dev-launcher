using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace VaumisDevLauncher
{
    internal sealed class Dashboard : Form
    {
        private readonly ComboBox tool = new ComboBox(), mode = new ComboBox(), theme = new ComboBox();
        private readonly TextBox proxy = new TextBox(), folder = new TextBox(), log = new TextBox();
        private readonly Label status = new Label(), heading = new Label();
        private readonly Button scan = new Button(), launch = new Button(), cancel = new Button(), browse = new Button(), desktop = new Button(), daily = new Button(), save = new Button(), forget = new Button();
        private readonly RouteSessionGuard guard = new RouteSessionGuard(120000);
        private readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        private CancellationTokenSource active;
        private RouteProfile verifiedRoute;
        private string verifiedExe, verifiedFolder, verifiedDesktopId, verifiedMode;
        private volatile bool closing;
        private bool verifiedAuth, verifiedDoctor;
        internal Dashboard() : this(false) { }
        private Dashboard(bool offline)
        {
            Text = "VAUMIS Dev Launcher | Development Preview";
            Size = new Size(920, 680); MinimumSize = new Size(660, 540);
            StartPosition = FormStartPosition.CenterScreen; Font = new Font("Segoe UI", 10F);
            AutoScaleMode = AutoScaleMode.Dpi;
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 2, RowCount = 10 };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 154));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 9; i++) grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(grid);
            heading.Text = "VAUMIS  /  DEV LAUNCHER"; heading.Font = new Font("Segoe UI Semibold", 18F); heading.AutoSize = true;
            grid.Controls.Add(heading, 0, 0); grid.SetColumnSpan(heading, 2);
            tool.DropDownStyle = mode.DropDownStyle = theme.DropDownStyle = ComboBoxStyle.DropDownList;
            tool.Items.AddRange(new object[] { "Codex CLI", "Claude Code" }); tool.SelectedIndex = 0;
            mode.Items.AddRange(new object[] { "System", "Manual", "Direct" }); mode.SelectedIndex = 0;
            theme.Items.AddRange(new object[] { "Dark", "Light" }); theme.SelectedIndex = 0;
            proxy.Text = ""; proxy.AccessibleName = "HTTP proxy URI"; proxy.Enabled = false;
            folder.Text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var project = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Dock = DockStyle.Fill };
            project.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); project.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            folder.Dock = DockStyle.Fill; browse.Text = "Browse"; browse.AutoSize = true; project.Controls.Add(folder, 0, 0); project.Controls.Add(browse, 1, 0);
            AddRow(grid, 1, "Tool", tool); AddRow(grid, 2, "Network route", mode); AddRow(grid, 3, "HTTP proxy", proxy);
            AddRow(grid, 4, "Project", project); AddRow(grid, 5, "Appearance", theme);
            var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            scan.Text = "Check connection"; launch.Text = "Open CLI"; cancel.Text = "Cancel"; desktop.Text = "Open Codex Desktop"; daily.Text = "Check & launch CLI"; save.Text = "Save preferences"; forget.Text = "Forget preferences";
            foreach (Button b in new[] { daily, scan, launch, desktop, cancel }) { b.AutoSize = true; b.Padding = new Padding(10,4,10,4); actions.Controls.Add(b); }
            grid.Controls.Add(actions, 0, 6); grid.SetColumnSpan(actions, 2);
            status.Text = "Choose an authorized route and check connection."; status.AutoSize = true; status.MaximumSize = new Size(760, 0);
            var prefs = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            foreach (Button b in new[] { save, forget }) { b.AutoSize = true; prefs.Controls.Add(b); }
            grid.Controls.Add(prefs, 0, 7); grid.SetColumnSpan(prefs, 2);
            grid.Controls.Add(status, 0, 8); grid.SetColumnSpan(status, 2);
            log.Multiline = true; log.ReadOnly = true; log.ScrollBars = ScrollBars.Vertical; log.Dock = DockStyle.Fill;
            log.Font = new Font("Consolas", 10F); log.AccessibleName = "Diagnostic activity";
            grid.Controls.Add(log, 0, 9); grid.SetColumnSpan(log, 2);
            launch.Enabled = desktop.Enabled = cancel.Enabled = false;
            scan.Click += delegate { BeginScan(false); }; daily.Click += delegate { BeginScan(true); };
            save.Click += delegate { SavePreferences(); }; forget.Click += delegate { ForgetPreferences(); }; cancel.Click += delegate { Invalidate("Cancelled."); };
            launch.Click += delegate { Launch(); };
            desktop.Click += delegate { OpenDesktop(); };
            browse.Click += delegate { using (var d = new FolderBrowserDialog()) { if (d.ShowDialog(this) == DialogResult.OK) folder.Text = d.SelectedPath; } };
            tool.SelectedIndexChanged += delegate { Invalidate("Tool changed."); };
            mode.SelectedIndexChanged += delegate { proxy.Enabled = mode.Text == "Manual"; Invalidate("Route changed."); };
            proxy.TextChanged += delegate { Invalidate("Proxy changed."); }; folder.TextChanged += delegate { Invalidate("Project changed."); };
            theme.SelectedIndexChanged += delegate { ApplyTheme(this, theme.Text == "Dark"); };
            ApplyTheme(this, true);
            timer.Interval = 1000;
            timer.Tick += delegate { if (verifiedRoute != null && !guard.IsFresh()) Invalidate("Check expired. Verify again."); };
            if (!offline)
            {
                RestorePreferences();
                timer.Start();
                NetworkChange.NetworkAddressChanged += NetworkChanged;
                SystemEvents.PowerModeChanged += PowerChanged;
            }
            FormClosing += delegate { closing = true; guard.Invalidate(); if (active != null) active.Cancel(); timer.Stop(); };
            Disposed += delegate
            {
                if (!offline) { NetworkChange.NetworkAddressChanged -= NetworkChanged; SystemEvents.PowerModeChanged -= PowerChanged; }
                timer.Dispose();
            };
        }
        private void SavePreferences()
        {
            try
            {
                new LauncherPreferences(tool.Text, mode.Text, proxy.Text, folder.Text, theme.Text).Save(LauncherPreferences.DefaultPath());
                Write("Preferences saved locally; no account or verification state saved.");
            }
            catch (Exception) { Write("Preferences could not be saved. Check route input and local storage permissions."); }
        }
        private void RestorePreferences()
        {
            try
            {
                LauncherPreferences p = LauncherPreferences.Load(LauncherPreferences.DefaultPath());
                if (p == null) return;
                tool.SelectedItem = p.Tool; mode.SelectedItem = p.Mode; proxy.Text = p.Proxy; folder.Text = p.Project; theme.SelectedItem = p.Theme;
                Invalidate("Preferences restored. Check the current connection before launching.");
            }
            catch (Exception) { Invalidate("Saved preferences unreadable. Review current settings; no automatic launch."); }
        }
        private void ForgetPreferences()
        {
            try { LauncherPreferences.Forget(LauncherPreferences.DefaultPath()); Write("Saved preferences deleted; current form remains unchanged."); }
            catch (Exception) { Write("Could not delete saved preferences."); }
        }
        private static void AddRow(TableLayoutPanel grid, int row, string label, Control control)
        {
            grid.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
            control.Dock = DockStyle.Fill; control.Margin = new Padding(3,5,3,5); grid.Controls.Add(control, 1, row);
        }
        private static void ApplyTheme(Control control, bool dark)
        {
            Color bg = dark ? Color.FromArgb(25,27,30) : Color.FromArgb(245,242,235);
            Color surface = dark ? Color.FromArgb(38,40,44) : Color.FromArgb(234,230,222);
            Color fg = dark ? Color.FromArgb(228,230,233) : Color.FromArgb(35,37,40);
            control.BackColor = control is TextBox || control is ComboBox || control is Button ? surface : bg;
            control.ForeColor = fg;
            foreach (Control child in control.Controls) ApplyTheme(child, dark);
        }
        private void NetworkChanged(object s, EventArgs e) { SignalChange(); }
        private void PowerChanged(object s, PowerModeChangedEventArgs e) { if (e.Mode == PowerModes.Resume || e.Mode == PowerModes.Suspend) SignalChange(); }
        private void SignalChange()
        {
            guard.Invalidate();
            try { if (!closing && IsHandleCreated) BeginInvoke(new Action(delegate { Invalidate("Network or power state changed. Recheck."); })); } catch (InvalidOperationException) { }
        }
        private void Write(string line) { log.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + line + Environment.NewLine); }
        private void Invalidate(string reason)
        {
            guard.Invalidate(); verifiedRoute = null; verifiedExe = null; verifiedDesktopId = null; verifiedMode = null; verifiedAuth = verifiedDoctor = false; launch.Enabled = desktop.Enabled = false;
            if (active != null) active.Cancel();
            status.Text = reason;
        }
        private async void BeginScan(bool launchAfterCheck)
        {
            if (active != null) return;
            Invalidate("Checking configured route..."); log.Clear();
            string selectedTool = tool.Text == "Codex CLI" ? "codex" : "claude";
            string selectedMode = mode.Text, manual = proxy.Text, project = folder.Text;
            var own = new CancellationTokenSource();
            active = own; scan.Enabled = daily.Enabled = false; cancel.Enabled = true;
            long generation = guard.Begin();
            try
            {
                var endpoints = selectedTool == "codex" ? new[] { new Uri("https://chatgpt.com/"), new Uri("https://auth.openai.com/") } : new[] { new Uri("https://api.anthropic.com/"), new Uri("https://claude.ai/") };
                if (!Directory.Exists(project)) throw new InvalidOperationException("Choose an existing project directory.");
                string full = Path.GetFullPath(project);
                string exe = CliPathGuard.Resolve(selectedTool, Environment.GetEnvironmentVariable("PATH"), full);
                if (exe == null) throw new InvalidOperationException("Official CLI not found in configured PATH.");
                Write("Installed CLI path selected (publisher not verified).");
                RouteProfile profile = await Task.Run(delegate { return RouteProfile.Select(selectedMode, manual, endpoints); }, own.Token);
                own.Token.ThrowIfCancellationRequested();
                Write(profile.Description);
                bool localReady = await Task.Run(delegate { return profile.CheckLocalListener(1500, own.Token); }, own.Token);
                own.Token.ThrowIfCancellationRequested();
                if (!localReady) throw new InvalidOperationException("The selected local HTTP proxy is not accepting TCP connections. Start the configured proxy or review its port. No fallback route attempted.");
                foreach (Uri endpoint in endpoints)
                {
                    int code = await Task.Run(delegate { return profile.Probe(endpoint, own.Token); }, own.Token);
                    own.Token.ThrowIfCancellationRequested();
                    Write(endpoint.Host + ": HTTP " + (code == 0 ? "transport failed" : code.ToString()));
                    if (!RouteProfile.IsReachableStatus(code)) throw new InvalidOperationException("Endpoint check failed; no alternate route will be attempted.");
                }
                // Probe outside the project. Never send a model prompt or log raw client output.
                ProcessStartInfo psi = CliPathGuard.Create(exe, "--version", false, Environment.SystemDirectory);
                profile.Apply(psi);
                ProbeResult version = await Task.Run(delegate { return DiagnosticRunner.Run(psi, 10000, own.Token); }, own.Token);
                own.Token.ThrowIfCancellationRequested();
                if (version.TimedOut || version.ExitCode != 0) throw new InvalidOperationException("CLI version check failed.");
                Write("CLI version command completed.");
                string authCommand = selectedTool == "codex" ? "login status" : "auth status";
                ProcessStartInfo authInfo = CliPathGuard.Create(exe, authCommand, false, Environment.SystemDirectory);
                profile.Apply(authInfo);
                ProbeResult auth = await Task.Run(delegate { return DiagnosticRunner.Run(authInfo, 15000, own.Token); }, own.Token);
                own.Token.ThrowIfCancellationRequested();
                bool authOk = !auth.TimedOut && auth.OutputComplete && auth.ExitCode == 0;
                Write(authOk ? "Official CLI reports local authentication configured." : "Local authentication not confirmed; sign in using the official client if needed.");
                bool doctorOk = false;
                if (selectedTool == "codex")
                {
                    Write("Running official Codex network diagnostics...");
                    ProcessStartInfo doctorInfo = CliPathGuard.Create(exe, "doctor --network-only --summary --no-color", false, Environment.SystemDirectory);
                    profile.Apply(doctorInfo);
                    ProbeResult doctor = await Task.Run(delegate { return DiagnosticRunner.Run(doctorInfo, 65000, own.Token); }, own.Token);
                    own.Token.ThrowIfCancellationRequested();
                    doctorOk = ProviderDiagnostics.CodexNetworkConfirmed(doctor);
                    Write(doctorOk ? "Codex Doctor reports HTTP and WebSocket healthy." : "Codex Doctor did not confirm both HTTP and WebSocket. See official client diagnostics.");
                }
                string appId = null;
                if (selectedTool == "codex" && selectedMode != "Manual")
                {
                    Write("Discovering registered Codex Desktop package...");
                    try
                    {
                        ProbeResult discovery = await Task.Run(delegate { return DiagnosticRunner.Run(DesktopActivation.Discovery(), 15000, own.Token); }, own.Token);
                        appId = DesktopActivation.SelectId(discovery);
                        Write(appId == null ? "Supported Desktop registration not confirmed." : "Supported Desktop registration found; activation does not verify connectivity.");
                    }
                    catch (OperationCanceledException) { throw; }
                    catch (Exception) { Write("Desktop discovery unavailable; CLI is unaffected."); }
                }
                else if (selectedTool == "codex") Write("Desktop disabled for manual proxy: Windows activation cannot promise scoped environment inheritance.");
                own.Token.ThrowIfCancellationRequested();
                RouteProfile current = await Task.Run(delegate { return RouteProfile.Select(selectedMode, manual, endpoints); }, own.Token);
                own.Token.ThrowIfCancellationRequested();
                if (!profile.SameRoute(current)) throw new InvalidOperationException("Configured route changed during diagnostics. Recheck before launch.");
                if (!guard.TryComplete(generation)) throw new OperationCanceledException();
                verifiedRoute = profile; verifiedExe = exe; verifiedFolder = full; verifiedDesktopId = appId; verifiedMode = selectedMode; verifiedAuth = authOk; verifiedDoctor = doctorOk;
                launch.Enabled = guard.IsFresh();
                desktop.Enabled = DesktopActivation.CanRequest(selectedTool, selectedMode, appId, guard.IsFresh());
                status.Text = (selectedTool == "codex" && doctorOk ? "Codex network checks passed. " : "HTTPS reachable; tool network readiness not fully verified. ") +
                    (authOk ? "Local auth configured. " : "Auth not confirmed. ") + "No model request was sent.";
                Write("Connection check expires in 120 seconds. No raw authentication output was logged.");
                if (launchAfterCheck && !closing)
                {
                    if (DailyLaunchPolicy.CanLaunchAfterCheck(selectedTool, guard.IsFresh(), authOk, doctorOk)) LaunchVerified();
                    else Write("Automatic launch withheld: required checks not confirmed. Review the results.");
                }
            }
            catch (OperationCanceledException) { if (!closing) status.Text = "Check cancelled or invalidated. Verify again."; }
            catch (Exception ex) { if (!closing) { status.Text = "Check failed. Verify the selected route and tool."; Write(ex is InvalidOperationException || ex is ArgumentException ? ex.Message : "Diagnostic error: " + ex.GetType().Name); } }
            finally
            {
                active = null; own.Dispose();
                if (!closing) { scan.Enabled = daily.Enabled = true; cancel.Enabled = false; }
            }
        }
        internal static bool OfflineSmokeTest()
        {
            using (Dashboard d = new Dashboard(true))
            {
                d.PerformLayout();
                if (d.launch.Enabled || d.desktop.Enabled || d.cancel.Enabled || d.proxy.Enabled) return false;
                d.mode.SelectedIndex = 1;
                if (!d.proxy.Enabled || d.launch.Enabled || d.desktop.Enabled) return false;
                d.mode.SelectedIndex = 2;
                if (d.proxy.Enabled || d.launch.Enabled) return false;
                d.theme.SelectedIndex = 1;
                if (d.BackColor != Color.FromArgb(245,242,235)) return false;
                d.theme.SelectedIndex = 0;
                if (d.BackColor != Color.FromArgb(25,27,30)) return false;
                d.Size = new Size(660,540); d.PerformLayout();
                return !d.launch.Enabled && !d.desktop.Enabled && !d.cancel.Enabled;
            }
        }
        private void OpenDesktop()
        {
            if (!DesktopActivation.CanRequest("codex", verifiedMode, verifiedDesktopId, guard.IsFresh()))
            { Invalidate("Desktop verification expired or unavailable."); return; }
            if (MessageBox.Show(this, "Windows opens the registered Codex app using its own network settings. The launcher cannot verify Desktop proxy inheritance, login or connection. Existing sessions are not restarted. Open the app?", "Open Codex Desktop", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) != DialogResult.OK) return;
            if (!DesktopActivation.CanRequest("codex", verifiedMode, verifiedDesktopId, guard.IsFresh()))
            { Invalidate("Desktop verification expired. Recheck."); return; }
            try
            {
                DesktopActivation.Request(verifiedDesktopId);
                status.Text = "Windows accepted Desktop activation. Actual Desktop connection remains unverified.";
                Write("Desktop activation requested; no proxy settings changed.");
            }
            catch (Exception) { Write("Windows rejected Desktop activation."); status.Text = "Desktop activation failed. Use the official Start menu."; }
        }
        private void Launch()
        {
            string selectedTool = tool.Text == "Codex CLI" ? "codex" : "claude";
            if (!DailyLaunchPolicy.CanLaunchAfterCheck(selectedTool, guard.IsFresh(), verifiedAuth, verifiedDoctor))
            {
                if (!guard.IsFresh()) { Invalidate("Check expired. Verify again."); return; }
                if (MessageBox.Show(this, "Required checks are not confirmed. Open the official CLI for manual troubleshooting only?", "Unconfirmed readiness", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK) return;
            }
            LaunchVerified();
        }
        private void LaunchVerified()
        {
            if (verifiedRoute == null || !guard.IsFresh()) { Invalidate("Check expired. Verify again."); return; }
            try
            {
                ProcessStartInfo psi = CliPathGuard.Create(verifiedExe, "", true, verifiedFolder);
                verifiedRoute.Apply(psi);
                if (!guard.IsFresh()) { Invalidate("Network changed. Verify again."); return; }
                using (Process p = Process.Start(psi)) { if (p == null) throw new InvalidOperationException(); }
                status.Text = "CLI process started. Actual account and model status are shown by the official client.";
                Write("CLI start requested; existing sessions not modified.");
            }
            catch { Invalidate("CLI could not be started. Verify again."); }
        }
    }
    internal static class Program
    {
        [STAThread] private static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length == 1 && args[0] == "--self-test")
            {
                if (!RouteProfile.IsReachableStatus(401) || RouteProfile.IsReachableStatus(403)) return 1;
                return Dashboard.OfflineSmokeTest() ? 0 : 2;
            }
            Application.Run(new Dashboard());
            return 0;
        }
    }
}
