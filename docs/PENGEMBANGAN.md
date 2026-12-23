# Pengembangan

Bahasa: C# (Windows Forms) dengan WebView2.

## Struktur
- `src/Program.cs` : seluruh kode aplikasi
- `src/Bromin.csproj` : proyek untuk .NET SDK
- `aset/` : logo dan ikon
- `lib/` : DLL WebView2 dari Microsoft (tunduk pada lisensi Microsoft)
- `installer/` : script NSIS dan installer jadi

## Bagian kode
- `Start()` : menyiapkan WebView2 dan folder profil (`%LOCALAPPDATA%\BrowserMini`)
- `Go()` : membuka alamat, menambahkan `http://` bila perlu
- `Add()` : menambah tombol di toolbar
- `FocusAddress()` : aksi Ctrl+L

Menambah tombol cepat, contoh: `Add("Proyek", () => Go("localhost/proyek/"));`

## Build
- Windows: pasang .NET 10 SDK, lalu `dotnet run --project src`
- Linux: `sh build.sh` (cara installer yang disertakan dibuat)

## Ide pengembangan
Pencarian dari kolom alamat, bookmark, tab, mode gelap.
