[Setup]
AppName=MJERP
AppVersion=1.0
DefaultDirName={autopf}\MJERP
DefaultGroupName=MJERP
OutputDir=C:\Users\lenovo\Desktop
OutputBaseFilename=MJERP_Setup
Compression=lzma
SolidCompression=yes
PrivilegesRequired=admin
SetupIconFile=C:\Users\lenovo\source\repos\MJERP\MJERP\bin\Release\app_icon.ico
CloseApplications=yes
RestartApplications=no

[Dirs]
Name: "{commonappdata}\MJERP"

[Files]
; نقل جميع ملفات البرمجية إلى Program Files
Source: "C:\Users\lenovo\source\repos\MJERP\MJERP\bin\Release\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "*.mdf,*.ldf"

; نقل ملفات قاعدة البيانات المكتملة إلى ProgramData
Source: "C:\Users\lenovo\source\repos\MJERP\MJERP\bin\Release\MJERP.mdf"; DestDir: "{commonappdata}\MJERP"; Flags: uninsneveruninstall
Source: "C:\Users\lenovo\source\repos\MJERP\MJERP\bin\Release\MJERP_log.ldf"; DestDir: "{commonappdata}\MJERP"; Flags: uninsneveruninstall

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Icons]
Name: "{autoprograms}\MJERP"; Filename: "{app}\MJERP.exe"; IconFilename: "{app}\app_icon.ico"
Name: "{autodesktop}\MJERP"; Filename: "{app}\MJERP.exe"; Tasks: desktopicon; IconFilename: "{app}\app_icon.ico"

[Run]
; 1. تثبيت محرك LocalDB بشكل صامت
Filename: "msiexec.exe"; Parameters: "/i ""{app}\SqlLocalDB.msi"" /qn IACCEPTSQLLOCALDBLICENSETERMS=YES"; StatusMsg: "...جاري تثبيت محرك قاعدة البيانات"; Flags: runhidden waituntilterminated

; 2. إنشاء وتشغيل سيرفر LocalDB تلقائياً بالخلفية
Filename: "{sys}\cmd.exe"; Parameters: "/c sqllocaldb create MSSQLLocalDB & sqllocaldb start MSSQLLocalDB"; StatusMsg: "...جاري تهيئة محرك LocalDB"; Flags: runhidden waituntilterminated

; 3. منح الصلاحيات تلقائياً وبشكل مخفي للمجلد
Filename: "{sys}\icacls.exe"; Parameters: """{commonappdata}\MJERP"" /grant Users:(OI)(CI)F /T"; StatusMsg: "...جاري تهيئة صلاحيات قاعدة البيانات"; Flags: runhidden waituntilterminated

; 4. تشغيل البرنامج
Filename: "{app}\MJERP.exe"; Description: "{cm:LaunchProgram,MJERP}"; Flags: nowait postinstall skipifsilent