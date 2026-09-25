using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.Win32;
using ZenCommand.Models;

namespace ZenCommand.Services
{
    public class SystemInfoService
    {
        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.U8)]
        private static extern ulong GetTickCount64();

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private class MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;

            public MEMORYSTATUSEX()
            {
                this.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            }
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        public static bool CheckIsAdministrator()
        {
            try
            {
                using (var identity = WindowsIdentity.GetCurrent())
                {
                    var principal = new WindowsPrincipal(identity);
                    return principal.IsInRole(WindowsBuiltInRole.Administrator);
                }
            }
            catch
            {
                return false;
            }
        }

        public SystemSpecs GatherSystemSpecs()
        {
            var specs = new SystemSpecs();

            // Machine & User
            try
            {
                specs.ComputerName = Environment.MachineName;
                specs.UserName = Environment.UserName;
                specs.DomainOrWorkgroup = Environment.UserDomainName;
                specs.IsAdmin = CheckIsAdministrator();
            }
            catch { }

            // OS Name & Build
            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (key != null)
                    {
                        var prod = key.GetValue("ProductName") as string ?? "Windows";
                        var displayVer = key.GetValue("DisplayVersion") as string ?? key.GetValue("ReleaseId") as string ?? "";
                        var build = key.GetValue("CurrentBuild") as string ?? "";
                        var ubr = key.GetValue("UBR");
                        
                        string buildFull = !string.IsNullOrEmpty(build) ? (ubr != null ? string.Format("{0}.{1}", build, ubr) : build) : "";
                        specs.OsName = string.Format("{0} {1} ({2}-bit)", prod, displayVer, Environment.Is64BitOperatingSystem ? "64" : "32").Trim();
                        specs.OsBuild = !string.IsNullOrEmpty(buildFull) ? "Build " + buildFull : "";
                    }
                }
            }
            catch
            {
                specs.OsName = Environment.OSVersion.ToString();
            }

            // CPU
            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0"))
                {
                    if (key != null)
                    {
                        specs.CpuName = (key.GetValue("ProcessorNameString") as string ?? "Unknown Processor").Trim();
                    }
                }
            }
            catch
            {
                specs.CpuName = "CPU Detection Unavailable";
            }

            // RAM
            try
            {
                var memStatus = new MEMORYSTATUSEX();
                if (GlobalMemoryStatusEx(memStatus))
                {
                    specs.TotalRamGB = Math.Round((double)memStatus.ullTotalPhys / (1024 * 1024 * 1024), 1);
                    double freeRamGB = Math.Round((double)memStatus.ullAvailPhys / (1024 * 1024 * 1024), 1);
                    specs.UsedRamGB = Math.Round(specs.TotalRamGB - freeRamGB, 1);
                    specs.RamUsagePercent = (int)memStatus.dwMemoryLoad;
                }
            }
            catch { }

            // Uptime & Last Boot Time
            try
            {
                ulong uptimeMs = GetTickCount64();
                TimeSpan uptimeSpan = TimeSpan.FromMilliseconds(uptimeMs);
                DateTime lastBoot = DateTime.Now.Subtract(uptimeSpan);

                specs.LastBootTime = lastBoot.ToString("yyyy-MM-dd HH:mm:ss");

                if (uptimeSpan.TotalDays >= 1)
                {
                    specs.UptimeFormatted = string.Format("{0}d {1}h {2}m", (int)uptimeSpan.TotalDays, uptimeSpan.Hours, uptimeSpan.Minutes);
                }
                else if (uptimeSpan.TotalHours >= 1)
                {
                    specs.UptimeFormatted = string.Format("{0}h {1}m {2}s", (int)uptimeSpan.TotalHours, uptimeSpan.Minutes, uptimeSpan.Seconds);
                }
                else
                {
                    specs.UptimeFormatted = string.Format("{0}m {1}s", uptimeSpan.Minutes, uptimeSpan.Seconds);
                }
            }
            catch
            {
                specs.LastBootTime = "Unknown";
                specs.UptimeFormatted = "Unknown";
            }

            // High Precision Network Adapter Detection
            try
            {
                var interfaces = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(n => n.OperationalStatus == OperationalStatus.Up && 
                                n.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                                n.NetworkInterfaceType != NetworkInterfaceType.Tunnel)
                    .ToList();

                NetworkInterface bestNic = null;
                int bestScore = -99999;
                UnicastIPAddressInformation bestIpv4 = null;
                GatewayIPAddressInformation bestGateway = null;

                foreach (var nic in interfaces)
                {
                    int score = 0;
                    var ipProps = nic.GetIPProperties();
                    
                    var ipv4 = ipProps.UnicastAddresses
                        .FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork && 
                                             !a.Address.ToString().StartsWith("127.") &&
                                             !a.Address.ToString().StartsWith("169.254."));

                    var gw = ipProps.GatewayAddresses
                        .FirstOrDefault(g => g.Address.AddressFamily == AddressFamily.InterNetwork && 
                                             !g.Address.ToString().Equals("0.0.0.0"));

                    if (ipv4 == null) continue;

                    // Adapters with active default gateway are prioritized
                    if (gw != null)
                    {
                        score += 1000;
                    }

                    string desc = (nic.Description ?? "").ToLower();
                    string name = (nic.Name ?? "").ToLower();

                    // Heavily penalize host-only / virtual adapters
                    if (desc.Contains("virtualbox") || desc.Contains("vmware") || desc.Contains("hyper-v") ||
                        desc.Contains("vethernet") || desc.Contains("tap") || desc.Contains("npcap") ||
                        desc.Contains("bluetooth") || name.Contains("bluetooth") || desc.Contains("pseudo"))
                    {
                        score -= 500;
                    }
                    else
                    {
                        // Real hardware Wi-Fi / Ethernet gets top bonus
                        if (nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
                            score += 250;
                        else if (nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
                            score += 200;
                    }

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestNic = nic;
                        bestIpv4 = ipv4;
                        bestGateway = gw;
                    }
                }

                if (bestNic != null && bestIpv4 != null)
                {
                    specs.IpAddress = bestIpv4.Address.ToString();
                    specs.Gateway = (bestGateway != null) ? bestGateway.Address.ToString() : "None";

                    var dnsList = bestNic.GetIPProperties().DnsAddresses
                        .Where(d => d.AddressFamily == AddressFamily.InterNetwork)
                        .Select(d => d.ToString());
                    specs.DnsServers = string.Join(", ", dnsList);

                    var macBytes = bestNic.GetPhysicalAddress().GetAddressBytes();
                    specs.MacAddress = string.Join(":", macBytes.Select(b => b.ToString("X2")));
                    specs.ActiveAdapterName = bestNic.Name;
                }
                else
                {
                    specs.IpAddress = "Offline";
                    specs.Gateway = "N/A";
                    specs.DnsServers = "N/A";
                    specs.MacAddress = "N/A";
                    specs.ActiveAdapterName = "None";
                }
            }
            catch
            {
                specs.IpAddress = "Unavailable";
            }

            // Drives
            try
            {
                string sysRoot = Path.GetPathRoot(Environment.SystemDirectory);
                var driveList = new List<DriveInfoItem>();

                foreach (var d in DriveInfo.GetDrives())
                {
                    if (!d.IsReady) continue;

                    double totalGB = Math.Round((double)d.TotalSize / (1024 * 1024 * 1024), 1);
                    double freeGB = Math.Round((double)d.AvailableFreeSpace / (1024 * 1024 * 1024), 1);
                    double usedGB = Math.Round(totalGB - freeGB, 1);
                    int usedPct = totalGB > 0 ? (int)Math.Round((usedGB / totalGB) * 100) : 0;
                    int freePct = 100 - usedPct;

                    string statusColor = "#00FF66"; // retro green
                    if (freePct < 10) statusColor = "#FF3366"; // retro red
                    else if (freePct < 20) statusColor = "#FFB000"; // retro amber

                    bool isSys = !string.IsNullOrEmpty(sysRoot) && string.Equals(d.Name, sysRoot, StringComparison.OrdinalIgnoreCase);
                    bool isUsb = d.DriveType == DriveType.Removable;

                    driveList.Add(new DriveInfoItem
                    {
                        Name = d.Name.TrimEnd('\\'),
                        VolumeLabel = string.IsNullOrEmpty(d.VolumeLabel) ? (isSys ? "System OS" : (isUsb ? "USB Drive" : "Local Disk")) : d.VolumeLabel,
                        DriveType = isUsb ? "Removable USB" : (d.DriveType.ToString() + " Disk"),
                        TotalSizeGB = totalGB,
                        FreeSpaceGB = freeGB,
                        UsedSpaceGB = usedGB,
                        UsedPercent = usedPct,
                        FreePercent = freePct,
                        StatusColor = statusColor,
                        IsSystem = isSys,
                        IsUsb = isUsb
                    });
                }

                specs.Drives = driveList;
            }
            catch { }

            return specs;
        }
    }
}
