# Saran & Peningkatan — Fate / Final Journey

Dokumen ini berisi daftar rekomendasi peningkatan teknis, gameplay, UI/UX, audio, dan kesiapan presentasi UAS untuk proyek **Fate / Final Journey** (VB.NET `.NET 10.0-windows`, GDI+, `NAudio`).

---

## 1. Prioritas Tinggi (Dampak Besar & Cepat Terasa)

### 1.1 Synthesis / Evolution Recipe Guide di Dalam Run *(✅ Selesai)*
- **Status**: Sudah diimplementasikan di `Form1.MenusUI.vb` (`DrawEvolutionRecipeModal`), `Form1.WorldRender.vb`, dan `Form1.vb`.
- **Detail**: Tombol **`RECIPES [TAB]`** / **`RESEP [TAB]`** tersedia di **Pause Menu** (`DrawPauseOverlay`) dan **Level-Up** (`DrawLevelUpOverlay`) untuk menampilkan grid 10 resep lengkap (`Weapon Lv.5 + Passive Lv.1+ -> Evolution`) lengkap dengan status kepemilikan & level saat ini (`★ EVOLVED`, `READY!`, `1/2`, badge level).

### 1.2 Auto-Pause Saat Window Kehilangan Fokus *(✅ Selesai)*
- **Status**: Sudah diimplementasikan di `OnDeactivate` pada `Form1.vb`.
- **Detail**: Saat window kehilangan fokus (`Alt + Tab` atau pindah jendela) ketika `_gameState = GameState.Playing`, game otomatis masuk ke `GameState.Paused` serta mereset input & drag slider agar run tetap aman.

### 1.3 Memecah `Form1.vb` ke Beberapa `Partial Class` *(✅ Selesai di Commit `3e6c9d4`)*
- **Status**: Sudah diimplementasikan bersama nested `<DependentUpon>Form1.vb</DependentUpon>` di `FateFinalJourney.vbproj` untuk kerapian **Solution Explorer** Visual Studio:
  - `Form1.vb` (**1.460 baris**): Fields, Constructor, Setup/Reset, Input, Timer, State/BGM Sync, Stat Multipliers
  - `Form1.Combat.vb` (**3.702 baris**): Update Loop, Spawning, Enemy AI, 10 Weapons & Evolutions, Projectiles, Noble Phantasm, Pickups, Arena Hazards
  - `Form1.WorldRender.vb` (**2.084 baris**): `OnPaint`, Arena Tiles, Landmarks, Entities, Passive Auras, Projectiles, Particles, VFX
  - `Form1.MenusUI.vb` (**3.485 baris**): HUD, Off-Screen Indicators, Minimap, Title Screen, Chaldea Terminal, Pair Select, Shop, Missions/Codex, Profile, Overlays

### 1.4 Kesiapan Rubrik UAS Pemrograman Visual (Tab Design & Dokumentasi)
- **Konteks**: `Form1` saat ini dirender sepenuhnya lewat GDI+ (`OnPaint`), sehingga tab `Form1.vb [Design]` di Visual Studio tampil sebagai form polos `1120 × 700`.
- **Saran**:
  - Jika dosen mewajibkan adanya komponen Toolbox yang terlihat di Designer, pertimbangkan membuat Form launcher/settings ringan berbasis kontrol WinForms (atau dokumentasikan dengan jelas alasan penggunaan `OptimizedDoubleBuffer` + GDI+ demi 60 FPS pada puluhan entity).
  - Buat `README.md` di root repo berisi deskripsi game, daftar kontrol, fitur utama, cara build/run, serta atribusi aset (sprite FGO/Riyo & audio CC0 OpenGameArt).

---

## 2. Peningkatan Gameplay & Konten

