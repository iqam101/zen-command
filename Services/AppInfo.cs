using System;
using System.IO;
using System.Reflection;

namespace ZenCommand.Services
{
    public static class AppInfo
    {
        public const string RepoOwner = "Iqam101";
        public const string RepoName = "zen-command";

        public static Version Version
        {
            get { return Assembly.GetExecutingAssembly().GetName().Version; }
        }

        public static string VersionText
        {
            get { return Version.ToString(3); }
        }

        public static void Log(string message)
        {
            try
            {
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
                Directory.CreateDirectory(dir);
                string path = Path.Combine(dir, "app_debug.log");
                var info = new FileInfo(path);
                if (info.Exists && info.Length > 512 * 1024) info.Delete();
                File.AppendAllText(path, string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}\r\n", DateTime.Now, message));
            }
            catch { } // The USB drive may be write-protected.
        }
    }
}
