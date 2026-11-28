[Setup]
AppName=Wavemaster
AppVersion=1.0.0
AppPublisher=Wavemaster Project
AppPublisherURL=https://github.com/username/Wavemaster
DefaultDirName={autopf}\Wavemaster
DefaultGroupName=Wavemaster
AllowNoIcons=yes
OutputDir=..\Publish\Installer
OutputBaseFilename=Wavemaster_Setup_v1.0.0
Compression=lzma
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "japanese"; MessagesFile: "compiler:Languages\Japanese.isl"

[Files]
Source: "..\Wavemaster\bin\Release\net8.0-windows\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\ffmpeg.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\Wavemaster"; Filename: "{app}\Wavemaster.exe"
Name: "{group}\{cm:UninstallProgram,Wavemaster}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\Wavemaster"; Filename: "{app}\Wavemaster.exe"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Run]
Filename: "{app}\Wavemaster.exe"; Description: "{cm:LaunchProgram,Wavemaster}"; Flags: nowait postinstall skipifsilent
