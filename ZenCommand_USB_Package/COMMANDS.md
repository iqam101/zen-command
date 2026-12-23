# Zen Command v2.3.0 - Command Reference

257 commands. **Flags:** `admin` needs administrator rights, `changes` modifies something, `caution` can interrupt work and asks before it runs.

## L1 - Helpdesk (89)

### System & Diagnostics

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Quick PC Triage (60-second check)** | One report with uptime, RAM, disk space, pending reboot, network and the latest errors. | Start every "my PC is slow / not working" ticket here, then paste the output into the ticket. |  |
| **Battery Health Report** | Generate and open battery capacity, cycle count, and wear level HTML report. | Compare full charge capacity with design capacity. Below about 60%, suggest a new battery. |  |
| **Critical Errors (Past 24h)** | Scan System and Application logs for errors and critical alerts. | See what failed recently before you start changing things. |  |
| **Hardware Specs & OS Summary** | CPU, cores, RAM capacity, BIOS version, motherboard model, and OS build. | Collect hardware details for a ticket, upgrade or asset record. |  |
| **Installed Applications List** | Audit installed applications with publishers, versions, and install dates. | Check versions, find unwanted software, or build a reinstall list. |  |
| **Last Reboot Time & Uptime** | Exact system boot time, elapsed uptime, and recent reboot event log records. | Check whether the PC was really restarted, and who or what restarted it. |  |
| **Pending Reboot Check** | Checks every common place Windows records that a restart is still needed. | Run when updates or installs keep failing, or the user says "it already restarted". |  |
| **Serial Number & Asset Info** | Shows the maker, model, serial number / service tag and BIOS version. | Needed for warranty checks, asset registers and vendor support calls. |  |
| **SystemInfo Full Dump** | Standard Windows systeminfo report: hotfixes, network cards, and BIOS. | Attach the full report when escalating to L2 or a vendor. |  |
| **Windows Activation Status** | Shows whether Windows is activated and when the licence expires. | Use when the "Activate Windows" watermark appears or before handing over a PC. |  |

### Performance

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Close a Frozen App** | Force-closes all processes with the given name. Unsaved work in that app is lost. | Use after Task Manager fails to close it. Pick the app from the list of open windows, or type its process name. | changes |
| **Find Frozen Apps** | Lists every windowed app that is currently not responding. | Run while the user sees "(Not Responding)", then close the app with "Close a Frozen App". |  |
| **Startup Apps List** | Lists programs that start with Windows and where each one is registered. | Use for slow sign-ins. Disable unneeded items in Task Manager > Startup. |  |
| **Top 15 Apps by Memory** | Groups processes by app and totals their memory, so a browser shows as one line. | Use when RAM is above 85% to see which app to close first. |  |
| **Top 15 Processes by CPU** | Samples CPU for one second and lists the processes using the most right now. | Use when the fan is loud or the PC feels slow, to see what is responsible. |  |

### Network & Connectivity

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **DNS Lookup** | Resolves a name with your current DNS server, then compares it with public DNS (1.1.1.1). | If only the public lookup works, the problem is the local DNS server, not the internet. |  |
| **Flush & Register DNS** | Clear local DNS resolver cache and trigger dynamic re-registration. | Use when a site or server moved and this PC still goes to the old address. | admin, changes |
| **Forget a Wi-Fi Network** | Deletes the saved profile for one Wi-Fi network so it can be joined again from scratch. | Fixes "can't connect to this network" after a Wi-Fi password change. Have the new password ready. | changes |
| **Network Connectivity Test** | Ping Default Gateway, Google DNS (8.8.8.8), Cloudflare (1.1.1.1), and test DNS. | Shows where the connection breaks: local network, internet or DNS. |  |
| **Ping a Computer or Website** | Sends four pings and shows response time and loss. | First test for "I can't reach the server / printer / site". Some hosts block ping by design. |  |
| **Proxy Settings Check** | Shows the user proxy, automatic script and the system (WinHTTP) proxy. | Check this when only browsers or Office fail but ping works. |  |
| **Public IP & Location** | Query external public IP, ISP provider, and geolocation. | Check the outside address for firewall allow lists, or whether a VPN is active. Sends a request to ipinfo.io. |  |
| **Release & Renew DHCP IP** | Release current IP lease and request a fresh DHCP lease. | Use for a 169.254 address or an IP conflict. The connection drops briefly. | admin, changes |
| **Website Reachability Test** | Opens a web address in the background and reports the HTTP status and load time. | Separates "the site is down" from "this browser is broken". |  |
| **Wi-Fi Signal & Speed** | Shows the connected network, signal strength, channel, band and link speed. | Below about 60% signal, move closer or use a cable before looking deeper. |  |

### Storage & Disks

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Disconnect a Mapped Drive** | Removes one mapped drive letter. Files on the server are not touched. | Remove a broken mapping, then map it again. | changes |
| **Disk Cleanup (cleanmgr)** | Opens the Windows Disk Cleanup tool. | Lets you choose what to remove, including old Windows Update files. |  |
| **Drive S.M.A.R.T. & Health** | Query drive media types (NVMe, SSD, HDD) and SMART health status. | If health is not "Healthy", back up the data at once. | admin |
| **Empty Recycle Bin** | Permanently deletes everything in the current user's Recycle Bin. | Quick space recovery. Ask the user first, because these files cannot be restored. | caution |
| **List Mapped Network Drives** | Lists mapped drives with their network path and connection status. | Use when a user says "my S: drive is missing" or shows a red X. |  |
| **Map a Network Drive** | Maps a share to a drive letter and reconnects it at every sign-in. | Uses the signed-in user's own access. "Access denied" means a permission request is needed. | changes |
| **Safe Temp Files Cleaner** | Clean %TEMP% and C:\Windows\Temp safely with space tally. | Safe first step for a full disk. Files in use are skipped. | admin, changes |

