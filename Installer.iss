[Setup]
SetupIconFile=src\MediaCatalogStudio.ico
AppId=MediaCatalogStudio
AppName=Media Catalog Studio
AppVersion=1.5.3
DefaultDirName={localappdata}\Programs\MediaCatalogStudio
PrivilegesRequired=lowest
OutputDir=dist
OutputBaseFilename=MediaCatalogStudio_1.5.3_Setup
Compression=lzma2
SolidCompression=yes
ArchitecturesAllowed=x64compatible
UninstallDisplayIcon={app}\MediaCatalogStudio.exe
[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{autoprograms}\Media Catalog Studio"; Filename: "{app}\MediaCatalogStudio.exe"; IconFilename: "{app}\MediaCatalogStudio.exe"
[Run]
Filename: "{app}\MediaCatalogStudio.exe"; Description: "Launch Media Catalog Studio"; Flags: nowait postinstall skipifsilent
