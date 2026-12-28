using UnityEngine;
using System.Collections;

// Latihan pembuka. Semua waktu dihitung dalam menit sejak tengah malam.
public sealed partial class Rekaman : MonoBehaviour
{
    int tahap=5, koreksi, pilihan = -1;
    string pesan = "";
    Texture2D kamar;
    readonly Texture2D[] mimik=new Texture2D[7];
    public static readonly string[] pemeran={"Arga","Nadira","Fajar","Sinta","Hendro","Maya","Reza"};
    readonly string[,] emosi={
        {"Tegas","Khawatir","Terkejut","Curiga","Marah","Lega"},
        {"Prihatin","Yakin","Menyelidik","Menegur","Terkejut","Menenangkan"},
        {"Gugup","Waspada","Terperanjat","Membela diri","Menyesal","Lega"},
        {"Menjelaskan","Menyimak","Terkejut","Marah","Sedih","Lega"},
        {"Bersaksi","Waspada","Terkejut","Membantah","Menyesal","Tersenyum"},
        {"Menjelaskan","Fokus","Terkejut","Marah","Berduka","Tersenyum"},
        {"Bersaksi","Menyimak","Terkejut","Membantah","Murung","Lega"}
    };
    int profil, pose;
    readonly Rect[] sasaran = {
        new Rect(126,353,98,82), new Rect(1116,365,80,76), new Rect(114,542,110,63),
        new Rect(1014,404,104,70), new Rect(581,579,158,110), new Rect(508,535,113,92)
    };
    readonly string[] benda={"Ponsel","Cangkir","Jam tangan","Foto","Kunci motor","Jejak sepatu"};
    readonly string[] catatan={
        "Layarnya retak. Pesan terakhir masuk pukul 21.15 saat listrik padam.",
        "Kopinya sudah dingin. Ada bekas bibir di tepi cangkir.",
        "Jarumnya berhenti. Jangan jadikan jam ini patokan waktu.",
        "Rizky menulis satu kata di balik foto ini. Saksi.",
        "Ada gantungan merah. Periksa motor yang masih terparkir.",
        "Tanah basah menempel di ubin. Jejaknya melewati kursi."
    };
    readonly bool[] ditemukan=new bool[6];
    int jumlah, fokus=-1, petunjuk=-1;
    static readonly Color putih = new Color32(239,247,255,255), redup = new Color32(161,189,207,255),
        biru = new Color32(83,216,247,255), gelap = new Color32(9,18,30,255), merah = new Color32(255,84,80,255);
    public static string Jam(int menit)
    {
        menit = (menit % 1440 + 1440) % 1440;
        return $"{menit / 60:00}.{menit % 60:00}";
    }
    public static bool Cocok(int selisih) => 21*60+7+selisih == 21*60+15;
    public static bool Benar(int jawaban) => jawaban == 1;

