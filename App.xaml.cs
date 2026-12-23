using System;
using System.IO;
using System.Windows;
using ZenCommand.Services;

namespace ZenCommand
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                AppInfo.Log("App.OnStartup entered");
            }
            catch { }

            ShutdownMode = ShutdownMode.OnMainWindowClose;

            AppDomain.CurrentDomain.UnhandledException += (s, args) =>
            {
                var ex = args.ExceptionObject as Exception;
                string msg = ex != null ? ex.ToString() : "Unknown fatal error";
                try { AppInfo.Log(string.Format("UnhandledException: {0}", msg)); } catch { }
            };

            DispatcherUnhandledException += (s, args) =>
            {
                string msg = args.Exception != null ? args.Exception.ToString() : "Unknown error";
                try { AppInfo.Log(string.Format("DispatcherUnhandledException: {0}", msg)); } catch { }
                args.Handled = true;
            };

            if (e.Args != null && e.Args.Length > 0 && e.Args[0].Equals("--screenshot", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    string outDir = e.Args.Length > 1 ? e.Args[1] : Path.Combine(baseDir, "docs", "screenshots");
                    Directory.CreateDirectory(outDir);

                    var window = new MainWindow();
                    MainWindow = window;
                    window.Width = 1280;
                    window.Height = 720;
                    window.Show();
                    window.UpdateLayout();

                    string demoOutput = "================================================================================\r\n" +
                                        "ZEN COMMAND v" + AppInfo.VersionText + " - LIVE SYSTEM & NETWORK AUDIT\r\n" +
                                        "================================================================================\r\n" +
                                        "[12:00:01] Host: WIN-SRV2022-DC01 | User: DOMAIN\\Administrator (ELEVATED)\r\n" +
                                        "[12:00:01] OS: Windows Server 2022 Datacenter (64-bit) | Uptime: 42d 18h 12m\r\n" +
                                        "[12:00:02] CPU: Intel(R) Xeon(R) Gold 6248R @ 3.00GHz (24 Cores / 48 Threads)\r\n" +
                                        "[12:00:02] RAM: 34.2 GB / 64.0 GB (53% in use)\r\n" +
                                        "--------------------------------------------------------------------------------\r\n" +
                                        "> ipconfig /all\r\n" +
                                        "--------------------------------------------------------------------------------\r\n" +
                                        "Ethernet adapter Production-LAN:\r\n" +
                                        "   Connection-specific DNS Suffix  . : corp.internal\r\n" +
                                        "   IPv4 Address. . . . . . . . . . . : 192.168.10.45(Preferred)\r\n" +
                                        "   Subnet Mask . . . . . . . . . . . : 255.255.255.0\r\n" +
                                        "   Default Gateway . . . . . . . . . : 192.168.10.1\r\n" +
                                        "   DHCP Server . . . . . . . . . . . : 192.168.10.2\r\n" +
                                        "   DNS Servers . . . . . . . . . . . : 192.168.10.2\r\n" +
                                        "                                       1.1.1.1\r\n" +
                                        "   Physical Address (MAC). . . . . . : 00-15-5D-7A-89-2B\r\n" +
                                        "   NetBIOS over Tcpip. . . . . . . . : Enabled\r\n" +
                                        "--------------------------------------------------------------------------------\r\n" +
                                        "[STATUS] All network adapters operational. Default gateway reachable (0.42 ms).\r\n" +
                                        "[STATUS] Ready for next command. All tools available.";

                    window.PrepareForScreenshot(demoOutput);

                    // 1. Matrix Hacker Green
                    window.ApplyTheme("cyber_green");
                    window.SaveVisualScreenshot(Path.Combine(outDir, "01_zen_command_matrix.png"));

                    // 2. Amber CRT Gold
                    window.ApplyTheme("amber_crt");
                    window.SaveVisualScreenshot(Path.Combine(outDir, "02_zen_command_amber.png"));

                    // 3. Norton / BIOS Blue
                    window.ApplyTheme("bios_blue");
                    window.SaveVisualScreenshot(Path.Combine(outDir, "03_zen_command_bios.png"));

                    // 4. Retro 95 Gray
                    window.ApplyTheme("retro_95");
                    window.SaveVisualScreenshot(Path.Combine(outDir, "04_zen_command_retro95.png"));

                    // 5. Obsidian Synth
                    window.ApplyTheme("obsidian_synth");
                    window.SaveVisualScreenshot(Path.Combine(outDir, "05_zen_command_obsidian.png"));

                    window.ApplyTheme("cyber_green");
                    window.ShowDialogForScreenshot("info", "l3_lockout_source");
                    window.SaveVisualScreenshot(Path.Combine(outDir, "06_command_info.png"));
                    window.ShowDialogForScreenshot("prerun", "l2_restart_adapter");
                    window.SaveVisualScreenshot(Path.Combine(outDir, "07_before_running.png"));

                    window.ShowDialogForScreenshot("prerun", "l1_test_page");
                    window.SaveVisualScreenshot(Path.Combine(outDir, "09_choose_from_list.png"));
                    window.ShowDialogForScreenshot("", null);
                    window.ShowDialogForScreenshot("find", "192.168.10");
                    window.SaveVisualScreenshot(Path.Combine(outDir, "08_find_in_output.png"));

                    AppInfo.Log(string.Format("Screenshots generated in {0}", outDir));
                    Shutdown(0);
                    return;
                }
                catch (Exception ex)
                {
                    AppInfo.Log(string.Format("Screenshot error: {0}", ex.ToString()));
                    Shutdown(1);
                    return;
                }
            }

            try
            {
                AppInfo.Log("Creating MainWindow...");
                var window = new MainWindow();
                MainWindow = window;
                AppInfo.Log("Showing MainWindow...");
                window.Show();
                AppInfo.Log("MainWindow.Show() succeeded");
            }
            catch (Exception ex)
            {
                try
                {
                    AppInfo.Log(string.Format("EXCEPTION creating MainWindow: {0}", ex.ToString()));
                }
                catch { }
                MessageBox.Show("Error initializing Zen Command window: " + ex.Message + "\n\nDetails: " + ex.InnerException, "Zen Command Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                AppInfo.Log(string.Format("App.OnExit called with code {0}", e.ApplicationExitCode));
            }
            catch { }
            base.OnExit(e);
        }
    }
}
