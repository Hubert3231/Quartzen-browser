; Instalator Quartzen (Inno Setup 6)
#define MyAppName "Quartzen"
#ifndef MyAppVersion
  #define MyAppVersion "3.5.0"
#endif
#define MyAppExe "Quartzen.exe"

[Setup]
AppId={{7A2D9C41-3B6F-4E0B-9C57-5F1D2A8E7C10}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher=Hubert3231
AppPublisherURL=https://github.com/Hubert3231/Quartzen
AppSupportURL=https://github.com/Hubert3231/Quartzen/issues
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=..\dist
OutputBaseFilename=Quartzen-Setup-{#MyAppVersion}
SetupIconFile=..\src\Quartzen\app.ico
UninstallDisplayIcon={app}\{#MyAppExe}
Compression=lzma2
SolidCompression=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
WizardStyle=modern
CloseApplications=yes
RestartApplications=no

[Languages]
Name: "polish"; MessagesFile: "compiler:Languages\Polish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "..\dist\{#MyAppExe}"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExe}"; Description: "{cm:LaunchProgram,{#MyAppName}}"; Flags: nowait postinstall
