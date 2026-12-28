using UnityEngine;

public sealed partial class Rekaman
{
    // Satu tekstur rembesan untuk pakaian dan barang, hanya pada temuan yang relevan.
    Texture2D noda;
    static readonly Vector2[] letakNoda={
        default,default,new Vector2(92,87),new Vector2(83,65),new Vector2(71,49),
        default,default,default,new Vector2(111,57),new Vector2(176,64),
        default,new Vector2(168,110),default,default,new Vector2(106,70),
        default,default,new Vector2(57,98),default,new Vector2(104,64),
        new Vector2(158,69),default,default,default,default,new Vector2(111,117)
    };

    Texture2D BuatNoda()
    {
        const int ukuran=128;
        var gambar=new Texture2D(ukuran,ukuran,TextureFormat.RGBA32,true);
        gambar.wrapMode=TextureWrapMode.Clamp;
        for(int y=0;y<ukuran;y++)
        for(int x=0;x<ukuran;x++)
        {
            var v=new Vector2(x-64,y-64);
            float derau=Mathf.PerlinNoise(x*.089f,y*.089f);
            float jarak=v.magnitude+16*(derau-.5f);
            float serat=Mathf.PerlinNoise(x*.53f,y*.38f);
            float tepi=1-Mathf.SmoothStep(0,1,(jarak-22+serat*6)/22);
            float percik=Mathf.Clamp01((derau-.70f)*11)*Mathf.Clamp01((58-v.magnitude)/10);
            gambar.SetPixel(x,y,new Color(.31f+.18f*derau,.017f,.029f,Mathf.Max(tepi,percik)*(.67f+.3f*serat)));
        }
        gambar.Apply(true,true);
        return gambar;
    }

    void Rembesan(int nomor)
    {
        Vector2 titik=letakNoda[nomor];
        if(titik==Vector2.zero)return;
        if(!noda)noda=BuatNoda();
        var pusat=new Vector2(titik.x*1280/240,114+titik.y*606/135);
        float lebar=Mathf.SmoothStep(19,82,Waktu/1.6f);
        float tinggi=lebar*(nomor==11 || nomor==17 || nomor==25?.43f:.84f);
        GUI.DrawTexture(new Rect(pusat.x-lebar*.5f,pusat.y-tinggi*.5f,lebar,tinggi),noda);
    }
}
