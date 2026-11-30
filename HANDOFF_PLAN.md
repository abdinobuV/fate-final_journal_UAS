# Fate / Final Journey — Context Handoff & Next-Step Plan

> **Tujuan file ini**: Menyimpan ringkasan lengkap kondisi project, keputusan desain, daftar fitur yang sudah selesai, kendala teknis, serta rencana lanjutan agar Anda bisa melanjutkan pengembangan di **context window baru** tanpa kehilangan konteks.

---

## 1. Starter Prompt untuk Context Window Baru

Salin dan kirim pesan berikut saat membuka chat/context window baru:

```text
Baca file HANDOFF_PLAN.md di workspace terlebih dahulu, lalu lanjutkan pengerjaan dari sana. Cek git status dan pastikan build masih 0 warning/error sebelum melakukan perubahan.
```

---

## 2. Status Project Saat Ini

- **Repository / Branch**: `main` at commit `128e4ae` (`origin`: `https://github.com/abdinobuV/fate-final_journal_UAS.git`)
- **Framework**: VB.NET Windows Forms (`.NET 10.0-windows`), `Option Strict On`, `Option Explicit On`, GDI+ custom rendering (`OptimizedDoubleBuffer`)
- **Dependencies**: `NAudio` `2.2.1` (NuGet di `FateFinalJourney/FateFinalJourney.vbproj`)
- **Build Verification Terakhir**:
  - `dotnet build FateFinalJourney\FateFinalJourney.vbproj` → **Build succeeded. 0 Warning(s), 0 Error(s)**.
  - Jalankan game: `dotnet run --project FateFinalJourney`

### Riwayat Commit Terbaru
1. `128e4ae` — `Add NAudio polyphonic mixer, 5-track BGM switcher, Fate SFX, volume sliders, and title banner fix`
2. `469183d` — `Overhaul 10 weapons/passives/evolutions, 8 Master+Servant duos, April Fools title screen, and combat VFX`
3. `0850877` — `Stage 8: QP shop, damage breakdown, Terminal/Servant Select UI, EN/ID toggle, and smooth idle`

---

## 3. Arsitektur & Daftar File Penting

| File | Peran |
| :--- | :--- |
| `FateFinalJourney/FateFinalJourney.vbproj` | Konfigurasi `.NET 10.0-windows`, `app_icon.ico`, `NAudio 2.2.1`, dan salinan otomatis `Assets\**\*` ke output. |
| `FateFinalJourney/Form1.vb` | Loop game utama (60 FPS), AI musuh, sistem senjata/pasif/evolusi, VFX, seluruh UI layar (Title, Terminal, Select, Shop, Missions/Codex, Profile, HUD, LevelUp, Chest, Pause, Victory, Game Over). (~10.701 baris) |
| `FateFinalJourney/GameModels.vb` | Entity models (`PlayerEntity`, `PartnerEntity`, `EnemyEntity`, `ProjectileEntity`, dll.), `MasterServantPairSpec` (8 pasangan), `GameKeys` (10 senjata, 10 pasif, 10 evolusi, stage, misi, meta upgrade). |
| `FateFinalJourney/AssetManager.vb` | Loader sprite Riyo Playable & Enemies, konversi preview/chibi, pemetaan pasangan aktif (`SetActivePair`), dan `IsMasterCharacterId` (menyaring 9 karakter Master agar tidak masuk pool musuh/Codex). |
| `FateFinalJourney/SoundManager.vb` | Engine audio polifonik `NAudio` (`MixingSampleProvider` 44.1 kHz Stereo), 5 BGM scene dengan looping + crossfade halus, serta 22 SFX Fate-styled prosedural/WAV dengan throttle cooldown & pitch streak. |
| `FateFinalJourney/ScoreManager.vb` | Persistensi `highscore.txt` (`TotalQP`, `Meta*Level`, `Language`, `MasterGender`, `SelectedPairId`, `UnlockedPairIds`, `ClaimedMissionIds`, `DiscoveredOrigins`, `BgmVolume`, `SfxVolume`, `AudioMuted`, dll.). |
| `.gitignore` | Mengabaikan `bin/`, `obj/`, `highscore.txt`, aset gambar (`*.png`, `*.PNG`), dan aset audio (`*.mp3`, `*.wav`, `*.ogg`). |

