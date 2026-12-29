# Zenith and the Archer tools

A small set of tools I built, alone, while working in the receiving team of a 3PL logistics warehouse (Nov 2024 to Feb 2026). They automated the company's warehouse management system (PowerHouse, running over RDP), produced the team's daily reports and controlled who could run them.

None of this is clever or innovative software. The code is simple, sometimes rough, and it was written by hand at a time when AI could barely write working code. But it solved a real bottleneck: the team handled up to 20 containers a day, and the largest ones went from 2 to 3 days of manual data entry to at most one day.

| Folder | Project | What it is |
| --- | --- | --- |
| [`Zenith/`](Zenith) | **Zenith** | Desktop automation for receiving, inventory and reports (C#, WinForms, OpenCV, Tesseract) |
| [`Server/`](Server) | **Archer server** | My home server: authentication, sessions, a Discord bot for approvals, OCR jobs and file storage (ASP.NET Core, SignalR, Discord.Net) |
| [`Scout/`](Scout) | **Scout** | Reports tool: exports activity and receiving data from the WMS and builds customizable Excel reports (C#, WinForms, EPPlus) |

> This is a sanitized public copy of the source code. Company data, internal addresses, people's e-mail addresses, credentials and third-party audio were removed or replaced, and a few security issues in the server were fixed. See [What was changed for the public copy](#what-was-changed-for-the-public-copy).

## Screenshots

### Zenith login (access is granted by the Archer server)

![Login screen](https://github.com/user-attachments/assets/782e9e19-8a54-4061-bcb5-fbe171373b7c)

### Zenith main menu after access is granted

![Main menu](https://github.com/user-attachments/assets/a80b870e-b9d2-4a41-926e-aa811d33c8dd)

### Video: item code extraction

https://github.com/user-attachments/assets/8be6ba1b-1399-4d5b-ae0f-b0d883cc2300

## Zenith

### What it does

- **Receiving:** reads a container's item list (from Excel files and e-mail attachments), then enters every item, configuration and quantity in the WMS, line by line.
- **Container tracking:** keeps a list of containers with status, progress and releases, and sends the "done / incomplete / waiting" report e-mails through Outlook.
- **Reports:** converts CSV exports to Excel and Excel to PDF to build the daily *Pallet Putaway Report* (container, pallet and location).
- **Inventory and waves:** helper flows for adjustments, item configuration, wave calculation and other repetitive screens.

### How it works

**Finding things on screen.** Zenith takes a screenshot and uses template matching (EmguCV / OpenCV) to locate a window, button or text box from the small reference images in `img/find`. Then it moves the mouse there and clicks or types through InputSimulatorEx. Everything related to the mouse lives in `controllers/MouseHandler.cs`.

**Not clicking blindly.** The WMS ran inside an RDP session, so there was no API and no reliable way to know when the program was busy. Before starting, Zenith moves the cursor over window borders and text boxes and records the cursor handle for each "idle" shape (resize arrows, text beam, and so on). After almost every step, `Delay()` waits until the current cursor matches one of those idle shapes again, which means the WMS finished loading. This simple trick is what made the automation reliable.

**OCR.** Tesseract reads values that template matching can't, such as codes inside a field.

**Access control.** The tool only runs after the Archer server approves the machine, with a session token and periodic heartbeats. This kept it from being copied and used without my authorization.

### Project layout

| Folder (inside `Zenith/ArcherTools_0.0.1`) | What is inside |
| --- | --- |
| `methods/powerhouse` | The automated flows: receiving, pre-receiving, inventory, locations, waves |
| `navigation/powerhouse` | Map of WMS screens and the reference images used to find them |
| `controllers` | Mouse movement, clicks and cursor tracking |
| `ocr` | Tesseract wrapper |
| `office` | Outlook e-mail profiles and Excel handling |
| `logging` | Container reports and logs |
| `connection`, `utilities/auth` | Client side of the Archer server |
| `forms` | Windows Forms screens and user controls |

## Archer server

An ASP.NET Core server that ran on my own machine and was reachable only through my private Tailscale network.

- **Machine authentication:** a tool asks for access, the request shows up in Discord, and I approve or deny it with a bot command. Approved machines get a session token and must send heartbeats; dead or blacklisted sessions are dropped.
- **Discord bot:** commands to approve or deny requests, whitelist or blacklist sessions, change settings and register programs that can use the API.
- **Real time:** a SignalR hub pushes container updates to every Zenith instance.
- **OCR jobs:** scanned receiving documents are queued and read with Tesseract, then parsed into containers.
- **Files:** stores report files by date and lets the team download a day's reports as a zip.

## Scout

A WinForms tool for the team's recurring reports.

- Drives the WMS (with the same screen-finding approach as Zenith) to export employee activity and receiving reports.
- Builds Excel reports with customizable tables, filters, headers and table styles (EPPlus), including per-employee activity reports.
- Merges receiving reports, assigns a container to each ET report and prepares the e-mails that go with them.
- `Scout/ScoutProfiles` is the shared library with the report models and table logic.

## Tech

C# / .NET 8, Windows Forms, ASP.NET Core minimal APIs, SignalR, Discord.Net, EmguCV (OpenCV), Tesseract OCR, InputSimulatorEx, EPPlus, PdfiumViewer, PDFsharp, Outlook interop and Tailscale.

## Building

Requires the .NET 8 SDK; Zenith and Scout also require Windows.

```
dotnet build Zenith/ZenithProject.sln
dotnet build Server/ArcherSolutionsServer.sln
dotnet build Scout/ScoutReportsTool/ScoutReportTool.sln
```

Configuration comes from environment variables, never from the source code:

| Variable | Used by | Default |
| --- | --- | --- |
| `ZENITH_SERVER_HOST` | Zenith | `localhost` |
| `ZENITH_SERVER_PORT` | Zenith | `5001` |
| `ZENITH_AUTH_PORT` | Zenith | `59123` |
| `ARCHER_SERVER_HOST` | Scout | `localhost` |
| `ARCHER_CERT_PATH`, `ARCHER_CERT_PASSWORD` | Server | HTTPS disabled if not set |
| `DISCORD_BOT_TOKEN` | Server | bot disabled if not set |
| `DISCORD_ADMIN_IDS` | Server | comma-separated Discord user IDs allowed to run bot commands |
| `DISCORD_REQUEST_CHANNEL_ID` | Server | channel that receives access requests |

The desktop tools build, but they only do something useful on a machine with access to that specific WMS. The reference images were captured on the original screens, so they won't match anything else.

## What was changed for the public copy

This copy is a single snapshot of the latest version of each project, without the private repositories' history.

**Removed or replaced**
- Real e-mail addresses (coworkers, report lists and an external partner) were replaced with `example.com` placeholders.
- The Discord bot token, webhook URL, channel and user IDs, the HTTPS certificate path and password, and my private server's address were moved to environment variables.
- Reference images that contained an IP address, a client code or a test credential were removed or blanked.
- Zenith's sound effects were clips from games and shows, so the files were replaced with silent placeholders that keep the same names.

**Security fixes in the server**
- **Bot commands are now limited to allow-listed admins.** Before, anyone who could message the bot, even by DM, could approve access or change the server folder.
- **`zenith/*` endpoints now require a valid session token** in the `X-Session-Token` header; Zenith sends it after authentication.
- **`archer/download-files` now validates the date** (`yyyy-MM-dd`) before building a folder path, which blocks path traversal (`..\..\`). Its cache is also keyed by date, so a second download no longer returns the previous day's zip.
- **Program storage paths are validated:** no `..`, rooted paths or separators, and the final path must stay inside the program's folder.

The `archer/*` download endpoints still don't require a session, because the team opened them from a browser inside the private network.

## License

The code is under the Apache License 2.0 (see `LICENSE`). Some dependencies use other licenses: EmguCV is dual-licensed (GPL or commercial) and EPPlus 8 requires a license for commercial use.