### Printers & Devices

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Add a Shared Network Printer** | Connects the current user to a printer shared from a print server. | Enter the share path in the form \\\\server\printer. | changes |
| **List Printers & Status** | Lists installed printers with status, driver, port and waiting jobs. Marks the default printer. | Start here for any printing ticket. Check that the default printer and port are what you expect. |  |
| **Print a Test Page** | Sends the standard Windows test page to the printer you pick. | If the test page prints, the problem is the app or document, not the printer. | changes |
| **Set Default Printer** | Makes the printer you pick the default for the current user, and stops Windows from changing it by itself. | Use when documents go to the wrong printer. Pick the printer from the list and press RUN. | changes |
| **Show Waiting Print Jobs** | Lists every job waiting on every printer, with owner, pages and status. | Shows which job is blocking the queue. |  |

### Users & Accounts

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Current User & Logon Server** | Shows the signed-in user, domain, logon server, profile path and local admin status. | Confirms who is really signed in and which domain controller handled the sign-in. |  |
| **Domain Account Check (locked / expired?)** | Shows whether a domain account is active, when the password expires and the group memberships. | Works from any domain PC without extra tools. Look at "Account active" and "Password expires". |  |
| **List Saved Credentials** | Lists stored sign-ins by target name. Passwords are not shown. | Old saved passwords cause repeated prompts and account lockouts after a password change. |  |
| **Local Users & Administrators** | Lists local accounts and the members of the local Administrators group. | Check for unexpected admin accounts, or find out why an install asks for a password. |  |
| **Lock This PC** | Locks the screen immediately. Open programs keep running. | Use when stepping away from a user's PC. |  |

### Windows Server & AD

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Domain Status & DC Locator** | Verify Active Directory domain membership and locate primary Domain Controller. | Confirm that the PC is on the domain and can find a domain controller. |  |
| **Force Group Policy Update** | Force immediate refresh of computer and user policies. | Apply a new policy now, for example mapped drives or printers. | admin, changes |

### Security & Defender

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Defender Quick Scan** | Updates Microsoft Defender signatures and runs a quick virus scan. | Run after a suspicious link or attachment. Report any detection to security. | admin |

### Updates & Patching

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Check for Windows Updates** | Asks Windows Update which updates are waiting. Nothing is installed. | See what is missing before opening Settings. Can take a minute or two. |  |
| **List App Updates (winget)** | Lists installed apps that have a newer version available. | Review the list, then update with "Update All Apps (winget)". |  |
| **Recently Installed Updates** | Lists the 15 most recent Windows updates with install dates. | Answers "did something change?" when a problem started suddenly. |  |

### Microsoft 365 & Office

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Clear Microsoft Teams Cache** | Closes Teams (new and classic) and deletes its cache. Chats and files stay in the cloud. | Fixes Teams not loading, missing images, old status or sign-in loops. The user signs in again. | changes |
| **Office Quick Repair** | Opens the Office repair window. Quick Repair works offline and takes a few minutes. | Use when Word, Excel or Outlook crash or will not open. Ask the user to save and close Office first. | admin, changes |
| **Office Version & Update Channel** | Shows the installed Office product, version, bitness and update channel. | Needed before checking for known issues or matching 32/64-bit add-ins. |  |
| **Reset OneDrive Sync** | Resets the OneDrive client and starts it again. No files are deleted; it re-checks everything. | Use when OneDrive is stuck on "Processing changes" or shows no icon. | changes |
| **Reset Outlook Navigation Pane** | Starts classic Outlook and rebuilds its navigation pane settings. | Fixes "Cannot start Microsoft Outlook. Cannot open the Outlook window". Close Outlook first. | changes |
| **Start Outlook in Safe Mode** | Opens classic Outlook without add-ins or custom toolbars. | If Outlook works in safe mode, an add-in is the cause. Disable them under File > Options > Add-ins. |  |

### Remote Support

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Offer Remote Assistance (msra)** | Opens Windows Remote Assistance and offers help to a computer on the same network. | The user must accept. Needs the "Offer Remote Assistance" policy on the target PC. |  |
| **Quick Assist (Remote Help)** | Opens Microsoft Quick Assist to view or control another user's screen with a code. | Best option for users outside the office network. Both sides need internet access. |  |
| **Remote Desktop to a Computer** | Opens Remote Desktop to the computer you enter. | Signing in to a workstation this way locks the screen of the person using it. |  |

### Repair & Maintenance

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Cancel Scheduled Restart** | Cancels a restart or shutdown that has been scheduled. | Use when the user needs more time. |  |
| **Clear Chrome & Edge Cache** | Closes Chrome and Edge and deletes cached files. Passwords, bookmarks and history are kept. | Use when sites load wrongly or show old content. Ask the user to save open web forms first. | changes |
| **Fix No Sound (Restart Audio)** | Restarts the Windows audio services and lists the sound devices and their status. | Try this for "no sound" or a missing speaker icon before reinstalling drivers. | admin, changes |
| **Fix Wrong Clock (Time Sync)** | Starts the Windows Time service and forces a clock sync. | A wrong clock causes sign-in failures, certificate warnings and MFA codes being rejected. | admin, changes |
| **Rebuild Icon & Thumbnail Cache** | Deletes the icon and thumbnail cache and restarts Explorer. Open folder windows will close. | Fixes blank, wrong or missing icons and thumbnails. | changes |
| **Reset Microsoft Store Cache** | Clears the Microsoft Store cache with wsreset. Installed apps are kept. | Use when the Store will not open or app downloads are stuck. | changes |
| **Restart PC in N Minutes** | Warns the user and restarts the PC after the given delay. Unsaved work is lost. | Gives the user time to save. Cancel it with "Cancel Scheduled Restart". | caution |
| **Restart Spooler & Purge Queue** | Restart print spooler and delete stuck .spl / .shd print jobs. | Fixes stuck print jobs. All waiting jobs are deleted and must be printed again. | admin, changes |
| **Restart Windows Explorer** | Restart explorer.exe to fix frozen taskbars, missing icons, or desktop lag. | Fixes a frozen taskbar or Start menu without a restart. Open folders close. | changes |

