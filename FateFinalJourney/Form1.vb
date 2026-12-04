Option Strict On
Option Explicit On

Imports System.Diagnostics
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Drawing.Text
Imports System.Globalization

Public Class Form1
    Private Const DashDuration As Single = 0.18F
    Private Const DashCooldownDuration As Single = 2.0F
    Private Const DashSpeed As Single = 840.0F
    Private Const AfterimageInterval As Single = 0.025F
    Private Const AfterimageLifetime As Single = 0.22F
    Private Const GridCellSize As Integer = 48
    Private Const WorldWidth As Single = 3200.0F
    Private Const WorldHeight As Single = 3200.0F
    Private Const StageTileSize As Integer = 384
    Private Const MaxWeaponSlots As Integer = 5
    Private Const MaxPassiveSlots As Integer = 5
    Private Const MaxItemLevel As Integer = 5
    Private Const MaxActiveRegularEnemies As Integer = 95
    Private Const MinGameLevel As Integer = 10
    Private Const MaxGameLevel As Integer = 120
    Private Const GameLevelStep As Integer = 10
    Private Const MaxParticles As Integer = 280
    Private Const MaxDamageTexts As Integer = 72
    Private Const MaxExpOrbs As Integer = 120
    Private Const WeatherParticleCount As Integer = 42
    Private Const MaxDestructibles As Integer = 10
    Private Const MaxEnemyProjectiles As Integer = 55
    Private Const LevelModeDurationSeconds As Integer = 600

    Private ReadOnly _gameTimer As New System.Windows.Forms.Timer() With {.Interval = 12}
    Private ReadOnly _stopwatch As New Stopwatch()
    Private ReadOnly _rng As New Random()
    Private ReadOnly _pressedKeys As New HashSet(Of Keys)()

    Private ReadOnly _afterimages As New List(Of DashAfterimage)()
    Private ReadOnly _enemies As New List(Of EnemyEntity)()
    Private ReadOnly _projectiles As New List(Of ProjectileEntity)()
    Private ReadOnly _expOrbs As New List(Of ExpOrbEntity)()
    Private ReadOnly _specialPickups As New List(Of SpecialPickupEntity)()
    Private ReadOnly _bossShockwaves As New List(Of BossShockwaveEffect)()
    Private ReadOnly _floatingBanners As New List(Of FloatingBannerEntity)()
    Private ReadOnly _weatherParticles As New List(Of WeatherParticle)()
    Private ReadOnly _escapePortal As New EscapePortalEntity()
    Private ReadOnly _chestRewards As New List(Of ChestRewardItem)()
    Private ReadOnly _enemyProjectiles As New List(Of EnemyProjectileEntity)()
    Private ReadOnly _destructibles As New List(Of DestructibleObjectEntity)()
    Private Const MaxArenaHazards As Integer = 6
    Private ReadOnly _arenaHazards As New List(Of ArenaHazardEntity)()
    Private _arenaHazardSpawnTimer As Single = 9.0F
    Private _playerSlowTimer As Single = 0.0F
    Private _playerPullX As Single = 0.0F
    Private _playerPullY As Single = 0.0F
    Private _activeStatusText As String = String.Empty
    Private _activeStatusColor As Color = Color.Cyan
    Private ReadOnly _damageTexts As New List(Of DamageTextEntity)()
    Private ReadOnly _particles As New List(Of ParticleEntity)()
    Private ReadOnly _upgradeOptions As New List(Of UpgradeOption)()
    Private ReadOnly _orbHitCooldowns As New Dictionary(Of Integer, Single)()
    Private ReadOnly _landmarks As New List(Of WorldLandmark)()
    Private ReadOnly _weaponDamageTotals As New Dictionary(Of String, Long)(StringComparer.OrdinalIgnoreCase)

    Private _gameState As GameState = GameState.MainMenu
    Private _highScore As New HighScoreData()
    Private _isNewRecord As Boolean = False
    Private _lastEarnedQP As Integer = 0
    Private _selectedPairIndex As Integer = 0
    Private _previewPairIndex As Integer = 0
    Private _selectedStageIndex As Integer = 0
    Private _newlyUnlockedPairMessage As String = String.Empty
    Private _playMode As PlayMode = PlayMode.LevelMode
    Private _selectedGameLevel As Integer = MinGameLevel
    Private _menuAnimTime As Single = 0.0F
    Private _upgradeOverlayTitle As String = "LEVEL UP!"
    Private _upgradeOverlaySubtitle As String = "Choose an upgrade (Click a card or press 1, 2, 3)"

    Private _cameraX As Single = 0.0F
    Private _cameraY As Single = 0.0F
    Private _prevCamX As Single = 0.0F
    Private _prevCamY As Single = 0.0F

    Private _lastFrameTime As Double = 0.0
    Private _dashRequested As Boolean = False
    Private _player As PlayerEntity
    Private _partner As PartnerEntity
    Private _nextEnemyId As Integer = 1
    Private _nextDestructibleId As Integer = -1
    Private _destructibleSpawnTimer As Single = 7.0F

    Private _afterimageSpawnTimer As Single = 0.0F
    Private _walkAnimTime As Single = 0.0F
    Private _isMoving As Boolean = False
    Private _shakeTimer As Single = 0.0F
    Private _shakeIntensity As Single = 0.0F

    Private _elapsedTime As Single = 0.0F
    Private _score As Integer = 0
    Private _killCount As Integer = 0
    Private _spawnTimer As Single = 0.5F
    Private _nextBossTime As Single = 60.0F
    Private _bossWarningTriggered As Boolean = False
    Private _bossWarningTimer As Single = 0.0F
    Private _bossWarningText As String = "WARNING: BOSS APPROACHING!"
    Private _bossCount As Integer = 0
    Private _finalBossSpawned As Boolean = False
    Private _nextRingSwarmTime As Single = 40.0F
    Private _lastEndlessThreatLevel As Integer = 1
    Private _selectedChestRewardIndex As Integer = 0
    Private _escapePhaseActive As Boolean = False
    Private _escapeTimer As Single = 60.0F
    Private _battleStartBannerTimer As Single = 0.0F
    Private _arenaDimAlpha As Single = 0.0F
    Private _chestFlashTimer As Single = 0.0F
    Private _evoFlashTimer As Single = 0.0F
    Private _evoFlashColor As Color = Color.Gold
    Private _passiveAuraParticleTimer As Single = 0.0F
    Private _projTrailTimer As Single = 0.0F
    Private _shuffleRemaining As Integer = 5
    Private _skipRemaining As Integer = 5

    Private _musashiTimer As Single = 0.40F
    Private _blackKeyTimer As Single = 0.45F
    Private _tarasqueTimer As Single = 1.60F
    Private _sakeTimer As Single = 0.85F
    Private _stonesTimer As Single = 0.65F
    Private _babylonTimer As Single = 0.55F
    Private _excaliburTimer As Single = 0.35F
    Private _gaeBolgTimer As Single = 0.75F
    Private _fanTimer As Single = 0.60F
    Private _manaOrbAngle As Single = 0.0F
    Private _hpRegenAccum As Single = 0.0F

    Private _mousePos As PointF = PointF.Empty
    Private _showHelpModal As Boolean = False
    Private _startButtonRect As RectangleF = RectangleF.Empty
    Private _shopButtonRect As RectangleF = RectangleF.Empty
    Private _shopBackButtonRect As RectangleF = RectangleF.Empty
    Private _shopRefundButtonRect As RectangleF = RectangleF.Empty
    Private _terminalHelpRect As RectangleF = RectangleF.Empty
    Private _terminalHelpCloseRect As RectangleF = RectangleF.Empty
    Private _terminalLevelCardRect As RectangleF = RectangleF.Empty
    Private _terminalEndlessCardRect As RectangleF = RectangleF.Empty
    Private _terminalServantBtnRect As RectangleF = RectangleF.Empty
    Private _terminalScrollOffset As Single = 0.0F
    Private _terminalScrollTarget As Single = 0.0F
    Private _terminalScrollMax As Single = 0.0F
    Private _terminalListViewportRect As RectangleF = RectangleF.Empty
    Private _terminalScrollbarRect As RectangleF = RectangleF.Empty
    Private _terminalPresentBoxRect As RectangleF = RectangleF.Empty
    Private _terminalMissionBoxRect As RectangleF = RectangleF.Empty
    Private ReadOnly _terminalStageBannerRects(7) As RectangleF
    Private ReadOnly _terminalStageUnlockRects(6) As RectangleF
    Private _terminalQuestPickerOpen As Boolean = False
    Private _terminalQuestBackRect As RectangleF = RectangleF.Empty
    Private _terminalLevelPillRect As RectangleF = RectangleF.Empty
    Private ReadOnly _terminalQuestCardRects(11) As RectangleF
    Private _playerSelectLevelPrevRect As RectangleF = RectangleF.Empty
    Private _playerSelectLevelNextRect As RectangleF = RectangleF.Empty
    Private _newlyUnlockedStageMessage As String = String.Empty
    Private _storyDialogueActive As Boolean = False
    Private _storyDialogueIsOutro As Boolean = False
    Private ReadOnly _storyDialogueLines As New List(Of StoryDialogueLine)()
    Private _storyDialogueIndex As Integer = 0
    Private _storyDialogueBossStem As String = String.Empty
    Private _storyBoxRect As RectangleF = RectangleF.Empty
    Private _storySkipRect As RectangleF = RectangleF.Empty
    Private _playerSelectBackRect As RectangleF = RectangleF.Empty
    Private _playerSelectConfirmRect As RectangleF = RectangleF.Empty
    Private _carouselPrevRect As RectangleF = RectangleF.Empty
    Private _carouselNextRect As RectangleF = RectangleF.Empty
    Private ReadOnly _shopCardRects(5) As RectangleF
    Private ReadOnly _pairCardRects(7) As RectangleF
    Private _pairUnlockBtnRect As RectangleF = RectangleF.Empty
    Private _terminalTitleBtnRect As RectangleF = RectangleF.Empty
    Private _titleExitRect As RectangleF = RectangleF.Empty
    Private _profileSelectPairRect As RectangleF = RectangleF.Empty
    Private _titleTransitionActive As Boolean = False
    Private _titleTransitionTimer As Single = 0.0F
    Private _modeLevelRect As RectangleF = RectangleF.Empty
    Private _modeEndlessRect As RectangleF = RectangleF.Empty
    Private _playerPrevRect As RectangleF = RectangleF.Empty
    Private _playerNextRect As RectangleF = RectangleF.Empty
    Private _partnerPrevRect As RectangleF = RectangleF.Empty
    Private _partnerNextRect As RectangleF = RectangleF.Empty
    Private _randomSpriteRect As RectangleF = RectangleF.Empty
    Private _stagePrevRect As RectangleF = RectangleF.Empty
    Private _stageNextRect As RectangleF = RectangleF.Empty
    Private _muteButtonRect As RectangleF = RectangleF.Empty
    Private _langButtonRect As RectangleF = RectangleF.Empty
    Private _bgmSliderRect As RectangleF = RectangleF.Empty
    Private _sfxSliderRect As RectangleF = RectangleF.Empty
    Private _draggingSlider As Integer = 0
    Private _hudPauseRect As RectangleF = RectangleF.Empty
    Private _hudNpButtonRect As RectangleF = RectangleF.Empty
    Private _pauseResumeRect As RectangleF = RectangleF.Empty
    Private _pauseRestartRect As RectangleF = RectangleF.Empty
    Private _pauseMenuRect As RectangleF = RectangleF.Empty
    Private _restartButtonRect As RectangleF = RectangleF.Empty
    Private _nextLevelButtonRect As RectangleF = RectangleF.Empty
    Private _menuButtonRect As RectangleF = RectangleF.Empty
    Private _shuffleButtonRect As RectangleF = RectangleF.Empty
    Private _skipButtonRect As RectangleF = RectangleF.Empty
    Private _chestCloseButtonRect As RectangleF = RectangleF.Empty
    Private _showRecipeModal As Boolean = False
    Private _recipeButtonRect As RectangleF = RectangleF.Empty
    Private _recipePanelRect As RectangleF = RectangleF.Empty
    Private _recipeCloseRect As RectangleF = RectangleF.Empty
    Private _missionsTabIndex As Integer = 0
    Private _missionsScrollOffset As Single = 0.0F
    Private _missionsScrollTarget As Single = 0.0F
    Private _missionsScrollMax As Single = 0.0F
    Private _codexPageIndex As Integer = 0
    Private _codexFilterIndex As Integer = 0
    Private ReadOnly _runNewOrigins As New List(Of String)()
    Private _missionsBackRect As RectangleF = RectangleF.Empty
    Private _missionsTabMissionsRect As RectangleF = RectangleF.Empty
    Private _missionsTabCodexRect As RectangleF = RectangleF.Empty
    Private _missionsClaimAllRect As RectangleF = RectangleF.Empty
    Private _missionsViewportRect As RectangleF = RectangleF.Empty
    Private _missionsScrollbarRect As RectangleF = RectangleF.Empty
    Private ReadOnly _missionClaimButtons As New List(Of (Rect As RectangleF, Spec As MissionSpec))()
    Private _codexPrevPageRect As RectangleF = RectangleF.Empty
    Private _codexNextPageRect As RectangleF = RectangleF.Empty
    Private _codexFilterAllRect As RectangleF = RectangleF.Empty
    Private _codexFilterUnlockedRect As RectangleF = RectangleF.Empty
    Private _codexFilterLockedRect As RectangleF = RectangleF.Empty
    Private _terminalProfileRect As RectangleF = RectangleF.Empty
    Private _profileBackRect As RectangleF = RectangleF.Empty
    Private _profileFemaleCardRect As RectangleF = RectangleF.Empty
    Private _profileMaleCardRect As RectangleF = RectangleF.Empty
    Private _playerSelectProfileRect As RectangleF = RectangleF.Empty

    Private _isFullscreen As Boolean = False
    Private _savedBorderStyle As FormBorderStyle = FormBorderStyle.Sizable
    Private _savedWindowState As FormWindowState = FormWindowState.Normal
    Private _stageTileCache As Bitmap = Nothing
    Private _cachedStageIndex As Integer = -1
    Private _terminalBgCache As Bitmap = Nothing
    Private _playerSelectBgCache As Bitmap = Nothing
    Private _titleBgCache As Bitmap = Nothing
    Private _cachedMenuSize As Size = Size.Empty

    ' Cached hot-path GDI+ objects (disposed in OnFormClosed)
    Private ReadOnly _dmgNormalFont As New Font("Segoe UI", 9.5F, FontStyle.Bold)
    Private ReadOnly _dmgBigFont As New Font("Segoe UI", 11.5F, FontStyle.Bold)
    Private ReadOnly _worldPinFont As New Font("Segoe UI", 8.0F, FontStyle.Bold)
    Private ReadOnly _worldPillowFont As New Font("Segoe UI", 8.2F, FontStyle.Bold)
    Private ReadOnly _offscreenTagFont As New Font("Segoe UI", 6.8F, FontStyle.Bold)
    Private ReadOnly _fmtCenter As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
    Private ReadOnly _fmtTopCenter As New StringFormat() With {.Alignment = StringAlignment.Center}

    ' Gameplay & UI enhancement state
    Private _slowMoTimer As Single = 0.0F
    Private _slowMoScale As Single = 1.0F
    Private _useCursorAim As Boolean = False
    Private _nextFouRunnerTime As Single = 180.0F
    Private _bgmMuteIconRect As RectangleF = RectangleF.Empty
    Private _sfxMuteIconRect As RectangleF = RectangleF.Empty
    Private _pauseAimModeRect As RectangleF = RectangleF.Empty
    Private _profileRecordTabIndex As Integer = 0
    Private _profileTabStatsRect As RectangleF = RectangleF.Empty
    Private _profileTabHistoryRect As RectangleF = RectangleF.Empty
    Private _terminalToastText As String = String.Empty
    Private _terminalToastTimer As Single = 0.0F

    Public Sub New()
        InitializeComponent()

        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer, True)
        UpdateStyles()

        KeyPreview = True
        StartPosition = FormStartPosition.CenterScreen
        ClientSize = New Size(1120, 700)

        Try
            Dim icoPath As String = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "UI", "app_icon.ico")
            If System.IO.File.Exists(icoPath) Then
                Icon = New Icon(icoPath)
            Else
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)
            End If
        Catch
            ' Ignore non-fatal icon load failure
        End Try

        _highScore = ScoreManager.LoadHighScore()
        AssetManager.Initialize()
        SoundManager.Initialize()
        SoundManager.BgmVolume = CSng(_highScore.BgmVolume) / 100.0F
        SoundManager.SfxVolume = CSng(_highScore.SfxVolume) / 100.0F
        SoundManager.IsMuted = _highScore.AudioMuted
        SoundManager.BgmMuted = _highScore.BgmMuted
        SoundManager.SfxMuted = _highScore.SfxMuted
        _useCursorAim = String.Equals(_highScore.AimMode, "CURSOR", StringComparison.OrdinalIgnoreCase)
        SoundManager.SetBgmTrack(BgmTrack.Title)
        ScoreManager.SyncMilestonePairUnlocks(_highScore)
        _selectedPairIndex = GameKeys.FindPairIndexById(_highScore.SelectedPairId)
        If Not ScoreManager.IsPairUnlocked(_highScore, GameKeys.AllMasterServantPairs(_selectedPairIndex)) Then
            _selectedPairIndex = 0
            _highScore.SelectedPairId = "chaldea"
        End If
        _previewPairIndex = _selectedPairIndex
        AssetManager.SetActivePair(GetCurrentPair(), _highScore.MasterGender)
        RegisterStartingServantOrigins()
        PrepareInitialEntities()
        InitWeatherParticles()
        _gameState = GameState.TitleScreen

        AddHandler _gameTimer.Tick, AddressOf OnGameTick
        _stopwatch.Start()
        _lastFrameTime = _stopwatch.Elapsed.TotalSeconds
        _gameTimer.Start()
    End Sub

    Private Sub StartNewGame()
        Dim stage As StageTheme = GetCurrentStage()
        If _playMode = PlayMode.LevelMode AndAlso Not ScoreManager.IsStageUnlocked(_highScore, stage) Then
            SoundManager.PlayUiError()
            ShowTerminalToast(String.Format(CultureInfo.InvariantCulture,
                L("LOCKED! Clear LB{0} or click Unlock ({1:N0} QP).", "TERKUNCI! Selesaikan LB{0} atau klik Buka ({1:N0} QP)."),
                Math.Max(1, stage.LostbeltNumber - 1), stage.UnlockCostQP), 2.8F)
            Return
        End If
        _terminalToastTimer = 0.0F
        AssetManager.LoadSessionEnemyPool(18, _rng, stage.BossSpriteStem)
        ResetGame()
    End Sub

    Private Sub ShowTerminalToast(message As String, Optional duration As Single = 2.6F)
        _terminalToastText = message
        _terminalToastTimer = duration
    End Sub

    Private Sub StartLostbeltDialogue(isOutro As Boolean)
        Dim stage As StageTheme = GetCurrentStage()
        Dim pair As MasterServantPairSpec = GetCurrentPair()
        Dim mName As String = GameKeys.GetPairMasterDisplayName(pair, _highScore.MasterGender)
        Dim sName As String = pair.ServantName

        _storyDialogueLines.Clear()
        _storyDialogueLines.AddRange(GameKeys.GetLostbeltDialogue(stage.Id, isOutro, mName, sName))
        _storyDialogueBossStem = stage.BossSpriteStem
        _storyDialogueIsOutro = isOutro
        _storyDialogueIndex = 0
        _storyDialogueActive = (_storyDialogueLines.Count > 0)
        _pressedKeys.Clear()
        _dashRequested = False
        If Not isOutro AndAlso _storyDialogueActive Then
            _battleStartBannerTimer = 0.0F
        End If
    End Sub

    Private Sub AdvanceStoryDialogue(skipAll As Boolean)
        If Not _storyDialogueActive Then
            Return
        End If
        SoundManager.PlayUiClick()
        If skipAll OrElse _storyDialogueIndex >= _storyDialogueLines.Count - 1 Then
            _storyDialogueActive = False
            _storyDialogueIndex = 0
            If Not _storyDialogueIsOutro AndAlso _gameState = GameState.Playing Then
                _battleStartBannerTimer = 1.7F
                Dim st As StageTheme = GetCurrentStage()
                ShowFloatingBanner(String.Format(CultureInfo.InvariantCulture, "{0}: {1}  (REC. LV.{2})", st.ChapterCode, st.Name.ToUpperInvariant(), _selectedGameLevel), st.AccentColor, Color.FromArgb(26, 28, 52), 2.3F)
            End If
        Else
            _storyDialogueIndex += 1
        End If
    End Sub

    Private Sub PrepareInitialEntities()
        Dim pair As MasterServantPairSpec = GetCurrentPair()
        Dim maxHpVal As Integer = Math.Max(60, 100 + pair.MaxHpBonus + (_highScore.MetaHpLevel * 15))

        _player = New PlayerEntity() With {
            .X = WorldWidth * 0.5F,
            .Y = WorldHeight * 0.5F,
            .MaxHP = maxHpVal,
            .HP = maxHpVal,
            .NpGauge = 0.0F,
            .GutsRemaining = 1 + _highScore.MetaGutsLevel + pair.ExtraGutsBonus,
            .NpCutInTimer = 0.0F,
            .FrenzyTimer = 0.0F,
            .NpTitle = pair.NpTitle
        }
        _player.Weapons(pair.PrimaryWeaponKey) = 1
        If Not String.IsNullOrEmpty(pair.SecondaryWeaponKey) Then
            _player.Weapons(pair.SecondaryWeaponKey) = 1
        End If

        _partner = New PartnerEntity() With {
            .X = _player.X + 62.0F,
            .Y = _player.Y - 26.0F,
            .OrbitAngle = -0.45F
        }

        BuildWorldLandmarks()
        SnapCameraToPlayer()
    End Sub

    Private Sub BuildWorldLandmarks()
        _landmarks.Clear()
        _landmarks.Add(New WorldLandmark() With {.X = WorldWidth * 0.5F, .Y = WorldHeight * 0.5F, .Radius = 170.0F, .VariantIndex = 0})

        Dim coords As PointF() = {
            New PointF(460.0F, 460.0F),
            New PointF(1600.0F, 480.0F),
            New PointF(2740.0F, 460.0F),
            New PointF(520.0F, 1600.0F),
            New PointF(1040.0F, 1080.0F),
            New PointF(2160.0F, 1080.0F),
            New PointF(2680.0F, 1600.0F),
            New PointF(1040.0F, 2140.0F),
            New PointF(2160.0F, 2140.0F),
            New PointF(460.0F, 2740.0F),
            New PointF(1600.0F, 2720.0F),
            New PointF(2740.0F, 2740.0F)
        }
        For i As Integer = 0 To coords.Length - 1
            _landmarks.Add(New WorldLandmark() With {
                .X = coords(i).X,
                .Y = coords(i).Y,
                .Radius = 76.0F + CSng((i Mod 3) * 18),
                .VariantIndex = (i Mod 2) + 1
            })
        Next
    End Sub

    Private Sub SnapCameraToPlayer()
        If _player Is Nothing Then
            Return
        End If
        Dim viewW As Single = CSng(Math.Max(1, ClientSize.Width))
        Dim viewH As Single = CSng(Math.Max(1, ClientSize.Height))
        Dim maxCamX As Single = Math.Max(0.0F, WorldWidth - viewW)
        Dim maxCamY As Single = Math.Max(0.0F, WorldHeight - viewH)
        _cameraX = Math.Clamp(_player.X - viewW * 0.5F, 0.0F, maxCamX)
        _cameraY = Math.Clamp(_player.Y - viewH * 0.5F, 0.0F, maxCamY)
    End Sub

    Private Sub UpdateCamera(dt As Single)
        SnapCameraToPlayer()
    End Sub

    Private Function GetCurrentStage() As StageTheme
        Dim idx As Integer = Math.Clamp(_selectedStageIndex, 0, GameKeys.AllStages.Length - 1)
        Return GameKeys.AllStages(idx)
    End Function

    Private Sub CycleStage(delta As Integer)
        Dim count As Integer = GameKeys.AllStages.Length
        _selectedStageIndex = ((_selectedStageIndex + delta) Mod count + count) Mod count
    End Sub

    Private Sub ApplyMasterGender(gender As String)
        Dim norm As String = If(String.Equals(gender, "Male", StringComparison.OrdinalIgnoreCase), "Male", "Female")
        _highScore.MasterGender = norm
        AssetManager.SetMasterGender(norm)
        ScoreManager.SaveHighScore(_highScore)
    End Sub

    Private Function GetCurrentPair() As MasterServantPairSpec
        Dim idx As Integer = Math.Clamp(_selectedPairIndex, 0, GameKeys.AllMasterServantPairs.Length - 1)
        Return GameKeys.AllMasterServantPairs(idx)
    End Function

    Private Function GetPreviewPair() As MasterServantPairSpec
        Dim idx As Integer = Math.Clamp(_previewPairIndex, 0, GameKeys.AllMasterServantPairs.Length - 1)
        Return GameKeys.AllMasterServantPairs(idx)
    End Function

    Private Sub SelectPairForPreview(index As Integer)
        Dim count As Integer = GameKeys.AllMasterServantPairs.Length
        _previewPairIndex = ((index Mod count) + count) Mod count
        Dim pair As MasterServantPairSpec = GetPreviewPair()
        AssetManager.SetActivePair(pair, _highScore.MasterGender)
        If ScoreManager.IsPairUnlocked(_highScore, pair) Then
            _selectedPairIndex = _previewPairIndex
            _highScore.SelectedPairId = pair.Id
            ScoreManager.SaveHighScore(_highScore)
        End If
    End Sub

    Private Sub SyncActivePairAfterSelect()
        Dim previewPair As MasterServantPairSpec = GetPreviewPair()
        If ScoreManager.IsPairUnlocked(_highScore, previewPair) Then
            _selectedPairIndex = _previewPairIndex
            _highScore.SelectedPairId = previewPair.Id
        Else
            _previewPairIndex = _selectedPairIndex
        End If
        AssetManager.SetActivePair(GetCurrentPair(), _highScore.MasterGender)
    End Sub

    Private Sub BeginTitleTransition()
        If _titleTransitionActive OrElse _gameState <> GameState.TitleScreen Then
            Return
        End If
        _titleTransitionActive = True
        _titleTransitionTimer = 0.34F
        SoundManager.PlayLevelUp()
    End Sub

    Private Sub RegisterStartingServantOrigins()
        If _highScore Is Nothing Then
            Return
        End If
        Dim pair As MasterServantPairSpec = GetCurrentPair()
        If pair Is Nothing OrElse String.IsNullOrWhiteSpace(pair.ServantName) Then
            Return
        End If
        Dim stemName As String = If(pair.ServantFileCandidates IsNot Nothing AndAlso pair.ServantFileCandidates.Length > 0, pair.ServantFileCandidates(0), pair.ServantName)
        If AssetManager.IsMasterCharacterId(stemName) Then
            Return
        End If
        If ScoreManager.EnsureOriginDiscovered(_highScore, stemName) Then
            ScoreManager.SaveHighScore(_highScore)
        End If
    End Sub

    Private Sub ResetGame()
        _gameState = GameState.Playing
        _isNewRecord = False
        _pressedKeys.Clear()
        _dashRequested = False
        _nextEnemyId = 1
        _runNewOrigins.Clear()
        RegisterStartingServantOrigins()

        PrepareInitialEntities()

        _afterimages.Clear()
        _enemies.Clear()
        _projectiles.Clear()
        _expOrbs.Clear()
        _specialPickups.Clear()
        _bossShockwaves.Clear()
        _floatingBanners.Clear()
        _chestRewards.Clear()
        _enemyProjectiles.Clear()
        _destructibles.Clear()
        _arenaHazards.Clear()
        _arenaHazardSpawnTimer = 8.5F
        _playerSlowTimer = 0.0F
        _playerPullX = 0.0F
        _playerPullY = 0.0F
        _activeStatusText = String.Empty
        _damageTexts.Clear()
        _particles.Clear()
        _upgradeOptions.Clear()
        _orbHitCooldowns.Clear()
        _weaponDamageTotals.Clear()
        _lastEarnedQP = 0
        _newlyUnlockedPairMessage = String.Empty
        _newlyUnlockedStageMessage = String.Empty
        _storyDialogueActive = False
        _storyDialogueLines.Clear()
        _storyDialogueIndex = 0
        AssetManager.SetActivePair(GetCurrentPair(), _highScore.MasterGender)

        _nextDestructibleId = -1
        _destructibleSpawnTimer = 7.0F
        For i As Integer = 1 To 4
            SpawnDestructibleNearPlayer(260.0F, 640.0F)
        Next

        _escapePortal.IsActive = False
        _escapePortal.ChargeProgress = 0.0F
        _escapePhaseActive = False
        _escapeTimer = 60.0F
        _battleStartBannerTimer = 1.7F
        _arenaDimAlpha = 0.0F
        _chestFlashTimer = 0.0F
        _evoFlashTimer = 0.0F
        _evoFlashColor = Color.Gold
        _passiveAuraParticleTimer = 0.0F
        _projTrailTimer = 0.0F
        _selectedChestRewardIndex = 0
        _shuffleRemaining = 5
        _skipRemaining = 5
        _showRecipeModal = False

        _upgradeOverlayTitle = "LEVEL UP!"
        _upgradeOverlaySubtitle = "Choose an upgrade (Click a card or press 1, 2, 3)"
        _prevCamX = _cameraX
        _prevCamY = _cameraY
        InitWeatherParticles()

        _afterimageSpawnTimer = 0.0F
        _walkAnimTime = 0.0F
        _isMoving = False
        _shakeTimer = 0.0F
        _shakeIntensity = 0.0F

        _elapsedTime = 0.0F
        _score = 0
        _killCount = 0
        _spawnTimer = 1.35F
        _nextBossTime = If(_playMode = PlayMode.LevelMode, 120.0F, 60.0F)
        _bossWarningTriggered = False
        _bossWarningTimer = 0.0F
        _bossWarningText = "WARNING: BOSS APPROACHING!"
        _bossCount = 0
        _finalBossSpawned = False
        _nextRingSwarmTime = If(_playMode = PlayMode.EndlessMode, 80.0F, 95.0F)
        _terminalQuestPickerOpen = False
        _lastEndlessThreatLevel = 1
        _slowMoTimer = 0.0F
        _slowMoScale = 1.0F
        _nextFouRunnerTime = If(_playMode = PlayMode.EndlessMode, 150.0F, 180.0F)

        _musashiTimer = 0.40F
        _blackKeyTimer = 0.45F
        _tarasqueTimer = 1.50F
        _sakeTimer = 0.80F
        _stonesTimer = 0.65F
        _babylonTimer = 0.50F
        _excaliburTimer = 0.35F
        _gaeBolgTimer = 0.70F
        _fanTimer = 0.55F
        _manaOrbAngle = 0.0F
        _hpRegenAccum = 0.0F

        If _playMode = PlayMode.EndlessMode Then
            ShowFloatingBanner(L("ENDLESS MODE — SURVIVE!", "MODE TAK TERBATAS — BERTAHAN!"), Color.FromArgb(120, 225, 255), Color.FromArgb(22, 32, 56), 2.2F)
        Else
            StartLostbeltDialogue(False)
            If Not _storyDialogueActive Then
                Dim st As StageTheme = GetCurrentStage()
                ShowFloatingBanner(String.Format(CultureInfo.InvariantCulture, "{0}: {1}  (REC. LV.{2})", st.ChapterCode, st.Name.ToUpperInvariant(), _selectedGameLevel), st.AccentColor, Color.FromArgb(26, 28, 52), 2.2F)
            End If
        End If
    End Sub

    Private Sub TriggerScreenShake(duration As Single, intensity As Single)
        _shakeTimer = Math.Max(_shakeTimer, duration)
        _shakeIntensity = Math.Max(_shakeIntensity, intensity)
    End Sub

    Private Sub TriggerSlowMotion(duration As Single, Optional timeScale As Single = 0.25F)
        _slowMoTimer = Math.Max(_slowMoTimer, duration)
        _slowMoScale = Math.Clamp(timeScale, 0.15F, 1.0F)
    End Sub

    Private Sub ToggleAimMode()
        _useCursorAim = Not _useCursorAim
        If _highScore IsNot Nothing Then
            _highScore.AimMode = If(_useCursorAim, "CURSOR", "AUTO")
            ScoreManager.SaveHighScore(_highScore)
        End If
        SoundManager.PlayUiClick()
        If _gameState = GameState.Playing Then
            ShowFloatingBanner(If(_useCursorAim, L("AIM MODE: CURSOR [F]", "MODE BIDIK: KURSOR [F]"), L("AIM MODE: AUTO [F]", "MODE BIDIK: OTOMATIS [F]")),
                If(_useCursorAim, Color.FromArgb(255, 222, 86), Color.FromArgb(125, 228, 255)), Color.FromArgb(22, 30, 56), 1.6F)
        End If
    End Sub

    Private Sub ToggleChannelMute(channelId As Integer)
        If channelId = 1 Then
            SoundManager.BgmMuted = Not SoundManager.BgmMuted
            _highScore.BgmMuted = SoundManager.BgmMuted
        Else
            SoundManager.SfxMuted = Not SoundManager.SfxMuted
            _highScore.SfxMuted = SoundManager.SfxMuted
        End If
        ScoreManager.SaveHighScore(_highScore)
        SoundManager.PlayUiClick()
    End Sub

    Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
        Dim keyCode As Keys = keyData And Keys.KeyCode
        Select Case keyCode
            Case Keys.Up, Keys.Down, Keys.Left, Keys.Right, Keys.Space, Keys.Enter, Keys.Tab, Keys.Back,
                 Keys.W, Keys.A, Keys.S, Keys.D, Keys.Q, Keys.E, Keys.F, Keys.C, Keys.G, Keys.H, Keys.J, Keys.L, Keys.N, Keys.X,
                 Keys.P, Keys.Escape, Keys.R, Keys.M, Keys.U, Keys.F11,
                 Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5, Keys.D6,
                 Keys.NumPad1, Keys.NumPad2, Keys.NumPad3, Keys.NumPad4, Keys.NumPad5, Keys.NumPad6
                Return True
            Case Else
                Return MyBase.IsInputKey(keyData)
        End Select
    End Function

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If e.KeyCode = Keys.F11 Then
            ToggleFullscreen()
            MyBase.OnKeyDown(e)
            Return
        End If
        If e.KeyCode = Keys.U Then
            ToggleAudioMute()
            MyBase.OnKeyDown(e)
            Return
        End If
        If e.KeyCode = Keys.L AndAlso _gameState <> GameState.Playing Then
            ToggleLanguage()
            MyBase.OnKeyDown(e)
            Return
        End If
        If _showRecipeModal AndAlso (_gameState = GameState.Paused OrElse _gameState = GameState.LevelUp) Then
            If e.KeyCode = Keys.Tab OrElse e.KeyCode = Keys.Escape OrElse e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space Then
                _showRecipeModal = False
                SoundManager.PlayUiClick()
            End If
            MyBase.OnKeyDown(e)
            Return
        End If
        If _storyDialogueActive AndAlso (_gameState = GameState.Playing OrElse _gameState = GameState.Victory) Then
            If e.KeyCode = Keys.Escape Then
                AdvanceStoryDialogue(True)
            ElseIf e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Right OrElse e.KeyCode = Keys.D Then
                AdvanceStoryDialogue(False)
            End If
            MyBase.OnKeyDown(e)
            Return
        End If

        Select Case _gameState
            Case GameState.TitleScreen
                If e.KeyCode = Keys.Escape Then
                    Close()
                ElseIf e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space OrElse
                       (e.KeyCode >= Keys.A AndAlso e.KeyCode <= Keys.Z) OrElse
                       (e.KeyCode >= Keys.D0 AndAlso e.KeyCode <= Keys.D9) Then
                    BeginTitleTransition()
                End If

            Case GameState.MainMenu
                If _showHelpModal Then
                    If e.KeyCode = Keys.Escape OrElse e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.H Then
                        _showHelpModal = False
                    End If
                    MyBase.OnKeyDown(e)
                    Return
                End If
                If _terminalQuestPickerOpen AndAlso _playMode = PlayMode.LevelMode Then
                    If e.KeyCode = Keys.Escape OrElse e.KeyCode = Keys.Back Then
                        _terminalQuestPickerOpen = False
                        SoundManager.PlayUiClick()
                    ElseIf e.KeyCode = Keys.Left OrElse e.KeyCode = Keys.A Then
                        ChangeGameLevel(-1)
                        SoundManager.PlayUiClick()
                    ElseIf e.KeyCode = Keys.Right OrElse e.KeyCode = Keys.D Then
                        ChangeGameLevel(1)
                        SoundManager.PlayUiClick()
                    ElseIf e.KeyCode = Keys.Up OrElse e.KeyCode = Keys.W Then
                        ChangeGameLevel(-2)
                        SoundManager.PlayUiClick()
                    ElseIf e.KeyCode = Keys.Down OrElse e.KeyCode = Keys.S Then
                        ChangeGameLevel(2)
                        SoundManager.PlayUiClick()
                    ElseIf e.KeyCode >= Keys.D1 AndAlso e.KeyCode <= Keys.D9 Then
                        _selectedGameLevel = (CInt(e.KeyCode - Keys.D1) + 1) * GameLevelStep
                        SoundManager.PlayUiClick()
                    ElseIf e.KeyCode >= Keys.NumPad1 AndAlso e.KeyCode <= Keys.NumPad9 Then
                        _selectedGameLevel = (CInt(e.KeyCode - Keys.NumPad1) + 1) * GameLevelStep
                        SoundManager.PlayUiClick()
                    ElseIf e.KeyCode = Keys.D0 OrElse e.KeyCode = Keys.NumPad0 Then
                        _selectedGameLevel = 100
                        SoundManager.PlayUiClick()
                    ElseIf e.KeyCode = Keys.OemMinus OrElse e.KeyCode = Keys.Subtract Then
                        _selectedGameLevel = 110
                        SoundManager.PlayUiClick()
                    ElseIf e.KeyCode = Keys.Oemplus OrElse e.KeyCode = Keys.Add Then
                        _selectedGameLevel = 120
                        SoundManager.PlayUiClick()
                    ElseIf e.KeyCode = Keys.C Then
                        _terminalQuestPickerOpen = False
                        _previewPairIndex = _selectedPairIndex
                        AssetManager.SetActivePair(GetCurrentPair(), _highScore.MasterGender)
                        _gameState = GameState.PlayerSelect
                    ElseIf e.KeyCode = Keys.Tab Then
                        _terminalQuestPickerOpen = False
                        _playMode = PlayMode.EndlessMode
                    ElseIf e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space Then
                        _terminalQuestPickerOpen = False
                        StartNewGame()
                    End If
                    MyBase.OnKeyDown(e)
                    Return
                End If
                If e.KeyCode = Keys.Escape OrElse e.KeyCode = Keys.Back Then
                    _titleTransitionActive = False
                    _gameState = GameState.TitleScreen
                ElseIf e.KeyCode >= Keys.D1 AndAlso e.KeyCode <= Keys.D8 Then
                    SelectPairForPreview(CInt(e.KeyCode - Keys.D1))
                ElseIf e.KeyCode >= Keys.NumPad1 AndAlso e.KeyCode <= Keys.NumPad8 Then
                    SelectPairForPreview(CInt(e.KeyCode - Keys.NumPad1))
                ElseIf e.KeyCode = Keys.Q OrElse e.KeyCode = Keys.Left Then
                    CycleStage(-1)
                ElseIf e.KeyCode = Keys.E OrElse e.KeyCode = Keys.Right Then
                    CycleStage(1)
                ElseIf e.KeyCode = Keys.Tab Then
                    _playMode = If(_playMode = PlayMode.LevelMode, PlayMode.EndlessMode, PlayMode.LevelMode)
                ElseIf e.KeyCode = Keys.Up AndAlso _playMode = PlayMode.LevelMode Then
                    ChangeGameLevel(1)
                ElseIf e.KeyCode = Keys.Down AndAlso _playMode = PlayMode.LevelMode Then
                    ChangeGameLevel(-1)
                ElseIf e.KeyCode = Keys.C OrElse e.KeyCode = Keys.S Then
                    _previewPairIndex = _selectedPairIndex
                    AssetManager.SetActivePair(GetCurrentPair(), _highScore.MasterGender)
                    _gameState = GameState.PlayerSelect
                ElseIf e.KeyCode = Keys.P Then
                    _gameState = GameState.Profile
                ElseIf e.KeyCode = Keys.H Then
                    _gameState = GameState.Shop
                ElseIf e.KeyCode = Keys.J Then
                    _missionsTabIndex = 0
                    _missionsScrollOffset = 0.0F
                    _missionsScrollTarget = 0.0F
                    _gameState = GameState.Missions
                ElseIf e.KeyCode = Keys.G Then
                    _missionsTabIndex = 1
                    _codexPageIndex = 0
                    _gameState = GameState.Missions
                ElseIf e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space Then
                    StartNewGame()
                End If

            Case GameState.PlayerSelect
                If e.KeyCode = Keys.Escape OrElse e.KeyCode = Keys.Back Then
                    SyncActivePairAfterSelect()
                    _gameState = GameState.MainMenu
                ElseIf e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space Then
                    Dim pPair As MasterServantPairSpec = GetPreviewPair()
                    If ScoreManager.IsPairUnlocked(_highScore, pPair) Then
                        _selectedPairIndex = _previewPairIndex
                        _highScore.SelectedPairId = pPair.Id
                        ScoreManager.SaveHighScore(_highScore)
                        StartNewGame()
                    ElseIf ScoreManager.TryBuyPairUnlock(_highScore, pPair) Then
                        _selectedPairIndex = _previewPairIndex
                        _highScore.SelectedPairId = pPair.Id
                        ScoreManager.SaveHighScore(_highScore)
                        SoundManager.PlayUiUnlock()
                    Else
                        SoundManager.PlayUiError()
                    End If
                ElseIf e.KeyCode = Keys.Left OrElse e.KeyCode = Keys.A Then
                    SelectPairForPreview(_previewPairIndex - 1)
                    SoundManager.PlayUiClick()
                ElseIf e.KeyCode = Keys.Right OrElse e.KeyCode = Keys.D Then
                    SelectPairForPreview(_previewPairIndex + 1)
                    SoundManager.PlayUiClick()
                ElseIf e.KeyCode >= Keys.D1 AndAlso e.KeyCode <= Keys.D8 Then
                    SelectPairForPreview(CInt(e.KeyCode - Keys.D1))
                    SoundManager.PlayUiClick()
                ElseIf e.KeyCode >= Keys.NumPad1 AndAlso e.KeyCode <= Keys.NumPad8 Then
                    SelectPairForPreview(CInt(e.KeyCode - Keys.NumPad1))
                    SoundManager.PlayUiClick()
                ElseIf e.KeyCode = Keys.B OrElse e.KeyCode = Keys.Return Then
                    Dim pPair As MasterServantPairSpec = GetPreviewPair()
                    If ScoreManager.TryBuyPairUnlock(_highScore, pPair) Then
                        _selectedPairIndex = _previewPairIndex
                        _highScore.SelectedPairId = pPair.Id
                        ScoreManager.SaveHighScore(_highScore)
                        SoundManager.PlayUiUnlock()
                    Else
                        SoundManager.PlayUiError()
                    End If
                ElseIf e.KeyCode = Keys.P Then
                    _gameState = GameState.Profile
                    SoundManager.PlayUiClick()
                ElseIf e.KeyCode = Keys.Q OrElse e.KeyCode = Keys.E Then
                    If GetPreviewPair().UsesGenderToggle Then
                        ApplyMasterGender(If(String.Equals(_highScore.MasterGender, "Male", StringComparison.OrdinalIgnoreCase), "Female", "Male"))
                        SoundManager.PlayUiClick()
                    End If
                ElseIf e.KeyCode = Keys.H Then
                    _gameState = GameState.Shop
                    SoundManager.PlayUiClick()
                End If

            Case GameState.Shop
                If e.KeyCode = Keys.Escape OrElse e.KeyCode = Keys.H OrElse e.KeyCode = Keys.M Then
                    _gameState = GameState.MainMenu
                    SoundManager.PlayUiClick()
                ElseIf e.KeyCode = Keys.R Then
                    If ScoreManager.RefundAllMetaUpgrades(_highScore) > 0 Then
                        SoundManager.PlayUiUnlock()
                    End If
                Else
                    Dim shopIdx As Integer = -1
                    If e.KeyCode = Keys.D1 OrElse e.KeyCode = Keys.NumPad1 Then
                        shopIdx = 0
                    ElseIf e.KeyCode = Keys.D2 OrElse e.KeyCode = Keys.NumPad2 Then
                        shopIdx = 1
                    ElseIf e.KeyCode = Keys.D3 OrElse e.KeyCode = Keys.NumPad3 Then
                        shopIdx = 2
                    ElseIf e.KeyCode = Keys.D4 OrElse e.KeyCode = Keys.NumPad4 Then
                        shopIdx = 3
                    ElseIf e.KeyCode = Keys.D5 OrElse e.KeyCode = Keys.NumPad5 Then
                        shopIdx = 4
                    ElseIf e.KeyCode = Keys.D6 OrElse e.KeyCode = Keys.NumPad6 Then
                        shopIdx = 5
                    End If
                    If shopIdx >= 0 AndAlso shopIdx < GameKeys.AllMetaUpgrades.Length Then
                        If ScoreManager.TryBuyMetaUpgrade(_highScore, GameKeys.AllMetaUpgrades(shopIdx)) Then
                            SoundManager.PlayUiUnlock()
                        Else
                            SoundManager.PlayUiError()
                        End If
                    End If
                End If

            Case GameState.Missions
                If e.KeyCode = Keys.Escape OrElse e.KeyCode = Keys.M OrElse e.KeyCode = Keys.Back Then
                    _gameState = GameState.MainMenu
                    SoundManager.PlayUiClick()
                ElseIf e.KeyCode = Keys.Tab Then
                    _missionsTabIndex = If(_missionsTabIndex = 0, 1, 0)
                    SoundManager.PlayUiClick()
                ElseIf e.KeyCode = Keys.D1 OrElse e.KeyCode = Keys.NumPad1 Then
                    _missionsTabIndex = 0
                    SoundManager.PlayUiClick()
                ElseIf e.KeyCode = Keys.D2 OrElse e.KeyCode = Keys.NumPad2 Then
                    _missionsTabIndex = 1
                    SoundManager.PlayUiClick()
                ElseIf _missionsTabIndex = 0 Then
                    If e.KeyCode = Keys.C Then
                        If ScoreManager.ClaimAllMissions(_highScore) > 0 Then
                            SoundManager.PlayUiUnlock()
                        End If
                    ElseIf e.KeyCode = Keys.Up Then
                        _missionsScrollTarget = Math.Clamp(_missionsScrollTarget - 80.0F, 0.0F, _missionsScrollMax)
                    ElseIf e.KeyCode = Keys.Down Then
                        _missionsScrollTarget = Math.Clamp(_missionsScrollTarget + 80.0F, 0.0F, _missionsScrollMax)
                    End If
                Else
                    If e.KeyCode = Keys.Left OrElse e.KeyCode = Keys.A Then
                        _codexPageIndex = Math.Max(0, _codexPageIndex - 1)
                        SoundManager.PlayUiClick()
                    ElseIf e.KeyCode = Keys.Right OrElse e.KeyCode = Keys.D Then
                        Dim maxPages As Integer = Math.Max(1, (GetFilteredCodexIds().Count + 14) \ 15)
                        _codexPageIndex = Math.Min(maxPages - 1, _codexPageIndex + 1)
                        SoundManager.PlayUiClick()
                    End If
                End If

            Case GameState.Profile
                If e.KeyCode = Keys.Escape OrElse e.KeyCode = Keys.M OrElse e.KeyCode = Keys.Back OrElse e.KeyCode = Keys.P Then
                    _gameState = GameState.MainMenu
                    SoundManager.PlayUiClick()
                ElseIf e.KeyCode = Keys.D1 OrElse e.KeyCode = Keys.NumPad1 OrElse e.KeyCode = Keys.Left OrElse e.KeyCode = Keys.A Then
                    ApplyMasterGender("Female")
                    SoundManager.PlayUiClick()
                ElseIf e.KeyCode = Keys.D2 OrElse e.KeyCode = Keys.NumPad2 OrElse e.KeyCode = Keys.Right OrElse e.KeyCode = Keys.D Then
                    ApplyMasterGender("Male")
                    SoundManager.PlayUiClick()
                End If

            Case GameState.Playing
                If e.KeyCode = Keys.P OrElse e.KeyCode = Keys.Escape Then
                    _gameState = GameState.Paused
                    _pressedKeys.Clear()
                    _dashRequested = False
                ElseIf e.KeyCode = Keys.F Then
                    ToggleAimMode()
                ElseIf e.KeyCode = Keys.E OrElse e.KeyCode = Keys.Q Then
                    TryActivateNoblePhantasm()
                Else
                    If e.KeyCode = Keys.Space AndAlso Not _pressedKeys.Contains(Keys.Space) Then
                        _dashRequested = True
                    End If
                    _pressedKeys.Add(e.KeyCode)
                End If

            Case GameState.Paused
                If e.KeyCode = Keys.Tab Then
                    _showRecipeModal = True
                    SoundManager.PlayUiClick()
                ElseIf e.KeyCode = Keys.F Then
                    ToggleAimMode()
                ElseIf e.KeyCode = Keys.P OrElse e.KeyCode = Keys.Escape Then
                    _showRecipeModal = False
                    _gameState = GameState.Playing
                ElseIf e.KeyCode = Keys.R Then
                    _showRecipeModal = False
                    StartNewGame()
                ElseIf e.KeyCode = Keys.M Then
                    _showRecipeModal = False
                    ScoreManager.SaveHighScore(_highScore)
                    _gameState = GameState.MainMenu
                End If

            Case GameState.LevelUp
                If e.KeyCode = Keys.Tab Then
                    _showRecipeModal = True
                    SoundManager.PlayUiClick()
                ElseIf e.KeyCode = Keys.S AndAlso _shuffleRemaining > 0 Then
                    _shuffleRemaining -= 1
                    BuildUpgradeOptions()
                    SoundManager.PlayUiClick()
                ElseIf e.KeyCode = Keys.X AndAlso _skipRemaining > 0 Then
                    SkipLevelUpChoice()
                Else
                    Dim pickIndex As Integer = -1
                    If e.KeyCode = Keys.D1 OrElse e.KeyCode = Keys.NumPad1 Then
                        pickIndex = 0
                    ElseIf e.KeyCode = Keys.D2 OrElse e.KeyCode = Keys.NumPad2 Then
                        pickIndex = 1
                    ElseIf e.KeyCode = Keys.D3 OrElse e.KeyCode = Keys.NumPad3 Then
                        pickIndex = 2
                    End If

                    If pickIndex >= 0 AndAlso pickIndex < _upgradeOptions.Count Then
                        ApplyUpgradeOption(_upgradeOptions(pickIndex))
                    End If
                End If

            Case GameState.ChestReward
                If e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.Escape Then
                    CloseChestRewardModal()
                End If

            Case GameState.GameOver, GameState.Victory
                If e.KeyCode = Keys.N AndAlso _gameState = GameState.Victory AndAlso _playMode = PlayMode.LevelMode Then
                    If _selectedStageIndex < GameKeys.AllStages.Length - 1 AndAlso ScoreManager.IsStageUnlocked(_highScore, GameKeys.AllStages(_selectedStageIndex + 1)) Then
                        _selectedStageIndex += 1
                    Else
                        _selectedGameLevel = NormalizeGameLevel(_selectedGameLevel + GameLevelStep)
                    End If
                    StartNewGame()
                ElseIf e.KeyCode = Keys.R Then
                    StartNewGame()
                ElseIf e.KeyCode = Keys.M Then
                    _gameState = GameState.MainMenu
                End If
        End Select

        MyBase.OnKeyDown(e)
    End Sub

    Protected Overrides Sub OnKeyUp(e As KeyEventArgs)
        _pressedKeys.Remove(e.KeyCode)
        MyBase.OnKeyUp(e)
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        _mousePos = New PointF(CSng(e.X), CSng(e.Y))
        If _draggingSlider <> 0 AndAlso (e.Button And MouseButtons.Left) = MouseButtons.Left Then
            ApplySliderAtX(_draggingSlider, CSng(e.X))
        ElseIf _draggingSlider <> 0 AndAlso (e.Button And MouseButtons.Left) = MouseButtons.None Then
            _draggingSlider = 0
            ScoreManager.SaveHighScore(_highScore)
        End If
        MyBase.OnMouseMove(e)
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        If _draggingSlider <> 0 Then
            If _draggingSlider = 2 Then
                SoundManager.PlayUiClick()
            End If
            _draggingSlider = 0
            ScoreManager.SaveHighScore(_highScore)
        End If
        MyBase.OnMouseUp(e)
    End Sub

    Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
        If _gameState = GameState.MainMenu AndAlso Not _showHelpModal AndAlso Not _terminalQuestPickerOpen AndAlso _terminalScrollMax > 0.0F Then
            _terminalScrollTarget = Math.Clamp(_terminalScrollTarget - CSng(e.Delta) * 0.45F, 0.0F, _terminalScrollMax)
        ElseIf _gameState = GameState.Missions Then
            If _missionsTabIndex = 0 AndAlso _missionsScrollMax > 0.0F Then
                _missionsScrollTarget = Math.Clamp(_missionsScrollTarget - CSng(e.Delta) * 0.45F, 0.0F, _missionsScrollMax)
            ElseIf _missionsTabIndex = 1 Then
                Dim maxPages As Integer = Math.Max(1, (GetFilteredCodexIds().Count + 14) \ 15)
                If e.Delta < 0 Then
                    _codexPageIndex = Math.Min(maxPages - 1, _codexPageIndex + 1)
                ElseIf e.Delta > 0 Then
                    _codexPageIndex = Math.Max(0, _codexPageIndex - 1)
                End If
            End If
        End If
        MyBase.OnMouseWheel(e)
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            Dim clickPt As New PointF(CSng(e.X), CSng(e.Y))
            _mousePos = clickPt

            If _muteButtonRect.Contains(clickPt) Then
                ToggleAudioMute()
                MyBase.OnMouseDown(e)
                Return
            End If
            If _langButtonRect.Contains(clickPt) Then
                ToggleLanguage()
                SoundManager.PlayUiClick()
                MyBase.OnMouseDown(e)
                Return
            End If
            If _showRecipeModal AndAlso (_gameState = GameState.Paused OrElse _gameState = GameState.LevelUp) Then
                If _recipeCloseRect.Contains(clickPt) OrElse Not _recipePanelRect.Contains(clickPt) Then
                    _showRecipeModal = False
                    SoundManager.PlayUiClick()
                End If
                MyBase.OnMouseDown(e)
                Return
            End If
            If _storyDialogueActive AndAlso (_gameState = GameState.Playing OrElse _gameState = GameState.Victory) Then
                AdvanceStoryDialogue(_storySkipRect.Contains(clickPt))
                MyBase.OnMouseDown(e)
                Return
            End If
            If _gameState = GameState.Paused OrElse _gameState = GameState.Profile Then
                If Not _bgmMuteIconRect.IsEmpty AndAlso _bgmMuteIconRect.Contains(clickPt) Then
                    ToggleChannelMute(1)
                    MyBase.OnMouseDown(e)
                    Return
                End If
                If Not _sfxMuteIconRect.IsEmpty AndAlso _sfxMuteIconRect.Contains(clickPt) Then
                    ToggleChannelMute(2)
                    MyBase.OnMouseDown(e)
                    Return
                End If
                If Not _bgmSliderRect.IsEmpty Then
                    Dim bgmHit As RectangleF = _bgmSliderRect
                    bgmHit.Inflate(6.0F, 9.0F)
                    If bgmHit.Contains(clickPt) Then
                        _draggingSlider = 1
                        ApplySliderAtX(1, clickPt.X)
                        MyBase.OnMouseDown(e)
                        Return
                    End If
                End If
                If Not _sfxSliderRect.IsEmpty Then
                    Dim sfxHit As RectangleF = _sfxSliderRect
                    sfxHit.Inflate(6.0F, 9.0F)
                    If sfxHit.Contains(clickPt) Then
                        _draggingSlider = 2
                        ApplySliderAtX(2, clickPt.X)
                        MyBase.OnMouseDown(e)
                        Return
                    End If
                End If
            End If

            Select Case _gameState
                Case GameState.TitleScreen
                    If _titleExitRect.Contains(clickPt) Then
                        Close()
                    Else
                        BeginTitleTransition()
                    End If

                Case GameState.MainMenu
                    If _showHelpModal Then
                        _showHelpModal = False
                        MyBase.OnMouseDown(e)
                        Return
                    End If
                    If _terminalHelpRect.Contains(clickPt) Then
                        _showHelpModal = True
                    ElseIf _terminalTitleBtnRect.Contains(clickPt) Then
                        _terminalQuestPickerOpen = False
                        _titleTransitionActive = False
                        _gameState = GameState.TitleScreen
                    ElseIf _terminalPresentBoxRect.Contains(clickPt) Then
                        _terminalQuestPickerOpen = False
                        _gameState = GameState.Shop
                    ElseIf _terminalMissionBoxRect.Contains(clickPt) Then
                        _terminalQuestPickerOpen = False
                        _missionsTabIndex = 0
                        _missionsScrollOffset = 0.0F
                        _missionsScrollTarget = 0.0F
                        _gameState = GameState.Missions
                    ElseIf _terminalProfileRect.Contains(clickPt) Then
                        _terminalQuestPickerOpen = False
                        _gameState = GameState.Profile
                    ElseIf _terminalServantBtnRect.Contains(clickPt) Then
                        _terminalQuestPickerOpen = False
                        _previewPairIndex = _selectedPairIndex
                        AssetManager.SetActivePair(GetCurrentPair(), _highScore.MasterGender)
                        _gameState = GameState.PlayerSelect
                    ElseIf _startButtonRect.Contains(clickPt) Then
                        _terminalQuestPickerOpen = False
                        StartNewGame()
                    ElseIf _terminalQuestPickerOpen AndAlso _playMode = PlayMode.LevelMode Then
                        If _terminalQuestBackRect.Contains(clickPt) Then
                            _terminalQuestPickerOpen = False
                            SoundManager.PlayUiClick()
                        Else
                            For qi As Integer = 0 To _terminalQuestCardRects.Length - 1
                                If Not _terminalQuestCardRects(qi).IsEmpty AndAlso _terminalQuestCardRects(qi).Contains(clickPt) Then
                                    Dim targetLv As Integer = GameKeys.QuestDifficultyTiers(qi).Level
                                    If _selectedGameLevel = targetLv Then
                                        _terminalQuestPickerOpen = False
                                        _previewPairIndex = _selectedPairIndex
                                        AssetManager.SetActivePair(GetCurrentPair(), _highScore.MasterGender)
                                        _gameState = GameState.PlayerSelect
                                        SoundManager.PlayUiClick()
                                    Else
                                        _playMode = PlayMode.LevelMode
                                        _selectedGameLevel = targetLv
                                        SoundManager.PlayUiClick()
                                    End If
                                    Exit For
                                End If
                            Next
                        End If
                    ElseIf Not _terminalLevelPillRect.IsEmpty AndAlso _terminalLevelPillRect.Contains(clickPt) Then
                        _playMode = PlayMode.LevelMode
                        _terminalQuestPickerOpen = True
                        SoundManager.PlayUiClick()
                    ElseIf _terminalScrollbarRect.Contains(clickPt) AndAlso _terminalScrollMax > 0.0F Then
                        Dim ratio As Single = Math.Clamp((clickPt.Y - _terminalScrollbarRect.Y) / Math.Max(1.0F, _terminalScrollbarRect.Height), 0.0F, 1.0F)
                        _terminalScrollTarget = ratio * _terminalScrollMax
                    ElseIf _terminalListViewportRect.Contains(clickPt) Then
                        If _shopButtonRect.Contains(clickPt) Then
                            _gameState = GameState.Shop
                        Else
                            Dim handledUnlock As Boolean = False
                            For ui As Integer = 0 To _terminalStageUnlockRects.Length - 1
                                If Not _terminalStageUnlockRects(ui).IsEmpty AndAlso _terminalStageUnlockRects(ui).Contains(clickPt) Then
                                    Dim targetStage As StageTheme = GameKeys.AllStages(ui)
                                    If ScoreManager.TryBuyStageUnlock(_highScore, targetStage) Then
                                        _playMode = PlayMode.LevelMode
                                        _selectedStageIndex = ui
                                        SoundManager.PlayUiUnlock()
                                    Else
                                        SoundManager.PlayUiError()
                                    End If
                                    handledUnlock = True
                                    Exit For
                                End If
                            Next
                            If Not handledUnlock Then
                                For i As Integer = 0 To _terminalStageBannerRects.Length - 1
                                    If _terminalStageBannerRects(i).Contains(clickPt) Then
                                        If i < GameKeys.AllStages.Length Then
                                            Dim clickedStage As StageTheme = GameKeys.AllStages(i)
                                            Dim isStageOpen As Boolean = ScoreManager.IsStageUnlocked(_highScore, clickedStage)
                                            If isStageOpen Then
                                                If _playMode = PlayMode.LevelMode AndAlso _selectedStageIndex = i Then
                                                    _terminalQuestPickerOpen = True
                                                    SoundManager.PlayUiClick()
                                                Else
                                                    _playMode = PlayMode.LevelMode
                                                    _selectedStageIndex = i
                                                    SoundManager.PlayUiClick()
                                                End If
                                            Else
                                                If _playMode = PlayMode.LevelMode AndAlso _selectedStageIndex = i Then
                                                    If ScoreManager.TryBuyStageUnlock(_highScore, clickedStage) Then
                                                        SoundManager.PlayUiUnlock()
                                                    Else
                                                        SoundManager.PlayUiError()
                                                    End If
                                                Else
                                                    _playMode = PlayMode.LevelMode
                                                    _selectedStageIndex = i
                                                    SoundManager.PlayUiClick()
                                                End If
                                            End If
                                        Else
                                            If _playMode = PlayMode.EndlessMode Then
                                                _previewPairIndex = _selectedPairIndex
                                                _gameState = GameState.PlayerSelect
                                            Else
                                                _playMode = PlayMode.EndlessMode
                                                SoundManager.PlayUiClick()
                                            End If
                                        End If
                                        Exit For
                                    End If
                                Next
                            End If
                        End If
                    End If

                Case GameState.PlayerSelect
                    Dim previewPair As MasterServantPairSpec = GetPreviewPair()
                    If _playerSelectBackRect.Contains(clickPt) Then
                        SyncActivePairAfterSelect()
                        _gameState = GameState.MainMenu
                    ElseIf Not _playerSelectLevelPrevRect.IsEmpty AndAlso _playerSelectLevelPrevRect.Contains(clickPt) Then
                        _playMode = PlayMode.LevelMode
                        ChangeGameLevel(-1)
                        SoundManager.PlayUiClick()
                    ElseIf Not _playerSelectLevelNextRect.IsEmpty AndAlso _playerSelectLevelNextRect.Contains(clickPt) Then
                        _playMode = PlayMode.LevelMode
                        ChangeGameLevel(1)
                        SoundManager.PlayUiClick()
                    ElseIf _playerSelectProfileRect.Contains(clickPt) AndAlso Not _playerSelectProfileRect.IsEmpty Then
                        _gameState = GameState.Profile
                    ElseIf _pairUnlockBtnRect.Contains(clickPt) AndAlso Not _pairUnlockBtnRect.IsEmpty Then
                        If ScoreManager.TryBuyPairUnlock(_highScore, previewPair) Then
                            _selectedPairIndex = _previewPairIndex
                            _highScore.SelectedPairId = previewPair.Id
                            ScoreManager.SaveHighScore(_highScore)
                            SoundManager.PlayUiUnlock()
                        Else
                            SoundManager.PlayUiError()
                        End If
                    ElseIf _playerSelectConfirmRect.Contains(clickPt) Then
                        If ScoreManager.IsPairUnlocked(_highScore, previewPair) Then
                            _selectedPairIndex = _previewPairIndex
                            _highScore.SelectedPairId = previewPair.Id
                            ScoreManager.SaveHighScore(_highScore)
                            StartNewGame()
                        ElseIf ScoreManager.TryBuyPairUnlock(_highScore, previewPair) Then
                            _selectedPairIndex = _previewPairIndex
                            _highScore.SelectedPairId = previewPair.Id
                            ScoreManager.SaveHighScore(_highScore)
                            SoundManager.PlayUiUnlock()
                        Else
                            SoundManager.PlayUiError()
                        End If
                    ElseIf _carouselPrevRect.Contains(clickPt) Then
                        SelectPairForPreview(_previewPairIndex - 1)
                        SoundManager.PlayUiClick()
                    ElseIf _carouselNextRect.Contains(clickPt) Then
                        SelectPairForPreview(_previewPairIndex + 1)
                        SoundManager.PlayUiClick()
                    Else
                        For i As Integer = 0 To _pairCardRects.Length - 1
                            If _pairCardRects(i).Contains(clickPt) Then
                                SelectPairForPreview(i)
                                SoundManager.PlayUiClick()
                                Exit For
                            End If
                        Next
                    End If

                Case GameState.Shop
                    If _shopBackButtonRect.Contains(clickPt) Then
                        _gameState = GameState.MainMenu
                        SoundManager.PlayUiClick()
                    ElseIf _shopRefundButtonRect.Contains(clickPt) Then
                        If ScoreManager.RefundAllMetaUpgrades(_highScore) > 0 Then
                            SoundManager.PlayUiUnlock()
                        End If
                    Else
                        Dim cardCount As Integer = Math.Min(_shopCardRects.Length, GameKeys.AllMetaUpgrades.Length)
                        For i As Integer = 0 To cardCount - 1
                            If _shopCardRects(i).Contains(clickPt) Then
                                If ScoreManager.TryBuyMetaUpgrade(_highScore, GameKeys.AllMetaUpgrades(i)) Then
                                    SoundManager.PlayUiUnlock()
                                Else
                                    SoundManager.PlayUiError()
                                End If
                                Exit For
                            End If
                        Next
                    End If

                Case GameState.Missions
                    If _missionsBackRect.Contains(clickPt) Then
                        _gameState = GameState.MainMenu
                        SoundManager.PlayUiClick()
                    ElseIf _missionsTabMissionsRect.Contains(clickPt) Then
                        _missionsTabIndex = 0
                        SoundManager.PlayUiClick()
                    ElseIf _missionsTabCodexRect.Contains(clickPt) Then
                        _missionsTabIndex = 1
                        SoundManager.PlayUiClick()
                    ElseIf _missionsTabIndex = 0 Then
                        If _missionsClaimAllRect.Contains(clickPt) Then
                            If ScoreManager.ClaimAllMissions(_highScore) > 0 Then
                                SoundManager.PlayUiUnlock()
                            End If
                        ElseIf _missionsScrollbarRect.Contains(clickPt) AndAlso _missionsScrollMax > 0.0F Then
                            Dim ratio As Single = Math.Clamp((clickPt.Y - _missionsScrollbarRect.Y) / Math.Max(1.0F, _missionsScrollbarRect.Height), 0.0F, 1.0F)
                            _missionsScrollTarget = ratio * _missionsScrollMax
                        ElseIf _missionsViewportRect.Contains(clickPt) Then
                            For Each btn In _missionClaimButtons
                                If btn.Rect.Contains(clickPt) Then
                                    If ScoreManager.TryClaimMission(_highScore, btn.Spec) > 0 Then
                                        SoundManager.PlayUiUnlock()
                                    End If
                                    Exit For
                                End If
                            Next
                        End If
                    Else
                        If _codexFilterAllRect.Contains(clickPt) Then
                            _codexFilterIndex = 0
                            _codexPageIndex = 0
                            SoundManager.PlayUiClick()
                        ElseIf _codexFilterUnlockedRect.Contains(clickPt) Then
                            _codexFilterIndex = 1
                            _codexPageIndex = 0
                            SoundManager.PlayUiClick()
                        ElseIf _codexFilterLockedRect.Contains(clickPt) Then
                            _codexFilterIndex = 2
                            _codexPageIndex = 0
                            SoundManager.PlayUiClick()
                        ElseIf _codexPrevPageRect.Contains(clickPt) Then
                            _codexPageIndex = Math.Max(0, _codexPageIndex - 1)
                            SoundManager.PlayUiClick()
                        ElseIf _codexNextPageRect.Contains(clickPt) Then
                            Dim maxPages As Integer = Math.Max(1, (GetFilteredCodexIds().Count + 14) \ 15)
                            _codexPageIndex = Math.Min(maxPages - 1, _codexPageIndex + 1)
                            SoundManager.PlayUiClick()
                        End If
                    End If

                Case GameState.Profile
                    If _profileBackRect.Contains(clickPt) Then
                        _gameState = GameState.MainMenu
                        SoundManager.PlayUiClick()
                    ElseIf Not _profileTabStatsRect.IsEmpty AndAlso _profileTabStatsRect.Contains(clickPt) Then
                        _profileRecordTabIndex = 0
                        SoundManager.PlayUiClick()
                    ElseIf Not _profileTabHistoryRect.IsEmpty AndAlso _profileTabHistoryRect.Contains(clickPt) Then
                        _profileRecordTabIndex = 1
                        SoundManager.PlayUiClick()
                    ElseIf _profileSelectPairRect.Contains(clickPt) AndAlso Not _profileSelectPairRect.IsEmpty Then
                        _previewPairIndex = _selectedPairIndex
                        _gameState = GameState.PlayerSelect
                        SoundManager.PlayUiClick()
                    ElseIf _profileFemaleCardRect.Contains(clickPt) Then
                        ApplyMasterGender("Female")
                        SoundManager.PlayUiClick()
                    ElseIf _profileMaleCardRect.Contains(clickPt) Then
                        ApplyMasterGender("Male")
                        SoundManager.PlayUiClick()
                    End If

                Case GameState.Playing
                    If _hudPauseRect.Contains(clickPt) Then
                        _gameState = GameState.Paused
                        _pressedKeys.Clear()
                        _dashRequested = False
                    ElseIf _hudNpButtonRect.Contains(clickPt) Then
                        TryActivateNoblePhantasm()
                    End If

                Case GameState.LevelUp
                    If Not _recipeButtonRect.IsEmpty AndAlso _recipeButtonRect.Contains(clickPt) Then
                        _showRecipeModal = True
                        SoundManager.PlayUiClick()
                    ElseIf _shuffleRemaining > 0 AndAlso _shuffleButtonRect.Contains(clickPt) Then
                        _shuffleRemaining -= 1
                        BuildUpgradeOptions()
                        SoundManager.PlayUiClick()
                    ElseIf _skipRemaining > 0 AndAlso _skipButtonRect.Contains(clickPt) Then
                        SkipLevelUpChoice()
                    Else
                        For Each opt As UpgradeOption In _upgradeOptions
                            If opt.CardRect.Contains(clickPt) Then
                                ApplyUpgradeOption(opt)
                                Exit For
                            End If
                        Next
                    End If

                Case GameState.ChestReward
                    If _chestCloseButtonRect.Contains(clickPt) Then
                        CloseChestRewardModal()
                    Else
                        For i As Integer = 0 To _chestRewards.Count - 1
                            If _chestRewards(i).IconRect.Contains(clickPt) Then
                                _selectedChestRewardIndex = i
                                Exit For
                            End If
                        Next
                    End If

                Case GameState.Paused
                    If Not _recipeButtonRect.IsEmpty AndAlso _recipeButtonRect.Contains(clickPt) Then
                        _showRecipeModal = True
                        SoundManager.PlayUiClick()
                    ElseIf Not _pauseAimModeRect.IsEmpty AndAlso _pauseAimModeRect.Contains(clickPt) Then
                        ToggleAimMode()
                    ElseIf _pauseResumeRect.Contains(clickPt) Then
                        _showRecipeModal = False
                        _gameState = GameState.Playing
                    ElseIf _pauseRestartRect.Contains(clickPt) Then
                        _showRecipeModal = False
                        StartNewGame()
                    ElseIf _pauseMenuRect.Contains(clickPt) Then
                        _showRecipeModal = False
                        ScoreManager.SaveHighScore(_highScore)
                        _gameState = GameState.MainMenu
                    End If

                Case GameState.GameOver, GameState.Victory
                    If _gameState = GameState.Victory AndAlso _playMode = PlayMode.LevelMode AndAlso _nextLevelButtonRect.Contains(clickPt) Then
                        If _selectedStageIndex < GameKeys.AllStages.Length - 1 AndAlso ScoreManager.IsStageUnlocked(_highScore, GameKeys.AllStages(_selectedStageIndex + 1)) Then
                            _selectedStageIndex += 1
                        Else
                            _selectedGameLevel = NormalizeGameLevel(_selectedGameLevel + GameLevelStep)
                        End If
                        StartNewGame()
                    ElseIf _restartButtonRect.Contains(clickPt) Then
                        StartNewGame()
                    ElseIf _menuButtonRect.Contains(clickPt) Then
                        _gameState = GameState.MainMenu
                    End If
            End Select
        ElseIf e.Button = MouseButtons.Right AndAlso _gameState = GameState.Playing AndAlso Not _storyDialogueActive Then
            TryActivateNoblePhantasm()
        End If

        MyBase.OnMouseDown(e)
    End Sub

    Protected Overrides Sub OnDeactivate(e As EventArgs)
        _pressedKeys.Clear()
        _dashRequested = False
        _draggingSlider = 0
        If _gameState = GameState.Playing AndAlso Not _storyDialogueActive Then
            _showRecipeModal = False
            _gameState = GameState.Paused
        End If
        MyBase.OnDeactivate(e)
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If _highScore IsNot Nothing Then
            ScoreManager.SaveHighScore(_highScore)
        End If
        SoundManager.StopAll()
        If _stageTileCache IsNot Nothing Then
            _stageTileCache.Dispose()
            _stageTileCache = Nothing
        End If
        DisposeMenuBgCaches()
        AssetManager.DisposeAll()
        MyBase.OnFormClosing(e)
    End Sub

    Private Sub DisposeMenuBgCaches()
        If _terminalBgCache IsNot Nothing Then
            _terminalBgCache.Dispose()
            _terminalBgCache = Nothing
        End If
        If _playerSelectBgCache IsNot Nothing Then
            _playerSelectBgCache.Dispose()
            _playerSelectBgCache = Nothing
        End If
        If _titleBgCache IsNot Nothing Then
            _titleBgCache.Dispose()
            _titleBgCache = Nothing
        End If
        _cachedMenuSize = Size.Empty
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        _gameTimer.Stop()
        RemoveHandler _gameTimer.Tick, AddressOf OnGameTick
        _gameTimer.Dispose()
        _stopwatch.Stop()
        _dmgNormalFont.Dispose()
        _dmgBigFont.Dispose()
        _worldPinFont.Dispose()
        _worldPillowFont.Dispose()
        _offscreenTagFont.Dispose()
        _fmtCenter.Dispose()
        _fmtTopCenter.Dispose()
        MyBase.OnFormClosed(e)
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        SnapCameraToPlayer()
        Invalidate()
    End Sub

    Private Sub ToggleFullscreen()
        If Not _isFullscreen Then
            _savedBorderStyle = FormBorderStyle
            _savedWindowState = WindowState
            WindowState = FormWindowState.Normal
            FormBorderStyle = FormBorderStyle.None
            WindowState = FormWindowState.Maximized
            _isFullscreen = True
        Else
            WindowState = FormWindowState.Normal
            FormBorderStyle = _savedBorderStyle
            WindowState = _savedWindowState
            _isFullscreen = False
        End If
    End Sub

    Private Sub OnGameTick(sender As Object, e As EventArgs)
        Dim currentSeconds As Double = _stopwatch.Elapsed.TotalSeconds
        Dim dt As Single = CSng(currentSeconds - _lastFrameTime)
        _lastFrameTime = currentSeconds
        dt = Math.Clamp(dt, 0.0F, 0.05F)

        If _gameState = GameState.Playing Then
            If _storyDialogueActive Then
                _menuAnimTime += dt
                UpdateWeatherParticles(dt, 0.0F, 0.0F)
            Else
                Dim effectiveDt As Single = dt
                If _slowMoTimer > 0.0F Then
                    _slowMoTimer = Math.Max(0.0F, _slowMoTimer - dt)
                    effectiveDt = dt * _slowMoScale
                    If _slowMoTimer <= 0.0F Then
                        _slowMoScale = 1.0F
                    End If
                End If
                UpdateGame(effectiveDt)
            End If
        ElseIf _gameState = GameState.Victory AndAlso _storyDialogueActive Then
            _menuAnimTime += dt
        ElseIf _gameState = GameState.ChestReward Then
            If _chestFlashTimer > 0.0F Then
                _chestFlashTimer = Math.Max(0.0F, _chestFlashTimer - dt)
            End If
        ElseIf _gameState = GameState.TitleScreen OrElse _gameState = GameState.MainMenu OrElse _gameState = GameState.PlayerSelect OrElse _gameState = GameState.Shop OrElse _gameState = GameState.Missions OrElse _gameState = GameState.Profile Then
            _menuAnimTime += dt
            If _gameState = GameState.TitleScreen AndAlso _titleTransitionActive Then
                _titleTransitionTimer -= dt
                If _titleTransitionTimer <= 0.0F Then
                    _titleTransitionActive = False
                    _titleTransitionTimer = 0.0F
                    _gameState = GameState.MainMenu
                End If
            ElseIf _gameState = GameState.MainMenu Then
                _terminalScrollOffset += (_terminalScrollTarget - _terminalScrollOffset) * Math.Min(1.0F, dt * 14.0F)
                If _terminalToastTimer > 0.0F Then
                    _terminalToastTimer = Math.Max(0.0F, _terminalToastTimer - dt)
                End If
            ElseIf _gameState = GameState.Missions AndAlso _missionsTabIndex = 0 Then
                _missionsScrollOffset += (_missionsScrollTarget - _missionsScrollOffset) * Math.Min(1.0F, dt * 14.0F)
            End If
            UpdateWeatherParticles(dt, 0.0F, 0.0F)
        End If

        SyncBgmForCurrentState()
        Invalidate()
    End Sub

    Private Sub ToggleAudioMute()
        SoundManager.ToggleMute()
        _highScore.AudioMuted = SoundManager.IsMuted
        ScoreManager.SaveHighScore(_highScore)
    End Sub

    Private Sub SyncBgmForCurrentState()
        Dim desired As BgmTrack
        Select Case _gameState
            Case GameState.TitleScreen
                desired = BgmTrack.Title
            Case GameState.MainMenu, GameState.PlayerSelect, GameState.Shop, GameState.Missions, GameState.Profile
                desired = BgmTrack.Terminal
            Case GameState.Playing, GameState.LevelUp, GameState.ChestReward, GameState.Paused
                Dim hasBoss As Boolean = False
                For Each e As EnemyEntity In _enemies
                    If e.Kind = EnemyKind.Boss Then
                        hasBoss = True
                        Exit For
                    End If
                Next
                desired = If(hasBoss, BgmTrack.Boss, BgmTrack.Battle)
            Case GameState.Victory
                desired = BgmTrack.Victory
            Case Else
                desired = BgmTrack.None
        End Select

        If SoundManager.CurrentBgmTrack <> desired Then
            SoundManager.SetBgmTrack(desired)
        End If
    End Sub

    Private Sub ApplySliderAtX(sliderId As Integer, mouseX As Single)
        Dim targetRect As RectangleF = If(sliderId = 1, _bgmSliderRect, _sfxSliderRect)
        If targetRect.Width <= 1.0F Then
            Return
        End If
        Dim pct As Integer = Math.Clamp(CInt(Math.Round(((mouseX - targetRect.X) / targetRect.Width) * 100.0F)), 0, 100)
        If pct > 0 AndAlso SoundManager.IsMuted Then
            SoundManager.IsMuted = False
            _highScore.AudioMuted = False
        End If
        If sliderId = 1 Then
            If pct > 0 AndAlso SoundManager.BgmMuted Then
                SoundManager.BgmMuted = False
                _highScore.BgmMuted = False
            End If
            _highScore.BgmVolume = pct
            SoundManager.BgmVolume = CSng(pct) / 100.0F
        Else
            If pct > 0 AndAlso SoundManager.SfxMuted Then
                SoundManager.SfxMuted = False
                _highScore.SfxMuted = False
            End If
            _highScore.SfxVolume = pct
            SoundManager.SfxVolume = CSng(pct) / 100.0F
        End If
    End Sub

    Private Sub DrawVolumeSlider(g As Graphics, label As String, rect As RectangleF, volumePct As Integer, fillColor As Color, labelFont As Font, Optional isChannelMuted As Boolean = False, Optional ByRef muteIconRectOut As RectangleF = Nothing)
        Dim clampedPct As Integer = Math.Clamp(volumePct, 0, 100)
        Dim frac As Single = CSng(clampedPct) / 100.0F
        Dim hovered As Boolean = rect.Contains(_mousePos)
        Dim trackH As Single = 8.0F
        Dim trackY As Single = rect.Y + (rect.Height - trackH) * 0.5F
        Dim knobX As Single = rect.X + rect.Width * frac
        Dim knobY As Single = rect.Y + rect.Height * 0.5F
        Dim effectiveMuted As Boolean = SoundManager.IsMuted OrElse isChannelMuted
        Dim activeFill As Color = If(effectiveMuted, Color.FromArgb(115, 128, 148), fillColor)

        Dim muteBtnRect As New RectangleF(rect.X - 60.0F, rect.Y + (rect.Height - 16.0F) * 0.5F, 18.0F, 16.0F)
        muteIconRectOut = muteBtnRect
        Dim muteHov As Boolean = muteBtnRect.Contains(_mousePos)

        Using lblBr As New SolidBrush(If(effectiveMuted, Color.FromArgb(245, 118, 128), Color.FromArgb(205, 222, 248))),
              valBr As New SolidBrush(Color.FromArgb(255, 226, 98)),
              trackBr As New SolidBrush(Color.FromArgb(210, 14, 20, 36)),
              fillBr As New SolidBrush(activeFill),
              borderPen As New Pen(Color.FromArgb(170, 120, 155, 215), 1.1F),
              knobBr As New SolidBrush(If(hovered, Color.White, Color.FromArgb(245, 250, 255))),
              knobPen As New Pen(activeFill, 2.0F),
              spkBg As New SolidBrush(If(muteHov, Color.FromArgb(235, 34, 48, 82), Color.FromArgb(205, 16, 22, 40))),
              spkPen As New Pen(If(effectiveMuted, Color.FromArgb(235, 95, 105), If(muteHov, Color.White, Color.FromArgb(145, 185, 235))), 1.1F),
              spkIconBr As New SolidBrush(If(effectiveMuted, Color.FromArgb(238, 102, 114), Color.FromArgb(128, 224, 255))),
              spkMutePen As New Pen(Color.FromArgb(245, 105, 115), 1.5F),
              nearFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center},
              farFmt As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}
            g.FillRectangle(spkBg, muteBtnRect)
            g.DrawRectangle(spkPen, muteBtnRect.X, muteBtnRect.Y, muteBtnRect.Width, muteBtnRect.Height)
            Dim scx As Single = muteBtnRect.X + 7.5F
            Dim scy As Single = muteBtnRect.Y + muteBtnRect.Height * 0.5F
            g.FillPolygon(spkIconBr, {
                New PointF(scx - 4.0F, scy - 2.2F),
                New PointF(scx - 1.5F, scy - 2.2F),
                New PointF(scx + 2.0F, scy - 4.8F),
                New PointF(scx + 2.0F, scy + 4.8F),
                New PointF(scx - 1.5F, scy + 2.2F),
                New PointF(scx - 4.0F, scy + 2.2F)
            })
            If effectiveMuted Then
                g.DrawLine(spkMutePen, scx + 3.5F, scy - 3.0F, scx + 7.8F, scy + 3.0F)
                g.DrawLine(spkMutePen, scx + 7.8F, scy - 3.0F, scx + 3.5F, scy + 3.0F)
            Else
                g.DrawArc(spkPen, scx + 2.2F, scy - 3.6F, 4.5F, 7.2F, -60.0F, 120.0F)
            End If

            g.DrawString(label, labelFont, lblBr, New RectangleF(rect.X - 38.0F, rect.Y, 34.0F, rect.Height), nearFmt)
            g.FillRectangle(trackBr, rect.X, trackY, rect.Width, trackH)
            If frac > 0.0F Then
                g.FillRectangle(fillBr, rect.X, trackY, rect.Width * frac, trackH)
            End If
            g.DrawRectangle(borderPen, rect.X, trackY, rect.Width, trackH)
            g.FillEllipse(knobBr, knobX - 6.0F, knobY - 6.0F, 12.0F, 12.0F)
            g.DrawEllipse(knobPen, knobX - 6.0F, knobY - 6.0F, 12.0F, 12.0F)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0}%", clampedPct), labelFont, valBr, New RectangleF(rect.Right + 6.0F, rect.Y, 44.0F, rect.Height), farFmt)
        End Using
    End Sub

    Private Function GetWeaponLevel(key As String) As Integer
        Dim lv As Integer = 0
        _player.Weapons.TryGetValue(key, lv)
        Return lv
    End Function

    Private Function GetPassiveLevel(key As String) As Integer
        Dim lv As Integer = 0
        _player.Passives.TryGetValue(key, lv)
        Return lv
    End Function

    Private Function NormalizeGameLevel(lv As Integer) As Integer
        Dim snapped As Integer = CInt(Math.Round(CDbl(lv) / CDbl(GameLevelStep))) * GameLevelStep
        Return Math.Clamp(snapped, MinGameLevel, MaxGameLevel)
    End Function

    Private Sub ChangeGameLevel(delta As Integer)
        _selectedGameLevel = NormalizeGameLevel(_selectedGameLevel + delta * GameLevelStep)
    End Sub

    Private Function GetLevelDifficultyIndex() As Integer
        Return If(_playMode = PlayMode.LevelMode, Math.Clamp((_selectedGameLevel \ GameLevelStep) - 1, 0, GameKeys.QuestDifficultyTiers.Length - 1), 0)
    End Function

    Private Function GetLostbeltDifficultyIndex() As Integer
        Return If(_playMode = PlayMode.LevelMode, Math.Max(0, GetCurrentStage().LostbeltNumber - 1), 0)
    End Function

    Private Function GetLostbeltQpMultiplier() As Single
        Return If(_playMode = PlayMode.LevelMode, (1.0F + CSng(GetLevelDifficultyIndex()) * 0.20F) * (1.0F + CSng(GetLostbeltDifficultyIndex()) * 0.15F), 1.0F)
    End Function

    Private Function GetEndlessElapsedMinutes() As Single
        Return If(_playMode = PlayMode.EndlessMode, Math.Max(0.0F, _elapsedTime / 60.0F), 0.0F)
    End Function

    Private Function GetEndlessThreatLevel() As Integer
        Return 1 + CInt(Math.Floor(Math.Max(0.0F, _elapsedTime) / 45.0F))
    End Function

    Private Function GetActiveRegularEnemyCap() As Integer
        Dim tSec As Single = Math.Max(0.0F, _elapsedTime)
        If _playMode = PlayMode.EndlessMode Then
            If tSec < 360.0F Then
                Return CInt(Math.Round(12.0F + CSng(MaxActiveRegularEnemies - 12) * MathF.Pow(tSec / 360.0F, 1.25F)))
            End If
            Return Math.Min(210, MaxActiveRegularEnemies + CInt(Math.Floor((tSec - 360.0F) / 60.0F * 16.0F)))
        End If
        Dim progress As Single = Math.Clamp(tSec / 540.0F, 0.0F, 1.0F)
        Return CInt(Math.Round(10.0F + CSng(MaxActiveRegularEnemies - 10) * MathF.Pow(progress, 1.35F)))
    End Function

    Private Function GetDifficultyHpMultiplier() As Single
        If _playMode = PlayMode.EndlessMode Then
            Dim mins As Single = GetEndlessElapsedMinutes()
            Return 1.0F + mins * 0.45F + mins * mins * 0.14F
        End If
        Return (1.0F + CSng(GetLevelDifficultyIndex()) * 0.35F) * (1.0F + CSng(GetLostbeltDifficultyIndex()) * 0.18F)
    End Function

    Private Function GetDifficultySpeedMultiplier() As Single
        If _playMode = PlayMode.EndlessMode Then
            Return 1.0F + Math.Min(0.65F, GetEndlessElapsedMinutes() * 0.075F)
        End If
        Return 1.0F + Math.Min(0.50F, CSng(GetLevelDifficultyIndex()) * 0.08F)
    End Function

    Private Function GetDifficultyDamageMultiplier() As Single
        If _playMode = PlayMode.EndlessMode Then
            Return 1.0F + GetEndlessElapsedMinutes() * 0.24F
        End If
        Return (1.0F + CSng(GetLevelDifficultyIndex()) * 0.22F) * (1.0F + CSng(GetLostbeltDifficultyIndex()) * 0.10F)
    End Function

    Private Function GetDifficultyScoreMultiplier() As Single
        If _playMode = PlayMode.EndlessMode Then
            Return 1.0F + GetEndlessElapsedMinutes() * 0.35F
        End If
        Return 1.0F + CSng(GetLevelDifficultyIndex()) * 0.25F
    End Function

    Private Function GetDashCooldownDuration() As Single
        Return DashCooldownDuration * GetCurrentPair().DashCooldownMult
    End Function

    Private Function GetDamageMultiplier() As Single
        Dim mangaLv As Single = CSng(GetPassiveLevel(GameKeys.PassiveBushidoManga))
        Dim cakeLv As Single = CSng(GetPassiveLevel(GameKeys.PassiveCheesecake))
        Dim lanternLv As Single = CSng(GetPassiveLevel(GameKeys.PassivePumpkinLantern))
        Dim frenzyBonus As Single = If(_player IsNot Nothing AndAlso _player.FrenzyTimer > 0.0F, 0.35F, 0.0F)
        Return 1.0F + GetCurrentPair().DamageBonus + frenzyBonus + 0.15F * mangaLv + 0.10F * cakeLv + 0.08F * lanternLv + 0.08F * CSng(_highScore.MetaAtkLevel)
    End Function

    Private Function GetMoveSpeed() As Single
        Dim onigiriLv As Single = CSng(GetPassiveLevel(GameKeys.PassiveGoldenOnigiri))
        Dim frenzySpd As Single = If(_player IsNot Nothing AndAlso _player.FrenzyTimer > 0.0F, 0.20F, 0.0F)
        Return _player.BaseSpeed * (1.0F + GetCurrentPair().SpeedBonus + frenzySpd + 0.10F * onigiriLv + 0.06F * CSng(_highScore.MetaSpdLevel))
    End Function

    Private Function GetCooldownMultiplier() As Single
        Dim altriumLv As Single = CSng(GetPassiveLevel(GameKeys.PassiveAltrium))
        Dim maskLv As Single = CSng(GetPassiveLevel(GameKeys.PassiveAssassinMask))
        Return Math.Max(0.38F, 1.0F + GetCurrentPair().CooldownBonus - 0.10F * altriumLv - 0.05F * maskLv)
    End Function

    Private Function GetAreaMultiplier() As Single
        Dim sparrowLv As Single = CSng(GetPassiveLevel(GameKeys.PassiveSparrowBounty))
        Dim lanternLv As Single = CSng(GetPassiveLevel(GameKeys.PassivePumpkinLantern))
        Return 1.0F + GetCurrentPair().AreaBonus + 0.16F * sparrowLv + 0.10F * lanternLv
    End Function

    Private Function GetCritChanceTotal() As Single
        Dim maskLv As Single = CSng(GetPassiveLevel(GameKeys.PassiveAssassinMask))
        Return Math.Min(0.85F, GetCurrentPair().CritChance + 0.07F * maskLv)
    End Function

    Private Function GetBossDamageBonusTotal() As Single
        Dim cakeLv As Single = CSng(GetPassiveLevel(GameKeys.PassiveCheesecake))
        Return GetCurrentPair().BossDamageBonus + 0.14F * cakeLv
    End Function

    Private Function GetNpGainMultiplierTotal() As Single
        Dim chaliceLv As Single = CSng(GetPassiveLevel(GameKeys.PassiveChalice))
        Return GetCurrentPair().NpGainMult + 0.18F * chaliceLv + 0.12F * CSng(_highScore.MetaNpLevel)
    End Function

    Private Sub ShowFloatingBanner(text As String, accentColor As Color, bgColor As Color, Optional duration As Single = 2.0F)
        While _floatingBanners.Count >= 3
            _floatingBanners.RemoveAt(0)
        End While
        _floatingBanners.Add(New FloatingBannerEntity() With {
            .Text = text,
            .AccentColor = accentColor,
            .BgColor = bgColor,
            .Life = duration,
            .MaxLife = duration
        })
    End Sub
End Class
