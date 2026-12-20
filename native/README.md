# GamePad Studio — native Windows app (C# / WPF / .NET 8)

Real Xbox 360 XInput emulation for your XP MX312S via the ViGEmBus kernel driver.
No simulation, no fake states: if a driver is missing, the app says so and refuses to start.

## What you need to download (one-time, on your Windows PC)

| # | What | Where | Why |
|---|------|-------|-----|
| 1 | **.NET 8 SDK** (x64) | https://dotnet.microsoft.com/download/dotnet/8.0 | Compiles the app. Install the "SDK x64" Windows installer. |
| 2 | **ViGEmBus driver 1.22.0** | https://github.com/nefarius/ViGEmBus/releases/download/ViGEmBus-v1.22.0/ViGEmBus_Setup.exe | Kernel driver that creates the virtual Xbox 360 controller. **Retired project** (see note below). |
| 3 | **HidHide driver** (optional) | https://github.com/nefarius/HidHide/releases/latest/download/HidHideSetup.exe | Hides your physical pad from games so only the virtual one shows (prevents double input). |
| 4 | **Inno Setup 6** (optional) | https://jrsoftware.org/isdl.php | Only needed to build `GamePadStudio-Setup.exe`. |
| 5 | **Visual Studio 2022** (optional) | https://visualstudio.microsoft.com/ | Only if you prefer an IDE over the command line. Tick ".NET desktop development". |

Both drivers are from Nefarius (the same vendor behind HidHide and BthHFSpp), are
digitally signed, and are the industry standard used by DS4Windows, XOutput, and
x360ce. **Important status note:** ViGEmBus was **retired on 2 November 2023**
(trademark conflict); the final release is 1.22.0, the GitHub repo is archived, and
no further updates or security fixes will come. It still works correctly on
Windows 10/11 x64 and remains the only freely licensed virtual-gamepad driver for
Windows — Nefarius's successor (VirtualPad) is commercial/partner-only, not a free
download. Treat ViGEmBus 1.22.0 as a stable, frozen dependency: do not expect
updates, and consider removing old versions ≤ 1.21.442 with Nefarius Legacinator
(their old auto-updater contacted a domain Nefarius no longer controls).

## Build (one command)

```powershell
powershell -ExecutionPolicy Bypass -File build-installer.ps1
```

Outputs:
- `dist\publish\GamePadStudio.exe` — run directly, no install needed.
- `dist\installer\GamePadStudio-Setup.exe` — full installer + uninstaller (needs Inno Setup 6).

## Run

1. Install .NET 8 (only needed for `dotnet` builds; the published EXE is self-contained).
2. Install ViGEmBus (the app will also offer this on first run).
3. Plug in the XP MX312S (VID 0079 / PID 0006) by USB.
4. Launch `GamePadStudio.exe` → pick **Xbox 360** → **Start Emulation**.
5. In any game, the pad appears as "Controller (Xbox 360 For Windows)" — real XInput.

## Why only Xbox 360 works today

Virtual controller on Windows means a kernel driver exposing a specific hardware
protocol. ViGEmBus (retired, frozen at 1.22.0) implements exactly two: **Xbox 360
(XInput)** and **DualShock 4**. Xbox One/Series (GIP), DualShock 3, DualSense, and
Switch Pro wire protocols are not public and no maintained driver implements them —
so the picker marks them **"Not implemented"** and the app refuses to fake them.
The DualShock 4 target exists in the driver and can be added to the app in a future
pass; it is not wired up yet. Longer term, Nefarius's commercial VirtualPad (or the
open-source VIIPER user-space approach) may replace ViGEmBus; that would need a
separate engine port.

## Project layout

```
native/
  GamePadStudio.sln
  build-installer.ps1             one-command publish + installer
  installer/GamePadStudio.iss     Inno Setup script (app + drivers + uninstaller)
  src/GamePadStudio.Core/         driver engine, HID input, mapping, profiles
  src/GamePadStudio.App/          WPF UI (Persian RTL dark theme, same design as web)
```

Profiles live in `%LOCALAPPDATA%\GamePadStudio\Profiles` as JSON files identical to
the web app's export format, so profiles exported from the web version load directly.

## Honest status

| Feature | Status |
|---|---|
| XP MX312S auto-detect (VID 0079 / PID 0006) | Implemented (HID path; falls back to XInput) |
| Virtual Xbox 360 controller via ViGEmBus | Implemented, untested on real hardware here |
| Button remapping, sticks, dead zone, sensitivity | Implemented |
| Profile save / load / import / export | Implemented |
| HidHide physical-pad hiding | Implemented (requires HidHide driver) |
| Vibration passthrough (game → virtual → physical) | Implemented for pads that expose rumble |
| Xbox One / Series / PS3 / PS5 / Switch emulation | **Not implemented** — wire protocols are closed; no maintained driver exists |
| DualShock 4 target | Driver supports it; app integration not written yet |
