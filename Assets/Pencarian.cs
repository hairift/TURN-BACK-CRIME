using UnityEngine;
using System.Collections;

public sealed partial class Rekaman
{
    float sampaiSorot, sampaiCatatan;
    int sorotan=-1;
    Pemeriksaan sumberCari;
    // Dua detail lingkungan tiap foto, dalam koordinat acuan 240 x 135.
    readonly (int x,int y,string nama)[] rincian={
        (20,42,"Lensa"),(204,12,"Lampu merah"),
        (56,20,"Tali"),(200,18,"Tiang kapal"),
        (23,103,"Kain batik"),(139,26,"Jendela"),
        (26,17,"Menara"),(129,23,"Pintu"),
        (89,18,"Tirai"),(217,25,"Lambang"),
        (225,75,"Lampu meja"),(32,17,"Laci"),
        (225,77,"Bel"),(22,20,"Troli"),
        (37,116,"Headset"),(92,19,"Lengan mikrofon"),
        (209,15,"Gulungan"),(100,17,"Kursi"),
        (53,24,"Rumah"),(15,96,"Sandaran"),
        (120,42,"Pelampung"),(166,109,"Pelubang"),
        (24,107,"Helm"),(203,24,"Pagar kuning"),
        (205,46,"Bangku"),(188,72,"Ikat kepala"),
        (170,60,"Perapian"),(150,121,"Pena"),
        (109,20,"Lampu jalan"),(212,106,"Map hitam"),
        (84,35,"Lemari kecil"),(28,118,"Stempel"),
        (223,103,"Keramik"),(198,16,"Jendela"),
        (14,38,"Manekin"),(187,30,"Guci"),
        (30,21,"Palet"),(213,43,"Daun hijau"),
        (45,27,"Kapal"),(210,103,"Papan patah"),
        (34,18,"Lentera"),(39,67,"Sedotan"),
        (50,28,"Gitar"),(20,30,"Gendang"),
        (162,122,"Kunci"),(66,27,"Troli"),
        (32,94,"Lampu meja"),(212,32,"Jendela")
    };
    (Rect area,string nama,string uraian) SasaranFoto(Pemeriksaan foto,int i)
    {
        if(i<4)return foto.tanda[i];
        var t=rincian[((foto==fotoBagas?2:data.nomor)-2)*2+i-4];
        return (new Rect(t.x*1280f/240-43,t.y*720f/135-37,86,74),t.nama,t.nama+" terlihat dalam foto awal. Posisi dicatat untuk rekonstruksi.");
    }
    // Foto memenuhi layar, termasuk bagian atas dan bawah agar bukti di tepi tetap terlihat.
    Rect BidangCari(Rect a)=>new Rect(a.x,114+a.y*606/720,a.width,a.height*606/720);

    IEnumerator UjiPencarian(Pemeriksaan foto)
    {
        yield return Tekan(1090,50);
        for(int i=0;i<6;i++)
        {
            var pusat=BidangCari(SasaranFoto(foto,i).area).center;
            yield return Tekan(pusat.x,pusat.y);
        }
        yield return Tekan(1090,50);
    }

