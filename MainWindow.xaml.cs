using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ZenCommand.Models;
using ZenCommand.Services;

namespace ZenCommand
{
    public partial class MainWindow : Window
    {
        private readonly SystemInfoService _sysInfoService;
        private readonly ScriptExecutionService _execService;
        private readonly ConfigService _configService;
        private readonly ThemeService _themeService;

        private List<CommandItem> _allCommands;
        private List<CommandItem> _filteredCommands;
        private string _selectedCategory = "ALL";
        private bool _isAdmin = false;
        private SystemSpecs _currentSpecs;

        public MainWindow()
        {
            InitializeComponent();

            _sysInfoService = new SystemInfoService();
            _execService = new ScriptExecutionService();
            _configService = new ConfigService();
            _themeService = new ThemeService();

            _allCommands = new List<CommandItem>();
            _filteredCommands = new List<CommandItem>();

            // Wire execution service events
            _execService.OutputReceived += OnExecutionOutputReceived;
            _execService.ExecutionCompleted += OnExecutionCompleted;

            // Load Categories in Custom Dialog
            CmbCustomCategory.ItemsSource = new List<string>
            {
                "Windows Tools & Settings",
                "System & Diagnostics",
                "Network & Connectivity",
                "Storage & Disks",
                "Windows Server & AD",
                "Repair & Maintenance",
                "App Installers",
                "USB Custom Scripts"
            };
            CmbCustomCategory.SelectedIndex = 7;

            // Build Theme Selector in Settings
            BuildThemeButtons();

            EnsureWindowFitsScreen();

            SourceInitialized += (s, e) => EnsureWindowFitsScreen();
            Loaded += MainWindow_Loaded;
            KeyDown += MainWindow_KeyDown;
        }

        private void EnsureWindowFitsScreen()
        {
            try
            {
                var workArea = SystemParameters.WorkArea;
                if (workArea.Width > 0 && workArea.Height > 0)
                {
                    double targetWidth = Math.Min(1150, workArea.Width - 24);
                    double targetHeight = Math.Min(600, workArea.Height - 24);
                    Width = targetWidth;
                    Height = targetHeight;
                    Left = workArea.Left + Math.Max(0, (workArea.Width - targetWidth) / 2);
                    Top = workArea.Top + Math.Max(0, (workArea.Height - targetHeight) / 2);
                    
                    try
                    {
                        File.AppendAllText("app_debug.log", string.Format("[{0}] EnsureWindowFitsScreen: WorkArea=[{1},{2},{3},{4}], Window=[Left={5},Top={6},W={7},H={8}]\n",
                            DateTime.Now, workArea.Left, workArea.Top, workArea.Width, workArea.Height, Left, Top, Width, Height));
                    }
                    catch { }
                }
            }
            catch { }
        }

