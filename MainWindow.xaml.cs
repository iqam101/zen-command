using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using ZenCommand.Models;
using ZenCommand.Services;

namespace ZenCommand
{
    public partial class MainWindow : Window
    {
        private const string AllCategories = "All categories";
        private const string TabAll = "ALL", TabFavorites = "FAV", TabRecent = "RECENT", TabUsb = "USB";

        private readonly SystemInfoService _sysInfoService = new SystemInfoService();
        private readonly ScriptExecutionService _execService = new ScriptExecutionService();
        private readonly ConfigService _configService = new ConfigService();
        private readonly ThemeService _themeService = new ThemeService();

        private List<CommandItem> _allCommands = new List<CommandItem>();
        private string _selectedTab = TabAll;
        private bool _isAdmin;
        private bool _isUpdating;
        private bool _demoMode; // Screenshots must never show details of the real computer.
        private bool _updatingCategories;
        private SystemSpecs _currentSpecs;
        private ReleaseInfo _pendingRelease;

        // The command waiting in the "before running" dialog.
        private CommandItem _preRunCommand;
        private bool _preRunExternal;

        // Output arrives on background threads and is added to the console in batches.
        private readonly ConcurrentQueue<string> _output = new ConcurrentQueue<string>();
        private readonly DispatcherTimer _outputTimer;

        public MainWindow()
        {
            InitializeComponent();

            Title = "ZEN COMMAND v" + AppInfo.VersionText + " - IT Support & Server Diagnostics";
            TxtVersion.Text = " v" + AppInfo.VersionText;

            _execService.OutputReceived += (s, e) => _output.Enqueue(e.Text);
            _execService.ExecutionCompleted += OnExecutionCompleted;
            _outputTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(80), DispatcherPriority.Background, (s, e) => FlushOutput(), Dispatcher);

            CmbCustomCategory.ItemsSource = new List<string>
            {
                "USB Custom Scripts", "System & Diagnostics", "Performance", "Network & Connectivity", "Storage & Disks",
                "Printers & Devices", "Users & Accounts", "Active Directory", "Windows Server & AD", "Virtualization & Cluster",
                "Security & Defender", "Updates & Patching", "Microsoft 365 & Office", "Remote Support",
                "Repair & Maintenance", "Automation & PowerShell", "App Installers", "Windows Tools & Settings"
            };
            CmbCustomCategory.SelectedIndex = 0;

            BuildThemeButtons();
            FitToScreen();
            Loaded += MainWindow_Loaded;
            PreviewKeyDown += MainWindow_KeyDown;
        }

