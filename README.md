# TopNotch
**Version 0.0.1** · Windows 10 (1809+) / Windows 11 · x64
![TopNotch Banner](docs/banner.png)

TopNotch is a notch-style desktop overlay for Windows: a top-center capsule that expands into a
control surface for media, system controls, widgets, notifications, the clipboard, and the
**TopNotch Deck** — a phone-as-trackpad/music/apps remote served from the PC.

## Promo Video

Watch or download the **TopNotch** promo video (`1080p` @ `60 fps`):

- [**topnotch-promo.mp4**](docs/media/topnotch-promo.mp4) (`33.5 MB`, with audio)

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

To build and attach both packages to a GitHub release from CI, run the **Build release packages**
workflow (`.github/workflows/release.yml`, manual `workflow_dispatch` with a release tag input,
default `v0.0.1`) from the Actions tab or with
`gh workflow run release.yml -f tag=v0.0.1`.

## 0.0.1 notes

- Deck main panel offers **Turn on** and **Get the app** only; no Tutorial UI.
- **Get the app** shows a custom GitHub download QR code (`Assets\qr-code.png`) and a Back button.
- Deck uses live PC data only (no mock/demo data).
- **Wallpapers:** open the wallpaper icon in the notch (next to the settings gear) to browse a gallery of images from folders you add, and click one to optimize and apply it as the static Windows desktop wallpaper. The gallery opens and closes with the same liquid animation as the notch settings window, follows the live surface and accent theme, scrolls with a slim scrollbar, mouse wheel, and keyboard, and never shows file names in its cards or status messages. The Settings window includes **Add folder…**, **Open gallery**, and a JPEG quality slider (60–95%).
- Desktop widgets can be dragged out and keep their z-order fix.
- **Android Deck APK:** available in [**TopNotch Mobile**](https://github.com/sskesavit-hub/TopNotch-Mobile) ([Download `TopNotch_app-release.apk`](https://github.com/sskesavit-hub/TopNotch-Mobile/releases/download/v1.0.0/TopNotch_app-release.apk)), alongside the PC-served Deck web app.
- See [docs/Release-0.0.1.md](docs/Release-0.0.1.md) for asset sizes and SHA-256 hashes.
