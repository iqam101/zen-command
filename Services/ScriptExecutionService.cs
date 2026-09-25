using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using ZenCommand.Models;

namespace ZenCommand.Services
{
    public class ExecutionOutputEventArgs : EventArgs
    {
        public string Text { get; set; }
        public bool IsError { get; set; }
        public DateTime Timestamp { get; set; }

        public ExecutionOutputEventArgs(string text, bool isError = false)
        {
            Text = text;
            IsError = isError;
            Timestamp = DateTime.Now;
        }
    }

    public class ExecutionCompletedEventArgs : EventArgs
    {
        public int ExitCode { get; set; }
        public TimeSpan Duration { get; set; }
        public bool WasCancelled { get; set; }

        public ExecutionCompletedEventArgs(int exitCode, TimeSpan duration, bool wasCancelled = false)
        {
            ExitCode = exitCode;
            Duration = duration;
            WasCancelled = wasCancelled;
        }
    }

    public class ScriptExecutionService
    {
        private Process _currentProcess;
        private readonly object _processLock = new object();
        private bool _isCancelling = false;

        public event EventHandler<ExecutionOutputEventArgs> OutputReceived;
        public event EventHandler<ExecutionCompletedEventArgs> ExecutionCompleted;

        private void RaiseOutputReceived(string text, bool isError = false)
        {
            var handler = OutputReceived;
            if (handler != null)
            {
                handler(this, new ExecutionOutputEventArgs(text, isError));
            }
        }

        private void RaiseExecutionCompleted(int exitCode, TimeSpan duration, bool wasCancelled = false)
        {
            var handler = ExecutionCompleted;
            if (handler != null)
            {
                handler(this, new ExecutionCompletedEventArgs(exitCode, duration, wasCancelled));
            }
        }

        public bool IsRunning
        {
            get
            {
                lock (_processLock)
                {
                    return _currentProcess != null && !_currentProcess.HasExited;
                }
            }
        }

        public async Task ExecuteCommandAsync(CommandItem command)
        {
            if (IsRunning)
            {
                RaiseOutputReceived("[Zen Command] A command is already executing. Please wait or cancel it first.", true);
                return;
            }

            _isCancelling = false;
            var stopwatch = Stopwatch.StartNew();

            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            string scriptsDir = Path.Combine(appDir, "scripts");

            await Task.Run(() =>
            {
                Process proc = null;
                try
                {
                    string fileName;
                    string arguments;

                    if (command.Interpreter.Equals("Batch", StringComparison.OrdinalIgnoreCase))
                    {
                        fileName = "cmd.exe";
                        // Wrap script execution in cmd
                        arguments = string.Format("/c \"{0}\"", command.Script);
                    }
                    else
                    {
                        fileName = "powershell.exe";
                        // Use bypass execution policy, UTF8 output, and script block
                        string encodedCommand = command.Script;
                        arguments = string.Format("-NoProfile -ExecutionPolicy Bypass -Command \"[Console]::OutputEncoding = [System.Text.Encoding]::UTF8; & {{ {0} }}\"", encodedCommand);
                    }

                    var psi = new ProcessStartInfo
                    {
                        FileName = fileName,
                        Arguments = arguments,
                        WorkingDirectory = Directory.Exists(scriptsDir) ? scriptsDir : appDir,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true,
                        StandardOutputEncoding = Encoding.UTF8,
                        StandardErrorEncoding = Encoding.UTF8
                    };

                    proc = new Process { StartInfo = psi, EnableRaisingEvents = true };

                    proc.OutputDataReceived += (s, e) =>
                    {
                        if (e.Data != null)
                        {
                            RaiseOutputReceived(e.Data, false);
                        }
                    };

                    proc.ErrorDataReceived += (s, e) =>
                    {
                        if (e.Data != null)
                        {
                            RaiseOutputReceived(e.Data, true);
                        }
                    };

                    lock (_processLock)
                    {
                        _currentProcess = proc;
                    }

                    RaiseOutputReceived(string.Format("▶ [{0}] Starting: {1} ({2})", DateTime.Now.ToString("HH:mm:ss"), command.Title, command.Interpreter));

                    proc.Start();
                    proc.BeginOutputReadLine();
                    proc.BeginErrorReadLine();

                    proc.WaitForExit();

                    stopwatch.Stop();
                    int exitCode = _isCancelling ? -1 : proc.ExitCode;

                    RaiseExecutionCompleted(exitCode, stopwatch.Elapsed, _isCancelling);
                }
                catch (Exception ex)
                {
                    stopwatch.Stop();
                    RaiseOutputReceived("Execution Exception: " + ex.Message, true);
                    RaiseExecutionCompleted(-99, stopwatch.Elapsed, false);
                }
                finally
                {
                    lock (_processLock)
                    {
                        if (_currentProcess != null)
                        {
                            _currentProcess.Dispose();
                            _currentProcess = null;
                        }
                    }
                }
            });
        }

        public void CancelCurrent()
        {
            lock (_processLock)
            {
                if (_currentProcess != null && !_currentProcess.HasExited)
                {
                    _isCancelling = true;
                    try
                    {
                        // Kill process tree
                        int pid = _currentProcess.Id;
                        var killInfo = new ProcessStartInfo
                        {
                            FileName = "taskkill.exe",
                            Arguments = string.Format("/F /T /PID {0}", pid),
                            CreateNoWindow = true,
                            UseShellExecute = false
                        };
                        var p = Process.Start(killInfo);
                        if (p != null)
                        {
                            p.WaitForExit(2000);
                        }
                        RaiseOutputReceived("⏹ [Zen Command] Command execution aborted by user.", true);
                    }
                    catch (Exception ex)
                    {
                        RaiseOutputReceived("Failed to abort process: " + ex.Message, true);
                    }
                }
            }
        }

        public void OpenInExternalTerminal(CommandItem command)
        {
            try
            {
                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string scriptsDir = Path.Combine(appDir, "scripts");
                string workDir = Directory.Exists(scriptsDir) ? scriptsDir : appDir;

                ProcessStartInfo psi;
                if (command.Interpreter.Equals("Batch", StringComparison.OrdinalIgnoreCase))
                {
                    psi = new ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        Arguments = string.Format("/k \"{0}\"", command.Script),
                        WorkingDirectory = workDir,
                        UseShellExecute = true,
                        Verb = command.RequiresAdmin ? "runas" : ""
                    };
                }
                else
                {
                    psi = new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = string.Format("-NoExit -ExecutionPolicy Bypass -Command \"Write-Host '=== Zen Command External Runner: {0} ===' -ForegroundColor Cyan; & {{ {1} }}\"", command.Title.Replace("'", "''"), command.Script),
                        WorkingDirectory = workDir,
                        UseShellExecute = true,
                        Verb = command.RequiresAdmin ? "runas" : ""
                    };
                }

                Process.Start(psi);
                RaiseOutputReceived(string.Format("Launched external terminal for: {0}", command.Title));
            }
            catch (Exception ex)
            {
                RaiseOutputReceived("Could not launch external terminal: " + ex.Message, true);
            }
        }

        public static void RelaunchAsAdmin()
        {
            try
            {
                string exePath = Process.GetCurrentProcess().MainModule.FileName;
                var psi = new ProcessStartInfo
                {
                    FileName = exePath,
                    UseShellExecute = true,
                    Verb = "runas"
                };

                Process.Start(psi);
                Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not elevate to Administrator: " + ex.Message, "Elevation Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
