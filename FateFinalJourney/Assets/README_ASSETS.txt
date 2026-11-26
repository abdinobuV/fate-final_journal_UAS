============================================================
FATE / FINAL JOURNEY - PANDUAN ASET GAMBAR (SPRITE PNG)
============================================================

1. Folder Assets\Playable\
   - Masukkan file *.png karakter chibi favorit Anda di sini
     (nama file bebas, otomatis terbaca di Main Menu).
   - Digunakan untuk pilihan karakter Player dan Partner Servant.

2. Folder Assets\Enemies\
   - Masukkan kumpulan file *.png musuh (misalnya figure_001.png
     sampai figure_300.png atau lebih).
   - Game hanya menyimpan daftar path saat startup, lalu memuat
     maksimal 30 sprite musuh acak (96x96 px) + 1 Boss (144x144 px)
     setiap kali permainan baru dimulai agar RAM tetap ringan.

3. File Assets\bg.png (Opsional)
   - Jika ada, dipakai sebagai latar arena permainan.

Catatan:
- Semua PNG otomatis dipotong margin transparannya (auto-trim)
  dan diperkecil ke resolusi optimal saat dimuat.
- Jika folder masih kosong, game tetap berjalan normal memakai
  gambar chibi GDI+ bawaan.

