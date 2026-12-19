# TopNotch 0.0.1 — Desktop App Overview

**Product:** TopNotch
**Version:** 0.0.1
**Publisher:** KESAV-DEV
**Platform:** Windows 10 (1809+) / Windows 11, x64

---

## 1. What TopNotch is

TopNotch is a Windows desktop companion built around a dynamic-island-style "notch" that sits at the top center of the screen. It is not a single-purpose widget: it is a small desktop shell that combines media control, system status, notifications, quick controls, desktop widgets, a web panel, a launcher, capture tools, a clipboard manager, an optional taskbar, a gaming overlay, and a LAN phone companion called the **Deck**.

The design goal is to keep frequently used information and controls one hover or click away without covering the desktop. The notch stays compact as a pill, expands into a full panel on click, and can spawn separate widget windows that live directly on the desktop.

The interface, feature set, Deck server, mobile web app, installer, and branding are tailored for TopNotch 0.0.1.

---

## 2. Look and feel

- **Top-center notch** with configurable shape (Island style), size, corner roundness, edge margin, and top gap.
- **Surfaces and accents:** light/dark/"black" surface modes, accent palettes (including "blush"), and adjustable glass blur.
- **Motion:** multiple animation profiles and speeds, including a reduced-motion-friendly "saver" mode.
- **Visualizer:** pixel-style or alternative media visualizers driven by real audio.
- **Multi-monitor aware:** choose which monitor hosts the notch, or show it on all monitors.
- **Idle behaviour:** the collapsed pill can show time, weather, or a small idle pet.
- **Hover peek:** hovering the pill opens a compact "peek"; clicking opens the full panel.
- **Drag-out widgets:** widgets can be pulled out of the notch and dropped anywhere on the desktop as independent windows.
- **Z-order handling:** the overlay and widget windows are kept above normal windows without stealing focus.

---

## 3. Feature tour

### 3.1 Media

- Now-playing title, artist, artwork, progress, and playback state from Windows media sessions.
- Play/pause, next/previous, seek, and volume.
- Album-art background mode and shape-based progress bar.
- Optional synced lyrics.
- Media source filtering: follow all apps or only chosen players.
- Artwork served to the Deck phone app from the same live session.

### 3.2 System HUDs and indicators

- Volume, brightness, battery, Bluetooth, and lock-key (Caps/Num/Scroll) HUDs.
- Microphone mute HUD and a microphone mute hotkey.
- Battery estimate, download activity, and privacy indicator (camera/mic in use).
- Optional replacement of the Windows volume flyout.

### 3.3 Notifications

- Mirrors Windows toast notifications into the notch.
- Configurable display duration and "longer notices" mode.
- Notification history panel.
- Do Not Disturb-style control through the panel.

### 3.4 Widgets

Built-in widgets include:

- **Stats** — CPU, GPU, RAM, temperatures, network throughput.
- **Date** — clock and date, 12h/24h.
- **Progress** — progress for the active task/media.
- **Timer** — countdown timer.
- **Weather** — current conditions for a configured location.
- **Day clock**, **world clock**, **notes**, **countdown**, **calculator**, **currency**, **stocks**, **ping**, **todos**, **photos**, **focus timer**.

Widgets can appear inside the notch and/or as free-floating desktop widgets. Desktop widget positions are saved per widget.

### 3.5 Controls panel

A quick-control surface for system actions and device controls, including:

- Volume and output device selection.
- Microphone mute.
- Media transport.
- Screen capture and recording triggers.
- Access to the Deck and other panels.

### 3.6 TopNotch Deck (phone companion)

The Deck turns the PC into a private HTTPS server on the local network so a phone can act as a remote control and second screen.

- A QR code and a 6-digit pairing code are shown on the PC.
- The code is valid for **2 minutes** and must be **approved on the PC**.
- Pairing is rate-limited (10 attempts per minute per IP).
- Once approved, the phone receives a bearer token and can read live Deck state and send actions.
- The Deck panel also exposes **Turn off** and **Get the app**.
- Designed LAN-first; no cloud relay is required.

