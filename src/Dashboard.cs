using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace VaumisDevLauncher
{
    internal sealed class Dashboard : Form
    {
        private readonly ComboBox tool = new ComboBox(), mode = new ComboBox(), theme = new ComboBox();
        private readonly TextBox proxy = new TextBox(), folder = new TextBox(), log = new TextBox();
        private readonly Label status = new Label(), heading = new Label(), phase = new Label(), navTitle = new Label();
        private readonly ProgressBar progress = new ProgressBar();
        private readonly Button scan = new Button(), launch = new Button(), cancel = new Button(), browse = new Button(), desktop = new Button(), daily = new Button(), save = new Button(), forget = new Button();
        private readonly RouteSessionGuard guard = new RouteSessionGuard(120000);
        private readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        private CancellationTokenSource active;
        private RouteProfile verifiedRoute;
        private string verifiedExe, verifiedFolder, verifiedDesktopId, verifiedMode;
        private volatile bool closing;
        private bool verifiedAuth, verifiedDoctor;
        private bool updating;
        private readonly PackageChannel packageChannel=PackageIdentity.Detect();
        private readonly Button updateButton = new Button(), setupHelp = new Button(), readinessButton = new Button();
        internal Dashboard() : this(false) { }
        private Dashboard(bool offline)
        {
            Text = "VAUMIS Dev Launcher | " + ReleaseUpdate.Current.ToString(3) + " Preview";
            Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            Size = new Size(1100, 740); MinimumSize = new Size(820, 600);
            StartPosition = FormStartPosition.CenterScreen; Font = new Font("Segoe UI", 10F);
            AutoScaleMode = AutoScaleMode.Dpi;
            var shell = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 182));
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(shell);
            var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(14,24,10,12), Tag = "sidebar" };
            navTitle.Text = "VAUMIS"; navTitle.Font = new Font("Segoe UI Semibold", 18F); navTitle.AutoSize = true;
            nav.Controls.Add(navTitle);
            nav.Controls.Add(new Label { Text = "DEV LAUNCHER", AutoSize = true, Margin = new Padding(3,0,3,28) });
            nav.Controls.Add(new Label { Text = "Workspace / Connection", AutoSize = true, Margin = new Padding(3,0,3,12) });
            nav.Controls.Add(new Label { Text = "Development preview", AutoSize = true, Margin = new Padding(3,10,3,12) });
            var releases = new Button { Text = "Project releases", AutoSize = true, AccessibleName = "Open official project releases in browser" };
            releases.Click += delegate { OpenProjectPage(); };
            nav.Controls.Add(releases);
            updateButton.Text = packageChannel==PackageChannel.Packaged ? "Store updates" : "Check for updates"; updateButton.AutoSize = true;
            updateButton.AccessibleName = "Check for stable product updates";
            updateButton.Click += delegate { CheckUpdates(); };
            nav.Controls.Add(updateButton);
            setupHelp.Text = "Client setup guide"; setupHelp.AutoSize = true;
            setupHelp.AccessibleName = "Open official installation documentation for selected client";
            setupHelp.Click += delegate
            {
                string address=tool.Text=="Claude Code"?"https://code.claude.com/docs/en/setup":"https://developers.openai.com/codex/cli/";
                try { Process.Start(new ProcessStartInfo(address){UseShellExecute=true}); }
                catch(Exception) { Write("Could not open official setup documentation."); }
            };
            nav.Controls.Add(setupHelp);
            readinessButton.Text="Device readiness"; readinessButton.AutoSize=true;
            readinessButton.AccessibleName="Check locally installed clients and copy a sanitized report";
            readinessButton.Click+=delegate { ShowDeviceReadiness(); };
            nav.Controls.Add(readinessButton);
            nav.Controls.Add(new Label { Text = ReleaseUpdate.Current.ToString(3) + " Preview", AutoSize = true, Margin = new Padding(3,16,3,3) });
            shell.Controls.Add(nav, 0, 0);
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 2, RowCount = 11 };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 154));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 10; i++) grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            shell.Controls.Add(grid, 1, 0);
            heading.Text = "Connection workspace"; heading.Font = new Font("Segoe UI Semibold", 18F); heading.AutoSize = true;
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
            scan.Text = "Check connection"; launch.Text = "Open CLI"; cancel.Text = "Cancel"; desktop.Text = "Open Codex Desktop"; daily.Text = "Check && launch CLI"; save.Text = "Save preferences"; forget.Text = "Forget preferences";
            foreach (Button b in new[] { daily, scan, launch, desktop, cancel }) { b.AutoSize = true; b.Padding = new Padding(10,4,10,4); actions.Controls.Add(b); }
            grid.Controls.Add(actions, 0, 6); grid.SetColumnSpan(actions, 2);
            status.Text = "Choose an authorized route and check connection."; status.AutoSize = true; status.MaximumSize = new Size(760, 0);
            var prefs = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            foreach (Button b in new[] { save, forget }) { b.AutoSize = true; prefs.Controls.Add(b); }
            grid.Controls.Add(prefs, 0, 7); grid.SetColumnSpan(prefs, 2);
            grid.Controls.Add(status, 0, 8); grid.SetColumnSpan(status, 2);
            log.Multiline = true; log.ReadOnly = true; log.ScrollBars = ScrollBars.Vertical; log.Dock = DockStyle.Fill;
            log.Font = new Font("Consolas", 10F); log.AccessibleName = "Diagnostic activity";
            var stage = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1, RowCount = 2 };
            phase.AutoSize = true; phase.Text = "Ready to check";
            progress.Minimum = 0; progress.Maximum = 6; progress.Value = 0; progress.Height = 8; progress.Dock = DockStyle.Fill; progress.AccessibleName = "Connection check progress";
            stage.Controls.Add(phase, 0, 0); stage.Controls.Add(progress, 0, 1);
            grid.Controls.Add(stage, 0, 9); grid.SetColumnSpan(stage, 2);
            grid.Controls.Add(log, 0, 10); grid.SetColumnSpan(log, 2);
            tool.AccessibleName = "AI development client"; mode.AccessibleName = "Network route";
            folder.AccessibleName = "Project directory"; theme.AccessibleName = "Color theme";
            launch.Enabled = desktop.Enabled = cancel.Enabled = false;
            scan.Click += delegate { BeginScan(false); }; daily.Click += delegate { BeginScan(true); };
            save.Click += delegate { SavePreferences(); }; forget.Click += delegate { ForgetPreferences(); }; cancel.Click += delegate { Invalidate("Cancelled."); };
            launch.Click += delegate { Launch(); };
            desktop.Click += delegate { OpenDesktop(); };
            browse.Click += delegate { using (var d = new FolderBrowserDialog()) { if (d.ShowDialog(this) == DialogResult.OK) folder.Text = d.SelectedPath; } };
            tool.SelectedIndexChanged += delegate { Invalidate("Tool changed."); };
            mode.SelectedIndexChanged += delegate { proxy.Enabled = mode.Text == "Manual"; Invalidate("Route changed."); };
            proxy.TextChanged += delegate { Invalidate("Proxy changed."); }; folder.TextChanged += delegate { Invalidate("Project changed."); };
            theme.SelectedIndexChanged += delegate { ApplyTheme(this, theme.Text == "Dark"); ApplyTitleBar(); };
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
        [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd,int attr,ref int value,int size);
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyTitleBar();
        }
        private void ApplyTitleBar()
        {
            if(!IsHandleCreated || SystemInformation.HighContrast) return;
            try
            {
                int dark=theme.Text=="Dark"?1:0;
                if(DwmSetWindowAttribute(Handle,20,ref dark,sizeof(int))!=0)
                    DwmSetWindowAttribute(Handle,19,ref dark,sizeof(int));
            }
            catch(DllNotFoundException) {}
            catch(EntryPointNotFoundException) {}
        }
        private async void ShowDeviceReadiness()
        {
            if(active!=null||updating)return;
            // Local inventory does not authorize launch or provider access.
            Invalidate("Inspecting local client installations...");
            var own=new CancellationTokenSource();
            active=own;
            scan.Enabled=daily.Enabled=updateButton.Enabled=readinessButton.Enabled=false;
            cancel.Enabled=true;
            string project=folder.Text, executable=Application.ExecutablePath;
            string path=Environment.GetEnvironmentVariable("PATH");
            string home=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            try
            {
                string report=await Task.Run(delegate { return DeviceReadiness.Inspect(executable,project,path,home,packageChannel,own.Token); },own.Token);
                own.Token.ThrowIfCancellationRequested();
                if(closing)return;
                status.Text="Local inventory completed. No model requests or provider network checks.";
                using(var dialog=new Form())
                {
                    dialog.Text="VAUMIS | Device readiness";
                    dialog.StartPosition=FormStartPosition.CenterParent;
                    dialog.Size=new Size(760,520);
                    dialog.MinimumSize=new Size(540,360);
                    dialog.Font=Font; dialog.Icon=Icon;
                    var body=new TextBox{Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Both,Dock=DockStyle.Fill,Text=report,WordWrap=false};
                    var buttons=new FlowLayoutPanel{Dock=DockStyle.Bottom,AutoSize=true,Padding=new Padding(8)};
                    var copy=new Button{Text="Copy report",AutoSize=true};
                    var done=new Button{Text="Close",AutoSize=true,DialogResult=DialogResult.OK};
                    copy.Click+=delegate { try{Clipboard.SetText(report);copy.Text="Copied";}catch(ExternalException){copy.Text="Clipboard unavailable";} };
                    buttons.Controls.Add(copy);buttons.Controls.Add(done);
                    dialog.Controls.Add(body);dialog.Controls.Add(buttons);
                    dialog.AcceptButton=done;dialog.CancelButton=done;
                    ApplyTheme(dialog,theme.Text=="Dark");
                    dialog.ShowDialog(this);
                }
            }
            catch(OperationCanceledException){if(!closing)status.Text="Local inventory cancelled.";}
            catch(Exception ex){if(!closing){status.Text="Local inventory unavailable.";Write("Readiness error: "+ex.GetType().Name);}}
            finally
            {
                active=null;own.Dispose();
                if(!closing){scan.Enabled=daily.Enabled=updateButton.Enabled=readinessButton.Enabled=true;cancel.Enabled=false;}
            }
        }
        private async void CheckUpdates()
        {
            if (updating || active != null) return;
            if(packageChannel==PackageChannel.Packaged)
            {
                try { Process.Start(new ProcessStartInfo("ms-windows-store://downloadsandupdates"){UseShellExecute=true}); }
                catch(Exception){Write("Open Microsoft Store Library to manage package updates.");}
                return;
            }
            if(packageChannel!=PackageChannel.Standalone)
            {
                Write("Package identity unavailable; standalone update is disabled.");
                return;
            }
            updating=true; readinessButton.Enabled=updateButton.Enabled=scan.Enabled=daily.Enabled=false;
            Invalidate("Checking the official project release channel...");
            var own = new CancellationTokenSource();
            active=own; cancel.Enabled=true;
            string selectedMode=mode.Text, manual=proxy.Text;
            try
            {
                var destinations=new[]{new Uri(ReleaseUpdate.Api),new Uri("https://github.com/")};
                RouteProfile route=await Task.Run(delegate { return RouteProfile.Select(selectedMode,manual,destinations); },own.Token);
                ReleaseCandidate release=await Task.Run(delegate { return ReleaseUpdate.Check(route,own.Token); },own.Token);
                own.Token.ThrowIfCancellationRequested();
                if(release==null) status.Text="No newer stable release is available.";
                else if(!ReleaseUpdate.TrustConfigured) status.Text="New version "+release.Version.ToString(3)+" found. Installation blocked: publisher trust not enrolled.";
                else if(MessageBox.Show(this,"Download and verify the signed update "+release.Version.ToString(3)+"? Your current version will be retained.","VAUMIS update",MessageBoxButtons.OKCancel,MessageBoxIcon.Information)==DialogResult.OK)
                {
                    own.Token.ThrowIfCancellationRequested();
                    status.Text="Downloading and verifying the signed update...";
                    string path=await Task.Run(delegate { return ReleaseUpdate.DownloadAndStage(release,route,own.Token); },own.Token);
                    own.Token.ThrowIfCancellationRequested();
                    status.Text="Signed update verified and staged. Previous version retained.";
                    if(MessageBox.Show(this,"Activate the verified new version and update the Start menu shortcut? The previous executable is retained and existing development sessions are not stopped.","VAUMIS update",MessageBoxButtons.OKCancel,MessageBoxIcon.Information)==DialogResult.OK)
                    {
                        own.Token.ThrowIfCancellationRequested();
                        UpdateActivation.Activate(release,path,own.Token);
                        Close();
                    }
                }
                else status.Text="Update deferred.";
            }
            catch(OperationCanceledException){if(!closing)status.Text="Update check cancelled.";}
            catch(Exception ex){if(!closing){status.Text="Update check unavailable; current version unchanged.";Write(ex is InvalidOperationException ? ex.Message : "Update error: "+ex.GetType().Name);}}
            finally
            {
                active=null;own.Dispose();updating=false;
                if(!closing){readinessButton.Enabled=updateButton.Enabled=scan.Enabled=daily.Enabled=true;cancel.Enabled=false;}
            }
        }
        private void OpenProjectPage()
        {
            // Fixed destination only. No download, installation or update runs automatically.
            try { Process.Start(new ProcessStartInfo("https://github.com/Vaumis/vaumis-dev-launcher/releases") { UseShellExecute = true }); }
            catch (Exception) { Write("Could not open project releases in the browser."); }
        }
        private void Stage(int value, string description)
        {
            progress.Value = value;
            phase.Text = description;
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
            if (SystemInformation.HighContrast) { bg = SystemColors.Window; surface = SystemColors.Control; fg = SystemColors.WindowText; }
            control.BackColor = control is TextBox || control is ComboBox || control is Button || Object.Equals(control.Tag, "sidebar") ? surface : bg;
            control.ForeColor = fg;
            if(control is Label) control.BackColor = Color.Transparent;
            if(control is ComboBox)
            {
                ComboBox combo=(ComboBox)control;
                combo.FlatStyle=FlatStyle.Flat;
                combo.DrawMode=DrawMode.OwnerDrawFixed;
                combo.DrawItem-=DrawComboItem;
                combo.DrawItem+=DrawComboItem;
            }
            if (control is Button)
            {
                var button = (Button)control;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderColor = dark && !SystemInformation.HighContrast ? Color.FromArgb(78,82,88) : SystemColors.ControlDark;
                button.UseVisualStyleBackColor = false;
            }
            foreach (Control child in control.Controls) ApplyTheme(child, dark);
        }
        private static void DrawComboItem(object sender, DrawItemEventArgs e)
        {
            var combo=(ComboBox)sender;
            bool selected=(e.State & DrawItemState.Selected)!=0 && (e.State & DrawItemState.ComboBoxEdit)==0;
            Color bg=selected?SystemColors.Highlight:combo.BackColor;
            Color fg=selected?SystemColors.HighlightText:combo.ForeColor;
            using(var brush=new SolidBrush(bg)) e.Graphics.FillRectangle(brush,e.Bounds);
            if(e.Index>=0)
                TextRenderer.DrawText(e.Graphics,combo.GetItemText(combo.Items[e.Index]),e.Font,e.Bounds,fg,
                    TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis);
            e.DrawFocusRectangle();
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
            Stage(0, "Connection not verified");
        }
        private async void BeginScan(bool launchAfterCheck)
        {
            if (active != null || updating) return;
            Invalidate("Checking configured route..."); log.Clear();
            string selectedTool = tool.Text == "Codex CLI" ? "codex" : "claude";
            string selectedMode = mode.Text, manual = proxy.Text, project = folder.Text;
            var own = new CancellationTokenSource();
            active = own; scan.Enabled = daily.Enabled = updateButton.Enabled = readinessButton.Enabled = false; cancel.Enabled = true;
            long generation = guard.Begin();
            Stage(1, "1 / 6   Locate installed tool");
            try
            {
                var endpoints = selectedTool == "codex" ? new[] { new Uri("https://chatgpt.com/"), new Uri("https://auth.openai.com/") } : new[] { new Uri("https://api.anthropic.com/"), new Uri("https://claude.ai/") };
                if (!Directory.Exists(project)) throw new InvalidOperationException("Choose an existing project directory.");
                string full = Path.GetFullPath(project);
                string exe = CliPathGuard.ResolveInstalled(selectedTool, full, Environment.GetEnvironmentVariable("PATH"),
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
                if (exe == null)
                {
                    status.Text = "Client installation not found; no network check was performed.";
                    Stage(0, "Client discovery failed");
                    Write(selectedTool=="claude" ? "Claude CLI not found in current PATH or the documented native user bin. Use Client setup guide to review the official installation instructions." : "Codex CLI not found in current PATH. Consult official client setup.");
                    return;
                }
                Write("Installed CLI path selected (publisher not verified).");
                RouteProfile profile = await Task.Run(delegate { return RouteProfile.Select(selectedMode, manual, endpoints); }, own.Token);
                own.Token.ThrowIfCancellationRequested();
                Stage(2, "2 / 6   Check selected network route");
                Write(profile.Description + " | Windows curl | TLS verification enabled");
                bool localReady = await Task.Run(delegate { return profile.CheckLocalListener(1500, own.Token); }, own.Token);
                own.Token.ThrowIfCancellationRequested();
                if (!localReady) throw new InvalidOperationException("The selected local HTTP proxy is not accepting TCP connections. Start the configured proxy or review its port. No fallback route attempted.");
                foreach (Uri endpoint in endpoints)
                {
                    HttpsProbe result = await Task.Run(delegate { return profile.Probe(endpoint, own.Token); }, own.Token);
                    own.Token.ThrowIfCancellationRequested();
                    Write(endpoint.Host + ": " + result.Detail);
                    if (!result.Reachable)
                    {
                        status.Text = result.Detail;
                        Stage(0, "Endpoint check stopped");
                        Write("No alternate route or automatic retry will be attempted. Consult the provider's official support and access policies if access was denied.");
                        return;
                    }
                }
                Stage(3, "3 / 6   Verify client startup");
                // Probe outside the project. Never send a model prompt or log raw client output.
                ProcessStartInfo psi = CliPathGuard.Create(exe, "--version", false, Environment.SystemDirectory);
                profile.Apply(psi);
                ProbeResult version = await Task.Run(delegate { return DiagnosticRunner.Run(psi, 10000, own.Token); }, own.Token);
                own.Token.ThrowIfCancellationRequested();
                if (version.TimedOut || version.ExitCode != 0) throw new InvalidOperationException("CLI version check failed.");
                Write("CLI version command completed.");
                Stage(4, "4 / 6   Check local authentication");
                string authCommand = selectedTool == "codex" ? "login status" : "auth status";
                ProcessStartInfo authInfo = CliPathGuard.Create(exe, authCommand, false, Environment.SystemDirectory);
                profile.Apply(authInfo);
                ProbeResult auth = await Task.Run(delegate { return DiagnosticRunner.Run(authInfo, 15000, own.Token); }, own.Token);
                own.Token.ThrowIfCancellationRequested();
                bool authOk = !auth.TimedOut && auth.OutputComplete && auth.ExitCode == 0;
                if(selectedTool=="claude")
                {
                    ClaudeAuthState state=ProviderDiagnostics.ClaudeAuth(auth);
                    authOk=state==ClaudeAuthState.Configured;
                    Write(authOk ? "Claude reports local authentication configured; subscription, access eligibility and model readiness are not verified." :
                        state==ClaudeAuthState.SignedOut ? "Claude reports not signed in; consult the official login instructions if eligible." :
                        "Claude authentication status unavailable or unrecognized; no automatic launch.");
                }
                else Write(authOk ? "Official CLI reports local authentication configured." : "Local authentication not confirmed; consult official support if needed.");
                Stage(5, "5 / 6   Provider diagnostics and route recheck");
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
                Stage(6, "6 / 6   Checks finished - review status");
                Write("Connection check expires in 120 seconds. No raw authentication output was logged.");
                if (launchAfterCheck && !closing)
                {
                    if (DailyLaunchPolicy.CanLaunchAfterCheck(selectedTool, guard.IsFresh(), authOk, doctorOk)) LaunchVerified();
                    else Write("Automatic launch withheld: required checks not confirmed. Review the results.");
                }
            }
            catch (OperationCanceledException) { if (!closing) { status.Text = "Check cancelled or invalidated. Verify again."; Stage(0, "Cancelled"); } }
            catch (Exception ex) { if (!closing) { status.Text = "Check failed. Verify the selected route and tool."; Stage(0, "Check failed"); Write(ex is InvalidOperationException || ex is ArgumentException ? ex.Message : "Diagnostic error: " + ex.GetType().Name); } }
            finally
            {
                active = null; own.Dispose();
                if (!closing) { scan.Enabled = daily.Enabled = updateButton.Enabled = readinessButton.Enabled = true; cancel.Enabled = false; }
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
                if (!SystemInformation.HighContrast && d.BackColor != Color.FromArgb(245,242,235)) return false;
                d.theme.SelectedIndex = 0;
                if (!SystemInformation.HighContrast && d.BackColor != Color.FromArgb(25,27,30)) return false;
                d.Size = new Size(820,600); d.PerformLayout();
                d.Stage(4, "Synthetic check");
                if (d.progress.Value != 4) return false;
                d.Invalidate("Synthetic invalidation");
                if (d.progress.Value != 0 || !d.daily.Enabled) return false;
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
                DiagnosticRunner.StartInteractive(psi);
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
