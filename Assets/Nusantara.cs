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
        if(baris.Length!=98) throw new Exception("Periksa jumlah kasus");
        foreach(var s in baris) if(!judulUnik.Add(new Peristiwa(s).nama)) throw new Exception("Judul berulang");
    }
    Peristiwa[] daftar;
    Peristiwa Kini=>daftar[data.nomor-3];
    Texture2D warga,lokasiBaru,jejakBaru,pulau;
    readonly string[] objek={"Amplop","Tiket","Kunci","Ponsel","Segel","Buku","Kamera","Diska","Kartu","Sepatu","Pin","Jam","Koper","Mikrofon","Uang","Peta"};
    readonly string[] sebab={"Benturan","Luka tusuk","Luka tembak","Jeratan","Keracunan"};
    readonly string[] luar={"Memar luas di pelipis. Tidak ada luka tembus.","Luka sempit dengan tepi rata di dada.","Lubang kecil pada pakaian dan luka bulat di dada.","Ada bekas tekanan yang melingkari leher.","Tidak ditemukan cedera fisik yang mematikan."};
    readonly string[] dalamTubuh={"Dokter menemukan retak tulang tengkorak dan perdarahan di kepala.","Dokter menemukan saluran luka dari benda tajam dan perdarahan dalam.","Tim dokter menyerahkan proyektil kepada petugas balistik.","Dokter menyimpulkan korban kekurangan oksigen akibat tekanan tali pada leher.","Uji toksikologi mengonfirmasi zat beracun sebagai penyebab kematian."};
    readonly string[] alibi={"Saya sudah pergi sebelum kejadian.","Saya di luar kota semalaman.","Saya tidak masuk ke sini hari ini."};
    readonly string[] saksi={"Siaran langsung menunjukkan orang ini di kota lain.","Kamera stasiun merekamnya sedang naik kereta di tempat lain.","Dua petugas merekam pemeriksaan identitasnya di bandara."};
    readonly string[] pria={"Andi","Hamdan","Paul","Bima","Hendra","Joni","Tommy","Imam","Firman","Omar","Yanto","Tono","Pandu","Arman","Sandy","Rian","Geri","Erik"};
    readonly string[] wanita={"Mega","Ade","Niken","Sinta","Salsa","Aini","Tia","Dinda","Yati","Sarah","Tari","Sari","Dewi","Nuri","Rina","Lusi","Alin","Naomi"};
    readonly string[] marga={"Pradana","Anggara","Mahesa","Santoso","Raharja","Wibawa","Utama","Sanjaya","Kurnia","Wijaya","Cahya","Saputra","Asmara","Baskara","Ananta"};
    readonly int[] batas={10,18,26,34,44,52,60,66,72,78,90,100};
    readonly Vector2[] titikWilayah={new Vector2(106.8f,-6.2f),new Vector2(107.6f,-6.9f),new Vector2(110.4f,-7.7f),new Vector2(112.7f,-7.4f),new Vector2(114,0),new Vector2(137,-4),new Vector2(121,-2),new Vector2(115.2f,-8.4f),new Vector2(120,-8.6f),new Vector2(128.2f,-3.5f),new Vector2(101,0),new Vector2(106.8f,-6.2f)};
    int Wilayah=>Array.FindIndex(batas,x=>data.nomor<=x);
    // Acak urutan secara tetap agar posisi tidak berubah setelah memuat simpanan.
    int Urut(int garam,int batasAtas)=>new System.Random(data.nomor*779+garam*23+data.nomor*data.nomor*garam).Next(batasAtas);
    int Jawaban=>Urut(7,3);
    int BarangBenar=>Urut(31,3);
    int BendaBaru(int i)=>(Kini.kunci+((i-BarangBenar+3)%3)*(1+Urut(5,7)))%16;
    int WajahBaru(int i)
    {
        if(i==Jawaban) return Kini.wajahPelaku;
        if(data.nomor==3) return (i+3-Jawaban)%3==1?34:14;
        int n=(Urut(4,36)+i*10)%36;
        while(n==Kini.wajahPelaku || n==Kini.wajahKorban) n=(n+1)%36;
        return n;
    }
    string NamaBaru(int i)
    {
        if(i==Jawaban) return Kini.pelaku;
        int n=WajahBaru(i);
        if(data.nomor==3) return n==34?"Aji":"Ratri";
        string nama=(n<18?wanita:pria)[n%18];
        if(nama==Kini.pelaku || nama==Kini.korban || i==2) nama+=" "+marga[(data.nomor+i*4)%marga.Length];
        return nama;
    }
    void MulaiWilayah(int nomor)
    {
        data.nomor=nomor;data.keping=Urut(12,2)==0?27:78; data.petak=data.medis=data.wawancara=data.gagal=0;
        data.orang=data.barang=-1; Pindah(Peta);
    }
    void SiapkanNusantara()
    {
        if(daftar!=null)return;
        var teks=Resources.Load<TextAsset>("Nusantara").text.Trim().Split('\n');
        ValidasiKampanye(teks);daftar=Array.ConvertAll(teks,t=>new Peristiwa(t));
        warga=Resources.Load<Texture2D>("Warga");lokasiBaru=Resources.Load<Texture2D>("Lokasi");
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
    void Sel(Texture2D gambar,int nomor,Rect r,int sisi=4)
    {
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
            if(i>0)
            {
                var a=titikWilayah[i-1];
                Garis(94+22*(a.x-94),517-22*(a.y+12),x,y,2,redup);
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
        Tulis(new Rect(215,580,626,105),"Jejak sebelumnya, "+petunjuk+". Periksa lokasi dan cari tiga barang bukti.",23,putih,false,true);
        if(Tombol(new Rect(900,576,303,74),"MENUJU TKP")) Pindah(LokasiBaru);
    }
    Rect Letak(int i)
    {
        int kolom=(i+Urut(9,3))%3;
        return new Rect(64+kolom*225+Urut(i+3,100),154+Urut(i+10,381),88,88);
    }
    void OlahLokasi()
    {
        Latar(meja,.76f);Kepala(Kini.nama);
        Bingkai(new Rect(44,92,725,587),tinta,putih);
        Sel(lokasiBaru,Kini.tempat,new Rect(50,98,713,575));
        for(int i=0;i<3;i++)
        {
            var r=Letak(i);
            bool ada=(data.petak&(1<<i))!=0;
            if(!ada)
            {
                if(Sorot(r)) Bingkai(Dalam(r,-4),emas,putih);
                GUI.color=new Color(1,1,1,.84f);Sel(jejakBaru,BendaBaru(i),r);GUI.color=Color.white;
                if(Klik(r)) {data.petak|=1<<i;baris=i+1;efek.PlayOneShot(ambil,.24f);Simpan();}
            }
            var kartu=new Rect(800+144*i,121,132,166);
            Bingkai(kartu,tinta,baris==i+1?emas:baja);
            if(ada)
            {
                Sel(jejakBaru,BendaBaru(i),new Rect(kartu.x+7,128,118,118));
                Tulis(new Rect(kartu.x,248,132,35),objek[BendaBaru(i)],22,putih,true);
                if(Klik(kartu)) {baris=i+1;Simpan();}
            }
            else Tulis(kartu,"?",46,redup,true);
        }
        Bingkai(new Rect(798,310,425,240),tinta,baja);
        Tulis(new Rect(818,321,387,214),baris==0?"Cari tiga benda di lokasi. Klik foto untuk meninjau hasil pemeriksaan.":CatatanBenda(baris-1),23,putih,false,true);
        if(data.petak==7 && Tombol(new Rect(799,588,425,72),"ANALISIS BUKTI")) Pindah(Analisis);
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
                if(i==Kini.sebab){Pindah(Alibi);return;}
                SalahBaru("Baca ulang laporan dokter. Apa yang menjelaskan cedera utama?");
            }
    }
    void SalahBaru(string alasan)
    {
        pesan=alasan; data.gagal++; Simpan();
    }
    string Bantahan()
    {
        switch(Kini.tempat)
        {
            case 0: return "Saya tidak ikut bongkar muatan.";
            case 1: return "Kereta saya sudah berangkat waktu itu.";
            case 2: return "Cek daftar tamu. Nama saya tidak ada.";
            case 3: return "Saya sudah mengembalikan kunci kantor.";
            case 4: return "Saya belum pernah ke dermaga itu.";
            case 5: return "Saya tidak keluar kabin sejak kapal berangkat.";
            case 6: return "Saya hanya mengantar barang sampai gerbang kebun.";
            case 7: return "Saya tidak bertugas saat siaran berlangsung.";
            case 8: return "Kios tutup. Saya langsung pulang.";
            case 9: return "Saya hanya melihat koleksi dari luar.";
            case 10: return "Saya sudah di pesawat sebelum insiden itu.";
            case 11: return "Sudah sebulan saya tidak ke rumah itu.";
            case 12: return "Saya tidak punya izin masuk bengkel.";
            case 13: return "Saya duduk bersama penonton sampai selesai.";
            case 14: return "Saya meninggalkan gedung setelah sidang.";
            default: return "Saya tidak menghadiri pertemuan itu.";
        }
    }
    string Konfirmasi()
    {
        switch(Kini.tempat)
        {
            case 0: return "Mandor mengenalinya di antara peti.";
            case 1: return "Ia masih terlihat di peron setelah kereta pergi.";
            case 2: return "Resepsionis mengenalinya sebagai tamu dengan nama samaran.";
            case 3: return "Petugas melihatnya membuka kantor dengan kunci cadangan.";
            case 4: case 5:return "Kamera di haluan merekamnya di geladak dekat dermaga.";
            case 6: return "Penjaga melihatnya masuk ke kebun.";
            case 7: return "Daftar hadir dan rekaman studio menunjukkan sebaliknya.";
            case 8: return "Pedagang lain melihatnya membuka kios lagi.";
            case 9: return "Pemandu mengenalinya di ruang koleksi.";
            case 10:return "Maskapai mencatat ia tidak naik pesawat.";
            case 11:return "Tetangga merekamnya datang hari ini.";
            case 12:return "Kamera bengkel merekamnya masuk tanpa izin.";
            case 13:return "Petugas melihatnya masuk belakang panggung.";
            case 14:return "Rekaman lorong menunjukkan ia kembali.";
            default:return "Namanya tercantum dalam rekaman rapat.";
        }
    }
    void UjiOrang()
    {
        bool akhir=tahap==Vonis;
        Latar(akhir?meja:kantor,.71f); Kepala(akhir?"Hubungkan pelaku dengan bukti":"Periksa alibi");
        for(int i=0;i<3;i++)
        {
            var r=new Rect(53+396*i,97,374,299);
            Bingkai(r,tinta,data.orang==i?emas:Sorot(r)?putih:baja);
            Sel(warga,WajahBaru(i),new Rect(r.x+65,104,244,244),6);
            Tulis(new Rect(r.x,350,374,40),NamaBaru(i),24,putih,true);
            if(!akhir && (data.wawancara&(1<<i))!=0) Centang(r.xMax-20,123);
            if(Klik(r)) {data.orang=i;pesan="";Simpan();}
        }
        int orang=data.orang;
        if(!akhir)
        {
            Bingkai(new Rect(49,417,1177,142),tinta,baja);
            string kata="Pilih tiap orang dan periksa keterangannya.";
            if(orang>=0)
            {
                kata="“"+alibi[(orang+Urut(22,3))%3]+"”";
                if((data.wawancara&(1<<orang))!=0) kata+="\n"+(orang==Jawaban?
                    "Dua saksi mengenalinya di lokasi. Ada alasan untuk "+Kini.motif+".":saksi[(orang+Urut(22,3))%3]);
                if(data.nomor!=3 && orang==Jawaban)
                {
                    kata="“"+Bantahan()+"”";
                    if((data.wawancara&(1<<orang))!=0)
                        kata+="\n"+Konfirmasi()+" Motif yang diperiksa adalah upaya "+Kini.motif+".";
                }
                if(data.nomor==3) kata=orang==Jawaban?"“Saya sudah pulang sebelum jam lima.”":WajahBaru(orang)==34?"“Saya sedang memeriksa kendaraan.”":"“Saya ada di kabin derek.”";
                if(data.nomor==3 && (data.wawancara&(1<<orang))!=0)
                    kata+="\n"+(orang==Jawaban?"Kamera menunjukkan Gilang keluar pukul 05.07 membawa salinan manifes.":WajahBaru(orang)==34?"Aji terekam di gerbang sampai 05.08.":"Kamera kabin menguatkan keterangan Ratri.");
            }
            Tulis(new Rect(73,420,1120,137),kata,24,putih,false,true);
            if(orang>=0 && Tombol(new Rect(49,593,335,67),"CEK KETERANGAN",false)) {data.wawancara|=1<<orang;Simpan();}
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
        data.poin+=Math.Max(20,100-data.gagal*10); Pindah(PenutupWilayah);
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
        if(a>=3 && b>=3 && c>=3 && poin>=8000) return 4;
        if(a>Math.Max(b,c)) return 0;
        if(b>Math.Max(a,c)) return 1;
        if(c>Math.Max(a,b)) return 2;
        return 3;
    }
    void TutupNasional()
    {
        bool tamat=tahap==Tamat;
        Latar(meja,.64f);
        Kepala(tamat?judulAkhir[data.putusan]:Kini.nama);
        if(tamat) Tokoh(0,5,true,true);
        else Sel(warga,Kini.wajahPelaku,new Rect(65,129,370,370),6);
        Bingkai(new Rect(469,117,742,399),tinta,baja);
        Tulis(new Rect(496,141,689,68),tamat?"LINGKAR HITAM     •     100 KASUS":Kini.pelaku.ToUpperInvariant()+" DITANGKAP",32,emas);
        string hasil=tamat?"Presiden fiktif Pramudya beserta pengurus Lingkar Hitam menghadapi proses hukum. "+akhirCerita[data.putusan]:
            "Motifnya, "+Kini.motif+". "+Kini.korban+" meninggal akibat "+sebab[Kini.sebab].ToLowerInvariant()+".\n\nPetunjuk baru ditemukan, "+Kini.petunjuk+".";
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
        Tulis(new Rect(60,514,1148,65),"Pilih prioritas wilayah. Dua belas keputusan menentukan akhir cerita.",23,putih,true,true);
        for(int i=0;i<3;i++)
            if(Tombol(new Rect(58+i*394,594,371,70),keputusan[i]))
            {
                data.mandat+=i==0?1:i==1?100:10000;
                if(data.nomor==100) {data.putusan=PilihAkhir(data.mandat,data.poin);Pindah(Tamat);}
                else MulaiWilayah(data.nomor+1);
                return;
            }
    }
    void Kampanye()
    {
        SiapkanNusantara();
        switch(tahap)
        {
            case Analisis:AnalisisBarang();break;
            case Peta:PetaKasus();break;
            case LokasiBaru:OlahLokasi();break;
            case Dokter:PemeriksaanMedis();break;
            case Alibi:case Vonis:UjiOrang();break;
            case PenutupWilayah:case Tamat:TutupNasional();break;
        }
    }
}
