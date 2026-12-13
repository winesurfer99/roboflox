<p align="center">
  <img src="design/icons/RoboFlox-512.png" width="128" alt="RoboFlox logo">
</p>

<h1 align="center">Robo<span>Flox</span></h1>

<p align="center"><b>Make Roblox more fun to play!</b><br>
A black-and-pink launcher for Roblox on Windows.</p>

---

## What it does

RoboFlox sits between the Roblox website and the game. When you press **Play**, it keeps Roblox up to date, applies your customizations and starts the game.

- **Custom cursor** – pick any `.png`, `.cur` or `.ani` file. RoboFlox re-centres the click point so it lands exactly where Roblox expects it.
- **Classic touches** – retro cursors, retro character sounds, the classic avatar editor backdrop, your own game font.
- **Animated launch screen** – a pink aurora, the RoboFlox logo and Robo the mascot (with snow in December).
- **Graphics and in-game options** – rendering engine, lighting, FPS limit, menu options, set before you join.
- **Game detection** – knows which experience you're in, shows server info and lets you start other apps alongside Roblox.
- **Shortcuts** – desktop and Start menu icons, plus one-click shortcuts for your favourite games.
- **Italian and English** interface.

RoboFlox only changes files on your own PC. It never touches the game while it's running.

## Download

Get the latest `RoboFlox.exe` from the [Releases](https://github.com/winesurfer99/roboflox/releases/latest) page and run it.
Requirements: Windows 10 or later and the [.NET 6 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/6.0) (x64).

**The only official source is this repository.** Copies from anywhere else may have been tampered with.

## Uninstall

Settings → Apps → Installed apps → **RoboFlox** → Uninstall. Roblox links go back to the official launcher if it's installed.

## Build from source

```powershell
dotnet publish src/RoboFlox/RoboFlox.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
```

The SDK version is pinned in `src/global.json` (.NET SDK 6.0.428).

| folder | contents |
| --- | --- |
| `src/RoboFlox` | the application (WPF, .NET 6) |
| `src/wpfui` | bundled UI library (MIT) |
| `design` | logo, mascot and colour tokens (`build_tokens.py` generates the app theme) |
| `tools` | text resources (`apply_strings.py`) and the CI name check (`check_branding.py`) |
| `docs` | GitHub Pages: landing page, remote config (`v1/Data.json`) and game invite links (`join/`) |

## Remote config

`docs/v1/Data.json` is served at `https://winesurfer99.github.io/roboflox/v1/Data.json`. Edit it to show an alert in the app or to switch off the graphics settings page without shipping a new release.

## Licence

RoboFlox is released under the [MIT License](LICENSE). It includes software from other MIT-licensed projects; their notices are in [src/THIRD-PARTY-NOTICES.txt](src/THIRD-PARTY-NOTICES.txt).

RoboFlox is not affiliated with, endorsed by or sponsored by Roblox Corporation. "Roblox" is a trademark of Roblox Corporation.