### App Installers

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Get AnyDesk Portable** | Downloads AnyDesk from anydesk.com to the Desktop and starts it. | Give remote support to users outside the network. | changes |
| **Install 7-Zip** | Silent installation of 7-Zip archive utility. | Open .7z, .rar and other archives. | admin, changes |
| **Install Google Chrome** | Silent installation of Google Chrome browser. | New PC setup or browser repair. | admin, changes |
| **Install Notepad++** | Silent installation of Notepad++ editor. | Handy editor for logs and scripts. | admin, changes |

### Windows Tools & Settings

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Credential Manager** | Opens Credential Manager to view, edit or remove saved sign-ins. | Remove old passwords here after a user changes their password. |  |
| **Date & Time (timedate.cpl)** | Opens the classic date, time and time zone panel. | Correct a wrong time zone after travel or a fresh install. |  |
| **DirectX Diagnostic (dxdiag)** | Launch DirectX hardware, video, audio, and display driver diagnostic tool. | Use for display, game or video problems, and to see the graphics driver version. |  |
| **IPConfig Detailed (/all)** | Query detailed IP, DHCP lease, DNS servers, Subnet mask, and MAC addresses. | First step for any network ticket. An address starting with 169.254 means DHCP failed. |  |
| **Network Connections (ncpa.cpl)** | Open Windows Network Adapter Connections Control Panel. | Enable, disable or configure network adapters. |  |
| **Printers Folder** | Opens the classic Devices and Printers window. | Quickest way to printer properties, ports and preferences. |  |
| **Programs & Features (appwiz.cpl)** | Classic Control Panel uninstaller and Windows Features enabler. | Uninstall or repair a program. |  |
| **Projection Mode (Duplicate / Extend)** | Opens the same panel as Windows+P to duplicate or extend the screen. | Use in meeting rooms when the projector shows nothing. |  |
| **Settings: Bluetooth & Devices** | Opens Bluetooth and connected device settings. | Pair or remove headsets, mice and keyboards. |  |
| **Settings: Camera Privacy** | Opens the page that controls which apps can use the camera. | Check this first when the camera is black in Teams or Zoom. |  |
| **Settings: Default Apps** | Opens the page that sets which app opens links and file types. | Fixes PDFs or links opening in the wrong program. |  |
| **Settings: Display** | Opens display settings for resolution, scaling and multiple monitors. | Use for blurry text, wrong resolution or a monitor that is not detected. |  |
| **Settings: Microphone Privacy** | Opens the page that controls which apps can use the microphone. | Check this first when others cannot hear the user in calls. |  |
| **Settings: Network & Internet** | Modern Windows Network, Wi-Fi, Ethernet, and Proxy settings. | Wi-Fi, VPN, proxy and airplane mode in one place. |  |
| **Settings: Windows Update** | Direct shortcut to Windows Update and patch checking page. | Check for, pause or review Windows updates. |  |
| **Snipping Tool** | Opens the Windows screenshot tool. | Capture error messages to attach to the ticket. |  |
| **Sound Panel (mmsys.cpl)** | Opens the classic playback and recording device panel. | Set the default speaker or microphone, or enable a disabled device. |  |
| **System Info GUI (msinfo32)** | Full Windows System Information hardware and driver tree. | Full hardware and driver details for escalations. Use File > Save to attach them. |  |
| **Task Manager (taskmgr)** | Launch Windows Task Manager for performance, CPU, RAM, and startup apps. | See what is using CPU, memory or disk, and manage startup apps. |  |

## L2 - Desktop / Field Support (101)

### System & Diagnostics

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **App Crash & Hang History (7 days)** | Lists app crashes and hangs with the faulting app and module. | The faulting module often names the cause, such as a graphics driver or add-in. |  |
| **Automatic Services That Are Stopped** | Lists services set to start automatically that are not running, with their exit code. | Finds the failed service behind an app that will not work. Exit code 0 is usually normal. |  |
| **Blue Screen & Power Loss Events** | Lists blue screens (BugCheck) and unexpected shutdowns from the last 30 days. | BugCheck shows a stop code. Kernel-Power 41 alone usually means power loss or a held power button. |  |
| **BSOD Mini-Dump Inspector** | Check %SystemRoot%\Minidump for crash dumps and blue screen records. | Check whether crash dumps exist to send to a vendor or open in WinDbg. | admin |
| **Non-Microsoft Services** | List running third-party background services and agent daemons. | Spot third-party services that cause slowness or conflicts. |  |
| **RAM Slots & Modules** | Lists each memory module with slot, size, speed and part number, plus the board maximum. | Check free slots and matching parts before ordering an upgrade. |  |
| **Reliability Monitor** | Opens the timeline of crashes, installs and updates. | Shows at a glance what was installed on the day problems began. |  |
| **Schedule Memory Test** | Opens Windows Memory Diagnostic, which tests RAM during the next restart. | Use after random blue screens or freezes. Results appear in the System log as MemoryDiagnostics-Results. | admin |
| **Search Event Logs by Text** | Finds System and Application events whose message contains your text. | Search for an app name, driver or error code from the user's screenshot. |  |
| **WhoAmI Security Privileges** | Logged-in user SID, group memberships, and assigned Windows security privileges. | Check group membership and privileges when access is denied. |  |

