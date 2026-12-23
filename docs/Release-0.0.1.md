# TopNotch 0.0.1 — release notes

Built from the `master` branch of the `TopNotch` source tree (`src\TopNotch.slnx`) on 23 December 2026 with folder-based static wallpaper support, using the `Build release packages` GitHub Actions workflow (`.github/workflows/release.yml`).

## Assets

| Asset | Size (bytes) | SHA-256 |
| --- | --- | --- |
| `TopNotch-Setup-0.0.1.exe` | 91,327,666 | `7a19166eb764499bb7de080a12f15046c0270889ca9c45515fc61629b926f1f4` |
| `TopNotch-Portable-win-x64.zip` | 91,140,545 | `560d6763df894948ce2ac722ba4009daf53bd4486dcc166d2a619e9bff75e3fc` |

## Wallpaper features

- **Notch wallpaper icon:** opens the TopNotch wallpaper gallery from the notch, next to the settings gear.
- **Folder-based gallery:** add a folder of images and the gallery shows only those images (`.jpg`, `.jpeg`, `.jfif`, `.png`, `.bmp`, `.webp`). Built-in wallpapers and live wallpapers are gone.
- **Animated popup:** the gallery fades in while its strip scales up (0.92 → 1 with a light back-ease) and slides into place, with the status pill and cards fading in on a short stagger. Closing fades and scales the strip out. If Windows animation effects are disabled, only a short fade is used.
- **One-click static apply:** clicking an image optimizes it for the primary desktop as a high-quality JPEG and applies it as the Windows desktop wallpaper.
- **Settings:** a dark **Wallpaper** section with the **Static** mode pill, **Add folder…**, **Open gallery**, and a JPEG quality slider (60–95%).

Rebuild with:

```powershell
powershell -ExecutionPolicy Bypass -File installer\build-installer.ps1
```

## Install

Recommended: run `TopNotch-Setup-0.0.1.exe`. It installs per-user to
`%LOCALAPPDATA%\Programs\TopNotch`, adds Start-menu/uninstall entries, and offers optional desktop
and startup shortcuts. The setup is unsigned, so SmartScreen may show “Unknown publisher.”

Portable: extract `TopNotch-Portable-win-x64.zip` anywhere and run `TopNotch.exe`. Keep the
`Assets` folder next to the executable (the Deck QR image and fonts load from it).

Silent install (testing):

```powershell
.\TopNotch-Setup-0.0.1.exe /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /SP-
```

## Requirements

- Windows 10 1809+ or Windows 11, x64
- .NET runtime is bundled (self-contained single-file build)
- WebView2 runtime for the web panel (preinstalled on current Windows)

## Notes

- Installer is unsigned; code signing needs a certificate.
