# TopNotch

**Version 0.0.1** · Windows 10 (1809+) / Windows 11 · x64
Publisher: KESAV-DEV

This repository and its `v0.0.1` release are rolled back to the **first TopNotch build**
(9 December 2026, source base `b618cf6`). It is the original wallpaper-free version: there is no
wallpaper gallery, live wallpaper, or wallpaper picker in this build.

The setup wizard has been rebuilt from the same application source with an updated uninstaller:
uninstalling TopNotch now removes all of its leftover data (`%APPDATA%\TopNotch`,
`%LOCALAPPDATA%\TopNotch`, shortcuts, startup entry, and installation folder). The portable ZIP
and standalone EXE remain the unchanged original 9 December 2026 files.

## Download

| Asset | Size (bytes) | SHA-256 |
| --- | --- | --- |
| `TopNotch-Setup-0.0.1.exe` (recommended) | 91,114,495 | `AC57AE86A4544528BB8197FB3C714CB32E4F7A934DF1236154B64C269E0CE680` |
| `TopNotch-Portable-win-x64.zip` | 90,647,758 | `8DEF591CDDBB1DA46B04560EF7D7B7DD820783EDABEBCAADF1F88574B14A2476` |
| `TopNotch-Standalone-win-x64.exe` | 96,657,900 | `5E7B353FA07CAF3F39956B06AC3552AC0CD92F95D10BBAD50E02C66609BBB2CC` |

- **Setup wizard:** installs per-user to `%LocalAppData%\Programs\TopNotch` (no administrator
  rights needed), adds a Start Menu shortcut, and includes an uninstaller that removes the app,
  its shortcuts and startup entry, and all TopNotch data in `%APPDATA%\TopNotch` and
  `%LOCALAPPDATA%\TopNotch`. Desktop and "start when I sign in" shortcuts are optional.
- **Portable:** extract the ZIP and run `TopNotch.exe`. Keep the `Assets` folder next to the EXE.
- **Standalone:** single-file executable; run it from any folder. For full font/tile fidelity use
  the setup wizard or portable ZIP.

Requirements: Windows 10 1809+ (x64). Microsoft Edge WebView2 runtime is required for web widgets;
it is included with Windows 11 and current Windows 10.

## Source layout

| Path | Contents |
| --- | --- |
| `src/NotchPixel` | Main WPF application source from the original 0.0.1 tree |
| `src/NotchPixel.Core` | Core library source |
| `src/NotchApp` | Launcher stub |
| `src/libs` | Vendored managed/native dependencies |
| `installer` | Inno Setup script and build script |

## Build

Requirements: Windows x64, .NET SDK 10.0.4xx, and Inno Setup 6 or 7.

```powershell
powershell -ExecutionPolicy Bypass -File installer\build-installer.ps1
```

The script publishes `src\NotchPixel\NotchPixel.csproj` and produces
`dist\installer\TopNotch-Setup-0.0.1.exe` and `dist\TopNotch-Portable-win-x64.zip`.

See [docs/Release-0.0.1.md](docs/Release-0.0.1.md) for the release details and hashes.
