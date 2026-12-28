using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public sealed partial class Rekaman
{
    const int Telusuri=48, Tertangkap=49;
    readonly List<string[]> cerita=new List<string[]>();
    Texture2D lokasiKedua;
    int lokasiDimuat;
    string[] Narasi=>cerita[data.nomor-2];

    void SiapkanCerita()
    {
        foreach(string barisCerita in Resources.Load<TextAsset>("Penyisiran").text.Trim().Split('\n'))
        {
            string[] isi=barisCerita.Trim().Split('|');
            if(isi.Length!=11 || !int.TryParse(isi[9],out int benar) || benar<0 || benar>2)
                throw new System.Exception("Berkas penyisiran keliru "+isi[0]);
            cerita.Add(isi);
        }
        if(cerita.Count!=24)throw new System.Exception("Jumlah penyisiran keliru");
    }

    void KeLokasi(int nomor)
    {
        data.nomor=nomor;data.lacak=0;
        Pindah(Telusuri);
    }

    // Pusat tiap objek dari miniatur 240 x 135. Urutan kiri, tengah, kanan.
    static readonly Vector2[,] posisiLanjut={
        {new Vector2(49,106),new Vector2(119,102),new Vector2(193,102)},
        {new Vector2(64,108),new Vector2(126,104),new Vector2(190,105)},
        {new Vector2(45,111),new Vector2(123,108),new Vector2(197,109)},
        {new Vector2(41,91),new Vector2(114,106),new Vector2(195,103)},
        {new Vector2(49,103),new Vector2(119,105),new Vector2(189,106)},
        {new Vector2(51,103),new Vector2(115,104),new Vector2(180,104)},
        {new Vector2(58,105),new Vector2(133,107),new Vector2(185,108)},
        {new Vector2(50,107),new Vector2(115,100),new Vector2(190,105)},
        {new Vector2(45,111),new Vector2(122,110),new Vector2(189,111)},
        {new Vector2(45,105),new Vector2(120,102),new Vector2(197,112)},
        {new Vector2(49,105),new Vector2(115,103),new Vector2(196,106)},
        {new Vector2(58,100),new Vector2(119,101),new Vector2(193,101)},
        {new Vector2(49,108),new Vector2(119,105),new Vector2(194,109)},
        {new Vector2(47,100),new Vector2(112,102),new Vector2(192,103)},
        {new Vector2(47,107),new Vector2(115,103),new Vector2(191,107)},
        {new Vector2(49,103),new Vector2(118,98),new Vector2(190,108)},
        {new Vector2(53,106),new Vector2(124,106),new Vector2(196,99)},
        {new Vector2(45,103),new Vector2(122,103),new Vector2(193,107)},
        {new Vector2(45,108),new Vector2(119,108),new Vector2(187,108)},
        {new Vector2(48,105),new Vector2(117,96),new Vector2(193,107)},
        {new Vector2(45,111),new Vector2(111,104),new Vector2(191,102)},
        {new Vector2(49,105),new Vector2(122,99),new Vector2(196,106)},
        {new Vector2(50,107),new Vector2(111,101),new Vector2(193,106)},
        {new Vector2(52,106),new Vector2(119,85),new Vector2(190,103)}
    };
    Rect DaerahLanjutan(int i)
    {
        var pusat=posisiLanjut[data.nomor-2,i]*(1280f/240);
        return new Rect(pusat.x-148,pusat.y-100,296,200);
    }

    void MuatLokasiKedua()
    {
        if(lokasiDimuat!=data.nomor)
        {
            if(lokasiKedua)Resources.UnloadAsset(lokasiKedua);
            lokasiKedua=Resources.Load<Texture2D>("JejakLanjut/"+data.nomor);
            lokasiDimuat=data.nomor;
        }
    }
    void Jelajah()
    {
        MuatLokasiKedua();
        var teks=Narasi;
        bool tanya=baris==4;
        Latar(lokasiKedua,tanya?.67f:.02f);
        Bingkai(new Rect(22,21,1141,101),tinta,baja,9);
        Kotak(new Rect(31,37,5,69),emas,2);
        Tulis(new Rect(53,28,360,60),teks[0].ToUpperInvariant(),30,putih);
        int jumlahBukti=(data.lacak&1)+((data.lacak>>1)&1)+((data.lacak>>2)&1);
        Tulis(new Rect(54,79,320,29),jumlahBukti+" DARI 3 PETUNJUK",19,emas);
        Tulis(new Rect(425,29,704,83),tanya?teks[8]:teks[1],22,putih,false,true);
        for(int i=0;i<3;i++)
        {
            Rect r=DaerahLanjutan(i);
            bool sudah=(data.lacak&(1<<i))!=0;
            if(tanya)
            {
                var kartu=new Rect(69+389*i,205,357,298);
                Bingkai(kartu,tinta,Sorot(kartu)?emas:putih,9);
                GUI.DrawTextureWithTexCoords(new Rect(kartu.x+8,213,341,230),lokasiKedua,
                    new Rect(r.x/1280,1-r.yMax/720,r.width/1280,r.height/720));
                Tulis(new Rect(kartu.x,449,357,44),teks[2+2*i],26,putih,true);
                if(Klik(kartu))
                {
                    if(i==int.Parse(teks[9]))
                    {
                        data.lacak=15;
                        Pindah(data.nomor==2?SaksiStudio:Alibi);
                    }
                    else
                    {
                        pesan=teks[3+2*i]+"  Coba bukti lain.";
                        if(data.nomor>2)data.gagal++;
                        Simpan();
                    }
                    return;
                }
                continue;
            }
            // Batasi bidang klik foto agar tombol pada catatan selalu menerima masukan.
            if(baris>0)r.yMax=Mathf.Min(r.yMax,603);
            if(sudah)Centang(r.center.x,r.y+8);
            else if(Sorot(r) || Waktu>14)
            {
                float d=14+2*Mathf.Sin(Waktu*4);
                Bingkai(new Rect(r.center.x-d,r.y-d,d*2,d*2),tinta,emas,d);
                Tulis(new Rect(r.center.x-15,r.y-16,30,32),"+",23,putih,true);
            }
            if(Klik(r))
            {
                if(!sudah)efek.PlayOneShot(ambil,.3f);
                data.lacak|=1<<i;
                baris=i+1;
                Simpan();
            }
        }
        if(baris==0)return;
        Bingkai(new Rect(32,604,1216,99),tinta,baja,10);
        if(tanya)
        {
            Tulis(new Rect(54,610,866,84),pesan==""?"Pilih foto yang menjawab pertanyaan penyidik.":pesan,22,putih,false,true);
            if(Tombol(new Rect(957,625,256,56),"TINJAU LOKASI",false)){pesan="";baris=1;Simpan();}
        }
        else
        {
            Tulis(new Rect(53,610,186,83),teks[2*baris].ToUpperInvariant(),21,emas,true);
            Tulis(new Rect(253,609,660,86),teks[2*baris+1],21,putih,false,true);
            if(data.lacak==7 && Tombol(new Rect(942,624,276,59),"UJI TEMUAN")){baris=4;Simpan();}
        }
    }

    AudioClip sirene;
    AudioSource patroli;
    void BunyiSirene()
    {
        if(!patroli)patroli=gameObject.AddComponent<AudioSource>();
        if(!sirene)
        {
            const int laju=24000;
            float[] sampel=new float[laju*3];
            float fase=0;
            for(int i=0;i<sampel.Length;i++)
            {
                float t=(float)i/laju;
                float nada=870-296*Mathf.Cos(2*Mathf.PI*t*1.19f)-t*35;
                fase=Mathf.Repeat(fase+2*Mathf.PI*nada/laju,2*Mathf.PI);
                float volume=Mathf.SmoothStep(0,1,t*6)*Mathf.SmoothStep(0,1,(3-t)*.61f);
                sampel[i]=volume*(.17f*Mathf.Sin(fase)+.038f*Mathf.Sin(3*fase)+.015f*Mathf.Sin(fase*5));
                if(i>4320)sampel[i]+=.18f*sampel[i-4320];
            }
            sirene=AudioClip.Create("Patroli",sampel.Length,1,laju,false);
            sirene.SetData(sampel,0);
        }
        patroli.mute=musik.mute;
        patroli.PlayOneShot(sirene);
    }

    void Tangkap(int n)
    {
        data.nomor=n;
        Pindah(Tertangkap);
        BunyiSirene();
    }
    void Penahanan()
    {
        int n=data.nomor;
        string nama=n==1?"Hendro":n==2?"Damar":Kini.pelaku;
        string korban=n==1?"Rizky Mahendra":n==2?"Bagas Utomo":Kini.korban;
        string alasan=n==1?"Rekaman helm menempatkan Hendro di kos. Darah Rizky dan sidik jari Hendro ada pada pemberat meja. Ia mengaku hendak menghentikan liputan kontrak P-17.":Narasi[10];
        Latar(kantor,.65f);
        float t=Mathf.Clamp01(Waktu*2.4f);
        float kilau=.07f+.08f*Mathf.Sin(Waktu*5);
        for(int i=0;i<2;i++)
        {
            Color warna=i==0?new Color(1,.1f,.06f,.13f+kilau):new Color(.05f,.38f,1,.25f-kilau);
            Kotak(new Rect(i*640,0,640,720),warna);
            Kotak(new Rect(i*640,0,640,7),i==0?Color.red:new Color(.12f,.49f,1));
        }
        float posisi=74-425*(1-t)*(1-t);
        Bingkai(new Rect(posisi,78,431,528),tinta,putih,8);
        for(int i=0;i<7;i++)Kotak(new Rect(posisi+10,131+52*i,411,2),baja);
        var foto=new Rect(posisi+5,93,421,421);
        if(n==1)Wajah(4,4,foto);else Reaksi(nama,4,foto);
        Kotak(new Rect(posisi+5,513,421,85),putih);
        Tulis(new Rect(posisi,513,431,85),nama.ToUpperInvariant(),43,tinta,true);
        Tulis(new Rect(559,115,604,44),"SATGAS    •    "+n.ToString("00")+"     BUKTI TERKONFIRMASI",23,emas);
        var awal=GUI.matrix;
        PutarLokal(-4,new Vector2(822,237));
        var cap=new Rect(557,189,560,103);
        Bingkai(cap,new Color(.58f,.025f,.045f),putih,6);
        Tulis(cap,"TERTANGKAP",79,putih,true);
        GUI.matrix=awal;
        Tulis(new Rect(562,333,620,51),"KORBAN     "+korban.ToUpperInvariant(),26,emas);
        Tulis(new Rect(562,386,615,153),alasan,25,putih,false,true);
        if(Tombol(new Rect(864,587,322,78),"LANJUT   >"))
        {
            if(n==1){Pindah(19);baris=3;Simpan();}
            else Pindah(n==2?AkhirStudio:PenutupWilayah);
        }
    }

    IEnumerator UjiLokasiTambahan()
    {
        if(tahap!=Telusuri) Debug.LogError("Lokasi kedua terlewat");
        for(int i=0;i<3;i++)
        {
            var p=DaerahLanjutan(i).center;
            yield return Tekan(p.x,p.y);
        }
        yield return Tekan(1050,653);
        int benar=int.Parse(Narasi[9]);
        yield return Tekan(230+389*((benar+1)%3),340);
        if(tahap!=Telusuri || pesan=="")Debug.LogError("Bukti keliru diterima");
        yield return Tekan(1040,652);
        yield return Tekan(1050,653);
        Simpan();data=new Catatan();Muat();
        if(baris!=4 || data.lacak!=7)Debug.LogError("Progres lokasi kedua hilang");
        yield return Tekan(230+389*benar,340);
    }
}