### Performance

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Performance Sample (15 seconds)** | Samples CPU, free RAM, disk queue and disk busy time and shows the averages. | Disk busy near 100% points to a failing or slow drive. A CPU queue above twice the core count means overload. |  |
| **Power Plans** | Lists power plans and marks the active one. | A PC stuck on "Power saver" feels slow even when nothing is wrong. |  |
| **Slow Boot Analysis** | Shows recent boot durations and the apps or services Windows blames for delays. | Compare the boot times, then remove or delay the items listed as slow. | admin |
| **What Keeps the PC Awake** | Shows what is blocking sleep, what last woke the PC and which devices may wake it. | Use for laptops that drain in the bag or PCs that wake at night. | admin |

### Network & Connectivity

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **ARP Table (arp -a)** | Show active IP-to-Physical Address ARP cache entries. | Match IP addresses to MAC addresses, or spot an IP conflict. |  |
| **Listening Ports & Connections** | Map TCP/UDP ports to process names and PIDs. | Find which program uses a port, or confirm a service is listening. |  |
| **Network Adapter Details** | Shows every adapter with link speed, driver version, driver date and error counters. | A 100 Mbps link on a gigabit port means a bad cable. Rising errors mean a cable or driver fault. |  |
| **Packet Loss per Hop (pathping)** | Measures packet loss at each hop. Takes about two minutes. | Use for choppy calls or dropping VPN. Loss that continues to the last hop is the real problem. |  |
| **Remove System Proxy (WinHTTP)** | Sets the system proxy back to direct access. | Fixes Windows Update or activation errors caused by an old proxy. Skip it if your company uses one. | admin, changes |
| **Reset Winsock & TCP/IP Stack** | Reset Winsock catalog and TCP/IP stack (requires computer restart). | Last resort when nothing connects after malware or VPN removal. Fixed IP settings are lost. | admin, caution |
| **Restart Network Adapter** | Disables and re-enables one adapter. The connection drops for a few seconds. | Clears a stuck adapter without a reboot. Do not use it over a remote session. | admin, caution |
| **Set DNS Servers** | Sets fixed DNS servers on one adapter. Enter "auto" to return to DHCP. | Test whether DNS is the fault. Never leave public DNS on a domain PC; it breaks sign-in and policies. | admin, changes |
| **Show Hosts File Entries** | Lists active entries in the hosts file, which override DNS. | Check when one site fails on a single PC. Unexpected entries can be malware. |  |
| **Show Saved Wi-Fi Passwords** | Extract all saved wireless profiles and display clear-text security keys. | Connect another device to a known network. Clear the console afterwards. | admin |
| **Test a TCP Port** | Checks whether a TCP port on a remote host accepts connections. | Tells you if a firewall or stopped service is blocking an app. Common: 443 web, 3389 RDP, 445 files, 1433 SQL. |  |
| **Trace Route** | Lists every network hop to a destination with response times. | Shows where traffic stops or slows down. Stars on one middle hop are usually harmless. |  |
| **VPN Connections & Status** | Lists Windows VPN profiles with server, tunnel type and status. | Confirm the server address and tunnel type before re-creating a profile. Third-party clients are not listed. |  |
| **Wi-Fi Problem Report** | Builds and opens the Windows WLAN report with three days of connects, drops and reasons. | Best evidence for "Wi-Fi keeps dropping". Look for the disconnect reason codes. | admin |

### Storage & Disks

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Check Disk Read-Only Scan** | Perform non-destructive file system integrity scan on C:. | Check for file system errors without changing anything. | admin |
| **Clean Up Old Update Files (WinSxS)** | Removes superseded Windows components with DISM. Can free several GB. | Safe way to shrink WinSxS. Never delete that folder by hand. Takes 5 to 20 minutes. | admin, changes |
| **Copy a Folder (robocopy)** | Copies a folder with all subfolders, retries and restart support. Deletes nothing at the target. | Best for user data moves to a new PC or USB drive. Exit codes 0 to 7 mean success. | changes |
| **Disk Wear, Temperature & Errors** | Reads SSD wear, temperature, power-on hours and error counts from each drive. | Back up and replace a drive with uncorrected errors or wear near 100%. | admin |
| **Find Top 20 Large Files (>500MB)** | Scan system drive for large space-consuming files. | Find what is filling the disk. Can take several minutes. | admin |
| **Largest Folders in a Path** | Totals the size of each folder directly under a path and sorts by size. | Work down from C:\Users to find what is filling the disk. Large paths take a while. |  |
| **Optimize Drive C: (TRIM / Defrag)** | Runs the right optimization for the C: drive: TRIM on SSDs, defragmentation on hard disks. | Windows picks TRIM for SSDs and defragmentation for hard disks. | admin, changes |
| **Schedule Disk Repair (chkdsk /f)** | Schedules a file system repair for the next restart. | Use after the read-only scan reports errors. Back up first; the PC is unusable while it runs. | admin, caution |

