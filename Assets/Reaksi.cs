using UnityEngine;
using System.Collections.Generic;

public sealed partial class Rekaman
{
    static readonly string[] namaSikap={"Tenang","Menjelaskan","Terkejut","Membantah","Ragu","Lega"};
    static readonly string[] poseRita={"Tenang","Menjelaskan","Terkejut","Membantah","Ragu","Menunduk"};
    readonly Dictionary<string,Texture2D> lembarSaksi=new Dictionary<string,Texture2D>();
    int halaman;

    void Reaksi(string nama,int sikap,Rect bidang)
    {
        string kunci=nama=="Rita"?"Rita-"+poseRita[sikap]:nama;
        if(!lembarSaksi.TryGetValue(kunci,out var gambar))
        {
            gambar=Resources.Load<Texture2D>("Reaksi/"+kunci);
            if(!gambar)throw new System.Exception("Potret belum tersedia "+kunci);
            lembarSaksi.Add(kunci,gambar);
        }
        if(nama=="Rita") GUI.DrawTexture(bidang,gambar,ScaleMode.ScaleToFit);
        else GUI.DrawTextureWithTexCoords(bidang,gambar,new Rect((sikap%3+.009f)/3,(1-sikap/3+.012f)/2,.982f/3,.976f/2));
    }

    // Setiap halaman mengikuti susunan tokoh tanpa menandai jawaban perkara.
    string NamaGaleri(int indeks)
    {
        if(halaman==1) return namaPotret[indeks];
        int nomor=halaman+1;
        int posisi=PosisiPelaku(nomor);
        return indeks==posisi?daftar[nomor-3].pelaku:pendamping[nomor-3,(indeks+3-posisi)%3-1];
    }

    void GaleriSaksi()
    {
        SiapkanNusantara();
        if(Tombol(new Rect(40,29,143,55),"< TIM",false)){halaman=profil=pose=0;return;}
        if(Tombol(new Rect(1065,29,159,55),"KEMBALI",false) ||
           Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Escape)
        {halaman=profil=pose=0;Pindah(5);return;}
        if(Tombol(new Rect(202,29,60,55),"<",false)){halaman=halaman==1?24:halaman-1;profil=pose=0;}
        if(Tombol(new Rect(984,29,60,55),">",false)){halaman=halaman==24?1:halaman+1;profil=pose=0;}
        Tulis(new Rect(269,22,702,66),(halaman+1)+"   "+(halaman==1?"Negatif Terakhir":daftar[halaman-2].nama),32,putih,true);
        for(int i=0;i<3;i++)
            if(Tombol(new Rect(53+i*392,103,372,55),NamaGaleri(i),i==profil)){profil=i;pose=0;}
        string nama=NamaGaleri(profil);
        Reaksi(nama,pose,new Rect(40,193,465,465));
        Kotak(new Rect(40,659,465,5),emas);
        for(int i=0;i<6;i++)
        {
            var r=new Rect(534+i%3*233,186+i/3*247,217,230);
            Bingkai(r,tinta,pose==i||Sorot(r)?emas:baja);
            Reaksi(nama,i,new Rect(r.x+12,r.y+4,193,193));
            Tulis(new Rect(r.x,r.y+194,217,34),nama=="Rita"?poseRita[i]:namaSikap[i],21,putih,true);
            if(Klik(r))pose=i;
        }
    }
}
