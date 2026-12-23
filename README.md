# ⚡ ZEN COMMAND
### Portable IT support and SysAdmin console for Windows. 257 ready-to-run commands on a USB stick, no installation.

[![Latest release](https://img.shields.io/github/v/release/Iqam101/zen-command?style=flat-square)](https://github.com/Iqam101/zen-command/releases/latest)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011%20%7C%20Server%202016--2025-0078D6?style=flat-square&logo=windows)](https://github.com/Iqam101/zen-command)
[![Runtime](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=flat-square)](LICENSE)

![Zen Command](docs/screenshots/01_zen_command_matrix.png)

Click a command on the left, read the result on the right. Every command says **what it does** and **when to use it**.

## Get started

1. Download `ZenCommand_v…_Portable_USB.zip` from the [latest release](https://github.com/Iqam101/zen-command/releases/latest).
2. Extract it to a USB stick or any folder.
3. Start `ZenCommand.exe`, or `Run_As_Admin.bat` for commands marked **ADMIN**.

## Commands by support level

| Level | Commands | Examples |
| :--- | :--- | :--- |
| **L1 Helpdesk** | 89 | Quick PC triage, printers, mapped drives, Wi-Fi, Teams / Outlook / OneDrive fixes, clock sync, account check |
| **L2 Desktop** | 101 | Port tests, drivers, BitLocker, Windows Update reset, domain trust repair, AD unlock and password reset, remote PCs |
| **L3+ SysAdmin** | 67 | dcdiag, replication, FSMO, lockout source, LAPS, DHCP / DNS / IIS, Hyper-V, clusters, certificates, Exchange Online, packet capture |

**[See the full command reference →](COMMANDS.md)**

Each command also shows how careful you need to be:

- No badge: only reads information.
- **CHANGES**: modifies something on the computer.
- **CAUTION**: can interrupt work or is hard to undo. Zen Command asks before it runs.

Commands that need a host name, user name or similar ask for it first. AD, Hyper-V, Exchange Online and other role commands need the matching PowerShell module and tell you when it is missing.

![Before running](docs/screenshots/07_before_running.png)

## Features

- **Find commands fast**: tabs for L1, L2, L3+, favorites and recent commands, a category list, and search (`Ctrl+F`).
- **Run it your way**: `RUN` shows live output with a `STOP` button. `TERM` opens a separate PowerShell or CMD window. `COPY` takes the script.
- **Pick instead of type**: commands that need a printer, network adapter, service, drive and similar show a drop-down of what is on the PC. [Picture](docs/screenshots/09_choose_from_list.png)
- **Find in the output**: type a word in the `FIND` bar above the console (`Ctrl+Shift+F`). Every match is marked and counted. `Enter` or `F3` goes to the next one, `Shift+Enter` or `Shift+F3` to the previous one. [Picture](docs/screenshots/08_find_in_output.png)
- **`? INFO`** shows the full description and the exact script before you run anything.
- **`UPDATE`** installs the newest version from this repository. It checks the SHA-256 of the download and keeps your settings, logs, installers and own scripts. The old program stays as `ZenCommand.previous.exe`.
- **System summary**: host, user, Windows version, uptime, CPU, RAM, disks, and the IP, gateway and MAC of the real network adapter.
- **Logs**: `SAVE LOG` writes the console to the `logs` folder.
- **Five retro themes**: [Amber CRT](docs/screenshots/02_zen_command_amber.png), [Norton / BIOS](docs/screenshots/03_zen_command_bios.png), [Retro 95](docs/screenshots/04_zen_command_retro95.png), [Obsidian Synth](docs/screenshots/05_zen_command_obsidian.png) and Matrix green.

## Add your own scripts

- Click `[➕ SCRIPT]` and paste your PowerShell or batch code, or
- drop a `.ps1`, `.bat` or `.cmd` file into the `scripts` folder and press `REFRESH`. Start the file with `# desc: what it does` (batch: `REM desc: …`) to give it a description.

## Folders

```
ZenCommand.exe        the program
Run_As_Admin.bat      starts it with administrator rights
COMMANDS.md           full command reference
scripts\              your scripts and the bundled ones
config\               theme, favorites and custom buttons
installers\           setup files for offline installs
logs\                 saved logs and reports
```

## Build from source

Needs only Windows with .NET Framework 4.8. This compiles, runs the tests and creates the package:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

To add a built-in command, see [Catalog/README.md](Catalog/README.md).

## Use responsibly

Use Zen Command only on computers and networks you are allowed to manage. Some commands show passwords or recovery keys, so clear the console afterwards.

## License

[MIT](LICENSE)
