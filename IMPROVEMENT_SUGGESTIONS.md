# Saran & Peningkatan — Fate / Final Journey

Dokumen ini berisi daftar rekomendasi peningkatan teknis, gameplay, UI/UX, audio, dan kesiapan presentasi UAS untuk proyek **Fate / Final Journey** (VB.NET `.NET 10.0-windows`, GDI+, `NAudio`).

---

## 0. Blueprint: Authentic *Cosmos in the Lostbelt* Edition

Rancangan inti untuk menyelaraskan game agar identik dengan atmosfer resmi April Fools **Fate/Final Journey** (*Cosmos in the Lostbelt*):

1. **7 Stage Resmi *Cosmos in the Lostbelt* (`LB1`–`LB7`) + Endless Mode**:
   - **LB1 — Anastasia** (*Permafrost Empire • Yaga Moscow*): terbuka sejak awal; mengalahkan Ivan membuka **LB2** & **Kadoc + Anastasia**.
   - **LB2 — Götterdämmerung** (*Century of Flame & Ice • Nordic Snow*): mengalahkan Skadi membuka **LB3** & **Ophelia + Sigurd**.
   - **LB3 — SIN** (*Crimson Beauty Under the Moon • Xianyang*): mengalahkan Qin Shi Huang membuka **LB4** & **Hinako + Xiang Yu**.
   - **LB4 — Yuga Kshetra** (*Final Dark Kali Yuga • Cosmic Lotus*): mengalahkan Arjuna Alter membuka **LB5** & **Peperoncino + Ashwatthama**.
   - **LB5 — Olympus** (*Interstellar Mountainous City • Starlight*): mengalahkan Romulus-Quirinus membuka **LB6** & **Wodime + Caenis**.
   - **LB6 — Avalon le Fae** (*Planet of the Fae • Fairy Britain*): mengalahkan Morgan membuka **LB7** & **Beryl + Baobhan Sith**.
   - **LB7 — Nahui Mictlan** (*Golden Sea of Trees • Underworld Sun*): mengalahkan Kukulkan membuka **Daybit + Tezcatlipoca**.
   - **Durasi & Buka Kunci**: Durasi **10 menit (`600` detik)** per Lostbelt; terbuka **berurutan otomatis** saat menang *atau* dapat dibuka lebih awal menggunakan **QP** langsung dari **Chaldea Terminal**, dengan banner **Endless Singularity** tetap di urutan paling bawah.
2. **7 Lostbelt King Final Bosses (Sprite Riyo Resmi + Phase 2 Enrage `< 50% HP`)**:
   - Pin sprite Riyo resmi per Lostbelt: `figure_205` (Ivan the Terrible), `figure_215` (Scáthach-Skadi), `figure_229` (Qin Shi Huang), `figure_247` (Arjuna Alter), `figure_280` (Romulus-Quirinus), `figure_309` (Morgan), `figure_373` (Kukulkan).
   - Saat HP Boss turun di bawah 50%, aktif **Phase 2 Overdrive** (shockwave + banner peringatan + tempo serangan & Signature NP unik Lostbelt King yang lebih intens).
3. **Atmosfer Visual & Dialog Komedi Riyo Khas FGO April Fools**:
   - **EXP Orbs → Ember / 種火 (Tanebi)**: api roh bercahaya 3 tingkat (Bronze, Silver/Cyan, Gold Super-Ember).
   - **Heal Orbs → Golden Apple**: ikon Golden Apple FGO dengan aura emas berkilau.
   - **Visual Novel Dialogue Box (EN / ID)**: 3 baris dialog komedi Riyo dengan potret Master/Servant vs Lostbelt King saat **Intro Stage** dan **Outro Victory** (`Space` / `Enter` / Klik untuk lanjut, tombol `[SKIP]`).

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

