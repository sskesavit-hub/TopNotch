# TopNotch 0.0.1 — release notes

This is the **first TopNotch 0.0.1 build**, compiled 9 December 2026 from the initial source tree
(`b618cf6`, `src\NotchPixel\NotchPixel.csproj`). It is the original version with **no wallpaper
features**: no wallpaper gallery, no live wallpapers, and no wallpaper picker.

## Assets

| Asset | Size (bytes) | SHA-256 |
| --- | --- | --- |
| `TopNotch-Setup-0.0.1.exe` | 90,589,538 | `977CFB0CF69D12EB78F814866213AA3ED9BF3A60B1F3A3143390D6E37A544931` |
| `TopNotch-Portable-win-x64.zip` | 90,647,758 | `8DEF591CDDBB1DA46B04560EF7D7B7DD820783EDABEBCAADF1F88574B14A2476` |
| `TopNotch-Standalone-win-x64.exe` | 96,657,900 | `5E7B353FA07CAF3F39956B06AC3552AC0CD92F95D10BBAD50E02C66609BBB2CC` |

These are the original 9 December 2026 build files and hashes preserved from the first release
bundle.

## Install

Recommended: run `TopNotch-Setup-0.0.1.exe`. It installs per-user to
`%LOCALAPPDATA%\Programs\TopNotch`, adds Start-menu/uninstall entries, and offers optional desktop
and startup shortcuts. The setup is unsigned, so SmartScreen may show “Unknown publisher.”

Portable: extract `TopNotch-Portable-win-x64.zip` anywhere and run `TopNotch.exe`. Keep the
`Assets` folder next to the executable.

Silent install (testing):

```powershell
.\TopNotch-Setup-0.0.1.exe /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /SP-
```

## Requirements

- Windows 10 1809 or later (x64)
- .NET runtime is bundled (self-contained single-file build)
- WebView2 runtime for web widgets (preinstalled on current Windows)

## Notes

- Original first-run 0.0.1 application code; wallpaper features were introduced later and are not
  part of this release.
- Installer is unsigned; code signing needs a certificate.
