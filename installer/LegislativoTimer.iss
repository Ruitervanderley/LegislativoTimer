; Script Inno Setup para Legislativo Timer
; Compile com: iscc LegislativoTimer.iss
; Requer que a pasta "publish" exista (dotnet publish) e que assets\app.ico exista para o ícone.

#define MyAppName "Legislativo Timer"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "LegislativoTimer"
#define MyAppExeName "LegislativoTimer.Wpf.exe"
#define PublishDir "..\wpf\LegislativoTimer.Wpf\bin\Release\net8.0-windows"
#define IconPath "..\assets\app.ico"

[Setup]
AppId={{A1B2C3D4-E5F6-7890-ABCD-EF1234567890}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
; Ícone do instalador (setup.exe) e da janela de instalação
SetupIconFile={#IconPath}
UninstallDisplayIcon={#IconPath}
OutputDir=..\release
OutputBaseFilename=LegislativoTimer-Setup-{#MyAppVersion}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Tasks]
Name: "desktopicon"; Description: "Criar atalho na área de trabalho"; GroupDescription: "Atalhos:"; Flags: unchecked
Name: "quicklaunchicon"; Description: "Criar atalho na barra de tarefas"; GroupDescription: "Atalhos:"; Flags: unchecked

[Files]
; Copia toda a pasta de publicação (exe, dlls, assets, config, etc.)
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{#IconPath}"
Name: "{group}\Desinstalar {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{#IconPath}"; Tasks: desktopicon
Name: "{userappdata}\Microsoft\Internet Explorer\Quick Launch\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{#IconPath}"; Tasks: quicklaunchicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Abrir {#MyAppName}"; Flags: nowait postinstall skipifsilent

[Code]
function InitializeSetup(): Boolean;
begin
  if not DirExists(ExpandConstant('{#PublishDir}')) then
  begin
    MsgBox('Pasta de publicação não encontrada.' + #13#10 + #13#10 +
           'Execute primeiro:' + #13#10 +
           '  dotnet publish wpf\LegislativoTimer.Wpf\LegislativoTimer.Wpf.csproj -c Release', mbError, MB_OK);
    Result := False;
  end
  else
    Result := True;
end;
