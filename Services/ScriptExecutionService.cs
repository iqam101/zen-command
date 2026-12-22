using System;
using System.Collections.Generic;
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
        public string Text { get; private set; }
        public bool IsError { get; private set; }

        public ExecutionOutputEventArgs(string text, bool isError)
        {
            Text = text;
            IsError = isError;
        }
    }

    public class ExecutionCompletedEventArgs : EventArgs
    {
        public int ExitCode { get; private set; }
        public TimeSpan Duration { get; private set; }
        public bool WasCancelled { get; private set; }
        public bool HadErrors { get; private set; }

        public ExecutionCompletedEventArgs(int exitCode, TimeSpan duration, bool wasCancelled, bool hadErrors)
        {
            ExitCode = exitCode;
            Duration = duration;
            WasCancelled = wasCancelled;
            HadErrors = hadErrors;
        }
    }

    public class ScriptExecutionService
    {
        // CreateProcess accepts at most 32767 characters.
        private const int MaxArguments = 32000;

        private Process _currentProcess;
        private readonly object _processLock = new object();
        private int _running;
        private volatile bool _isCancelling;

        public event EventHandler<ExecutionOutputEventArgs> OutputReceived;
        public event EventHandler<ExecutionCompletedEventArgs> ExecutionCompleted;

        public bool IsRunning
        {
            get { return _running != 0; }
        }

        private static string WorkingDirectory
        {
            get
            {
                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string scriptsDir = Path.Combine(appDir, "scripts");
                return Directory.Exists(scriptsDir) ? scriptsDir : appDir;
            }
        }

        private void RaiseOutput(string text, bool isError)
        {
            var handler = OutputReceived;
            if (handler != null) handler(this, new ExecutionOutputEventArgs(text, isError));
        }

        private static bool IsBatch(CommandItem command)
        {
            return "Batch".Equals(command.Interpreter, StringComparison.OrdinalIgnoreCase);
        }

        // Batch code can have several lines, which cmd /c cannot take, so it runs from a file.
        private static string GetBatchFile(CommandItem command)
        {
            if (!string.IsNullOrEmpty(command.SourceFilePath) && File.Exists(command.SourceFilePath)) return command.SourceFilePath;
            string dir = Path.Combine(Path.GetTempPath(), "ZenCommand");
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, Guid.NewGuid().ToString("N") + ".cmd");
            File.WriteAllText(path, command.Script.Replace("\r", "").Replace("\n", "\r\n"), new UTF8Encoding(false));
            return path;
        }

        public static string BuildEmbeddedArguments(CommandItem command, IDictionary<string, string> values)
        {
            string script = ScriptBuilder.WithModuleCheck(command, ScriptBuilder.WithParameters(command, values));
            string wrapped =
                "[Console]::OutputEncoding = New-Object System.Text.UTF8Encoding $false; $ProgressPreference = 'SilentlyContinue'; " +
                "try { $Host.UI.RawUI.BufferSize = New-Object System.Management.Automation.Host.Size(160, 3000) } catch {}; " +
                "& {\r\n" + script + "\r\n}; if ($LASTEXITCODE) { exit $LASTEXITCODE }; exit 0";
            return "-NoLogo -NoProfile -NonInteractive -ExecutionPolicy Bypass -Command " + ScriptBuilder.QuoteArgument(wrapped);
        }

        public async Task ExecuteCommandAsync(CommandItem command, IDictionary<string, string> values)
        {
            if (Interlocked.CompareExchange(ref _running, 1, 0) != 0)
            {
                RaiseOutput("[Zen Command] A command is already running. Wait for it or press STOP first.", true);
                return;
            }

            _isCancelling = false;
            var stopwatch = Stopwatch.StartNew();
            int exitCode = -99;
            bool hadErrors = false;

            await Task.Run(() =>
            {
                try
                {
                    bool batch = IsBatch(command);
                    string arguments = batch
                        ? "/d /s /c \"chcp 65001 >nul & \"" + GetBatchFile(command) + "\"\""
                        : BuildEmbeddedArguments(command, values);
                    if (arguments.Length > MaxArguments)
                        throw new InvalidOperationException("The script is too long to run directly. Save it as a .ps1 file in the scripts folder instead.");

                    var psi = new ProcessStartInfo
                    {
                        FileName = batch ? "cmd.exe" : "powershell.exe",
                        Arguments = arguments,
                        WorkingDirectory = WorkingDirectory,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true,
                        StandardOutputEncoding = Encoding.UTF8,
                        StandardErrorEncoding = Encoding.UTF8
                    };

                    using (var proc = new Process { StartInfo = psi })
                    {
                        // Some tools (sfc) write UTF-16, which arrives with NUL characters in between.
                        proc.OutputDataReceived += (s, e) => { if (e.Data != null) RaiseOutput(Clean(e.Data), false); };
                        proc.ErrorDataReceived += (s, e) =>
                        {
                            if (e.Data == null) return;
                            if (e.Data.Trim().Length > 0) hadErrors = true;
                            RaiseOutput(Clean(e.Data), true);
                        };
                        proc.Start();
                        lock (_processLock) { _currentProcess = proc; }
                        proc.BeginOutputReadLine();
                        proc.BeginErrorReadLine();
                        proc.WaitForExit();
                        exitCode = proc.ExitCode;
                        lock (_processLock) { _currentProcess = null; }
                    }
                }
                catch (Exception ex)
                {
                    hadErrors = true;
                    RaiseOutput("Could not run the command: " + ex.Message, true);
                }
                finally
                {
                    lock (_processLock) { _currentProcess = null; }
                }
            });

            _running = 0;
            var handler = ExecutionCompleted;
            if (handler != null) handler(this, new ExecutionCompletedEventArgs(exitCode, stopwatch.Elapsed, _isCancelling, hadErrors));
        }

        private static string Clean(string text)
        {
            return text.Replace("\0", "").Replace("\uFEFF", "");
        }

        public void CancelCurrent()
        {
            lock (_processLock)
            {
                if (_currentProcess == null) return;
                try
                {
                    if (_currentProcess.HasExited) return;
                    _isCancelling = true;
                    using (Process.Start(new ProcessStartInfo
                    {
                        FileName = "taskkill.exe",
                        Arguments = "/F /T /PID " + _currentProcess.Id,
                        CreateNoWindow = true,
                        UseShellExecute = false
                    })) { }
                }
                catch (Exception ex)
                {
                    RaiseOutput("Could not stop the command: " + ex.Message, true);
                }
            }
        }

        public static string BuildTerminalArguments(CommandItem command, IDictionary<string, string> values)
        {
            string script = ScriptBuilder.WithModuleCheck(command, ScriptBuilder.WithParameters(command, values));
            // An elevated window starts in System32, so the folder is set explicitly.
            string wrapped = "Set-Location -LiteralPath " + ScriptBuilder.Literal(WorkingDirectory) + "\r\n" +
                "Write-Host " + ScriptBuilder.Literal("=== Zen Command: " + command.Title + " ===") + " -ForegroundColor Cyan\r\n" +
                "& {\r\n" + script + "\r\n}";
            return "-NoExit -NoProfile -ExecutionPolicy Bypass -Command " + ScriptBuilder.QuoteArgument(wrapped);
        }

        public bool OpenInExternalTerminal(CommandItem command, IDictionary<string, string> values)
        {
            try
            {
                bool batch = IsBatch(command);
                var psi = new ProcessStartInfo
                {
                    FileName = batch ? "cmd.exe" : "powershell.exe",
                    Arguments = batch ? "/d /s /k \"\"" + GetBatchFile(command) + "\"\"" : BuildTerminalArguments(command, values),
                    WorkingDirectory = WorkingDirectory,
                    UseShellExecute = true,
                    Verb = command.RequiresAdmin ? "runas" : ""
                };
                using (Process.Start(psi)) { }
                RaiseOutput("Opened in a separate window: " + command.Title, false);
                return true;
            }
            catch (Exception ex)
            {
                RaiseOutput("Could not open a separate window: " + ex.Message, true);
                return false;
            }
        }

        public static void RelaunchAsAdmin()
        {
            try
            {
                using (Process.Start(new ProcessStartInfo
                {
                    FileName = Process.GetCurrentProcess().MainModule.FileName,
                    UseShellExecute = true,
                    Verb = "runas"
                })) { }
                Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not elevate to Administrator: " + ex.Message, "Elevation Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
