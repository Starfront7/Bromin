Name "Bromin"
Icon "..\aset\bromin.ico"
UninstallIcon "..\aset\bromin.ico"
OutFile "Bromin-Setup.exe"
InstallDir "$LOCALAPPDATA\Programs\Bromin"
RequestExecutionLevel user
Page instfiles
UninstPage uninstConfirm
UninstPage instfiles
Section
  SetOutPath $INSTDIR
  ; bersihkan Browser Mini lama
  Delete "$DESKTOP\Browser Mini.lnk"
  Delete "$SMPROGRAMS\Browser Mini.lnk"
  Delete "$LOCALAPPDATA\Programs\BrowserMini\*.exe"
  Delete "$LOCALAPPDATA\Programs\BrowserMini\*.dll"
  RMDir "$LOCALAPPDATA\Programs\BrowserMini"
  DeleteRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\BrowserMini"
  File ..\Bromin.exe
  File ..\lib\Microsoft.Web.WebView2.Core.dll
  File ..\lib\Microsoft.Web.WebView2.WinForms.dll
  File ..\lib\WebView2Loader.dll
  CreateShortcut "$DESKTOP\Bromin.lnk" "$INSTDIR\Bromin.exe"
  CreateShortcut "$SMPROGRAMS\Bromin.lnk" "$INSTDIR\Bromin.exe"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\Bromin" "DisplayName" "Bromin"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\Bromin" "UninstallString" '"$INSTDIR\Uninstall.exe"'
SectionEnd
Section Uninstall
  Delete "$DESKTOP\Bromin.lnk"
  Delete "$SMPROGRAMS\Bromin.lnk"
  Delete "$INSTDIR\*.exe"
  Delete "$INSTDIR\*.dll"
  RMDir "$INSTDIR"
  DeleteRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\Bromin"
SectionEnd