### Printers & Devices

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Add a Printer by IP Address** | Creates a TCP/IP port and installs a printer with a driver that is already on this PC. | Use when there is no print server. Pick the driver from the list of drivers on this PC. | admin, changes |
| **Back Up All Drivers** | Exports every third-party driver into a folder. | Do this before a reinstall, especially for older laptops whose drivers are hard to find. | admin |
| **Connected USB Devices** | Lists USB devices that are connected right now with their status. | Confirms whether Windows sees a device at all. If it is missing, try another port or cable. |  |
| **Devices with Driver Problems** | Lists devices with a warning in Device Manager and their problem code. | Code 28 means no driver, 43 means the device failed, 10 means it cannot start. |  |
| **Monitor Models & Serials** | Reads the maker, model and serial number from each connected monitor. | Asset checks and docking station problems, without looking behind the screen. |  |
| **Print Drivers Installed** | Lists installed printer drivers with version and maker. | Find the exact driver name, or a faulty driver that crashes the spooler. |  |
| **Remove a Printer** | Deletes one printer from this PC. The driver stays installed. | Remove a broken printer, then add it again. | changes |
| **Third-Party Driver List** | Lists non-Microsoft drivers with version and date, newest first. | Find a driver that changed just before crashes began, or an outdated graphics or network driver. |  |

### Users & Accounts

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Add User to Local Administrators** | Gives a user full administrator rights on this PC. | Only with approval. Use the form DOMAIN\user, or just the name for a local account. | admin, caution |
| **Entra ID / Domain Join Status** | Shows whether the PC is Entra joined, domain joined or registered, and the sign-in token state. | For Microsoft 365 single sign-on problems, check that AzureAdPrt is YES. |  |
| **Remove User from Local Administrators** | Takes administrator rights away from a user on this PC. | Make sure another working administrator account exists first. | admin, caution |
| **Reset a Local User Password** | Sets a new password on a local account. You type it in a separate window, hidden. | Local accounts only. The user loses access to files encrypted with EFS and passwords saved in Windows. | admin, caution |
| **User Profiles & Last Use** | Lists user profiles on this PC with path, last use and whether they are loaded. | Find old profiles that waste space, or a temporary profile (path ending in TEMP). | admin |

### Active Directory

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **AD Group Membership of a User** | Lists every group a domain user belongs to directly. | Compare with a colleague who has access to find the missing group. |  |
| **AD User Status (locked, expiry, last logon)** | Shows lock state, password age, bad password count and last sign-in for a domain user. | First check for "I can't sign in". Tells you whether to unlock, reset or enable. |  |
| **Add User to AD Group** | Adds a domain user to a security or distribution group. | Follow your approval process. The user must sign out and in for it to take effect. | changes |
| **Group Policy HTML Report** | Builds a full report of applied and denied policies and opens it in the browser. | Shows which policy sets a value and why a policy was filtered out. | admin |
| **Repair Domain Trust** | Repairs the broken domain trust without leaving and rejoining the domain. | Needs a domain account with rights to reset the computer account, and network access to a domain controller. | admin, changes |
| **Reset AD Password** | Sets a temporary password, unlocks the account and makes the user change it at next sign-in. | Verify the caller's identity first. The password is typed hidden in a separate window. | caution |
| **Test Domain Trust** | Checks the secure channel between this PC and the domain. | Use for "The trust relationship between this workstation and the primary domain failed". | admin |
| **Unlock AD Account** | Unlocks a locked domain user account. | If it locks again soon, an old password is saved on a phone, mapped drive or service. | changes |

### Windows Server & AD

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Active RDP & User Sessions** | List active interactive and remote desktop user sessions. | Check who is signed in before restarting a server. |  |
| **Applied Group Policies (gpresult)** | Generate summary report of all applied GPO policies. | See which policies apply to this user and PC. |  |
| **List SMB File Shares** | Display SMB shared folders, local paths, and client sessions. | See what is shared from this PC and who is connected. | admin |

### Security & Defender

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **BitLocker Status** | Shows encryption state, percentage and protector types for each drive. | Check before BIOS updates or board repairs, because those can trigger the recovery screen. | admin |
| **Defender Health Status** | Shows real-time protection, tamper protection, signature age and last scan times. | Confirm protection is on. "Passive" mode means another antivirus is in charge. |  |
| **Defender Threat History** | Lists threats Defender has detected, with severity and the files involved. | Use when a user reports a virus pop-up, to see whether anything real was found. | admin |
| **Failed Sign-ins (24 hours)** | Lists failed sign-ins with user name, source address and logon type. | Find the device behind a lockout, or password guessing. Type 3 is network, 10 is RDP. | admin |
| **Firewall Profiles Status** | Check Domain, Private, and Public firewall rule profiles. | All three profiles should be enabled. |  |
| **Installed Antivirus Products** | Lists antivirus products registered with Windows Security (desktop Windows only). | Two active products slow a PC down and can block each other. |  |
| **Secure Boot & TPM Check** | Shows Secure Boot state, TPM presence and TPM version. | Windows 11 needs both Secure Boot support and TPM 2.0. | admin |
| **Show BitLocker Recovery Key** | Displays the 48-digit recovery password for a drive. | Save it before BIOS or hardware work. Treat it like a password and clear the console afterwards. | admin |
| **Suspend BitLocker for One Restart** | Pauses BitLocker protection until the next restart, then turns it back on. | Run just before a BIOS or firmware update to avoid the recovery key prompt. | admin, caution |

### Updates & Patching

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Install All Windows Updates** | Downloads and installs every waiting Windows update. It does not restart the PC. | Use for new PC setup or patching. May take an hour; restart afterwards if it says so. | admin, caution |
| **Reset Windows Update** | Stops the update services, renames the download caches so they rebuild, and starts the services again. | Fixes updates stuck at a percentage or failing with 0x8024 errors. Old caches are kept with a .bak name. | admin, changes |
| **Uninstall a Windows Update** | Starts removal of one update by its KB number. Windows shows its own confirmation. | Use when a specific update caused the fault. Some servicing updates cannot be removed. | admin, caution |
| **Update All Apps (winget)** | Silently updates every installed app that winget knows. Open apps may close. | Good routine maintenance. Ask the user to save their work first. | admin, changes |
| **Windows Update Failures** | Lists recent update results with the error code of each failure. | Search the KB number together with the error code to find the known fix. |  |

