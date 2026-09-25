# ⚡ ZEN COMMAND v2.0
### The Zero-Install Portable USB Swiss Army Knife & Diagnostics Console for Windows IT Support & SysAdmins

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011%20%7C%20Server-0078D6?style=flat-square&logo=windows)](https://microsoft.com)
[![Runtime](https://img.shields.io/badge/.NET%20Framework-4.8%20(Native)-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com)
[![Architecture](https://img.shields.io/badge/Architecture-C%23%20%2F%20WPF%20(MSIL)-brightgreen?style=flat-square)](https://github.com/iqam101/zen-command)
[![Portability](https://img.shields.io/badge/Portability-100%25%20USB%20Plug--and--Play-orange?style=flat-square)](https://github.com/iqam101/zen-command)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=flat-square)](LICENSE)

---

## 📸 System Screenshots & Retro Palettes

### 1. Matrix Hacker Green (Default Phosphor CRT)
![Zen Command Matrix Hacker](docs/screenshots/01_zen_command_matrix.png)

### 2. Amber CRT Gold (Retro Monochrome Terminal)
![Zen Command Amber CRT](docs/screenshots/02_zen_command_amber.png)

### 3. Norton / BIOS Blue (Classic 90s SysAdmin Utility)
![Zen Command Norton BIOS Blue](docs/screenshots/03_zen_command_bios.png)

### 4. Retro 95 Gray (Classic Workstation Edition)
![Zen Command Retro 95](docs/screenshots/04_zen_command_retro95.png)

### 5. Obsidian Synth (Cyberpunk Neon)
![Zen Command Obsidian Synth](docs/screenshots/05_zen_command_obsidian.png)

---

## 🎯 The Problem We Solved

**Going from machine to machine and typing commands one by one is over.**

Every IT Support Specialist, Helpdesk Engineer, and Windows Systems Administrator knows the routine:
1. You walk up to a user's malfunctioning PC, a remote terminal session, or a physical server rack.
2. You open CMD or PowerShell, and spend precious minutes typing `systeminfo`, `ipconfig /all`, `dxdiag`, `sfc /scannow`, `netstat`, or `gpupdate /force`.
3. You get confused by virtual network adapters (VirtualBox, VMware, Hyper-V, vEthernet, TAP) cluttering the terminal when you just need the **real physical IP, default gateway, and MAC address**.
4. You realize the shell wasn't opened **As Administrator**, so you have to close it, right-click, elevate, and retype your commands.
5. You carry scattered `.bat` and `.ps1` scripts on a USB drive with no organized interface, manually browsing folders and double-clicking scripts with hidden errors.
6. You have to hunt down 6 different MMC management consoles (`ncpa.cpl`, `devmgmt.msc`, `diskmgmt.msc`, `services.msc`, `eventvwr.msc`).

---

## 💡 The Solution: Zen Command v2.0

**Zen Command** turns any USB flash drive into a live, high-speed IT diagnostic and repair station:

- **Zero Installation:** Pure standalone portable `.exe` (~135 KB). No installers, no runtime downloads, no registry bloat. Plug the USB in, double-click, and diagnose.
- **Instant Hardware & Environment Telemetry:** Detects Hostname, Domain/Workgroup, Active User, OS Version, Uptime counter, CPU model, RAM consumption, and storage drive health in milliseconds.
- **Intelligent Gateway-Scoring Network Detection:** Automatically identifies your **real active hardware adapter** (Wi-Fi or Ethernet), accurately displaying the true IPv4 address, active default gateway, and MAC address while discarding virtual adapters.
- **Side-by-Side Resizable Split View:** Command catalog on the left, live real-time monospace terminal console on the right with a draggable divider (`GridSplitter`).
- **56+ Pre-Configured Scripts & Tool Launchers:** 1-click execution for diagnostics, system repairs, network flushes, storage audits, and direct Windows MMC/CPL shortcuts.
- **1-Click Elevation & Dual-Execution Modes:** Toggle between running scripts directly inside the embedded live console (`[ ▶ RUN ]`) or spawning an external interactive PowerShell/CMD session (`[ ↗ TERM ]`).
- **Custom Script Extensibility:** Drop any `.ps1` or `.bat` file into the `/scripts` directory on your USB, or create custom buttons directly through the UI.
- **5 Retro Pixel Color Palettes:** Switch between Matrix Hacker Green, Amber CRT Gold, Norton BIOS Blue, Retro 95 Gray, and Obsidian Synth from the Settings dialog.

---

## ⚡ Core Features Breakdown

### 1. 🔀 Resizable Side-by-Side Split View
- **Left Pane:** Command search bar with instant substring filtering (`Ctrl+F`), category tabs, and scrollable command cards.
- **Center Draggable Splitter:** Grab and adjust the divider dynamically between 300px and 800px.
- **Right Pane:** Full-height live monospace console with real-time stdout/stderr streaming, execution stopwatch, `[ ⏹ STOP ]` abort button, `[ 📋 COPY ]` clipboard exporter, and `[ 💾 SAVE LOG ]` file logger.

### 2. 🌐 High-Precision Network Adapter Identification
Traditional tools get confused by Docker, VirtualBox, VMware, and VPN adapters. Zen Command uses a proprietary scoring algorithm in `SystemInfoService.cs`:
- Evaluates operational status and gateway routing.
- Penalizes host-only virtual interfaces (-500 score).
- Prioritizes physical 802.11 Wi-Fi and 802.3 Ethernet adapters with active non-zero default gateways.
- Immediately surfaces:
  - **IP Address:** e.g., `192.168.8.178`
  - **Gateway:** e.g., `192.168.8.1`
  - **MAC Address:** e.g., `64:6E:E0:B4:73:32`
  - **Adapter Name:** e.g., `[Wi-Fi]`

### 3. 🛠️ Direct Windows Diagnostic & Settings Shortcuts
Instant 1-click launchers for built-in Windows diagnostics and consoles:
- **`dxdiag`**: DirectX GPU, video, and display driver diagnostic tool.
- **`ipconfig /all`**: Full TCP/IP, DHCP, and DNS configuration audit.
- **`ncpa.cpl`**: Windows Network Connections Control Panel.
- **`devmgmt.msc`**: Device Manager hardware and driver inspector.
- **`diskmgmt.msc`**: Disk Management volume and partition editor.
- **`msinfo32`**: System Information hardware tree.
- **`services.msc`**: Windows Background Services Manager.
- **`eventvwr.msc`**: Event Viewer crash and security logs.
- **`taskmgr` / `resmon`**: Task Manager and deep Resource Monitor.
- **`sysdm.cpl`**: System Properties, Domain, and Environment Variables.

### 4. 🧹 Repair & SysAdmin Power Utilities
- **`sfc /scannow`**: System File Checker integrity scan and repair.
- **`DISM RestoreHealth`**: Windows Component Store online repair.
- **`DNS Flush & Register`**: Purges local resolver cache and triggers dynamic DNS re-registration.
- **`Release & Renew DHCP`**: Requests fresh DHCP IP lease.
- **`Restart Explorer Shell`**: Restarts `explorer.exe` to fix frozen taskbars and missing desktop icons.
- **`Print Spooler Reset`**: Restarts the print spooler and automatically purges corrupt `.spl`/`.shd` print queues.
- **`Show Wi-Fi Passwords`**: Extracts saved wireless profiles and displays clear-text security keys.
- **`Winsock & TCP/IP Stack Reset`**: Restores corrupted network stacks.

---

## 🗂️ Built-in Command Library (56+ Utilities)

| Category | Tools & Scripts Included |
| :--- | :--- |
| **Windows Tools & Settings** | `dxdiag`, `ipconfig /all`, `ncpa.cpl`, `devmgmt.msc`, `diskmgmt.msc`, `msinfo32`, `services.msc`, `eventvwr.msc`, `taskmgr`, `resmon`, `compmgmt.msc`, `sysdm.cpl`, `firewall.cpl`, `appwiz.cpl`, `regedit`, `ms-settings:windowsupdate`, `ms-settings:network` |
| **System & Diagnostics** | Last Reboot Time & Uptime Audit, Hardware Specs & OS Summary, SystemInfo Full Dump, WhoAmI Security Privileges, Battery Health Report, Critical Errors (Past 24h), BSOD Mini-Dump Inspector, Non-Microsoft Services Audit, Installed Applications Audit |
| **Network & Connectivity** | Multi-Target Connectivity Ping (Gateway, 8.8.8.8, 1.1.1.1, DNS), Flush & Register DNS, Release & Renew DHCP, Show Saved Wi-Fi Passwords, Listening TCP/UDP Ports to PID mapping, Routing Table (`route print`), ARP Table (`arp -a`), Public IP & Geolocation, Winsock & TCP/IP Stack Reset |
| **Storage & Disks** | Physical Drive S.M.A.R.T. Health, Safe Temp Files Cleaner (`%TEMP%` and `C:\Windows\Temp`), Check Disk Read-Only Scan (`chkdsk C:`), Top 20 Large Files (>500MB) Finder, SSD TRIM & Volume Optimization |
| **Windows Server & AD** | Domain Membership Status & DC Locator (`nltest /dsgetdc:`), Force Group Policy Update (`gpupdate /force`), Applied GPO Policies (`gpresult /r`), Active RDP & User Sessions (`quser`), IIS Web Server Reset (`iisreset`), SMB File Shares Audit, Firewall Profiles Status |
| **Repair & Maintenance** | Restart Windows Explorer Shell, Restart Spooler & Purge Queue, System File Checker (`sfc /scannow`), DISM Component Store Repair, Enable Remote Desktop (RDP) & open firewall rules |
| **App Installers** | Silent Google Chrome, Silent Mozilla Firefox, Silent 7-Zip, Silent Notepad++ (via winget or fallback direct download) |
| **USB Custom Scripts** | Auto-discovers any `.ps1` or `.bat` in `/scripts` or created via the `[ ➕ SCRIPT ]` dialog |

---

## 💾 USB Deployment Structure

To deploy to a USB flash drive, simply copy the contents of `ZenCommand_USB_Package` directly onto your drive:

```
E:\ (USB Drive Root)
├── ⚡ ZenCommand.exe        <-- Standalone portable executable (~135 KB, 0 installation)
├── 🛡️ Run_As_Admin.bat      <-- Convenience launcher to force admin elevation
├── 📁 scripts/              <-- Ready-to-run .ps1 scripts + auto-discovered custom scripts
├── 📁 config/               <-- custom_buttons.json & settings.json (theme state)
├── 📁 installers/           <-- Place offline setup files (.exe/.msi) here
├── 📁 logs/                 <-- Auto-saves session reports & audit transcripts
└── 📄 README.md             <-- Documentation & User Guide
```

---

## 🛠️ Building from Source

### Prerequisites
- Windows 10, 11, or Windows Server
- .NET Framework 4.8 (pre-installed on Windows 10/11)
- MSBuild (included with .NET Framework at `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe`)

### Quick Build
Open PowerShell in the project directory and run:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

The script compiles `ZenCommand.exe` and outputs the complete portable distribution into `ZenCommand_USB_Package/`.

---

## 🤝 Adding Custom USB Scripts

There are two ways to add custom scripts:

1. **Via UI:** Click `[ ➕ SCRIPT ]` in the top header, enter Title, Icon, Category, and Script code, and click `[ 💾 SAVE ]`. It is permanently stored in `config/custom_buttons.json`.
2. **Via File System:** Drop any `.ps1` or `.bat` script file into the `scripts/` folder on your USB drive. Zen Command will auto-detect it on launch and add it to the **USB Custom Scripts** category!

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

### Crafted for IT Support Specialists & Windows Systems Administrators.
*Gone are the days of manual terminal typing. Automate your support workflow with Zen Command.*
