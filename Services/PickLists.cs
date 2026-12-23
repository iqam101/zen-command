using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Text.RegularExpressions;

namespace ZenCommand.Services
{
    public class Choice
    {
        public string Value { get; set; }
        public string Text { get; set; }
        /// <summary>The one in use now, for example the default printer.</summary>
        public bool IsCurrent { get; set; }

        public override string ToString() { return Text; }
    }

    /// <summary>Finds the names a command can work with, so the user picks from a list instead of typing.</summary>
    public static class PickLists
    {
        private static readonly Dictionary<string, Func<IEnumerable<Choice>>> Sources = new Dictionary<string, Func<IEnumerable<Choice>>>
        {
            { "printers", Printers }, { "printerdrivers", PrinterDrivers }, { "adapters", Adapters }, { "services", Services },
            { "apps", Apps }, { "drives", Drives }, { "mappeddrives", MappedDrives }, { "freedrives", FreeDrives },
            { "localusers", LocalUsers }, { "wifi", WifiNetworks }
        };

        public static IEnumerable<string> Names { get { return Sources.Keys; } }

        public static List<Choice> Get(string name)
        {
            return Sources[name]().Where(c => !string.IsNullOrEmpty(c.Value)).GroupBy(c => c.Value, StringComparer.OrdinalIgnoreCase).Select(g => g.First())
                .OrderByDescending(c => c.IsCurrent).ThenBy(c => c.Text, StringComparer.CurrentCultureIgnoreCase).ToList();
        }

        private static IEnumerable<ManagementObject> Query(string wql)
        {
            using (var searcher = new ManagementObjectSearcher(wql))
            using (var results = searcher.Get())
                foreach (ManagementObject o in results)
                    using (o) yield return o;
        }

        private static Choice Item(object value, string text, bool isCurrent = false)
        {
            return new Choice { Value = Convert.ToString(value), Text = text, IsCurrent = isCurrent };
        }

        private static IEnumerable<Choice> Printers()
        {
            foreach (var p in Query("SELECT Name, Default, WorkOffline FROM Win32_Printer"))
            {
                bool isDefault = Equals(p["Default"], true);
                yield return Item(p["Name"], p["Name"] + (isDefault ? "  [current default]" : "") + (Equals(p["WorkOffline"], true) ? "  [offline]" : ""), isDefault);
            }
        }

        private static IEnumerable<Choice> PrinterDrivers()
        {
            // The key looks like "Driver name,3,Windows x64".
            foreach (var d in Query("SELECT Name FROM Win32_PrinterDriver"))
            {
                string name = Regex.Replace(Convert.ToString(d["Name"]), @",\d+,[^,]*$", "");
                yield return Item(name, name);
            }
        }

        private static IEnumerable<Choice> Adapters()
        {
            foreach (var a in Query("SELECT NetConnectionID, Name, NetConnectionStatus FROM Win32_NetworkAdapter WHERE NetConnectionID IS NOT NULL"))
            {
                bool connected = Convert.ToInt32(a["NetConnectionStatus"] ?? 0) == 2;
                yield return Item(a["NetConnectionID"], string.Format("{0}  [{1}]  {2}", a["NetConnectionID"], connected ? "connected" : "not connected", a["Name"]), connected);
            }
        }

        private static IEnumerable<Choice> Services()
        {
            foreach (var s in Query("SELECT Name, DisplayName, State FROM Win32_Service"))
                yield return Item(s["Name"], string.Format("{0}  ({1})  [{2}]", s["DisplayName"], s["Name"], Convert.ToString(s["State"]).ToLowerInvariant()));
        }

        private static IEnumerable<Choice> Apps()
        {
            int self = Process.GetCurrentProcess().Id;
            foreach (var p in Process.GetProcesses())
                using (p)
                    if (p.Id != self && p.MainWindowTitle.Length > 0)
                        yield return Item(p.ProcessName, p.ProcessName + "  -  " + p.MainWindowTitle);
        }

        private static IEnumerable<Choice> Drives()
        {
            foreach (var d in DriveInfo.GetDrives().Where(d => d.IsReady && (d.DriveType == DriveType.Fixed || d.DriveType == DriveType.Removable)))
                yield return Item(d.Name.Substring(0, 1), string.Format("{0}  {1}  [{2:F0} GB free of {3:F0} GB]", d.Name.Substring(0, 2), d.VolumeLabel, d.AvailableFreeSpace / 1073741824.0, d.TotalSize / 1073741824.0));
        }

        private static IEnumerable<Choice> MappedDrives()
        {
            foreach (var d in Query("SELECT LocalName, RemoteName FROM Win32_NetworkConnection WHERE LocalName IS NOT NULL"))
                yield return Item(Convert.ToString(d["LocalName"]).TrimEnd(':'), d["LocalName"] + "  " + d["RemoteName"]);
        }

        private static IEnumerable<Choice> FreeDrives()
        {
            var used = DriveInfo.GetDrives().Select(d => d.Name[0]).Concat(MappedDrives().Select(d => d.Value[0])).ToList();
            return "DEFGHIJKLMNOPQRSTUVWXYZ".Where(c => !used.Contains(c)).Select(c => Item(c, c + ":"));
        }

        private static IEnumerable<Choice> LocalUsers()
        {
            foreach (var u in Query("SELECT Name, FullName, Disabled FROM Win32_UserAccount WHERE LocalAccount = TRUE"))
                yield return Item(u["Name"], u["Name"] + (string.IsNullOrEmpty(u["FullName"] as string) ? "" : "  (" + u["FullName"] + ")") + (Equals(u["Disabled"], true) ? "  [disabled]" : ""));
        }

        private static IEnumerable<Choice> WifiNetworks()
        {
            var psi = new ProcessStartInfo("cmd.exe", "/d /c \"chcp 65001 >nul & netsh wlan show profiles\"")
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, StandardOutputEncoding = System.Text.Encoding.UTF8
            };
            using (var netsh = Process.Start(psi))
            {
                string output = netsh.StandardOutput.ReadToEnd();
                netsh.WaitForExit();
                // "    All User Profile     : Office", in the language of Windows.
                foreach (Match m in Regex.Matches(output, @"^ {2,}\S[^:\r\n]*: (.+?)\r?$", RegexOptions.Multiline))
                    yield return Item(m.Groups[1].Value.Trim(), m.Groups[1].Value.Trim());
            }
        }
    }
}
