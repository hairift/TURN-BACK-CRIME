using UnityEngine;

public sealed partial class Rekaman
{
    const int ArahanTim=44, FotoLanjutan=45, MejaDokter=46, PemeriksaanSaksi=47;
    readonly string[] pangkat={"IPDA","IPTU","AKP","KOMPOL"};
    int Jenjang(int orang) => (orang==0?1:0)+(data.nomor>=20?1:0)+(data.nomor>=24?1:0);
    string NamaTim(int orang) => pangkat[Jenjang(orang)]+(orang==0?" ARGA PRATAMA":" NADIRA WICAKSANA");

    // Pusat pangkat pada bahu kiri dan kanan per pose dalam atlas 1536 x 1024.
    static readonly Vector4[,] bahu={
        {new Vector4(113,313,398,315),new Vector4(113,313,397,315),new Vector4(113,313,397,315),
         new Vector4(113,313,398,315),new Vector4(113,313,398,315),new Vector4(113,313,397,315)},
        {new Vector4(150,327,399,327),new Vector4(145,326,396,328),new Vector4(144,325,396,329),
         new Vector4(151,326,401,327),new Vector4(147,325,398,327),new Vector4(147,325,399,328)}
    };
    readonly RenderTexture[] seragam=new RenderTexture[2];
    readonly int[] jenjangAktif={-1,-1};
    Material bordir;
    Texture PotretDinas(int orang)
    {
        if(orang>1 || tahap<Peta || data.nomor<20)return mimik[orang];
        int tingkat=Jenjang(orang);
        var hasil=seragam[orang];
        if(hasil && hasil.IsCreated() && jenjangAktif[orang]==tingkat)return hasil;
        if(!hasil)seragam[orang]=hasil=new RenderTexture(1536,1024,0,RenderTextureFormat.ARGB32);
        if(!bordir)bordir=new Material(Resources.Load<Shader>("Bordir"));
        for(int i=0;i<6;i++)bordir.SetVector("_Bahu"+i,bahu[orang,i]);
        bordir.SetFloat("_Tingkat",tingkat);
        var kembali=RenderTexture.active;
        Graphics.Blit(mimik[orang],hasil,bordir);
        RenderTexture.active=kembali;
        jenjangAktif[orang]=tingkat;
        return hasil;
    }
    void OnDestroy()
    {
        foreach(var atlas in seragam)if(atlas){atlas.Release();Destroy(atlas);}
        if(bordir)Destroy(bordir);
        if(sirene)Destroy(sirene);
        if(noda)Destroy(noda);
    }

    void DialogTim(string nama,string kata,bool kiri,string aksi,System.Action lanjut)
    {
        Bingkai(new Rect(40,548,1200,151),tinta,putih,14);
        Titik(new Rect(48,555,1184,137));
        var pelat=new Rect(kiri?69:861,516,351,51);
        Bingkai(pelat,emas,tinta,7); Tulis(pelat,nama,26,tinta,true);
        Tulis(new Rect(77,572,832,111),kata,kata.Length>132?22:25,putih,false,true);
        if(Tombol(new Rect(932,592,268,72),aksi)) lanjut();
    }
    void AdeganTim(bool studio)
    {
        bool arga=baris==0;
        if(studio) Latar(kantor,.24f); else Latar(meja,.34f);
        Tokoh(0,arga?0:3,true,arga);
        Tokoh(1,arga?2:1,false,!arga);
        Lokasi(studio?"JAKARTA PUSAT":"SATGAS     •     "+data.nomor.ToString("000"));
        var r=new Rect(527,156,226,282);
        Bingkai(r,putih,putih,4);
        if(studio) GUI.DrawTextureWithTexCoords(new Rect(535,164,210,210),fotoBagas.gambar?fotoBagas.gambar:Resources.Load<Texture2D>("Bagas"),new Rect(.05f,.26f,.26f,.46f));
        else PotretKorban(new Rect(535,164,210,210));
        Tulis(new Rect(530,376,219,57),studio?"BAGAS UTOMO":Kini.korban.ToUpperInvariant(),22,tinta,true);
        Kotak(new Rect(621,144,42,23),emas,3);
        string kunci=(arga?"Arga":"Nadira")+(studio?2:data.nomor);
        string kata=naskahLanjutan[kunci];
        if(!studio && (data.nomor==20 || data.nomor==24))
            Tulis(new Rect(393,43,500,55),"PENUGASAN BARU     •     "+Kini.wilayah.ToUpperInvariant(),26,emas,true);
        Bicara(kunci);
        DialogTim(NamaTim(arga?0:1),kata,arga,arga?"LANJUT   >":"PERIKSA TKP",()=>{
            if(arga) {baris=1;Simpan();}
            else Pindah(studio?Studio:FotoLanjutan);
        });
    }

