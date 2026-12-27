# Pengujian Windows 1.0.0

Unity 6000.7.1f1 berhasil membuat aplikasi Windows x64. Kedua pemutaran otomatis mencapai KAMPANYE LULUS 25 tanpa kesalahan yang dilaporkan penguji.

| Sumber | Ukuran jendela yang diminta | Hasil |
|---|---|---|
| Hasil build | 1280 x 720 | Tamat |
| ZIP yang diekstrak ke folder terpisah | 1920 x 1080 | Tamat |

## Cakupan

- Pratinjau audio tujuh tokoh awal dan tiga profil pada setiap halaman dari 24 halaman saksi.
- Simulasi 98 nomor kasus lama dari 3 sampai 100. Pemeriksaan meliputi batas nomor baru dan pengaturan ulang tahap penyelidikan sejak kasus kelima.
- Jalur pembuka, studio dan semua kasus lanjutan hingga Harga Kebenaran. Penguji memicu kontrol dengan koordinat antarmuka. Simpanan uji berada di memori.
- Pemeriksaan hasil fungsi pemilihan akhir dengan lima contoh keputusan. Satu jalur utama dimainkan hingga layar tamat dalam setiap pemutaran.
- Mode dokumentasi menghasilkan 86 tangkapan layar. Contoh yang ditinjau mencakup [Bayu](GaleriBayu.png), [Sorong](Sorong.png), [Ambon](Ambon.png), [Medan](PromosiSumatra.png) dan [pemeriksaan terakhir](Pramudya.png).
- Seluruh 173 entri ZIP lulus pemeriksaan CRC. SHA-256 tercantum di catatan rilis.

## Mengulang pengujian

Jalankan dari folder aplikasi melalui PowerShell. Pertahankan jendela aktif hingga aplikasi keluar.

~~~powershell
.\TurnBackCrime.exe -ujiKasus -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$PWD\uji.log" | Out-Null
Select-String -Path uji.log -Pattern "GALERI|LULUS|gagal|Exception|tidak ditemukan"
~~~

Gunakan -ujiLayar sebagai pengganti -ujiKasus untuk mengambil gambar. Pengujian ini tidak mencakup seluruh kombinasi jawaban, penilaian manusia atas semua ekspresi atau perangkat Windows lain.