### Microsoft 365 & Office

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Outlook Data Files (OST / PST) Size** | Finds the user's Outlook data files with size and last change. | Files near 50 GB make Outlook slow or read-only. An OST can be rebuilt; a PST cannot. |  |

### Remote Support

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Remote PC: Basic Info** | Reads model, serial, signed-in user, Windows version, uptime and free space from another PC. | Look at a PC without disturbing the user. Needs admin rights there and WinRM enabled. |  |
| **Remote PC: Restart** | Warns the user, then restarts another computer after 60 seconds. | Check who is signed in first. Cancel with: shutdown /a /m \\computer | caution |
| **Remote PC: Who Is Signed In** | Lists sessions on another computer with state and idle time. | Check before restarting someone's PC or server. |  |
| **Remote PowerShell Session** | Opens an interactive PowerShell session on another computer. | Fix things in the background while the user keeps working. Type exit to leave. Needs WinRM. |  |

### Repair & Maintenance

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Create a Restore Point** | Creates a System Restore point. Windows allows one per 24 hours by default. | Do this before registry edits, driver changes or risky repairs. | admin, changes |
| **DISM Component Store Repair** | Scan and repair Windows Component Store via RestoreHealth. | Run when sfc cannot repair files. Needs internet and 10 to 30 minutes. | admin, changes |
| **Enable Remote Desktop (RDP)** | Enable RDP in registry and open Windows Firewall rules. | Allow remote sign-in to this PC. Never expose RDP directly to the internet. | admin, caution |
| **Rebuild Windows Search Index** | Tells Windows Search to delete and rebuild its index. | Fixes missing results in Start or Outlook. Search is incomplete until it finishes, often some hours. | admin, changes |
| **Re-register Built-in Windows Apps** | Re-registers Start, Search and other built-in apps for the current user. | Use when Start, Calculator or Photos will not open and sfc / DISM did not help. Some red errors are normal. | changes |
| **Restart a Service** | Restarts one Windows service and shows its status. | Pick the service from the list. Typing the first letters jumps to it. Services that depend on it restart too. | admin, changes |
| **System File Checker (sfc /scannow)** | Scan and repair corrupted Windows system files. | Use when Windows features crash. If it cannot repair files, run DISM and then this again. | admin, changes |

### Windows Tools & Settings

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Computer Management (compmgmt.msc)** | All-in-one console: Task Scheduler, Local Users, Shared Folders, Performance. | One window for disks, users, shares, services and logs. | admin |
| **Device Manager (devmgmt.msc)** | Inspect hardware drivers, USB controllers, and missing hardware devices. | Look for yellow warning signs, then update or roll back that driver. |  |
| **Disk Management (diskmgmt.msc)** | Launch partition manager, volume shrink/extend, and drive letter assigner. | Give a new or missing drive a letter, or resize a partition. Back up before resizing. | admin |
| **Event Viewer (eventvwr.msc)** | Open Windows Event Viewer logs for System, Security, and Application. | Read detailed errors around the time a problem happened. |  |
| **Local Group Policy (gpedit.msc)** | Opens the local policy editor. Not included in Windows Home. | Check or change a policy on one PC. Domain policies override it. | admin |
| **Local Users and Groups (lusrmgr.msc)** | Opens the local account and group manager. Not included in Windows Home. | Manage local accounts, group membership and password options. | admin |
| **Resource Monitor (resmon)** | Deep real-time per-PID CPU, Disk I/O, Network, and Memory inspector. | Find which process is using the disk or network, or locking a file. |  |
| **Services Manager (services.msc)** | Manage background services, startup types, and restart services. | Check whether the service behind a failing app is running. |  |
| **System Configuration (msconfig)** | Opens boot options and service selection. | Use for a clean boot or safe mode. Remember to turn safe mode off again. | admin |
| **System Properties (sysdm.cpl)** | Computer Name, Domain join, Remote Desktop, and Environment Variables. | Rename the PC, join a domain, or edit environment variables. |  |
| **System Restore (rstrui)** | Opens the System Restore wizard to go back to an earlier restore point. | Undo a bad driver or program install. Documents are not affected. | admin |
| **Task Scheduler** | Opens Task Scheduler. | Check why a scheduled script or backup did not run. Look at "Last Run Result". |  |
| **User Certificates (certmgr.msc)** | Opens the current user's certificate store. | Check expired or missing certificates for VPN, Wi-Fi or signed email. |  |
| **Windows Features** | Opens the dialog that turns Windows components on or off. | Enable .NET 3.5, Hyper-V, Telnet Client or SMB 1.0 (avoid SMB 1.0 where possible). | admin |
| **Windows Firewall (firewall.cpl)** | Windows Defender Firewall configuration and port rules applet. | Check whether the firewall is on for the current network. |  |

## L3 and above - SysAdmin / Engineer (67)

### System & Diagnostics

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Collect Support Bundle (ZIP)** | Saves event logs, system info, network settings, drivers and installed updates as one ZIP in the logs folder. | Attach to a vendor case. It contains names and addresses, so share it with care. | admin |
| **Most Frequent Errors (7 days)** | Groups System and Application errors by source and ID and counts them. | Shows the recurring problem instead of single events. Research the top line first. |  |

### Performance

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Disk Latency per Volume** | Samples read and write latency and queue length for each volume five times. | Sustained latency above 20 ms hurts databases and virtual machines. |  |

