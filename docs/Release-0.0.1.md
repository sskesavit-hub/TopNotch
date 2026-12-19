# TopNotch 0.0.1 — release notes

Built from the `master` branch of the `TopNotch` source tree (`src\TopNotch.slnx`) on 19 December 2026 with folder-based static wallpaper support, using the `Build release packages` GitHub Actions workflow (`.github/workflows/release.yml`).

## Assets

| Asset | Size (bytes) | SHA-256 |
| --- | --- | --- |
| `TopNotch-Setup-0.0.1.exe` | 91,327,666 | `d1522750764615ce761689eadbb4b6730d4c6f9693a06a71f3978feb36300811` |
| `TopNotch-Portable-win-x64.zip` | 91,140,545 | `b40852e9a50aacab36ec3954b301f779e8e96447428707b7ae89876aff6a53ed` |

## Wallpaper features

- **Notch wallpaper icon:** opens the TopNotch wallpaper gallery from the notch, next to the settings gear.
- **Folder-based gallery:** add a folder of images and the gallery shows only those images (`.jpg`, `.jpeg`, `.jfif`, `.png`, `.bmp`, `.webp`). Built-in wallpapers and live wallpapers are gone.
- **Liquid open/close:** the gallery opens and closes with the same liquid animation as the notch settings window, targeting the gallery strip's screen rectangle and corner radius. The transparent gallery window appears only once the liquid open completes and hides the moment the close starts.
- **Live theme:** the gallery and the Settings wallpaper card follow the currently selected TopNotch surface and accent theme (including glass vs. opaque fill alpha and higher-contrast text), updating live when the theme changes.
- **Scrolling and keyboard:** the gallery strip shows a slim horizontal scrollbar and scrolls with the mouse wheel, `Home`/`End`, `PageUp`/`PageDown`, and `←`/`→` focus movement. `Enter`/`Space` apply the focused card, and `Esc` or clicking outside closes the gallery.
- **One-click static apply:** clicking an image optimizes it for the primary desktop as a high-quality JPEG and applies it as the Windows desktop wallpaper.
- **No file names:** gallery cards, focus pills, flash messages, and Settings status copy never show image file names or folder paths. Failed applies show a generic message; successful applies keep the resulting image dimensions.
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
