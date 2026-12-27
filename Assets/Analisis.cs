using UnityEngine;

public sealed partial class Rekaman
{
    const int Analisis=43;
    // Nomor sumber tetap untuk setiap berkas seni dan migrasi versi lama.
    static readonly int[] asal={1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,35,45,59,77,81,100};
    readonly Texture2D[] identitas=new Texture2D[3];
    void PotretKorban(Rect r)
    {
        int sumber=asal[data.nomor-1];
        int lembar=sumber<45?0:sumber<81?1:2;
        int indeks=data.nomor<20?0:new[]{16,2,9,17,22,33}[data.nomor-20];
        if(data.nomor<20)
        {
            bool laki=Kini.wajahKorban>=18;
            for(int i=0;i<data.nomor-3;i++) if((daftar[i].wajahKorban>=18)==laki) indeks++;
            if(laki && (indeks==0 || indeks==6)) indeks=6-indeks;
            if(laki) indeks+=18;
        }
        if(!identitas[lembar]) identitas[lembar]=Resources.Load<Texture2D>("Identitas"+lembar);
        Sel(identitas[lembar],indeks,r,6);
    }
    int ModeAnalisis=>(data.nomor-3)%4;
    int Tepat=>Urut(63,3);
    int JamLokal=>Urut(58,1440);
    int Selisih=>1+Urut(57,18);
    int KodeSegel=>data.nomor==3?618:100+Urut(35,799);
    readonly string[] judulUji={"Cocokkan segel","Sinkronkan waktu","Susun foto","Urutkan bukti"};
    void AnalisisBarang()
    {
        Latar(latar[4],.8f); Kepala(judulUji[ModeAnalisis]);
        Bingkai(new Rect(49,101,490,537),tinta,baja);
        int gambar=Kini.kunci;
        Sel(jejakBaru,gambar,new Rect(78,124,431,420));
        Tulis(new Rect(69,556,447,60),objek[gambar].ToUpperInvariant()+"     •     "+Kini.nama.ToUpperInvariant(),25,emas,true);
        if(ModeAnalisis==2)
        {
            Tulis(new Rect(570,94,644,85),"Pilih dua potongan untuk menukar posisinya. Ikuti foto acuan di kiri.",23,putih,false,true);
            for(int i=0;i<4;i++)
            {
                var r=new Rect(653+i%2*222,190+i/2*222,216,216);
                Bingkai(r,tinta,baris==i+1?emas:Sorot(r)?putih:baja);
                int bagian=(data.keping>>(2*i))&3;
                Sel(jejakBaru,(gambar/4*2+bagian/2)*8+gambar%4*2+bagian%2,Dalam(r,5),8);
                if(!Klik(r)) continue;
                if(baris==0) {baris=i+1;Simpan();continue;}
                int j=baris-1;
                int beda=bagian^((data.keping>>(2*j))&3);
                data.keping^=(beda<<(2*i))|(beda<<(2*j));baris=0;
                if(data.keping==228) {Pindah(MejaDokter);return;}
                Simpan();
            }
            return;
        }
        bool lambat=data.nomor%8==4;
        string soal=ModeAnalisis==0?(data.nomor==3?"Foto asli menunjukkan segel 618. Gilang mengambil pengganti 681. Pilih segel pengganti.":"Kode registrasi "+KodeSegel+". Segel pada paket tercatat dua nomor sesudahnya. Pilih nomor yang sesuai."):
            ModeAnalisis==1?"Kamera mencatat "+Jam(JamLokal)+". Jam kamera "+(lambat?"terlambat ":"lebih cepat ")+Selisih+" menit. Pilih waktu sebenarnya.":
            "Pilih urutan pencatatan di lokasi dari yang paling awal. Ketiga temuan dicatat pada hari yang sama.";
        Tulis(new Rect(594,113,586,147),soal,25,putih,false,true);
        for(int i=0;i<3;i++)
        {
            int urut=(i+3-Tepat)%3;
            string kata;
            if(ModeAnalisis==0)
                kata="SEGEL     "+(data.nomor==3?(urut==0?681:urut==1?618:816):KodeSegel+(urut==0?2:urut==1?-1:1));
            else if(ModeAnalisis==1)
                kata=Jam(JamLokal+(urut==0?(lambat?Selisih:-Selisih):urut==1?0:(lambat?-Selisih:Selisih)));
            else kata=Jam(JamLokal%1300+urut*Selisih)+"     •     "+objek[BendaBaru(i)].ToUpperInvariant();
            if(ModeAnalisis==3 && urut<baris) {Centang(854,313+96*i);continue;}
            if(!Tombol(new Rect(602,277+i*96,556,75),kata,false)) continue;
            if(urut!=baris) {SalahBaru("Cek lagi catatan di atas.");return;}
            if(ModeAnalisis!=3 || baris==2) {Pindah(MejaDokter);return;}
            baris++;pesan="";Simpan();return;
        }
        Tulis(new Rect(594,563,592,88),pesan,22,emas,true,true);
    }
}
