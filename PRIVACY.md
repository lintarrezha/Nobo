# Nobo privacy notice

*Applies to Nobo 0.1.0. Last updated: 25 December 2026.*

Nobo keeps everything on your PC. It has no accounts, no analytics, no ads and no tracking, and it does not collect personal information.

## The short version

- The internet is used in only two cases: when you turn on **lyrics**, and when you press **Check for updates**.
- Nobo never records what you type in other apps, never reads your notifications, and never records sound from your microphone or speakers except in a screen recording that you start yourself.
- The microphone is off unless you turn it on, and then it is opened only while a recording runs.
- Anything sensitive that Nobo looks at (clipboard text, Bluetooth device names, names of apps using the microphone, your Wi-Fi network name) is kept in memory or shown on screen only. It is not saved to disk and not written to the log.

## What leaves your PC

| When | What is sent | To whom |
|---|---|---|
| Lyrics are turned on (off by default) | The title, artist, album and length of the song that is playing | [LRCLIB](https://lrclib.net) (lrclib.net), a community lyrics service |
| You press **Check for updates** | One plain request asking for the latest release | GitHub (api.github.com) |

Both services can see your IP address, like any website you visit. Nothing else is sent. Check for updates never runs by itself. Lyrics requests happen only while lyrics are on. If you turn lyrics off, no lyrics requests are made.

LRCLIB and GitHub have their own privacy practices, which are not controlled by Nobo.

## What Nobo stores on your PC

Nobo stores its own files in `%APPDATA%\Nobo\`:

| File or folder | What it holds |
|---|---|
| `settings.json` | Your choices in Settings, such as island shape and scale, selected monitor, screenshot folder, the list of apps you told meeting mode to ignore, and, if you use the Battery saver card, your original Battery saver threshold so it can be put back |
| `todos.json` | Your tasks |
| `shelf.json` | The paths and names of files on your Shelf. Nobo does not copy or keep the files themselves |
| `timer-stats.json` | A date and the number of focus sessions you finished that day |
| `lyrics\` | Lyrics found for songs you played, so they do not have to be fetched again. Limited to 300 files and 20 MB, oldest removed first |
| `logs\` | Technical logs (starts, errors), kept for 7 days |

Screenshots are saved in the folder you chose (by default `Pictures\Nobo`) and screen recordings in `Videos\Captures`. They are never uploaded.

The log never contains clipboard text, the text of lyrics, Bluetooth device names, or the names of apps using your microphone. If you share a log in a bug report, please look through it first anyway.

If you choose **Start with Windows**, Nobo adds one value named `Nobo` under `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, which only affects your own Windows account. The installer and the Settings switch use the same value, and the uninstaller removes it.

## What each feature looks at

Features marked *off by default* do nothing until you turn them on.

| Feature | What it reads | Saved or sent? |
|---|---|---|
| Smart collapse | A small picture of the screen area behind the island, to see whether the island would cover tabs or text | Analysed in memory only. Never saved or sent |
| Music tab | What Windows reports as playing (title, artist, cover, position), and a single loudness number of the playing app to animate the visualizer. It does not read the sound itself | Not saved. Song details are sent to LRCLIB only if lyrics are on |
| Mixer | The apps that are playing sound: their names and icons, and their volume | Not saved or sent |
| Shelf | The files you drop on it (name, path, thumbnail) | Paths are saved in `shelf.json`. Files are only copied when you drag them out, never moved |
| Clipboard history (*off by default*) | Your last 20 copied texts, up to 4,000 characters each. Copies that password managers mark as private are skipped | Memory only. Cleared when you turn it off or close Nobo. Never saved, logged or sent |
| Control tab | Only while the tab is open: whether Wi-Fi and Bluetooth are on, the name of your Wi-Fi network (shown on the card), brightness, volume, the Windows theme and the Battery saver status | Not saved or sent. It changes a setting only when you press a card or move a slider |
| Night light and Battery saver | Windows has no official switch for these, so Nobo edits the values Windows itself uses: a Night light registry value and the automatic Battery saver threshold | The original Battery saver threshold is kept in `settings.json` and restored when you turn it off |
| Color picker | A still picture of the screen | Memory only. Not saved |
| Device alerts (each has its own switch) | System volume and mute state, brightness of a laptop's built-in screen, battery and charger state, and which paired Bluetooth devices are connected. Nobo does not scan for nearby devices or read their battery level | A device name is shown briefly. Never saved or logged |
| Caps Lock badge (*off by default*) | Whether Caps Lock is on, about ten times per second. It reads no other key | Never recorded |
| Meeting mode (*off by default*) | Which other apps have the microphone open, and their process names. It never listens to audio. During a meeting it can pause your music, and the optional mic button mutes or unmutes your default microphone for the whole system | Not saved or logged. Only the "apps that are not meetings" list you type yourself is saved |
| Screenshots | The screen when you ask for a capture | Saved only in your folder |
| Screen recording | The screen, plus system sound, plus the microphone only if you turn it on | Saved only in `Videos\Captures`. Never uploaded |

Windows draws a yellow frame around a screen being recorded. This is a Windows privacy indicator and Nobo cannot turn it off.

## Hiding the island from captures

By default the island is excluded from screenshots, recordings and screen sharing in apps that support that. You can turn this off in **Settings > Capture**.

## Your control

- **Turn features off:** every feature above that reads anything has its own switch in Settings. You can also hide the tabs you do not use in **Settings > Island > Tabs**.
- **Delete your data:** close Nobo and delete `%APPDATA%\Nobo\`. The uninstaller also offers to do this, and keeps your data unless you say yes.
- **No account to close:** there is no Nobo account and no server holding your data.

## Open source

Nobo is open source under the [MIT License](LICENSE), so you can read exactly what it does in this repository. Libraries it uses are listed in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

## Changes and questions

If this notice changes, the new version appears in this file with an updated date. Questions or corrections: open an issue at <https://github.com/lintarrezha/Nobo/issues>.
