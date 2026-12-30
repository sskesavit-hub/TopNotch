; TopNotch setup wizard
; Build with Inno Setup 6 (ISCC.exe installer\TopNotch.iss)

#define MyAppName "TopNotch"
#define MyAppVersion "0.0.1"
#define MyAppPublisher "KESAV-DEV"
#define MyAppExeName "TopNotch.exe"
#define PublishDir "..\dist\TopNotch"
#define AssetDir "assets"
#define IconFile "..\src\NotchPixel\app.ico"

[Setup]
AppId={{3F6FA23C-9F9D-4A82-A610-FD64F4759D94}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppCopyright=Copyright (C) 2026 {#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\dist\installer
OutputBaseFilename=TopNotch-Setup-{#MyAppVersion}
SetupIconFile={#IconFile}
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
WizardImageFile={#AssetDir}\wizard-large.bmp
WizardSmallImageFile={#AssetDir}\wizard-small.bmp
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
MinVersion=10.0.17763
CloseApplications=yes
RestartApplications=no
AllowNoIcons=yes
SetupLogging=yes
VersionInfoVersion=0.0.1.0
VersionInfoCompany={#MyAppPublisher}
VersionInfoDescription={#MyAppName} Setup
VersionInfoProductName={#MyAppName}
VersionInfoProductVersion={#MyAppVersion}
VersionInfoCopyright=Copyright (C) 2026 {#MyAppPublisher}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; GroupDescription: "Additional icons:"; Flags: unchecked
Name: "startupicon"; Description: "Start {#MyAppName} when I sign in"; GroupDescription: "Startup:"; Flags: unchecked

[Files]
Source: "{#PublishDir}\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#PublishDir}\Assets\*"; DestDir: "{app}\Assets"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Comment: "{#MyAppName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon
Name: "{userstartup}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Tasks: startupicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch {#MyAppName}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; Remove all app data created by TopNotch, including settings, caches, logs and
; webview data, so uninstalling leaves nothing behind.
Type: filesandordirs; Name: "{app}"
Type: filesandordirs; Name: "{userappdata}\{#MyAppName}"
Type: filesandordirs; Name: "{localappdata}\{#MyAppName}"
Type: filesandordirs; Name: "{userprograms}\{#MyAppName}"
; Remove shortcuts that the app itself may recreate while running.
Type: files; Name: "{userprograms}\{#MyAppName}.lnk"
Type: files; Name: "{userstartup}\{#MyAppName}.lnk"
Type: files; Name: "{userdesktop}\{#MyAppName}.lnk"
Type: files; Name: "{userappdata}\Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar\{#MyAppName}.lnk"

[Code]
procedure KillTopNotch();
var
  ResultCode: Integer;
  Attempt: Integer;
begin
  { taskkill can return before Windows has fully released the process image and
    its open files, so give it time to finish before removing files. Repeat a
    few times in case the night-light helper was still starting up. }
  for Attempt := 1 to 3 do
  begin
    Exec(ExpandConstant('{sys}\taskkill.exe'), '/IM {#MyAppExeName} /F /T', '', SW_HIDE,
      ewWaitUntilTerminated, ResultCode);
    if ResultCode <> 0 then
      Break;
    Sleep(1500);
  end;
  Sleep(500);
end;

procedure RemoveTopNotchAutostart();
begin
  RegDeleteValue(HKEY_CURRENT_USER,
    'Software\Microsoft\Windows\CurrentVersion\Run', '{#MyAppName}');
  RegDeleteValue(HKEY_CURRENT_USER,
    'Software\Microsoft\Windows\CurrentVersion\Run', '{#MyAppName}Startup');
end;

function InitializeUninstall(): Boolean;
begin
  { Close a running TopNotch before the uninstaller starts removing files. }
  KillTopNotch();
  Result := True;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssInstall then
    KillTopNotch();
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usUninstall then
  begin
    KillTopNotch();
    RemoveTopNotchAutostart();
  end;
end;