### 2.1 Label Ikon & Jarak pada Indikator Arah Off-Screen
- **Kondisi saat ini**: `DrawOffscreenIndicators` di `Form1.MenusUI.vb` sudah menggambar panah tepi layar untuk Boss, Heal Orb, Escape Portal, Boss/Mini Chest, dan Super Magnet, namun hanya berupa segitiga warna tanpa keterangan teks.
- **Saran**: Tambahkan tag kecil (`BOSS`, `PORTAL`, `CHEST`) atau estimasi jarak di dekat `DrawEdgeArrow` agar pemain langsung bisa membedakan prioritas arah di tepi layar.

### 2.2 Boss Phase 2 (Enrage di HP < 50%) & Serangan Khas Stage
- **Saran**: Di `UpdateEnemies` (`Form1.Combat.vb`), saat HP Boss/Overlord/Final Boss turun di bawah 50%, aktifkan transisi singkat (shockwave + teks `PHASE 2: OVERDRIVE`) dengan variasi pola serangan baru (misalnya tembakan peluru melingkar atau hazard berturut-turut) agar pertarungan Boss lebih berkesan dibanding musuh biasa.

### 2.3 Mini-Event Wave (Fou Runner / Golden Chest Rush)
- **Saran**: Di `UpdateSpawning` (`Form1.Combat.vb`), setiap beberapa menit (misalnya menit 3, 6, dan 9 di Level Mode atau periodik di Endless), hadirkan target bonus seperti *Fou Runner* yang lari cepat melintasi layar — jika berhasil dikalahkan sebelum kabur, menjatuhkan banyak QP atau EXP Orb emas.

### 2.4 Live Stats Panel di Pause Menu
- **Saran**: Di `DrawPauseOverlay` (`Form1.MenusUI.vb`), tampilkan ringkasan statistik karakter aktif di sisi kiri/kanan overlay (`ATK %`, `Move Speed`, `Area %`, `Cooldown %`, `Crit %`, `Magnet Radius`, `Boss DMG %`) supaya pemain bisa melihat langsung total akumulasi efek dari **Pair + Passives + Meta Shop**.

---

## 3. Peningkatan UX, Visual & Kontrol

### 3.1 Micro Hit-Stop / Slow-Motion Saat Boss Kalah & Evolution
- **Saran**: Tambahkan efek dramatis singkat (~0.25 detik *slow-motion* `dt * 0.25F` di `OnGameTick` / `UpdateGame`) tepat ketika Final Boss atau Overlord Boss dikalahkan, beriringan dengan ledakan bintang emas.

### 3.2 Opsi Auto-Aim vs Mouse/Movement-Aim untuk Senjata Terarah
- **Saran**: Sediakan opsi toggle **`AIM MODE: AUTO / CURSOR`** (misal tombol `[F]` di `Form1.vb` atau di Pause/Profile). Pada mode `CURSOR`, senjata arah di `UpdateWeapons` (`Form1.Combat.vb`) seperti *Excalibur*, *Musashi's Dual Blades*, dan *Enuma Elish* menebas ke arah kursor mouse, memberi kendali manual bagi pemain yang suka *kiting*.

### 3.3 Dukungan High-DPI & Uji Resolusi Beragam
- **Kondisi saat ini**: `Form1.Designer.vb` memakai `AutoScaleMode = AutoScaleMode.None` dengan batas `MinimumSize = (960, 620)`.
- **Saran**: Uji tata letak `Chaldea Terminal`, `Pair Select`, `Missions/Codex`, dan `Profile` pada resolusi layar laptop 1366×768, 1280×720, serta Windows Display Scaling `125%` / `150%` agar tidak ada teks atau kartu yang terpotong di resolusi kecil.

---

## 4. Peningkatan Audio & Atmosfer

### 4.1 BGM Volume Ducking Saat Event Penting
- **Saran**: Di `SoundManager.vb`, turunkan volume BGM sementara (misalnya 35% selama ~1.2 detik) ketika **Noble Phantasm** atau **Evolution Awakening** aktif, lalu kembalikan halus agar fanfare dan suara jurus terdengar jauh lebih megah.

