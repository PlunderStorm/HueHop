<p align="center"><img src="docs/icon.png" width="64" alt=""></p>

# HueHop

*[Leggi in italiano](README.it.md)* · **[Website and setup guide](https://plunderstorm.github.io/HueHop/)** · **[Download](https://github.com/PlunderStorm/HueHop/releases/latest)**

Switches your monitor's **real picture mode** depending on the program in the foreground: sRGB on the desktop, Gamer 1 in one game, FPS in another. Alt-tab out and the desktop mode comes back.

It's a small Windows tray app. It changes the mode inside the monitor over DDC/CI instead of applying a color filter on the graphics card, and it doesn't need the manufacturer's software.

## Why HueHop exists

Most gaming monitors have great picture modes, but the software that is supposed to switch them for you often doesn't do the job:

- the manufacturer's app is heavy, slow to start or needs an account,
- the "per-app" profile feature is missing, buried, or only works with a short list of games,
- profiles silently stop switching after an update, a driver change or a reboot,
- or there is simply no app for your model, and you end up reaching for the joystick under the screen every time you start a game.

HueHop is for people who gave up on that. It does one thing: when a program you listed comes to the foreground, it tells the monitor to switch to the mode you saved for it, and when you leave, it puts your desktop mode back. No account, no network, no overlay, no driver: just a ~150 KB exe next to the clock.

You don't need to know any DDC/CI codes either. You pick a mode with the monitor's own buttons and HueHop **captures** it, so it works with whatever modes your monitor has.

## Quick guide

A step-by-step version with pictures is on the [website](https://plunderstorm.github.io/HueHop/#setup).

The key idea: **Capture saves the mode the monitor is using right now.** To save several modes, you change mode on the monitor between one capture and the next.

1. Download `HueHop.exe` from [Releases](https://github.com/PlunderStorm/HueHop/releases/latest), run it and pick your monitor. There is nothing to install. If Windows shows a warning, see [below](#windows-says-windows-protected-your-pc).
2. With the monitor's own buttons (the joystick on LG), choose the mode you want on the desktop, for example **sRGB**. Press **Capture** and give it a name.
3. Now **switch mode on the monitor**, for example to **FPS**, and press **Capture** again. Repeat for every mode you want to use (Gamer 1, Gamer 2...).
4. Open a game, Alt+Tab back to HueHop, press **Add running...** and choose that game's profile. Or use **Browse .exe...** without opening the game.
5. Tick **Start with Windows** if you want it always on.

From then on it's automatic. **Test** shows a profile for a few seconds. **More > Quick guide** shows these steps inside the app.

Want to pick the desktop mode by hand? Set **On the desktop use** to **Don't change**: HueHop only acts in the listed programs, then gives back the mode it found.

**Notices:** when the monitor switches profile, a short notice appears next to the clock. Turn it off per profile with the switch in the **Notice** column. Windows hides notices while a full-screen game is running (Focus assist / Do not disturb), so you'll mostly see them when you alt-tab.

**Ctrl+Alt+H** pauses or resumes HueHop from any program, without opening it.

Closing the window keeps HueHop running next to the clock. Right-click the icon to pause or exit; if a game mode is active, both restore the desktop mode.

## Windows says "Windows protected your PC"

That's SmartScreen: it warns about any downloaded program that isn't signed with a paid certificate and isn't widely downloaded yet. HueHop is open source and you can build it yourself (see [Build](#build)). To stop the warning:

- **Unblock the file (recommended):** right-click `HueHop.exe` (or the `.zip`, before extracting) → **Properties** → tick **Unblock** at the bottom of the **General** tab → **OK**. Windows won't ask again for that file.
- **Or** on the blue box click **More info** → **Run anyway**. Only needed the first time.
- **Or** in PowerShell: `Unblock-File "C:\path\to\HueHop.exe"`

If the browser or antivirus calls the download "uncommon", choose **Keep**.

## Backup and reinstall

HueHop keeps an **automatic copy** of your profiles in `Documents\HueHop\HueHop backup.json`, updated at every change. If Documents is synced (OneDrive) or you copy that folder before reinstalling, you're covered without doing anything.

**More > Export profiles...** saves profiles, programs and settings to a `.json` file (in Documents by default). After reinstalling Windows, or on another PC, use **More > Import profiles...** to bring everything back. Keep the file somewhere safe, like a USB stick or the cloud.

## Language

HueHop is in Italian and English. By default it follows Windows; change it from **More > Lingua / Language**. The app restarts to apply it.

## Requirements

- Windows 10 or 11 (.NET Framework 4.8, normally already there)
- A monitor with DDC/CI enabled that exposes its picture mode

| Code | Meaning |
|---|---|
| `15` | Picture mode on LG monitors (default) |
| `DC` | Standard "display application" mode |
| `14` | Color preset |

If capturing two modes gives the same value, try another code.

Known values: LG UltraGear OLED 27" 540 Hz: code `15`, sRGB = 15, FPS = 30, Gamer 1 = 45. Reports for other monitors are welcome: [open an issue](https://github.com/PlunderStorm/HueHop/issues) with your model, the code and the values you captured.

## Good to know

- Monitors often use a separate set of modes in HDR, so profiles captured in SDR may not apply there.
- HueHop only writes the three codes above. It never touches input, power or factory-reset commands.
- It reads the name of the foreground program and nothing else: no injection, no access to game files or memory, no network.
- Settings are in `%APPDATA%\HueHop\config.json`. "Start with Windows" is a per-user entry, also visible in Task Manager > Startup apps.

## Build

Double-click `build.bat`, which uses the compiler included in Windows, or run `dotnet build -c Release`. Tests: `dotnet run --project tests/Tests.csproj`.

## License

Copyright (C) 2026 Matteo Grimoldi

HueHop is free software: you can redistribute it and/or modify it under the terms of the [GNU General Public License](LICENSE), version 3 or (at your option) any later version. It comes with no warranty. If you distribute a modified version, it must stay under the GPL with its source code available.
