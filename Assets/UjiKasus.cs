using System.Collections;
using UnityEngine;

// Jalur uji memicu kontrol di koordinat acuan. Penyimpanan terisolasi di memori.
public sealed partial class Rekaman
{
    IEnumerator Tekan(float x,float y)
    {
        titikUji=new Vector2(x,y);
        for(int i=0;i<90 && titikUji.x>=0;i++) yield return null;
        if(titikUji.x>=0)
        {
            Debug.LogError($"Kontrol tidak ditemukan di {x},{y} tahap {tahap} baris {baris}");
            Application.Quit(2);
        }
        yield return null;
    }
    IEnumerator UjiFoto(Pemeriksaan cek)
    {
        foreach(var titik in cek.tanda)
            yield return Tekan(39+titik.area.center.x*969/1280,32+titik.area.center.y*544/720);
        yield return Tekan(1035,643);
    }
    IEnumerator UjiKasus()
    {
        yield return new WaitForSecondsRealtime(2);
        ucapan.mute=false;
        yield return Tekan(185,608);
        for(int i=0;i<pemeran.Length;i++)
        {
            yield return Tekan(360+i*105,54);
            yield return Tekan(422,650);
            yield return new WaitForSecondsRealtime(.25f);
            if(profil!=i || !ucapan.isPlaying || terakhir!=contohSuara[i] || musik.volume>.055f)
                Debug.LogError("Pratinjau suara gagal untuk "+pemeran[i]);
            yield return Tekan(422,650);
            if(ucapan.isPlaying) Debug.LogError("Suara galeri belum berhenti");
        }
        // Buka tiga nama pada setiap halaman. Seluruh enam pose digambar serentak.
        yield return Tekan(115,60);
        for(int h=1;h<=24;h++)
        {
            for(int j=0;j<3;j++)
            {
                yield return Tekan(132+392*j,131);
                yield return Tekan(1100,534);
                if(halaman!=h || profil!=j || pose!=5) Debug.LogError("Galeri gagal "+h);
            }
            if(h<24)yield return Tekan(1010,50);
        }
        Debug.Log("GALERI 24 HALAMAN DIPERIKSA");
        for(int i=3;i<=100;i++)
        {
            var lama=new Catatan{nomor=i,layar=Vonis,petak=7,wawancara=7,medis=3,poin=9000};
            Migrasi(lama);
            if(lama.nomor>25 || asal[lama.nomor-1]<i || (i>=5 && (lama.layar!=Peta || lama.petak!=0)))
                Debug.LogError("Migrasi gagal "+i);
        }
        yield return Tekan(1120,60);
        yield return Tekan(163,550);
        yield return new WaitForSecondsRealtime(.7f);
        yield return Tekan(1060,50);
        if(!ucapan.isPlaying || terakhir!=33 || ucapan.time>.6f)
            Debug.LogError("Putar ulang panggilan gagal");
        for(int i=0;i<3;i++) yield return Tekan(1025,628);
        yield return Tekan(242,254);
        yield return Tekan(634,260);
        yield return Tekan(530,493);
        if(data.foto!=7) Debug.LogError("Foto korban tidak lengkap");
        yield return Tekan(1050,638);
        foreach(var r in sasaran)
        {
            yield return Tekan(r.center.x,r.center.y);
            yield return Tekan(754,475);
        }
        yield return Tekan(1100,56);
        yield return Tekan(941,581);
        for(int i=0;i<8;i++) yield return Tekan(1103,511);
        yield return Tekan(941,581);
        yield return Tekan(1025,628);
        yield return Tekan(591,462);
        yield return Tekan(178,636);
        yield return Tekan(946,636);
        yield return Tekan(550,636);
        for(int i=0;i<9;i++) yield return Tekan(1025,628);
        for(int i=0;i<4;i++)
        {
            for(int j=0;j<3;j++)
            {
                var r=jejak[i*3+j].area;
                yield return Tekan(r.center.x,r.center.y);
                yield return Tekan(739,488);
            }
            if(i==1)
            {
                Simpan(); data=new Catatan(); Muat();
                if(data.temuan!=63) Debug.LogError("Pemulihan temuan gagal");
            }
            yield return Tekan(900,57);
            yield return Tekan(1025,628);
            yield return Tekan(163,628);
            yield return Tekan(1025,628);
            yield return Tekan(547,628);
            yield return Tekan(1025,628);
            yield return Tekan(980,628);
        }
        yield return Tekan(450,630);
        yield return Tekan(960,630);
        for(int i=0;i<2;i++) yield return Tekan(1025,628);
        yield return Tekan(187,268);
        yield return Tekan(390,108);
        Simpan(); data=new Catatan(); Muat();
        if(data.autopsi!=3 || baris!=2 || tahap!=RuangAutopsi) Debug.LogError("Pemulihan autopsi gagal");
        yield return Tekan(640,470);
        yield return Tekan(850,460);
        yield return Tekan(1045,646);
        yield return Tekan(150,620);
        yield return Tekan(979,620);
        if(data.laporan || tahap!=SebabKematian) Debug.LogError("Sebab kematian salah diterima");
        yield return Tekan(600,620);
        yield return Tekan(230,621);
        foreach(int x in new[]{123,550,951,123}) yield return Tekan(x,331);
        yield return Tekan(961,628);
        yield return Tekan(700,60);
        if(tahap!=Laporan) Debug.LogError("Laporan tidak terbuka");
        yield return Tekan(225,625);
        yield return Tekan(902,60);
        yield return Tekan(231,168);
        yield return Tekan(946,570);
        yield return Tekan(177,170);
        yield return Tekan(571,410);
        yield return Tekan(934,530);
        yield return Tekan(953,636);
        if(tahap!=18) Debug.LogError("Tuduhan keliru diterima");
        yield return Tekan(598,170);
        yield return Tekan(953,636);
        for(int i=0;i<6;i++) yield return Tekan(1025,628);
        if(tahap==20 && data.laporan && data.autopsi==15 && data.tanya==255 && data.temuan==4095 && jumlah==6)
            Debug.Log("UJI KASUS LULUS");
        else Debug.LogError($"Uji gagal pada tahap {tahap}");
        yield return Tekan(263,655);
        for(int j=0;j<2;j++) yield return Tekan(1025,628);
        foreach(var cek in new[]{fotoBagas,mejaBagas})
        {
            foreach(var titik in cek.tanda)
                yield return Tekan(39+titik.area.center.x*969/1280,32+titik.area.center.y*544/720);
            yield return Tekan(1035,643);
        }
        yield return Tekan(170,615);
        if(tahap!=SebabBagas) Debug.LogError("Autopsi Bagas gagal");
        yield return Tekan(585,620);
        yield return Tekan(177,620);
        for(int i=0;i<3;i++)
        {
            yield return Tekan(186+392*i,297);
            for(int j=0;j<3;j++) yield return Tekan(1025,628);
            yield return Tekan(1000,630);
            if(tahap!=ArsipStudio) Debug.LogError("Bukti saksi keliru diterima");
            yield return Tekan(1000,150+116*i);
            yield return Tekan(1000,630);
            if(i<2) yield return Tekan(1025,628);
        }
        yield return Tekan(1018,60);
        Simpan(); data=new Catatan(); Muat();
        yield return Tekan(202,626);
        if(tahap!=SaksiStudio || baris!=2 || data.alibi!=7) Debug.LogError("Pemulihan saksi gagal");
        yield return Tekan(1025,628);
        yield return Tekan(1040,660);
        yield return Tekan(1015,625);
        yield return Tekan(771,55);
        yield return Tekan(1015,625);
        yield return Tekan(188,300);
        yield return Tekan(1020,611);
        yield return Tekan(571,310);
        yield return Tekan(738,611);
        if(tahap!=DakwaanStudio) Debug.LogError("Bukti keliru diterima");
        yield return Tekan(1030,610);
        if(tahap==AkhirStudio && data.studio==15 && data.bedah==7) Debug.Log("UJI STUDIO LULUS");
        else Debug.LogError("Studio gagal");
        yield return Tekan(1010,415);
        QualitySettings.vSyncCount=0;
        Application.targetFrameRate=240;
        for(int n=3;n<=25;n++)
        {
            if(tahap!=Peta || data.nomor!=n) {Debug.LogError("Peta gagal "+n);Application.Quit(2);yield break;}
            yield return Tekan(959,613);
            for(int j=0;j<2;j++) yield return Tekan(1025,628);
            yield return UjiFoto(FotoAktif());
            for(int i=0;i<3;i++)
            {
                var r=Letak(i);
                yield return Tekan(r.center.x,r.center.y);
            }
            yield return Tekan(973,615);
            if(ModeAnalisis==2)
            {
                for(int i=0;i<4;i++)
                {
                    int j=(data.keping>>(2*i))&3;
                    if(j==i) continue;
                    yield return Tekan(715+i%2*222,250+i/2*222);
                    yield return Tekan(715+j%2*222,250+j/2*222);
                }
            }
            else for(int i=0;i<(ModeAnalisis==3?3:1);i++) yield return Tekan(709,305+96*((Tepat+i)%3));
            yield return UjiFoto(PemeriksaanAktif());
            yield return Tekan(681,175);
            yield return Tekan(681,364);
            if(n%10==0)
            {
                yield return Tekan(134+239*((Kini.sebab+1)%5),615);
                if(tahap!=Dokter) Debug.LogError("Autopsi salah diterima "+n);
            }
            yield return Tekan(134+239*Kini.sebab,615);
            for(int i=0;i<3;i++)
            {
                yield return Tekan(158+396*i,230);
                yield return Tekan(1025,628);
                if(i==0 && n%10==0)
                {
                    yield return Tekan(1025,i==Jawaban?587:651);
                    if(baris!=1 || data.wawancara!=0) Debug.LogError("Alibi keliru diterima "+n);
                }
                yield return Tekan(1025,i==Jawaban?651:587);
                yield return Tekan(1025,628);
            }
            yield return Tekan(997,633);
            if(n%5==0)
            {
                Simpan();data=new Catatan();Muat();
                if(tahap!=Vonis || data.nomor!=n || data.petak!=7 || data.medis!=3 || data.wawancara!=7)
                    Debug.LogError("Simpanan gagal "+n);
                yield return Tekan(158+396*((Jawaban+1)%3),234);
                yield return Tekan(158+396*BarangBenar,451);
                yield return Tekan(1018,640);
                if(tahap!=Vonis) Debug.LogError("Tuduhan keliru diterima "+n);
            }
            yield return Tekan(158+396*Jawaban,234);
            yield return Tekan(158+396*BarangBenar,451);
            yield return Tekan(1018,640);
            if(tahap!=PenutupWilayah || BendaBaru(BarangBenar)!=Kini.kunci) Debug.LogError("Penutup gagal "+n);
            Debug.Log("KASUS LULUS "+n+" "+Kini.nama);
            if(n==batas[Wilayah]) yield return Tekan(177+394*(Wilayah%3),625);
            else yield return Tekan(976,630);
        }
        int[] jalur={10,1000,100000,505,30304};
        for(int i=0;i<5;i++) if(PilihAkhir(jalur[i],2250)!=i) Debug.LogError("Akhir gagal "+i);
        if(tahap==Tamat && data.putusan==4) Debug.Log("KAMPANYE LULUS 25");
        else Debug.LogError("Penutup nasional gagal");
        Application.Quit();
    }
}