---

## 4. Fitur yang Sudah Selesai

### A. Gameplay, Scaling & Enemy AI
- **Level Mode (durasi 10 menit / `600` detik)** + **Infinite/Endless Mode** dengan tingkat kesulitan yang terus meningkat seiring waktu (jumlah spawn, HP multiplier kuadratik-halus, kecepatan, burst swarm, dan pengumuman `THREAT LV.N!`).
- **Enemy AI Anti-Clumping & Variasi Serangan**:
  - *Normal*: flanking melengkung agar mengepung pemain.
  - *Fast*: gerak zig-zag + telegraphed lunge dash.
  - *Tank*: juggernaut + telegraphed ground slam shockwave.
  - *Ranged*: menjaga jarak orbital caster (`205..330px`) + tembakan 1 atau 3 arah.
  - *Boss & Overlord*: telegraph dash, radial blast, dan hazard arena sesuai tema stage.

### B. 10 Senjata Dasar + 10 Pasif + 10 Evolusi Resmi (*Fate/Final Journey*)
1. `Musashi's Dual Blades` + `Magical Bushido Musashi` → `Six Realms Five Planes`
2. `Black Keys` + `Assassin's Mask` → `Knight of Owner`
3. `Medjed-sama` + `Tutankhamun Rice` → `Ramesseum Tentyris`
4. `Mini Tarasque` + `Sparrow's Bounty` → `Unlimited Blade Works`
5. `Shinpen Kidokushu` + `Golden Onigiri` → `Kusanagi Great Sword`
6. `Five Stones` + `Special Dango` → `Apollo Plush Toy`
7. `Age of Babylon` + `Chalice of Treasure` → `Enuma Elish`
8. `Excalibur` + `Altrium` → `Unnamed Victory Sword`
9. `Gae Bolg` + `Cheesecake` → `Creed Coinhen`
10. `Fire Dragon Fan` + `Pumpkin Lantern` → `Lingerie Pillow Fight`

*(Ditambah consumable `Golden Apple` = total 31 ikon PNG di `Assets/UI/Icons/`.)*

### C. 8 Pasangan Master + Servant (Paket Lengkap)
1. `[Chaldea]` Gudako/Gudao + Mash Kyrielight *(default unlocked; toggle Gender di Profile/Select)*
2. `[LB1]` Kadoc Zemlupus + Anastasia
3. `[LB2]` Ophelia Phamrsolone + Sigurd
4. `[LB3]` Hinako Akuta + Xiang Yu
5. `[LB4]` Scandinavia Peperoncino + Ashwatthama
6. `[LB5]` Kirschtaria Wodime + Caenis
7. `[LB6]` Beryl Gut + Baobhan Sith
8. `[LB7]` Daybit Sem Void + Tezcatlipoca

Setiap pasangan memiliki pasif stat unik, senjata awal tersendiri, **Noble Phantasm** aktif masing-masing, serta syarat unlock via milestone atau pembelian QP.

### D. Tampilan UI, Terminal, Title Screen & Persistensi
- **FGO April Fools Title Screen (`GameState.TitleScreen`)**: parade sprite Riyo, logo `Fate/Final Journey`, banner `TOUCH SCREEN / PRESS ENTER TO START` terukur rapi (`NoWrap`), transisi kilat putih-cyan ke Chaldea Terminal.
- **Chaldea Terminal (`MainMenu`)**, **Pair Select (`PlayerSelect`)** dengan carousel 8 pasangan + stat bar FGO + unlock QP, **QP Shop**, **Master Missions & Spirit Origin Codex**, **Master Profile** (Gender Gudako/Gudao, catatan dinas, pengaturan audio), dan **EN/ID Toggle `[L]`** (default `EN`).

