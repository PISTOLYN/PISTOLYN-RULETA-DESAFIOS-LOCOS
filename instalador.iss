[Setup]
AppId={{8D5A81D2-8D93-4E0C-9F17-0A7F75E5A901}
AppName=Ruleta de Castigos - Desafíos Locos
AppVersion=1.0.0
AppPublisher=Desafíos Locos
DefaultDirName={autopf}\RuletaDesafiosLocos
DefaultGroupName=Desafíos Locos
OutputDir=salida
OutputBaseFilename=Instalar-RuletaDesafiosLocos
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=admin
WizardStyle=modern
UninstallDisplayIcon={app}\RuletaDesafiosLocos.exe
Compression=lzma2
SolidCompression=yes

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"

[Tasks]
Name: "desktopicon"; Description: "Crear un acceso directo en el escritorio"; GroupDescription: "Accesos directos:"; Flags: unchecked

[Files]
Source: "salida\x64\RuletaDesafiosLocos.exe"; DestDir: "{app}"; Check: Is64BitInstallMode; Flags: ignoreversion
Source: "salida\x86\RuletaDesafiosLocos.exe"; DestDir: "{app}"; Check: not Is64BitInstallMode; Flags: ignoreversion

[Icons]
Name: "{group}\Ruleta de Castigos - Desafíos Locos"; Filename: "{app}\RuletaDesafiosLocos.exe"
Name: "{autodesktop}\Ruleta de Castigos - Desafíos Locos"; Filename: "{app}\RuletaDesafiosLocos.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\RuletaDesafiosLocos.exe"; Description: "Abrir Ruleta de Castigos"; Flags: postinstall nowait skipifsilent
