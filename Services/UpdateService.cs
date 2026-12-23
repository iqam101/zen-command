using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace ZenCommand.Services
{
    public class ReleaseInfo
    {
        public Version Version { get; set; }
        public string Notes { get; set; }
        public string DownloadUrl { get; set; }
        public string Sha256 { get; set; }
        public long Size { get; set; }
    }

    /// <summary>
    /// Updates the app from the GitHub releases of the project. The package must match the SHA-256
    /// that GitHub publishes. config, logs and installers are never touched, and the old
    /// program is kept as ZenCommand.previous.exe.
    /// </summary>
    public class UpdateService
    {
        public const string PreviousExeName = "ZenCommand.previous.exe";
        private static readonly string RepoPath = AppInfo.RepoOwner + "/" + AppInfo.RepoName;

        private readonly string _appDir;
        private readonly string _exePath;

        public UpdateService(string exePath)
        {
            _exePath = exePath;
            _appDir = Path.GetDirectoryName(exePath);
        }

        private static WebClient CreateClient()
        {
            ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; // TLS 1.2
            var client = new WebClient { Encoding = System.Text.Encoding.UTF8 };
            client.Headers[HttpRequestHeader.UserAgent] = "ZenCommand-Updater";
            if (client.Proxy != null) client.Proxy.Credentials = CredentialCache.DefaultCredentials;
            return client;
        }

        public static async Task<ReleaseInfo> GetLatestAsync()
        {
            using (var client = CreateClient())
            {
                client.Headers[HttpRequestHeader.Accept] = "application/vnd.github+json";
                return ParseRelease(await client.DownloadStringTaskAsync("https://api.github.com/repos/" + RepoPath + "/releases/latest"));
            }
        }

        public static ReleaseInfo ParseRelease(string json)
        {
            var root = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Deserialize<Dictionary<string, object>>(json);
            Version version;
            if (!Version.TryParse(((string)root["tag_name"]).TrimStart('v', 'V'), out version))
                throw new InvalidDataException("The latest release has no valid version number.");

            var info = new ReleaseInfo { Version = version, Notes = root["body"] as string ?? "" };
            var asset = ((System.Collections.ArrayList)root["assets"]).Cast<Dictionary<string, object>>()
                .FirstOrDefault(a => ((string)a["name"]).EndsWith("_Portable_USB.zip", StringComparison.OrdinalIgnoreCase));
            if (asset != null)
            {
                info.DownloadUrl = (string)asset["browser_download_url"];
                info.Size = Convert.ToInt64(asset["size"]);
                object digest;
                if (asset.TryGetValue("digest", out digest) && digest is string && ((string)digest).StartsWith("sha256:"))
                    info.Sha256 = ((string)digest).Substring(7);
            }
            return info;
        }

        public static bool IsNewer(Version release, Version current)
        {
            return Normalize(release) > Normalize(current);
        }

        // "2.1" and "2.1.0.0" are the same release.
        private static Version Normalize(Version v)
        {
            return new Version(v.Major, v.Minor, Math.Max(v.Build, 0), Math.Max(v.Revision, 0));
        }

        public async Task DownloadAndInstallAsync(ReleaseInfo release, Action<int> progress)
        {
            if (string.IsNullOrEmpty(release.DownloadUrl) || string.IsNullOrEmpty(release.Sha256))
                throw new InvalidDataException("This release has no verified update package.");
            if (!release.DownloadUrl.StartsWith("https://github.com/" + RepoPath + "/", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("The update package is not hosted in the official repository.");

            string temp = Path.Combine(Path.GetTempPath(), "ZenCommandUpdate_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temp);
            try
            {
                string zip = Path.Combine(temp, "update.zip");
                using (var client = CreateClient())
                {
                    client.DownloadProgressChanged += (s, e) => progress(e.ProgressPercentage);
                    await client.DownloadFileTaskAsync(release.DownloadUrl, zip);
                }
                await Task.Run(() => Install(zip, release, Path.Combine(temp, "files")));
            }
            finally
            {
                try { Directory.Delete(temp, true); } catch { }
            }
        }

        public void Install(string zip, ReleaseInfo release, string extractDir)
        {
            using (var sha = SHA256.Create())
            using (var stream = File.OpenRead(zip))
            {
                string actual = BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "");
                if (!actual.Equals(release.Sha256, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("The downloaded file is damaged or was changed (checksum mismatch). Nothing was installed.");
            }

            ZipFile.ExtractToDirectory(zip, extractDir);
            string newExe = Directory.GetFiles(extractDir, "ZenCommand.exe", SearchOption.AllDirectories).FirstOrDefault();
            if (newExe == null) throw new InvalidDataException("The update package does not contain ZenCommand.exe.");
            if (Normalize(AssemblyName.GetAssemblyName(newExe).Version) != Normalize(release.Version))
                throw new InvalidDataException("The program in the update package has a different version than the release.");

            // Copy first, then swap by renaming: Windows allows renaming a running program.
            string staged = Path.Combine(_appDir, "ZenCommand.update.exe");
            string previous = Path.Combine(_appDir, PreviousExeName);
            File.Copy(newExe, staged, true);
            if (File.Exists(previous))
            {
                // A window opened before the last update still uses this file. It cannot be deleted then, only renamed.
                try { File.Delete(previous); }
                catch (UnauthorizedAccessException) { File.Move(previous, Path.Combine(_appDir, string.Format("ZenCommand.older_{0:yyyyMMdd_HHmmss}.exe", DateTime.Now))); }
            }
            File.Move(_exePath, previous);
            try
            {
                File.Move(staged, _exePath);
            }
            catch
            {
                File.Move(previous, _exePath);
                throw;
            }

            string source = Path.GetDirectoryName(newExe);
            foreach (string file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
            {
                string relative = file.Substring(source.Length + 1);
                string top = relative.Split('\\')[0].ToLowerInvariant();
                if (file == newExe || top == "config" || top == "logs" || top == "installers") continue;
                if (top == "scripts") UpdateScript(file);
                else ReplaceFile(file, relative);
            }
        }

        private void ReplaceFile(string file, string relative)
        {
            try
            {
                string target = Path.Combine(_appDir, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                File.Copy(file, target, true);
            }
            catch (Exception ex) { AppInfo.Log("Update: could not replace " + relative + ": " + ex.Message); }
        }

        // Bundled scripts may have been edited on this stick, so a changed one is kept in scripts\backup.
        private void UpdateScript(string file)
        {
            try
            {
                string scripts = Path.Combine(_appDir, "scripts");
                Directory.CreateDirectory(scripts);
                string target = Path.Combine(scripts, Path.GetFileName(file));
                if (File.Exists(target) && !File.ReadAllBytes(target).SequenceEqual(File.ReadAllBytes(file)))
                {
                    string backup = Path.Combine(scripts, "backup");
                    Directory.CreateDirectory(backup);
                    File.Copy(target, Path.Combine(backup, DateTime.Now.ToString("yyyyMMdd_HHmmss_") + Path.GetFileName(file)), true);
                }
                File.Copy(file, target, true);
            }
            catch (Exception ex) { AppInfo.Log("Update: could not replace script " + Path.GetFileName(file) + ": " + ex.Message); }
        }

        public void Restart()
        {
            using (Process.Start(new ProcessStartInfo { FileName = _exePath, WorkingDirectory = _appDir, UseShellExecute = true })) { }
        }
    }
}
