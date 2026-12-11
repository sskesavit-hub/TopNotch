# TopNotch 0.0.1 — release notes

Built from the renamed `TopNotch` source tree (`src\TopNotch.slnx`) on 11 December 2026.

## Assets

| Asset | Size (bytes) | SHA-256 |
| --- | --- | --- |
| `TopNotch-Setup-0.0.1.exe` | 91,202,565 | `7E27096F96929C90BD3C3DF5814CD3EA9C1ABC65D827FD60FCAE2B15DB904933` |
| `TopNotch-Portable-win-x64.zip` | 90,737,270 | `B4F0DAD73C2595D83C25063520276E1097E091D823EA338059C4445EA477FB83` |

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
- NotchPixel proprietary notice is preserved in `NOTICE.txt` and assembly metadata.
- Do not redistribute this build without permission from the NotchPixel rights holder.