### 4.2 Signature SFX Unik untuk 8 Noble Phantasm
- **Saran**: Saat ini semua pasangan memakai `PlayNoblePhantasm()`. Membedakan karakter suara tiap NP (misalnya denting perisai baja untuk *Lord Camelot*, ledakan badai es untuk *Viy*, gemuruh petir untuk *Anima Animusphere*) akan mempertegas identitas masing-masing Master + Servant.

### 4.3 Tombol Audio Test / Preview Saat Drag Slider BGM & SFX
- **Saran**: Saat slider SFX digeser di **Profile** atau **Pause**, sudah memutar `PlayUiClick()` ketika dilepas — bisa ditambahkan label ikon speaker kecil di sebelah slider yang dapat diklik untuk mute per kanal (*BGM only* atau *SFX only*).

---

## 5. Optimasi Performa & Keamanan Data

### 5.1 Caching Objek GDI+ (`Font`, `Pen`, `Brush`)
- **Masalah saat ini**: Di metode render pada `Form1.WorldRender.vb` yang dipanggil 60 kali per detik (`DrawEnemies`, `DrawProjectiles`, `DrawPlayerPassiveAuras`, `DrawDamageTexts`), masih ada pembuatan `New Font(...)`, `New Pen(...)`, `New SolidBrush(...)`, dan `New StringFormat(...)` di dalam loop per frame/per projectile.
- **Saran**: Pindahkan `Font` dan `StringFormat` ke field form yang dibuat sekali saat `Initialize` dan di-dispose di `OnFormClosed` (`Form1.vb`). Hal ini mengurangi tekanan Garbage Collector dan menjaga frame time tetap stabil saat proyektil evolusi memenuhi layar di menit ke-8+ Endless Mode.

### 5.2 Backup Save File & Riwayat Run (*Run History*)
- **Saran**: Di `ScoreManager.vb`, simpan `highscore.txt.bak` sebelum menimpa `highscore.txt` (atau gunakan write-temp + move) agar progres QP dan karakter tidak hilang bila aplikasi tertutup mendadak, serta tambahkan catatan **5–10 riwayat run terakhir** (*pair*, *mode*, *stage*, *durasi*, *kills*, *evolutions*) untuk ditampilkan di **Master Profile**.

### 5.3 Paket Distribusi / Portable Build untuk Demo
- **Saran**: Tambahkan skrip atau instruksi publish di `README.md`:
  ```powershell
  dotnet publish FateFinalJourney\FateFinalJourney.vbproj -c Release -r win-x64 --self-contained false
  ```
  dan pastikan aset lokal (`Assets\Playable\`, `Assets\UI\`, `Assets\Audio\`) terdokumentasi cara pemasangannya jika ada rekan/dosen yang melakukan `git clone` (karena file `.png` dan `.mp3` diabaikan di `.gitignore`).

---

## 6. Matriks Prioritas Implementasi

| Item Peningkatan | Dampak | Usaha | Status / Urutan |
| :--- | :---: | :---: | :---: |
| 1.3 Refactor `Form1.vb` ke `Partial Class` | Tinggi (Maintenance) | Sedang | ✅ **Selesai (`3e6c9d4`)** |
| 1.1 Evolution Recipe Guide di Pause/Level-Up | Tinggi (UX Pemain) | Kecil | ✅ **Selesai** |
| 1.2 Auto-Pause saat window lose focus | Tinggi (Safety) | Sangat Kecil | ✅ **Selesai** |
| 5.1 Caching `Font` & `StringFormat` di render loop | Tinggi (Performa 60 FPS) | Sedang | **1** |
| 2.4 Live Stats Panel di Pause Menu | Sedang-Tinggi | Kecil | **2** |
| 2.2 Boss Phase 2 + serangan unik stage | Tinggi (Seru) | Sedang | **3** |
| 4.1 BGM Ducking saat NP / Evolution | Sedang | Kecil | **4** |
| 2.1 Label ikon & jarak indikator off-screen | Sedang | Sangat Kecil | **5** |
| 1.4 `README.md` + Publish Portable `.exe` | Tinggi (UAS) | Kecil | **6** |

