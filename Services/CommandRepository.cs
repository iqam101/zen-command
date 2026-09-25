using System;
using System.Collections.Generic;
using ZenCommand.Models;

namespace ZenCommand.Services
{
    public static class CommandRepository
    {
        public static List<CommandItem> GetPredefinedCommands()
        {
            return new List<CommandItem>
            {
                // ==================== WINDOWS TOOLS & SETTINGS ====================
                new CommandItem
                {
                    Id = "win_dxdiag",
                    Title = "DirectX Diagnostic (dxdiag)",
                    Category = "Windows Tools & Settings",
                    Description = "Launch DirectX hardware, video, audio, and display driver diagnostic tool.",
                    Script = "Start-Process dxdiag.exe",
                    RequiresAdmin = false,
                    Icon = "🎮",
                    Tags = "dxdiag, directx, gpu, display, graphics, sound, driver"
                },

                new CommandItem
                {
                    Id = "win_ipconfig_all",
                    Title = "IPConfig Detailed (/all)",
                    Category = "Windows Tools & Settings",
                    Description = "Query detailed IP, DHCP lease, DNS servers, Subnet mask, and MAC addresses.",
                    Script = "ipconfig /all",
                    RequiresAdmin = false,
                    Icon = "🌐",
                    Tags = "ipconfig, ip, mac, dhcp, dns, network, adapter"
                },

                new CommandItem
                {
                    Id = "win_ncpa",
                    Title = "Network Connections (ncpa.cpl)",
                    Category = "Windows Tools & Settings",
                    Description = "Open Windows Network Adapter Connections Control Panel.",
                    Script = "Start-Process ncpa.cpl",
                    RequiresAdmin = false,
                    Icon = "🔌",
                    Tags = "ncpa, network, adapters, ethernet, wifi, ipv4"
                },

                new CommandItem
                {
                    Id = "win_devmgmt",
                    Title = "Device Manager (devmgmt.msc)",
                    Category = "Windows Tools & Settings",
                    Description = "Inspect hardware drivers, USB controllers, and missing hardware devices.",
                    Script = "Start-Process devmgmt.msc",
                    RequiresAdmin = false,
                    Icon = "💻",
                    Tags = "device manager, drivers, hardware, devmgmt, pci, usb"
                },

                new CommandItem
                {
                    Id = "win_diskmgmt",
                    Title = "Disk Management (diskmgmt.msc)",
                    Category = "Windows Tools & Settings",
                    Description = "Launch partition manager, volume shrink/extend, and drive letter assigner.",
                    Script = "Start-Process diskmgmt.msc",
                    RequiresAdmin = true,
                    Icon = "💾",
                    Tags = "diskmgmt, partition, format, volume, drive letter, vhd"
                },

                new CommandItem
                {
                    Id = "win_msinfo32",
                    Title = "System Info GUI (msinfo32)",
                    Category = "Windows Tools & Settings",
                    Description = "Full Windows System Information hardware and driver tree.",
                    Script = "Start-Process msinfo32.exe",
                    RequiresAdmin = false,
                    Icon = "ℹ️",
                    Tags = "msinfo32, systeminfo, bios, motherboard, secure boot"
                },

                new CommandItem
                {
                    Id = "win_services",
                    Title = "Services Manager (services.msc)",
                    Category = "Windows Tools & Settings",
                    Description = "Manage background services, startup types, and restart services.",
                    Script = "Start-Process services.msc",
                    RequiresAdmin = false,
                    Icon = "⚙️",
                    Tags = "services, daemon, background, start, stop, spooler"
                },

                new CommandItem
                {
                    Id = "win_eventvwr",
                    Title = "Event Viewer (eventvwr.msc)",
                    Category = "Windows Tools & Settings",
                    Description = "Open Windows Event Viewer logs for System, Security, and Application.",
                    Script = "Start-Process eventvwr.msc",
                    RequiresAdmin = false,
                    Icon = "📋",
                    Tags = "eventvwr, event viewer, logs, crashes, errors, audit"
                },

                new CommandItem
                {
                    Id = "win_taskmgr",
                    Title = "Task Manager (taskmgr)",
                    Category = "Windows Tools & Settings",
                    Description = "Launch Windows Task Manager for performance, CPU, RAM, and startup apps.",
                    Script = "Start-Process taskmgr.exe",
                    RequiresAdmin = false,
                    Icon = "📊",
                    Tags = "taskmgr, task manager, processes, cpu, ram, performance"
                },

                new CommandItem
                {
                    Id = "win_resmon",
                    Title = "Resource Monitor (resmon)",
                    Category = "Windows Tools & Settings",
                    Description = "Deep real-time per-PID CPU, Disk I/O, Network, and Memory inspector.",
                    Script = "Start-Process resmon.exe",
                    RequiresAdmin = false,
                    Icon = "📈",
                    Tags = "resmon, disk io, network speed, handles, resource monitor"
                },

                new CommandItem
                {
                    Id = "win_compmgmt",
                    Title = "Computer Management (compmgmt.msc)",
                    Category = "Windows Tools & Settings",
                    Description = "All-in-one console: Task Scheduler, Local Users, Shared Folders, Performance.",
                    Script = "Start-Process compmgmt.msc",
                    RequiresAdmin = true,
                    Icon = "🖥️",
                    Tags = "compmgmt, computer management, local users, shares"
                },

                new CommandItem
                {
                    Id = "win_sysdm",
                    Title = "System Properties (sysdm.cpl)",
                    Category = "Windows Tools & Settings",
                    Description = "Computer Name, Domain join, Remote Desktop, and Environment Variables.",
                    Script = "Start-Process sysdm.cpl",
                    RequiresAdmin = false,
                    Icon = "🏷️",
                    Tags = "sysdm, environment variables, path, domain, computer name"
                },

                new CommandItem
                {
                    Id = "win_firewall_cpl",
                    Title = "Windows Firewall (firewall.cpl)",
                    Category = "Windows Tools & Settings",
                    Description = "Windows Defender Firewall configuration and port rules applet.",
                    Script = "Start-Process firewall.cpl",
                    RequiresAdmin = false,
                    Icon = "🛡️",
                    Tags = "firewall, ports, defender, inbound, outbound"
                },

                new CommandItem
                {
                    Id = "win_appwiz",
                    Title = "Programs & Features (appwiz.cpl)",
                    Category = "Windows Tools & Settings",
                    Description = "Classic Control Panel uninstaller and Windows Features enabler.",
                    Script = "Start-Process appwiz.cpl",
                    RequiresAdmin = false,
                    Icon = "📦",
                    Tags = "appwiz, uninstall, programs, features, control panel"
                },

                new CommandItem
                {
                    Id = "win_regedit",
                    Title = "Registry Editor (regedit)",
                    Category = "Windows Tools & Settings",
                    Description = "Open Windows Registry Editor (HKLM / HKCU).",
                    Script = "Start-Process regedit.exe",
                    RequiresAdmin = true,
                    Icon = "🗝️",
                    Tags = "regedit, registry, reg, hklm, hkcu, keys"
                },

                new CommandItem
                {
                    Id = "win_settings_update",
                    Title = "Settings: Windows Update",
                    Category = "Windows Tools & Settings",
                    Description = "Direct shortcut to Windows Update and patch checking page.",
                    Script = "Start-Process 'ms-settings:windowsupdate'",
                    RequiresAdmin = false,
                    Icon = "🔄",
                    Tags = "update, patch, settings, windows update"
                },

                new CommandItem
                {
                    Id = "win_settings_net",
                    Title = "Settings: Network & Internet",
                    Category = "Windows Tools & Settings",
                    Description = "Modern Windows Network, Wi-Fi, Ethernet, and Proxy settings.",
                    Script = "Start-Process 'ms-settings:network'",
                    RequiresAdmin = false,
                    Icon = "🌐",
                    Tags = "network, settings, wifi, proxy, ethernet, dns"
                },

                // ==================== SYSTEM & DIAGNOSTICS ====================
                new CommandItem
                {
                    Id = "sys_reboot_uptime",
                    Title = "Last Reboot Time & Uptime",
                    Category = "System & Diagnostics",
                    Description = "Exact system boot time, elapsed uptime, and recent reboot event log records.",
                    Script = @"Write-Host '=== SYSTEM UPTIME & REBOOT AUDIT ===' -ForegroundColor Cyan;
$os = Get-CimInstance Win32_OperatingSystem;
$uptime = (Get-Date) - $os.LastBootUpTime;
[PSCustomObject]@{
    LastBootTime = $os.LastBootUpTime;
    TotalUptime = '{0} days, {1} hours, {2} minutes' -f $uptime.Days, $uptime.Hours, $uptime.Minutes;
    SystemDrive = $os.SystemDrive;
    TotalMemoryGB = [math]::Round($os.TotalVisibleMemorySize / 1MB, 2);
    FreeMemoryGB = [math]::Round($os.FreePhysicalMemory / 1MB, 2)
} | Format-List;

Write-Host '--- Recent Shutdown/Reboot Events (1074, 6005, 6006, 6008) ---' -ForegroundColor Yellow;
Get-WinEvent -FilterHashtable @{LogName='System'; Id=1074, 6005, 6006, 6008} -MaxEvents 6 -ErrorAction SilentlyContinue | 
    Select-Object TimeCreated, Id, @{N='User';E={$_.Properties[6].Value}}, @{N='Reason';E={$_.Properties[4].Value}} | 
    Format-Table -Wrap;",
                    RequiresAdmin = false,
                    Icon = "⏱️",
                    Tags = "reboot, uptime, boot, restart, shutdown, events"
                },

                new CommandItem
                {
                    Id = "sys_specs_audit",
                    Title = "Hardware Specs & OS Summary",
                    Category = "System & Diagnostics",
                    Description = "CPU, cores, RAM capacity, BIOS version, motherboard model, and OS build.",
                    Script = @"Write-Host '=== HARDWARE & OPERATING SYSTEM SPECS ===' -ForegroundColor Cyan;
$cs = Get-CimInstance Win32_ComputerSystem;
$os = Get-CimInstance Win32_OperatingSystem;
$bios = Get-CimInstance Win32_BIOS;
$cpu = Get-CimInstance Win32_Processor | Select-Object -First 1;

[PSCustomObject]@{
    ComputerName = $cs.Name;
    Manufacturer = $cs.Manufacturer;
    Model = $cs.Model;
    Processor = $cpu.Name;
    Cores_Threads = '{0} Cores / {1} Logical' -f $cpu.NumberOfCores, $cpu.NumberOfLogicalProcessors;
    BiosVersion = $bios.SMBIOSBIOSVersion;
    BiosReleaseDate = $bios.ReleaseDate;
    TotalRAM_GB = [math]::Round($cs.TotalPhysicalMemory / 1GB, 2);
    OS_Caption = $os.Caption;
    OS_Version = $os.Version;
    OS_Architecture = $os.OSArchitecture;
    Domain = $cs.Domain;
    PartOfDomain = $cs.PartOfDomain
} | Format-List;",
                    RequiresAdmin = false,
                    Icon = "🖥️",
                    Tags = "specs, hardware, audit, bios, cpu, motherboard, ram"
                },

                new CommandItem
                {
                    Id = "sys_systeminfo",
                    Title = "SystemInfo Full Dump",
                    Category = "System & Diagnostics",
                    Description = "Standard Windows systeminfo report: hotfixes, network cards, and BIOS.",
                    Script = "systeminfo",
                    RequiresAdmin = false,
                    Icon = "📄",
                    Tags = "systeminfo, hotfixes, patch, os, bios"
                },

                new CommandItem
                {
                    Id = "sys_whoami",
                    Title = "WhoAmI Security Privileges",
                    Category = "System & Diagnostics",
                    Description = "Logged-in user SID, group memberships, and assigned Windows security privileges.",
                    Script = "whoami /all",
                    RequiresAdmin = false,
                    Icon = "👤",
                    Tags = "whoami, user, privileges, sid, groups, admin"
                },

                new CommandItem
                {
                    Id = "sys_battery_report",
                    Title = "Battery Health Report",
                    Category = "System & Diagnostics",
                    Description = "Generate and open battery capacity, cycle count, and wear level HTML report.",
                    Script = @"Write-Host 'Generating battery health report...' -ForegroundColor Cyan;
$outPath = ""$env:TEMP\battery-report.html"";
powercfg /batteryreport /output $outPath;
if (Test-Path $outPath) {
    Write-Host ""Battery report saved to $outPath"" -ForegroundColor Green;
    Start-Process $outPath;
} else {
    Write-Host 'Battery report not available on desktop hardware.' -ForegroundColor Yellow;
}",
                    RequiresAdmin = false,
                    Icon = "🔋",
                    Tags = "battery, health, laptop, power, capacity, powercfg"
                },

                new CommandItem
                {
                    Id = "sys_critical_events",
                    Title = "Critical Errors (Past 24h)",
                    Category = "System & Diagnostics",
                    Description = "Scan System and Application logs for errors and critical alerts.",
                    Script = @"Write-Host 'Scanning System & Application logs for Critical/Error events...' -ForegroundColor Cyan;
$since = (Get-Date).AddDays(-1);
$events = Get-WinEvent -FilterHashtable @{LogName=@('System','Application'); Level=@(1,2); StartTime=$since} -MaxEvents 30 -ErrorAction SilentlyContinue;
if ($events) {
    Write-Host ""Found $($events.Count) critical/error event(s):"" -ForegroundColor Red;
    $events | Select-Object TimeCreated, LogName, ProviderName, Id, Message | Format-Table -Wrap;
} else {
    Write-Host 'No Critical or Error events found in past 24 hours.' -ForegroundColor Green;
}",
                    RequiresAdmin = false,
                    Icon = "⚠️",
                    Tags = "event viewer, errors, critical, crashes, logs, dump"
                },

                new CommandItem
                {
                    Id = "sys_bsod_dumps",
                    Title = "BSOD Mini-Dump Inspector",
                    Category = "System & Diagnostics",
                    Description = "Check %SystemRoot%\\Minidump for crash dumps and blue screen records.",
                    Script = @"Write-Host '=== BSOD CRASH DUMP INSPECTOR ===' -ForegroundColor Cyan;
$dumpDir = ""$env:SystemRoot\Minidump"";
if (Test-Path $dumpDir) {
    $dumps = Get-ChildItem -Path $dumpDir -Filter '*.dmp' -ErrorAction SilentlyContinue;
    if ($dumps) {
        Write-Host ""Found $($dumps.Count) BSOD dump(s):"" -ForegroundColor Red;
        $dumps | Select-Object Name, LastWriteTime, @{N='Size (KB)';E={[math]::Round($_.Length / 1KB, 1)}} | Format-Table -AutoSize;
    } else {
        Write-Host 'No crash dumps found in Minidump.' -ForegroundColor Green;
    }
} else {
    Write-Host 'Minidump folder does not exist. No crash dumps recorded.' -ForegroundColor Green;
}",
                    RequiresAdmin = true,
                    Icon = "💥",
                    Tags = "bsod, blue screen, minidump, crash, dump"
                },

                new CommandItem
                {
                    Id = "sys_running_non_ms_services",
                    Title = "Non-Microsoft Services",
                    Category = "System & Diagnostics",
                    Description = "List running third-party background services and agent daemons.",
                    Script = @"Write-Host '=== NON-MICROSOFT RUNNING SERVICES ===' -ForegroundColor Cyan;
Get-WmiObject Win32_Service | 
    Where-Object { 
        $_.State -eq 'Running' -and 
        $_.PathName -and 
        $_.PathName -notmatch '(?i)system32|SysWOW64|Microsoft|Windows Defender|svchost' 
    } | 
    Select-Object DisplayName, State, StartMode, PathName | 
    Format-Table -Wrap;",
                    RequiresAdmin = false,
                    Icon = "🔍",
                    Tags = "services, third party, non-microsoft, background, bloat"
                },

                new CommandItem
                {
                    Id = "sys_installed_programs",
                    Title = "Installed Applications List",
                    Category = "System & Diagnostics",
                    Description = "Audit installed applications with publishers, versions, and install dates.",
                    Script = @"Write-Host '=== INSTALLED SOFTWARE AUDIT ===' -ForegroundColor Cyan;
Get-ItemProperty HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\*, 
                 HKLM:\Software\Wow6432Node\Microsoft\Windows\CurrentVersion\Uninstall\* | 
    Where-Object { $_.DisplayName } | 
    Select-Object DisplayName, DisplayVersion, Publisher, InstallDate | 
    Sort-Object DisplayName | 
    Format-Table -AutoSize;",
                    RequiresAdmin = false,
                    Icon = "📋",
                    Tags = "software, apps, programs, installed, uninstall, version"
                },

                // ==================== NETWORK & CONNECTIVITY ====================
                new CommandItem
                {
                    Id = "net_quick_ping",
                    Title = "Network Connectivity Test",
                    Category = "Network & Connectivity",
                    Description = "Ping Default Gateway, Google DNS (8.8.8.8), Cloudflare (1.1.1.1), and test DNS.",
                    Script = @"Write-Host '=== NETWORK CONNECTIVITY TEST ===' -ForegroundColor Cyan;
$gw = (Get-NetRoute -DestinationPrefix '0.0.0.0/0' -ErrorAction SilentlyContinue).NextHop | Select-Object -First 1;
if ($gw) {
    Write-Host ""1. Gateway ($gw):"" -ForegroundColor Yellow;
    Test-Connection -ComputerName $gw -Count 2 | Select-Object Address, ResponseTime, StatusCode | Format-Table;
}
Write-Host '2. Google DNS (8.8.8.8):' -ForegroundColor Yellow;
Test-Connection -ComputerName 8.8.8.8 -Count 2 | Select-Object Address, ResponseTime, StatusCode | Format-Table;

Write-Host '3. Cloudflare DNS (1.1.1.1):' -ForegroundColor Yellow;
Test-Connection -ComputerName 1.1.1.1 -Count 2 | Select-Object Address, ResponseTime, StatusCode | Format-Table;

Write-Host '4. DNS Resolution (google.com):' -ForegroundColor Yellow;
try {
    $dns = Resolve-DnsName -Name 'google.com' -ErrorAction Stop | Select-Object -First 2 Name, IP4Address;
    $dns | Format-Table;
    Write-Host 'DNS resolution status: OPERATIONAL' -ForegroundColor Green;
} catch {
    Write-Host ""DNS Failed: $_"" -ForegroundColor Red;
}",
                    RequiresAdmin = false,
                    Icon = "🌐",
                    Tags = "ping, network, gateway, dns, connectivity, test"
                },

                new CommandItem
                {
                    Id = "net_flush_dns",
                    Title = "Flush & Register DNS",
                    Category = "Network & Connectivity",
                    Description = "Clear local DNS resolver cache and trigger dynamic re-registration.",
                    Script = @"Write-Host 'Flushing DNS Resolver Cache...' -ForegroundColor Yellow;
ipconfig /flushdns;
Write-Host 'Registering DNS...' -ForegroundColor Yellow;
ipconfig /registerdns;
Write-Host 'DNS Flush & Registration Complete!' -ForegroundColor Green;",
                    RequiresAdmin = true,
                    Icon = "🚿",
                    Tags = "flush, dns, ipconfig, resolver, cache"
                },

                new CommandItem
                {
                    Id = "net_release_renew",
                    Title = "Release & Renew DHCP IP",
                    Category = "Network & Connectivity",
                    Description = "Release current IP lease and request a fresh DHCP lease.",
                    Script = @"Write-Host 'Releasing DHCP lease...' -ForegroundColor Yellow;
ipconfig /release;
Start-Sleep -Seconds 1;
Write-Host 'Renewing DHCP lease...' -ForegroundColor Yellow;
ipconfig /renew;
ipconfig | Select-String 'IPv4|Default Gateway|Subnet';",
                    RequiresAdmin = true,
                    Icon = "🔄",
                    Tags = "dhcp, ip, release, renew, lease, ipconfig"
                },

                new CommandItem
                {
                    Id = "net_show_wifi_pass",
                    Title = "Show Saved Wi-Fi Passwords",
                    Category = "Network & Connectivity",
                    Description = "Extract all saved wireless profiles and display clear-text security keys.",
                    Script = @"Write-Host '=== SAVED WI-FI PROFILES & PASSWORDS ===' -ForegroundColor Cyan;
$profiles = (netsh wlan show profiles) | Select-String '\:(.+)$' | ForEach-Object { $_.Matches.Groups[1].Value.Trim() };
$results = @();
foreach ($name in $profiles) {
    $detail = (netsh wlan show profile name=""$name"" key=clear);
    $keyMatch = ($detail | Select-String 'Key Content\W+\:(.+)$').Matches.Groups[1].Value.Trim();
    $authMatch = ($detail | Select-String 'Authentication\W+\:(.+)$').Matches.Groups[1].Value.Trim();
    $results += [PSCustomObject]@{
        SSID = $name;
        Auth = if ($authMatch) { $authMatch } else { 'Unknown' };
        Password = if ($keyMatch) { $keyMatch } else { '<Open / None>' };
    };
}
$results | Format-Table -AutoSize;",
                    RequiresAdmin = true,
                    Icon = "🔑",
                    Tags = "wifi, wlan, password, key, ssid, secret"
                },

                new CommandItem
                {
                    Id = "net_listening_ports",
                    Title = "Listening Ports & Connections",
                    Category = "Network & Connectivity",
                    Description = "Map TCP/UDP ports to process names and PIDs.",
                    Script = @"Write-Host '=== ACTIVE LISTENING PORTS ===' -ForegroundColor Cyan;
Get-NetTCPConnection -State Listen | 
    Select-Object LocalAddress, LocalPort, State, OwningProcess, 
        @{N='ProcessName';E={(Get-Process -Id $_.OwningProcess -ErrorAction SilentlyContinue).ProcessName}} | 
    Sort-Object LocalPort | 
    Format-Table -AutoSize;",
                    RequiresAdmin = false,
                    Icon = "🚪",
                    Tags = "netstat, ports, listening, tcp, udp, process"
                },

                new CommandItem
                {
                    Id = "net_route_print",
                    Title = "Routing Table (route print)",
                    Category = "Network & Connectivity",
                    Description = "Display active IPv4 and IPv6 network routes and metrics.",
                    Script = "route print -4",
                    RequiresAdmin = false,
                    Icon = "🛣️",
                    Tags = "route, routing, gateway, metric, ip"
                },

                new CommandItem
                {
                    Id = "net_arp_cache",
                    Title = "ARP Table (arp -a)",
                    Category = "Network & Connectivity",
                    Description = "Show active IP-to-Physical Address ARP cache entries.",
                    Script = "arp -a",
                    RequiresAdmin = false,
                    Icon = "📡",
                    Tags = "arp, mac, ip, physical address, lan"
                },

                new CommandItem
                {
                    Id = "net_public_ip",
                    Title = "Public IP & Location",
                    Category = "Network & Connectivity",
                    Description = "Query external public IP, ISP provider, and geolocation.",
                    Script = @"Write-Host 'Querying external IP...' -ForegroundColor Cyan;
try {
    $info = Invoke-RestMethod -Uri 'https://ipinfo.io/json' -TimeoutSec 6;
    [PSCustomObject]@{
        Public_IP = $info.ip;
        ISP_Org = $info.org;
        City = $info.city;
        Region = $info.region;
        Country = $info.country;
        Timezone = $info.timezone;
    } | Format-List;
} catch {
    Write-Warning ""Lookup failed: $_"";
}",
                    RequiresAdmin = false,
                    Icon = "🌍",
                    Tags = "public ip, isp, external ip, location, geolocate"
                },

                new CommandItem
                {
                    Id = "net_reset_stack",
                    Title = "Reset Winsock & TCP/IP Stack",
                    Category = "Network & Connectivity",
                    Description = "Reset Winsock catalog and TCP/IP stack (requires computer restart).",
                    Script = @"Write-Host 'Resetting Winsock catalog...' -ForegroundColor Yellow;
netsh winsock reset;
Write-Host 'Resetting TCP/IP stack...' -ForegroundColor Yellow;
netsh int ip reset;
Write-Host 'Stack reset complete. Please REBOOT machine.' -ForegroundColor Green;",
                    RequiresAdmin = true,
                    Icon = "⚡",
                    Tags = "winsock, reset, network, tcp/ip, repair"
                },

                // ==================== STORAGE & DISKS ====================
                new CommandItem
                {
                    Id = "disk_health_smart",
                    Title = "Drive S.M.A.R.T. & Health",
                    Category = "Storage & Disks",
                    Description = "Query drive media types (NVMe, SSD, HDD) and SMART health status.",
                    Script = @"Write-Host '=== PHYSICAL DISK HEALTH & SMART STATUS ===' -ForegroundColor Cyan;
Get-PhysicalDisk | Select-Object DeviceId, FriendlyName, MediaType, BusType, OperationalStatus, HealthStatus, @{N='Size (GB)';E={[math]::Round($_.Size / 1GB, 1)}} | Format-Table -AutoSize;
Get-Disk | Select-Object Number, FriendlyName, PartitionStyle, HealthStatus | Format-Table -AutoSize;",
                    RequiresAdmin = true,
                    Icon = "💾",
                    Tags = "smart, disk, health, drive, ssd, hdd, nvme"
                },

                new CommandItem
                {
                    Id = "disk_clean_temp",
                    Title = "Safe Temp Files Cleaner",
                    Category = "Storage & Disks",
                    Description = "Clean %TEMP% and C:\\Windows\\Temp safely with space tally.",
                    Script = @"Write-Host '=== PURGING TEMPORARY FILES ===' -ForegroundColor Cyan;
$dirs = @(""$env:TEMP"", ""C:\Windows\Temp"");
$totalFreed = 0;
foreach ($dir in $dirs) {
    if (Test-Path $dir) {
        Write-Host ""Cleaning: $dir"" -ForegroundColor Yellow;
        $items = Get-ChildItem -Path $dir -Recurse -Force -ErrorAction SilentlyContinue;
        foreach ($item in $items) {
            try {
                $len = $item.Length;
                Remove-Item -Path $item.FullName -Force -Recurse -ErrorAction SilentlyContinue;
                $totalFreed += $len;
            } catch {}
        }
    }
}
$mbFreed = [math]::Round($totalFreed / 1MB, 2);
Write-Host ""Temp purge complete! Space freed: $mbFreed MB"" -ForegroundColor Green;",
                    RequiresAdmin = true,
                    Icon = "🧹",
                    Tags = "clean, temp, space, cache, purge, cleanup"
                },

                new CommandItem
                {
                    Id = "disk_chkdsk_scan",
                    Title = "Check Disk Read-Only Scan",
                    Category = "Storage & Disks",
                    Description = "Perform non-destructive file system integrity scan on C:.",
                    Script = "chkdsk C:",
                    RequiresAdmin = true,
                    Icon = "🔍",
                    Tags = "chkdsk, check disk, file system, corruption, bad sectors"
                },

                new CommandItem
                {
                    Id = "disk_large_files",
                    Title = "Find Top 20 Large Files (>500MB)",
                    Category = "Storage & Disks",
                    Description = "Scan system drive for large space-consuming files.",
                    Script = @"Write-Host 'Scanning C:\ for files exceeding 500 MB...' -ForegroundColor Cyan;
Get-ChildItem -Path 'C:\' -Recurse -File -ErrorAction SilentlyContinue | 
    Where-Object { $_.Length -gt 500MB } | 
    Sort-Object Length -Descending | 
    Select-Object -First 20 FullName, @{N='Size (GB)';E={[math]::Round($_.Length / 1GB, 2)}}, LastWriteTime | 
    Format-Table -AutoSize;",
                    RequiresAdmin = true,
                    Icon = "📦",
                    Tags = "space, large files, disk usage, size, storage hog"
                },

                new CommandItem
                {
                    Id = "disk_trim_ssd",
                    Title = "SSD TRIM & Defrag",
                    Category = "Storage & Disks",
                    Description = "Trigger volume defragmentation and SSD block TRIM optimization.",
                    Script = "Optimize-Volume -DriveLetter C -Defrag -Verbose",
                    RequiresAdmin = true,
                    Icon = "⚡",
                    Tags = "trim, defrag, ssd, optimize, drive"
                },

                // ==================== WINDOWS SERVER & AD ====================
                new CommandItem
                {
                    Id = "srv_domain_dc",
                    Title = "Domain Status & DC Locator",
                    Category = "Windows Server & AD",
                    Description = "Verify Active Directory domain membership and locate primary Domain Controller.",
                    Script = @"Write-Host '=== DOMAIN & DIRECTORY STATUS ===' -ForegroundColor Cyan;
$cs = Get-CimInstance Win32_ComputerSystem;
Write-Host ""Computer Name: $($cs.Name)"";
Write-Host ""Domain: $($cs.Domain)"";
Write-Host ""Part of Domain: $($cs.PartOfDomain)"";

if ($cs.PartOfDomain) {
    nltest /dsgetdc:
} else {
    Write-Host 'Machine is operating in Workgroup mode.' -ForegroundColor Yellow;
}",
                    RequiresAdmin = false,
                    Icon = "🏛️",
                    Tags = "domain, active directory, dc, nltest, workgroup, server"
                },

                new CommandItem
                {
                    Id = "srv_gpupdate",
                    Title = "Force Group Policy Update",
                    Category = "Windows Server & AD",
                    Description = "Force immediate refresh of computer and user policies.",
                    Script = "gpupdate /force",
                    RequiresAdmin = true,
                    Icon = "🔄",
                    Tags = "gpupdate, group policy, gpo, policy, refresh"
                },

                new CommandItem
                {
                    Id = "srv_gpresult",
                    Title = "Applied Group Policies (gpresult)",
                    Category = "Windows Server & AD",
                    Description = "Generate summary report of all applied GPO policies.",
                    Script = "gpresult /r",
                    RequiresAdmin = false,
                    Icon = "📜",
                    Tags = "gpresult, gpo, group policy, policies, report"
                },

                new CommandItem
                {
                    Id = "srv_active_sessions",
                    Title = "Active RDP & User Sessions",
                    Category = "Windows Server & AD",
                    Description = "List active interactive and remote desktop user sessions.",
                    Script = "try { quser } catch { qwinsta }",
                    RequiresAdmin = false,
                    Icon = "👥",
                    Tags = "quser, qwinsta, sessions, rdp, remote desktop, terminal"
                },

                new CommandItem
                {
                    Id = "srv_iis_reset",
                    Title = "Restart IIS Web Server (iisreset)",
                    Category = "Windows Server & AD",
                    Description = "Restart Internet Information Services and W3WP pools.",
                    Script = "iisreset",
                    RequiresAdmin = true,
                    Icon = "🌐",
                    Tags = "iis, iisreset, web server, w3wp, website"
                },

                new CommandItem
                {
                    Id = "srv_network_shares",
                    Title = "List SMB File Shares",
                    Category = "Windows Server & AD",
                    Description = "Display SMB shared folders, local paths, and client sessions.",
                    Script = @"Write-Host '=== SMB SHARES ===' -ForegroundColor Cyan;
net share;
Write-Host '--- Open SMB Sessions ---' -ForegroundColor Yellow;
Get-SmbSession -ErrorAction SilentlyContinue | Select-Object ClientComputerName, ClientUserName, NumOpens | Format-Table -AutoSize;",
                    RequiresAdmin = true,
                    Icon = "📁",
                    Tags = "shares, smb, net share, fileshare, server"
                },

                new CommandItem
                {
                    Id = "srv_firewall_status",
                    Title = "Firewall Profiles Status",
                    Category = "Windows Server & AD",
                    Description = "Check Domain, Private, and Public firewall rule profiles.",
                    Script = "Get-NetFirewallProfile | Select-Object Name, Enabled, DefaultInboundAction, DefaultOutboundAction | Format-Table -AutoSize",
                    RequiresAdmin = false,
                    Icon = "🛡️",
                    Tags = "firewall, netfirewall, security, rules, port"
                },

                // ==================== REPAIR & MAINTENANCE ====================
                new CommandItem
                {
                    Id = "rep_restart_explorer",
                    Title = "Restart Windows Explorer",
                    Category = "Repair & Maintenance",
                    Description = "Restart explorer.exe to fix frozen taskbars, missing icons, or desktop lag.",
                    Script = @"Write-Host 'Restarting Windows Explorer shell...' -ForegroundColor Yellow;
Stop-Process -Name explorer -Force;
Start-Sleep -Milliseconds 800;
Start-Process explorer;
Write-Host 'Explorer restarted.' -ForegroundColor Green;",
                    RequiresAdmin = false,
                    Icon = "🔄",
                    Tags = "explorer, taskbar, desktop, frozen, shell"
                },

                new CommandItem
                {
                    Id = "rep_spooler_clear",
                    Title = "Restart Spooler & Purge Queue",
                    Category = "Repair & Maintenance",
                    Description = "Restart print spooler and delete stuck .spl / .shd print jobs.",
                    Script = @"Write-Host 'Stopping Print Spooler...' -ForegroundColor Yellow;
Stop-Service -Name Spooler -Force;
$spoolDir = ""$env:SystemRoot\System32\spool\PRINTERS"";
if (Test-Path $spoolDir) {
    Remove-Item ""$spoolDir\*"" -Force -Recurse -ErrorAction SilentlyContinue;
    Write-Host 'Cleared stuck spool jobs.' -ForegroundColor Yellow;
}
Start-Service -Name Spooler;
Write-Host 'Print Spooler restarted.' -ForegroundColor Green;",
                    RequiresAdmin = true,
                    Icon = "🖨️",
                    Tags = "print, spooler, printer, queue, stuck, jobs"
                },

                new CommandItem
                {
                    Id = "rep_sfc_scannow",
                    Title = "System File Checker (sfc /scannow)",
                    Category = "Repair & Maintenance",
                    Description = "Scan and repair corrupted Windows system files.",
                    Script = "sfc /scannow",
                    RequiresAdmin = true,
                    Icon = "🩺",
                    Tags = "sfc, scannow, corrupt, repair, system files"
                },

                new CommandItem
                {
                    Id = "rep_dism_repair",
                    Title = "DISM Component Store Repair",
                    Category = "Repair & Maintenance",
                    Description = "Scan and repair Windows Component Store via RestoreHealth.",
                    Script = @"Write-Host 'Scanning component store...' -ForegroundColor Cyan;
DISM /Online /Cleanup-Image /ScanHealth;
Write-Host 'Restoring component store...' -ForegroundColor Yellow;
DISM /Online /Cleanup-Image /RestoreHealth;",
                    RequiresAdmin = true,
                    Icon = "🔧",
                    Tags = "dism, restorehealth, component store, repair, corrupted"
                },

                new CommandItem
                {
                    Id = "rep_enable_rdp",
                    Title = "Enable Remote Desktop (RDP)",
                    Category = "Repair & Maintenance",
                    Description = "Enable RDP in registry and open Windows Firewall rules.",
                    Script = @"Set-ItemProperty -Path 'HKLM:\System\CurrentControlSet\Control\Terminal Server' -Name 'fDenyTSConnections' -Value 0;
Set-ItemProperty -Path 'HKLM:\System\CurrentControlSet\Control\Terminal Server\WinStations\RDP-Tcp' -Name 'UserAuthentication' -Value 1;
Enable-NetFirewallRule -DisplayGroup 'Remote Desktop' -ErrorAction SilentlyContinue;
Write-Host 'Remote Desktop (RDP) is now ENABLED.' -ForegroundColor Green;",
                    RequiresAdmin = true,
                    Icon = "🖥️",
                    Tags = "rdp, remote desktop, enable, firewall, remote access"
                },

                // ==================== APP INSTALLERS ====================
                new CommandItem
                {
                    Id = "app_install_chrome",
                    Title = "Install Google Chrome",
                    Category = "App Installers",
                    Description = "Silent installation of Google Chrome browser.",
                    Script = @"if (Get-Command winget -ErrorAction SilentlyContinue) {
    winget install --id Google.Chrome -e --silent --accept-package-agreements --accept-source-agreements;
} else {
    $url = 'https://dl.google.com/chrome/install/latest/chrome_installer.exe';
    $out = ""$env:TEMP\chrome_installer.exe"";
    Invoke-WebRequest -Uri $url -OutFile $out;
    Start-Process $out -ArgumentList '/silent /install' -Wait;
    Remove-Item $out -Force -ErrorAction SilentlyContinue;
}
Write-Host 'Google Chrome installation complete.' -ForegroundColor Green;",
                    RequiresAdmin = true,
                    Icon = "🌐",
                    Tags = "chrome, google, browser, install"
                },

                new CommandItem
                {
                    Id = "app_install_7zip",
                    Title = "Install 7-Zip",
                    Category = "App Installers",
                    Description = "Silent installation of 7-Zip archive utility.",
                    Script = @"if (Get-Command winget -ErrorAction SilentlyContinue) {
    winget install --id 7zip.7zip -e --silent --accept-package-agreements --accept-source-agreements;
} else {
    $url = 'https://www.7-zip.org/a/7z2408-x64.exe';
    $out = ""$env:TEMP\7z_install.exe"";
    Invoke-WebRequest -Uri $url -OutFile $out;
    Start-Process $out -ArgumentList '/S' -Wait;
    Remove-Item $out -Force -ErrorAction SilentlyContinue;
}
Write-Host '7-Zip installed.' -ForegroundColor Green;",
                    RequiresAdmin = true,
                    Icon = "🗜️",
                    Tags = "7zip, zip, archive, install, compression"
                },

                new CommandItem
                {
                    Id = "app_install_notepadpp",
                    Title = "Install Notepad++",
                    Category = "App Installers",
                    Description = "Silent installation of Notepad++ editor.",
                    Script = "winget install --id Notepad++.Notepad++ -e --silent --accept-package-agreements --accept-source-agreements",
                    RequiresAdmin = true,
                    Icon = "📝",
                    Tags = "notepad++, editor, text, code, install"
                },

                new CommandItem
                {
                    Id = "app_install_anydesk",
                    Title = "Get AnyDesk Portable",
                    Category = "App Installers",
                    Description = "Download AnyDesk executable directly to Desktop.",
                    Script = @"$desktop = [Environment]::GetFolderPath('Desktop');
$out = ""$desktop\AnyDesk.exe"";
$url = 'https://download.anydesk.com/AnyDesk.exe';
Invoke-WebRequest -Uri $url -OutFile $out;
Write-Host ""AnyDesk downloaded to Desktop: $out"" -ForegroundColor Green;
Start-Process $out;",
                    RequiresAdmin = false,
                    Icon = "🤝",
                    Tags = "anydesk, remote support, helpdesk, remote desktop"
                }
            };
        }
    }
}