    Texture2D fajar, lorong, kantor, bintik, meja;
    bool balik;
    Font judul, isi;
    bool jeda;
    int baris;
    float mulai;
    static readonly Color emas = new Color32(255,194,49,255), tinta = new Color32(10,22,39,255),
        hijau = new Color32(75,235,175,255), baja = new Color32(42,67,94,255);
    float Waktu => Time.unscaledTime-mulai;
    void Start()
    {
        SiapkanCerita();
        Application.targetFrameRate=60;
        for(int i=0;i<pemeran.Length;i++)
            mimik[i]=Resources.Load<Texture2D>("Mimik"+pemeran[i]);
        meja=Resources.Load<Texture2D>("Meja");
        fajar=Resources.Load<Texture2D>("Fajar");
        kamar=Resources.Load<Texture2D>("Kamar");
        lorong=Resources.Load<Texture2D>("Lorong");
        kantor=Resources.Load<Texture2D>("Kantor");
        judul=Resources.Load<Font>("BarlowCondensed-Bold");
        isi=Resources.Load<Font>("Lato-Bold");
        bintik=new Texture2D(8,8);
        for(int y=0;y<8;y++) for(int x=0;x<8;x++)
            bintik.SetPixel(x,y,(x-4)*(x-4)+(y-4)*(y-4)<4 ? Color.white:Color.clear);
        bintik.Apply();
        mulai=Time.unscaledTime;
        SiapkanKasus();
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-ujiLayar")>=0) StartCoroutine(UjiLayar());
    }
    void Pindah(int tujuan)
    {
        if(patroli)patroli.Stop();
        tahap=tujuan; mulai=Time.unscaledTime; baris=0; pesan=""; pilihan=-1; jeda=balik=false;
        HentikanSuara();
        if(tujuan!=5 && tujuan!=6) Simpan();
        if(tujuan==0)
        {
            jumlah=koreksi=0; fokus=petunjuk=-1;
            System.Array.Clear(ditemukan,0,ditemukan.Length);
        }
    }
    IEnumerator UjiLayar()
    {
        yield return new WaitForSecondsRealtime(3);
        int[] urutan={0,1,2,3,4,4,2,4,0,5,2,6,6,6,2,2,7,7,0,8,9,10,11,12,13,14,15,16,17,18,19,19,20,21,18,6,6,6,6,23,24,25,26,27,28,29,30,31,32,33,34,35,35,36,37,38,39,40,41,36,42,43,43,43,43,32,32,32,45,46,46,44,44,47,47,43,44,45,46,44};
        for(int i=0;i<urutan.Length+62;i++)
        {
            if(i>=65){data.nomor=i<68?2:i>=77?4:i==70?5:i==71?20:i==72 || i==74?24:i==75?25:3;data.poin=0;if(i>=68)SiapkanNusantara();}
            if(i>=53 && i<=64) {data.nomor=i==59?21:i==60?25:3;SiapkanNusantara();}
            if(i<urutan.Length)Pindah(urutan[i]);
            else
            {
                int j=i-urutan.Length;
                if(j>=34)
                {
                    data.nomor=j<58?j-32:j==58?1:j==59?2:j==60?20:25;
                    data.lacak=0;
                    if(j<58) Pindah(Telusuri); else Tangkap(data.nomor);
                }
                else if(j>=10)
                {
                    data.nomor=j-8;
                    data.studio=data.fotoLokasi=0;
                    Pindah(j==10?Studio:FotoLanjutan);
                }
                else
                {
                    data.nomor=j==0?20:j==1?21:j==2?23:j==3?24:j==6?11:j==9?20:25;
                    Pindah(new[]{6,FotoLanjutan,MejaDokter,ArahanTim,PemeriksaanSaksi,Tamat,FotoLanjutan,Peta,ArahanTim,ArahanTim}[j]);
                    if(j==0){halaman=19;profil=(Jawaban+1)%3;pose=1;}
                    if(j==9) baris=1;
                    if(j==4){data.orang=Jawaban;baris=1;}
                }
            }
            if(i==54){data.petak=1<<BarangBenar;baris=BarangBenar+1;}
            if(i==55)data.medis=3;
            if(i==56){data.orang=Jawaban;data.wawancara=7;}
            if(i==57)data.barang=BarangBenar;
            if(i>=61 && i<=64){data.nomor=3+i-61;data.keping=27;}
            if(i==60){data.putusan=4;data.poin=2250;}
            if(i==30) baris=2;
            if(i==31) baris=4;
            if(i==34) tinjau=7;
            if(i==44) {data.studio=3;baris=2;}
            if(i==45) {data.bedah=7;baris=3;}
            if(i==48) {data.saksi=2;baris=0;data.alibi=3;}
            if(i>=65 && i<=67){data.saksi=i-64;baris=i==66?2:1;}
            if(i==68 || i==77){data.fotoLokasi=3;baris=2;}
            if(i==69){data.catatanDokter=5;baris=3;}
            if(i==78){data.catatanDokter=7;baris=3;}
            if(i==70){data.catatanDokter=3;baris=2;}
            if(i==72) baris=1;
            if(i==73 || i==74){data.orang=Jawaban;baris=i==73?1:2;}
            if(i==49) data.saksi=0;
            if(i==51) {data.asalBukti=SaksiStudio;data.saksi=2;data.barisBukti=1;data.lihat=1;}
            if(i==52) {data.asalBukti=DakwaanStudio;data.lihat=3;}
            if(i==39) {data.foto=1;baris=1;}
            if(i==40) {data.autopsi=3;baris=2;}
            if(i==42) data.asalLaporan=17;
            if(i>=28 && i<39) data.laporan=true;
            if(i>=35 && i<39) {profil=i-32;pose=0;}
            if(i>=11 && i<=13) { profil=i-11; pose=profil; }
            if(i==14 || i==15) { baris=1; pilihan=i==14?0:2; }
            if(i==17) baris=4;
            if(i==18) baris=1;
            if(i==5) Temukan(0);
            if(i==6) baris=1;
            if(i==7) { fokus=-1; petunjuk=3; }
            if(i==8) jeda=true;
            if(i==10) { baris=1; balik=true; }
            yield return new WaitForSecondsRealtime(.43f);
            ScreenCapture.CaptureScreenshot("Tampilan"+i+".png");
            yield return new WaitForSecondsRealtime(.25f);
        }
        Application.Quit();
    }
    void Kotak(Rect r,Color warna,float radius=0)
    {
        GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,warna,0,radius);
    }
    void Titik(Rect r)
    {
        GUI.color=new Color(1,1,1,.07f);
        GUI.DrawTextureWithTexCoords(r,bintik,new Rect(0,0,r.width/8,r.height/8));
        GUI.color=Color.white;
    }
    void PutarLokal(float sudut,Vector2 titik)
    {
        GUI.matrix=GUI.matrix*Matrix4x4.Translate(titik)*Matrix4x4.Rotate(Quaternion.Euler(0,0,sudut))*Matrix4x4.Translate(-titik);
    }
    void Garis(float x,float y,float a,float b,float tebal,Color warna)
    {
        var asal=GUI.matrix;
        PutarLokal(Mathf.Atan2(b-y,a-x)*Mathf.Rad2Deg,new Vector2(x,y));
        Kotak(new Rect(x,y-tebal/2,Vector2.Distance(new Vector2(x,y),new Vector2(a,b)),tebal),warna,tebal/2);
        GUI.matrix=asal;
    }
    void Tulis(Rect r,string teks,int ukuran,Color warna,bool tengah=false,bool dialog=false)
    {
        var gaya=new GUIStyle { font=dialog?isi:judul,fontSize=ukuran,wordWrap=true,
            alignment=tengah?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft,richText=true };
        gaya.normal.textColor=warna;
        GUI.Label(r,teks,gaya);
    }
    Rect Dalam(Rect r,float jarak) => new Rect(r.x+jarak,r.y+jarak,r.width-2*jarak,r.height-2*jarak);
    void Bingkai(Rect r,Color warna,Color batas,float radius=10)
    {
        Kotak(new Rect(r.x+2,r.y+5,r.width,r.height),new Color(0,0,0,.6f),radius);
        Kotak(r,batas,radius);
        Kotak(Dalam(r,2),warna,radius-2);
    }
    bool Sorot(Rect r) => GUI.enabled && r.Contains(Event.current.mousePosition);
    bool Klik(Rect r)
    {
        if(ujiKlik && GUI.enabled && Event.current.type==EventType.Repaint && r.Contains(titikUji))
        {
            titikUji=Vector2.negativeInfinity;
            return true;
        }
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    bool Tombol(Rect r,string teks,bool utama=true)
    {
        var warna=Sorot(r)?putih:utama?emas:baja;
        var huruf=utama||Sorot(r)?tinta:putih;
        Bingkai(r,warna,utama?tinta:redup);
        Kotak(new Rect(r.x+7,r.y+3,r.width-14,2),new Color(1,1,1,.36f));
        Tulis(r,teks,24,huruf,true);
        return Klik(r);
    }
    void Centang(float x,float y)
    {
        Kotak(new Rect(x-15,y-15,30,30),hijau,15);
        Garis(x-8,y,x-2,y+6,4,tinta); Garis(x-2,y+6,x+9,y-6,4,tinta);
    }
    void Foto(Rect r,int i)
    {
        var a=sasaran[i];
        float lebar=Mathf.Max(a.width,a.height*r.width/r.height);
        float tinggi=lebar*r.height/r.width;
        GUI.DrawTextureWithTexCoords(r,kamar,new Rect((a.center.x-lebar/2)/1280,1-(a.center.y+tinggi/2)/720,lebar/1280,tinggi/720));
    }
    void Temukan(int i)
    {
        fokus=i; petunjuk=-1;
        if(!ditemukan[i]) { ditemukan[i]=true; jumlah++; efek.PlayOneShot(ambil,.25f); Simpan(); }
    }
    void Kamar()
    {
        GUI.DrawTexture(new Rect(0,0,1280,720),kamar);
        bool bebas=fokus<0;
        GUI.enabled=!jeda && bebas;
        Kotak(new Rect(0,0,1280,115),new Color(.02f,.05f,.09f,.92f));
        Titik(new Rect(0,0,1280,112));
        Kotak(new Rect(0,112,1280,3),emas);
        Tulis(new Rect(25,12,182,42),"KAMAR RIZKY",31,putih);
        Tulis(new Rect(26,49,170,28),jumlah+" DARI 6 BUKTI",19,emas);
        for(int i=0;i<6;i++)
        {
            Kotak(new Rect(26+24*i,84,20,7),i<jumlah?hijau:baja,2);
            Rect kartu=new Rect(194+i*137,9,123,95);
            bool aktif=Sorot(kartu)||petunjuk==i;
            var warna=ditemukan[i]?hijau:aktif?emas:putih;
            if(aktif) kartu.y-=4;
            Bingkai(kartu,tinta,warna,7);
            Foto(new Rect(kartu.x+4,kartu.y+4,115,60),i);
            Tulis(new Rect(kartu.x,kartu.y+62,123,31),benda[i],21,warna,true);
            if(ditemukan[i]) Centang(kartu.xMax-13,kartu.y+13);
            if(Klik(kartu))
            {
                if(ditemukan[i]) Temukan(i);
                else petunjuk=petunjuk==i?-1:i;
            }
        }
        Rect bantuan=new Rect(1029,17,143,80);
        Bingkai(bantuan,Sorot(bantuan)?putih:emas,tinta);
        if(jumlah<6)
        {
            Kotak(new Rect(1081,27,28,28),tinta,14);
            Kotak(new Rect(1085,31,20,20),emas,10);
            Garis(1104,50,1116,61,6,tinta);
        }
        Tulis(new Rect(1029,jumlah<6?57:17,143,jumlah<6?34:80),jumlah<6?"PETUNJUK":"BUKA CCTV",23,tinta,true);
        if(Klik(bantuan))
        {
            if(jumlah==6) Pindah(1);
            else petunjuk=System.Array.IndexOf(ditemukan,false);
        }
        for(int i=0;i<6;i++)
        {
            Rect r=sasaran[i];
            if(petunjuk==i)
            {
                var k=Dalam(r,-7-4*Mathf.Sin(Time.unscaledTime*5));
                GUI.DrawTexture(k,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,emas,4,16);
            }
            if(ditemukan[i]) Centang(r.xMax-5,r.y+8);
            if(Klik(r)) Temukan(i);
        }
        GUI.enabled=!jeda;
        if(fokus<0) return;
        Kotak(new Rect(0,0,1280,720),new Color(.01f,.03f,.08f,.78f));
        var awal=GUI.matrix;
        PutarLokal(-5,new Vector2(364,350));
        float tinggi=405*sasaran[fokus].height/sasaran[fokus].width;
        Bingkai(new Rect(144,323-tinggi/2,435,tinggi+78),putih,putih,3);
        Foto(new Rect(159,338-tinggi/2,405,tinggi),fokus);
        Tulis(new Rect(162,344+tinggi/2,390,45),"BUKTI     "+(fokus+1).ToString("00"),24,tinta);
        GUI.matrix=awal;
        Tulis(new Rect(648,188,520,83),benda[fokus].ToUpperInvariant(),57,emas);
        Tulis(new Rect(650,278,480,125),catatan[fokus],26,putih,false,true);
        if(Tombol(new Rect(650,438,245,60),"KEMBALI KE TKP")) fokus=-1;
    }
    // Setiap lembar berisi dua baris. Hindari piksel tepi dari ekspresi tetangga.
    void Wajah(int orang,int ekspresi,Rect tujuan)
    {
        int kolom=ekspresi%3;
        int x=orang==2?(kolom==0?29:kolom==1?523:1015):kolom*512+2;
        int lebar=orang==2?488:508;
        int y=ekspresi<3?2:516;
        GUI.DrawTextureWithTexCoords(tujuan,PotretDinas(orang),
            new Rect(x/1536f,1-(y+502)/1024f,lebar/1536f,502/1024f));
    }
    void Tokoh(int orang,int ekspresi,bool kiri,bool aktif)
    {
        float geser=55*Mathf.Pow(1-Mathf.Clamp01(Waktu*4),2);
        GUI.color=aktif?Color.white:new Color(.76f,.8f,.86f);
        float sisi=aktif?505:480;
        float pusat=kiri?270-geser:1000+geser;
        var bidang=new Rect(pusat-sisi/2,563-sisi,sisi,sisi);
        Wajah(orang,ekspresi,bidang);
        GUI.color=Color.white;
    }
    readonly int[] contohSuara={12,4,10,15,20,21,24};
    void Galeri()
    {
        GUI.DrawTexture(new Rect(0,0,1280,720),meja);
        Kotak(new Rect(0,0,1280,720),new Color(.02f,.06f,.12f,.83f));
        if(halaman>0){GaleriSaksi();return;}
        if(Tombol(new Rect(43,36,249,53),"SAKSI LAIN  >",false))
        {ucapan.Stop();terakhir=-1;halaman=1;profil=pose=0;return;}
        for(int i=0;i<pemeran.Length;i++)
            if(Tombol(new Rect(313+i*105,36,98,53),pemeran[i].ToUpperInvariant(),profil==i))
            { ucapan.Stop(); terakhir=-1; profil=i; pose=0; }
        if(Tombol(new Rect(1065,36,159,53),"KEMBALI",false) ||
            (Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Escape))
        { Pindah(5); return; }
        Wajah(profil,pose,new Rect(34,121,490,490));
        Kotak(new Rect(34,611,490,4),emas);
        Tulis(new Rect(34,621,305,59),pemeran[profil]+"  •  "+emosi[profil,pose],25,putih,true);
        if(Tombol(new Rect(340,626,184,52),ucapan.mute?"SUARA MATI":ucapan.isPlaying?"HENTIKAN":"DENGAR",false))
        {
            bool berjalan=ucapan.isPlaying && !ucapan.mute;
            ucapan.Stop();
            terakhir=-1;
            if(ucapan.mute) AturSuara(false);
            if(!berjalan) Ucapkan(contohSuara[profil]);
        }
        for(int i=0;i<6;i++)
        {
            var r=new Rect(535+(i%3)*233,132+(i/3)*270,219,249);
            Bingkai(r,tinta,pose==i||Sorot(r)?emas:baja);
            Wajah(profil,i,new Rect(r.x+9,r.y+5,201,201));
            Tulis(new Rect(r.x,r.y+205,219,42),emosi[profil,i],23,pose==i?emas:putih,true);
            if(Klik(r)) pose=i;
        }
    }
    void Lokasi(string lokasi)
    {
        Kotak(new Rect(0,18,285,49),tinta);
        Kotak(new Rect(0,66,285,3),emas);
        Tulis(new Rect(22,17,260,48),lokasi,24,putih);
    }
    void Dialog()
    {
        bool awal=tahap==0, tanya=tahap==2, kiri=baris==0 && tahap!=3;
        bool jawab=tanya && baris==1;
        string nama=kiri?(awal?"IPTU ARGA PRATAMA":"FAJAR     •     JURNALIS"):"IPDA NADIRA WICAKSANA";
        int nomor=awal?(kiri?0:1):tahap==3?6:kiri?2:pilihan==0?4:pilihan==2?5:3;
        string kalimat=naskah[nomor];
        if(nomor==2) kalimat+="     <color=#FFC434>Alibi  •  sebelum 21.30</color>";
        if(nomor==3 || nomor==5) kalimat+="     <color=#FFC434>Waktu keluar  •  21.34</color>";
        Ucapkan(nomor);
        int reaksi=awal?(kiri?0:1):tahap==3?4:kiri?0:pilihan==0?3:balik?2:1;
        int sikap=awal?(kiri?0:1):tahap==3?1:kiri?0:pilihan==0?3:pilihan==2?4:2;
        Tokoh(awal?0:2,reaksi,true,kiri);
        Tokoh(1,sikap,false,!kiri);
        Lokasi(awal?"JAKARTA SELATAN    23.47":"RUANG PEMERIKSAAN");
        if(jawab || tahap==3)
        {
            var lama=GUI.matrix;
            PutarLokal(-4,new Vector2(625,308));
            Bingkai(new Rect(514,165,222,272),putih,putih,3);
            Kotak(new Rect(522,173,206,190),baja);
            if(balik) GUI.DrawTexture(new Rect(522,173,206,190),lorong,ScaleMode.ScaleAndCrop);
            else GUI.DrawTextureWithTexCoords(new Rect(522,173,206,190),fajar,new Rect(.15f,.57f,.7f,.43f));
            Tulis(new Rect(517,362,216,34),balik?"CCTV    •    KELUAR 21.34":"FAJAR    •    JURNALIS",21,tinta,true);
            Tulis(new Rect(517,392,216,35),balik?"LIHAT ALIBI":"ALIBI SEBELUM 21.30",21,new Color32(164,38,28,255),true);
            Kotak(new Rect(608,152,37,25),emas,4);
            GUI.matrix=lama;
            if(Tombol(new Rect(536,447,178,39),balik?"FOTO SAKSI":"LIHAT CCTV")) balik=!balik;
        }
        float y=jawab?490:548;
        Kotak(new Rect(0,681,1280,40),tinta);
        Bingkai(new Rect(40,y,1200,699-y),tinta,putih,14);
        Titik(new Rect(48,y+6,1184,690-y));
        float namaX=kiri?69:865;
        Bingkai(new Rect(namaX,y-31,345,52),emas,tinta,7);
        Tulis(new Rect(namaX,y-32,345,52),nama,26,tinta,true);
        if(!jawab)
        {
            Tulis(new Rect(85,y+23,810,109),kalimat,28,putih,false,true);
            if(Tombol(new Rect(946,y+45,245,68),tahap==3?"TANYA FAJAR":kiri?"LANJUT   >":"FOTO KORBAN"))
            {
                if(tahap==3) Pindah(7);
                else if(kiri) baris=1;
                else Pindah(awal?FotoKorban:0);
            }
        }
        else
        {
            Tulis(new Rect(79,512,1130,82),kalimat,26,putih,false,true);
            string[] opsi={"PASTI PELAKUNYA","ALIBI BERTENTANGAN","ALIBI SESUAI"};
            for(int i=0;i<3;i++)
                if(Tombol(new Rect(79+i*381,604,360,65),opsi[i],false))
                {
                    if(Benar(i)) Pindah(3);
                    else pilihan=i;
                }
        }
    }
    // Kesaksian lanjutan hanya terbuka setelah alibi berhasil diuji.
    readonly (int kiri,int kanan,bool bicaraKiri)[] lanjutan={
        (4,2,false),(0,0,true),(1,1,false),(0,4,true),
        (5,5,false),(2,4,true),(3,1,false),(5,5,true)
    };
    void Kesaksian()
    {
        var adegan=lanjutan[baris];
        Ucapkan(7+baris);
        bool argaHadir=baris>=5;
        string nama=adegan.bicaraKiri?(argaHadir?"IPTU ARGA PRATAMA":"FAJAR     •     JURNALIS"):"IPDA NADIRA WICAKSANA";
        Tokoh(argaHadir?0:2,adegan.kiri,true,adegan.bicaraKiri);
        Tokoh(1,adegan.kanan,false,!adegan.bicaraKiri);
        Lokasi(argaHadir?"SEUSAI PEMERIKSAAN":"RUANG PEMERIKSAAN");
        Bingkai(new Rect(40,548,1200,151),tinta,putih,14);
        Titik(new Rect(48,554,1184,142));
        var pelat=new Rect(adegan.bicaraKiri?69:865,517,345,52);
        Bingkai(pelat,emas,tinta,7);
        Tulis(pelat,nama,26,tinta,true);
        Tulis(new Rect(85,571,810,109),naskah[7+baris],26,putih,false,true);
        bool selesai=baris==lanjutan.Length-1;
        if(Tombol(new Rect(946,593,245,68),selesai?"KE WARUNG":"LANJUT   >"))
        {
            if(selesai) Pindah(8);
            else if(++baris==5) mulai=Time.unscaledTime;
        }
    }
    void Kamera()
    {
        Kotak(new Rect(0,0,1280,720),new Color(0,.03f,.06f,.62f));
        Bingkai(new Rect(88,67,1104,580),tinta,baja,16);
        Tulis(new Rect(133,88,950,60),"KOREKSI JAM CCTV",40,putih);
        Kotak(new Rect(133,166,570,298),baja);
        GUI.color=new Color(.52f,.86f,.86f);
        GUI.DrawTexture(new Rect(137,170,562,290),lorong,ScaleMode.ScaleAndCrop);
        GUI.color=Color.white;
        for(int i=0;i<72;i++) Kotak(new Rect(137,170+i*4,562,1),new Color(0,0,0,.23f));
        Kotak(new Rect(150,182,208,44),tinta,4);
        Kotak(new Rect(162,196,15,15),merah,8);
        Tulis(new Rect(188,182,169,44),"GERBANG KOS",22,putih);
        Kotak(new Rect(552,392,133,55),tinta);
        Tulis(new Rect(552,392,133,55),Jam(1286+koreksi),35,putih,true);
        Tulis(new Rect(755,164,385,41),"CATATAN LISTRIK",24,redup);
        Tulis(new Rect(751,198,380,82),"21.15",70,putih);
        Tulis(new Rect(755,297,400,41),"PEMADAMAN DI CCTV",24,emas);
        Tulis(new Rect(751,330,385,82),Jam(1267+koreksi),70,Cocok(koreksi)?hijau:emas);
        Tulis(new Rect(755,416,374,41),koreksi.ToString("+0;-0;0")+" menit",24,putih);
        if(Tombol(new Rect(133,488,71,55),"-",false)) koreksi=Mathf.Max(-15,koreksi-1);
        if(Tombol(new Rect(1069,488,71,55),"+",false)) koreksi=Mathf.Min(15,koreksi+1);
        for(int j=0;j<=30;j++) Kotak(new Rect(236+j*26.7f,491,3,j%5==0?15:7),j==23?emas:baja);
        koreksi=Mathf.RoundToInt(GUI.HorizontalSlider(new Rect(230,513,814,30),koreksi,-15,15));
        Tulis(new Rect(134,561,720,58),pesan==""?"Geser jam kamera hingga kedua waktu cocok.":pesan,22,putih,false,true);
        if(Tombol(new Rect(881,561,260,58),"PERIKSA WAKTU"))
        {
            if(Cocok(koreksi)) Pindah(2);
            else pesan="Jamnya masih berbeda. Sesuaikan lagi.";
        }
    }
    void Menu()
    {
        GUI.DrawTexture(new Rect(0,0,1280,720),meja);
        var awal=GUI.matrix;
        PutarLokal(-4,new Vector2(280,330));
        Kotak(new Rect(82,212,230,37),emas);
        Tulis(new Rect(82,211,230,37),"JAKARTA SELATAN",24,tinta,true);
        Tulis(new Rect(75,246,520,104),"TERAKHIR",103,putih);
        Tulis(new Rect(75,333,520,104),"TERLIHAT",103,putih);
        Kotak(new Rect(83,443,356,6),merah);
        GUI.matrix=awal;
        if(AdaSimpanan && Tombol(new Rect(95,474,307,46),"LANJUTKAN")) Muat();
        if(Tombol(new Rect(95,526,307,50),"KASUS BARU"))
        {
            if(AdaSimpanan && !pengujian) Pindah(22);
            else Baru();
        }
        if(Tombol(new Rect(95,584,307,52),"GALERI TOKOH",false)) Pindah(6);
        var keluar=new Rect(95,642,307,50);
        Tulis(keluar,"KELUAR",22,Sorot(keluar)?emas:putih,true);
        if(Klik(keluar)) Application.Quit();
    }
    void OnGUI()
    {
        float skala=Mathf.Min(Screen.width/1280f,Screen.height/720f);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*skala)/2,(Screen.height-720*skala)/2),Quaternion.identity,Vector3.one*skala);
        GUI.BeginGroup(new Rect(0,0,1280,720));
        if(tahap==5) { Menu(); GUI.EndGroup(); return; }
        if(tahap==6) { Galeri(); GUI.EndGroup(); return; }
        var aksi=Event.current;
        if(aksi.type==EventType.KeyDown && aksi.keyCode==KeyCode.Escape)
        {
            if(tahap==22) Pindah(5);
            else if(detail>=0 && !jeda) detail=-1;
            else if(tinjau>=0 && !jeda) tinjau=-1;
            else if(fokus>=0 && !jeda) fokus=-1;
            else jeda=!jeda;
            aksi.Use();
        }
        GUI.enabled=!jeda;
        tampilUlang=false;
        if(tahap>=8) Perkara();
        else if(tahap==4) Kamar();
        else
        {
            GUI.DrawTexture(new Rect(0,0,1280,720),tahap==0?kamar:kantor);
            Kotak(new Rect(0,0,1280,720),new Color(.01f,.02f,.06f,.25f));
            if(tahap==1) Kamera(); else if(tahap==7) Kesaksian(); else Dialog();
        }
        GUI.enabled=true;
        if(jeda)
        {
            Kotak(new Rect(0,0,1280,720),new Color(0,.02f,.06f,.8f));
            Bingkai(new Rect(400,103,480,427),tinta,emas);
            Tulis(new Rect(401,115,478,63),"JEDA",45,putih,true);
            if(Tombol(new Rect(450,181,184,65),musik.mute?"MUSIK MATI":"MUSIK AKTIF",false))
            { musik.mute=!musik.mute; PlayerPrefs.SetInt("Musik",musik.mute?1:0); }
            if(Tombol(new Rect(646,181,184,65),ucapan.mute?"SUARA MATI":"SUARA AKTIF",false))
            AturSuara(!ucapan.mute);
            if(Tombol(new Rect(450,250,380,34),tersimpan?"TERSIMPAN":"SIMPAN",false)) { Simpan(); tersimpan=true; }
            if(Tombol(new Rect(450,289,380,58),"LANJUTKAN")) jeda=false;
            if(Tombol(new Rect(450,364,380,58),"MENU UTAMA",false)) {Simpan(); Pindah(5);}
            if(Tombol(new Rect(450,439,380,58),"KELUAR DARI GAME",false)) Application.Quit();
        }
        else
        {
            if(tampilUlang && terakhir>=0 && !ucapan.mute && Tombol(new Rect(993,29,177,54),"DENGAR LAGI",false))
            {
                ucapan.Stop();
                ucapan.Play();
            }
            Rect ikon=new Rect(1190,25,63,63);
            Bingkai(ikon,Sorot(ikon)?baja:tinta,putih,31);
            for(int i=0;i<2;i++) Kotak(new Rect(1210+i*15,43,8,27),putih,2);
            if(Klik(ikon)) {tersimpan=false; jeda=true;}
        }
        GUI.EndGroup();
    }
}
