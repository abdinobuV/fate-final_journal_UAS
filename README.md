# Fate / Final Journey — *Cosmos in the Lostbelt* Edition

> **Proyek UAS Mata Kuliah Pemrograman Visual** — Game *2D Action Roguelite / Bullet-Heaven* bergaya April Fools **Fate/Grand Order: Fate/Final Journey**, dibangun menggunakan **VB.NET (`.NET 10.0-windows`)**, **Windows Forms + GDI+ (`OptimizedDoubleBuffer`)**, dan engine audio polifonik **NAudio (`2.2.1`)**.

---

## 1. Gambaran Umum

**Fate / Final Journey** menghadapkan pasangan **Master + Servant** bergaya chibi Riyo melawan gelombang musuh dan **7 Raja Lostbelt (*Cosmos in the Lostbelt*)** dalam arena 2D berskala `3200 × 3200` dengan target 60 FPS.

### Fitur Utama
- **7 Stage Resmi *Cosmos in the Lostbelt* (`LB1`–`LB7`) + Endless Mode**:
  - `LB1` Anastasia (*Ivan the Terrible*), `LB2` Götterdämmerung (*Scáthach-Skadi*), `LB3` SIN (*Qin Shi Huang*), `LB4` Yuga Kshetra (*Arjuna Alter*), `LB5` Olympus (*Romulus-Quirinus*), `LB6` Avalon le Fae (*Morgan*), dan `LB7` Nahui Mictlan (*Kukulkan*).
  - Terbuka berurutan saat menang atau lebih awal memakai **QP** di Chaldea Terminal, lengkap dengan **3 baris dialog komedi Visual Novel (EN / ID)** pada intro stage & outro victory.
- **FGO Quest Difficulty Selector (`Recommend Lv.10` – `Lv.120`)**:
  - 12 tingkat kesulitan kelipatan 10 bergaya *Fate/Grand Order* (dari `Lv.10 Novice` hingga `Lv.100 Lostbelt EX` serta tier Palingenesis `Lv.110 Grail EX` & `Lv.120 Palingenesis`), dengan bonus hadiah QP hingga `+220%` dan stempel `-CLEAR-`.
- **Kurva Spawn Musuh Bertahap**:
  - Awal permainan (`0:00–1:30`) dimulai tenang agar pemain nyaman mengumpulkan **Ember (種火)** dan membangun senjata, lalu meningkat secara progresif menuju klimaks horde, `Ring Swarm`, `Fou Runner`, dan **Boss Phase 2 Overdrive (`<= 50% HP`)**.
- **8 Pasangan Master + Servant**:
  - Gudako/Gudao + Mash Kyrielight (*Chaldea*) serta 7 pasangan Crypter (`Kadoc + Anastasia`, `Ophelia + Sigurd`, `Hinako + Xiang Yu`, `Peperoncino + Ashwatthama`, `Wodime + Caenis`, `Beryl + Baobhan Sith`, `Daybit + Tezcatlipoca`), masing-masing memiliki stat pasif, senjata awal, dan **Noble Phantasm** unik.
- **10 Senjata Dasar + 10 Item Pasif + 10 Senjata Evolusi** (dilengkapi **Evolution Recipe Guide `[TAB]`** di Pause & Level-Up).
- **Audio Engine Polifonik (`NAudio`)**:
  - 5 track BGM otomatis berganti sesuai state (*Title, Terminal, Battle, Boss, Victory*) dengan crossfade & volume ducking saat Noble Phantasm / Evolusi.
  - 8 Signature SFX Noble Phantasm unik + SFX prosedural, slider BGM/SFX (`0–100%`), serta tombol mute per kanal.
- **Meta-Progression & Kualitas Hidup (QoL)**:
  - **Chaldea QP Shop** (upgrade permanen + refund), **Master Missions & Spirit Origin Codex**, **Master Profile** (Gender Gudako/Gudao, **Run History** 8 run terakhir), **Auto-Pause saat kehilangan fokus**, **Toggle Aim Mode (`AUTO` vs `CURSOR` `[F]`)**, **Dwi-Bahasa `EN / ID` `[L]`**, dukungan High-DPI (`PerMonitorV2`), serta backup save otomatis (`highscore.txt.bak`).

---

## 2. Arsitektur Kode & Penjelasan Teknis (Rubrik Pemrograman Visual)

Aplikasi dibangun di atas **Windows Forms (`Form1`)** dengan pemisahan `Partial Class` dan modul terstruktur (~16.900 baris kode VB.NET dengan `Option Strict On` dan `Option Explicit On`):