### 1.4 Kesiapan Rubrik UAS Pemrograman Visual (Tab Design & Dokumentasi) *(✅ Selesai)*
- **Status**: Sudah didokumentasikan lengkap di `README.md` (root repo) serta laporan akademis `laporan/Laporan_UAS_FateFinalJourney.docx`.
- **Detail**: Menjelaskan secara transparan alasan teknis pemakaian `OptimizedDoubleBuffer` + GDI+ custom rendering (`OnPaint`) demi menjaga 60 FPS stabil pada puluhan hingga ratusan entitas, arsitektur 4 `Partial Class`, daftar kontrol, cara build/run, dan atribusi aset.

---

## 2. Peningkatan Gameplay & Konten

### 2.1 Label Ikon & Jarak pada Indikator Arah Off-Screen *(✅ Selesai)*
- **Status**: Sudah diimplementasikan di `DrawOffscreenIndicators` dan `DrawEdgeArrow` pada `Form1.MenusUI.vb`.
- **Detail**: Setiap panah tepi layar kini menampilkan tag dan estimasi jarak meter (`BOSS`, `FOU`, `PORTAL`, `CHEST`, `APPLE`, `MAG`) agar prioritas arah langsung terbaca.

### 2.2 Boss Phase 2 (Enrage di HP < 50%) & Serangan Khas Stage *(✅ Selesai)*
- **Status**: Sudah diimplementasikan di `Form1.Combat.vb` (`UpdateEnemies`, `ExecuteBossSignatureAttack`, `SpawnBossEnemy`) untuk ketujuh Raja Lostbelt (`LB1`–`LB7`).
- **Detail**: Saat HP Boss/Overlord/Final Boss turun ke `<= 50%`, aktif transisi **Phase 2 Overdrive** (shockwave crimson-emas, getaran layar, banner peringatan, peningkatan kecepatan gerak `+18%`, cooldown serangan lebih cepat `0.72x`, serta tambahan proyektil/hazard khas Lostbelt).

### 2.3 Mini-Event Wave (Fou Runner / Golden Chest Rush) *(✅ Selesai)*
- **Status**: Sudah diimplementasikan di `SpawnFouRunner`, `UpdateEnemies`, dan `HandleEnemyDeath` (`Form1.Combat.vb`) serta dirender sebagai chibi Fou di `DrawEnemies` (`Form1.WorldRender.vb`).
- **Detail**: Target bonus *Fou Runner* muncul berkala setiap 180 detik (150 detik di Endless); bila berhasil dikalahkan sebelum kabur, memberi **+120 QP**, 8 Super-Ember emas, 1 Golden Apple, dan 1 Mini Chest.

### 2.4 Live Stats Panel di Pause Menu *(✅ Selesai)*
- **Status**: Sudah diimplementasikan di `DrawPauseOverlay` (`Form1.MenusUI.vb`).
- **Detail**: Pause Menu 2-kolom menampilkan ringkasan statistik tempur aktif (`HP`, `ATK Bonus`, `Move Speed`, `Area Size`, `Cooldown Reduction`, `Crit Chance`, `Boss Damage`, `NP Gain Rate`, `Magnet Radius`, `Guts`, dan `Evolutions`).

---

## 3. Peningkatan UX, Visual & Kontrol

### 3.1 Micro Hit-Stop / Slow-Motion Saat Boss Kalah & Evolution *(✅ Selesai)*
- **Status**: Sudah diimplementasikan via `TriggerSlowMotion` di `OnGameTick` (`Form1.vb`) serta dipicu pada `HandleEnemyDeath` (Overlord/Final Boss) dan `TriggerEvolutionAwakeningVfx` (`Form1.Combat.vb`).
- **Detail**: Efek *slow-motion* singkat (~0.22–0.28 detik pada skala waktu `0.25x`–`0.30x`) beriringan dengan ledakan bintang saat Boss besar tumbang atau Weapon Evolution terbuka.

