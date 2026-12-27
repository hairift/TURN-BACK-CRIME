using UnityEngine;

public sealed partial class Rekaman
{
    const int PembukaStudio=27, Studio=28, AutopsiBagas=29, SebabBagas=30, LaporanBagas=31,
        SaksiStudio=32, DakwaanStudio=33, AkhirStudio=34, ArsipStudio=35;
    readonly Pemeriksaan fotoBagas=new Pemeriksaan {
        sumber="Bagas", judul="STUDIO     •     BAGAS UTOMO",
        tanda=new[]{
            (new Rect(414,405,128,116),"Kemeja","Ada lubang kecil di dada kemeja Bagas. Dokter akan memeriksa cedera di baliknya."),
            (new Rect(463,331,304,93),"Negatif","Satu bingkai memperlihatkan Damar menerima amplop dari Hendro. Pin hitam terlihat di kerah keduanya."),
            (new Rect(748,423,120,90),"Selongsong","Selongsong ditemukan dekat kamera. Lab perlu membandingkannya dengan senjata yang disita."),
            (new Rect(917,386,180,153),"Kamera","Lensa retak. Di balik penutupnya ada kartu akses studio atas nama Sari.")
        }
    };
    readonly Pemeriksaan mejaBagas=new Pemeriksaan {
        sumber="AutopsiBagas", judul="AUTOPSI     •     BAGAS UTOMO",
        tanda=new[]{
            (new Rect(1057,540,153,145),"Kemeja","Lubang pada kain segaris dengan luka di dada. Tidak ada luka lain yang menjelaskan kematian."),
            (new Rect(695,95,163,167),"Rontgen","Bayangan logam terlihat di dada. Dokter mencatat cedera paru dan perdarahan berat."),
            (new Rect(770,545,144,138),"Proyektil","Dokter menyerahkan proyektil dari dada Bagas kepada tim balistik untuk diuji bersama selongsong.")
        }
    };
    Texture2D saksiStudio;
    readonly string[] namaStudio={"SARI    •    PRODUSER","DAMAR    •    KEAMANAN","NIKO    •    ASISTEN"};
    readonly string[] jawabStudio={
        "Kartu saya hilang kemarin. Cek kamera lobi. Saya sedang siaran dari sana saat terdengar letusan.",
        "Saya di pos sepanjang malam. Senjata saya juga terkunci di sana. Saya tidak kenal Hendro.",
        "Saya turun mengambil bahan cetak. Waktu balik, saya lihat Damar keluar dari studio sambil membawa pistol."
    };
    readonly string[] sanggahStudio={
        "Rekaman siaran terus berjalan. Sari terlihat di lobi saat suara tembakan terekam.",
        "Foto itu memang saya. Hendro membayar saya untuk mengambil negatifnya. Tapi saya tidak menembak Bagas!",
        "Di gudang ada kamera. Coba lihat rekamannya. Saya masih di bawah saat tembakan itu terdengar."
    };
    void PotretStudio(int orang,int sikap,Rect r)
    {
        if(!saksiStudio) saksiStudio=Resources.Load<Texture2D>("SaksiStudio");
        GUI.DrawTextureWithTexCoords(r,saksiStudio,new Rect((sikap+.01f)/3,(2-orang+.01f)/3,.98f/3,.98f/3));
    }
    Texture2D buktiStudio;
    readonly string[] judulStudio={"SIARAN LOBI","FOTO BAGAS","KAMERA GUDANG","UJI BALISTIK"};
    readonly string[] keteranganStudio={
        "Suara letusan terekam pada 22.16. Sari masih terlihat di lobi sepanjang siaran.",
        "Bagas memotret Hendro menyerahkan amplop kepada Damar. Ada pin hitam di kedua kerah.",
        "Jam kamera sudah diselaraskan. Niko terlihat di gudang sejak 22.12 hingga 22.19.",
        "Hasil lab mengaitkan proyektil dan selongsong dengan pistol yang disita dari loker Damar."
    };
    void BukaBukti(int nomor)
    {
        data.asalBukti=tahap; data.barisBukti=baris; data.lihat=nomor; Pindah(ArsipStudio);
    }
    void DetailStudio()
    {
        if(!buktiStudio) buktiStudio=Resources.Load<Texture2D>("BuktiStudio");
        Latar(meja,.76f);
        bool uji=data.asalBukti==SaksiStudio && data.barisBukti==1;
        int n=data.lihat;
        Tulis(new Rect(58,26,1080,68),uji?"PILIH BUKTI UNTUK "+namaStudio[data.saksi-1]:"ARSIP STUDIO",38,putih);
        Bingkai(new Rect(56,110,800,454),tinta,putih,4);
        GUI.DrawTextureWithTexCoords(new Rect(61,115,790,444),buktiStudio,new Rect((n%2)*.5f+.002f,(1-n/2)*.5f+.002f,.496f,.496f));
        for(int i=0;i<(data.asalBukti==SaksiStudio?3:4);i++)
        {
            var r=new Rect(885,110+116*i,337,103);
            Bingkai(r,tinta,i==n?emas:Sorot(r)?putih:baja);
            GUI.DrawTextureWithTexCoords(new Rect(r.x+7,r.y+7,154,89),buktiStudio,new Rect((i%2)*.5f+.002f,(1-i/2)*.5f+.002f,.496f,.496f));
            Tulis(new Rect(r.x+165,r.y,167,103),judulStudio[i],21,i==n?emas:putih,true);
            if(Klik(r)) {data.lihat=i;pesan="";Simpan();}
        }
        Tulis(new Rect(57,579,787,110),pesan==""?keteranganStudio[n]:pesan,24,putih,false,true);
        if(uji && Tombol(new Rect(885,460,337,66),"BATAL"))
        { Pindah(SaksiStudio);baris=1;Simpan();return; }
        if(!Tombol(new Rect(885,598,337,66),uji?"AJUKAN BUKTI":data.asalBukti==DakwaanStudio?"UJI TUDUHAN":"KEMBALI")) return;
        if(uji && n!=data.saksi-1) {pesan="Bukti ini menyangkut orang lain. Cocokkan wajah dan tempat dengan keterangan tadi.";return;}
        if(uji) data.alibi|=1<<n;
        Pindah(data.asalBukti);
        baris=uji?2:data.barisBukti;Simpan();
    }
    void PerkaraStudio()
    {
        if(tahap==ArsipStudio) { DetailStudio();return; }
        if(tahap==Studio) { PeriksaKorban(fotoBagas,AutopsiBagas);return; }
        if(tahap==AutopsiBagas) { PeriksaKorban(mejaBagas,SebabBagas);return; }
        if(tahap==SebabBagas || tahap==LaporanBagas) { HasilAutopsi();return; }
        if(tahap==PembukaStudio) {AdeganTim(true);return;}
        if(tahap==SaksiStudio && data.saksi>0 && baris>0) {PercakapanStudio(data.saksi-1);return;}
        if(tahap==AkhirStudio)
        {
            bool akhir=tahap==AkhirStudio;
            TampilkanFoto(fotoBagas,new Rect(0,0,1280,720));
            Kotak(new Rect(0,0,1280,720),new Color(.01f,.02f,.06f,.56f));
            Tokoh(akhir?0:1,akhir?0:2,false,true);
            Tulis(new Rect(55,48,870,90),akhir?"KASUS SELESAI":"NEGATIF TERAKHIR",59,putih);
            Tulis(new Rect(60,140,820,53),akhir?"DAMAR DITANGKAP":"JAKARTA PUSAT     •     DUA HARI KEMUDIAN",25,emas);
            Bingkai(new Rect(39,482,1200,208),tinta,baja);
            Tulis(new Rect(73,492,760,53),akhir?"IPTU ARGA":"IPDA NADIRA",25,emas);
            Tulis(new Rect(73,541,796,133),akhir?
                "Damar mengaku menembak Bagas saat berebut negatif. Di amplop pembayaran ada cap gudang di Sunda Kelapa. Siapa yang mengirimnya?":
                "Bagas yang memotret orang-orang berpin hitam itu. Tadi dia meneleponku soal satu foto yang belum dicetak. Sekarang dia ditemukan tewas di studio.",24,putih,false,true);
            if(akhir && Tombol(new Rect(917,383,286,70),"KE SUNDA KELAPA")) {MulaiWilayah(3);return;}
            if(Tombol(new Rect(921,533,276,61),akhir?"MENU UTAMA":"PERIKSA STUDIO")) Pindah(akhir?5:Studio);
            if(akhir && Tombol(new Rect(921,605,276,57),"LAPORAN AUTOPSI",false)) BukaBagas(AkhirStudio);
            return;
        }
        bool tuduh=tahap==DakwaanStudio;
        Latar(tuduh?meja:kantor,.66f);
        Tulis(new Rect(58,22,840,73),tuduh?"SIAPA YANG MENEMBAK BAGAS?":"PERIKSA TIGA ALIBI",42,putih);
        if(Tombol(new Rect(917,32,235,54),"LAPORAN AUTOPSI",false)) {BukaBagas(tahap);return;}
        if(tuduh && Tombol(new Rect(676,32,222,54),"ARSIP STUDIO",false)) {BukaBukti(3);return;}
        int aktif=data.saksi-1;
        for(int i=0;i<3;i++)
        {
            var r=new Rect(74+392*i,107,340,353);
            Bingkai(r,tinta,i==aktif?emas:Sorot(r)?putih:baja);
            PotretStudio(i,i!=aktif?0:tuduh||baris==2?2:1,new Rect(r.x+23,116,294,294));
            Tulis(new Rect(r.x,412,340,44),namaStudio[i],23,putih,true);
            if(!tuduh && (data.alibi&(1<<i))!=0) Centang(r.xMax-19,132);
            if(Klik(r)) {data.saksi=i+1;baris=tuduh?1:3;pesan="";Simpan();}
        }
        if(!tuduh)
        {
            Bingkai(new Rect(57,488,1165,126),tinta,baja);
            Tulis(new Rect(80,496,842,109),data.alibi==7?"Semua alibi sudah diperiksa. Hasil balistik sudah masuk.":"Pilih orang yang ingin kamu periksa.",23,putih,false,true);
            if(aktif>=0 && Tombol(new Rect(937,518,264,63),"TANYA LAGI"))
            {baris=3;Simpan();return;}
            if(data.alibi==7 && Tombol(new Rect(876,631,346,63),"HASIL BALISTIK"))
            {data.saksi=0;Pindah(DakwaanStudio);BukaBukti(3);}
            return;
        }
        Tulis(new Rect(65,467,1147,96),pesan==""?"Lab mencocokkan proyektil dan selongsong dengan pistol Damar. Kamera gudang menguatkan alibi Niko. Pilih tersangka dan bukti yang menghubungkannya dengan tembakan.":pesan,22,putih,false,true);
        if(Tombol(new Rect(65,588,285,64),"ALIBI",false)) {data.saksi=0;Pindah(SaksiStudio);return;}
        for(int j=0;j<3;j++)
        {
            if(!Tombol(new Rect(367+288*j,588,275,64),j==0?"KARTU AKSES":j==1?"NEGATIF":"UJI BALISTIK",false)) continue;
            if(aktif<0) pesan="Pilih salah satu potret sebelum mengajukan bukti.";
            else if(aktif==1 && j==2) {Pindah(AkhirStudio);return;}
            else pesan=aktif!=1?"Periksa lagi alibi dan kesaksian Niko.":j==1?"Negatif menjelaskan motifnya. Bukti apa yang mengaitkan senjatanya dengan tembakan?":"Kartu akses bisa berpindah tangan. Periksa hasil uji lab.";
        }
    }
    void BukaBagas(int asal)
    {
        data.asalBagas=asal; data.barisSaksi=baris; Pindah(LaporanBagas);
    }
}
