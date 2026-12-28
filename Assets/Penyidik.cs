using UnityEngine;

public sealed partial class Rekaman
{
    const int ArahanTim=44, FotoLanjutan=45, MejaDokter=46, PemeriksaanSaksi=47;
    readonly string[] pangkat={"IPDA","IPTU","AKP","KOMPOL"};
    int Jenjang(int orang) => (orang==0?1:0)+(data.nomor>=20?1:0)+(data.nomor>=24?1:0);
    string NamaTim(int orang) => pangkat[Jenjang(orang)]+(orang==0?" ARGA PRATAMA":" NADIRA WICAKSANA");

    // Kedua lembar asli memiliki letak pundak yang berbeda. Koordinat relatif terhadap kotak ekspresi.
    void PasangPangkat(int orang,int ekspresi,Rect r)
    {
        if(tahap<Peta || orang>1 || data.nomor<20) return;
        int tingkat=Jenjang(orang);
        var awal=GUI.matrix;
        for(int sisi=0;sisi<2;sisi++)
        {
            // Posisi pada lembar asli, dihitung dari sudut masing-masing bingkai.
            float x=orang==0?(sisi==0?113:398):(sisi==0?151:399);
            if(orang==1 && ekspresi%3==1)x-=5;
            float y=orang==0?315:328;
            x-=2;
            y-=ekspresi<3?2:4;
            var pusat=new Vector3(r.x+x*r.width/508,r.y+y*r.height/502,0);
            GUI.matrix=awal*Matrix4x4.TRS(pusat,Quaternion.Euler(0,0,sisi==0?-23:23),Vector3.one*r.width/505);
            x=y=0;
            Kotak(new Rect(x-17,y-13,34,26),new Color32(24,23,29,255));
            Color terang=new Color32(255,239,163,255),gelap=new Color32(155,88,22,255);
            if(tingkat==3)
            {
                for(int j=0;j<5;j++)
                {
                    float sudut=j*2*Mathf.PI/5;
                    float a=x+7*Mathf.Sin(sudut),b=y-7*Mathf.Cos(sudut);
                    Kotak(new Rect(a-6,b-6,12,12),gelap,6);
                    Kotak(new Rect(a-5,b-5,10,10),emas,5);
                    Kotak(new Rect(a-3,b-4,6,5),terang,2);
                }
                Kotak(new Rect(x-5,y-5,10,10),gelap,5);
                Kotak(new Rect(x-3,y-3,6,6),terang,3);
            }
            else for(int j=0;j<=tingkat;j++)
            {
                float a=x+(j-tingkat*.5f)*11;
                Kotak(new Rect(a-4,y-12,8,24),gelap);
                Kotak(new Rect(a-3,y-12,6,22),emas);
                Kotak(new Rect(a-3,y-12,2,21),terang);
                Kotak(new Rect(a-3,y-5,6,6),terang);
            }
            GUI.matrix=awal;
        }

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
        string isi=bertentangan?Bantahan():alibi[(i+Urut(22,3))%3];
        string hasil=bertentangan?Konfirmasi():saksi[(i+Urut(22,3))%3];
        if(data.nomor==3)
        {
            bool sopir=NamaBaru(i)=="Aji";
            isi=bertentangan?"Saya pulang sebelum jam lima. Coba tanya sopir truk itu.":sopir?"Saya masih di gerbang waktu itu. Kendaraan saya sedang diperiksa.":"Saya di kabin derek. Laras menelepon soal berat peti yang berubah.";
            hasil=bertentangan?"Pukul 05.07 Gilang terlihat keluar membawa salinan manifes. Jadi dia masih di sini saat Laras diserang.":sopir?"Aji terekam di gerbang sampai pukul 05.08.":"Kamera kabin membenarkan keterangan Ratri.";
        }
        if(data.nomor==4 && bertentangan)
        {
            isi="Begitu peluit berbunyi, saya langsung turun. Saya tidak menyentuh pintu gerbong Yusuf.";
            hasil="Kamera peron menunjukkan Lini menutup gerendel setelah peluit. Sidik jarinya juga ada pada tiket ganda.";
        }
        if(NamaBaru(i)=="Bayu")
        {
            isi="Saya mengawal pengiriman bantuan. Saat segel itu dipotong, saya sudah di pos penerimaan seberang sungai.";
            hasil="Buku jaga dan rekaman pos memperlihatkan Bayu ikut menghitung peti di seberang saat tembakan terdengar.";
        }
        string nama=NamaBaru(i);
        string rekaman=bertentangan?"kasus"+data.nomor:nama=="Bayu"?nama:nama+(data.nomor==3?3:(i+Urut(22,3))%3);
        if(nama!="Elsa")isi=naskahLanjutan[rekaman];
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
