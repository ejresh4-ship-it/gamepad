# GamePad Studio — Native Project Technical Audit

Date: 2026-12-20 (updated after the interface-consistency pass). Auditor reviewed
every file under `native/` plus the web/native profile exchange. **No hardware
test has been performed** — this environment is Linux and has no .NET SDK;
everything below is source-level verification against the official ViGEm.NET and
HidHide documentation, not a bench test.

---

## 1. Verified components (source-level, API-checked against upstream)

| Item | Result |
|---|---|
| `Nefarius.ViGEm.Client` package reference | **Correct.** NuGet `Nefarius.ViGEm.Client` 1.21.229 targets .NET 8; namespace `Nefarius.ViGEm.Client`, `...Targets`, `...Targets.Xbox360` all match upstream. |
| `ViGEmClient` / `CreateXbox360Controller()` / `Connect()` / `Disconnect()` | **Correct** per `ViGEmClient.Factory.cs` and `IVirtualGamepad.cs` upstream. |
| `SetButtonState(Xbox360Button, bool)`, `SetAxisValue(Xbox360Axis, short)`, `SetSliderValue(Xbox360Slider, byte)` | **Correct** per `IXbox360Controller.cs`. |
| `FeedbackReceived` / `Xbox360FeedbackReceivedEventArgs.LargeMotor/.SmallMotor` | **Correct** — this is the real game→app rumble path. |
| `AutoSubmitReport` + `SubmitReport()` batching | **Fixed during audit.** Now set false + explicit `SubmitReport()` per frame (atomic, one USB report per frame instead of one per field change). |
| XInput fallback source (`XInputSource`) | P/Invoke signature `XInputGetState(uint, out XINPUT_STATE)` matches `xinput1_4.dll`; button mask bits correct. `TryRumble` implemented via `XInputSetState` with auto-off; `Disconnected` raised on poll-state loss. |
| DualShock 4 target (`StartDualShock4`, `PushDualShock4`) | **API-verified against upstream** (`IDualShock4Controller`, `DualShock4Button/DPadDirection/Axis/Slider`, `SetSpecialButtonsFull` bit flags). Byte conversion `128 + v/256` is the correct signed→unsigned-center-128 mapping. Not yet run against a real game. |
| Profile JSON round-trip (web → native) | **Compatible.** Both sides use `name`, `game_name`, `virtual_console`, `mapping { buttons{}, sticks{}, triggerThreshold }` with identical casing; native `ImportFile` accepts single object AND array form. |
| Mapping sanitization | Both sides clamp dead zone [0,1], sensitivity [0.1,3]; identical defaults. |
| Inno Setup script | Syntax fixed (AppId GUID made valid; Farsi ISL referenced correctly). Drivers shipped as unmodified official EXEs, run only on user opt-in task checkboxes. |
| Uninstall behavior | App files removed by Inno; drivers intentionally left (other apps may share them); user profiles in `%LOCALAPPDATA%` preserved. Documented in the .iss. |
| Driver download sources | Both URLs point to the official `github.com/nefarius/*` release assets. ViGEmBus now **pinned to 1.22.0** (final release). |

## 2. Unverified components (need real hardware)

- **XP MX312S report parsing.** The byte layout in `ParseReport` is a
  heuristic based on the two most common generic-pad layouts. `FindPad`
  correctly targets VID 0079/PID 0006 by device-path parse, but which byte is
  the hat switch vs. button bits, and whether axes are 8-bit or 16-bit, can
  only be confirmed by plugging the pad in and capturing reports. A debug
  dump view is planned for first hardware run.
- **ViGEmBus attach under a real game.** The client API calls are correct,
  but "game sees the pad" requires the driver installed + a real XInput
  query — not yet run.
- **HidHide hide + allowlist round-trip.** Order is now correct
  (allowlist first, then hide), but the actual driver interaction is untested.
- **Rumble passthrough.** `FeedbackReceived` wiring is correct; whether the
  MX312S has physical rumble motors at all is unknown (many budget pads do not).
  The wizard's rumble-calibration step is not yet wired — `RumbleCal` exists and
  `TryRumble` uses it, but no wizard step learns `LargeByte`/`SmallByte` yet, so
  HID-pad rumble stays unavailable until that step exists.
- **PS4 target caveats.** The catalog honestly states it emulates a DS4-*class*
  device; games or launchers that check genuine Sony hardware IDs (e.g. via
  Steam Input exclusivity or native HID checks) may still reject it.
- **PS3 / PS5 / Switch / Xbox One|Series targets** remain genuinely not
  implemented (no maintained free driver ships those protocols); the UI labels
  them as such and refuses to fake them.

## 3. Known problems (found by the audit)

