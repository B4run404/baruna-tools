# Baruna tools

> Perkakas kerja harian — dibuat sendiri, untuk kebutuhan sendiri.

Kumpulan tool kecil berbasis web untuk mempermudah pekerjaan harian.
Semuanya berjalan **offline penuh** (font ter-embed, tanpa server, tanpa API),
data tersimpan di browser (localStorage), dan satu tool = satu file HTML yang
bisa dipakai di mana saja.

Dibuat oleh **Baruna Bagus Sadjiwo**.

---

## Beranda

`index.html` adalah gerbang: splash **"Baruna tools"** dengan tombol **Mulai**,
lalu muncul daftar tool yang tersedia. Tool baru didaftarkan di array `TOOLS`
di dalam `index.html`.

Tombol "Menu tools" di dalam tiap tool mengarah ke `index.html#tools` —
langsung ke daftar tool tanpa melewati splash.

## Tools

### 1. Laporan Atensi — `tools/laporan-atensi.html`

Menyusun **Laporan Atensi Pimpinan** pagi & sore dalam hitungan detik.

**Fitur:**

| Fitur | Keterangan |
|---|---|
| Dua template | LAPORAN PAGI (jam 17.30–07.30) & LAPORAN SORE (07.30–17.30) — pelaksana & jam otomatis berganti |
| Kop otomatis | Judul, tujuan, tempat, penutup, tanda tangan, NIP — sekali atur di *Data tetap* |
| Tanggal cerdas | Tanggal + nama hari dihitung otomatis (format Indonesia), ikut hari ini |
| ⚡ Tempel Pintar | Tempel pesan WhatsApp mentah (jam, nama pengirim, bold, judul) → otomatis jadi bullet rapi; baris yang dibuang bisa diklik untuk dikembalikan |
| Kirim via WA | Satu klik → WhatsApp terbuka dengan laporan sudah terisi (`wa.me`) |
| Riwayat | Laporan tersimpan & bisa disalin/dimuat ulang (maks. 60) |
| Cadangan | Unduh/impor seluruh data (pengaturan, draft, riwayat) dalam satu file `.json` |
| Lainnya | Salin cepat (Ctrl+Enter), unduh .txt, dark/light, draft tersimpan per template |

**Struktur laporan:** hanya *uraian kegiatan* (nomor 1) dan *pelaksana* (nomor 2)
yang berubah tiap hari — sisanya kop tetap yang terisi otomatis.

### 2. Jadwal Piket — `tools/jadwal-piket.html`

Menyusun **pengumuman jadwal piket harian** (perwira piket, penggeledahan
barang & orang, pendaftaran, pengawasan wartelsuspas, piket penggeledahan WBP).

| Fitur | Keterangan |
|---|---|
| 6 kategori tetap | Isi nama **satu per baris** — otomatis bernomor (1., 2., 3.) |
| Kategori kosong dilewati | Tidak ada namanya = kategori tidak ikut dikirim |
| Tanggal cerdas | Nama hari + tanggal otomatis (huruf besar, format pengumuman) |
| Catatan & judul tetap | 4 catatan + judul + penutup diatur sekali di *Data tetap* |
| Kirim via WA | wa.me sekali klik + riwayat + cadangan/impor data |

### 3. Kopi Tycoon — `tools/kopi-tycoon.html`

**Idle game penghilang stres** (mode: santai 🎮). Klik cangkir kopi → bangun
kerajaan kopi dari *Kopi Sachet* kantor sampai *Imperium Kopi Nasional*.

| Fitur | Keterangan |
|---|---|
| 10 generator kopi | Tiap punya penghasil/detik; harga naik 15% tiap pembelian |
| 4 upgrade klik | Sendok Kayu Resli → Pergelangan Hebat → Gelagat Kopi Anget |
| Biji emas | Muncul acak, klik = bonus besar |
| Progres offline | Ditutup pun kedai jalan (50% laju) — pulang kerja, kopi numpuk |
| Milestone & slogan jahil | Pencapaian + kalau klik terus muncul pissing honesty kantor |
| Skor tersimpan | localStorage; tombol Ulang dua-klik untuk mulai nol |

## Menjalankan

- **Lokal:** buka `index.html` di browser (dobel-klik). Tidak butuh internet.
- **Online:** aktifkan GitHub Pages (Settings → Pages → branch `main`), lalu
  buka `https://<user>.github.io/baruna-tools/`.
- **Aplikasi desktop:** dobel-klik `desktop/BarunaTools.exe` → jendela aplikasi
  "Baruna tools" (tanpa address bar, icon oranye). Mencari situs lokal dulu
  (offline penuh); kalau tidak ada, jatuh ke URL GitHub Pages.
  Kompilasi ulang:
  ```
  C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /out:BarunaTools.exe /win32icon:baruna.ico BarunaTools.cs
  ```
  Pin ke taskbar / Start untuk akses sekali klik. Data draft & riwayat tersimpan
  di profil Edge yang dipakai jendela aplikasi.

> Catatan: penyimpanan browser bersifat per-browser dan per-alamat. Pindah
> komputer/alamat = data baru — pakai *Unduh data / Impor data* di dalam tool
> untuk memindahkannya.

## Menambah tool baru

1. Buat file baru di `tools/nama-tool.html` (file HTML berdiri sendiri).
2. Daftarkan di array `TOOLS` dalam `index.html`:
   ```js
   { id:"nama-tool", name:"Nama Tool", chip:"Aktif",
     desc:"deskripsi singkat", url:"tools/nama-tool.html", icon:"<svg…>" }
   ```
3. Commit & push.

## Teknologi

- HTML + CSS + JavaScript murni — tanpa framework, tanpa build, tanpa dependensi
- Font ter-embed base64: **Plus Jakarta Sans** (Tokotype) & **JetBrains Mono**
- Desain: tema gelap hangat, aksen oranye, ikon SVG, micro-interactions

## Lisensi

Proyek pribadi — semua hak ada pada pemilik repo.
