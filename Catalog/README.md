# Command catalog

Every built-in command lives in one of these `.zcmd` text files, which are compiled into `ZenCommand.exe`.
To add a command, copy an existing block, edit it, and run `build.ps1`.

```
@@ l2_port_test                 unique id (never change it later: favorites use it)
title: Test a TCP Port
cat: Network & Connectivity     one of the categories in Services/CommandRepository.cs
lvl: L2                         L1, L2 or L3
risk: safe                      safe = read-only (default), change, danger = asks before running
admin: yes                      optional, needs administrator rights
mode: terminal                  optional, needs keyboard input, so it opens its own window
needs: ActiveDirectory          optional, PowerShell module that must be installed
icon: 🚪
desc: What the command does.
use: When and how to use it.
tags: words, for, search
param: Port | TCP port | 443    name | label | default | options
script:
Test-NetConnection $Target -Port $Port
```

- Each `param` becomes a PowerShell variable with that name. Values are passed as plain text and never run as code.
- `param` options, separated by commas: `optional` (may stay empty), `list=printers` (drop-down with the entries found on the PC, see `Services/PickLists.cs`), `current` (starts with the entry in use now, for example the default printer).
- Scripts must work in Windows PowerShell 5.1.
- `tests/Test-Catalog.ps1` checks every command without running it. `tests/Test-Engine.ps1` checks the script runner and the updater.
