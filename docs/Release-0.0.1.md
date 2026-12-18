# TopNotch 0.0.1 — release notes

Built from the renamed `TopNotch` source tree (`src\TopNotch.slnx`) on 18 December 2026, including static and live wallpaper support.

## Assets

| Asset | Size (bytes) | SHA-256 |
| --- | --- | --- |
| `TopNotch-Setup-0.0.1.exe` | 91,229,981 | `6F451362DA88FECAF6D1F1FDDF4A99ACD69C7B52B3C666D17A5F83528BEBAD36` |
| `TopNotch-Portable-win-x64.zip` | 90,769,877 | `994DCB6B5313E5841A2AFD22C7F6A747B81DA2DF135E8822C6F2D4F068CF233F` |

## Wallpaper features

- **Notch wallpaper icon:** opens the TopNotch wallpaper picker from the notch, next to the settings gear.
- **Static wallpapers:** optimizes the chosen image to the primary monitor resolution as a high-quality JPEG and applies it as the Windows desktop wallpaper.
- **Live wallpapers:** plays GIF animations or muted video (MP4, WMV, AVI, MOV, M4V, MPG) behind desktop icons in a wallpaper overlay.
- **Optimization and controls:** GIF frame/rate and memory limits, a watchdog that re-attaches the overlay if Explorer recreates the desktop host, optional pause when a fullscreen app covers the desktop, pause on battery and session lock, plus restore-previous-wallpaper on exit and stop.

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