### 3.2 Opsi Auto-Aim vs Mouse/Movement-Aim untuk Senjata Terarah *(✅ Selesai)*
- **Status**: Sudah diimplementasikan melalui `ToggleAimMode` (`[F]` di Gameplay/Pause & tombol di Pause Menu), `GetDirectionalAimAngle` (`Form1.Combat.vb`), reticle kursor (`Form1.WorldRender.vb`), indikator HUD (`Form1.MenusUI.vb`), dan persistensi `AimMode` (`ScoreManager.vb`).
- **Detail**: Pemain dapat beralih bebas antara **AIM: AUTO** dan **AIM: CURSOR** (`[F]`). Pada mode `CURSOR`, serangan terarah seperti *Excalibur*, *Musashi's Dual Blades*, *Black Keys*, *Gae Bolg*, *Fire Dragon Fan*, dan *Enuma Elish* membidik langsung ke posisi kursor mouse.

### 3.3 Dukungan High-DPI & Uji Resolusi Beragam *(✅ Selesai)*
- **Status**: Sudah dikonfigurasi `<ApplicationHighDpiMode>PerMonitorV2</ApplicationHighDpiMode>` di `FateFinalJourney.vbproj`, disertai penyesuaian tata letak responsif 2-kolom pada `DrawPauseOverlay` agar nyaman hingga batas `MinimumSize = (960, 620)` dan scaling Windows `125%`–`150%`.

---

## 4. Peningkatan Audio & Atmosfer

### 4.1 BGM Volume Ducking Saat Event Penting *(✅ Selesai)*
- **Status**: Sudah diimplementasikan di `SoundManager.vb` (`TriggerBgmDuck` dan slew volume di `BgmFadeProvider.Read`).
- **Detail**: Volume BGM turun halus sementara ke `35%` selama ~1.25–1.35 detik ketika **Noble Phantasm** atau **Weapon Evolution** aktif, lalu pulih otomatis.

### 4.2 Signature SFX Unik untuk 8 Noble Phantasm *(✅ Selesai)*
- **Status**: Sudah diimplementasikan di `SoundManager.vb` (`SynthNpForKind` & `_sfxNpByKind`) dan dipanggil per pasangan dari `TryActivateNoblePhantasm` (`Form1.Combat.vb`).
- **Detail**: Kedelapan jenis Noble Phantasm (`LordCamelot`, `ViyViyViy`, `BolverkGram`, `ConquerorsWrath`, `SudarshanaChakra`, `AnimaAnimusphere`, `FetchFailnaught`, `FirstSunXibalba`) masing-masing memiliki karakter efek suara unik.

### 4.3 Tombol Audio Test / Preview Saat Drag Slider BGM & SFX *(✅ Selesai)*
- **Status**: Sudah diimplementasikan di `DrawVolumeSlider`, `ToggleChannelMute`, dan `OnMouseDown` (`Form1.vb`), `Form1.MenusUI.vb` (Pause & Profile), serta tersimpan di `ScoreManager.vb` (`BgmMuted`, `SfxMuted`).
- **Detail**: Tersedia ikon speaker klik-langsung di sebelah masing-masing slider **BGM** dan **SFX** untuk mute/unmute per kanal secara independen, ditambah preview klik saat slider SFX dilepas.

---

## 5. Optimasi Performa & Keamanan Data

### 5.1 Caching Objek GDI+ (`Font`, `Pen`, `Brush`) *(✅ Selesai)*
- **Status**: Sudah diimplementasikan di `Form1.vb` dan `Form1.WorldRender.vb`, serta di-dispose rapi di `OnFormClosed`.
- **Detail**: `Font` dan `StringFormat` pada jalur render 60 FPS (`DrawEscapePortal`, `DrawEnemies`, `DrawProjectiles`, `DrawDamageTexts`, dan `DrawEdgeArrow`) kini memakai instance ter-cache untuk menekan alokasi Garbage Collector.

