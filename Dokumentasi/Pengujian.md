# Pengujian Windows 1.2.0

Unity 6000.7.1f1 berhasil membuat aplikasi Windows x64. Kedua pemutaran otomatis mencapai KAMPANYE LULUS 25 tanpa kesalahan yang dilaporkan penguji.

| Sumber | Ukuran jendela yang diminta | Hasil |
|---|---|---|
| Ekstraksi ZIP | 1280 x 720 | Tamat |
| ZIP yang diekstrak ke folder terpisah | 1918 x 993 | Tamat |

## Cakupan

- Pratinjau audio tujuh tokoh awal dan tiga profil pada setiap halaman dari 24 halaman saksi.
- Simulasi 98 nomor kasus lama dari 3 sampai 100. Pemeriksaan meliputi batas nomor baru dan pengaturan ulang tahap penyelidikan sejak kasus kelima.
- Petunjuk, enam titik pencarian dan tombol lanjut pada setiap TKP dari studio sampai gedung arsip.
- Pemeriksaan semua objek lokasi kedua, jawaban keliru, tinjauan ulang serta pemulihan progres sebelum memilih jawaban benar.
- Validasi pemeran saat build mencegah orang yang ditahan kembali menjadi saksi. Aplikasi memeriksa keberadaan semua foto penyisiran sebelum dikemas.
- Jalur pembuka, studio dan semua kasus lanjutan hingga Harga Kebenaran. Penguji memicu kontrol dengan koordinat antarmuka. Simpanan uji berada di memori.
- Pemeriksaan hasil fungsi pemilihan akhir dengan lima contoh keputusan. Satu jalur utama dimainkan hingga layar tamat dalam setiap pemutaran.
- Mode dokumentasi menghasilkan 142 tangkapan layar. Contoh yang ditinjau mencakup [Bayu](GaleriBayu.png), [Sorong](Sorong.png), [Ambon](Ambon.png), [Medan](PromosiSumatra.png) dan [pemeriksaan terakhir](Pramudya.png).
- Seluruh 173 entri ZIP lulus pemeriksaan CRC. SHA-256 tercantum di catatan rilis.

## Gambar dan suara

Ikon aplikasi diperiksa dari sumber daya EXE. Pemeriksaan sampel meliputi posisi pangkat pada dua jenjang promosi, rute terakhir, serta pencarian barang di gerbong. Ada 144 klip tambahan di folder Dialog. Sampel rekaman ditinjau untuk jeda, perbedaan timbre dan kesesuaian teks. Masih ada variasi pengucapan. Keterangan Elsa pada kasus 16 tidak memiliki rekaman.

## Mengulang pengujian

Jalankan dari folder aplikasi melalui PowerShell. Pertahankan jendela aktif hingga aplikasi keluar.

~~~powershell
.\TurnBackCrime.exe -ujiKasus -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$PWD\uji.log" | Out-Null
Select-String -Path uji.log -Pattern "GALERI|LULUS|gagal|Exception|tidak ditemukan"
~~~

Gunakan -ujiLayar sebagai pengganti -ujiKasus untuk mengambil gambar. Pengujian ini tidak mencakup seluruh kombinasi jawaban, penilaian manusia atas semua ekspresi atau perangkat Windows lain.