### E. VFX Pertarungan (Senjata, Pasif & Evolusi)
- **Evolution Awakening VFX**: screen-edge glow flash, 3 shockwave beruntun, hujan partikel bintang, screen shake, banner, dan teks `... AWAKENED!`.
- **Aura & Feedback Pasif**: lingkaran Saint Graph emas saat punya evolusi, halo emas + 4 bintang saat NP 100%, aura Frenzy, cincin/orbit/jejak unik untuk tiap pasif (`Magical Bushido`, `Tutankhamun Rice` dengan teks `+HP`, `Sparrow's Bounty`, `Special Dango`, `Golden Onigiri`, `Altrium`, `Pumpkin Lantern`, `Assassin's Mask` crit burst, `Cheesecake` boss spark).
- **10 Senjata & 10 Evolusi**: tebasan 4 lapis, beam multi-lapis Enuma Elish & Unnamed Victory Sword, poligon laser Ramesseum Tentyris, petir bercabang Kusanagi, jejak komet bintang, ledakan shockwave ganda.

### F. Engine Audio (`NAudio`) & Slider Volume
- **5 Track BGM CC0 OpenGameArt** (`bgm_title.mp3`, `bgm_terminal.mp3`, `bgm_battle.mp3`, `bgm_boss.mp3`, `bgm_victory.mp3`) otomatis berpindah sesuai state/keberadaan Boss dengan crossfade halus.
- **Polyphonic SFX + Pitch Streak**: EXP gem nada pentatonis, UI click/unlock/error, hit/crit, hurt, evolution fanfare, chest open, dan SFX senjata dengan throttle cooldown.
- **Slider BGM & SFX (0–100%)** interaktif di **Pause Menu** dan **Master Profile**, serta Mute `[U]` — semuanya tersimpan ke `highscore.txt`.

---

## 5. Inventaris Aset Lokal (Diabaikan oleh `.gitignore`)

> **Penting:** `.gitignore` saat ini mengecualikan `*.png`, `*.PNG`, `*.mp3`, `*.MP3`, `*.wav`, `*.WAV`, `*.ogg`, `*.OGG`. Jika clone baru dari GitHub, folder aset media tidak ikut terunduh dari repo dan perlu disalin lokal (atau aturan `.gitignore` disesuaikan bila ingin menyertakan aset).

- `FateFinalJourney/Assets/Playable/`: **17 sprite PNG** (`Gudako`, `Gudao`, `Mash`, 7 Crypter Master, 7 Crypter Servant)
- `FateFinalJourney/Assets/UI/Icons/`: **31 ikon PNG** (10 senjata, 10 pasif, 10 evolusi, `Golden Apple`)
- `FateFinalJourney/Assets/UI/`: `app_icon.ico` (ter-track di Git), `title_logo.png`, `title_bg_april_fools.png`, `fgo_terminal_bg.png`, 4 banner stage
- `FateFinalJourney/Assets/Audio/`: `README_AUDIO.txt` (ter-track di Git), plus 5 file MP3 (`bgm_title.mp3`, `bgm_terminal.mp3`, `bgm_battle.mp3`, `bgm_boss.mp3`, `bgm_victory.mp3`)

---

## 6. Aturan Teknis & Hal Penting yang Harus Diperhatikan

1. **VB.NET Strict Mode**:
   - Wajib patuh pada `Option Strict On` dan `Option Explicit On` (konversi eksplisit `CSng`/`CInt`/`MathF`).
   - Hindari `BC30616` variable shadowing (jangan deklarasi nama variabel lokal di nested block jika sudah dipakai di outer scope method yang sama).
2. **Bahasa & UI**:
   - Bahasa default di dalam game adalah **English (`EN`)** dengan lokalisasi **Indonesian (`ID`)** via `L(en, id)`.
   - Berkomunikasi dengan user secara ringkas dalam Bahasa Indonesia.