### 5.2 Backup Save File & Riwayat Run (*Run History*) *(✅ Selesai)*
- **Status**: Sudah diimplementasikan di `ScoreManager.vb` (`TryLoadScoreFromFile`, `SaveHighScore`, `RecordRunHistory`), `GameModels.vb` (`RunHistoryEntry`), `Form1.Combat.vb`, dan tab `STATS / HISTORY` di Master Profile (`Form1.MenusUI.vb`).
- **Detail**: Penyimpanan menggunakan pola tulis temp + backup `highscore.txt.bak` + fallback otomatis jika file utama korup/hilang, serta mencatat hingga 8 riwayat run terakhir (`WIN/KO`, Lostbelt/Endless, Duo, Durasi, Kills, Evolutions).

### 5.3 Paket Distribusi / Portable Build untuk Demo *(✅ Selesai)*
- **Status**: Terdokumentasi di `README.md` dan dibuild dengan paket self-contained `win-x64`:
  ```powershell
  dotnet publish FateFinalJourney\FateFinalJourney.vbproj -c Release -r win-x64 --self-contained true -o publish\FateFinalJourney_Win64
  ```
- **Detail**: Output `publish/` dan `laporan/` diabaikan di `.gitignore` agar repository GitHub tetap bersih dan ringan, sementara paket portable `.exe` lengkap dengan `Assets\` siap diupload ke Google Drive.

### 5.4 Kurva Spawn Bertahap & FGO Quest Difficulty Selector (`Lv.10–120`) *(✅ Selesai)*
- **Status**: Diimplementasikan di `GameModels.vb`, `ScoreManager.vb`, `Form1.vb`, `Form1.Combat.vb`, dan `Form1.MenusUI.vb`.
- **Detail**: Cap musuh aktif, interval spawn, burst count, Ring Swarm (`0:40 → 1:35`), serta jenis musuh (`Normal → Fast → Ranged → Tank`) kini meningkat mulus mengikuti durasi run. Pemilih level `1–99` diganti menjadi **FGO Quest Difficulty Grid 2×6 (`Recommend Lv.10` s.d. `Lv.120` Palingenesis)** kelipatan 10 dengan bonus QP hingga `+220%` dan stempel `-CLEAR-`.

---

## 6. Matriks Prioritas Implementasi

| Item Peningkatan | Dampak | Usaha | Status / Urutan |
| :--- | :---: | :---: | :---: |
| 0. Authentic *Cosmos in the Lostbelt* Edition (`LB1`–`LB7`, 7 Raja Lostbelt, Ember/Golden Apple, VN Riyo) | Sangat Tinggi (Otentik) | Besar | ✅ **Selesai** |
| 1.3 Refactor `Form1.vb` ke `Partial Class` | Tinggi (Maintenance) | Sedang | ✅ **Selesai (`3e6c9d4`)** |
| 1.1 Evolution Recipe Guide di Pause/Level-Up | Tinggi (UX Pemain) | Kecil | ✅ **Selesai** |
| 1.2 Auto-Pause saat window lose focus | Tinggi (Safety) | Sangat Kecil | ✅ **Selesai** |
| 2.1–2.4 Gameplay (Off-screen Tag, Phase 2, Fou Runner, Live Stats) | Tinggi (Seru & UX) | Sedang | ✅ **Selesai** |
| 3.1–3.3 UX & Kontrol (Slow-Mo, Cursor Aim `[F]`, PerMonitorV2 High-DPI) | Tinggi (Responsif) | Sedang | ✅ **Selesai** |
| 4.1–4.3 Audio (BGM Ducking, 8 Signature NP SFX, Per-Channel Mute) | Sedang-Tinggi | Sedang | ✅ **Selesai** |
| 5.1–5.2 Performa & Save Data (Cached GDI+ Fonts, `.bak` Backup, Run History) | Tinggi (60 FPS & Aman) | Sedang | ✅ **Selesai** |
| 5.4 Kurva Spawn Bertahap & FGO Quest Difficulty Selector (`Lv.10–120`) | Tinggi (Balancing & UX) | Sedang | ✅ **Selesai** |
| 1.4 & 5.3 `README.md`, Laporan UAS & Publish Self-Contained `.exe` | Tinggi (UAS) | Kecil | ✅ **Selesai** |