0. **Fixed in the consistency pass (no new features):**
   - `InputFrame.cs` was stale — it still held the old `IPhysicalSource`
     (no `Disconnected`, no `TryRumble`), so `XInputSource`'s rumble and
     disconnect could never be reached through the interface. One authoritative
     definition now lives in `InputFrame.cs`.
   - `HidInputSource.cs` contained a **duplicate** of `InputFrame`,
     `IPhysicalSource`, and `InputNormalizer` — that is a compile error
     (two types with one fully-qualified name). The copy was removed;
     `InputFrame.cs` is the single source.
   - `HidInputSource.Start()` overwrote a constructor-passed calibration from
     disk; it now only loads one when none was supplied, so the calibration
     wizard's live-apply path works.
   - `HomePage` called `InitializeComponent()` without any XAML — removed
     (it is fully code-built).
   - `App` had both `StartupUri` and an `OnStartup` window creation → two
     windows per launch, and the resource dictionary was never loaded.
     `StartupUri` removed; `App` now calls `InitializeComponent()` to load it.
   - `MainViewModel.PhysicalRumble`/`TestRumble` only recognized
     `HidInputSource`; rumble for an XInput-enumerated pad is now sent too.
   - `PickPage` started no engine on select; it now calls
     `StartConsole(id)` (Xbox 360 or DualShock 4) and only then navigates.
   - `CalibratePage` assigned a private setter and unhooked nothing on unload;
     now uses `ApplyCalibration()` and a real handler unsubscribe.
   - `DriverInstaller.VigemUrl` used the moving `latest` URL; pinned to 1.22.0.
   - `native/GamePadStudio.sln` was missing from the project; recreated with
     x64 Debug/Release configs for both projects.
1. **ViGEmBus is retired** — repo archived 2 Nov 2023, final release 1.22.0, no
   more security fixes. **Viability:** still works on Win10/11 x64, still the only
   free virtual-gamepad driver; Nefarius's successor VirtualPad is commercial and
   not publicly downloadable, so no migration is possible today. Treat as a frozen
   dependency; README and installer now say this explicitly. Risk: a future
   Windows update could break the driver with no fix forthcoming.
2. **Fixed: non-atomic report submission** — every `SetButtonState`/`SetAxisValue`
   was triggering its own USB report; now batched per frame.
3. **Fixed: HID axis offset overlapped button bits** — axes were read from byte 2
   even when the button bitmap occupied bytes 1-2. Now offset derives from the
   report descriptor's usage page/usage.
4. **Fixed: D-pad as hat switch was ignored** — many pads (MX312S included, likely)
   send the D-pad as a POV hat value, not button bits; `DecodeHat` now handles it.
5. **Fixed: HidHide ordering** — device was hidden *before* verifying the app's
   allowlist entry, potentially blinding the app's own reader. Now: allowlist →
   verify → hide, with abort if the allowlist didn't take.
6. **Fixed: silent read-failure loop** — if the device vanished (or got hidden
   underneath us), `ReadFile` returned false forever; now raises `Disconnected`.
7. **Fixed: invalid Inno AppId GUID and Farsi ISL path.**
8. **Minor, not fixed:** `EmulationEngine.Stop()` disposes the client which
   internally disconnects targets — explicit `Disconnect()` is belt-and-braces
   but harmless. `XInputSource` polls rather than async-reads; acceptable at 8 ms.

## 4. Required downloads (all on the target Windows machine)

| What | URL | Why |
|---|---|---|
| .NET 8 SDK x64 | https://dotnet.microsoft.com/download/dotnet/8.0 | Build the app. |
| ViGEmBus 1.22.0 (final) | https://github.com/nefarius/ViGEmBus/releases/download/ViGEmBus-v1.22.0/ViGEmBus_Setup.exe | The virtual Xbox 360 controller itself. |
| HidHide (optional) | https://github.com/nefarius/HidHide/releases/latest/download/HidHideSetup.exe | Hide the physical pad from games. |
| Inno Setup 6 (optional) | https://jrsoftware.org/isdl.php | Only to build `GamePadStudio-Setup.exe`. |

## 5. Exact Windows build instructions

On Windows 10/11 x64, in the `native/` folder:

```powershell
# one-time: install .NET 8 SDK from the link above, then:
dotnet restore GamePadStudio.sln
dotnet build GamePadStudio.sln -c Debug            # quick compile check
dotnet run --project src\GamePadStudio.App         # run the app without publishing

# production build + driver download + installer:
powershell -ExecutionPolicy Bypass -File build-installer.ps1
# output: dist\publish\GamePadStudio.exe  and  dist\installer\GamePadStudio-Setup.exe
```

## 6. Windows 10 x64 compatibility

- Target framework `net8.0-windows` — supported on Win10 1809+ x64.
- `x64compatible` Inno architecture — installs on x64 and Win11.
- ViGEmBus 1.22.0 officially supports Win10 (Intel/AMD 64-bit); HidHide likewise.
- No ARM support (driver limitation, documented).
- Published output is self-contained: no runtime download needed on the target PC.

## 7. Statement on testing

No component of the native project has been run against real hardware or inside a
real Windows session during this audit. "Implemented" throughout this project means
*source-written and API-verified*, not *hardware-proven*.