3. **PowerShell 5.1**:
   - Di terminal Windows PowerShell, gunakan `;` (bukan `&&`) untuk chaining command.
4. **Peringatan Penting Saat Mengedit `Form1.vb` (~10.700 baris)**:
   - `Form1.vb` sangat besar sehingga pemanggilan tool edit berbantu diff-preview pernah memicu pemotongan ekor file di sekitar baris `9329` (`... [truncated for diff preview]`), dan jika file sedang terbuka di tab IDE dalam keadaan dirty bisa menimpa disk.
   - **Rekomendasi kuat**: Prioritaskan **memecah `Form1.vb` menjadi beberapa file `Partial Class Form1`** (seperti `Form1.Combat.vb`, `Form1.Rendering.vb`, `Form1.Menus.vb`) sebelum melakukan refactor UI besar berikutnya!
   - Gunakan script PowerShell/Python UTF-8 (no BOM) dengan backup/verifikasi panjang baris bila perlu menyentuh file besar.

---

## 7. Next Step Roadmap (Siap Dilanjutkan)

Jika ingin melanjutkan di context window baru, pilih salah satu dari 3 fase prioritas berikut:

### Phase A — Refactor Arsitektur Kode (Sangat Disarankan Pertama)
- Pecah `Form1.vb` (~10.701 baris) menjadi `Partial Class Form1`:
  - `Form1.vb` (Fields, Constructor, Input, Timer, State/BGM Sync)
  - `Form1.Combat.vb` (Update loop, Spawning, Enemy AI, Weapons, Projectiles, NP, Pickups, Hazards)
  - `Form1.WorldRender.vb` (Arena, Landmarks, Entities, VFX, Passive Auras, Projectiles, Particles)
  - `Form1.MenusUI.vb` (Title Screen, Chaldea Terminal, Pair Select, Shop, Missions/Codex, Profile, HUD, Pause, Victory/Game Over)
- Manfaat: File rapi < 3.000 baris per file, lebih mudah dipresentasikan untuk UAS, dan menghindari risiko tool truncation.

### Phase B — Polish Gameplay, QoL & Balance
- **Synthesis / Evolution Recipe Guide Modal**: tombol cepat `[TAB]` / `RECIPES` di **Pause Menu** atau **Level-Up** agar pemain mudah melihat daftar 10 resep kombinasi senjata + pasif di tengah run.
- **Playtest & Balance Pass**: tuning DPS 10 senjata/evolusi, HP Boss Endless menit ke-10+, volume default SFX vs BGM, dan uji coba klik/drag slider pada resolusi standar & fullscreen (`F11`).
- **Auto-Pause saat Lose Focus**: pertimbangkan auto-pause jika window game kehilangan fokus saat `GameState.Playing` agar pemain tidak mati mendadak saat Alt-Tab.

### Phase C — Kesiapan Pengumpulan / Presentasi UAS
- **Lengkapi `README.md`** di root repository: deskripsi game, kontrol (`WASD`/Panah, `Space` Dash, `E`/`Q`/Klik Kanan NP, `U` Mute, `L` Bahasa, `F11` Fullscreen), cara menjalankan (`dotnet run`), serta kredit aset terbuka (FGO Riyo/Wiki sprites & CC0 OpenGameArt BGM).
- **Publish Portable Build (Opsional untuk Demo/Dosen)**:
  - `dotnet publish FateFinalJourney\FateFinalJourney.vbproj -c Release -r win-x64 --self-contained false` (atau `--self-contained true` jika target PC belum punya runtime `.NET 10.0`).
  - Pastikan folder `Assets\` ikut tersalin lengkap ke folder publish dan uji jalankan `.exe`-nya langsung.
- **Kebijakan `.gitignore` untuk Repo Akhir**: putuskan apakah aset `.png` / `.mp3` tetap diabaikan di GitHub atau disiapkan dalam paket ZIP terpisah saat pengumpulan UAS.