    readonly string[] namaPotret={"Sari","Damar","Niko"};
    void PercakapanStudio(int i)
    {
        Latar(kantor,.24f);
        bool polisi=baris==3 || baris==4;

        GUI.color=polisi?new Color(.76f,.8f,.86f):Color.white;
        float sisi=polisi?463:493;
        int sikap=baris==3?0:baris==4?4:baris==2?(i==1?3:i==2?5:2):1;
        Reaksi(namaPotret[i],sikap,new Rect(269-sisi/2,562-sisi,sisi,sisi));
        GUI.color=Color.white;
        Tokoh(1,baris==3?1:baris==4?3:baris==2?4:2,false,polisi);
        Lokasi("RUANG PEMERIKSAAN");
        if(Tombol(new Rect(910,23,242,55),"LAPORAN AUTOPSI",false)) {BukaBagas(tahap);return;}
        if(baris==2)
        {
            Bingkai(new Rect(513,170,252,182),putih,putih,4);
            if(!buktiStudio)buktiStudio=Resources.Load<Texture2D>("BuktiStudio");
            GUI.DrawTextureWithTexCoords(new Rect(520,177,238,132),buktiStudio,new Rect((i%2)*.5f+.002f,(1-i/2)*.5f+.002f,.496f,.496f));
            Tulis(new Rect(515,309,248,41),judulStudio[i],22,tinta,true);
        }
        string kunci="studio"+i+(baris==3?0:baris==4?2:baris==2?3:1);
        string kalimat=naskahLanjutan[kunci];
        Bicara(kunci,false);
        DialogTim(polisi?NamaTim(1):namaStudio[i],kalimat,!polisi,baris==2?"DAFTAR SAKSI":baris==4?"AJUKAN BUKTI":"LANJUT   >",()=>{
            if(baris==4) {baris=1;BukaBukti((i+1)%3);return;}
            baris=baris==3?1:baris==1?4:0;Simpan();
        });
    }
    void PeriksaLangsung()
    {
        int i=data.orang;
        bool bertentangan=i==Jawaban;
        bool saksiBicara=baris==0;
        Latar(kantor,.23f);
        Tokoh(1,saksiBicara?2:baris==2?4:1,false,!saksiBicara);
        int sikap=saksiBicara?1:pesan!=""?3:baris==1?2:bertentangan?4:5;
        float sisi=saksiBicara?505:469;
        Reaksi(NamaBaru(i),sikap,new Rect(272-sisi/2,560-sisi,sisi,sisi));
        Lokasi("RUANG PEMERIKSAAN");
        string nama=NamaBaru(i);
        int jenis=(i+Urut(22,3))%3;
        string rekaman=bertentangan?"kasus"+data.nomor:nama=="Bayu"?nama:nama+(data.nomor==3?3:jenis);
        string isi=nama=="Elsa"?"Saya tidak bertugas saat siaran berlangsung.":naskahLanjutan[rekaman];
        string hasil=bertentangan?pembanding[data.nomor-3]:saksi[jenis];
        if(data.nomor==3 && !bertentangan)hasil=nama=="Aji"?"Aji terekam di gerbang sampai pukul 05.08.":"Kamera kabin membenarkan keterangan Ratri.";
        if(nama=="Bayu") hasil="Buku jaga dan rekaman pos memperlihatkan Bayu ikut menghitung peti di seberang saat tembakan terdengar.";
        if(!saksiBicara)
        {
            Bingkai(new Rect(52,402,698,137),tinta,putih,9);
            Tulis(new Rect(72,404,640,40),NamaBaru(i).ToUpperInvariant(),22,emas);
            Tulis(new Rect(72,442,653,90),isi,22,putih,false,true);
        }
        if(baris==1)
        {
            Bingkai(new Rect(40,548,1200,151),tinta,putih,14);
            Tulis(new Rect(68,559,704,124),hasil,24,putih,false,true);
            if(pesan!="") { Kotak(new Rect(80,305,650,60),tinta); Tulis(new Rect(91,305,610,60),pesan,22,emas,true); }
            bool sesuai=Tombol(new Rect(799,559,406,58),"ALIBI DIDUKUNG",false);
            bool bantah=Tombol(new Rect(799,627,406,58),"ALIBI TERBANTAH",false);
            if(!sesuai && !bantah) return;
            if(bantah!=bertentangan)
            {
                SalahBaru("Bandingkan lagi tempat dan waktunya.");
                return;
            }
            baris=2;pesan="";Simpan();return;
        }
        string simpulan=naskahLanjutan[bertentangan?"bantah":"dukung"];
        if(!saksiBicara || nama!="Elsa")Bicara(saksiBicara?rekaman:bertentangan?"bantah":"dukung");
        DialogTim(saksiBicara?NamaBaru(i).ToUpperInvariant():NamaTim(1),saksiBicara?isi:simpulan,saksiBicara,saksiBicara?"CEK KETERANGAN":"DAFTAR SAKSI",()=>{
            if(saksiBicara) {HentikanSuara();baris=1;Simpan();}
            else {data.wawancara|=1<<i;Pindah(Alibi);}
        });
    }
}