    void CariDiFoto(Pemeriksaan foto,bool studio)
    {
        if(sumberCari!=foto)
        {
            sumberCari=foto;
            sampaiSorot=sampaiCatatan=0;
            sorotan=-1;
        }
        int nomor=studio?2:data.nomor;
        const int jumlahTitik=6;
        int hasil=studio?data.studio:data.fotoLokasi;
        int lengkap=(1<<jumlahTitik)-1;
        bool selesai=(hasil&lengkap)==lengkap;
        float sulit=(nomor-2)/23f;
        float kini=Time.unscaledTime;
        TampilkanFoto(foto,new Rect(0,114,1280,606));
        Rembesan(nomor);
        Kotak(new Rect(0,0,1280,114),tinta);
        Titik(new Rect(0,0,1280,112));
        Kotak(new Rect(0,111,1280,3),emas);
        Tulis(new Rect(24,9,171,59),studio?"STUDIO BAGAS":Kini.korban.ToUpperInvariant(),24,putih);
        int ditemukan=0;
        for(int i=0;i<jumlahTitik;i++)if((hasil&(1<<i))!=0)ditemukan++;
        Tulis(new Rect(24,59,170,32),ditemukan+" DARI "+jumlahTitik+" BUKTI",19,emas);
        float lebar=826f/jumlahTitik;
        for(int i=0;i<jumlahTitik;i++)
        {
            var t=SasaranFoto(foto,i);
            var r=BidangCari(t.area);
            bool ada=(hasil&(1<<i))!=0;
            var kartu=new Rect(191+i*lebar,9,lebar-9,94);
            Bingkai(kartu,tinta,ada?emas:putih,7);
            // Potongan kartu berasal dari barang yang sama persis di dalam TKP.
            float tinggi=Mathf.Lerp(104,62,sulit);
            float panjang=tinggi*(kartu.width-8)/58;
            float x=Mathf.Clamp(t.area.center.x-panjang/2,0,1280-panjang);
            float y=Mathf.Clamp(t.area.center.y-tinggi/2,0,720-tinggi);
            GUI.DrawTextureWithTexCoords(new Rect(kartu.x+4,13,kartu.width-8,58),foto.gambar,new Rect(x/1280,1-(y+tinggi)/720,panjang/1280,tinggi/720));
            Tulis(new Rect(kartu.x+2,71,kartu.width-4,30),t.nama,t.nama.Length>13?15:19,ada?emas:putih,true);
            Kotak(new Rect(24+i*154f/jumlahTitik,94,154f/jumlahTitik-4,7),ada?emas:baja,3);
            if(ada)
            {
                Kotak(new Rect(kartu.x+4,13,kartu.width-8,58),new Color(0,.04f,.1f,.57f));
                Garis(kartu.center.x-13,41,kartu.center.x-4,51,5,emas);
                Garis(kartu.center.x-4,51,kartu.center.x+16,30,5,emas);
            }
            if(!ada && sorotan==i && kini<sampaiSorot)
            {
                float d=39+6*Mathf.Sin(kini*7);
                for(int j=0;j<24;j++){
                    float sudut=j*Mathf.PI/12;
                    Kotak(new Rect(r.center.x+d*Mathf.Cos(sudut)-3,r.center.y+d*Mathf.Sin(sudut)-3,6,6),emas,3);
                }
            }
            bool lihat=Klik(kartu);
            if(lihat && !ada){sorotan=i;sampaiSorot=kini+2.6f-sulit;continue;}
            var sentuh=Dalam(r,-Mathf.Lerp(14,0,sulit));
            sentuh.yMin=Mathf.Max(114,sentuh.yMin);
            if(lihat || (!ada && Klik(sentuh)))
            {
                if(!ada)efek.PlayOneShot(ambil,.25f);
                if(studio)data.studio|=1<<i;else data.fotoLokasi|=1<<i;
                baris=i+1;sampaiCatatan=kini+2.8f;sampaiSorot=0;Simpan();
            }
        }
        if(sampaiCatatan>kini && baris>0 && baris<=jumlahTitik)
        {
            var t=SasaranFoto(foto,baris-1);
            var panel=new Rect(263,t.area.center.y>360?131:621,754,78);
            Bingkai(panel,tinta,emas,8);
            Tulis(Dalam(panel,9),t.uraian,21,putih,true,true);
        }
        if(Tombol(new Rect(1022,19,150,75),selesai?(studio?"AUTOPSI":"ANALISIS"):"PETUNJUK"))
        {
            if(selesai)
            {
                if(!studio)data.petak=7;else data.studio=15;
                Pindah(studio?AutopsiBagas:Analisis);
            }
            else for(int i=0;i<jumlahTitik;i++)if((hasil&(1<<i))==0)
            {sorotan=i;sampaiSorot=kini+2.6f-sulit;break;}
        }
    }
}
