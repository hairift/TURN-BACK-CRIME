using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class Bangun
{
    public static void Windows()
    {
        foreach(var folder in new[]{"Perkara","Reaksi","JejakLanjut"})
        foreach(var id in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/Resources/"+folder}))
        {
            var jalurFoto=AssetDatabase.GUIDToAssetPath(id);
            var atur=(TextureImporter)AssetImporter.GetAtPath(jalurFoto);
            if(atur.npotScale!=TextureImporterNPOTScale.None || atur.mipmapEnabled)
            {
                atur.npotScale=TextureImporterNPOTScale.None;
                atur.mipmapEnabled=false;
                atur.alphaIsTransparency=folder=="Reaksi";
                atur.SaveAndReimport();
            }
        }
        foreach(string berkas in new[]{"LICENSE","Dokumentasi/Audio.md","Dokumentasi/Lisensi-lato.txt","Dokumentasi/Lisensi-barlowcondensed.txt","Dokumentasi/BACA-DULU.txt"})
        {
            System.IO.Directory.CreateDirectory("Hasil/Windows");
            System.IO.File.Copy(berkas,"Hasil/Windows/"+System.IO.Path.GetFileName(berkas),true);
        }
        PlayerSettings.bundleVersion="1.2.0";
        foreach(var nama in new[]{"Kamar","Rupiah","Yusuf","AutopsiYusuf","Laras","AutopsiLaras","Rizky","AutopsiRizky","Bagas","AutopsiBagas","BuktiStudio","Jejak","Identitas0","Identitas1","Identitas2"})
        {
            var impor=(TextureImporter)AssetImporter.GetAtPath("Assets/Resources/"+nama+".png");
            if(impor.npotScale!=TextureImporterNPOTScale.None || impor.mipmapEnabled)
            {
                impor.npotScale=TextureImporterNPOTScale.None;
                impor.mipmapEnabled=false;
                impor.SaveAndReimport();
            }
            var foto=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/"+nama+".png");
            if(!foto || Mathf.Abs((float)foto.width/foto.height-(nama=="Rupiah" || nama=="Jejak" || nama.StartsWith("Identitas")?1:16f/9f))>.025f)
                throw new System.Exception("Periksa ilustrasi "+nama);
        }
        for(int i=2;i<=25;i++)
        {
            var gambar=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/JejakLanjut/"+i+".png");
            if(!gambar || gambar.width<1200 || gambar.height<680)
                throw new System.Exception("Periksa ilustrasi lokasi kedua "+i);
        }
        Rekaman.ValidasiKampanye(System.IO.File.ReadAllLines("Assets/Resources/Nusantara.txt"));
        var dialog=System.IO.File.ReadAllLines("Assets/Resources/Naskah.txt");
        if(dialog.Length!=36) throw new System.Exception("Jumlah dialog tidak sesuai");
        for(int i=0;i<dialog.Length;i++)
        {
            var suara=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Suara/Ucapan"+i+".mp3");
            var bagian=dialog[i].Split('|');
            if(!suara || suara.length<.5f || suara.length>15f || bagian.Length!=2 || string.IsNullOrWhiteSpace(bagian[1]))
                throw new System.Exception("Periksa rekaman dan teks nomor "+i);
        }
        foreach(string nama in Rekaman.pemeran)
        {
            string berkas="Assets/Resources/Mimik"+nama+".png";
            // Pertahankan kisi tiga kolom agar wajah tidak melebar saat diimpor.
            var pengimpor=AssetImporter.GetAtPath(berkas) as TextureImporter;
            if(pengimpor && (pengimpor.npotScale!=TextureImporterNPOTScale.None || pengimpor.mipmapEnabled))
            {
                pengimpor.npotScale=TextureImporterNPOTScale.None;
                pengimpor.mipmapEnabled=false;
                pengimpor.alphaIsTransparency=true;
                pengimpor.SaveAndReimport();
            }
            var lembar=AssetDatabase.LoadAssetAtPath<Texture2D>(berkas);
            if(!lembar || lembar.width!=1536 || lembar.height!=1024)
                throw new System.Exception("Lembar ekspresi tidak sesuai untuk "+nama);
        }
        if(Rekaman.Jam(1439+1)!="00.00" || Rekaman.Jam(-1)!="23.59" || Rekaman.Jam(1286+8)!="21.34"
           || !Rekaman.Benar(1) || Rekaman.Benar(0) || Rekaman.Benar(2))
            throw new System.Exception("Uji waktu atau kesimpulan gagal");
        for(int i=-15;i<=15;i++)
            if(Rekaman.Cocok(i)!=(i==8)) throw new System.Exception("Koreksi tidak tepat");
        const string jalur="Assets/Latihan.unity";
        if(!System.IO.File.Exists(jalur))
        {
            var adegan=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            var kamera=new GameObject("Kamera").AddComponent<Camera>();
            kamera.clearFlags=CameraClearFlags.SolidColor;
            kamera.backgroundColor=Color.black;
            kamera.orthographic=true;
            kamera.gameObject.AddComponent<Rekaman>();
            if(!EditorSceneManager.SaveScene(adegan,jalur)) throw new System.Exception("Adegan gagal disimpan");
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(jalur,true)};
        PlayerSettings.productName="Turn Back Crime";
        PlayerSettings.companyName="Hairift";
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1280;
        PlayerSettings.defaultScreenHeight=720;
        PlayerSettings.resizableWindow=true;
        var ikon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Lencana.png");
        if(!ikon) throw new System.Exception("Ikon aplikasi tidak tersedia");
        PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown,new[]{ikon},IconKind.Application);
        AssetDatabase.SaveAssets();
        var hasil=BuildPipeline.BuildPlayer(new[]{jalur},"Hasil/Windows/TurnBackCrime.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(hasil.summary.result!=BuildResult.Succeeded) throw new System.Exception("Pembuatan aplikasi gagal");
    }
}