### 3.7 Web panel

- Embedded WebView2 browser surface inside the notch panel.
- Pinned sites and optional browser extensions.
- Useful for dashboards, docs, chats, or a quick second browser without leaving the desktop context.

### 3.8 Launcher

- Six configurable quick-launch slots.
- Opens apps, files, folders, or URLs directly from the notch.

### 3.9 Agents

- Tracks long-running AI/agent tasks and notifies when they finish.
- Custom agent definitions and per-agent completion notifications.

### 3.10 Capture, shelf, and clipboard

- Screenshot, screen recording, and color picker, with global hotkeys.
- **Shelf:** drag files onto the notch to stage them, and send captures to the shelf.
- **Clipboard history:** configurable size and retention, snippets, and optional phone sharing.
- Copy/paste-friendly workflow without opening a separate utility.

### 3.11 Taskbar and tray

- Optional custom taskbar built on ManagedShell.
- Pinned apps, running windows, tray icons, auto-hide, and side positioning.
- Can replace or complement the Windows taskbar.
- Hide taskbar or auto-hide it when the notch is on the side.

### 3.12 Hotkeys

Global hotkeys for:

- Toggle the notch panel
- Play/pause
- Timer
- Hide/show
- Microphone mute
- OBS record
- Output device switch
- Color picker
- Screenshot
- Screen recording
- Chat drawer

All hotkeys are rebindable.

### 3.13 Gaming overlay

- Optional in-game strip with FPS, CPU, GPU, RAM, network up/down, and clock.
- Toggleable bars and background.
- Can appear everywhere or only in fullscreen games.

### 3.14 OBS and streaming

- OBS WebSocket integration (default port 4455) for recording/streaming control.
- Start/stop recording from a hotkey or the notch.
- Twitch and YouTube chat drawer with configurable colours, opacity, text size, and bounds.
- Chat pop-out and chat overlay modes.

### 3.15 Productivity extras

- Weather with multiple looks.
- Calendar via ICS subscription URL.
- World clock (up to three cities).
- Notes, countdown, calculator.
- Currency watch list.
- Stock ticker watch list.
- Ping monitor.
- Todo list.
- Photo frame from a local folder.
- Focus/break timer.
- Reminders with sound options.
- Meeting countdown and call activity indicators.

### 3.16 Personalization and language

- Surface, accent, blur, shape, roundness, size, motion, animation speed, position, and open scale.
- Idle display mode and idle pet.
- Per-widget visibility and placement.
- **22 languages**, with automatic language detection and manual override.

### 3.17 Wallpapers

- **Notch wallpaper icon:** next to the settings gear, opens the wallpaper gallery (a horizontal strip of image cards plus an **Add folder** card). `Esc`, clicking outside the strip, or the keys `←`/`→` + `Enter` drive it. `Home`/`End`, `PageUp`/`PageDown`, the mouse wheel, and a slim horizontal scrollbar scroll the strip. Cards, focus labels, and status messages never show file or folder names.
- **Folder-based library:** adding a folder scans its top-level images (`.jpg`, `.jpeg`, `.jfif`, `.png`, `.bmp`, `.webp`) into `%LocalAppData%\TopNotch\Wallpaper\library\library.json`; the gallery shows only those images, with no built-in wallpapers.
- **Static wallpaper:** click an image; TopNotch crops it to the primary display aspect ratio, shrinks it to fit the desktop without upscaling, encodes a JPEG, and applies it directly as the Windows desktop wallpaper.
- **Theme-following UI:** the gallery and the Settings wallpaper card read the live surface/accent snapshot from the app host, so they match the selected TopNotch theme and update when it changes. The gallery strip uses the same liquid fill color and 217/255 alpha as the overlay (`XV.vIr`).
- **Settings:** a dark **Wallpaper** section with the **Static** mode pill, **Add folder…**, **Open gallery**, a live library count, and a JPEG quality slider (60–95%). Its colors follow the live theme; failure statuses that contain paths or file names are replaced with a generic message while successful apply copy keeps the resulting dimensions.
- **Low-latency UI:** the gallery runs on its own STA dispatcher thread, thumbnails decode asynchronously at 2× card size, and deterministic apply runs on a background task before posting the result back to the UI.
- **Liquid open/close:** the gallery requests the same liquid open/close animation as the notch settings window (`XV.o__dup102407` / `XV.o__dup102409`) targeting the strip's physical-pixel screen rectangle and scaled 20 px corner radius. The transparent gallery window is shown only from the open callback and hidden immediately when closing starts, so there is no WPF fade, scale, or slide popup.
- **Diagnostics:** wallpaper routing and failures append to `%LocalAppData%\TopNotch\Wallpaper\wallpaper.log`.