### Network & Connectivity

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Find Live Hosts in My Subnet (/24)** | Pings all 254 addresses of the current /24 network and lists the ones that answer. | Only on networks you manage. Finds free addresses and unknown devices; some hosts ignore ping. |  |
| **Find the Largest Working MTU** | Tests packet sizes with "do not fragment" set and reports the largest that passes. | For VPN links where ping works but file copies or websites hang. Normal is 1500. |  |
| **Packet Capture (60 seconds)** | Records network traffic for 60 seconds with the built-in pktmon and saves a Wireshark file. | Reproduce the fault while it runs. Captures can contain private data, so handle the file with care. | admin |
| **Routing Table (route print)** | Display active IPv4 and IPv6 network routes and metrics. | Check VPN and multi-adapter routing problems. |  |

### Active Directory

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Accounts with Non-Expiring Passwords** | Lists enabled accounts whose password never expires, with the password age. | Security audit. Move old service accounts to managed service accounts (gMSA). |  |
| **AD Replication Summary** | Shows replication failures and the largest delay for every domain controller. | Failures or a delay above one hour explain passwords and policies that differ between sites. | admin |
| **Audit Privileged AD Groups** | Lists members of Domain, Enterprise and Schema Admins, including nested members. | Run monthly. Every name should be known and justified. |  |
| **Back Up All Group Policies** | Exports every GPO in the domain to a dated folder. | Run before any policy change so you can roll back. |  |
| **Disable AD User (Leaver)** | Disables a domain account and notes the date in its description. Nothing is deleted. | First step for a leaver. Also revoke Microsoft 365 sessions with "Revoke Microsoft 365 Sessions". | caution |
| **Domain Controller Health (dcdiag)** | Runs the standard health tests and shows only the failures. | Run on a domain controller first when sign-ins, policies or replication misbehave. | admin |
| **Domain Time Hierarchy** | Shows this machine's time source and offset, and compares all domain controllers. | Kerberos fails when clocks differ by more than 5 minutes. The PDC should use a reliable outside source. |  |
| **Find Account Lockout Source** | Reads lockout events (4740) on the PDC emulator and shows the computer that caused each one. | Go to the "Caller" computer and clear old saved passwords. Needs access to the DC security log. |  |
| **Find Duplicate SPNs** | Searches the domain for service principal names registered twice. | Duplicates break Kerberos for SQL and web services ("Cannot generate SSPI context"). |  |
| **FSMO Role Holders** | Shows which domain controllers hold the five FSMO roles, and the functional levels. | Check before retiring or rebooting a domain controller. |  |
| **Inactive User Accounts** | Lists enabled users who have not signed in for the given number of days. Read-only. | For access reviews and licence cleanup. Check service accounts before disabling anything. |  |
| **Kerberos Tickets** | Lists the Kerberos tickets of the current session with encryption type and expiry. | Check whether single sign-on really uses Kerberos. No ticket for a service means a fallback to NTLM. |  |
| **List All Domain Controllers** | Lists every domain controller with site, IP address, OS and Global Catalog role. | Quick map of the domain before maintenance or troubleshooting. |  |
| **List Deleted AD Objects** | Shows whether the AD Recycle Bin is enabled and lists recently deleted objects. | Find an account deleted by mistake, then restore it with Restore-ADObject and its ObjectGUID. |  |
| **Read LAPS Admin Password** | Shows the managed local administrator password of a computer (Windows LAPS). | Use to sign in to a PC that lost its domain trust. Reading it is audited; close the window afterwards. |  |
| **Stale Computer Accounts** | Lists enabled computers that have not signed in for the given number of days. Read-only. | Review for cleanup. Disable first and delete weeks later. |  |

### Windows Server & AD

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Close an Open Network File** | Forces one open file closed by its FileId. The user can lose unsaved changes. | Take the FileId from "Open Files on This File Server" and contact the user first. | admin, caution |
| **DHCP Scope Usage** | Shows each DHCP scope with used and free addresses. | Above 90% in use, new devices stop getting an address. Extend the scope or shorten leases. |  |
| **DNS Zones & Forwarders** | Lists zones, forwarders and scavenging settings of a DNS server. | Check forwarders when outside names fail, and scavenging when old records remain. |  |
| **Health Check for Several Servers** | Checks uptime, CPU, RAM and lowest free disk on a list of servers. | Morning check. Needs admin rights and WinRM on each server. |  |
| **IIS Sites & App Pools** | Lists IIS sites with state and bindings, and every application pool. | Find a stopped pool behind a 503 error, or a wrong binding. | admin |
| **Installed Server Roles & Features** | Lists every role and feature installed on this server. | Document a server before migration, or find roles that should not be there. |  |
| **NTFS Permissions of a Folder** | Lists who has which rights on a folder and whether they are inherited. | Explains "access denied". Compare with share permissions; the stricter one wins. |  |
| **Open Files on This File Server** | Lists files that network users have open, with user and computer. | Find who is locking a file that others cannot edit or delete. | admin |
| **Recycle One IIS App Pool** | Recycles a single application pool without restarting all of IIS. | Prefer this over iisreset on shared servers, because other sites stay online. | admin, changes |
| **Restart IIS Web Server (iisreset)** | Restart Internet Information Services and W3WP pools. | All websites on the server go offline briefly. Prefer recycling a single app pool. | admin, caution |
| **Shadow Copy Writers (VSS)** | Lists shadow copy writers with their state and last error, and existing shadow copies. | Backups fail when a writer is "Failed". Restart the service that owns it or reboot. | admin |
| **Sign Out a User Session** | Signs out one session by its ID. Unsaved work in that session is lost. | For stuck Remote Desktop sessions. Take the ID from "Active RDP & User Sessions". | admin, caution |
| **Windows Server Backup Status** | Shows the last successful backup, last result and next scheduled run. | Daily check. A backup only counts once a restore has been tested. | admin |

