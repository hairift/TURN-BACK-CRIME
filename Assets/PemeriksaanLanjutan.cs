using UnityEngine;

public sealed partial class Rekaman
{
    readonly Pemeriksaan tkpLaras=new Pemeriksaan {
        sumber="Laras",judul="TKP     •     LARAS ARINI",
        tanda=new[]{
            (new Rect(408,326,113,89),"Batik","Ada robekan di dada. Dokter perlu mencocokkannya dengan hasil autopsi."),
            (new Rect(680,605,163,102),"Segel","Cap kapal sama dengan cap pada amplop Damar. Nomor segel asli tercatat 618."),
            (new Rect(289,587,218,126),"Manifes","Ada dua berat berbeda untuk satu peti. Salinan terakhir ditandatangani Gilang."),
            (new Rect(687,0,176,142),"Timbangan","Skala kembali ke nol. Foto ponsel Laras memperlihatkan peti sebelum segelnya diganti.")
        }
    };
    readonly Pemeriksaan bedahLaras=new Pemeriksaan {
        sumber="AutopsiLaras",judul="AUTOPSI     •     LARAS ARINI",
        tanda=new[]{
            (new Rect(926,459,218,171),"Kain batik","Dokter mencocokkan letak robekan batik dengan luka di dada."),
            (new Rect(737,495,141,127),"Perhiasan","Anting dan tusuk rambut masih lengkap. Belum ada bukti perampasan perhiasan."),
            (new Rect(422,490,235,145),"Laporan dokter","Dokter menemukan saluran luka akibat benda tajam dan perdarahan dalam.")
        }
    };
    readonly Pemeriksaan tkpYusuf=new Pemeriksaan {
        sumber="Yusuf",judul="TKP     \u2022     YUSUF RANU",
        tanda=new[]{
            (new Rect(359,214,108,96),"Kemeja","Serat di dada putus membentuk lingkaran kecil. Catat letaknya sebelum pakaian dikirim ke lab."),
            (new Rect(581,618,213,94),"Tiket ganda","Dua tiket atas nama Yusuf untuk kursi yang sama. Nomor cetaknya berurutan."),
            (new Rect(1003,154,164,112),"Pintu gerbong","Gerendel terkunci. Periksa daftar petugas yang memegang kunci gerbong."),
            (new Rect(1030,396,213,180),"Tas perjalanan","Dompet dan uang masih ada. Kartu identitas Yusuf hilang dari kantong depan.")
        }
    };
    readonly Pemeriksaan bedahYusuf=new Pemeriksaan {
        sumber="AutopsiYusuf",judul="AUTOPSI     \u2022     YUSUF RANU",
        tanda=new[]{
            (new Rect(1072,497,134,105),"Kemeja","Lubang di kemeja tepat di atas luka bulat pada dada Yusuf."),
            (new Rect(709,461,179,81),"Kacamata","Bingkai dan lensa utuh. Modelnya cocok dengan foto identitas Yusuf."),
            (new Rect(700,557,155,110),"Proyektil","Proyektil yang ditemukan dokter sudah disegel untuk pemeriksaan balistik."),
            (new Rect(412,515,216,135),"Laporan dokter","Cedera pada paru menyebabkan perdarahan. Arah luka cocok dengan posisi Yusuf di kursi.")
        }
    };
    Pemeriksaan FotoAktif()=>data.nomor==3?tkpLaras:tkpYusuf;
    readonly Pemeriksaan ruangNasional=new Pemeriksaan { sumber="RuangDokter" };
    int nomorRuang;
    Pemeriksaan PemeriksaanAktif()
    {
        if(data.nomor==3) return bedahLaras;
        if(data.nomor==4) return bedahYusuf;
        if(nomorRuang!=data.nomor)
        {
            nomorRuang=data.nomor;
            ruangNasional.judul="AUTOPSI     •     "+Kini.korban.ToUpperInvariant();
            ruangNasional.tanda=new[]{
                (new Rect(380,422,193,161),"Identitas","Identitas korban dikonfirmasi sebagai "+Kini.korban+". Cocokkan label meja dengan lembar pemeriksaan."),
                (new Rect(909,43,315,144),"Pemeriksaan luar",luar[Kini.sebab]),
                (new Rect(936,220,215,112),"Sampel",Kini.sebab==4?"Dokter meminta uji toksikologi. Baca hasilnya di map.":"Sampel sudah dicatat. Periksa laporan dokter untuk membedakan sebab kematian dari dugaan awal."),
                (new Rect(910,460,262,172),"Laporan dokter",dalamTubuh[Kini.sebab])
            };
        }
        return ruangNasional;
    }
}