---

## 4. How it works

### 4.1 Application stack

- **.NET 10** Windows desktop app (WPF + Windows Forms interop), **C# 14**, **x64**.
- **SkiaSharp + HarfBuzz** for vector rendering and text shaping.
- **Vortice Direct3D 11/12** for GPU-accelerated effects and composition.
- **WebView2** for the web panel and embedded web content.
- **ManagedShell** for taskbar and tray integration.
- **NAudio (WASAPI)** for audio metering/visualization and device control.
- **QRCoder** for Deck pairing QR codes.
- **Velopack** for packaged updates.
- Single-file self-contained distribution (`TopNotch.exe`, ~96.7 MB).

### 4.2 Process and window model

- `TopNotch.exe` hosts the notch overlay and the desktop widget windows.
- The overlay is a borderless, topmost top-center window with custom hit-testing for hover/peek/expand.
- Widgets are separate windows so they can be dragged out and positioned independently.
- The Deck server runs in-process and is started/stopped with the app.
- Settings persist in `%APPDATA%\TopNotch\settings.json`; Deck state persists in `%APPDATA%\TopNotch\deck.json`.

### 4.3 Source layout

- `src/TopNotch` — main WPF application, overlay, widgets, integrations.
- `src/TopNotch.Core` — core services, Deck server/router, embedded Deck web assets, localization.
- `src/NotchApp` — small launcher stub.
- `src/libs` — vendored native/managed dependencies.
- `installer` — Inno Setup script and assets.
- `dist` — built portable, standalone, and installer artifacts.

---

## 5. TopNotch Deck in detail

### 5.1 Connection model

- The PC starts an HTTPS server on a random high port in the **49152–65000** range.
- The port is persisted in `deck.json` so the URL stays stable across restarts.
- The URL has the form `https://<LAN-IP>:<port>/#p=<6-digit-code>`.
- The certificate is generated locally (self-signed) and protected with Windows DPAPI.
- The phone must be on the same LAN; there is no cloud relay in 0.0.1.

### 5.2 Pairing flow

1. Open **Deck → Turn on** on the PC to start the Deck server.
2. Install the Deck app on the phone via **Deck → Get the app** (scan the GitHub QR code).
3. Choose **Add phone** on the PC and enter the Deck URL with the 6-digit code in the phone app.
4. The PC shows the request and the user approves it.
5. The phone receives a 32-byte bearer token (base64url).
6. The PC stores only the uppercase SHA-256 hash of the token.
7. Poll states during pairing: `waiting`, `approved`, `refused`, `expired`.

### 5.3 API surface

Authenticated endpoints (Bearer token required):

