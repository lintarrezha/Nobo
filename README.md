<p align="center"><img src="docs/images/nobo-logo.png" width="128" alt="Nobo logo"></p>

# Nobo

**A floating island for your Windows desktop.**

Nobo is a small black pill that floats at the top of your screen and opens into a panel of everyday tools: now playing, per-app volume, timers, tasks, a temporary file shelf, screenshots and screen recording. It stays out of the way until you need it.

> Status: early release (v0.1.0). Mainly developed and tested on Windows 11.

<!-- Screenshots go here: docs/images/ (the island is excluded from normal screenshots, see "Taking screenshots of Nobo" below) -->

## Features

- **Floating island.** Opens when you hover over it, collapses when you move away. Choose the *Dynamic* (floating) or *Notch* (flush with the screen edge) shape, scale it from 80% to 115%, pick which monitor it lives on, and let it hide when a fullscreen app is running. Smart collapse tucks it away when it would cover something in the window behind it.
- **Control.** Quick cards for Wi-Fi, Bluetooth, brightness, volume, the Windows theme, Night light, Battery saver and a screen color picker.
- **Music.** Controls for whatever is playing in Windows (Spotify, browsers, media players), a progress bar you can click to seek where the player allows it, and an audio visualizer. Two styles: Classic and Glass.
- **Lyrics (opt-in).** Time-synced lyrics from [LRCLIB](https://lrclib.net). Off by default, see Privacy.
- **Mixer.** Per-app volume sliders and a master volume slider.
- **Timer.** Timer, Pomodoro and Stopwatch.
- **Tasks.** A simple to-do list stored on your PC.
- **Shelf.** Drop files on the island to keep them handy, then drag them out into another app. Nobo only copies files, it never moves them. An optional clipboard history (last 20 texts, memory only) lives here too.
- **Capture.** Screenshots (full screen, area, window) and screen recording to MP4 with system sound and optional microphone. No FFmpeg needed.
- **Device alerts.** Short pills for volume and brightness changes, charging, Bluetooth devices connecting and Caps Lock. Each one has its own switch.
- **Meeting mode (opt-in).** Notices when another app is using your microphone, can pause your music, and offers a mic mute button.

## Requirements

- Windows 10 (version 2004, build 19041) or Windows 11, 64-bit.
- No administrator rights are needed to install or run Nobo.

## Install

1. Download `NoboSetup.exe` from the [latest release](https://github.com/lintarrezha/Nobo/releases/latest).
2. Run it. Windows SmartScreen may say *"Windows protected your PC"* because the installer is not code-signed yet. Choose **More info**, then **Run anyway**.
3. Optionally tick *Start Nobo when I sign in to Windows*. You can also change this later in **Settings > General**.

You can check the file against the SHA-256 value shown in the release notes:

```powershell
Get-FileHash .\NoboSetup.exe -Algorithm SHA256
```

To uninstall, use **Settings > Apps** in Windows. The uninstaller asks whether to delete your Nobo settings and data, and keeps them by default.

## Keyboard shortcuts

| Shortcut | Action |
|---|---|
| `Ctrl + Alt + S` | Screenshot of an area |
| `Ctrl + Alt + R` | Start or stop screen recording |

These work while the Capture tab is switched on in **Settings > Island > Tabs**. Screenshots go to `Pictures\Nobo` by default (you can choose another folder) and recordings to `Videos\Captures`.

## Privacy

Nobo keeps everything on your PC and does not collect personal information.

- The internet is used only when you turn on lyrics (the title, artist, album and length of the song are sent to lrclib.net) or when you press **Check for updates** (one plain request to GitHub).
- Nobo never records what you type in other apps, never reads your notifications, and never records audio except in a screen recording you start yourself.
- Settings, tasks and the shelf list are stored in `%APPDATA%\Nobo`. Logs are kept there for 7 days and never contain clipboard text, lyrics or device names.

Details of what each feature reads are in [PRIVACY.md](PRIVACY.md).

## Taking screenshots of Nobo

By default the island is hidden from screenshots, screen recordings and screen sharing in apps that support that. To photograph the island itself, switch off **Settings > Capture > Hide island from screenshots and recordings**. Smart collapse keeps working while it is off.

## Build from source

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) on Windows.

```powershell
git clone https://github.com/lintarrezha/Nobo.git
cd Nobo
dotnet build src\iLand\iLand.csproj -c Debug
dotnet run --project src\iLand\iLand.csproj -c Debug
```

The code is WPF with MVVM. The project folder, namespaces and solution file still carry the earlier working name *iLand*. The program itself is `Nobo.exe`.

To build the installer you also need [Inno Setup](https://jrsoftware.org/isdl.php) 6.3 or newer:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\installer\build-installer.ps1
```

The result is `artifacts\installer\NoboSetup.exe`.

## Reporting problems

Open an issue at <https://github.com/lintarrezha/Nobo/issues>, or use **Settings > General > Report a bug**, which fills in the Nobo and Windows versions for you. Please do not paste private content from your logs.

## License and credits

Nobo is released under the [MIT License](LICENSE).

It uses open-source packages, listed with their licenses in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt): CommunityToolkit.Mvvm, H.NotifyIcon, NAudio, Serilog and Microsoft.Extensions. Lyrics come from the community service [LRCLIB](https://lrclib.net).

Nobo is inspired by the idea of a "dynamic island" but is an independent project. It is not affiliated with or endorsed by Apple. *Dynamic Island* is a trademark of Apple Inc.