| File | Baris | Tanggung Jawab |
| :--- | :---: | :--- |
| `FateFinalJourney/Form1.vb` | ~1.894 | Field utama, constructor, lifecycle timer 60 FPS, input keyboard/mouse, auto-pause (`OnDeactivate`), state/BGM sync, multiplier kesulitan & cap musuh dinamis. |
| `FateFinalJourney/Form1.Combat.vb` | ~3.932 | Loop simulasi tempur, kurva spawning bertahap, AI musuh & Boss Phase 2, 10 senjata & 10 evolusi, proyektil, Noble Phantasm, Ember/Apple/Chest pickup, arena hazard. |
| `FateFinalJourney/Form1.WorldRender.vb` | ~2.212 | `OnPaint`, ubin arena & cuaca khas 7 Lostbelt, rendering entitas, aura pasif, proyektil, partikel, VFX, dan cache font GDI+. |
| `FateFinalJourney/Form1.MenusUI.vb` | ~4.078 | HUD tempur, off-screen radar, minimap, Title Screen, Chaldea Terminal, FGO Quest Difficulty Picker (`Lv.10–120`), Pair Select, QP Shop, Missions/Codex, Profile, dan modal overlay. |
| `FateFinalJourney/GameModels.vb` | ~1.798 | Model entitas, spesifikasi 7 Lostbelt, 12 tier Quest Difficulty, 8 pasangan Master+Servant, 10 senjata/pasif/evolusi, misi, dan dialog VN EN/ID. |
| `FateFinalJourney/AssetManager.vb` | ~1.117 | Pemuatan & caching sprite Playable/Enemies/Icons/Banners serta pin sprite Raja Lostbelt. |
| `FateFinalJourney/SoundManager.vb` | ~1.101 | Mixer polifonik `NAudio`, BGM crossfade + ducking, dan synthesizer SFX/NP. |
| `FateFinalJourney/ScoreManager.vb` | ~749 | Persistensi atomic `.tmp → .bak` pada `highscore.txt`, migrasi level, unlock stage/duo, misi, dan Run History. |

> **Catatan Tab `Form1.vb [Design]`**: `Form1` menggunakan `ControlStyles.OptimizedDoubleBuffer Or AllPaintingInWmPaint Or UserPaint` dengan custom rendering GDI+ penuh di `OnPaint` agar mampu merender hingga 95–210 musuh, proyektil, partikel, dan UI bergaya FGO secara stabil di **60 FPS** tanpa *flicker* ataupun overhead *control repaint* WinForms standar.

---

## 3. Daftar Kontrol

| Tombol / Aksi | Fungsi |
| :--- | :--- |
| `W A S D` / `Panah` | Gerakkan Servant (menu: navigasi stage / grid Quest Level) |
| `Space` | Dash cepat dengan *i-frames* singkat |
| `E` / `Klik Kanan` | Aktifkan **Noble Phantasm** saat NP Gauge 100% |
| `F` | Ganti **Aim Mode**: `AUTO` vs `CURSOR` (arah kursor mouse) |
| `1` / `2` / `3` | Pilih kartu upgrade saat Level-Up (`[S]` Shuffle, `[X]` Skip) |
| `Tab` | Di Pause/Level-Up: buka **Evolution Recipe Guide** • Di Terminal: ganti Level/Endless |
| `P` / `Esc` | Pause / Kembali |
| `L` | Ganti bahasa UI (**English `EN`** / **Indonesia `ID`**) |
| `U` | Mute / Unmute semua audio |
| `F11` | Toggle Layar Penuh (*Fullscreen*) |
| `H` / `J` / `G` / `C` / `P` | Pintasan Terminal: QP Shop / Missions / Codex / Pilih Duo / Profil Master |

---

## 4. Cara Menjalankan & Distribusi Build (`.exe`)

### Opsi A — Paket Portable `.exe` Siap Jalan (Direkomendasikan untuk Demo/Uji)
Paket build **Self-Contained `win-x64`** yang sudah berisi runtime `.NET 10.0` dan seluruh aset media (`339` sprite PNG & `5` track BGM MP3) tersedia melalui tautan **Google Drive** pada laporan proyek. Cukup ekstrak arsip `FateFinalJourney_Win64.zip` lalu jalankan **`FateFinalJourney.exe`**.

### Opsi B — Build dari Source Code
**Prasyarat**: Windows 10/11 (x64) dan [.NET 10.0 SDK](https://dotnet.microsoft.com/).

```powershell
# 1. Restore & Build
dotnet build FateFinalJourney\FateFinalJourney.vbproj

# 2. Jalankan langsung
dotnet run --project FateFinalJourney

# 3. Publish Self-Contained win-x64 (opsional)
dotnet publish FateFinalJourney\FateFinalJourney.vbproj -c Release -r win-x64 --self-contained true -o publish\FateFinalJourney_Win64
```

> **Catatan Aset Media**: Sesuai `.gitignore`, file biner media (`*.png`, `*.mp3`, `*.wav`, `*.ogg`) tidak disimpan di repository GitHub untuk menjaga ukuran repo tetap ringan. Jika menjalankan langsung dari `git clone` tanpa menyalin folder `Assets\` dari paket Google Drive, game tetap dapat dijalankan dengan fallback visual prosedural dan SFX tersintesis.

---

## 5. Atribusi Aset

- **Karakter & Konsep Visual**: Terinspirasi dari mini-game April Fools **Fate/Final Journey** (*Fate/Grand Order*, © TYPE-MOON / FGO PROJECT, ilustrasi gaya Riyo) — digunakan semata-mata untuk keperluan edukasi / tugas akademik non-komersial.
- **Audio BGM**: Musik berlisensi **CC0 / Public Domain** dari OpenGameArt (detail sumber tercatat di `FateFinalJourney/Assets/Audio/README_AUDIO.txt`), dipadukan dengan efek suara prosedural yang disintesis secara runtime melalui `NAudio`.