        private void FitToScreen()
        {
            var area = SystemParameters.WorkArea;
            if (area.Width <= 0 || area.Height <= 0) return;
            Width = Math.Max(MinWidth, Math.Min(1280, area.Width - 24));
            Height = Math.Max(MinHeight, Math.Min(760, area.Height - 24));
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            ReloadAllCommands();
            await RefreshSystemSpecsAsync();
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            bool inConsole = TxtConsoleOutput.IsKeyboardFocusWithin || TxtFindOutput.IsKeyboardFocusWithin;
            if (e.Key == Key.F && (Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift) || (Keyboard.Modifiers == ModifierKeys.Control && inConsole)))
            {
                FocusOutputSearch();
                e.Handled = true;
            }
            else if (e.Key == Key.F3)
            {
                StepMatch(Keyboard.Modifiers == ModifierKeys.Shift ? -1 : 1);
                e.Handled = true;
            }
            else if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
            {
                TxtSearch.Focus();
                TxtSearch.SelectAll();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                foreach (var modal in new[] { ModalPreRun, ModalInfo, ModalAddCustom, ModalSettings, ModalUpdate })
                {
                    if (modal.Visibility != Visibility.Visible) continue;
                    if (modal != ModalUpdate || !_isUpdating) modal.Visibility = Visibility.Collapsed;
                    e.Handled = true;
                    return;
                }
                if (inConsole) TxtFindOutput.Clear();
            }
        }

        #region Themes
        private void BuildThemeButtons()
        {
            ThemesPanel.Children.Clear();
            foreach (var theme in _themeService.AvailableThemes)
            {
                string key = theme.Key;
                var btn = new Button { Content = "[*] " + theme.DisplayName, Tag = key, Margin = new Thickness(0, 0, 0, 8), Padding = new Thickness(14, 8, 14, 8) };
                btn.Click += (s, ev) =>
                {
                    _themeService.SetTheme(key);
                    HighlightTheme();
                };
                ThemesPanel.Children.Add(btn);
            }
            HighlightTheme();
        }

        private void HighlightTheme()
        {
            foreach (Button b in ThemesPanel.Children) SetActive(b, (string)b.Tag == _themeService.CurrentTheme.Key);
        }

        private void SetActive(Button button, bool active)
        {
            button.Style = (Style)FindResource(active ? "RetroAccentBtn" : "RetroBtn");
        }

        private void BtnOpenSettings_Click(object sender, RoutedEventArgs e)
        {
            ModalSettings.Visibility = Visibility.Visible;
        }

        private void BtnCloseSettings_Click(object sender, RoutedEventArgs e)
        {
            ModalSettings.Visibility = Visibility.Collapsed;
        }
        #endregion

        #region Screenshots (--screenshot)
        public void ApplyTheme(string themeKey)
        {
            _themeService.SelectTheme(themeKey);
            HighlightTheme();
            UpdateLayout();
        }

        public void PrepareForScreenshot(string demoOutput)
        {
            _demoMode = true;
            _themeService.Settings.Favorites.Clear();
            _themeService.Settings.Recent.Clear();
            ReloadAllCommands();
            ShowSpecs(new SystemSpecs
            {
                ComputerName = "WIN-SRV2022-DC01", DomainOrWorkgroup = "CORP", UserName = "Administrator", IsAdmin = true,
                OsName = "Windows Server 2022 Datacenter", UptimeFormatted = "42d 18h", CpuName = "Intel Xeon Gold 6248R",
                UsedRamGB = 34.2, TotalRamGB = 64, RamUsagePercent = 53,
                IpAddress = "192.168.10.45", Gateway = "192.168.10.1", MacAddress = "00:15:5D:7A:89:2B", ActiveAdapterName = "Production-LAN",
                Drives = new List<DriveInfoItem> { new DriveInfoItem { Name = "C:", FreeSpaceGB = 212, FreePercent = 44, StatusColor = "#00FF66" } }
            });
            TxtConsoleOutput.Text = demoOutput;
            TxtTerminalStatus.Text = "ACTIVE AUDIT";
            TxtRunningCommand.Text = "[ipconfig /all]";
            UpdateLayout();
        }

        public void ShowDialogForScreenshot(string dialog, string commandId)
        {
            ModalInfo.Visibility = ModalPreRun.Visibility = Visibility.Collapsed;
            var button = new Button { Tag = _allCommands.FirstOrDefault(c => c.Id == commandId) };
            if (dialog == "info") BtnInfo_Click(button, null);
            else if (dialog == "prerun") ShowPreRun((CommandItem)button.Tag, false);
            else if (dialog == "find") TxtFindOutput.Text = commandId;
        }

        public void SaveVisualScreenshot(string filePath)
        {
            // Lets bindings and virtualized rows finish before the picture is taken.
            Dispatcher.Invoke(new Action(() => { }), DispatcherPriority.ApplicationIdle);
            UpdateLayout();
            var root = (FrameworkElement)Content;
            var bitmap = new System.Windows.Media.Imaging.RenderTargetBitmap((int)root.ActualWidth, (int)root.ActualHeight, 96, 96, PixelFormats.Pbgra32);
            var background = new DrawingVisual();
            using (var dc = background.RenderOpen()) dc.DrawRectangle(Background, null, new Rect(root.RenderSize));
            bitmap.Render(background);
            bitmap.Render(root);
            var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
            encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmap));
            using (var fs = File.Create(filePath)) encoder.Save(fs);
        }
        #endregion

        #region System information
        private async Task RefreshSystemSpecsAsync()
        {
            if (_demoMode) return;
            BtnRefreshSpecs.IsEnabled = false;
            TxtPcName.Text = "HOST: SCANNING...";
            var specs = await Task.Run(() => _sysInfoService.GatherSystemSpecs());
            if (!_demoMode) ShowSpecs(specs);
            BtnRefreshSpecs.IsEnabled = true;
        }

        private void ShowSpecs(SystemSpecs specs)
        {
            _currentSpecs = specs;
            _isAdmin = specs.IsAdmin;

            TxtPcName.Text = "HOST: " + specs.ComputerName;
            TxtUserDomain.Text = string.Format("USER: {0}\\{1}", specs.DomainOrWorkgroup, specs.UserName);
            TxtOsName.Text = specs.OsName;
            TxtUptime.Text = specs.UptimeFormatted;
            TxtCpu.Text = specs.CpuName;
            TxtRamSummary.Text = string.Format("RAM: {0:F1}/{1:F1}GB ({2}%)", specs.UsedRamGB, specs.TotalRamGB, specs.RamUsagePercent);
            TxtIp.Text = specs.IpAddress;
            TxtGateway.Text = specs.Gateway;
            TxtMac.Text = specs.MacAddress;
            TxtAdapterName.Text = string.Format("[{0}]", specs.ActiveAdapterName);
            DrivesItemsControl.ItemsSource = specs.Drives;

            AdminBadgeText.Text = _isAdmin ? "[ADMIN ELEVATED]" : "[STANDARD USER]";
            BtnElevate.Visibility = _isAdmin ? Visibility.Collapsed : Visibility.Visible;
        }

        private async void BtnRefreshSpecs_Click(object sender, RoutedEventArgs e)
        {
            ReloadAllCommands();
            await RefreshSystemSpecsAsync();
        }

        private void BtnElevate_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Zen Command will restart with Administrator rights.\n\nContinue?", "Restart as Administrator", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                ScriptExecutionService.RelaunchAsAdmin();
        }
        #endregion

        #region Command list
        private void ReloadAllCommands()
        {
            var commands = CommandRepository.GetPredefinedCommands();
            var custom = _configService.LoadCustomButtons();
            // A custom button also has a file in the scripts folder; show it once.
            var customFiles = new HashSet<string>(custom.Select(c => _configService.GetScriptFile(c)), StringComparer.OrdinalIgnoreCase);
            commands.AddRange(_configService.DiscoverUsbScripts().Where(c => !customFiles.Contains(c.SourceFilePath)));
            commands.AddRange(custom);

            var favorites = new HashSet<string>(_themeService.Settings.Favorites);
            foreach (var c in commands) c.IsFavorite = favorites.Contains(c.Id);
            _allCommands = commands;

            BuildTabs();
            BuildCategories();
            ApplyFilter();
        }

        private bool InTab(CommandItem c, string tab)
        {
            switch (tab)
            {
                case TabAll: return true;
                case TabFavorites: return c.IsFavorite;
                case TabRecent: return _themeService.Settings.Recent.Contains(c.Id);
                case TabUsb: return c.IsCustom;
                default: return c.Level == tab;
            }
        }

        private void BuildTabs()
        {
            var tabs = new[]
            {
                new[] { TabAll, "ALL", "Every command" },
                new[] { "L1", "L1 HELPDESK", "First-line support: quick checks and common fixes" },
                new[] { "L2", "L2 DESKTOP", "Second-line support: deeper diagnosis, drivers, accounts and repairs" },
                new[] { "L3", "L3+ SYSADMIN", "Third-line and above: servers, Active Directory, security, cloud and automation" },
                new[] { TabFavorites, "★ FAVORITES", "Commands you marked with a star" },
                new[] { TabRecent, "RECENT", "Commands you ran last" },
                new[] { TabUsb, "MY SCRIPTS", "Your own scripts from the scripts folder" }
            };
            LevelTabsPanel.Children.Clear();
            foreach (var t in tabs)
            {
                var btn = new Button
                {
                    Content = string.Format("[{0} {1}]", t[1], _allCommands.Count(c => InTab(c, t[0]))),
                    Tag = t[0], ToolTip = t[2], Margin = new Thickness(0, 0, 5, 4), Padding = new Thickness(7, 3, 7, 3)
                };
                btn.Click += (s, e) =>
                {
                    _selectedTab = (string)((Button)s).Tag;
                    BuildTabs();
                    BuildCategories();
                    ApplyFilter();
                };
                SetActive(btn, t[0] == _selectedTab);
                LevelTabsPanel.Children.Add(btn);
            }
        }

        private void BuildCategories()
        {
            string previous = SelectedCategory;
            var items = new List<ComboBoxItem> { new ComboBoxItem { Content = AllCategories, Tag = AllCategories } };
            items.AddRange(_allCommands.Where(c => InTab(c, _selectedTab)).GroupBy(c => c.Category).OrderBy(g => g.Key)
                .Select(g => new ComboBoxItem { Content = string.Format("{0} ({1})", g.Key, g.Count()), Tag = g.Key }));
            _updatingCategories = true;
            CmbCategory.ItemsSource = items;
            CmbCategory.SelectedItem = items.FirstOrDefault(i => (string)i.Tag == previous) ?? items[0];
            _updatingCategories = false;
        }

        private string SelectedCategory
        {
            get
            {
                var item = CmbCategory.SelectedItem as ComboBoxItem;
                return item == null ? AllCategories : (string)item.Tag;
            }
        }

        private void CmbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_updatingCategories) ApplyFilter();
        }

        private void ApplyFilter()
        {
            string category = SelectedCategory;
            // Every word must match somewhere, so "printer default" finds "Set Default Printer".
            var words = (TxtSearch.Text ?? "").ToLowerInvariant().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            var found = _allCommands
                .Where(c => InTab(c, _selectedTab) && (category == AllCategories || c.Category == category))
                .Select(c => new { Command = c, Score = Score(c, words) })
                .Where(x => x.Score > 0);
            if (words.Length > 0) found = found.OrderByDescending(x => x.Score);
            else if (_selectedTab == TabRecent) found = found.OrderBy(x => _themeService.Settings.Recent.IndexOf(x.Command.Id));

            var list = found.Select(x => x.Command).ToList();
            CommandsItemsControl.ItemsSource = list;
            TxtResultsCount.Text = list.Count + (list.Count == 1 ? " COMMAND" : " COMMANDS");
            TxtNoResults.Visibility = list.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            TxtNoResults.Text = words.Length > 0 ? "No command matches your search. Try fewer words, or choose the ALL tab and all categories."
                : _selectedTab == TabFavorites ? "No favorites yet. Click the ☆ on a command to add it here."
                : _selectedTab == TabRecent ? "Commands you run will appear here."
                : "Nothing here yet. Use [➕ SCRIPT] to add your own.";

            if (CommandsItemsControl.IsLoaded)
            {
                var scroll = CommandsItemsControl.Template.FindName("CommandsScrollViewer", CommandsItemsControl) as ScrollViewer;
                if (scroll != null) scroll.ScrollToTop();
            }
        }

        private static int Score(CommandItem c, string[] words)
        {
            int score = 1;
            foreach (string w in words)
            {
                if (Has(c.Title, w)) score += 10;
                else if (Has(c.Tags, w)) score += 5;
                else if (Has(c.Description, w) || Has(c.Usage, w) || Has(c.Category, w)) score += 2;
                else if (Has(c.Script, w)) score += 1;
                else return 0;
            }
            return score;
        }

        private static bool Has(string text, string word)
        {
            return text != null && text.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            bool hasText = !string.IsNullOrEmpty(TxtSearch.Text);
            TxtSearchPlaceholder.Visibility = hasText ? Visibility.Collapsed : Visibility.Visible;
            BtnClearSearch.Visibility = hasText ? Visibility.Visible : Visibility.Collapsed;
            ApplyFilter();
        }

        private void BtnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = "";
            TxtSearch.Focus();
        }

        private static CommandItem CommandOf(object sender)
        {
            var button = sender as Button;
            return button == null ? null : button.Tag as CommandItem;
        }

        private void BtnFavorite_Click(object sender, RoutedEventArgs e)
        {
            var cmd = CommandOf(sender);
            if (cmd == null) return;
            cmd.IsFavorite = !cmd.IsFavorite;
            _themeService.Settings.Favorites.Remove(cmd.Id);
            if (cmd.IsFavorite) _themeService.Settings.Favorites.Add(cmd.Id);
            _themeService.SaveSettings();
            BuildTabs();
            if (_selectedTab == TabFavorites) { BuildCategories(); ApplyFilter(); }
        }

        private void BtnInfo_Click(object sender, RoutedEventArgs e)
        {
            var cmd = CommandOf(sender);
            if (cmd == null) return;
            var meta = new List<string> { cmd.Category };
            if (cmd.HasLevel) meta.Insert(0, cmd.LevelLabel);
            meta.Add(cmd.IsDanger ? "Caution: can interrupt work or is hard to undo" : cmd.IsChange ? "Makes changes" : cmd.IsCustom ? "Your own script" : "Makes no changes");
            if (cmd.RequiresAdmin) meta.Add("Needs administrator rights");
            if (cmd.Interactive) meta.Add("Opens its own window");
            if (!string.IsNullOrEmpty(cmd.Needs)) meta.Add("Needs module " + cmd.Needs);
            if (cmd.Parameters.Count > 0) meta.Add("Asks for: " + string.Join(", ", cmd.Parameters.Select(p => p.Label)));

            TxtInfoTitle.Text = cmd.Title;
            TxtInfoMeta.Text = string.Join("  |  ", meta);
            TxtInfoDesc.Text = cmd.Description;
            TxtInfoUse.Text = cmd.HasUsage ? cmd.Usage : "Custom script. No usage notes.";
            TxtInfoScript.Text = cmd.Script;
            TxtInfoScript.ScrollToHome();
            BtnInfoRun.Tag = BtnInfoCopy.Tag = cmd;
            ModalInfo.Visibility = Visibility.Visible;
        }

        private void BtnInfoClose_Click(object sender, RoutedEventArgs e)
        {
            ModalInfo.Visibility = Visibility.Collapsed;
        }
        #endregion

        #region Running commands
        private async void BtnRunScript_Click(object sender, RoutedEventArgs e)
        {
            var cmd = CommandOf(sender);
            if (cmd == null) return;
            ModalInfo.Visibility = Visibility.Collapsed;

            if (_execService.IsRunning && !cmd.Interactive)
            {
                ShowStatus("BUSY - WAIT OR PRESS STOP");
                return;
            }

            // A separate window asks for elevation by itself.
            if (cmd.RequiresAdmin && !_isAdmin && !cmd.Interactive)
            {
                var answer = MessageBox.Show(
                    string.Format("'{0}' needs Administrator rights.\n\nYes = restart Zen Command as Administrator\nNo = try without them", cmd.Title),
                    "Administrator Rights Needed", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning);
                if (answer == MessageBoxResult.Yes) ScriptExecutionService.RelaunchAsAdmin();
                if (answer != MessageBoxResult.No) return;
            }
            await PrepareAsync(cmd, cmd.Interactive);
        }

        private async void BtnOpenExternal_Click(object sender, RoutedEventArgs e)
        {
            var cmd = CommandOf(sender);
            if (cmd != null) await PrepareAsync(cmd, true);
        }

        // Asks for parameters and confirmation when the command needs them.
        private async Task PrepareAsync(CommandItem cmd, bool external)
        {
            if (cmd.Parameters.Count == 0 && !cmd.IsDanger)
            {
                await RunAsync(cmd, null, external);
                return;
            }
            ShowPreRun(cmd, external);
        }

        private void ShowPreRun(CommandItem cmd, bool external)
        {
            _preRunCommand = cmd;
            _preRunExternal = external;
            TxtPreRunTitle.Text = cmd.Title;
            TxtPreRunDesc.Text = cmd.Description;
            TxtPreRunUse.Text = cmd.HasUsage ? "USE: " + cmd.Usage : "";
            TxtPreRunError.Text = "";
            PreRunWarning.Visibility = cmd.IsDanger ? Visibility.Visible : Visibility.Collapsed;
            BtnPreRunGo.Style = (Style)FindResource(cmd.IsDanger ? "RetroAlertBtn" : "RetroAccentBtn");

            PreRunFields.Children.Clear();
            foreach (var p in cmd.Parameters)
            {
                var label = new TextBlock { Text = p.Label.ToUpperInvariant(), FontSize = 10, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 8, 0, 3) };
                label.SetResourceReference(TextBlock.ForegroundProperty, "DynTextSecondary");
                var box = new TextBox { Text = p.Default, Tag = p, FontSize = 12, Padding = new Thickness(4, 3, 4, 3), BorderThickness = new Thickness(1) };
                box.SetResourceReference(BackgroundProperty, "DynBgInput");
                box.SetResourceReference(ForegroundProperty, "DynTextPrimary");
                box.SetResourceReference(TextBox.CaretBrushProperty, "DynTextPrimary");
                box.SetResourceReference(BorderBrushProperty, "DynBorderAccent");
                System.Windows.Automation.AutomationProperties.SetName(box, p.Label);
                box.KeyDown += (s, e) =>
                {
                    if (e.Key != Key.Enter) return;
                    e.Handled = true;
                    BtnPreRunGo_Click(s, e);
                };
                PreRunFields.Children.Add(label);
                PreRunFields.Children.Add(box);
            }
            ModalPreRun.Visibility = Visibility.Visible;
            var first = PreRunFields.Children.OfType<TextBox>().FirstOrDefault();
            var ignored = Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
            {
                if (first == null) { BtnPreRunGo.Focus(); return; }
                first.Focus();
                first.SelectAll();
            }));
        }

        private async void BtnPreRunGo_Click(object sender, RoutedEventArgs e)
        {
            var cmd = _preRunCommand;
            if (cmd == null) return;
            var values = new Dictionary<string, string>();
            foreach (var box in PreRunFields.Children.OfType<TextBox>())
            {
                var p = (CommandParameter)box.Tag;
                string value = box.Text.Trim();
                if (value.Length == 0 && !p.Optional)
                {
                    TxtPreRunError.Text = "Please fill in: " + p.Label;
                    box.Focus();
                    return;
                }
                values[p.Name] = value;
            }
            _preRunCommand = null;
            ModalPreRun.Visibility = Visibility.Collapsed;
            await RunAsync(cmd, values, _preRunExternal);
        }

        private void BtnPreRunCancel_Click(object sender, RoutedEventArgs e)
        {
            _preRunCommand = null;
            ModalPreRun.Visibility = Visibility.Collapsed;
        }

        private async Task RunAsync(CommandItem cmd, Dictionary<string, string> values, bool external)
        {
            AddRecent(cmd);
            if (external)
            {
                ShowStatus(_execService.OpenInExternalTerminal(cmd, values) ? "OPENED IN NEW WINDOW" : "COULD NOT OPEN WINDOW");
                return;
            }
            if (_execService.IsRunning)
            {
                ShowStatus("BUSY - WAIT OR PRESS STOP");
                return;
            }

            TxtTerminalStatusIcon.Text = "▶";
            TxtTerminalStatus.Text = "RUNNING";
            TxtRunningCommand.Text = "[" + cmd.Title + "]";
            BtnAbortProcess.Visibility = Visibility.Visible;

            string rule = new string('-', 70);
            _output.Enqueue(rule);
            _lastRunHeader = string.Format("[{0:HH:mm:ss}] > {1}", DateTime.Now, cmd.Title);
            _output.Enqueue(_lastRunHeader);
            if (values != null)
                foreach (var v in values) _output.Enqueue("  " + v.Key + " = " + v.Value);
            _output.Enqueue(rule);

            await _execService.ExecuteCommandAsync(cmd, values);
        }

        private void AddRecent(CommandItem cmd)
        {
            var recent = _themeService.Settings.Recent;
            recent.Remove(cmd.Id);
            recent.Insert(0, cmd.Id);
            if (recent.Count > 20) recent.RemoveRange(20, recent.Count - 20);
            _themeService.SaveSettings();
            BuildTabs();
        }

        private void OnExecutionCompleted(object sender, ExecutionCompletedEventArgs e)
        {
            string icon, status, line;
            if (e.WasCancelled) { icon = "■"; status = "STOPPED"; line = "[STOPPED] Stopped by user"; }
            else if (e.ExitCode != 0) { icon = "✖"; status = "EXIT CODE " + e.ExitCode; line = "[ERROR] Exit code " + e.ExitCode; }
            else if (e.HadErrors) { icon = "▲"; status = "FINISHED WITH ERRORS"; line = "[!] Finished, but some steps reported errors (see above)"; }
            else { icon = "●"; status = "COMPLETED [OK]"; line = "[OK] Finished"; }

            _output.Enqueue(string.Format("{0} ({1:F1}s)", line, e.Duration.TotalSeconds));
            Dispatcher.BeginInvoke(new Action(() =>
            {
                FlushOutput();
                BtnAbortProcess.Visibility = Visibility.Collapsed;
                TxtTerminalStatusIcon.Text = icon;
                TxtTerminalStatus.Text = status;
            }));
        }

        private void FlushOutput()
        {
            if (_output.IsEmpty) return;
            var sb = new StringBuilder();
            string line;
            while (sb.Length < 100000 && _output.TryDequeue(out line)) sb.Append(line).Append("\r\n");

            // Do not pull the view down while the user is reading further up.
            bool atEnd = TxtConsoleOutput.VerticalOffset + TxtConsoleOutput.ViewportHeight >= TxtConsoleOutput.ExtentHeight - 30;
            TxtConsoleOutput.AppendText(sb.ToString());
            if (TxtConsoleOutput.Text.Length > 600000) TxtConsoleOutput.Text = TxtConsoleOutput.Text.Substring(300000);
            if (atEnd) TxtConsoleOutput.ScrollToEnd();
        }

        private void ShowStatus(string text)
        {
            TxtTerminalStatus.Text = text;
        }

        private void BtnAbortProcess_Click(object sender, RoutedEventArgs e)
        {
            _execService.CancelCurrent();
        }

        private void Copy(string text)
        {
            try
            {
                Clipboard.SetDataObject(text, true);
                ShowStatus("COPIED TO CLIPBOARD");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not copy: " + ex.Message, "Copy Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnCopyScript_Click(object sender, RoutedEventArgs e)
        {
            var cmd = CommandOf(sender);
            if (cmd != null) Copy(ScriptBuilder.WithParameters(cmd, null));
        }

        private void BtnCopyTerminal_Click(object sender, RoutedEventArgs e)
        {
            Copy(TxtConsoleOutput.Text);
        }

        private void BtnClearTerminal_Click(object sender, RoutedEventArgs e)
        {
            TxtConsoleOutput.Clear();
            if (_execService.IsRunning) return;
            TxtTerminalStatusIcon.Text = "●";
            TxtTerminalStatus.Text = "CONSOLE READY";
            TxtRunningCommand.Text = "";
        }

        private void BtnSaveLog_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
                Directory.CreateDirectory(dir);
                string name = string.Format("ZenCommand_{0}_{1:yyyyMMdd_HHmmss}.log", Environment.MachineName, DateTime.Now);
                string rule = new string('=', 74);
                var text = new StringBuilder();
                text.AppendLine(rule).AppendLine("ZEN COMMAND v" + AppInfo.VersionText + " - IT SUPPORT TRANSCRIPT").AppendLine(rule);
                text.AppendLine("HOST: " + Environment.MachineName);
                text.AppendLine("OS  : " + (_currentSpecs != null ? _currentSpecs.OsName : "Unknown"));
                text.AppendLine(string.Format("USER: {0}\\{1} (Admin: {2})", Environment.UserDomainName, Environment.UserName, _isAdmin));
                text.AppendLine("TIME: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).AppendLine(rule).AppendLine();
                text.Append(TxtConsoleOutput.Text);
                File.WriteAllText(Path.Combine(dir, name), text.ToString(), Encoding.UTF8);
                ShowStatus("SAVED: logs\\" + name);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the log: " + ex.Message, "Save Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        #endregion

        #region Custom scripts
        private void BtnOpenAddCustom_Click(object sender, RoutedEventArgs e)
        {
            InputCustomTitle.Text = "";
            InputCustomDesc.Text = "";
            InputCustomScript.Text = "";
            InputCustomIcon.Text = "⚡";
            ChkCustomAdmin.IsChecked = false;
            RadioPowerShell.IsChecked = true;
            ModalAddCustom.Visibility = Visibility.Visible;
            InputCustomTitle.Focus();
        }

        private void BtnCancelCustom_Click(object sender, RoutedEventArgs e)
        {
            ModalAddCustom.Visibility = Visibility.Collapsed;
        }

        private void BtnSaveCustom_Click(object sender, RoutedEventArgs e)
        {
            string title = InputCustomTitle.Text.Trim();
            string script = InputCustomScript.Text.Trim();
            if (title.Length == 0 || script.Length == 0)
            {
                MessageBox.Show("Please enter a title and the script.", "Missing Information", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string description = InputCustomDesc.Text.Trim();
            string icon = InputCustomIcon.Text.Trim();
            var item = new CommandItem
            {
                Title = title,
                Category = CmbCustomCategory.SelectedItem as string ?? "USB Custom Scripts",
                Description = description.Length == 0 ? "Custom IT support script" : description,
                Script = script,
                Interpreter = RadioBatch.IsChecked == true ? "Batch" : "PowerShell",
                RequiresAdmin = ChkCustomAdmin.IsChecked == true,
                Icon = icon.Length == 0 ? "⚡" : icon,
                IsCustom = true,
                Tags = "custom, usb"
            };
            if (!_configService.SaveCustomButton(item))
            {
                MessageBox.Show("The script could not be saved. Check that the drive is not write-protected.", "Save Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            ModalAddCustom.Visibility = Visibility.Collapsed;
            ReloadAllCommands();
            ShowStatus("SCRIPT SAVED: " + title);
        }

        private void BtnDeleteCustom_Click(object sender, RoutedEventArgs e)
        {
            var cmd = CommandOf(sender);
            if (cmd == null) return;
            if (MessageBox.Show(string.Format("Permanently delete '{0}'?\n\nThis also deletes the file:\n{1}", cmd.Title, _configService.GetScriptFile(cmd)),
                "Delete Script", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            try { _configService.DeleteScript(cmd); }
            catch (Exception ex) { MessageBox.Show("Could not delete the script: " + ex.Message, "Delete Failed", MessageBoxButton.OK, MessageBoxImage.Error); }
            ReloadAllCommands();
        }
        #endregion

        #region Update
        private async void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            ModalUpdate.Visibility = Visibility.Visible;
            if (_isUpdating) return;
            _pendingRelease = null;
            BtnUpdateInstall.Visibility = Visibility.Collapsed;
            TxtUpdateNotes.Visibility = Visibility.Collapsed;
            UpdateProgress.Visibility = Visibility.Collapsed;
            BtnUpdate.IsEnabled = false;
            TxtUpdateStatus.Text = "Checking GitHub for a newer version...";
            try
            {
                var release = await UpdateService.GetLatestAsync();
                if (!UpdateService.IsNewer(release.Version, AppInfo.Version))
                {
                    TxtUpdateStatus.Text = string.Format("You have the latest version (v{0}).", AppInfo.VersionText);
                }
                else
                {
                    _pendingRelease = release;
                    TxtUpdateStatus.Text = string.Format("Version {0} is available. You have {1}.\nYour settings, logs, installers and own scripts are kept.", release.Version, AppInfo.VersionText);
                    TxtUpdateNotes.Text = release.Notes;
                    TxtUpdateNotes.Visibility = Visibility.Visible;
                    BtnUpdateInstall.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                AppInfo.Log("Update check failed: " + ex);
                TxtUpdateStatus.Text = "Could not check for updates. Is this computer online?\n" + ex.Message;
            }
            finally { BtnUpdate.IsEnabled = true; }
        }

        private async void BtnUpdateInstall_Click(object sender, RoutedEventArgs e)
        {
            if (_pendingRelease == null || _isUpdating) return;
            if (_execService.IsRunning)
            {
                TxtUpdateStatus.Text = "A command is still running. Wait for it or stop it, then install the update.";
                return;
            }
            _isUpdating = true;
            BtnUpdateInstall.IsEnabled = BtnUpdateClose.IsEnabled = false;
            UpdateProgress.Visibility = Visibility.Visible;
            TxtUpdateStatus.Text = "Downloading and installing...";
            try
            {
                var updater = new UpdateService(Process.GetCurrentProcess().MainModule.FileName);
                await updater.DownloadAndInstallAsync(_pendingRelease, p => Dispatcher.BeginInvoke(new Action(() => UpdateProgress.Value = p)));
                updater.Restart();
                Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                AppInfo.Log("Update failed: " + ex);
                TxtUpdateStatus.Text = "The update failed: " + ex.Message;
                UpdateProgress.Visibility = Visibility.Collapsed;
            }
            finally
            {
                _isUpdating = false;
                BtnUpdateInstall.IsEnabled = BtnUpdateClose.IsEnabled = true;
            }
        }

        private void BtnUpdateClose_Click(object sender, RoutedEventArgs e)
        {
            ModalUpdate.Visibility = Visibility.Collapsed;
        }
        #endregion
    }
}
