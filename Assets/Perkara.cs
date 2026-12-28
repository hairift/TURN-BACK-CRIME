using UnityEngine;
using System;

public sealed partial class Rekaman
{
    AudioSource musik,ucapan,efek;
    AudioClip ambil,ketuk;
    bool pengujian,tersimpan,ujiKlik;
    Vector2 titikUji=Vector2.negativeInfinity;
    string salinanUji;
    int terakhir=-1;
    string[] naskah;
    Texture2D[] latar;
    readonly string[] tempat={"WARUNG SINTA","LORONG KOS","REDAKSI","PARKIRAN","FORENSIK"};
    readonly (Rect area,string nama,string info)[] jejak={
        (new Rect(70,519,225,130),"Sobekan","Nomor kontrak P-17 masih terbaca di sobekan yang tertinggal di warung."),
        (new Rect(1022,511,140,101),"Pin hitam","Huruf H tergores di balik pin. Pengaitnya bengkok."),
        (new Rect(1106,23,132,102),"Kamera","Pukul 21.29, seorang pria berbaju batik biru mengikuti Rizky menuju kos."),
        (new Rect(470,205,315,500),"Jaket Fajar","Pukul 21.34, Fajar keluar tanpa membawa tas besar. Ia berbohong soal waktunya."),
        (new Rect(855,63,256,165),"Motor","Motor di sudut lorong menghadap kamar Rizky. Kamera helmnya masih aktif."),
        (new Rect(895,250,360,372),"Gerbang","Petugas mencatat gerbang terkunci pukul 21.36. Hanya pengelola kos yang punya kunci kedua."),
        (new Rect(675,599,92,80),"Kartu memori","Foto asli memperlihatkan Hendro memakai pin hitam di pertemuan proyek pesisir."),
        (new Rect(889,516,306,171),"Kontrak","Nomor P-17 cocok. Perusahaan Hendro menerima pembayaran untuk pekerjaan fiktif."),
        (new Rect(73,91,242,182),"Papan liputan","Rizky menjadwalkan penerbitan laporan besok pagi. Maya menyimpan salinannya di redaksi."),
        (new Rect(467,314,129,117),"Helm","Pukul 21.42, kamera helm merekam Hendro keluar dari kamar membawa tas sepatu."),
        (new Rect(825,492,360,172),"Sepatu","Sepatu berlumpur bertuliskan HENDRO. Di balik tasnya ada pemberat meja bernoda darah."),
        (new Rect(305,375,177,109),"Tangki","Motor dua garis kuning milik Reza. Bukti antar paket menempatkannya di seberang saat kejadian.")
    };
    [Serializable] sealed class Catatan
    {
        public int lacak;
        public int fotoLokasi,catatanDokter;
        public int keping,nomor, petak, medis, wawancara, orang, barang, gagal, mandat, poin, putusan;
        public int lihat,asalBukti,barisBukti;
        public int studio,bedah,alibi,saksi,asalBagas,barisSaksi;
        public int foto,autopsi,asalLaporan;
        public bool laporan;
        public int layar,baris,jam,kamar,temuan,tanya,urutan,tersangka=-1,motif=-1,bukti=-1,salah;
    }
    Catatan data=new Catatan();
    int detail=-1,arah=-1;
    void SiapkanKasus()
    {
        pengujian=Array.IndexOf(Environment.GetCommandLineArgs(),"-ujiLayar")>=0;
        ujiKlik=Array.IndexOf(Environment.GetCommandLineArgs(),"-ujiKasus")>=0;
        if(pengujian || ujiKlik) Application.runInBackground=true;
        if(ujiKlik) {pengujian=true; StartCoroutine(UjiKasus());}
        latar=new[]{Resources.Load<Texture2D>("Warung"),lorong,Resources.Load<Texture2D>("Redaksi"),Resources.Load<Texture2D>("Parkiran"),Resources.Load<Texture2D>("Forensik")};
        naskah=Resources.Load<TextAsset>("Naskah").text.Trim().Split('\n');
        for(int i=0;i<naskah.Length;i++) naskah[i]=naskah[i].Trim().Split('|')[1];
        foreach(var entri in Resources.Load<TextAsset>("Percakapan").text.Trim().Split('\n'))
        {
            var pasangan=entri.Trim().Split('|');
            naskahLanjutan.Add(pasangan[0],pasangan[1]);
        }
        gameObject.AddComponent<AudioListener>();
        musik=gameObject.AddComponent<AudioSource>();
        ucapan=gameObject.AddComponent<AudioSource>();
        efek=gameObject.AddComponent<AudioSource>();
        ambil=Resources.Load<AudioClip>("Ambil");
        ketuk=Resources.Load<AudioClip>("Besi");
        musik.clip=Resources.Load<AudioClip>("Malam");
        musik.loop=true;
        musik.volume=.12f;
        musik.mute=PlayerPrefs.GetInt("Musik")==1;
        ucapan.mute=PlayerPrefs.GetInt("Suara")==1;
        musik.Play();
    }
    void Update()
    {
        AudioListener.pause=jeda;
        if(patroli && musik)patroli.mute=musik.mute;
        if(jeda || !musik || !ucapan) return;
        // Redam musik dengan cepat, lalu pulihkan perlahan setelah kalimat selesai.
        bool bicara=ucapan.isPlaying && !ucapan.mute;
        musik.volume=Mathf.MoveTowards(musik.volume,bicara?.036f:.12f,(bicara?.65f:.15f)*Time.unscaledDeltaTime);
    }
    bool tampilUlang;
    void AturSuara(bool bisu)
    {
        ucapan.mute=bisu;
        PlayerPrefs.SetInt("Suara",bisu?1:0);
        ucapan.Stop();
        terakhir=-1;
    }
    void HentikanSuara()
    {
        if(!ucapan) return;
        ucapan.Stop(); terakhir=-1; kunciDialog=null;
        detail=arah=tinjau=-1;
        if(ketuk && !pengujian) efek.PlayOneShot(ketuk,.06f);
    }
    readonly System.Collections.Generic.Dictionary<string,string> naskahLanjutan=new System.Collections.Generic.Dictionary<string,string>();
    string kunciDialog;
    void Bicara(string nama,bool ulang=true)
    {
        if(jeda || ucapan.mute)return;
        if(kunciDialog!=nama || terakhir<0)
        {
            ucapan.Stop();
            kunciDialog=nama;
            terakhir=1000;
            ucapan.clip=Resources.Load<AudioClip>("Dialog/"+nama);
            if(ucapan.clip)ucapan.Play();
            else Debug.LogError("Dialog hilang "+nama);
        }
        tampilUlang=ulang && ucapan.clip;
    }
    void Ucapkan(int i)
    {
        tampilUlang=true;
        if(terakhir==i || jeda || ucapan.mute) return;
        terakhir=i;
        ucapan.Stop();
        ucapan.clip=Resources.Load<AudioClip>("Suara/Ucapan"+i);
        if(ucapan.clip) ucapan.Play();
    }
    void Baru()
    {
        data=new Catatan(); jumlah=koreksi=0; fokus=petunjuk=-1;
        Array.Clear(ditemukan,0,6);
        Pindah(21);
    }
    const string kunciBaru="Rute25", kunciLama="BerkasRizky";
    bool AdaSimpanan=>PlayerPrefs.HasKey(kunciBaru)||PlayerPrefs.HasKey(kunciLama);
    // Pertahankan berkas asli. Perkara lama yang terpotong berlanjut di tujuan terdekat berikutnya.
    static void Migrasi(Catatan lama)
    {
        if(lama.layar<Peta || lama.nomor<3 || lama.nomor>100) return;
        int nomor=Array.FindIndex(asal,x=>x>=lama.nomor)+1;
        lama.nomor=nomor;
        lama.poin=Mathf.Min(lama.poin,(nomor-3)*100);
        if(lama.layar==Tamat && nomor==25){lama.poin=Mathf.Min(2300,lama.poin);return;}
        if(nomor<5)return;
        lama.layar=Peta;
        lama.baris=lama.petak=lama.medis=lama.catatanDokter=lama.fotoLokasi=lama.wawancara=lama.gagal=0;
        lama.orang=lama.barang=-1;
        lama.keping=27;
    }
    void Simpan()
    {
        if((pengujian && !ujiKlik) || tahap==5 || tahap==6 || tahap==22) return;
        data.layar=tahap; data.baris=baris; data.jam=koreksi; data.kamar=0;
        for(int i=0;i<6;i++) if(ditemukan[i]) data.kamar|=1<<i;
        if(ujiKlik) {salinanUji=JsonUtility.ToJson(data);return;}
        PlayerPrefs.SetString(kunciBaru,JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }
    void OnApplicationQuit() => Simpan();
    void Muat()
    {
        bool lama=!ujiKlik && !PlayerPrefs.HasKey(kunciBaru);
        var simpan=JsonUtility.FromJson<Catatan>(ujiKlik?salinanUji:PlayerPrefs.GetString(lama?kunciLama:kunciBaru));
        if(lama && simpan!=null) Migrasi(simpan);
        if(simpan==null || simpan.layar<0 || simpan.layar==22 || simpan.layar>Tertangkap || (simpan.layar>=Peta && (simpan.nomor<(simpan.layar==Tertangkap?1:simpan.layar==Telusuri?2:3) || simpan.nomor>25))) return;
        // Simpanan lama yang sudah melewati lab tetap bisa melengkapi laporan.
        if(simpan.layar>=17 && simpan.layar<=18 && !simpan.laporan)
        { simpan.layar=RuangAutopsi; simpan.baris=0; }
        // Daftar saksi berubah di versi 1.2. Ulangi pemeriksaan aktif yang belum memiliki catatan baru.
        if(simpan.nomor>=3 && simpan.lacak==0 &&
            (simpan.layar==PemeriksaanSaksi || simpan.layar==Alibi || simpan.layar==Vonis))
        {
            simpan.layar=Telusuri;
            simpan.baris=simpan.wawancara=0;
            simpan.orang=simpan.barang=-1;
        }
        tahap=simpan.layar; baris=simpan.baris; koreksi=simpan.jam; data=simpan;
        jumlah=0; fokus=petunjuk=pilihan=-1; balik=false; pesan=""; mulai=Time.unscaledTime;
        for(int i=0;i<6;i++)
        {
            ditemukan[i]=(data.kamar&(1<<i))!=0;
            if(ditemukan[i]) jumlah++;
        }
        HentikanSuara();
    }
    void Latar(Texture2D gambar,float reduksi=.3f)
    {
        GUI.DrawTexture(new Rect(0,0,1280,720),gambar);
        Kotak(new Rect(0,0,1280,720),new Color(.01f,.03f,.07f,reduksi));
    }
    void Potong(Rect r,int nomor)
    {
        var a=jejak[nomor].area;
        float skala=Mathf.Max(a.width/r.width,a.height/r.height);
        float l=r.width*skala,t=r.height*skala;
        var uv=new Rect(Mathf.Clamp(a.center.x-l/2,0,1280-l)/1280,Mathf.Clamp(720-a.center.y-t/2,0,720-t)/720,l/1280,t/720);
        GUI.DrawTextureWithTexCoords(r,latar[nomor/3],uv);
    }
    bool Ada(int i) => (data.temuan&(1<<i))!=0;
    void Cari(int lokasi)
    {
        Latar(latar[lokasi],0);
        if(detail>=0)
        {
            Kotak(new Rect(0,0,1280,720),new Color(0,.02f,.06f,.85f));
            Bingkai(new Rect(97,174,483,362),putih,putih);
            Potong(new Rect(108,185,461,340),detail);
            Tulis(new Rect(627,160,515,88),jejak[detail].nama.ToUpperInvariant(),46,emas);
            Tulis(new Rect(627,242,510,172),jejak[detail].info,25,putih,false,true);
            if(Tombol(new Rect(627,455,260,58),"CATAT TEMUAN")) detail=-1;
            return;
        }
        int awal=lokasi*3;
        bool lengkap=Ada(awal)&&Ada(awal+1)&&Ada(awal+2);
        // Tombol tidak menutupi kamera di pojok atas warung.
        Bingkai(new Rect(22,15,1024,95),tinta,baja);
        Tulis(new Rect(43,28,190,68),tempat[lokasi],26,putih);
        for(int i=awal;i<awal+3;i++)
        {
            int x=225+(i-awal)*201;
            Rect kartu=new Rect(x,29,191,68);
            Bingkai(kartu,baja,Ada(i)?hijau:arah==i?emas:redup);
            Potong(new Rect(x+4,34,65,57),i);
            Tulis(new Rect(x+72,29,115,68),jejak[i].nama,19,putih,true);
            if(Ada(i)) Centang(x+6,36);
            if(Klik(kartu)) { if(Ada(i)) detail=i; else arah=i; }
            Rect area=jejak[i].area;
            if(arah==i) GUI.DrawTexture(area,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,emas,4,10);
            if(Ada(i)) Centang(area.center.x,area.center.y);
            if(Klik(area))
            {
                detail=i; arah=-1; data.temuan|=1<<i;
                efek.PlayOneShot(ambil,.27f); Simpan();
            }
        }
        if(Tombol(new Rect(834,29,196,68),lengkap?"TANYA "+pemeran[lokasi+3].ToUpperInvariant():"PETUNJUK",lengkap))
        {
            if(lengkap) Pindah(12+lokasi);
            else for(int i=awal;i<awal+3;i++) if(!Ada(i)){arah=i;break;}
        }
    }
    void KotakBicara(string nama,int nomor,string lanjut,Action aksi)
    {
        Ucapkan(nomor);
        Bingkai(new Rect(40,548,1200,151),tinta,putih,14);
        Titik(new Rect(48,554,1184,142));
        if(nomor==34 || nomor==35)
            Tulis(new Rect(448,511,760,46),nomor==34?"21.42     •     HENDRO KELUAR SENDIRI":"PEMBERAT MEJA     •     TAS SEPATU",23,emas);
        var pelat=new Rect(69,517,345,52);
        Bingkai(pelat,emas,tinta,7);
        Tulis(pelat,nama,26,tinta,true);
        Tulis(new Rect(85,571,810,109),naskah[nomor],25,putih,false,true);
        if(Tombol(new Rect(946,593,245,68),lanjut)) aksi();
    }
    readonly string[] pertanyaan={"TENTANG PIN","SIAPA YANG MENGIKUTI?","MILIK SIAPA SEPATU ITU?","KENAL PIN INI?","SIAPA DALAM FOTO?","APA ISI KONTRAK?","PERIKSA SEPATU","BAGAIMANA HELMMU?"};
    void Wawancara(int lokasi)
    {
        Latar(latar[lokasi]);
        Lokasi(tempat[lokasi]);
        int dasar=15+3*lokasi;
        int topik=baris==3?1:baris==1?0:baris;
        Tokoh(lokasi+3,baris==1?1:lokasi==1&&topik==2?3:lokasi==2&&topik==2?4:0,true,baris!=1);
        Tokoh(1,baris==1?2:0,false,baris==1);
        if(baris!=1)
        {
            KotakBicara(pemeran[lokasi+3].ToUpperInvariant(),dasar+topik,"LANJUT",()=>{baris=1;HentikanSuara();Simpan();});
            return;
        }
        Bingkai(new Rect(40,537,1200,162),tinta,putih);
        Tulis(new Rect(77,548,990,55),"IPDA NADIRA    •    Pilih pertanyaan",27,emas);
        for(int j=0;j<2;j++)
        {
            int nomor=lokasi*2+j;
            if(Tombol(new Rect(76+j*389,609,374,60),pertanyaan[nomor],(data.tanya&(1<<nomor))==0))
            { data.tanya|=1<<nomor; baris=j+1; if(j==0) baris=3; Simpan(); }
        }
        int syarat=3<<(2*lokasi);
        if((data.tanya&syarat)==syarat && Tombol(new Rect(868,609,327,60),tempat[lokasi+1])) Pindah(lokasi==3?16:9+lokasi);
    }
    void Laboratorium()
    {
        Latar(latar[4],.03f);
        Lokasi("LAB FORENSIK");
        if(baris==0)
        {
            Bingkai(new Rect(46,526,1188,165),tinta,baja);
            Tulis(new Rect(77,539,1120,61),pesan==""?"Sol sepatu di parkiran berpola silang. Apakah cocok dengan jejak berbentuk panah di monitor kiri?":pesan,21,putih,false,true);
            Potong(new Rect(79,602,160,72),10);
            if(Tombol(new Rect(267,609,425,60),"COCOK",false)) pesan="Bandingkan pola silang dengan deretan panah. Lumpur saja tidak cukup.";
            if(Tombol(new Rect(720,609,440,60),"POLA BERBEDA",false)) {baris=1;Simpan();}
        }
        else KotakBicara("HASIL PEMERIKSAAN",baris==1?34:35,baris==1?"PERIKSA TAS":"AUTOPSI",()=>{
            if(baris==1) {baris=2;Simpan();} else Pindah(RuangAutopsi);
        });
    }
    readonly int[] urutBukti={9,2,3};
    readonly string[] waktuBukti={"21.42","21.29","21.34"};
    readonly string[] peristiwa={"Pria batik keluar","Rizky diikuti","Fajar pergi"};
    public static bool UrutanBenar(int posisi,int kartu) => kartu==(posisi+1)%3;
    public static bool DakwaanBenar(int orang,int alasan,int alat) => orang==4 && alasan==1 && alat==2;
    void Kronologi()
    {
        Latar(meja,.64f);
        Tulis(new Rect(69,57,1050,83),"REKONSTRUKSI",55,putih);
        Tulis(new Rect(73,142,1100,62),pesan==""?"Pilih peristiwa dari yang paling awal.":pesan,24,emas,false,true);
        for(int i=0;i<3;i++)
        {
            int x=73+386*i;
            var kartu=new Rect(x,237,361,341);
            bool sudah=(i+2)%3<data.urutan;
            Bingkai(kartu,tinta,sudah?hijau:Sorot(kartu)?emas:redup);
            Potong(new Rect(x+9,246,343,202),urutBukti[i]);
            Tulis(new Rect(x,451,361,64),waktuBukti[i],42,emas,true);
            Tulis(new Rect(x,510,361,50),peristiwa[i],26,putih,true);
            if(sudah) Centang(x+322,270);
            if(Klik(kartu) && !sudah)
            {
                if(UrutanBenar(data.urutan,i)) { data.urutan++; pesan=""; Simpan(); }
                else { data.salah++; pesan="Masih ada peristiwa yang terjadi lebih awal."; }
            }
        }
        if(data.urutan==3 && Tombol(new Rect(867,608,333,60),"PERIKSA BERKAS")) Pindah(18);
    }
    int tinjau=-1;
    void Berkas()
    {
        Latar(meja,.79f);
        if(tinjau>=0)
        {
            Tulis(new Rect(70,40,1060,80),"ARSIP PENYELIDIKAN",46,putih);
            for(int i=0;i<19;i++)
            {
                int x=62+(i%5)*139,y=141+(i/5)*121;
                var foto=new Rect(x,y,127,110);
                Bingkai(foto,tinta,i==tinjau?emas:baja);
                var potret=new Rect(x+5,y+5,117,68);
                if(i<6) Foto(potret,i);
                else if(i==6) GUI.DrawTexture(potret,lorong);
                else Potong(potret,i-7);
                Tulis(new Rect(x,y+73,127,35),i<6?benda[i]:i==6?"CCTV":jejak[i-7].nama,18,putih,true);
                if(Klik(foto)) tinjau=i;
            }
            Tulis(new Rect(800,150,415,230),tinjau<6?catatan[tinjau]:tinjau==6?"Kamera terlambat delapan menit. Fajar keluar pukul 21.34.":jejak[tinjau-7].info,25,putih,false,true);
            Tulis(new Rect(800,374,410,144),naskah[35],21,emas,false,true);
            if(Tombol(new Rect(800,547,335,62),"KEMBALI")) tinjau=-1;
            return;
        }
        Tulis(new Rect(49,22,715,70),"SIAPA YANG MEMBUNUH RIZKY?",39,putih);
        if(data.laporan && Tombol(new Rect(630,33,212,53),"AUTOPSI",false))
        { data.asalLaporan=18; Pindah(Laporan); return; }
        if(Tombol(new Rect(862,33,290,53),"ARSIP BUKTI",false)) tinjau=0;
        for(int i=2;i<7;i++)
        {
            int x=50+237*(i-2);
            Rect r=new Rect(x,106,223,226);
            Bingkai(r,tinta,data.tersangka==i?emas:Sorot(r)?putih:baja);
            Wajah(i,1,new Rect(x+20,112,182,182));
            Tulis(new Rect(x,292,223,37),pemeran[i],24,data.tersangka==i?emas:putih,true);
            if(Klik(r)) {data.tersangka=i;pesan="";Simpan();}
        }
        Tulis(new Rect(50,343,240,42),"MOTIF",24,emas);
        Tulis(new Rect(50,456,430,42),"BUKTI YANG MENGHUBUNGKAN PELAKU",24,emas);
        string[] opsi={"Utang pribadi","Menutupi kontrak fiktif","Persaingan di redaksi","Jejak sepatu","Jam tangan rusak","Pemberat meja"};
        for(int i=0;i<6;i++)
        {
            int j=i%3;
            if(Tombol(new Rect(50+j*395,389+113*(i/3),379,59),opsi[i],(i<3?data.motif:data.bukti)==j))
            {
                if(i<3) data.motif=j; else data.bukti=j;
                pesan="";Simpan();
            }
        }
        Tulis(new Rect(50,582,765,114),pesan==""?"Pilih satu orang, satu motif dan satu barang bukti.":pesan,22,putih,false,true);
        if(Tombol(new Rect(870,606,344,61),"AJUKAN KESIMPULAN"))
        {
            if(data.tersangka<0 || data.motif<0 || data.bukti<0) pesan="Lengkapi ketiga pilihan dahulu.";
            else if(DakwaanBenar(data.tersangka,data.motif,data.bukti)) Pindah(19);
            else
            {
                data.salah++;
                pesan=data.bukti!=2?"Periksa lagi hasil laboratorium di arsip.":data.motif!=1?"Apa yang akan terungkap saat berita Rizky terbit?":"Siapa yang membawa tas saat meninggalkan kamar?";
                Simpan();
            }
        }
    }
    void Penutup()
    {
        int nomor=tahap==21?33:27+baris;
        bool telepon=nomor==31 || nomor==33;
        Latar(nomor<=29?kantor:meja,telepon?.62f:.3f);
        if(telepon)
        {
            Bingkai(new Rect(484,66,312,443),tinta,redup,33);
            Tulis(new Rect(496,90,288,83),"PANGGILAN MASUK",26,hijau,true);
            Kotak(new Rect(569,181,142,142),baja,71);
            if(nomor==31) Tulis(new Rect(569,166,142,154),"?",88,putih,true);
            else Wajah(0,1,new Rect(557,160,166,166));
            Tulis(new Rect(494,345,292,80),nomor==31?"Tanpa identitas":"Iptu Arga",32,putih,true);
            for(int i=0;i<26;i++)
            {
                float h=8+22*Mathf.Abs(Mathf.Sin(i*5.9f+Time.unscaledTime*4));
                Kotak(new Rect(538+i*8,452-h/2,4,h),hijau);
            }
        }
        else
        {
            Tokoh(nomor<=29?4:0,nomor==27?0:nomor<=29?4:nomor==30?3:2,true,nomor!=29 && nomor!=32);
            Tokoh(1,nomor==29?3:nomor==32?4:2,false,nomor==29||nomor==32);
            Lokasi(nomor<29?"PENGAKUAN":nomor==29?"PENANGKAPAN":"SETELAH PENANGKAPAN");
        }
        KotakBicara(nomor==31?"TANPA IDENTITAS":nomor==33||nomor==30?"IPTU ARGA":nomor<=28?"HENDRO":"IPDA NADIRA",nomor,nomor==33?"MENUJU KOS":nomor==32?"TUTUP KASUS":"LANJUT",()=>{
            if(nomor==33) Pindah(0);
            else if(nomor==29) Tangkap(1);
            else if(nomor==32) Pindah(20);
            else {baris++; Simpan();}
        });
    }
    void Perkara()
    {
        if(tahap>=Peta) Kampanye();
        else if(tahap>=PembukaStudio) PerkaraStudio();
        else if(tahap==FotoKorban) PeriksaKorban(fotoRizky,4);
        else if(tahap==RuangAutopsi) PeriksaKorban(mejaRizky,SebabKematian);
        else if(tahap==SebabKematian || tahap==Laporan) HasilAutopsi();
        else if(tahap<=11) Cari(tahap-8);
        else if(tahap<=15) Wawancara(tahap-12);
        else if(tahap==16) Laboratorium();
        else if(tahap==17) Kronologi();
        else if(tahap==18) Berkas();
        else if(tahap==19||tahap==21) Penutup();
        else
        {
            Latar(meja,.38f);
            if(tahap==22)
            {
                Bingkai(new Rect(270,213,740,286),tinta,emas);
                Tulis(new Rect(306,240,666,101),"Mulai lagi dan ganti progres kasus yang tersimpan?",28,putih,true,true);
                if(Tombol(new Rect(322,373,294,65),"BATAL",false)) Pindah(5);
                if(Tombol(new Rect(648,373,294,65),"MULAI LAGI")) Baru();
                return;
            }
            Tulis(new Rect(75,178,690,61),"TERAKHIR TERLIHAT",31,emas);
            Tulis(new Rect(72,235,675,101),"KASUS SELESAI",77,putih);
            Tulis(new Rect(76,345,516,112),"Hendro ditangkap. Identitas penelepon dan pemilik pin lainnya masih diselidiki.",25,putih,false,true);
            Tulis(new Rect(76,464,570,55),"Nilai penyelidikan     "+Mathf.Max(10,100-5*data.salah)+" dari 100",26,emas);
            if(Tombol(new Rect(76,626,622,59),"KASUS BERIKUTNYA     •     NEGATIF TERAKHIR")) {Pindah(PembukaStudio);return;}
            if(data.laporan && Tombol(new Rect(446,554,252,65),"AUTOPSI",false))
            { data.asalLaporan=20; Pindah(Laporan); }
            if(Tombol(new Rect(76,554,350,65),"MENU UTAMA")) Pindah(5);
        }
    }
}
