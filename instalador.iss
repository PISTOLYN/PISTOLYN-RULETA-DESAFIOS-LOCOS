[Setup]
AppName=Ruleta Desafios Locos
AppVersion=1.0
DefaultDirName={autopf}\RuletaDesafiosLocos
DefaultGroupName=Desafios Locos
OutputDir=salida
OutputBaseFilename=Instalar-RuletaDesafiosLocos
ArchitecturesInstallIn64BitMode=x64
[Languages]
Name: "es"; MessagesFile: "compiler:Languages\Spanish.isl"
[Files]
Source: "salida\x64\RuletaDesafiosLocos.exe"; DestDir: "{app}"; Check: Is64BitInstallMode
Source: "salida\x86\RuletaDesafiosLocos.exe"; DestDir: "{app}"; Check: not Is64BitInstallMode
[Icons]
Name: "{group}\Ruleta Desafios Locos"; Filename: "{app}\RuletaDesafiosLocos.exe"
Name: "{autodesktop}\Ruleta Desafios Locos"; Filename: "{app}\RuletaDesafiosLocos.exe"
