#define AppName "KORG PA MIDI Studio"
#define AppVersion "0.1.0"
#define AppPublisher "Personal Project"
#define AppExeName "KORG PA MIDI Studio.exe"
[Setup]
AppId={{A17F3E1C-8D90-4B25-9E6B-6A1C5C6F8A21}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\KORG PA MIDI Studio
DefaultGroupName={#AppName}
OutputDir=output
OutputBaseFilename=KORG_PA_MIDI_Studio_Setup_v{#AppVersion}
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=admin
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon
[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional icons:"
[Run]
Filename: "{app}\{#AppExeName}"; Description: "Launch {#AppName}"; Flags: nowait postinstall skipifsilent
