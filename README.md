# TopNotch

**Version 0.0.1** · Windows 10 (1809+) / Windows 11 · x64

TopNotch is a notch-style desktop overlay for Windows: a top-center capsule that expands into a
control surface for media, system controls, widgets, notifications, the clipboard, and the
**TopNotch Deck** — a phone-as-trackpad/music/apps remote served from the PC.

> **Licence and attribution**
> TopNotch is an independent customization and extension of **NotchPixel** by KORE INDUSTRIES.
> NotchPixel is proprietary, closed-source software; its licence does not allow decompiling,
> cracking, or copying/redistributing it, changed or unchanged. Keep this repository private and
> do not publish source or builds without written permission from the NotchPixel rights holder.
> See [NOTICE.txt](NOTICE.txt) for the full notice, and `AssemblyMetadata("Notice")` in the
> assemblies for the embedded attribution.

## What's here

| Path | Contents |
| --- | --- |
| `src/TopNotch` | Main WPF app: overlay, Deck UI, widgets, integrations |
| `src/TopNotch.Core` | Platform-free core: springs, media timeline, Deck server, embedded Deck web assets, localization |
| `src/NotchApp` | Small launcher stub |
| `src/libs` | Vendored managed/native dependencies, including the prebuilt `TopNotch.Core.dll` |
| `installer` | Inno Setup script, wizard art, and build script |
| `docs` | Desktop overview, promo brief, release notes |
| `dist` | Build output (git-ignored; release assets are attached to a GitHub release) |

The physical source layout uses `TopNotch` names throughout. Embedded manifest resource logical
names still begin with `NotchPixel.…` because the obfuscated resource loaders resolve those
strings; do not rename them without patching the loaders.

## Build

Requirements: Windows x64, [.NET SDK 10.0.4xx](https://dotnet.microsoft.com/download), and
optional Inno Setup 6/7 for the installer.

```powershell
# Full solution (Core + app + launcher)
dotnet build src\TopNotch.slnx -c Release

# Core-only change? The app links the vendored DLL, so refresh it first.
dotnet build src\TopNotch.Core\TopNotch.Core.csproj -c Release
Copy-Item src\TopNotch.Core\bin\Release\net10.0\TopNotch.Core.dll src\libs\TopNotch.Core.dll -Force
dotnet build src\TopNotch.slnx -c Release
```

Run the app from `src\TopNotch\bin\Release\net10.0-windows10.0.19041.0\win-x64\TopNotch.exe`.

## Package

```powershell
powershell -ExecutionPolicy Bypass -File installer\build-installer.ps1
```

This publishes a self-contained single-file build from `src\TopNotch\TopNotch.csproj` and produces:

- `dist\installer\TopNotch-Setup-0.0.1.exe` — per-user Inno Setup installer
- `dist\TopNotch-Portable-win-x64.zip` — portable `TopNotch.exe` + `Assets`

The installer is per-user (`PrivilegesRequired=lowest`), installs to
`%LOCALAPPDATA%\Programs\TopNotch`, and is currently **unsigned** (SmartScreen may warn).

## 0.0.1 notes

- Deck main panel offers **Turn on** and **Get the app** only; no Tutorial UI.
- **Get the app** shows a custom GitHub download QR code (`Assets\qr-code.png`) and a Back button.
- Deck uses live PC data only (no mock/demo data).
- Desktop widgets can be dragged out and keep their z-order fix.
- Android Deck APK is not built in this repository; the PC serves the Deck web app.
- See [docs/Release-0.0.1.md](docs/Release-0.0.1.md) for asset sizes and SHA-256 hashes.
