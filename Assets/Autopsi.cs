using UnityEngine;

public sealed partial class Rekaman
{
    const int FotoKorban=23, RuangAutopsi=24, SebabKematian=25, Laporan=26;
    // Titik memakai koordinat foto 1280 × 720. Nomor bit mengikuti urutan temuan.
    sealed class Pemeriksaan
    {
        public string sumber, judul;
        public (Rect area,string nama,string uraian)[] tanda;
        public Texture2D gambar;
    }
    readonly Pemeriksaan fotoRizky=new Pemeriksaan {
        sumber="Rizky", judul="FOTO TKP     •     RIZKY MAHENDRA",
        tanda=new[]{
            (new Rect(212,244,112,117),"Pelipis","Ada memar ungu di pelipis. Tunggu laporan dokter sebelum menyimpulkan penyebabnya."),
            (new Rect(725,211,164,200),"Kartu pers","Foto kartu pers sesuai dengan korban. Redaksi mengonfirmasi identitas Rizky Mahendra."),
            (new Rect(578,546,118,135),"Serat merah","Benang tersangkut di lipatan lengan. Kirim ke lab untuk dibandingkan dengan barang di kamar.")
        }
    };
    readonly Pemeriksaan mejaRizky=new Pemeriksaan {
        sumber="AutopsiRizky", judul="AUTOPSI     •     RIZKY MAHENDRA",
        tanda=new[]{
            (new Rect(135,253,117,117),"Pemeriksaan luar","Dokter mencatat memar di pelipis. Tidak ditemukan luka tusuk atau luka tembak."),
            (new Rect(321,0,278,177),"Pemeriksaan dalam","Laporan dokter mencatat retak tulang pelipis dan perdarahan di dalam kepala tepat di bawah memar."),
            (new Rect(688,508,212,144),"Uji serat","Serat sejenis dengan tali kunci motor di kamar. Asal benang belum bisa dipastikan."),
            (new Rect(943,465,236,210),"Pemberat meja","Tepi pemberat sesuai dengan bentuk memar. Lab menemukan darah Rizky dan sidik jari Hendro pada benda itu.")
        }
    };

    void TampilkanFoto(Pemeriksaan berkas,Rect bidang)
    {
        if(!berkas.gambar) berkas.gambar=Resources.Load<Texture2D>(berkas.sumber);
        GUI.DrawTexture(bidang,berkas.gambar);
    }

    void PeriksaKorban(Pemeriksaan berkas,int tujuan)
    {
        bool kedua=tahap>=PembukaStudio;
        bool lab=tahap==RuangAutopsi || tahap==AutopsiBagas || tahap==MejaDokter;
        int hasil=tahap>=Peta?(lab?data.catatanDokter:data.fotoLokasi):kedua?(lab?data.bedah:data.studio):lab?data.autopsi:data.foto;
        var tanda=berkas.tanda;
        bool lengkap=hasil==(1<<tanda.Length)-1;
        Latar(meja,.78f);
        Bingkai(new Rect(33,26,981,556),tinta,putih,5);
        var foto=new Rect(39,32,969,544);
        TampilkanFoto(berkas,foto);
        if(berkas==ruangNasional)
        {
            // Pasang kartu dari berkas yang sama dengan foto pengarahan dan laporan.
            Bingkai(new Rect(75,347,169,204),putih,putih,4);
            PotretKorban(new Rect(82,354,155,155));
            Tulis(new Rect(77,508,165,41),"ID   "+data.nomor.ToString("000"),22,tinta,true);
            Kotak(new Rect(141,338,38,18),emas,3);
        }
        Kotak(new Rect(0,53,361,48),tinta);
        Tulis(new Rect(40,53,325,48),berkas.judul,24,emas);
        for(int i=0;i<tanda.Length;i++)
        {
            var a=tanda[i].area;
            var r=new Rect(foto.x+a.x*foto.width/1280,foto.y+a.y*foto.height/720,a.width*foto.width/1280,a.height*foto.height/720);
            bool sudah=(hasil&(1<<i))!=0;
            if(!sudah)
            {
                float d=Sorot(r)?23:16+2*Mathf.Sin(Time.unscaledTime*4+i);
                Bingkai(new Rect(r.center.x-d,r.center.y-d,2*d,2*d),tinta,emas,d);
                Tulis(new Rect(r.center.x-18,r.center.y-18,36,36),(i+1).ToString(),22,putih,true);
            }
            if(Klik(r))
            {
                if(!sudah) efek.PlayOneShot(ambil,.24f);
                if(tahap>=Peta) { if(lab) data.catatanDokter|=1<<i; else data.fotoLokasi|=1<<i; }
                else if(kedua) { if(lab) data.bedah|=1<<i; else data.studio|=1<<i; }
                else if(lab) data.autopsi|=1<<i; else data.foto|=1<<i;
                baris=i+1; Simpan();
            }
        }
        Tulis(new Rect(1024,99,227,48),"CATATAN",25,putih,true);
        for(int i=0;i<tanda.Length;i++)
        {
            var r=new Rect(1030,150+106*i,214,96);
            bool ada=(hasil&(1<<i))!=0;
            Bingkai(r,tinta,baris==i+1?emas:baja);
            if(!ada) Tulis(r,"TITIK   "+(i+1),23,redup,true);
            else
            {
                var a=tanda[i].area.center;
                float x=Mathf.Clamp(a.x-106,0,1068),y=Mathf.Clamp(a.y-46,0,628);
                GUI.DrawTextureWithTexCoords(Dalam(r,4),berkas.gambar,new Rect(x/1280,1-(y+92)/720,212f/1280,92f/720));
                Centang(r.xMax-15,r.y+14);
                if(Klik(r)) {baris=i+1;Simpan();}
            }
        }
        Bingkai(new Rect(34,598,1210,103),tinta,baja);
        string kata=baris==0?"Klik penanda pada foto untuk memeriksa setiap bagian.":tanda[baris-1].uraian;
        Tulis(new Rect(60,603,851,91),kata,23,putih,false,true);
        if(lengkap)
        {
            if(Tombol(new Rect(947,617,271,63),lab?"SIMPULKAN":tahap==FotoLanjutan?(data.nomor==3?"PERIKSA GUDANG":"PERIKSA PERON"):kedua?"AUTOPSI":"PERIKSA KAMAR")) Pindah(tujuan);
        }
        else Tulis(new Rect(932,615,297,65),baris==0?"PERIKSA FOTO":tanda[baris-1].nama.ToUpperInvariant(),23,emas,true);
    }

