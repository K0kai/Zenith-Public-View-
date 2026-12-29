# Zenith

Desktop automation tool I built, alone, while working in the receiving team of a 3PL logistics warehouse (Nov 2024 to Feb 2026). It drove the company's warehouse management system (PowerHouse, running over RDP) the way a person would: finding windows and fields on screen, clicking, typing and reading the results back.

It is not a clever or innovative piece of software. The code is simple, sometimes rough, and it was written by hand at a time when AI could barely write working code. But it solved a real bottleneck: the team handled up to 20 containers a day, and the largest ones went from 2 to 3 days of manual data entry to at most one day.

> This is a sanitized public copy of the source code. Company data, internal addresses, people's e-mail addresses, credentials and third-party audio were removed or replaced. See [What was changed for the public copy](#what-was-changed-for-the-public-copy).

## Screenshots

### Login (access is granted by my own authentication server)

![Login screen](https://github.com/user-attachments/assets/782e9e19-8a54-4061-bcb5-fbe171373b7c)

### Main menu after access is granted

![Main menu](https://github.com/user-attachments/assets/a80b870e-b9d2-4a41-926e-aa811d33c8dd)

### Video: item code extraction

https://github.com/user-attachments/assets/8be6ba1b-1399-4d5b-ae0f-b0d883cc2300

## What it does

- **Receiving:** reads a container's item list (from Excel files and e-mail attachments), then enters every item, configuration and quantity in the WMS, line by line.
- **Container tracking:** keeps a list of containers with status, progress and releases, and sends the "done / incomplete / waiting" report e-mails through Outlook.
- **Reports:** converts CSV exports to Excel and Excel to PDF to build the daily *Pallet Putaway Report* (container, pallet and location).
- **Inventory and waves:** helper flows for adjustments, item configuration, wave calculation and other repetitive screens.

## How it works

**Finding things on screen.** Zenith takes a screenshot and uses template matching (EmguCV / OpenCV) to locate a window, button or text box from the small reference images in `img/find`. Then it moves the mouse there and clicks or types through InputSimulatorEx. Everything related to the mouse lives in `controllers/MouseHandler.cs`.

**Not clicking blindly.** The WMS ran inside an RDP session, so there was no API and no reliable way to know when the program was busy. Before starting, Zenith moves the cursor over window borders and text boxes and records the cursor handle for each "idle" shape (resize arrows, text beam, and so on). After almost every step, `Delay()` waits until the current cursor matches one of those idle shapes again, which means the WMS finished loading. This simple trick is what made the automation reliable.

**OCR.** Tesseract reads values that template matching can't, such as codes inside a field.

**Access control.** The tool only runs after my own server (reached over Tailscale) approves the machine, with a session token and periodic heartbeats. This kept the tool from being copied and used without my authorization. The server lives in a separate repository.

## Tech

C# / .NET 8, Windows Forms, EmguCV (OpenCV), Tesseract OCR, InputSimulatorEx, EPPlus (Excel), PdfiumViewer, Outlook interop, a TCP/HTTPS client for my authentication server, and Tailscale for private networking.

## Project layout

| Folder | What is inside |
| --- | --- |
| `methods/powerhouse` | The automated flows: receiving, pre-receiving, inventory, locations, waves |
| `navigation/powerhouse` | Map of WMS screens and the reference images used to find them |
| `controllers` | Mouse movement, clicks and cursor tracking |
| `ocr` | Tesseract wrapper |
| `office` | Outlook e-mail profiles and Excel handling |
| `logging` | Container reports and logs |
| `connection`, `utilities/auth` | Client side of the authentication server |
| `forms` | Windows Forms screens and user controls |

## Building

Requires Windows and the .NET 8 SDK.

```
dotnet build ZenithProject.sln
```

The server address is read from environment variables (defaults to `localhost`):

| Variable | Default |
| --- | --- |
| `ZENITH_SERVER_HOST` | `localhost` |
| `ZENITH_SERVER_PORT` | `5001` |
| `ZENITH_AUTH_PORT` | `59123` |

The project builds, but it only does something useful on a machine with access to that specific WMS. The reference images in `img/find` were captured on the original screens, so they won't match anything else.

## What was changed for the public copy

This copy is a single snapshot of the latest version, without the private repository's history.

- Real e-mail addresses (coworkers, report lists and an external partner) were replaced with `example.com` placeholders.
- The address of my private server was replaced with environment variables.
- Reference images that contained an IP address, a client code or a test credential were removed or blanked.
- The sound effects were clips from games and shows, so the files were replaced with silent placeholders that keep the same names.

## License

The code is under the Apache License 2.0 (see `LICENSE`). Some dependencies use other licenses: EmguCV is dual-licensed (GPL or commercial) and EPPlus 8 requires a license for commercial use.