        private void CommandsScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            var scv = sender as ScrollViewer;
            if (scv != null)
            {
                scv.ScrollToVerticalOffset(scv.VerticalOffset - (e.Delta * 0.45));
                e.Handled = true;
            }
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            EnsureWindowFitsScreen();
            try
            {
                File.AppendAllText("app_debug.log", string.Format("[{0}] MainWindow_Loaded: ActualLeft={1}, ActualTop={2}, ActualW={3}, ActualH={4}, RestoreBounds={5}\n",
                    DateTime.Now, Left, Top, ActualWidth, ActualHeight, RestoreBounds));
            }
            catch { }
            await RefreshSystemSpecsAsync();
            ReloadAllCommands();
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                TxtSearch.Focus();
                TxtSearch.SelectAll();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                if (ModalAddCustom.Visibility == Visibility.Visible)
                {
                    ModalAddCustom.Visibility = Visibility.Collapsed;
                    e.Handled = true;
                }
                else if (ModalSettings.Visibility == Visibility.Visible)
                {
                    ModalSettings.Visibility = Visibility.Collapsed;
                    e.Handled = true;
                }
            }
        }

        #region Theme Management
        private void BuildThemeButtons()
        {
            ThemesPanel.Children.Clear();

            foreach (var theme in _themeService.AvailableThemes)
            {
                var themeItem = theme; // closure capture

                var btn = new Button
                {
                    Content = string.Format("[*] {0}", theme.DisplayName),
                    Tag = theme.Key,
                    Margin = new Thickness(0, 0, 0, 8),
                    Padding = new Thickness(14, 8, 14, 8),
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Cursor = Cursors.Hand
                };

                UpdateThemeButtonHighlight(btn, theme.Key == _themeService.CurrentTheme.Key);

                btn.Click += (s, ev) =>
                {
                    _themeService.SetTheme(themeItem.Key);
                    foreach (Button b in ThemesPanel.Children)
                    {
                        UpdateThemeButtonHighlight(b, (string)b.Tag == _themeService.CurrentTheme.Key);
                    }
                    BuildCategoryPills();
                };

                ThemesPanel.Children.Add(btn);
            }
        }

        private void UpdateThemeButtonHighlight(Button btn, bool isActive)
        {
            btn.Style = (Style)FindResource(isActive ? "RetroAccentBtn" : "RetroBtn");
        }

        private void BtnOpenSettings_Click(object sender, RoutedEventArgs e)
        {
            ModalSettings.Visibility = Visibility.Visible;
        }

        private void BtnCloseSettings_Click(object sender, RoutedEventArgs e)
        {
            ModalSettings.Visibility = Visibility.Collapsed;
        }

        public void ApplyTheme(string themeKey)
        {
            _themeService.SetTheme(themeKey);
            BuildCategoryPills();
            UpdateLayout();
        }

        public void PrepareForScreenshot(string demoOutput)
        {
            ReloadAllCommands();
            TxtPcName.Text = "HOST: WIN-SRV2022-DC01";
            TxtUserDomain.Text = "USER: CORP\\Administrator";
            TxtOsName.Text = "Windows Server 2022 Datacenter";
            TxtUptime.Text = "42d 18h";
            TxtCpu.Text = "Intel Xeon Gold 6248R";
            TxtRamSummary.Text = "RAM: 34.2/64.0GB (53%)";
            TxtIp.Text = "192.168.10.45";
            TxtGateway.Text = "192.168.10.1";
            TxtMac.Text = "00:15:5D:7A:89:2B";
            TxtAdapterName.Text = "[Production-LAN]";
            AdminBadgeText.Text = "[ADMIN ELEVATED]";
            AdminBadgeText.Foreground = (Brush)new BrushConverter().ConvertFromString("#00FF66");
            BtnElevate.Visibility = Visibility.Collapsed;

            TxtConsoleOutput.Text = demoOutput;
            TxtTerminalStatus.Text = "ACTIVE AUDIT";
            TxtRunningCommand.Text = "[ipconfig /all]";
            UpdateLayout();
        }

        public void SaveVisualScreenshot(string filePath)
        {
            UpdateLayout();
            int w = (int)(ActualWidth > 0 ? ActualWidth : Width);
            int h = (int)(ActualHeight > 0 ? ActualHeight : Height);
            if (w <= 0) w = 1150;
            if (h <= 0) h = 600;

            var rtb = new System.Windows.Media.Imaging.RenderTargetBitmap(w, h, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
            rtb.Render(this);
            var enc = new System.Windows.Media.Imaging.PngBitmapEncoder();
            enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(rtb));
            using (var fs = File.OpenWrite(filePath))
            {
                enc.Save(fs);
            }
        }
        #endregion

        #region System Specs Gathering
        private async Task RefreshSystemSpecsAsync()
        {
            BtnRefreshSpecs.IsEnabled = false;
            TxtPcName.Text = "HOST: SCANNING...";
            TxtOsName.Text = "GATHERING SPECS...";

            await Task.Run(() =>
            {
                _currentSpecs = _sysInfoService.GatherSystemSpecs();
            });

            _isAdmin = _currentSpecs.IsAdmin;

            // Update UI
            TxtPcName.Text = string.Format("HOST: {0}", _currentSpecs.ComputerName);
            TxtUserDomain.Text = string.Format("USER: {0}\\{1}", _currentSpecs.DomainOrWorkgroup, _currentSpecs.UserName);
            TxtOsName.Text = _currentSpecs.OsName;
            TxtUptime.Text = _currentSpecs.UptimeFormatted;

            TxtCpu.Text = _currentSpecs.CpuName;
            TxtRamSummary.Text = string.Format("RAM: {0:F1}/{1:F1}GB ({2}%)", _currentSpecs.UsedRamGB, _currentSpecs.TotalRamGB, _currentSpecs.RamUsagePercent);

            TxtIp.Text = _currentSpecs.IpAddress;
            TxtGateway.Text = _currentSpecs.Gateway;
            TxtMac.Text = _currentSpecs.MacAddress;
            TxtAdapterName.Text = string.Format("[{0}]", _currentSpecs.ActiveAdapterName);

            // Admin Badge
            if (_isAdmin)
            {
                AdminBadgeText.Text = "[ADMIN ELEVATED]";
                AdminBadgeText.Foreground = (Brush)new BrushConverter().ConvertFromString("#00FF66");
                BtnElevate.Visibility = Visibility.Collapsed;
            }
            else
            {
                AdminBadgeText.Text = "[STANDARD USER]";
                AdminBadgeText.Foreground = (Brush)new BrushConverter().ConvertFromString("#FFB000");
                BtnElevate.Visibility = Visibility.Visible;
            }

            // Drives List
            DrivesItemsControl.ItemsSource = _currentSpecs.Drives;

            BtnRefreshSpecs.IsEnabled = true;
        }

        private async void BtnRefreshSpecs_Click(object sender, RoutedEventArgs e)
        {
            await RefreshSystemSpecsAsync();
        }

        private void BtnElevate_Click(object sender, RoutedEventArgs e)
        {
            var res = MessageBox.Show("Zen Command will relaunch with Administrator privileges.\n\nContinue?", "Relaunch as Administrator", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res == MessageBoxResult.Yes)
            {
                ScriptExecutionService.RelaunchAsAdmin();
            }
        }
        #endregion

        #region Commands & Filtering
        private void ReloadAllCommands()
        {
            _allCommands.Clear();

            // 1. Built-in predefined commands & tools
            _allCommands.AddRange(CommandRepository.GetPredefinedCommands());

            // 2. Discovered scripts in USB scripts/ folder
            var usbScripts = _configService.DiscoverUsbScripts();
            _allCommands.AddRange(usbScripts);

            // 3. User custom buttons from config
            var customButtons = _configService.LoadCustomButtons();
            foreach (var btn in customButtons)
            {
                if (!_allCommands.Any(c => c.Id == btn.Id))
                {
                    _allCommands.Add(btn);
                }
            }

            BuildCategoryPills();
            ApplyFilter();
        }

        private void BuildCategoryPills()
        {
            CategoryPillsPanel.Children.Clear();

            var categories = new List<string> { "ALL" };
            var grouped = _allCommands.Select(c => c.Category).Distinct().OrderBy(c => c);
            categories.AddRange(grouped);

            foreach (var cat in categories)
            {
                string catName = cat;
                int count = catName == "ALL" ? _allCommands.Count : _allCommands.Count(c => c.Category == catName);

                var btn = new Button
                {
                    Content = string.Format("[{0} ({1})]", catName.ToUpper(), count),
                    Tag = catName,
                    Margin = new Thickness(0, 0, 6, 0),
                    Padding = new Thickness(10, 4, 10, 4),
                    FontSize = 11,
                    FontWeight = FontWeights.Bold,
                    Cursor = Cursors.Hand
                };

                btn.Click += CategoryPill_Click;
                UpdateCategoryButtonStyle(btn, catName == _selectedCategory);

                CategoryPillsPanel.Children.Add(btn);
            }
        }

        private void UpdateCategoryButtonStyle(Button btn, bool isSelected)
        {
            btn.Style = (Style)FindResource(isSelected ? "RetroAccentBtn" : "RetroBtn");
        }

        private void CategoryPill_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                string cat = btn.Tag as string;
                if (cat != null)
                {
                    _selectedCategory = cat;
                    foreach (Button child in CategoryPillsPanel.Children)
                    {
                        UpdateCategoryButtonStyle(child, (string)child.Tag == _selectedCategory);
                    }
                    ApplyFilter();
                }
            }
        }

        private void ApplyFilter()
        {
            string query = (TxtSearch.Text ?? "").Trim().ToLower();

            _filteredCommands = _allCommands.Where(cmd =>
            {
                // Category match
                if (_selectedCategory != "ALL" && !cmd.Category.Equals(_selectedCategory, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                // Text search query match
                if (!string.IsNullOrEmpty(query))
                {
                    bool matchTitle = cmd.Title != null && cmd.Title.ToLower().Contains(query);
                    bool matchDesc = cmd.Description != null && cmd.Description.ToLower().Contains(query);
                    bool matchTags = cmd.Tags != null && cmd.Tags.ToLower().Contains(query);
                    bool matchCategory = cmd.Category != null && cmd.Category.ToLower().Contains(query);
                    bool matchScript = cmd.Script != null && cmd.Script.ToLower().Contains(query);

                    return matchTitle || matchDesc || matchTags || matchCategory || matchScript;
                }

                return true;
            }).ToList();

            CommandsItemsControl.ItemsSource = _filteredCommands;
            TxtResultsCount.Text = string.Format("{0} COMMANDS", _filteredCommands.Count);
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            bool hasText = !string.IsNullOrEmpty(TxtSearch.Text);
            TxtSearchPlaceholder.Visibility = hasText ? Visibility.Collapsed : Visibility.Visible;
            BtnClearSearch.Visibility = hasText ? Visibility.Visible : Visibility.Collapsed;
            ApplyFilter();
        }

        private void TxtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            TxtSearchPlaceholder.Visibility = !string.IsNullOrEmpty(TxtSearch.Text) ? Visibility.Collapsed : Visibility.Visible;
        }

        private void TxtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            TxtSearchPlaceholder.Visibility = !string.IsNullOrEmpty(TxtSearch.Text) ? Visibility.Collapsed : Visibility.Visible;
        }

        private void BtnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = "";
            TxtSearch.Focus();
        }
        #endregion

        #region Script Execution & Live Console
        private async void BtnRunScript_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;
            CommandItem cmd = btn.Tag as CommandItem;
            if (cmd == null) return;

            if (cmd.RequiresAdmin && !_isAdmin)
            {
                var prompt = MessageBox.Show(
                    string.Format("'{0}' requires Administrator privileges.\n\nElevate Zen Command now?", cmd.Title),
                    "Administrator Privileges Required",
                    MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Warning);

                if (prompt == MessageBoxResult.Yes)
                {
                    ScriptExecutionService.RelaunchAsAdmin();
                    return;
                }
                if (prompt == MessageBoxResult.Cancel)
                {
                    return;
                }
            }

            TxtTerminalStatusIcon.Text = "▶";
            TxtTerminalStatus.Text = "EXECUTING";
            TxtRunningCommand.Text = string.Format("[{0}]", cmd.Title);
            BtnAbortProcess.Visibility = Visibility.Visible;

            AppendTerminalLine(string.Format("----------------------------------------------------------------------"), false);
            AppendTerminalLine(string.Format("[{0}] > {1}", DateTime.Now.ToString("HH:mm:ss"), cmd.Title), false);
            AppendTerminalLine(string.Format("----------------------------------------------------------------------"), false);

            await _execService.ExecuteCommandAsync(cmd);
        }

        private void BtnOpenExternal_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;
            CommandItem cmd = btn.Tag as CommandItem;
            if (cmd == null) return;

            _execService.OpenInExternalTerminal(cmd);
        }

        private void BtnCopyScript_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;
            CommandItem cmd = btn.Tag as CommandItem;
            if (cmd == null) return;

            try
            {
                Clipboard.SetText(cmd.Script);
                MessageBox.Show("Script command copied to clipboard.", "Copied", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not copy: " + ex.Message);
            }
        }

        private void BtnDeleteCustom_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;
            CommandItem cmd = btn.Tag as CommandItem;
            if (cmd == null) return;

            var confirm = MessageBox.Show(string.Format("Delete custom script '{0}'?", cmd.Title),
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm == MessageBoxResult.Yes)
            {
                _configService.DeleteCustomButton(cmd.Id);
                ReloadAllCommands();
            }
        }

        private void OnExecutionOutputReceived(object sender, ExecutionOutputEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                AppendTerminalLine(e.Text, e.IsError);
            });
        }

        private void OnExecutionCompleted(object sender, ExecutionCompletedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                BtnAbortProcess.Visibility = Visibility.Collapsed;
                if (e.WasCancelled)
                {
                    TxtTerminalStatusIcon.Text = "■";
                    TxtTerminalStatus.Text = "ABORTED";
                    AppendTerminalLine(string.Format("[ABORTED] Execution cancelled by user ({0:F1}s)", e.Duration.TotalSeconds), true);
                }
                else if (e.ExitCode == 0)
                {
                    TxtTerminalStatusIcon.Text = "●";
                    TxtTerminalStatus.Text = "COMPLETED [OK]";
                    AppendTerminalLine(string.Format("[OK] Exit Code 0 ({0:F1}s)", e.Duration.TotalSeconds), false);
                }
                else
                {
                    TxtTerminalStatusIcon.Text = "✖";
                    TxtTerminalStatus.Text = string.Format("EXIT CODE {0}", e.ExitCode);
                    AppendTerminalLine(string.Format("[ERROR] Exit Code {0} ({1:F1}s)", e.ExitCode, e.Duration.TotalSeconds), true);
                }
            });
        }

        private void AppendTerminalLine(string text, bool isError)
        {
            if (TxtConsoleOutput.Text.Length > 200000)
            {
                TxtConsoleOutput.Text = TxtConsoleOutput.Text.Substring(100000);
            }

            TxtConsoleOutput.AppendText(text + "\n");
            TxtConsoleOutput.ScrollToEnd();
        }

        private void BtnAbortProcess_Click(object sender, RoutedEventArgs e)
        {
            _execService.CancelCurrent();
        }

        private void BtnCopyTerminal_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Clipboard.SetText(TxtConsoleOutput.Text);
                MessageBox.Show("Console output copied to clipboard.", "Copied", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch { }
        }

        private void BtnClearTerminal_Click(object sender, RoutedEventArgs e)
        {
            TxtConsoleOutput.Clear();
            TxtTerminalStatusIcon.Text = "●";
            TxtTerminalStatus.Text = "CONSOLE READY";
            TxtRunningCommand.Text = "";
        }

        private void BtnSaveLog_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string logsDir = Path.Combine(appDir, "logs");
                if (!Directory.Exists(logsDir))
                {
                    Directory.CreateDirectory(logsDir);
                }

                string pc = (_currentSpecs != null && !string.IsNullOrEmpty(_currentSpecs.ComputerName)) ? _currentSpecs.ComputerName : "PC";
                string fileName = string.Format("ZenCommand_{0}_{1}.log", pc, DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                string filePath = Path.Combine(logsDir, fileName);

                var header = new StringBuilder();
                header.AppendLine("==========================================================================");
                header.AppendLine("ZEN COMMAND - IT SUPPORT EXECUTION TRANSCRIPT");
                header.AppendLine("==========================================================================");
                header.AppendLine(string.Format("HOST: {0}", _currentSpecs != null ? _currentSpecs.ComputerName : "Unknown"));
                header.AppendLine(string.Format("OS  : {0}", _currentSpecs != null ? _currentSpecs.OsName : "Unknown"));
                header.AppendLine(string.Format("USER: {0}\\{1} (Admin: {2})", 
                    _currentSpecs != null ? _currentSpecs.DomainOrWorkgroup : "", 
                    _currentSpecs != null ? _currentSpecs.UserName : "", 
                    _isAdmin));
                header.AppendLine(string.Format("TIME: {0}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
                header.AppendLine("==========================================================================");
                header.AppendLine();
                header.Append(TxtConsoleOutput.Text);

                File.WriteAllText(filePath, header.ToString());
                MessageBox.Show(string.Format("Log file saved successfully:\n\nlogs\\{0}", fileName), "Log Saved", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving log: " + ex.Message, "Save Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        #endregion

        #region Custom Button Creator Modal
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

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Please enter a title for the script.", "Missing Title", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrEmpty(script))
            {
                MessageBox.Show("Please enter script commands.", "Missing Script", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var item = new CommandItem
            {
                Title = title,
                Category = CmbCustomCategory.SelectedItem as string ?? "USB Custom Scripts",
                Description = string.IsNullOrEmpty(InputCustomDesc.Text.Trim()) ? "Custom IT Support Script" : InputCustomDesc.Text.Trim(),
                Script = script,
                Interpreter = (RadioBatch.IsChecked == true) ? "Batch" : "PowerShell",
                RequiresAdmin = ChkCustomAdmin.IsChecked == true,
                Icon = string.IsNullOrEmpty(InputCustomIcon.Text.Trim()) ? "⚡" : InputCustomIcon.Text.Trim(),
                IsCustom = true,
                Tags = "custom, usb, " + title.ToLower()
            };

            _configService.SaveCustomButton(item);
            ModalAddCustom.Visibility = Visibility.Collapsed;

            ReloadAllCommands();
            MessageBox.Show(string.Format("Script button '{0}' saved to USB.", title), "Saved", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        #endregion
    }
}