    void HasilAutopsi()
    {
        Latar(latar[4],.77f);
        bool kedua=tahap>=PembukaStudio;
        bool laporan=tahap==Laporan || tahap==LaporanBagas;
        Tulis(new Rect(64,33,1050,70),laporan?"LAPORAN AUTOPSI":kedua?"APA PENYEBAB KEMATIAN BAGAS?":"APA PENYEBAB KEMATIAN RIZKY?",40,putih);
        for(int i=0;i<2;i++)
        {
            var r=new Rect(65+585*i,121,560,318);
            Bingkai(r,tinta,putih,4);
            TampilkanFoto(kedua?(i==0?fotoBagas:mejaBagas):i==0?fotoRizky:mejaRizky,Dalam(r,5));
        }
        if(kedua)
        {
            Tulis(new Rect(70,448,1140,115),laporan?
                "Bagas Utomo meninggal akibat luka tembak di dada yang menyebabkan perdarahan berat. Tim balistik menerima proyektil dan selongsong dari studio.":
                pesan==""?"Ada lubang pada kemeja dan proyektil di rongga dada. Apa yang sesuai dengan temuan dokter?":pesan,25,putih,false,true);
            if(laporan)
            {
                if(Tombol(new Rect(65,591,362,67),data.asalBagas==0?"PERIKSA ALIBI":"KEMBALI"))
                {
                    Pindah(data.asalBagas==0?SaksiStudio:data.asalBagas);
                    baris=data.barisSaksi; Simpan();
                }
                return;
            }
            if(Tombol(new Rect(65,591,362,67),"BENTURAN",false) || Tombol(new Rect(847,591,362,67),"LUKA TUSUK",false))
                pesan="Perhatikan benda logam yang diambil dokter dari dada Bagas.";
            if(Tombol(new Rect(456,591,362,67),"LUKA TEMBAK",false)) Pindah(LaporanBagas);
            if(Tombol(new Rect(934,44,221,49),"PERIKSA LAGI",false)) Pindah(AutopsiBagas);
            return;
        }
        Tulis(new Rect(70,448,1140,115),laporan?
            "Rizky Mahendra meninggal akibat cedera kepala karena benturan benda tumpul. Pemberat meja sesuai dengan pola cedera. Identitas pelaku harus dibuktikan terpisah.":
            pesan==""?"Dokter menemukan perdarahan di bawah tulang pelipis yang retak. Tidak ada luka yang menembus kulit.":pesan,25,putih,false,true);
        if(laporan)
        {
            if(Tombol(new Rect(65,591,362,67),data.asalLaporan==17?"SUSUN KEJADIAN":"KEMBALI")) Pindah(data.asalLaporan);
            return;
        }
        if(Tombol(new Rect(65,591,362,67),"LUKA TUSUK",false)) pesan="Tidak ada luka tusuk pada pemeriksaan luar. Perhatikan cedera di bawah memar.";
        if(Tombol(new Rect(456,591,362,67),"BENTURAN BENDA TUMPUL",false))
        { data.laporan=true; data.asalLaporan=17; Pindah(Laporan); }
        if(Tombol(new Rect(847,591,362,67),"LUKA TEMBAK",false)) pesan="Dokter tidak menemukan luka tembak. Bandingkan bentuk memar dengan pemberat.";
        if(Tombol(new Rect(934,44,221,49),"PERIKSA LAGI",false)) Pindah(RuangAutopsi);
    }
}
