# Changelog

## 2.3.0 - 2026-12-23

### Added
- Drop-down lists instead of typing: printers, printer drivers, network adapters, services, open apps, drives, mapped drives, local users and saved Wi-Fi networks. "Type it instead..." is still there for names that are not in the list.

### Fixed
- "Set Default Printer" did not last when Windows was set to manage the default printer. The command now turns that setting off.

## 2.2.0 - 2026-12-23

### Added
- `FIND` bar above the console. It searches the command output, marks and counts every match, and jumps between them with the arrows, `Enter` or `F3`.

### Fixed
- An update failed when a window from before the previous update was still open.

## 2.1.1 - 2026-12-23

### Fixed
- The updater now also refreshes `COMMANDS.md` and the pictures used by the README.

## 2.1.0 - 2026-12-23

### Added
- 201 new commands, 257 in total, sorted into L1 Helpdesk, L2 Desktop and L3+ SysAdmin.
- "When to use it" notes for every command, and a full reference in `COMMANDS.md`.
- `UPDATE` button that installs new versions from GitHub with a checksum check.
- Input fields for commands that need a host name, user name and similar.
- `CHANGES` and `CAUTION` badges, with a confirmation before risky commands.
- `INFO` window, favorites, recent commands, category list and better search.

### Fixed
- Scripts containing double quotes were broken when run. This affected many built-in commands.
- Batch files from the `scripts` folder did not run.
- Deleting a script left its file behind, so it came back.
- "SSD TRIM" forced a defragmentation. It now uses the right method for each drive type.
- The temp cleaner counted files it could not delete.
- The Wi-Fi password command failed on open networks.
- The scroll bar was almost invisible, and the system summary was cut off.
- The console was unreadable in the Retro 95 theme.
- Output from `sfc` was garbled.
