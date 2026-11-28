[Setup]
AppName=Wavemaster
AppVersion=1.0.0
AppPublisher=Wavemaster Project
AppPublisherURL=https://github.com/
DefaultDirName={autopf}\Wavemaster
DefaultGroupName=Wavemaster
AllowNoIcons=yes
OutputDir=Publish\Installer
; 外部から渡された SourcePath に応じてファイル名を変える設定
OutputBaseFilename=Wavemaster_Setup_{#MyAppArch}_v1.0.0
Compression=lzma
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "japanese"; MessagesFile: "compiler:Languages\Japanese.isl"

[Files]
; 外部から指定されたフォルダ（x64用またはarm64用）の中身を丸ごとコピー
Source: "{#MySourcePath}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Wavemaster"; Filename: "{app}\Wavemaster.exe"
Name: "{group}\{cm:UninstallProgram,Wavemaster}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\Wavemaster"; Filename: "{app}\Wavemaster.exe"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Run]
Filename: "{app}\Wavemaster.exe"; Description: "{cm:LaunchProgram,Wavemaster}"; Flags: nowait postinstall skipifsilent