### Virtualization & Cluster

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Failover Cluster Health** | Shows cluster nodes, roles, quorum and shared volumes. | All nodes should be "Up" and all roles "Online" before patching a node. | admin |
| **Hyper-V Checkpoints & Age** | Lists all VM checkpoints with creation date. | Old checkpoints grow until the disk is full. Remove them in Hyper-V Manager, never by deleting files. | admin |
| **Hyper-V Virtual Machines** | Lists virtual machines with state, CPU, memory, uptime and replication health. | Overview of a Hyper-V host before maintenance. | admin |

### Security & Defender

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Active Inbound Allow Rules** | Lists enabled inbound allow rules that are not part of a built-in Windows group. | Review for rules left behind by old software or tests. | admin |
| **Active Outbound Connections by Process** | Lists connections to public addresses with the process and its path. | Incident triage. Check unknown programs that talk to unknown addresses. |  |
| **Audit Policy Settings** | Shows which security events Windows records. | Check this when expected events such as 4625 or 4740 are missing from the Security log. | admin |
| **Certificates Expiring Soon** | Lists computer certificates that have expired or will expire within the given days. | Run monthly on web, RDP and Exchange servers to prevent outages. |  |
| **Check a Website's TLS Certificate** | Connects to a server and shows its certificate, expiry date and TLS version. | Confirms a renewed certificate is really live, also on internal servers. |  |
| **Open an Inbound Firewall Port** | Creates an inbound allow rule for one TCP port on Domain and Private networks. | Get approval first. Public networks stay blocked. Remove the rule when it is no longer needed. | admin, caution |
| **Persistence Check (autostart points)** | Lists Run keys, non-Microsoft scheduled tasks and WMI event consumers. | Quick malware check. Look for random names, scripts in user folders or encoded commands. | admin |
| **SMB 1.0 & Signing Audit** | Shows whether insecure SMB 1.0 is enabled and whether SMB signing is required. | SMB 1.0 should be off everywhere. It was the entry point for WannaCry. | admin |
| **Unquoted Service Paths** | Finds services whose program path has spaces but no quotes. | A known privilege escalation weakness. Fix by adding quotes to ImagePath in the registry. |  |

### Microsoft 365 & Office

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Exchange Online Mailbox Check** | Shows mailbox size, forwarding and inbox rules. | Hidden forwarding or strange rules are a classic sign of a hacked mailbox. |  |
| **Exchange Online Message Trace** | Shows whether messages to a recipient were delivered, filtered or failed in the last 48 hours. | For "I never got the e-mail". FilteredAsSpam means it is in quarantine or Junk. |  |
| **Force Intune Sync** | Starts the Intune (MDM) sync tasks on this device. | Use when an app or policy has not arrived. Results can take 15 minutes. | admin, changes |
| **Microsoft 365 User Overview** | Shows account state, last password change and assigned licences of a cloud user. | Opens a Microsoft sign-in. Quick check for "can't sign in to Microsoft 365". |  |
| **Revoke Microsoft 365 Sessions** | Signs a user out of all Microsoft 365 apps and devices. | Compromised account or leaver. Reset the password or disable the account first. | caution |

### Repair & Maintenance

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Boot Configuration (bcdedit)** | Shows the boot loader entries. Read-only. | Check boot paths and safe mode flags after cloning a disk or a failed start. | admin |
| **Recovery Environment Status** | Shows whether Windows Recovery (WinRE) is enabled and where it is stored. | Must be enabled for reset, BitLocker recovery and remote wipe to work. | admin |
| **WMI Repository Check** | Checks whether the WMI database is consistent. | Broken WMI causes failed inventory, monitoring and policies. Try winmgmt /salvagerepository if inconsistent. | admin |

### Automation & PowerShell

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Enable PowerShell Remoting** | Turns on WinRM and its firewall rules so the PC can be managed remotely. | Needed for the Remote PC commands. On a domain, prefer enabling it with Group Policy. | admin, caution |
| **Export PC Inventory to CSV** | Adds this PC's name, model, serial, CPU, RAM, disk and Windows version as one row to a CSV file. | Run on each PC from the same USB stick to build an asset list. |  |
| **Failed Scheduled Tasks** | Lists non-Microsoft scheduled tasks whose last run did not return 0. | Finds silent failures of backups and scripts. 267009 means running, 267011 means never run. |  |
| **Installed PowerShell Modules** | Lists the PowerShell version, execution policy and installed gallery modules. | Check requirements before running a script from someone else. |  |
| **Run a Command on Several PCs** | Runs one PowerShell command on every computer in a list and shows the results. | Test on one PC first. Needs admin rights and WinRM on each target. | caution |
| **Silent Install from USB Folder** | Installs an MSI or EXE from the installers folder silently and shows the exit code. | EXE switches differ by vendor: try /S, /silent or /quiet. Codes 0 and 3010 mean success (3010 = restart). | admin, caution |

### Windows Tools & Settings

| Command | What it does | When and how to use it | Flags |
| :--- | :--- | :--- | :--- |
| **Advanced Firewall (wf.msc)** | Opens Windows Defender Firewall with Advanced Security. | Create detailed rules, IPsec settings and view what is monitored. | admin |
| **Computer Certificates (certlm.msc)** | Opens the certificate store of the computer account. | Manage server certificates for IIS, RDP and LDAPS. | admin |
| **Local Security Policy (secpol.msc)** | Opens password, lockout, audit and user rights policies of this PC. | Check user rights such as "Log on as a service". Not included in Windows Home. | admin |
| **Performance Monitor (perfmon)** | Opens Performance Monitor for live counters and long recordings. | Record counters over hours to catch problems that come and go. |  |
| **Registry Editor (regedit)** | Open Windows Registry Editor (HKLM / HKCU). | Export the key first (File > Export). Wrong edits can stop Windows from starting. | admin |
