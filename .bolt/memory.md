# Project memory

## Product intent & audience

- GamePad Studio: universal gamepad emulator; audience is PC gamers with generic USB pads (primary device: XP MX312S, VID 0079 / PID 0006) who want games to see their controller as a console controller.
- Two deliverables:
  - **Web app** (Vite + React): real Gamepad API input view, console picker with per-console art, mapping editor, profiles with import/export (plus "Export all" for transfer to native), diagnostics, bilingual Persian/English UI. Honest about in-browser limits — no fake emulation.
  - **Native Windows app** (`native/`, C# WPF / .NET 8): core engine library + desktop app recreating the same dark Persian-RTL design, pages, and assets. Virtual pad emulation via ViGEmBus; supports Xbox 360 and DualShock 4 target selection. Refuses to start if ViGEmBus is missing.
- PS3/PS5/Switch targets remain labeled "not implemented" (closed protocols, no maintained drivers).

## Brand personality & voice

- Honest, professional, no overpromising; limitation notices shown directly in UI and audit docs. Never claim hardware functionality without testing.
- Gaming-oriented but minimal and trustworthy.

## Visual design & UX direction

- Dark gaming theme: black/deep navy backgrounds, purple + electric blue accents; rounded cards, clean typography, lightweight animations. Replicated 1:1 in WPF.
- Persian RTL default with optional English toggle (persisted in both apps).
- Console gallery cards with distinct SVG controller artwork showing the currently selected target (not hardcoded), true compatibility status, select → configuration screen.
- Mapping editor: capture-by-press remapping, stick config, dead zones, sensitivity, inversion, trigger thresholds, restore defaults, real-time stick visualization; labels match selected console.
- Diagnostics page includes support matrix, status card, vibration test, connect/disconnect notifications.

## Decisions, constraints & rationale

- Web stack per `.bolt/prompt` (Tailwind, lucide-react, `@/` alias); no extra UI/icon libraries.
- Native emulation uses `Nefarius.ViGEm.Client` NuGet package (verified name); ViGEmBus chosen as the maintained virtual-gamepad route. Driver install not faked in-app — official signed Nefarius installers downloaded and run; ViGEmBus download URL pinned to release 1.22.0.
- `InputFrame.cs` is the single authoritative source for `InputFrame`, `IPhysicalSource` (with `Disconnected` event and `TryRumble`), and `InputNormalizer` — no duplicates in `HidInputSource.cs`.
- `App.xaml` uses `OnStartup` override only (no `StartupUri`) to avoid double windows, and loads resources via `InitializeComponent`. Code-built pages (e.g. HomePage) must not call `InitializeComponent()` without XAML backing.
- Native persistence: profiles in the same JSON format as the web app; profiles record their target console; import accepts single-profile files and the web "Export all" array.
- Calibration wizard: saving applies the learned layout immediately, adapts to whichever pad is connected (not just MX312S defaults), and unsubscribes on page exit. HID rumble stays unavailable until a wizard step learns the pad's rumble bytes.
- Inno Setup script + `build-installer.ps1` build the setup EXE; uninstaller included; offline-friendly. `native/README.md` has setup steps.
- Dev environment is Linux: no .NET SDK, so native code is verified by full source review only — user must build/test on Windows 10 x64/11 with .NET 8 SDK, ViGEmBus 1.22.0, optional HidHide, Inno Setup 6. `AUDIT.md` tracks fix status and honest limits.
- Workflow constraint from user: no new features until the current code compiles successfully; preserve all existing work and UI.

## Open questions & assumptions

- MX312S HID report parsing is written but untested on real hardware; button/stick byte layout may need correction after first test. Calibration run with the MX312S is the pending first hardware step.
- Whole native solution still uncompiled (no SDK on Linux); first Windows build may surface additional errors despite source review.
- ViGEmBus/HidHide maintenance status should be re-checked before release.
- Native app icon still needs to be added back (reference removed in an earlier fix).
- Per-console mapping presets beyond defaults may need user feedback to refine.
- DualShock 4 target is implemented in target selection but untested; plausibility of real DS4 behavior needs hardware verification.