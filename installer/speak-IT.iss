#define MyAppName "speak-IT"
#define MyAppVersion "0.9.5"
#define MyAppPublisher "central-ai.de"
#define MyAppURL "https://www.central-ai.de"
#define MyAppExeName "speak-IT.exe"
#define PublishDir "..\SpeakITWindows\bin\Release\net10.0-windows\win-x64\publish"

[Setup]
AppId={{8E8AA036-55EA-4A47-B1E1-B5E064D1BB7F}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion} – www.central-ai.de
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\speak-IT
DefaultGroupName=speak-IT
DisableProgramGroupPage=yes
UsePreviousAppDir=no
UsePreviousGroup=no
OutputDir=..\artifacts
OutputBaseFilename=speak-IT-Setup-{#MyAppVersion}
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern dynamic
DisableWelcomePage=no
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayName=speak-IT – www.central-ai.de
UninstallDisplayIcon={app}\{#MyAppExeName}
SetupLogging=yes
CloseApplications=yes
SetupIconFile=..\SpeakITWindows\Assets\speak-IT.ico
VersionInfoCompany=central-ai.de
VersionInfoDescription=speak-IT von www.central-ai.de
VersionInfoProductName=speak-IT
WizardImageFile=..\SpeakITWindows\Assets\Branding\voice-to-text-hero.png
WizardSmallImageFile=..\SpeakITWindows\Assets\Branding\speak-IT-logo.png

[Languages]
Name: "german"; MessagesFile: "compiler:Languages\German.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs

[InstallDelete]
Type: filesandordirs; Name: "{autopf}\speake-it"
Type: files; Name: "{autoprograms}\speake-it.lnk"
Type: files; Name: "{autodesktop}\speake-it.lnk"

[Icons]
Name: "{group}\speak-IT"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\speak-IT"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Desktop-Verknüpfung erstellen"; GroupDescription: "Zusätzliche Verknüpfungen:"
Name: "autostart"; Description: "speak-IT automatisch mit Windows starten"; GroupDescription: "Zusätzliche Optionen:"; Flags: unchecked
Name: "autostart\window"; Description: "Mit geöffnetem Hauptfenster starten"; Flags: exclusive
Name: "autostart\tray"; Description: "Ausgeblendet im Tray starten"; Flags: exclusive unchecked

[Run]
Filename: "{app}\{#MyAppExeName}"; Parameters: "--enable-autostart"; Tasks: autostart\window; Flags: runhidden waituntilterminated runasoriginaluser
Filename: "{app}\{#MyAppExeName}"; Parameters: "--enable-autostart --start-in-tray"; Tasks: autostart\tray; Flags: runhidden waituntilterminated runasoriginaluser
Filename: "{app}\{#MyAppExeName}"; Parameters: "--show-whats-new"; Description: "speak-IT starten"; Flags: nowait postinstall skipifsilent runasoriginaluser

[UninstallRun]
Filename: "{app}\{#MyAppExeName}"; Parameters: "--disable-autostart"; Flags: runhidden waituntilterminated; RunOnceId: "RemoveSpeakITAutostart"

[Code]
const
  VcRedistUrl = 'https://aka.ms/vc14/vc_redist.x64.exe';
var
  SettingsChoiceAsked: Boolean;

procedure HandlePreviousSettings;
var
  CurrentDir, LegacyDir: String;
begin
  if SettingsChoiceAsked then Exit;
  SettingsChoiceAsked := True;
  CurrentDir := ExpandConstant('{localappdata}\speak-IT');
  LegacyDir := ExpandConstant('{localappdata}\speake-it');
  if FileExists(CurrentDir + '\settings.json') or FileExists(CurrentDir + '\credentials.dat') or
     FileExists(LegacyDir + '\settings.json') or FileExists(LegacyDir + '\credentials.dat') then
  begin
    if MsgBox('Vorhandene Shortcuts, App-Einstellungen und den verschlüsselten OpenAI API-Key übernehmen?', mbConfirmation, MB_YESNO) = IDNO then
    begin
      DeleteFile(CurrentDir + '\settings.json'); DeleteFile(CurrentDir + '\credentials.dat');
      DeleteFile(LegacyDir + '\settings.json'); DeleteFile(LegacyDir + '\credentials.dat');
    end;
  end;
end;

function VcRuntimeInstalled: Boolean;
var
  Installed: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM64,
    'SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64',
    'Installed', Installed) and (Installed = 1);
end;

function OnDownloadProgress(const Url, FileName: String;
  const Progress, ProgressMax: Int64): Boolean;
begin
  if ProgressMax > 0 then
    WizardForm.StatusLabel.Caption := Format('Microsoft Visual C++ Runtime wird heruntergeladen: %d%%', [Progress * 100 div ProgressMax]);
  Result := True;
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  RedistPath, PowerShellArgs: String;
  ResultCode: Integer;
begin
  Result := '';
  HandlePreviousSettings;
  if VcRuntimeInstalled then
  begin
    Log('Microsoft Visual C++ Runtime wurde gefunden.');
    Exit;
  end;

  if MsgBox(
    'Für die lokale Offline-Spracherkennung benötigt speak-IT die ' +
    'Microsoft Visual C++ v14 Runtime.' + #13#10 + #13#10 +
    'Sie fehlt auf diesem Computer. Soll sie jetzt direkt von Microsoft ' +
    'heruntergeladen und vor speak-IT installiert werden?',
    mbConfirmation, MB_YESNO) <> IDYES then
  begin
    Result := 'Die Installation wurde abgebrochen, weil eine benötigte Abhängigkeit nicht freigegeben wurde.';
    Exit;
  end;

  RedistPath := ExpandConstant('{tmp}\vc_redist.x64.exe');
  try
    DownloadTemporaryFile(VcRedistUrl, 'vc_redist.x64.exe', '', @OnDownloadProgress);
  except
    Result := 'Die Microsoft Visual C++ Runtime konnte nicht heruntergeladen werden: ' + GetExceptionMessage;
    Exit;
  end;

  PowerShellArgs := '-NoProfile -NonInteractive -ExecutionPolicy Bypass -Command ' +
    '"$s=Get-AuthenticodeSignature -LiteralPath ''' + RedistPath +
    '''; if($s.Status -ne ''Valid'' -or $s.SignerCertificate.Subject -notmatch ''Microsoft''){exit 1}"';
  if (not Exec(ExpandConstant('{sys}\WindowsPowerShell\v1.0\powershell.exe'),
      PowerShellArgs, '', SW_HIDE, ewWaitUntilTerminated, ResultCode)) or
      (ResultCode <> 0) then
  begin
    Result := 'Die digitale Microsoft-Signatur der Abhängigkeit ist ungültig. Die Datei wurde nicht ausgeführt.';
    Exit;
  end;

  if (not Exec(RedistPath, '/install /passive /norestart', '', SW_SHOW,
      ewWaitUntilTerminated, ResultCode)) or
      ((ResultCode <> 0) and (ResultCode <> 1638) and (ResultCode <> 3010)) then
  begin
    Result := Format('Die Visual-C++-Installation ist mit Fehlercode %d fehlgeschlagen.', [ResultCode]);
    Exit;
  end;
  NeedsRestart := ResultCode = 3010;
end;