- `GET /api/deck` — combined deck state (status, media, actions, apps).
- `GET /api/status` — system/media status.
- `GET /api/art` — current artwork.
- `GET /api/apps/choices` — apps that can be added to the Deck.
- `GET /api/icon/<suffix>` and `GET /api/choice-icon/<suffix>` — icons.
- `POST /api/action` — invoke a deck action.
- `POST /api/volume`, `/api/seek`, `/api/type`, `/api/mouse` — remote control.
- `POST /api/apps/add`, `/api/apps/remove` — manage deck apps.

Unauthenticated:

- `POST /api/pair`
- `POST /api/pair/poll`

All responses use `{ success, data, error }`. JSON request bodies are capped at 4096 bytes.

### 5.4 What the phone can do

- See live CPU/GPU/RAM/temperature/volume/mute/mic state.
- See now-playing media, artwork, position, duration, and seek capability.
- Control playback, volume, mute, and mic mute.
- Send mouse movement/clicks and typed text.
- Add or remove apps from the Deck.
- Trigger deck actions and confirmed actions.
- Reconnect automatically and show an offline state when the PC is unreachable.

The mobile app deliberately shows **only real PC data**; it has no mock tracks, simulated telemetry, or local timer.

---

## 6. Privacy and security

- **LAN-only Deck:** no internet exposure by default; no cloud dependency.
- **Explicit pairing:** a short-lived code plus PC-side approval is required.
- **Token hashing:** only SHA-256 hashes of tokens are stored on the PC.
- **Rate limiting:** pairing attempts are throttled per IP.
- **Local certificate:** self-signed TLS with a DPAPI-protected key.
- **Capture privacy:** "Hide from captures" and a privacy indicator with an ignore list.
- **Clipboard controls:** history size and retention are user-configurable; phone sharing is opt-in.
- **No account:** no TopNotch account or telemetry service is required.

Note: because the certificate is self-signed, browsers and the Android WebView will show a certificate warning unless the certificate is trusted or the client explicitly allows it.

---

## 7. Install and requirements

### 7.1 Recommended install

Run `TopNotch-Setup-0.0.1.exe`:

- Per-user install, **no administrator rights**.
- Installs the app and creates shortcuts.
- Requires Windows 10 1809+ or Windows 11, x64.
- The installer is currently **unsigned**, so SmartScreen may show "Unknown publisher" — choose **More info → Run anyway**.

### 7.2 Portable options

- `TopNotch-Portable-win-x64.zip` — unpack and run.

### 7.3 Practical requirements

- 64-bit Windows with a DirectX 11/12-capable GPU.
- WebView2 Runtime for the web panel (present on most updated Windows installs).
- A local network (same subnet) for Deck phone pairing.
- Approximately 90 MB download; more after installation.

---

## 8. Distribution artifacts (0.0.1)

| Artifact | Size | SHA-256 |
|---|---|---|
| `TopNotch-Setup-0.0.1.exe` | 91,229,981 bytes | `6F451362DA88FECAF6D1F1FDDF4A99ACD69C7B52B3C666D17A5F83528BEBAD36` |
| `TopNotch-Portable-win-x64.zip` | 90,769,877 bytes | `994DCB6B5313E5841A2AFD22C7F6A747B81DA2DF135E8822C6F2D4F068CF233F` |

The setup EXE is the recommended download.

---

## 9. Current limitations (0.0.1)

- Windows x64 only; no ARM64 build.
- Installer and binaries are unsigned.
- Deck is LAN-only; cross-network/relay access is not implemented.
- Self-signed TLS requires certificate trust or client-side bypass.
- The Android companion APK (**TopNotch Mobile**) is maintained separately at `https://github.com/sskesavit-hub/TopNotch-Mobile` (`TopNotch_app-release.apk`).
- Early 0.0.1 release: feature set and UI may change.

---

## 10. Version and credits

- **About:** About
- **Product:** TopNotch 0.0.1
- **Publisher:** KESAV-DEV
- **Copyright:** © 2026 KESAV-DEV.
- **Assembly version:** 0.0.1.0

All third-party libraries and components remain the property of their respective owners.
