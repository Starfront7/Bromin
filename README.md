<div align="center">

<img src="aset/logo.png" width="120" alt="Logo Bromin">

# $\color{#2E8B57}{\textsf{Bromin}}$

Browser kecil buat cek website localhost dan phpMyAdmin

</div>

## $\color{#2E8B57}{\textsf{Tentang}}$

Bromin dibuat buat yang sering buka localhost tapi malas buka browser besar. Isinya cuma yang perlu saja.

## $\color{#1F6FEB}{\textsf{Fitur}}$

- Tombol langsung ke localhost dan phpMyAdmin
- Ctrl+L buat pilih kolom alamat
- Tombol maju, mundur, dan muat ulang
- Link tab baru dibuka di jendela yang sama
- Login tetap tersimpan

## $\color{#D4A017}{\textsf{Pemakaian RAM}}$

| Browser | RAM |
|---|---|
| Bromin | sekitar 82 MB |
| Google Chrome | 193,4 MB |

Di laptop yang dipakai buat tes, Bromin lebih hemat sekitar 57%. Ini cuma sekali ukur, dan halaman serta jumlah tab Chrome waktu diukur tidak dicatat, jadi di komputer lain hasilnya bisa beda.

![Perbandingan](docs/perbandingan.png)

## $\color{#C0392B}{\textsf{Cara pakai}}$

1. Jalankan `installer/Bromin-Setup.exe`. Kalau muncul peringatan biru, klik **More info** lalu **Run anyway**.
2. Nyalakan Apache dan MySQL di XAMPP.
3. Buka Bromin. Kalau port bukan 80, ketik misalnya `localhost:8080/phpmyadmin`.


Butuh Microsoft Edge WebView2 Runtime, biasanya sudah ada di Windows 10/11.

***Sekarang sudah tersedia Versi rustnya silahkan cek kembali (installer/Bromin-Rust.exe)***
## $\color{#8E44AD}{\textsf{Mau ikut kembangkan?}}$

Pasang .NET 10 SDK, lalu jalankan:

```
dotnet run --project src
```

Penjelasan kodenya ada di [docs/PENGEMBANGAN.md](docs/PENGEMBANGAN.md).
