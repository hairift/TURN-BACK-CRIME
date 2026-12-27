"""Jalankan setelah menyunting PEKERJAAN.md dan Kampanye.md."""
from pathlib import Path
from html import escape
import re

folder = Path(__file__).resolve().parent
def teks(nilai):
    return escape(re.sub(r"\[([^\]]+)\]\([^)]+\)", r"\1", nilai))

baris = []
tugas = []
wilayah = []
for kalimat in (folder/"Kampanye.md").read_text(encoding="utf8").splitlines():
    if kalimat.startswith("## "):
        area = kalimat[3:]
    if re.match(r"^\| \d+", kalimat):
        if area not in wilayah:
            wilayah.append(area)
        kolom = [teks(x.strip()) for x in kalimat.strip("|").split("|")]
        assert len(kolom) == 8 and int(kolom[0]) == len(baris)+1
        kolom.insert(2, teks(area))
        baris.append('<tr data-area="'+teks(area)+'">' + ''.join(
            '<td class="'+('ada' if x in ('Ada','Lulus','Bisa tamat') else '')+'">'+x+'</td>'
            for x in kolom)+'</tr>')
assert len(baris) == 100
for kalimat in (folder.parent/"PEKERJAAN.md").read_text(encoding="utf8").splitlines():
    if kalimat.startswith("##"):
        bagian = kalimat.lstrip("# ")
    if kalimat.startswith(("- [x] ", "- [ ] ")):
        selesai = kalimat[3]=='x'
        tugas.append('<li data-status="'+('selesai' if selesai else 'terbuka')+'"><b>'+
                     ('✓ ' if selesai else '○ ')+teks(bagian)+'</b> '+teks(kalimat[6:])+'</li>')

halaman = """<!doctype html><html lang=id><meta charset=utf-8>
<meta name=viewport content="width=device-width,initial-scale=1">
<title>Monitor produksi • Turn Back Crime</title>
<style>
*{box-sizing:border-box}body{margin:auto;max-width:1260px;background:#091728;color:#edf6ff;font:16px/1.5 'Segoe UI',sans-serif;padding:4vw}
header{background:linear-gradient(90deg,#081625 20%,#0816254f),url(Menu.png) center/cover;padding:32px;border-left:6px solid #ffc434}
h1{font-size:clamp(30px,5vw,60px);line-height:1;margin:16px 0}strong,b{color:#ffc434}span{color:#b5ccdc}
nav{padding:16px 0;position:sticky;top:0;background:#091728;display:flex;flex-wrap:wrap;gap:7px;align-items:center}
select,input,button{border:1px solid #4a637e;background:#102942;color:white;font:inherit;border-radius:6px;padding:9px;max-width:100%}
button{background:#ffc434;color:#091728;cursor:pointer;font-weight:bold}
table{width:100%;border-collapse:collapse;white-space:nowrap}th,td,li{border-bottom:1px solid #27415a;padding:11px;text-align:left}
th{background:#15324c}td{color:#a6bfd6}.ada,li[data-status=selesai] b{color:#63eebc}td:nth-child(2){color:white;font-weight:bold}
div{overflow:auto}ul{padding:0;list-style:none}li b{display:block}tr:hover,li:hover{background:#152c40}
</style>
<header><strong>TURN BACK CRIME</strong><h1>Monitor produksi</h1>
<span id=ringkas></span></header>
<nav><select id=jenis aria-label=Tampilan><option>Kasus</option><option>Pekerjaan</option></select>
<input id=cari placeholder="Cari judul atau tugas" aria-label=Pencarian>
<select id=area aria-label=Wilayah><option value="">Semua wilayah</option>""" + ''.join(
    '<option>'+teks(x)+'</option>' for x in wilayah) + """</select>
<select id=ilustrasi aria-label=Ilustrasi><option value="">Semua ilustrasi</option><option value="Ada">Autopsi khusus</option><option value="Ruang bersama">Perlu gambar khusus</option></select>
<select id=status aria-label=Status><option value="">Semua status</option><option value=terbuka>Belum selesai</option><option value=selesai>Sudah selesai</option></select>
<button id=atur>Atur ulang</button><span id=jumlah></span></nav>
<div id=kasus><table><thead><tr><th>No.</th><th>Kasus</th><th>Wilayah</th><th>Foto korban</th><th>Autopsi</th><th>Alur</th><th>Ekspresi</th><th>Suara</th><th>Uji</th></tr></thead>
<tbody>""" + ''.join(baris) + """</tbody></table>
<p>Status kasus mengikuti alur yang bisa ditamatkan. Nomor 5 sampai 100 berbagi ruang dokter. Tim saja berarti ekspresi penyidik berubah dan potret saksi masih statis. Periksa kolom lain untuk melihat kekurangan produksi.</p></div>
<ul id=tugas hidden>""" + ''.join(tugas) + """</ul>
<script>
const ambil=id=>document.getElementById(id)
const [jenis,cari,area,statusPilihan,kasus,tugas]=['jenis','cari','area','status','kasus','tugas'].map(ambil)
const gambar=ambil('ilustrasi')
const daftar=Array.from(document.querySelectorAll('tbody tr'))
for(const r of daftar) r.dataset.status=r.cells[5].textContent==='Bisa tamat'?'selesai':'terbuka'
ambil('ringkas').textContent=daftar.filter(r=>r.dataset.status==='selesai').length+' kasus bisa ditamatkan dari '+daftar.length+' | '+daftar.filter(r=>r.cells[4].textContent==='Ada').length+' autopsi khusus   •   '+document.querySelectorAll('li[data-status=terbuka]').length+' tugas terbuka'
function tampil(){
 const kerja=jenis.selectedIndex===1
 kasus.hidden=area.hidden=gambar.hidden=kerja
 tugas.hidden=!kerja
 let n=0
 for(const r of kerja?tugas.children:daftar){
 r.hidden=(!kerja && gambar.value && r.cells[4].textContent!==gambar.value)||(!kerja && area.value && r.dataset.area!==area.value)||(statusPilihan.value && r.dataset.status!==statusPilihan.value)||!r.textContent.toLowerCase().includes(cari.value.trim().toLowerCase())
 if(!r.hidden)n++
 }
 ambil('jumlah').textContent=n+' hasil'
}
document.querySelector('nav').oninput=tampil
ambil('atur').onclick=()=>{cari.value=gambar.value=area.value=statusPilihan.value='';tampil()}
tampil()
</script></html>"""
(folder/"Monitor.html").write_bytes(halaman.encode("utf8"))
print(len(baris), "kasus dan", len(tugas), "tugas")
