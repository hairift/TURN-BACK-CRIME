# Pengujian kampanye Windows

Unity 6000.7.1f1 membangun prarilis Windows x64. Versi 0.4.0 menjalani uji tombol otomatis di 800 × 450 dari galeri dan pembuka hingga akhir kampanye. Hasil diperiksa melalui penanda kelulusan dua kasus pertama, 98 nomor dan judul lanjutan secara berurutan serta penanda KAMPANYE LULUS 100. Log diperiksa untuk kesalahan dan pengecualian.

- Kasus 3 hingga 100 melewati peta, arahan dua penyidik, pengumpulan tiga benda, salah satu dari empat jenis analisis, titik pemeriksaan dokter, dua pembacaan temuan medis, tiga penilaian alibi dan pemilihan pelaku beserta barang bukti.
- Setiap kelipatan sepuluh menguji jawaban autopsi dan alibi keliru. Setiap kelipatan lima menguji simpanan dalam memori dan tuduhan salah.
- Uji memilih prioritas wilayah bergiliran dan mencapai Tiga Jalur Keadilan. Empat akhir lain diperiksa melalui fungsi pemilihan akhir. Keempatnya belum ditamatkan manual.
- Pengujian menggunakan koordinat kontrol serta jawaban data permainan. Kelulusan tidak mengukur mutu cerita, kesulitan teka-teki, keakuratan medis atau penilaian manusia atas dialog.
- Pemeriksaan audio mendekode 36 MP3 mono 24 kHz dan membandingkan berkas pengganti dengan versi sebelumnya. Semua dialog tiga pemeran utama sudah berubah.

## Catatan dua kasus pembuka dari versi sebelumnya

| Lebar | Tinggi | Hasil |
|---:|---:|---|
| 1280 | 720 | Lulus |
| 1366 | 768 | Lulus |
| 1920 | 1080 | Lulus |

Uji memanggil kontrol pada koordinat acuan saat antarmuka digambar. Sebelum memulai kasus, uji memilih tujuh tokoh di galeri, memeriksa nomor klip, pemutaran, peredaman musik dan penghentian suara. Uji juga mengulang panggilan pembuka lalu memeriksa waktu putar. Setelah itu uji menemukan enam benda, memperbaiki jam, menguji dua jawaban alibi keliru, membuka kesaksian, mencari 12 temuan di empat lokasi, menanyakan delapan topik, memeriksa laboratorium, menyusun kronologi, membuka arsip, menolak tuduhan keliru, dan mencapai penutup. Uji menyimpan JSON di memori lalu memuat ulang enam temuan tambahan. Progres pemain tidak dipakai.

Pembuatan aplikasi memeriksa ukuran tujuh lembar ekspresi, pergantian hari, ketiga jawaban alibi dan seluruh 31 nilai koreksi waktu. Unity memeriksa jumlah baris, ketersediaan dan durasi klip. Seluruh 36 MP3 mono 24 kHz berhasil didekode. Durasi total 163,8 detik. Puncak amplitudo tertinggi 0,826 dari skala penuh 1. Uji layar merekam 80 keadaan pada resolusi 1280 × 720. Pengujian otomatis tidak menilai kewajaran intonasi.

## Pemeriksaan korban

Rizky memiliki tiga titik di foto dan empat di ruang autopsi. Pengujian memulihkan dua temuan setelah data diserialisasi, mencoba dua sebab kematian keliru, memilih benturan benda tumpul, lalu membuka ulang laporan dari berkas.

Bagas memiliki empat titik di studio dan tiga di ruang autopsi. Pengujian mencoba benturan, memilih luka tembak, menolak bukti salah dan mencocokkan gambar untuk tiga alibi, memulihkan laporan, membuka ulang arsip balistik, menguji salah tuduh dan bukti motif yang belum cukup, lalu menutup kasus dengan hasil balistik.

Pemeriksaan impor menjaga rasio foto dan kisi ekspresi. Pemeriksaan proyek Unity dijalankan setelah impor. Uji otomatis memakai koordinat dalam game dan simpanan di memori. Uji ini tidak menggantikan pemeriksaan berkas simpanan antarsesi atau ketepatan medis.

## Ulangi uji

Jalankan satu per satu dan tunggu proses selesai. Periksa penanda UJI KASUS LULUS, UJI STUDIO LULUS dan KAMPANYE LULUS 100 dalam log serta pastikan tidak ada kesalahan atau pengecualian.

~~~powershell
& .\Hasil\Windows\TurnBackCrime.exe -ujiKasus -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$pwd\alur.log"
& .\Hasil\Windows\TurnBackCrime.exe -ujiLayar -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$pwd\layar.log"
~~~

Mode uji layar menyimpan gambar dalam direktori data aplikasi. Pindahkan semua gambar uji ke dokumentasi sebelum mengemas ZIP.

Uji Laras mencakup empat titik TKP dan tiga titik autopsi. Uji Yusuf memeriksa empat titik di setiap gambar. Mulai kasus 5, empat titik memakai satu ruang dokter dengan kartu foto sesuai identitas korban. Pengujian mengeklik pusat setiap bidang. Kecocokan detail artistik tetap memerlukan tinjauan visual.

## Uji manual yang masih diperlukan

- [ ] Gunakan tetikus fisik pada ukuran layar laptop berbeda. Uji penggeser, tepi area klik, tombol Esc dan jeda.
- [ ] Buka tiap ekspresi di galeri dan tinjau perpindahan suara saat dialog dilewati.
- [ ] Tutup dan buka ulang proses setelah simpan manual. Uji konfirmasi penggantian slot.
- [ ] Dengarkan setiap kalimat dan tinjau pelafalan, tempo serta keseimbangan musik.
