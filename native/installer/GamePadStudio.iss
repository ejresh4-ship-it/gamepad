; GamePad Studio — Inno Setup script
; Builds one installer that carries the app, the ViGEmBus/HidHide driver
; installers (downloaded at build time by build-installer.ps1), and an uninstaller.

#define AppName "GamePad Studio"
#define AppVersion "1.0.0"
#define AppPublisher "GamePad Studio"
#define AppExeName "GamePadStudio.exe"

[Setup]
; AppId must be a valid GUID — generated once, kept stable across releases.
AppId={{7E9F5C4A-2E7B-4E5A-9B1C-0A2B3C4D5E6F}}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\GamePadStudio
DefaultGroupName={#AppName}
UninstallDisplayIcon={app}\{#AppExeName}
OutputBaseFilename=GamePadStudio-Setup
OutputDir=..\dist\installer
Compression=lzma2
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64compatible
ArchitecturesAllowed=x64compatible
PrivilegesRequired=admin
WizardStyle=modern

[Languages]
; Inno Setup 6 unofficial Farsi pack. If not installed, delete this line and
; the installer falls back to English (the app itself stays Persian RTL).
Name: "farsi"; MessagesFile: "compiler:Languages\Farsi.isl"

[Files]
; App publish output (single-folder, self-contained, x64)
Source: "..\dist\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

; Official signed driver installers, downloaded by build-installer.ps1.
; NOTE: ViGEmBus is RETIRED (final release 1.22.0, Nov 2023, archived repo).
; It still works and is the only freely licensed virtual gamepad driver for
; Windows, but it receives no security updates. Documented in README.md.
Source: "..\dist\drivers\ViGEmBus_Setup.exe"; DestDir: "{app}\drivers"; Flags: ignoreversion skipifsourcedoesntexist
Source: "..\dist\drivers\HidHideSetup.exe"; DestDir: "{app}\drivers"; Flags: ignoreversion skipifsourcedoesntexist

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"
Name: "installVigem"; Description: "Install ViGEmBus driver 1.22.0 (required for Xbox 360 emulation; retired but functional)"; Flags: unchecked
Name: "installHidhide"; Description: "Install HidHide driver (optional, hides physical pad)"; Flags: unchecked

[Run]
Filename: "{app}\drivers\ViGEmBus_Setup.exe"; Parameters: "/S"; \
  Flags: runascurrentuser waituntilterminated; Tasks: installVigem; \
  StatusMsg: "Installing ViGEmBus driver..."
Filename: "{app}\drivers\HidHideSetup.exe"; Parameters: "/S"; \
  Flags: runascurrentuser waituntilterminated; Tasks: installHidhide; \
  StatusMsg: "Installing HidHide driver..."
Filename: "{app}\{#AppExeName}"; Description: "{cm:LaunchProgram,{#AppName}}"; \
  Flags: nowait postinstall skipifsilent

[UninstallRun]
; Nothing forced: driver uninstall left to the user via Apps & Features,
; because other apps may share ViGEmBus.

[UninstallDelete]
; App data (profiles in %LOCALAPPDATA%) is intentionally preserved on uninstall.
