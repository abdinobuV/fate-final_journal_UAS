# Fate / Final Journey — Project Handoff & Status Final

> **Ringkasan status akhir proyek** **Fate / Final Journey — *Cosmos in the Lostbelt* Edition** (VB.NET `.NET 10.0-windows`, WinForms GDI+, `NAudio 2.2.1`) siap pengumpulan UAS.

---

## 1. Status Project Saat Ini

- **Repository / Branch**: `main` (`origin`: `https://github.com/abdinobuV/fate-final_journal_UAS.git`)
- **Framework**: VB.NET Windows Forms (`.NET 10.0-windows`), `Option Strict On`, `Option Explicit On`, High-DPI `PerMonitorV2`, GDI+ custom rendering (`OptimizedDoubleBuffer`)
- **Dependencies**: `NAudio` `2.2.1`
- **Build & Distribusi**:
  - `dotnet build FateFinalJourney\FateFinalJourney.vbproj` → **0 Warning(s), 0 Error(s)**
  - `dotnet run --project FateFinalJourney`
  - Portable self-contained release build: `publish\FateFinalJourney_Win64\FateFinalJourney.exe` (dan arsip `publish\FateFinalJourney_Win64.zip`, diabaikan di `.gitignore` untuk upload Google Drive).

---

## 2. Arsitektur File

| File | Baris | Peran |
| :--- | :---: | :--- |
| `README.md` | — | Dokumentasi utama proyek untuk GitHub & penilaian UAS. |
| `FateFinalJourney/FateFinalJourney.vbproj` | ~56 | Konfigurasi `.NET 10.0-windows`, `PerMonitorV2`, ikon aplikasi, `NAudio 2.2.1`, dan nested `Partial Class` `Form1`. |
| `FateFinalJourney/Form1.vb` | ~1.894 | Field, constructor, timer 60 FPS, input keyboard/mouse, auto-pause, state/BGM sync, multiplier kesulitan & cap musuh dinamis. |
| `FateFinalJourney/Form1.Combat.vb` | ~3.932 | Loop tempur, kurva spawn bertahap, AI musuh & Boss Phase 2 Overdrive, Fou Runner, 10 senjata & 10 evolusi, proyektil, NP, pickup, hazard. |
| `FateFinalJourney/Form1.WorldRender.vb` | ~2.212 | `OnPaint`, tema & cuaca 7 Lostbelt, rendering entitas, aura pasif, proyektil, partikel, VFX, dan cache font GDI+. |
| `FateFinalJourney/Form1.MenusUI.vb` | ~4.078 | HUD, off-screen radar berjarak, minimap, Title Screen, Chaldea Terminal, FGO Quest Difficulty Picker (`Lv.10–120`), Pair Select, QP Shop, Missions/Codex, Profile & Run History, Evolution Recipe Guide, Live Stats Pause. |
| `FateFinalJourney/GameModels.vb` | ~1.798 | Entitas, 7 Lostbelt, 12 tier Quest Difficulty (`Lv.10–120`), 8 duo Master+Servant, 10 senjata/pasif/evolusi, misi, dan dialog VN EN/ID. |
| `FateFinalJourney/AssetManager.vb` | ~1.117 | Loader sprite Riyo Playable/Enemies (termasuk pin sprite 7 Raja Lostbelt) & UI banners/icons. |
| `FateFinalJourney/SoundManager.vb` | ~1.101 | Mixer polifonik `NAudio`, 5 BGM crossfade + volume ducking, 8 Signature NP SFX, dan mute per kanal. |
| `FateFinalJourney/ScoreManager.vb` | ~749 | Persistensi atomic `.tmp → .bak` pada `highscore.txt`, migrasi level, unlock Lostbelt/duo, misi, dan Run History. |

---

## 3. Ringkasan Fitur Terimplementasi (Semua Fase Selesai)

1. **Authentic *Cosmos in the Lostbelt* Edition**: 7 Lostbelt resmi (`LB1`–`LB7`) + Endless Mode, 7 Raja Lostbelt (sprite Riyo resmi + Phase 2 Overdrive `< 50% HP`), Ember EXP 3 tingkat, Golden Apple heal, dan dialog komedi VN Riyo (EN/ID).
2. **Kurva Spawn Bertahap & FGO Quest Selector (`Lv.10`–`Lv.120`)**: Awal run tenang lalu meningkat halus sesuai durasi; grid 2×6 FGO Quest Plates kelipatan 10 hingga `Lv.120 Palingenesis` dengan bonus QP hingga `+220%`.
3. **Gameplay, UX & QoL**: 8 duo Master+Servant, 10 senjata/pasif/evolusi, Evolution Recipe Guide `[TAB]`, Auto-Pause saat kehilangan fokus, Cursor vs Auto Aim `[F]`, Fou Runner, Slow-Mo Boss/Evolution, Off-Screen Radar berjarak, dan Live Stats Pause Menu.
4. **Audio, Performa & Save Safety**: 5 BGM crossfade + ducking, 8 Signature NP SFX, per-channel mute, cached GDI+ fonts, atomic `.bak` save + Run History.
5. **Dokumentasi & Distribusi UAS**: `README.md`, paket self-contained `win-x64` di `publish/`, dan laporan akademis lokal di `laporan/Laporan_UAS_FateFinalJourney.docx`.
