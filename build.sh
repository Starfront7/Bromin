#!/bin/sh
# Build di Linux. Perlu: mono-mcs, libmono-system-windows-forms4.0-cil, nsis
set -e
cd "$(dirname "$0")"
mcs -target:winexe -platform:x64 -win32icon:aset/bromin.ico -out:Bromin.exe \
  -r:System.Windows.Forms.dll -r:System.Drawing.dll \
  -r:lib/Microsoft.Web.WebView2.Core.dll -r:lib/Microsoft.Web.WebView2.WinForms.dll src/Program.cs
sed 's#\\#/#g' installer/setup.nsi > installer/setup-linux.nsi
# hanya path file yang diubah, registry tetap memakai backslash
sed -i '/Software\//s#/#\\#g; /\$[A-Z]*\//s#/#\\#g' installer/setup-linux.nsi
makensis -V2 installer/setup-linux.nsi
rm installer/setup-linux.nsi
