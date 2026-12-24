; Built by tools\build-installer.ps1, which gives AppVersion, NumericVersion, SourceFolder and OutputFolder.
#define AppName "Aura Dock"
#define AppExe "AuraDock.exe"
#define AppUrl "https://github.com/lucascodev/aura-dock"

[Setup]
; Never change the AppId: it is how Windows and winget recognize an installed version.
AppId={{8E0B6B5C-3C1D-4F0E-9B57-6D2A41C7F3A9}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher=Lucas Reis
AppPublisherURL={#AppUrl}
AppSupportURL={#AppUrl}/issues
AppUpdatesURL={#AppUrl}/releases
VersionInfoVersion={#NumericVersion}
; Only for this account. The dock refuses to open as administrator.
PrivilegesRequired=lowest
DefaultDirName={autopf}\{#AppName}
DisableProgramGroupPage=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.22000
; The code below closes the dock through its own exit, which gives the Windows taskbar back.
CloseApplications=no
SetupIconFile=..\assets\brand\aura-dock.ico
UninstallDisplayIcon={app}\{#AppExe}
UninstallDisplayName={#AppName}
WizardStyle=modern
Compression=lzma2/max
SolidCompression=yes
OutputDir={#OutputFolder}
OutputBaseFilename=AuraDock-{#AppVersion}-win-x64-setup

[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"; LicenseFile: "terms.en.txt"
Name: "ptBR"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"; LicenseFile: "terms.pt-BR.txt"

[CustomMessages]
en.StillOpen=Aura Dock is still open. Close it (right-click the dock, Fechar o dock) and try again.
ptBR.StillOpen=O Aura Dock ainda está aberto. Feche-o (botão direito no dock, Fechar o dock) e tente de novo.
en.DeleteSettings=Do you also want to delete your settings, terminal history and notes of Aura Dock?
ptBR.DeleteSettings=Quer apagar também suas configurações, histórico do terminal e notas do Aura Dock?

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "{#SourceFolder}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent
; The dock asks for this when it updates itself.
Filename: "{app}\{#AppExe}"; Flags: nowait skipifnotsilent; Check: ShouldReopen

[Code]
const
  InstanceName = 'Local\AuraDock.Instance';
  QuitName = 'Local\AuraDock.Quit';
  EventModifyState = 2;
  WaitStep = 250;
  WaitLimit = 15000;
  ReleaseFilesDelay = 1000;
  RunKey = 'Software\Microsoft\Windows\CurrentVersion\Run';
  ApprovedKey = 'Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run';
  RunName = 'AuraDock';

function OpenEvent(Access: Cardinal; Inherit: Integer; Name: String): THandle; external 'OpenEventW@kernel32.dll stdcall';
function SetEvent(Event: THandle): Integer; external 'SetEvent@kernel32.dll stdcall';
function CloseHandle(Handle: THandle): Integer; external 'CloseHandle@kernel32.dll stdcall';

function ShouldReopen: Boolean;
begin
  Result := ExpandConstant('{param:reopen|0}') = '1';
end;

procedure RequestQuit;
var
  Signal: THandle;
begin
  Signal := OpenEvent(EventModifyState, 0, QuitName);
  if Signal = 0 then Exit;
  SetEvent(Signal);
  CloseHandle(Signal);
end;

function CloseDock: Boolean;
var
  Waited: Integer;
begin
  Result := True;
  if not CheckForMutexes(InstanceName) then Exit;
  RequestQuit;
  Waited := 0;
  while CheckForMutexes(InstanceName) and (Waited < WaitLimit) do
  begin
    Sleep(WaitStep);
    Waited := Waited + WaitStep;
  end;
  Result := not CheckForMutexes(InstanceName);
  if Result then Sleep(ReleaseFilesDelay);
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';
  if not CloseDock then Result := CustomMessage('StillOpen');
end;

function InitializeUninstall: Boolean;
begin
  Result := CloseDock;
  if not Result then SuppressibleMsgBox(CustomMessage('StillOpen'), mbError, MB_OK, IDOK);
end;

{ A copy opened from another folder keeps its own entry. }
procedure RemoveFromStartup;
var
  Command: String;
begin
  if not RegQueryStringValue(HKCU, RunKey, RunName, Command) then Exit;
  if Pos(Lowercase(ExpandConstant('{app}\')), Lowercase(Command)) = 0 then Exit;
  RegDeleteValue(HKCU, RunKey, RunName);
  RegDeleteValue(HKCU, ApprovedKey, RunName);
end;

procedure OfferToDeleteSettings;
var
  Folder: String;
begin
  Folder := ExpandConstant('{userappdata}\{#AppName}');
  if not DirExists(Folder) then Exit;
  if SuppressibleMsgBox(CustomMessage('DeleteSettings'), mbConfirmation, MB_YESNO or MB_DEFBUTTON2, IDNO) = IDYES then DelTree(Folder, True, True, True);
end;

procedure CurUninstallStepChanged(Step: TUninstallStep);
begin
  if Step = usUninstall then RemoveFromStartup;
  if Step = usPostUninstall then OfferToDeleteSettings;
end;
