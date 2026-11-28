============================================================
FATE / FINAL JOURNEY - PANDUAN AUDIO (BGM & SFX)
============================================================

Game ini menggunakan engine audio polyphonic NAudio dengan 5 track BGM
otomatis per kondisi (Title, Terminal/Menu, Battle, Boss, Victory) serta
kontrol volume BGM & SFX terpisah (tersimpan ke highscore.txt).

1. Musik Latar (BGM Loop di Assets\Audio\):
   - bgm_title.mp3     : Layar Title Screen (FGO April Fools)
     (CC0 OpenGameArt: "Happy Town" / "TownTheme")
   - bgm_terminal.mp3  : Chaldea Terminal, Select Pair, Shop, Missions, Profile
     (CC0 OpenGameArt: "Sleep Talking" fantasy/sci-fi loop)
   - bgm_battle.mp3    : Pertarungan biasa (Level & Endless Mode)
     (CC0 OpenGameArt: "Hope - Orchestral Battle Music BPM 165")
   - bgm_boss.mp3      : Otomatis diputar saat Boss / Final Boss aktif di arena
     (CC0 OpenGameArt: "Boss Battle #2 Symphonic Metal")
   - bgm_victory.mp3   : Layar Victory setelah menang
     (CC0 OpenGameArt: "Victory Road II" fanfare)

   Catatan: Anda dapat menimpa file .mp3 di atas dengan lagu Fate/FGO
   favorit Anda (atau format .wav dengan nama yang sama).

2. Efek Suara Opsional (SFX - Format .wav):
   Jika belum ada file .wav di folder ini, SoundManager otomatis
   menghasilkan efek suara sintetis polifonik di memori.
   File opsional: sfx_ui_click.wav, sfx_ui_unlock.wav, sfx_ui_error.wav,
   sfx_dash.wav, sfx_exp.wav, sfx_hit.wav, sfx_crit.wav, sfx_hurt.wav,
   sfx_slash.wav, sfx_slash_evolved.wav, sfx_shot.wav, sfx_gatling.wav,
   sfx_lightning.wav, sfx_explosion.wav, sfx_beam.wav, sfx_levelup.wav,
   sfx_evolution.wav, sfx_chest.wav, sfx_boss.wav, sfx_np.wav,
   sfx_victory.wav, sfx_gameover.wav.

3. Kontrol:
   - Tekan [U] atau klik ikon speaker di kanan atas untuk Mute / Unmute.
   - Atur slider Volume BGM & SFX (0-100%) di Menu Pause atau Profile.
