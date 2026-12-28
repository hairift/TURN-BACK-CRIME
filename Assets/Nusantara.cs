using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class Rekaman
{
    const int Peta=36, LokasiBaru=37, Dokter=38, Alibi=39, Vonis=40, PenutupWilayah=41, Tamat=42;
    sealed class Peristiwa
    {
        public string wilayah,nama,korban,pelaku,motif,temuan,petunjuk;
        public int tempat,wajahKorban,wajahPelaku,sebab,kunci;
        public Peristiwa(string teks)
        {
            var a=teks.Trim().Split('|');
            if(a.Length!=12 || Array.Exists(a,string.IsNullOrWhiteSpace)) throw new Exception("Naskah tidak lengkap "+teks);
            wilayah=a[0];nama=a[1];tempat=int.Parse(a[2]);wajahKorban=int.Parse(a[3]);wajahPelaku=int.Parse(a[4]);
            sebab=int.Parse(a[5]);kunci=int.Parse(a[6]);korban=a[7];pelaku=a[8];motif=a[9];temuan=a[10];petunjuk=a[11];
            if((uint)tempat>=16 || (uint)wajahKorban>=36 || (uint)wajahPelaku>=36 || (uint)sebab>=5 || (uint)kunci>=16 || wajahKorban==wajahPelaku)
                throw new Exception("Indeks ilustrasi keliru "+nama);
        }
    }
    public static void ValidasiKampanye(string[] baris)
    {
        var judulUnik=new HashSet<string>();
        if(baris.Length!=23) throw new Exception("Periksa jumlah kasus");
        var ditahan=new HashSet<string>{"Hendro","Damar"};
        for(int i=0;i<baris.Length;i++)
        {
            var perkara=new Peristiwa(baris[i]);
            if(!judulUnik.Add(perkara.nama)) throw new Exception("Judul berulang");
            if(!ditahan.Add(perkara.pelaku) || ditahan.Contains(pendamping[i,0]) || ditahan.Contains(pendamping[i,1]) || pendamping[i,0]==pendamping[i,1])
                throw new Exception("Pemeran berulang atau sudah ditahan di "+perkara.nama);
        }
    }
    Peristiwa[] daftar;
    Peristiwa Kini=>daftar[data.nomor-3];
    Texture2D jejakBaru,pulau;
    readonly string[] objek={"Amplop","Tiket","Kunci","Ponsel","Segel","Buku","Kamera","Diska","Kartu","Sepatu","Pin","Jam","Koper","Mikrofon","Uang","Peta"};
    readonly string[] sebab={"Benturan","Luka tusuk","Luka tembak","Jeratan","Keracunan"};
    readonly string[] luar={"Ditemukan memar di bagian kepala. Tidak ada luka tembus.","Luka sempit dengan tepi rata di dada.","Lubang kecil pada pakaian dan luka bulat di dada.","Ada bekas tekanan yang melingkari leher.","Tidak ditemukan cedera fisik yang mematikan."};
    readonly string[] dalamTubuh={"Dokter menemukan retak tulang tengkorak dan perdarahan di kepala.","Dokter menemukan saluran luka dari benda tajam dan perdarahan dalam.","Tim dokter menyerahkan proyektil kepada petugas balistik.","Dokter menyimpulkan korban kekurangan oksigen akibat tekanan tali pada leher.","Uji toksikologi mengonfirmasi zat beracun sebagai penyebab kematian."};
    readonly string[] saksi={"Siaran langsung menunjukkan orang ini di kota lain.","Kamera stasiun merekamnya sedang naik kereta di tempat lain.","Waktu pada rekaman bandara cocok dengan jam kejadian. Dua petugas mengenalinya."};
    readonly int[] batas={10,13,18,19,20,21,22,23,24,25};
    readonly Vector2[] titikWilayah={new Vector2(106.8f,-6.2f),new Vector2(106.1f,-6.1f),new Vector2(107.6f,-6.9f),new Vector2(110.4f,-7),new Vector2(109.34f,-.02f),new Vector2(131.25f,-.88f),new Vector2(119.41f,-5.14f),new Vector2(128.18f,-3.69f),new Vector2(98.67f,3.59f),new Vector2(106.8f,-6.2f)};
    int Wilayah=>Array.FindIndex(batas,x=>data.nomor<=x);
    // Acak urutan secara tetap agar posisi tidak berubah setelah memuat simpanan.
    int Urut(int garam,int batasAtas)=>new System.Random(data.nomor*779+garam*23+data.nomor*data.nomor*garam).Next(batasAtas);
    static int PosisiPelaku(int nomor)=>new System.Random(nomor*779+7*23+nomor*nomor*7).Next(3);
    int Jawaban=>PosisiPelaku(data.nomor);
    int BarangBenar=>Urut(31,3);
    int BendaBaru(int i)=>(Kini.kunci+((i-BarangBenar+3)%3)*(1+Urut(5,7)))%16;
    // Dua nama berikut adalah saksi yang bisa dikonfirmasi, berurutan dari kasus 3.
    static readonly string[,] pendamping={
        {"Aji","Ratri"},{"Melati","Harto"},{"Riko","Vina"},{"Bismo","Bagus"},
        {"Riko","Johan"},{"Juna","Anton"},{"Ganda","Berto"},{"Tari","Guntur"},
        {"Aji","Juna"},{"Anton","Idris"},{"Aditya","Ganda"},{"Johan","Tari"},
        {"Vina","Guntur"},{"Berto","Idris"},{"Aditya","Ratri"},{"Guntur","Anton"},
        {"Idris","Niko"},{"Bayu","Aditya"},{"Berto","Vina"},{"Aji","Sari"},
        {"Vina","Niko"},{"Sari","Ratri"},{"Aji","Niko"}
    };
    string NamaBaru(int i)=>i==Jawaban?Kini.pelaku:pendamping[data.nomor-3,(i+3-Jawaban)%3-1];
    void MulaiWilayah(int nomor)
    {
        data.lacak=data.catatanDokter=data.fotoLokasi=0;data.nomor=nomor;data.keping=Urut(12,2)==0?27:78; data.petak=data.medis=data.wawancara=data.gagal=0;
        data.orang=data.barang=-1; Pindah(Peta);
    }
    void SiapkanNusantara()
    {
        if(daftar!=null)return;
        var teks=Resources.Load<TextAsset>("Nusantara").text.Trim().Split('\n');
        ValidasiKampanye(teks);daftar=Array.ConvertAll(teks,t=>new Peristiwa(t));
        jejakBaru=Resources.Load<Texture2D>("Jejak");
        // Isi poligon pulau dari koordinat Natural Earth menggunakan garis pindai.
        pulau=new Texture2D(1080,420,TextureFormat.RGBA32,false);
        var piksel=new Color32[1080*420];
        var lintas=new List<int>();
        foreach(string s in Resources.Load<TextAsset>("Pulau").text.Trim().Split('\n'))
        {
            var titik=Array.ConvertAll(s.Trim().Split(' '),t=>{var v=t.Split(',');return new Vector2Int(int.Parse(v[0]),int.Parse(v[1]));});
            for(int y=0;y<420;y++)
            {
                lintas.Clear();
                for(int i=1;i<titik.Length;i++)
                {
                    var a=titik[i-1];var b=titik[i];
                    if((a.y>y)!=(b.y>y)) lintas.Add(a.x+(b.x-a.x)*(y-a.y)/(b.y-a.y));
                }
                lintas.Sort();
                for(int j=1;j<lintas.Count;j+=2)
                    for(int x=Math.Max(0,lintas[j-1]);x<=Math.Min(1079,lintas[j]);x++)
                        piksel[1080*y+x]=new Color32(61,(byte)(130+y/9),163,255);
            }
        }
        pulau.SetPixels32(piksel);pulau.Apply(false,true);
    }
    Texture2D rupiah;
    void Sel(Texture2D gambar,int nomor,Rect r,int sisi=4)
    {
        if(gambar==jejakBaru)
        {
            int x=nomor%sisi,y=nomor/sisi,bagian=sisi/4;
            if(x/bagian==2 && y/bagian==3)
            {
                if(!rupiah) rupiah=Resources.Load<Texture2D>("Rupiah");
                gambar=rupiah;nomor=(y%bagian)*bagian+x%bagian;sisi=bagian;
            }
        }
        float d=1f/sisi;
        GUI.DrawTextureWithTexCoords(r,gambar,new Rect((nomor%sisi)*d+.002f,1-((nomor/sisi)+1)*d+.002f,d-.004f,d-.004f));
    }
    void Kepala(string nama)
    {
        Tulis(new Rect(47,9,830,76),nama.ToUpperInvariant(),41,putih);
        Tulis(new Rect(859,15,300,60),"LEVEL "+(1+data.poin/300)+"     •     "+data.poin+" XP",23,emas,true);
    }
    void PetaKasus()
    {
        Latar(meja,.86f); Kepala(Kini.nama);
        Bingkai(new Rect(48,91,1180,422),tinta,baja);
        Titik(new Rect(55,97,1165,408));
        GUI.DrawTexture(new Rect(94,97,1080,420),pulau);
        int w=Wilayah;
        for(int i=0;i<=w;i++)
        {
            var t=titikWilayah[i];
            float x=94+22*(t.x-94),y=517-22*(t.y+12);
            if(i==w && i>0)
            {
                var a=titikWilayah[i-1];
                var awal=new Vector2(94+22*(a.x-94),517-22*(a.y+12));
                var akhir=new Vector2(x,y);
                float jarak=Vector2.Distance(awal,akhir);
                for(float p=14;p<jarak-20;p+=12)
                {
                    var titik=Vector2.Lerp(awal,akhir,p/jarak);
                    titik.y-=Mathf.Min(42,jarak*.13f)*Mathf.Sin(Mathf.PI*p/jarak);
                    Kotak(new Rect(titik.x-2,titik.y-2,4,4),emas,2);
                }
            }
            Kotak(new Rect(x-6,y-6,12,12),putih,6);
            if(i==w)
            {
                float r=15+3*Mathf.Sin(Waktu*4);
                Bingkai(new Rect(x-r,y-r,2*r,2*r),emas,putih,r);
            }
        }
        Tulis(new Rect(73,107,480,56),Kini.wilayah.ToUpperInvariant(),27,emas);
        PotretKorban(new Rect(51,536,137,137));
        Tulis(new Rect(215,532,650,52),"KORBAN     •     "+Kini.korban.ToUpperInvariant(),26,emas);
        string petunjuk=data.nomor==3?"cap gudang pada amplop Damar":daftar[data.nomor-4].petunjuk;
        Tulis(new Rect(215,580,626,105),"Jejak sebelumnya, "+petunjuk+". Periksa lokasi dan cari jejak di foto.",23,putih,false,true);
        if(Tombol(new Rect(900,576,303,74),"MENUJU TKP")) Pindah(ArahanTim);
    }
    string CatatanBenda(int i)
    {
        if(i==BarangBenar) return Kini.temuan+".";
        return (i+1)%3==BarangBenar?"Pemiliknya sudah menyerahkan benda ini kemarin. Ada tanda terima yang sah.":"Benda milik "+Kini.korban+". Lab tidak menemukan jejak orang lain.";
    }
    void PemeriksaanMedis()
    {
        Latar(latar[4],.73f);Kepala("Autopsi     •     "+Kini.korban);
        Bingkai(new Rect(46,103,408,428),tinta,putih);
        PotretKorban(new Rect(55,112,390,372));
        Tulis(new Rect(50,483,400,46),"FOTO IDENTITAS",22,emas,true);
        for(int i=0;i<2;i++)
        {
            var r=new Rect(481,104+i*188,741,168);
            bool buka=(data.medis&(1<<i))!=0;
            Bingkai(r,tinta,buka?hijau:Sorot(r)?putih:baja);
            Tulis(new Rect(505,r.y+7,680,49),i==0?"PEMERIKSAAN LUAR":"LAPORAN DOKTER",25,emas);
            Tulis(new Rect(505,r.y+52,677,103),buka?(i==0?luar:dalamTubuh)[Kini.sebab]:"Buka hasil pemeriksaan",24,putih,false,true);
            if(!buka && Klik(r)) {data.medis|=1<<i;Simpan();}
        }
        Tulis(new Rect(482,461,742,99),pesan==""?"Cocokkan kedua temuan dengan penyebab kematian.":pesan,23,putih,false,true);
        if(data.medis!=3)return;
        for(int i=0;i<5;i++)
            if(Tombol(new Rect(47+239*i,591,226,71),sebab[i].ToUpperInvariant(),false))
            {
                if(i==Kini.sebab){if(data.lacak==15 || data.wawancara!=0)Pindah(Alibi);else KeLokasi(data.nomor);return;}
                SalahBaru("Baca ulang laporan dokter. Apa yang menjelaskan cedera utama?");
            }
    }
    void SalahBaru(string alasan)
    {
        pesan=alasan; data.gagal++; Simpan();
    }
    // Bandingkan pernyataan dengan rekaman atau catatan independen, bukan sekadar motif.
    readonly string[] pembanding={
        "Pukul 05.07 kamera truk merekam Gilang keluar membawa salinan manifes. Laras diserang tujuh menit setelah pukul lima.",
        "Kamera peron memperlihatkan Lini menutup gerendel sesudah peluit. Sidik jarinya tertinggal pada tiket kedua.",
        "Harto terdaftar sebagai teknisi, bukan tamu. Rekaman lift justru memperlihatkan ia keluar di lantai sebelas membawa tas alat.",
        "Pelayan mengenali Rita saat ia kembali lewat pintu pegawai. Kamera merekam tangannya menggeser baki Yunan.",
        "Kunci kantor dicatat atas nama Bismo. Kamera pintu memperlihatkan jas dengan pengait rusak pukul delapan pagi.",
        "Petugas mengenali Riko di lobi. Nomor kartu yang membuka pintu servis sama dengan kartu yang dijahit di rompinya.",
        "Saluran kedua tetap aktif saat siaran putus. Suara Dewi terdengar memberi perintah langsung di ruang pemancar.",
        "Kamera brankas menunjukkan Bagus membuka kantor dengan kunci cadangan. Ia keluar membawa buku induk yang lebih tipis.",
        "Kereta sudah melewati halte lama saat kamera peron merekam Melati kembali membawa koper bersekat kuning.",
        "Kamera di haluan merekam Juna mengejar Mimi sampai ke pagar. Jamnya cocok dengan cap karcis terakhir.",
        "Cermin di pintu loker memantulkan Roni di dalam bengkel. Ia juga menandatangani kartu lembur terakhir.",
        "Pantulan di kaca vila memperlihatkan Saras di dalam kebun saat Tiara menekan tombol kamera.",
        "Johan mengambil kunci rumah kaca pagi ini. Bel pintu vila merekam wajahnya saat kunci dikembalikan.",
        "Suara Elsa masuk tepat setelah Wawan menyebut angka audit. Jadwal penyunting yang tersimpan belum pernah diubah.",
        "Mesin fotokopi kantor mencatat kode Ganda saat mencetak surat. Kamera memperlihatkan dia menempelkan tanda tangan.",
        "Foto dari balkon diambil hari ini. Di jendela rumah Darma terlihat Tari membawa map berisi dua akta.",
        "Kamera ruang koleksi merekam Guntur tersandung saat meninggalkan peti. Solnya robek di ambang pintu bagian dalam.",
        "Kamera pos menyorot Anton memotong segel di antara peti. Pengiriman bantuan sudah menyeberang saat itu.",
        "Ponsel Marta menangkap wajah Idris di tangga dermaga. Koordinat kapal menempatkannya tepat di lokasi jatuh.",
        "Kasir merekam Aditya membuka kios lagi untuk mengambil dompet. Ia belum pulang saat Safira memesan minum.",
        "Kartu akses Berto terbaca dua kali di ruang rias. Kamera memperlihatkan dia baru kembali saat penonton bertepuk tangan.",
        "Vina memakai nama tamu lama. Koki mengenalinya dan tulisan di bon cocok dengan contoh dari buku tamu.",
        "Rekaman di ruang proyeksi memperlihatkan Pramudya menandatangani risalah di depan Raditya sebelum rak arsip dibuka."
    };
    void UjiOrang()
    {
        bool akhir=tahap==Vonis;
        Latar(akhir?meja:kantor,.71f); Kepala(akhir?"Hubungkan pelaku dengan bukti":"Periksa alibi");
        for(int i=0;i<3;i++)
        {
            var r=new Rect(53+396*i,97,374,299);
            Bingkai(r,tinta,data.orang==i?emas:Sorot(r)?putih:baja);
            int sikap=akhir && data.orang==i?3:(data.wawancara&(1<<i))!=0?(i==Jawaban?4:5):Sorot(r)?1:0;
            Reaksi(NamaBaru(i),sikap,new Rect(r.x+65,104,244,244));
            Tulis(new Rect(r.x,350,374,40),NamaBaru(i),24,putih,true);
            if(!akhir && (data.wawancara&(1<<i))!=0) Centang(r.xMax-20,123);
            if(Klik(r)) {data.orang=i;pesan="";if(!akhir){Pindah(PemeriksaanSaksi);return;}Simpan();}
        }
        int orang=data.orang;
        if(!akhir)
        {
            Bingkai(new Rect(49,417,1177,142),tinta,baja);
            Tulis(new Rect(73,420,1120,137),data.wawancara==7?"Semua keterangan sudah dicatat. Pilih potret untuk mengulang pertanyaan.":"Pilih orang yang akan diperiksa.",24,putih,false,true);
            if(data.wawancara==7 && Tombol(new Rect(850,593,377,67),"SUSUN KESIMPULAN"))
            {data.orang=-1;Pindah(Vonis);}
            return;
        }
        for(int i=0;i<3;i++)
        {
            var r=new Rect(53+396*i,409,374,93);
            Bingkai(r,tinta,data.barang==i?emas:Sorot(r)?putih:baja);
            Sel(jejakBaru,BendaBaru(i),new Rect(r.x+7,416,79,79));
            Tulis(new Rect(r.x+108,417,251,75),objek[BendaBaru(i)],25,putih);
            if(Klik(r)) {data.barang=i;pesan="";Simpan();}
        }
        Tulis(new Rect(57,506,1140,99),pesan!=""?pesan:data.barang<0?"Pilih orang dan barang yang menghubungkannya dengan kematian korban.":CatatanBenda(data.barang),22,putih,false,true);
        if(Tombol(new Rect(53,612,254,65),"ALIBI",false)) {Pindah(Alibi);return;}
        if(Tombol(new Rect(323,612,303,65),"LAPORAN AUTOPSI",false)) {Pindah(Dokter);return;}
        if(!Tombol(new Rect(885,612,337,65),"AJUKAN BUKTI"))return;
        if(orang<0 || data.barang<0) {pesan="Lengkapi kedua pilihan.";return;}
        if(orang!=Jawaban || data.barang!=BarangBenar) {SalahBaru("Alibi atau barang yang dipilih tidak mendukung tuduhan. Periksa lagi.");return;}
        data.poin+=Math.Max(20,100-data.gagal*10); Tangkap(data.nomor);
    }
    readonly string[] keputusan={"LINDUNGI SAKSI","BUKA ARSIP","TELUSURI DANA"};
    readonly string[] judulAkhir={"Para saksi pulang","Milik publik","Dana kembali","Sidang terbuka","Tiga jalur keadilan"};
    readonly string[] akhirCerita={
        "Kesaksian warga menguatkan dakwaan. Mereka kembali ke rumah dengan identitas terlindungi. Sebagian dana belum ditemukan.",
        "Redaksi menerbitkan arsip yang sudah disunting untuk melindungi identitas pribadi. Warga kini dapat memeriksa kontrak di daerahnya.",
        "Dana sitaan dikembalikan ke proyek pesisir melalui pengawasan publik. Penelusuran pemesan sejumlah serangan masih berlangsung.",
        "Saksi dan bukti keuangan bertemu dalam sidang terbuka. Keluarga korban membacakan nama mereka satu per satu.",
        "Saksi mendapat perlindungan, warga memperoleh arsip dan dana kembali ke pesisir. Di meja Arga, foto Rizky kembali berdiri di samping kartu persnya."
    };
    public static int PilihAkhir(int mandat,int poin)
    {
        int a=mandat%100,b=mandat/100%100,c=mandat/10000;
        if(a>=3 && b>=3 && c>=3 && poin>=1850) return 4;
        if(a>Math.Max(b,c)) return 0;
        if(b>Math.Max(a,c)) return 1;
        if(c>Math.Max(a,b)) return 2;
        return 3;
    }
    readonly string[] penghubung={
        "Tiket di balik manifes itu masih berlaku. Kereta Yusuf Ranu berangkat dalam dua puluh menit. Arga menghubungi kepala stasiun.",
        "Kartu tamu atas nama Yusuf membuka lantai sebelas. Pengelola gedung bersikeras lift mereka hanya sampai lantai sepuluh.",
        "Pada surat panggilan Anisa, satu nama diberi garis bawah. Yunan akan membawa daftar penyewa ke pengadilan besok pagi.",
        "Panitera mengembalikan barang Yunan. Di balik pin tertulis nomor 71. Agus, penjaga daftar anggota, meminta bertemu malam ini.",
        "Bismo sudah memesan kamar di Senen. Ketika Nadira menelepon hotel, resepsionis menyebut nama Ajeng lalu sambungan terputus.",
        "Pesan terakhir Ajeng masuk ke kotak suara radio di muara. Kamal berjanji memutarnya saat siaran tengah malam.",
        "Di belakang denah Kamal tertulis enam angka. Yanti mengenalinya sebagai kombinasi brankas tempat ia menyimpan buku asli.",
        "Di lembar terakhir buku Yanti ada tiket ke Rangkas. Darto, pemilik lahan terakhir, sudah menunggu di gerbong belakang.",
        "Tiket feri di koper itu sudah dipakai dua kali. Mimi di Merak menawarkan salinan daftar penumpang sebelum kapal berikutnya berangkat.",
        "Pada jadwal jaga ada paraf Dedi dari Cilegon. Ia mengirim satu pesan singkat. Sebelas orang bekerja malam itu, tapi hanya satu yang dibayar.",
        "Resi kamera Dedi belum ditebus. Teknisi di Bogor memberi tahu bahwa Tiara sudah meminta salinan isi kartu memori.",
        "Nadira memperbesar foto vila sampai nomor pagarnya terbaca. Eka tinggal di sana. Kemarin ia baru mengubah wasiat.",
        "Tepat pukul delapan radio Eka menyala sendiri. Wawan sedang membacakan laporan audit ketika suaranya mendadak diganti musik.",
        "Buku bank dari studio mencatat pembayaran atas nama Rani. Ia membantah pernah meminjam uang dan menyimpan bukti cetaknya.",
        "Surat untuk Rani ditandatangani Darma. Ia meminta tim datang ke Cirebon tanpa membawa berkas asli. Ada dua akta dengan nomor sama.",
        "Nama pembeli tercetak di belakang foto galeri. Mirah sedang memeriksa koleksinya sebelum barang dikirim dari Semarang.",
        "Surat jalan menunjukkan dua peti menuju Pontianak. Hanya satu yang tercatat tiba. Maya Sari mengirim foto peti kedua.",
        "Saat foto Maya diperbesar, ada kapal lain di luar garis tambat. Marta di Sorong mengenali tangga birunya.",
        "Uang dari kapal itu mengalir ke kios kecil di Makassar. Kasirnya, Safira, mencatat nomor seri setiap lembar yang ia terima.",
        "Satu pembayaran dikirim ke penyelenggara konser di Ambon. Selina menolak menandatangani kontrak baru sebelum bertemu penyidik.",
        "Gantungan kunci dari ruang rias membawa tim ke Medan. Daniel menginap di sana, tetapi nama yang tercatat sudah lama tidak dipakai.",
        "Di dalam amplop Daniel ada pesan untuk Raditya. Buka ruang di balik rak terakhir. Bawa kontrak pertama Rizky.",
        "Kontrak P-17 kembali ke meja penyidik. Kali ini berkasnya lengkap, dari rekaman helm di kos Rizky sampai video di ruang proyeksi."
    };
    void TutupNasional()
    {
        bool tamat=tahap==Tamat;
        Latar(meja,.64f);
        Kepala(tamat?judulAkhir[data.putusan]:Kini.nama);
        if(tamat) Tokoh(0,5,true,true);
        else
        {
            MuatLokasiKedua();
            Bingkai(new Rect(52,151,395,306),putih,putih,6);
            GUI.DrawTexture(new Rect(61,160,377,213),lokasiKedua);
            Tulis(new Rect(63,375,373,77),Narasi[0].ToUpperInvariant(),25,tinta,true);
            Kotak(new Rect(204,140,92,24),emas,2);
        }
        Bingkai(new Rect(469,117,742,399),tinta,baja);
        Tulis(new Rect(496,141,689,68),tamat?"LINGKAR HITAM     •     25 KASUS":(data.nomor==25?"BERKAS LENGKAP":"JEJAK BERIKUTNYA"),32,emas);
        string hasil=tamat?"Presiden fiktif Pramudya beserta pengurus Lingkar Hitam menghadapi proses hukum. "+akhirCerita[data.putusan]:
            penghubung[data.nomor-3];
        Tulis(new Rect(496,215,675,266),hasil,26,putih,false,true);
        if(tamat)
        {
            Tulis(new Rect(484,522,680,64),"TAMAT     •     "+(data.putusan+1)+" DARI 5 AKHIR",26,emas);
            if(Tombol(new Rect(856,607,347,66),"MENU UTAMA")) Pindah(5);
            return;
        }
        if(data.nomor!=batas[Wilayah])
        {
            if(Tombol(new Rect(850,589,355,73),"KASUS BERIKUTNYA")) MulaiWilayah(data.nomor+1);
            return;
        }
        Tulis(new Rect(60,514,1148,65),"Pilih prioritas wilayah. Sepuluh keputusan menentukan akhir cerita.",23,putih,true,true);
        for(int i=0;i<3;i++)
            if(Tombol(new Rect(58+i*394,594,371,70),keputusan[i]))
            {
                data.mandat+=i==0?1:i==1?100:10000;
                if(data.nomor==25) {data.putusan=PilihAkhir(data.mandat,data.poin);Pindah(Tamat);}
                else MulaiWilayah(data.nomor+1);
                return;
            }
    }
    void Kampanye()
    {
        SiapkanNusantara();
        switch(tahap)
        {
            case Telusuri:Jelajah();break;
            case Tertangkap:Penahanan();break;
            case ArahanTim:AdeganTim(false);break;
            case MejaDokter:PeriksaKorban(PemeriksaanAktif(),Dokter);break;
            case PemeriksaanSaksi:PeriksaLangsung();break;
            case Analisis:AnalisisBarang();break;
            case Peta:PetaKasus();break;
            case FotoLanjutan:case LokasiBaru:CariDiFoto(FotoAktif(),false);break;
            case Dokter:PemeriksaanMedis();break;
            case Alibi:case Vonis:UjiOrang();break;
            case PenutupWilayah:case Tamat:TutupNasional();break;
        }
    }
}
