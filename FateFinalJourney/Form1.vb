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
    Private _selectedGameLevel As Integer = 1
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
    Private ReadOnly _terminalStageBannerRects(5) As RectangleF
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
    Private _levelPrevRect As RectangleF = RectangleF.Empty
    Private _levelNextRect As RectangleF = RectangleF.Empty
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
        AssetManager.LoadSessionEnemyPool(18, _rng)
        ResetGame()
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
        _spawnTimer = 0.6F
        _nextBossTime = If(_playMode = PlayMode.LevelMode, 120.0F, 60.0F)
        _bossWarningTriggered = False
        _bossWarningTimer = 0.0F
        _bossWarningText = "WARNING: BOSS APPROACHING!"
        _bossCount = 0
        _finalBossSpawned = False
        _nextRingSwarmTime = 40.0F
        _lastEndlessThreatLevel = 1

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
            ShowFloatingBanner(String.Format(CultureInfo.InvariantCulture, "LEVEL {0}  ({1:0.00}x)", _selectedGameLevel, GetDifficultyHpMultiplier()), Color.FromArgb(255, 218, 82), Color.FromArgb(32, 26, 52), 2.2F)
        End If
    End Sub

    Private Sub TriggerScreenShake(duration As Single, intensity As Single)
        _shakeTimer = Math.Max(_shakeTimer, duration)
        _shakeIntensity = Math.Max(_shakeIntensity, intensity)
    End Sub

    Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
        Dim keyCode As Keys = keyData And Keys.KeyCode
        Select Case keyCode
            Case Keys.Up, Keys.Down, Keys.Left, Keys.Right, Keys.Space, Keys.Enter, Keys.Tab, Keys.Back,
                 Keys.W, Keys.A, Keys.S, Keys.D, Keys.Q, Keys.E, Keys.C, Keys.G, Keys.H, Keys.J, Keys.L, Keys.N, Keys.X,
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
                ElseIf e.KeyCode = Keys.E OrElse e.KeyCode = Keys.Q Then
                    TryActivateNoblePhantasm()
                Else
                    If e.KeyCode = Keys.Space AndAlso Not _pressedKeys.Contains(Keys.Space) Then
                        _dashRequested = True
                    End If
                    _pressedKeys.Add(e.KeyCode)
                End If

            Case GameState.Paused
                If e.KeyCode = Keys.P OrElse e.KeyCode = Keys.Escape Then
                    _gameState = GameState.Playing
                ElseIf e.KeyCode = Keys.R Then
                    StartNewGame()
                ElseIf e.KeyCode = Keys.M Then
                    ScoreManager.SaveHighScore(_highScore)
                    _gameState = GameState.MainMenu
                End If

            Case GameState.LevelUp
                If e.KeyCode = Keys.S AndAlso _shuffleRemaining > 0 Then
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
                    _selectedGameLevel = Math.Min(99, _selectedGameLevel + 1)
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
        If _gameState = GameState.MainMenu AndAlso Not _showHelpModal AndAlso _terminalScrollMax > 0.0F Then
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
            If _gameState = GameState.Paused OrElse _gameState = GameState.Profile Then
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
                        _titleTransitionActive = False
                        _gameState = GameState.TitleScreen
                    ElseIf _terminalPresentBoxRect.Contains(clickPt) Then
                        _gameState = GameState.Shop
                    ElseIf _terminalMissionBoxRect.Contains(clickPt) Then
                        _missionsTabIndex = 0
                        _missionsScrollOffset = 0.0F
                        _missionsScrollTarget = 0.0F
                        _gameState = GameState.Missions
                    ElseIf _terminalProfileRect.Contains(clickPt) Then
                        _gameState = GameState.Profile
                    ElseIf _terminalServantBtnRect.Contains(clickPt) Then
                        _previewPairIndex = _selectedPairIndex
                        AssetManager.SetActivePair(GetCurrentPair(), _highScore.MasterGender)
                        _gameState = GameState.PlayerSelect
                    ElseIf _startButtonRect.Contains(clickPt) Then
                        StartNewGame()
                    ElseIf _levelPrevRect.Contains(clickPt) Then
                        _playMode = PlayMode.LevelMode
                        ChangeGameLevel(-1)
                    ElseIf _levelNextRect.Contains(clickPt) Then
                        _playMode = PlayMode.LevelMode
                        ChangeGameLevel(1)
                    ElseIf _terminalScrollbarRect.Contains(clickPt) AndAlso _terminalScrollMax > 0.0F Then
                        Dim ratio As Single = Math.Clamp((clickPt.Y - _terminalScrollbarRect.Y) / Math.Max(1.0F, _terminalScrollbarRect.Height), 0.0F, 1.0F)
                        _terminalScrollTarget = ratio * _terminalScrollMax
                    ElseIf _terminalListViewportRect.Contains(clickPt) Then
                        If _shopButtonRect.Contains(clickPt) Then
                            _gameState = GameState.Shop
                        Else
                            For i As Integer = 0 To _terminalStageBannerRects.Length - 1
                                If _terminalStageBannerRects(i).Contains(clickPt) Then
                                    If i < GameKeys.AllStages.Length Then
                                        If _playMode = PlayMode.LevelMode AndAlso _selectedStageIndex = i Then
                                            _previewPairIndex = _selectedPairIndex
                                            _gameState = GameState.PlayerSelect
                                        Else
                                            _playMode = PlayMode.LevelMode
                                            _selectedStageIndex = i
                                        End If
                                    Else
                                        If _playMode = PlayMode.EndlessMode Then
                                            _previewPairIndex = _selectedPairIndex
                                            _gameState = GameState.PlayerSelect
                                        Else
                                            _playMode = PlayMode.EndlessMode
                                        End If
                                    End If
                                    Exit For
                                End If
                            Next
                        End If
                    End If

                Case GameState.PlayerSelect
                    Dim previewPair As MasterServantPairSpec = GetPreviewPair()
                    If _playerSelectBackRect.Contains(clickPt) Then
                        SyncActivePairAfterSelect()
                        _gameState = GameState.MainMenu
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
                    If _shuffleRemaining > 0 AndAlso _shuffleButtonRect.Contains(clickPt) Then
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
                    If _pauseResumeRect.Contains(clickPt) Then
                        _gameState = GameState.Playing
                    ElseIf _pauseRestartRect.Contains(clickPt) Then
                        StartNewGame()
                    ElseIf _pauseMenuRect.Contains(clickPt) Then
                        ScoreManager.SaveHighScore(_highScore)
                        _gameState = GameState.MainMenu
                    End If

                Case GameState.GameOver, GameState.Victory
                    If _gameState = GameState.Victory AndAlso _playMode = PlayMode.LevelMode AndAlso _nextLevelButtonRect.Contains(clickPt) Then
                        _selectedGameLevel = Math.Min(99, _selectedGameLevel + 1)
                        StartNewGame()
                    ElseIf _restartButtonRect.Contains(clickPt) Then
                        StartNewGame()
                    ElseIf _menuButtonRect.Contains(clickPt) Then
                        _gameState = GameState.MainMenu
                    End If
            End Select
        ElseIf e.Button = MouseButtons.Right AndAlso _gameState = GameState.Playing Then
            TryActivateNoblePhantasm()
        End If

        MyBase.OnMouseDown(e)
    End Sub

    Protected Overrides Sub OnDeactivate(e As EventArgs)
        _pressedKeys.Clear()
        _dashRequested = False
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
            UpdateGame(dt)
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
            _highScore.BgmVolume = pct
            SoundManager.BgmVolume = CSng(pct) / 100.0F
        Else
            _highScore.SfxVolume = pct
            SoundManager.SfxVolume = CSng(pct) / 100.0F
        End If
    End Sub

    Private Sub DrawVolumeSlider(g As Graphics, label As String, rect As RectangleF, volumePct As Integer, fillColor As Color, labelFont As Font)
        Dim clampedPct As Integer = Math.Clamp(volumePct, 0, 100)
        Dim frac As Single = CSng(clampedPct) / 100.0F
        Dim hovered As Boolean = rect.Contains(_mousePos)
        Dim trackH As Single = 8.0F
        Dim trackY As Single = rect.Y + (rect.Height - trackH) * 0.5F
        Dim knobX As Single = rect.X + rect.Width * frac
        Dim knobY As Single = rect.Y + rect.Height * 0.5F

        Using lblBr As New SolidBrush(Color.FromArgb(205, 222, 248)),
              valBr As New SolidBrush(Color.FromArgb(255, 226, 98)),
              trackBr As New SolidBrush(Color.FromArgb(210, 14, 20, 36)),
              fillBr As New SolidBrush(fillColor),
              borderPen As New Pen(Color.FromArgb(170, 120, 155, 215), 1.1F),
              knobBr As New SolidBrush(If(hovered, Color.White, Color.FromArgb(245, 250, 255))),
              knobPen As New Pen(fillColor, 2.0F),
              nearFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center},
              farFmt As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}
            g.DrawString(label, labelFont, lblBr, New RectangleF(rect.X - 54.0F, rect.Y, 48.0F, rect.Height), nearFmt)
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

    Private Sub ChangeGameLevel(delta As Integer)
        _selectedGameLevel = Math.Clamp(_selectedGameLevel + delta, 1, 99)
    End Sub

    Private Function GetLevelDifficultyIndex() As Integer
        Return If(_playMode = PlayMode.LevelMode, Math.Max(0, _selectedGameLevel - 1), 0)
    End Function

    Private Function GetEndlessElapsedMinutes() As Single
        Return If(_playMode = PlayMode.EndlessMode, Math.Max(0.0F, _elapsedTime / 60.0F), 0.0F)
    End Function

    Private Function GetEndlessThreatLevel() As Integer
        Return 1 + CInt(Math.Floor(Math.Max(0.0F, _elapsedTime) / 45.0F))
    End Function

    Private Function GetActiveRegularEnemyCap() As Integer
        If _playMode = PlayMode.EndlessMode Then
            Return Math.Min(210, MaxActiveRegularEnemies + CInt(Math.Floor(GetEndlessElapsedMinutes() * 16.0F)))
        End If
        Return MaxActiveRegularEnemies
    End Function

    Private Function GetDifficultyHpMultiplier() As Single
        If _playMode = PlayMode.EndlessMode Then
            Dim mins As Single = GetEndlessElapsedMinutes()
            Return 1.0F + mins * 0.45F + mins * mins * 0.14F
        End If
        Return 1.0F + CSng(GetLevelDifficultyIndex()) * 0.35F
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
        Return 1.0F + CSng(GetLevelDifficultyIndex()) * 0.22F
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

    Private Sub UpdateGame(dt As Single)
        _elapsedTime += dt
        If _shakeTimer > 0.0F Then
            _shakeTimer = Math.Max(0.0F, _shakeTimer - dt)
            If _shakeTimer <= 0.0F Then
                _shakeIntensity = 0.0F
            End If
        End If
        If _bossWarningTimer > 0.0F Then
            _bossWarningTimer = Math.Max(0.0F, _bossWarningTimer - dt)
        End If
        If _battleStartBannerTimer > 0.0F Then
            _battleStartBannerTimer = Math.Max(0.0F, _battleStartBannerTimer - dt)
        End If
        If _chestFlashTimer > 0.0F Then
            _chestFlashTimer = Math.Max(0.0F, _chestFlashTimer - dt)
        End If
        If _evoFlashTimer > 0.0F Then
            _evoFlashTimer = Math.Max(0.0F, _evoFlashTimer - dt)
        End If
        If _player.NpCutInTimer > 0.0F Then
            _player.NpCutInTimer = Math.Max(0.0F, _player.NpCutInTimer - dt)
        End If
        For i As Integer = _floatingBanners.Count - 1 To 0 Step -1
            _floatingBanners(i).Life -= dt
            If _floatingBanners(i).Life <= 0.0F Then
                _floatingBanners.RemoveAt(i)
            End If
        Next

        Dim bossAlive As Boolean = False
        For Each enemy As EnemyEntity In _enemies
            If enemy.Kind = EnemyKind.Boss Then
                bossAlive = True
                Exit For
            End If
        Next
        Dim targetDim As Single = If(bossAlive, 92.0F, 0.0F)
        If _arenaDimAlpha < targetDim Then
            _arenaDimAlpha = Math.Min(targetDim, _arenaDimAlpha + dt * 160.0F)
        ElseIf _arenaDimAlpha > targetDim Then
            _arenaDimAlpha = Math.Max(targetDim, _arenaDimAlpha - dt * 160.0F)
        End If

        _player.MagnetRadius = 125.0F + GetCurrentPair().MagnetBonus + 38.0F * CSng(GetPassiveLevel(GameKeys.PassiveSpecialDango)) + 20.0F * CSng(_highScore.MetaMagLevel)

        UpdateArenaHazards(dt)
        UpdatePlayer(dt)
        UpdateCamera(dt)
        UpdateWeatherParticles(dt, _cameraX - _prevCamX, _cameraY - _prevCamY)
        _prevCamX = _cameraX
        _prevCamY = _cameraY
        UpdatePartner(dt)
        UpdateSpawning(dt)
        UpdateWeapons(dt)
        UpdateProjectiles(dt)
        UpdateEnemies(dt)
        UpdateEnemyProjectiles(dt)
        UpdateDestructibles(dt)
        UpdateExpOrbs(dt)
        UpdateSpecialPickups(dt)
        If _escapePhaseActive AndAlso _gameState = GameState.Playing Then
            UpdateEscapePhase(dt)
        End If
        UpdateEffects(dt)
    End Sub

    Private Sub UpdatePlayer(dt As Single)
        If _player.DashCooldown > 0.0F Then
            _player.DashCooldown = Math.Max(0.0F, _player.DashCooldown - dt)
        End If
        If _player.InvulnTimer > 0.0F Then
            _player.InvulnTimer = Math.Max(0.0F, _player.InvulnTimer - dt)
        End If
        If _player.FrenzyTimer > 0.0F Then
            _player.FrenzyTimer = Math.Max(0.0F, _player.FrenzyTimer - dt)
        End If
        If _playerSlowTimer > 0.0F Then
            _playerSlowTimer = Math.Max(0.0F, _playerSlowTimer - dt)
        End If
        Dim regenLv As Integer = GetPassiveLevel(GameKeys.PassiveTutangohan)
        If regenLv > 0 AndAlso _player.HP < _player.MaxHP Then
            _hpRegenAccum += 0.6F * CSng(regenLv) * dt
            If _hpRegenAccum >= 1.0F Then
                Dim healAmt As Integer = CInt(Math.Floor(_hpRegenAccum))
                _hpRegenAccum -= CSng(healAmt)
                _player.HP = Math.Min(_player.MaxHP, _player.HP + healAmt)
                AddDamageText(_player.X + CSng(_rng.Next(-14, 15)), _player.Y - 30.0F, "+" & healAmt.ToString(CultureInfo.InvariantCulture) & " HP", Color.FromArgb(95, 248, 152), False, 0.78F)
                SpawnStarParticles(_player.X, _player.Y, 3, Color.FromArgb(95, 248, 152), 88.0F, 5.8F)
            End If
        End If

        _passiveAuraParticleTimer -= dt
        If _passiveAuraParticleTimer <= 0.0F Then
            _passiveAuraParticleTimer = 0.16F
            If GetPassiveLevel(GameKeys.PassiveGoldenOnigiri) > 0 AndAlso _isMoving Then
                Dim backAng As Single = _player.AimAngle + MathF.PI + CSng(_rng.NextDouble() - 0.5) * 0.65F
                If _particles.Count < MaxParticles Then
                    _particles.Add(New ParticleEntity() With {
                        .X = _player.X + MathF.Cos(backAng) * 14.0F,
                        .Y = _player.Y + MathF.Sin(backAng) * 14.0F,
                        .VelX = MathF.Cos(backAng) * 95.0F,
                        .VelY = MathF.Sin(backAng) * 95.0F,
                        .Size = 5.5F,
                        .Color = Color.FromArgb(135, 242, 255),
                        .Life = 0.25F,
                        .MaxLife = 0.25F,
                        .Shape = ParticleShape.Star
                    })
                End If
            End If
            If GetPassiveLevel(GameKeys.PassiveBushidoManga) > 0 OrElse _player.FrenzyTimer > 0.0F Then
                If _particles.Count < MaxParticles Then
                    Dim emberCol As Color = If(_player.FrenzyTimer > 0.0F, Color.FromArgb(255, 86, 86), Color.FromArgb(255, 168, 72))
                    _particles.Add(New ParticleEntity() With {
                        .X = _player.X + CSng(_rng.Next(-18, 19)),
                        .Y = _player.Y + CSng(_rng.Next(-6, 16)),
                        .VelX = CSng(_rng.Next(-16, 17)),
                        .VelY = -58.0F - CSng(_rng.Next(0, 32)),
                        .Size = If(_player.FrenzyTimer > 0.0F, 6.8F, 5.2F),
                        .Color = emberCol,
                        .Life = 0.34F,
                        .MaxLife = 0.34F,
                        .Shape = ParticleShape.Star
                    })
                End If
            End If
            If GetPassiveLevel(GameKeys.PassiveChalice) > 0 OrElse _player.NpGauge >= 100.0F Then
                If _particles.Count < MaxParticles Then
                    _particles.Add(New ParticleEntity() With {
                        .X = _player.X + CSng(_rng.Next(-22, 23)),
                        .Y = _player.Y + CSng(_rng.Next(-10, 18)),
                        .VelX = CSng(_rng.Next(-12, 13)),
                        .VelY = -52.0F - CSng(_rng.Next(0, 28)),
                        .Size = If(_player.NpGauge >= 100.0F, 7.2F, 5.0F),
                        .Color = Color.FromArgb(255, 224, 96),
                        .Life = 0.38F,
                        .MaxLife = 0.38F,
                        .Shape = ParticleShape.Star
                    })
                End If
            End If
            If _player.Evolutions.Count > 0 AndAlso _particles.Count < MaxParticles Then
                Dim sgAng As Single = CSng(_rng.NextDouble() * Math.PI * 2.0)
                _particles.Add(New ParticleEntity() With {
                    .X = _player.X + MathF.Cos(sgAng) * 34.0F,
                    .Y = _player.Y + MathF.Sin(sgAng) * 34.0F,
                    .VelX = MathF.Cos(sgAng) * 24.0F,
                    .VelY = MathF.Sin(sgAng) * 24.0F - 18.0F,
                    .Size = 5.6F,
                    .Color = Color.FromArgb(255, 238, 145),
                    .Life = 0.32F,
                    .MaxLife = 0.32F,
                    .Shape = ParticleShape.Star
                })
            End If
        End If

        Dim moveX As Single = 0.0F
        Dim moveY As Single = 0.0F

        If _pressedKeys.Contains(Keys.W) OrElse _pressedKeys.Contains(Keys.Up) Then
            moveY -= 1.0F
        End If
        If _pressedKeys.Contains(Keys.S) OrElse _pressedKeys.Contains(Keys.Down) Then
            moveY += 1.0F
        End If
        If _pressedKeys.Contains(Keys.A) OrElse _pressedKeys.Contains(Keys.Left) Then
            moveX -= 1.0F
        End If
        If _pressedKeys.Contains(Keys.D) OrElse _pressedKeys.Contains(Keys.Right) Then
            moveX += 1.0F
        End If

        Dim lengthSq As Single = moveX * moveX + moveY * moveY
        If lengthSq > 0.0F Then
            Dim invLen As Single = 1.0F / MathF.Sqrt(lengthSq)
            moveX *= invLen
            moveY *= invLen
            _player.AimAngle = MathF.Atan2(moveY, moveX)
        End If

        If moveX < 0.0F Then
            _player.FacingLeft = True
        ElseIf moveX > 0.0F Then
            _player.FacingLeft = False
        End If

        If _dashRequested AndAlso _player.DashCooldown <= 0.0F AndAlso _player.DashTimer <= 0.0F Then
            _player.DashTimer = DashDuration
            _player.DashCooldown = GetDashCooldownDuration()

            If lengthSq > 0.0F Then
                _player.DashDirX = moveX
                _player.DashDirY = moveY
            Else
                _player.DashDirX = If(_player.FacingLeft, -1.0F, 1.0F)
                _player.DashDirY = 0.0F
            End If

            _afterimageSpawnTimer = 0.0F
            SpawnAfterimage()
            SoundManager.PlayDash()
        End If
        _dashRequested = False

        If _player.DashTimer > 0.0F Then
            _player.X += _player.DashDirX * DashSpeed * dt
            _player.Y += _player.DashDirY * DashSpeed * dt
            _player.DashTimer = Math.Max(0.0F, _player.DashTimer - dt)

            _afterimageSpawnTimer += dt
            If _afterimageSpawnTimer >= AfterimageInterval Then
                _afterimageSpawnTimer -= AfterimageInterval
                SpawnAfterimage()
            End If

            _isMoving = True
        Else
            Dim slowMult As Single = If(_playerSlowTimer > 0.0F, 0.65F, 1.0F)
            Dim moveSpeed As Single = GetMoveSpeed() * slowMult
            _player.X += (moveX * moveSpeed + _playerPullX) * dt
            _player.Y += (moveY * moveSpeed + _playerPullY) * dt

            _isMoving = (lengthSq > 0.0F)
            If _isMoving Then
                _walkAnimTime += dt * 11.0F
            Else
                _walkAnimTime = 0.0F
            End If
        End If

        Dim minX As Single = _player.Radius
        Dim maxX As Single = WorldWidth - _player.Radius
        Dim minY As Single = _player.Radius
        Dim maxY As Single = WorldHeight - _player.Radius
        _player.X = Math.Clamp(_player.X, minX, maxX)
        _player.Y = Math.Clamp(_player.Y, minY, maxY)
    End Sub

    Private Sub SpawnAfterimage()
        _afterimages.Add(New DashAfterimage() With {
            .X = _player.X,
            .Y = _player.Y,
            .FacingLeft = _player.FacingLeft,
            .Life = AfterimageLifetime,
            .MaxLife = AfterimageLifetime
        })
    End Sub

    Private Sub UpdatePartner(dt As Single)
        _partner.BobPhase += dt * 4.8F

        Dim shoulderOffsetX As Single = If(_player.FacingLeft, 54.0F, -54.0F)
        Dim shoulderOffsetY As Single = -36.0F + MathF.Sin(_partner.BobPhase) * 4.5F
        Dim targetX As Single = Math.Clamp(_player.X + shoulderOffsetX, 20.0F, WorldWidth - 20.0F)
        Dim targetY As Single = Math.Clamp(_player.Y + shoulderOffsetY, 20.0F, WorldHeight - 20.0F)
        Dim followFactor As Single = Math.Min(1.0F, dt * 8.0F)

        _partner.X += (targetX - _partner.X) * followFactor
        _partner.Y += (targetY - _partner.Y) * followFactor

        Dim nearest As EnemyEntity = FindNearestEnemy(_partner.X, _partner.Y, 650.0F, False)
        If nearest IsNot Nothing Then
            _partner.FacingLeft = (nearest.X < _partner.X)
        Else
            _partner.FacingLeft = _player.FacingLeft
        End If
    End Sub

    Private Sub UpdateSpawning(dt As Single)
        If _playMode = PlayMode.EndlessMode Then
            If Not _bossWarningTriggered AndAlso _elapsedTime >= _nextBossTime - 3.0F Then
                _bossWarningTriggered = True
                _bossWarningTimer = 3.5F
                Dim isOverlord As Boolean = ((_bossCount + 1) Mod 3 = 0)
                _bossWarningText = If(isOverlord, "OVERLORD BOSS APPROACHING!", "WARNING: BOSS APPROACHING!")
                SoundManager.PlayBossWarning()
                TriggerScreenShake(0.30F, If(isOverlord, 8.5F, 5.5F))
            End If

            If _elapsedTime >= _nextBossTime Then
                _bossCount += 1
                _bossWarningTriggered = False
                _nextBossTime += 60.0F
                SpawnBossEnemy(False)
            End If
        ElseIf Not _finalBossSpawned Then
            If Not _bossWarningTriggered AndAlso _elapsedTime >= _nextBossTime - 3.0F Then
                _bossWarningTriggered = True
                _bossWarningTimer = 3.5F
                Dim isFinalWarning As Boolean = (_bossCount >= 4)
                _bossWarningText = If(isFinalWarning, "FINAL BOSS APPROACHING!", "WARNING: BOSS APPROACHING!")
                SoundManager.PlayBossWarning()
                TriggerScreenShake(0.30F, If(isFinalWarning, 9.0F, 5.5F))
            End If

            If _elapsedTime >= _nextBossTime Then
                _bossCount += 1
                _bossWarningTriggered = False
                If _bossCount >= 5 Then
                    _finalBossSpawned = True
                    SpawnBossEnemy(True)
                Else
                    _nextBossTime += 120.0F
                    SpawnBossEnemy(False)
                End If
            End If
        End If

        Dim waveTier As Integer = If(_playMode = PlayMode.LevelMode, CInt(Math.Floor(_elapsedTime / 45.0F)), CInt(Math.Floor(_elapsedTime / 30.0F)))
        Dim lvlIdx As Integer = GetLevelDifficultyIndex()
        Dim endlessMins As Single = GetEndlessElapsedMinutes()

        If _playMode = PlayMode.EndlessMode Then
            Dim curThreat As Integer = GetEndlessThreatLevel()
            If curThreat > _lastEndlessThreatLevel Then
                _lastEndlessThreatLevel = curThreat
                ShowFloatingBanner(String.Format(CultureInfo.InvariantCulture, "{0} LV.{1}!  HP {2:0.0}x • {3}",
                    L("THREAT", "ANCAMAN"), curThreat, GetDifficultyHpMultiplier(), L("ENEMIES SURGING", "MUSUH MENGUAT")),
                    Color.FromArgb(255, 118, 92), Color.FromArgb(48, 16, 28), 2.4F)
            End If
        End If

        If _elapsedTime >= _nextRingSwarmTime Then
            _nextRingSwarmTime += If(_playMode = PlayMode.EndlessMode, Math.Max(24.0F, 40.0F - endlessMins * 2.2F), 40.0F)
            SpawnRingSwarm(waveTier)
        End If
        Dim regularCount As Integer = 0
        For Each enemy As EnemyEntity In _enemies
            If enemy.Kind <> EnemyKind.Boss Then
                regularCount += 1
            End If
        Next

        Dim enemyCap As Integer = GetActiveRegularEnemyCap()
        _spawnTimer -= dt
        If _spawnTimer <= 0.0F Then
            Dim interval As Single
            Dim burstCount As Integer
            If _playMode = PlayMode.EndlessMode Then
                interval = Math.Max(0.15F, 1.12F - CSng(waveTier) * 0.13F - endlessMins * 0.06F)
                burstCount = Math.Min(12, 1 + (waveTier \ 2) + CInt(Math.Floor(endlessMins * 0.85F)))
            Else
                interval = Math.Max(0.22F, 1.15F - CSng(waveTier) * 0.13F - CSng(lvlIdx) * 0.06F)
                burstCount = Math.Min(7, 1 + (waveTier \ 2) + (lvlIdx \ 2))
            End If
            _spawnTimer = interval

            If regularCount < enemyCap Then
                For i As Integer = 1 To burstCount
                    If regularCount + i > enemyCap Then
                        Exit For
                    End If
                    SpawnRegularEnemy(waveTier)
                Next
            End If
        End If
    End Sub

    Private Function PickEdgeSpawnPosition(margin As Single) As PointF
        Dim viewW As Single = Math.Max(320.0F, CSng(ClientSize.Width))
        Dim viewH As Single = Math.Max(240.0F, CSng(ClientSize.Height))
        Dim left As Single = _cameraX
        Dim top As Single = _cameraY
        Dim right As Single = left + viewW
        Dim bottom As Single = top + viewH

        Dim sx As Single
        Dim sy As Single
        Dim edge As Integer = _rng.Next(4)
        Select Case edge
            Case 0
                sx = left + CSng(_rng.NextDouble()) * viewW
                sy = top - margin
            Case 1
                sx = right + margin
                sy = top + CSng(_rng.NextDouble()) * viewH
            Case 2
                sx = left + CSng(_rng.NextDouble()) * viewW
                sy = bottom + margin
            Case Else
                sx = left - margin
                sy = top + CSng(_rng.NextDouble()) * viewH
        End Select

        ' If near a world edge, wrap inward to the opposite camera edge so enemies never spawn out of bounds
        If sx < 32.0F Then
            sx = Math.Min(WorldWidth - 36.0F, right + margin)
        ElseIf sx > WorldWidth - 32.0F Then
            sx = Math.Max(36.0F, left - margin)
        End If
        If sy < 32.0F Then
            sy = Math.Min(WorldHeight - 36.0F, bottom + margin)
        ElseIf sy > WorldHeight - 32.0F Then
            sy = Math.Max(36.0F, top - margin)
        End If

        Return New PointF(Math.Clamp(sx, 36.0F, WorldWidth - 36.0F), Math.Clamp(sy, 36.0F, WorldHeight - 36.0F))
    End Function

    Private Sub SpawnRegularEnemy(waveTier As Integer)
        Dim pos As PointF = PickEdgeSpawnPosition(40.0F)
        Dim roll As Integer = _rng.Next(100)
        Dim kind As EnemyKind
        Dim endlessBoost As Integer = If(_playMode = PlayMode.EndlessMode, CInt(Math.Floor(GetEndlessElapsedMinutes())), 0)
        Dim canRanged As Boolean = (waveTier >= 1 OrElse GetLevelDifficultyIndex() >= 1)
        If waveTier >= 2 AndAlso roll < Math.Min(30, 10 + (waveTier + endlessBoost) * 2) Then
            kind = EnemyKind.Tank
        ElseIf canRanged AndAlso roll < Math.Min(52, 24 + (waveTier + endlessBoost) * 3) Then
            kind = EnemyKind.Ranged
        ElseIf waveTier >= 1 AndAlso roll < Math.Min(74, 44 + (waveTier + endlessBoost) * 4) Then
            kind = EnemyKind.Fast
        Else
            kind = EnemyKind.Normal
        End If

        SpawnEnemyAt(kind, pos.X, pos.Y, waveTier)
    End Sub

    Private Sub SpawnRingSwarm(waveTier As Integer)
        Dim extraSwarm As Integer = If(_playMode = PlayMode.EndlessMode,
            Math.Min(26, waveTier * 2 + CInt(Math.Floor(GetEndlessElapsedMinutes() * 3.0F))),
            Math.Min(10, waveTier * 2 + GetLevelDifficultyIndex() * 2))
        Dim count As Integer = 18 + extraSwarm
        Dim viewW As Single = Math.Max(320.0F, CSng(ClientSize.Width))
        Dim viewH As Single = Math.Max(240.0F, CSng(ClientSize.Height))
        Dim viewCenterX As Single = _cameraX + viewW * 0.5F
        Dim viewCenterY As Single = _cameraY + viewH * 0.5F
        Dim rx As Single = viewW * 0.5F + 56.0F
        Dim ry As Single = viewH * 0.5F + 56.0F

        For i As Integer = 0 To count - 1
            Dim ang As Single = CSng(i) * (MathF.PI * 2.0F / CSng(count))
            Dim sx As Single = Math.Clamp(viewCenterX + MathF.Cos(ang) * rx, 36.0F, WorldWidth - 36.0F)
            Dim sy As Single = Math.Clamp(viewCenterY + MathF.Sin(ang) * ry, 36.0F, WorldHeight - 36.0F)
            Dim kind As EnemyKind = If(_playMode = PlayMode.EndlessMode AndAlso waveTier >= 3 AndAlso (i Mod 11 = 0),
                EnemyKind.Tank,
                If(i Mod 5 = 0 AndAlso waveTier >= 1, EnemyKind.Fast, EnemyKind.Normal))
            SpawnEnemyAt(kind, sx, sy, waveTier)
            SpawnParticles(sx, sy, 3, Color.FromArgb(255, 130, 90), 90.0F)
        Next

        ShowFloatingBanner("RING SWARM!", Color.FromArgb(255, 148, 78), Color.FromArgb(44, 22, 54), 2.1F)
        TriggerScreenShake(0.22F, 4.5F)
    End Sub

    Private Sub SpawnEnemyAt(kind As EnemyKind, x As Single, y As Single, waveTier As Integer)
        Dim hpScale As Single = (1.0F + CSng(waveTier) * 0.32F) * GetDifficultyHpMultiplier()
        Dim speedScale As Single = (1.0F + Math.Min(0.45F, CSng(waveTier) * 0.045F)) * GetDifficultySpeedMultiplier()
        Dim dmgMult As Single = GetDifficultyDamageMultiplier()
        Dim scoreMult As Single = GetDifficultyScoreMultiplier()

        Dim enemy As New EnemyEntity() With {
            .Id = _nextEnemyId,
            .Kind = kind,
            .X = x,
            .Y = y,
            .WalkPhase = CSng(_rng.NextDouble() * Math.PI * 2.0),
            .SpriteIndex = If(AssetManager.SessionEnemyCount > 0, _rng.Next(AssetManager.SessionEnemyCount), -1),
            .StrafeDir = If(_rng.Next(2) = 0, -1.0F, 1.0F),
            .StrafePhase = CSng(_rng.NextDouble() * Math.PI * 2.0)
        }
        _nextEnemyId += 1

        Select Case kind
            Case EnemyKind.Fast
                enemy.Radius = 17.0F
                enemy.MaxHP = CInt(Math.Round(22.0F * hpScale))
                enemy.Speed = 148.0F * speedScale
                enemy.ContactDamage = CInt(Math.Round(9.0F * dmgMult))
                enemy.ExpValue = 10
                enemy.ScoreValue = CInt(Math.Round(25.0F * scoreMult))
                enemy.AttackCooldown = 1.5F + CSng(_rng.NextDouble() * 1.4)
            Case EnemyKind.Tank
                enemy.Radius = 29.0F
                enemy.MaxHP = CInt(Math.Round(95.0F * hpScale))
                enemy.Speed = 66.0F * speedScale
                enemy.ContactDamage = CInt(Math.Round(18.0F * dmgMult))
                enemy.ExpValue = 22
                enemy.ScoreValue = CInt(Math.Round(55.0F * scoreMult))
                enemy.AttackCooldown = 2.0F + CSng(_rng.NextDouble() * 1.4)
            Case EnemyKind.Ranged
                enemy.Radius = 19.0F
                enemy.MaxHP = CInt(Math.Round(30.0F * hpScale))
                enemy.Speed = 84.0F * speedScale
                enemy.ContactDamage = CInt(Math.Round(10.0F * dmgMult))
                enemy.ExpValue = 16
                enemy.ScoreValue = CInt(Math.Round(35.0F * scoreMult))
                enemy.AttackCooldown = 1.4F + CSng(_rng.NextDouble() * 1.1)
            Case Else
                enemy.Radius = 21.0F
                enemy.MaxHP = CInt(Math.Round(36.0F * hpScale))
                enemy.Speed = 94.0F * speedScale
                enemy.ContactDamage = CInt(Math.Round(12.0F * dmgMult))
                enemy.ExpValue = 11
                enemy.ScoreValue = CInt(Math.Round(20.0F * scoreMult))
                enemy.AttackCooldown = 2.4F + CSng(_rng.NextDouble() * 1.8)
        End Select

        enemy.HP = enemy.MaxHP
        _enemies.Add(enemy)
    End Sub

    Private Sub SpawnBossEnemy(isFinalBoss As Boolean)
        Dim pos As PointF = PickEdgeSpawnPosition(70.0F)
        Dim bossHp As Integer
        Dim radius As Single
        Dim speed As Single
        Dim contactDmg As Integer
        Dim expVal As Integer
        Dim scoreVal As Integer
        Dim title As String

        Dim lvlIdx As Integer = GetLevelDifficultyIndex()
        Dim levelHpMult As Single = If(_playMode = PlayMode.EndlessMode, GetDifficultyHpMultiplier(), 1.0F + CSng(lvlIdx) * 0.40F)
        Dim levelSpeedMult As Single = GetDifficultySpeedMultiplier()
        Dim levelDmgMult As Single = GetDifficultyDamageMultiplier()
        Dim levelScoreMult As Single = GetDifficultyScoreMultiplier()
        Dim stageId As String = GetCurrentStage().Id

        If isFinalBoss Then
            bossHp = CInt(Math.Round(1850.0F * levelHpMult))
            radius = 56.0F
            speed = 90.0F * levelSpeedMult
            contactDmg = CInt(Math.Round(26.0F * levelDmgMult))
            expVal = 300
            scoreVal = CInt(Math.Round(2500.0F * levelScoreMult))
            Dim finalName As String
            Select Case stageId
                Case "chaldea" : finalName = "ANASTASIA ALTER: WINTER SOVEREIGN"
                Case "fuyuki" : finalName = "SABER ALTER: FUYUKI SINGULARITY"
                Case "avalon" : finalName = "MORGAN LE FAY: AVALON SOVEREIGN"
                Case "babylon" : finalName = "KING OF HEROES: BABYLON ALTER"
                Case Else : finalName = "GOETIA ECHO: GRAND SINGULARITY"
            End Select
            title = String.Format(CultureInfo.InvariantCulture, "LV.{0} FINAL BOSS: {1}", _selectedGameLevel, finalName)
        ElseIf _playMode = PlayMode.EndlessMode AndAlso (_bossCount Mod 3 = 0) Then
            bossHp = CInt(Math.Round(CSng(460 + (_bossCount - 1) * 340) * 1.45F * levelHpMult))
            radius = 50.0F
            speed = (76.0F + CSng(Math.Min(6, _bossCount - 1)) * 7.0F) * levelSpeedMult
            contactDmg = CInt(Math.Round(CSng(20 + Math.Min(16, (_bossCount - 1) * 3)) * levelDmgMult))
            expVal = 200 + (_bossCount - 1) * 35
            scoreVal = CInt(Math.Round(CSng(1200 + (_bossCount - 1) * 300) * levelScoreMult))
            Dim overlordName As String
            Select Case stageId
                Case "chaldea" : overlordName = "ICE EMPRESS ALTER"
                Case "fuyuki" : overlordName = "CURSED GRAIL ALTER"
                Case "avalon" : overlordName = "QUEEN OF PHANTASM"
                Case "babylon" : overlordName = "ARCHER OF BABYLON"
                Case Else : overlordName = "SINGULARITY ALTER"
            End Select
            title = String.Format(CultureInfo.InvariantCulture, "OVERLORD BOSS #{0}: {1}", _bossCount \ 3, overlordName)
        Else
            bossHp = CInt(Math.Round(CSng(460 + (_bossCount - 1) * 420) * levelHpMult))
            radius = 42.0F + CSng(Math.Min(4, _bossCount - 1)) * 3.0F
            speed = (76.0F + CSng(Math.Min(5, _bossCount - 1)) * 6.5F) * levelSpeedMult
            contactDmg = CInt(Math.Round(CSng(18 + (_bossCount - 1) * 4) * levelDmgMult))
            expVal = 120 + (_bossCount - 1) * 40
            scoreVal = CInt(Math.Round(CSng(600 + (_bossCount - 1) * 250) * levelScoreMult))
            Dim miniTitles As String()
            Select Case stageId
                Case "chaldea" : miniTitles = {"FROST VALKYRIE", "GLACIAL GUARDIAN"}
                Case "fuyuki" : miniTitles = {"SHADOW SABER", "FLAME BERSERKER"}
                Case "avalon" : miniTitles = {"FAE KNIGHT", "MIST WARDEN"}
                Case "babylon" : miniTitles = {"GOLDEN ENFORCER", "SUN CHIMERA"}
                Case Else : miniTitles = {"VOID DEMON PILLAR", "ASTRAL REAPER"}
            End Select
            title = String.Format(CultureInfo.InvariantCulture, "MINI-BOSS: {0}", miniTitles((_bossCount - 1) Mod miniTitles.Length))
        End If

        Dim boss As New EnemyEntity() With {
            .Id = _nextEnemyId,
            .Kind = EnemyKind.Boss,
            .IsFinalBoss = isFinalBoss,
            .BossStageId = stageId,
            .X = pos.X,
            .Y = pos.Y,
            .Radius = radius,
            .MaxHP = bossHp,
            .HP = bossHp,
            .Speed = speed,
            .ContactDamage = contactDmg,
            .ExpValue = expVal,
            .ScoreValue = scoreVal,
            .BossTitle = title,
            .BossAttackCooldown = Math.Max(1.5F, If(isFinalBoss, 2.8F, 3.6F) - CSng(lvlIdx) * 0.25F - GetEndlessElapsedMinutes() * 0.18F)
        }
        _nextEnemyId += 1
        _enemies.Add(boss)
        TriggerScreenShake(0.40F, If(isFinalBoss, 11.0F, 6.5F))
    End Sub

    Private Function FindNearestEnemy(originX As Single, originY As Single, maxRange As Single, prioritizeBoss As Boolean, Optional excludeIds As HashSet(Of Integer) = Nothing) As EnemyEntity
        Dim bestBoss As EnemyEntity = Nothing
        Dim bestBossDistSq As Single = maxRange * maxRange
        Dim bestRegular As EnemyEntity = Nothing
        Dim bestRegularDistSq As Single = maxRange * maxRange

        For Each enemy As EnemyEntity In _enemies
            If excludeIds IsNot Nothing AndAlso excludeIds.Contains(enemy.Id) Then
                Continue For
            End If

            Dim dx As Single = enemy.X - originX
            Dim dy As Single = enemy.Y - originY
            Dim distSq As Single = dx * dx + dy * dy

            If prioritizeBoss AndAlso enemy.Kind = EnemyKind.Boss Then
                If distSq <= bestBossDistSq Then
                    bestBossDistSq = distSq
                    bestBoss = enemy
                End If
            ElseIf distSq <= bestRegularDistSq Then
                bestRegularDistSq = distSq
                bestRegular = enemy
            End If
        Next

        If bestBoss IsNot Nothing Then
            Return bestBoss
        End If
        Return bestRegular
    End Function

    Private Function FindNearestEnemies(originX As Single, originY As Single, maxRange As Single, count As Integer) As List(Of EnemyEntity)
        Dim candidates As New List(Of KeyValuePair(Of Single, EnemyEntity))()
        Dim maxRangeSq As Single = maxRange * maxRange

        For Each enemy As EnemyEntity In _enemies
            Dim dx As Single = enemy.X - originX
            Dim dy As Single = enemy.Y - originY
            Dim distSq As Single = dx * dx + dy * dy
            If distSq <= maxRangeSq Then
                candidates.Add(New KeyValuePair(Of Single, EnemyEntity)(distSq, enemy))
            End If
        Next

        candidates.Sort(Function(a, b) a.Key.CompareTo(b.Key))

        Dim result As New List(Of EnemyEntity)()
        Dim limit As Integer = Math.Min(count, candidates.Count)
        For i As Integer = 0 To limit - 1
            result.Add(candidates(i).Value)
        Next
        Return result
    End Function

    Private Sub UpdateWeapons(dt As Single)
        Dim dmgMult As Single = GetDamageMultiplier()
        Dim cdMult As Single = GetCooldownMultiplier()
        Dim areaMult As Single = GetAreaMultiplier()

        ' 1. Musashi's Dual Blades / Six Realms Five Planes
        Dim musashiLv As Integer = GetWeaponLevel(GameKeys.WeaponMusashiBlades)
        Dim hasSixRealms As Boolean = _player.Evolutions.Contains(GameKeys.EvoSixRealms)
        If musashiLv > 0 OrElse hasSixRealms Then
            _musashiTimer -= dt
            If _musashiTimer <= 0.0F Then
                Dim target As EnemyEntity = FindNearestEnemy(_player.X, _player.Y, If(hasSixRealms, 340.0F, 260.0F), False)
                Dim angle As Single = If(target IsNot Nothing,
                    MathF.Atan2(target.Y - _player.Y, target.X - _player.X),
                    _player.AimAngle)
                If hasSixRealms Then
                    _musashiTimer = 0.88F * cdMult
                    Dim slashRadius As Single = 128.0F * areaMult
                    Dim slashDamage As Integer = CInt(Math.Round(72.0F * dmgMult))
                    For i As Integer = 0 To 5
                        Dim ang As Single = angle + CSng(i) * (MathF.PI / 3.0F)
                        _projectiles.Add(New ProjectileEntity() With {
                            .Kind = ProjectileKind.SlashArc,
                            .SourceKey = GameKeys.EvoSixRealms,
                            .X = _player.X,
                            .Y = _player.Y,
                            .Angle = ang,
                            .Radius = slashRadius,
                            .Damage = slashDamage,
                            .Life = 0.28F,
                            .MaxLife = 0.28F,
                            .KnockbackForce = 140.0F,
                            .IsEvolvedProjectile = True,
                            .ColorPrimary = If(i Mod 2 = 0, Color.FromArgb(255, 168, 56), Color.FromArgb(228, 72, 86)),
                            .ColorSecondary = Color.FromArgb(255, 246, 198)
                        })
                    Next
                    AddShockwave(_player.X, _player.Y, slashRadius * 1.15F, 0.30F, Color.FromArgb(255, 186, 72))
                    AddShockwave(_player.X, _player.Y, slashRadius * 0.72F, 0.24F, Color.FromArgb(238, 68, 86))
                    SpawnStarParticles(_player.X, _player.Y, 12, Color.FromArgb(255, 198, 78), 235.0F, 8.2F)
                    TriggerScreenShake(0.10F, 2.8F)
                    SoundManager.PlayWeaponSlash(True)
                Else
                    _musashiTimer = (1.18F - CSng(musashiLv - 1) * 0.09F) * cdMult
                    Dim slashRadius As Single = (72.0F + CSng(musashiLv - 1) * 8.0F) * areaMult
                    Dim slashDamage As Integer = CInt(Math.Round((22.0F + CSng(musashiLv - 1) * 8.0F) * dmgMult))
                    For Each offset As Single In New Single() {-0.38F, 0.38F}
                        _projectiles.Add(New ProjectileEntity() With {
                            .Kind = ProjectileKind.SlashArc,
                            .SourceKey = GameKeys.WeaponMusashiBlades,
                            .X = _player.X,
                            .Y = _player.Y,
                            .Angle = angle + offset,
                            .Radius = slashRadius,
                            .Damage = slashDamage,
                            .Life = 0.22F,
                            .MaxLife = 0.22F,
                            .KnockbackForce = 90.0F,
                            .ColorPrimary = If(offset < 0.0F, Color.FromArgb(245, 118, 92), Color.FromArgb(255, 192, 92)),
                            .ColorSecondary = Color.FromArgb(255, 244, 212)
                        })
                    Next
                    SpawnStarParticles(_player.X + MathF.Cos(angle) * (slashRadius * 0.55F), _player.Y + MathF.Sin(angle) * (slashRadius * 0.55F), 4, Color.FromArgb(255, 186, 92), 145.0F, 6.2F)
                    SoundManager.PlayWeaponSlash(False)
                    If musashiLv >= 5 Then
                        For Each offset As Single In New Single() {MathF.PI - 0.38F, MathF.PI + 0.38F}
                            _projectiles.Add(New ProjectileEntity() With {
                                .Kind = ProjectileKind.SlashArc,
                                .SourceKey = GameKeys.WeaponMusashiBlades,
                                .X = _player.X,
                                .Y = _player.Y,
                                .Angle = angle + offset,
                                .Radius = slashRadius * 0.92F,
                                .Damage = slashDamage,
                                .Life = 0.22F,
                                .MaxLife = 0.22F,
                                .KnockbackForce = 90.0F,
                                .ColorPrimary = Color.FromArgb(245, 118, 92),
                                .ColorSecondary = Color.FromArgb(255, 244, 212)
                            })
                        Next
                    End If
                End If
            End If
        End If

        ' 2. Black Keys / Knight of Owner (Berserker Rotary Minigun)
        Dim bkLv As Integer = GetWeaponLevel(GameKeys.WeaponBlackKeys)
        Dim hasKoh As Boolean = _player.Evolutions.Contains(GameKeys.EvoKnightOfOwner)
        If bkLv > 0 OrElse hasKoh Then
            _blackKeyTimer -= dt
            If _blackKeyTimer <= 0.0F Then
                Dim target As EnemyEntity = FindNearestEnemy(_player.X, _player.Y, 640.0F, False)
                If target IsNot Nothing Then
                    Dim baseAng As Single = MathF.Atan2(target.Y - _player.Y, target.X - _player.X)
                    If hasKoh Then
                        _blackKeyTimer = 0.22F * cdMult
                        Dim dmg As Integer = CInt(Math.Round(28.0F * dmgMult))
                        For i As Integer = 0 To 4
                            Dim spread As Single = (CSng(i) - 2.0F) * 0.085F + CSng(_rng.NextDouble() - 0.5) * 0.04F
                            Dim ang As Single = baseAng + spread
                            _projectiles.Add(New ProjectileEntity() With {
                                .Kind = ProjectileKind.GunBullet,
                                .SourceKey = GameKeys.EvoKnightOfOwner,
                                .VisualTag = "gatling",
                                .X = _player.X,
                                .Y = _player.Y,
                                .VelX = MathF.Cos(ang) * 920.0F,
                                .VelY = MathF.Sin(ang) * 920.0F,
                                .Angle = ang,
                                .Radius = 8.0F,
                                .Length = 24.0F,
                                .Damage = dmg,
                                .PierceLeft = 4,
                                .Life = 1.25F,
                                .MaxLife = 1.25F,
                                .KnockbackForce = 58.0F,
                                .IsEvolvedProjectile = True,
                                .ColorPrimary = Color.FromArgb(172, 68, 224),
                                .ColorSecondary = Color.FromArgb(255, 92, 132)
                            })
                        Next
                        SpawnStarParticles(_player.X + MathF.Cos(baseAng) * 26.0F, _player.Y + MathF.Sin(baseAng) * 26.0F, 5, Color.FromArgb(228, 86, 175), 185.0F, 6.8F)
                        SoundManager.PlayWeaponShot(True)
                    Else
                        _blackKeyTimer = (0.72F - CSng(bkLv - 1) * 0.07F) * cdMult
                        Dim count As Integer = 2 + (bkLv \ 2)
                        Dim dmg As Integer = CInt(Math.Round((15.0F + CSng(bkLv - 1) * 5.0F) * dmgMult))
                        Dim pierce As Integer = 1 + (bkLv \ 3)
                        For i As Integer = 0 To count - 1
                            Dim spread As Single = (CSng(i) - CSng(count - 1) / 2.0F) * 0.14F
                            Dim ang As Single = baseAng + spread
                            _projectiles.Add(New ProjectileEntity() With {
                                .Kind = ProjectileKind.GunBullet,
                                .SourceKey = GameKeys.WeaponBlackKeys,
                                .VisualTag = "black_key",
                                .X = _player.X,
                                .Y = _player.Y,
                                .VelX = MathF.Cos(ang) * 720.0F,
                                .VelY = MathF.Sin(ang) * 720.0F,
                                .Angle = ang,
                                .Radius = 7.0F,
                                .Length = 20.0F,
                                .Damage = dmg,
                                .PierceLeft = pierce,
                                .Life = 1.35F,
                                .MaxLife = 1.35F,
                                .KnockbackForce = 42.0F,
                                .ColorPrimary = Color.FromArgb(215, 224, 240),
                                .ColorSecondary = Color.FromArgb(228, 46, 68)
                            })
                        Next
                        SpawnStarParticles(_player.X + MathF.Cos(baseAng) * 20.0F, _player.Y + MathF.Sin(baseAng) * 20.0F, 3, Color.FromArgb(245, 96, 118), 125.0F, 5.8F)
                        SoundManager.PlayWeaponShot(False)
                    End If
                Else
                    _blackKeyTimer = 0.12F
                End If
            End If
        End If

        ' 3. Medjed-sama / Ramesseum Tentyris (Orbiting Guardians)
        UpdateManaOrbs(dt, dmgMult, areaMult)

        ' 4. Mini Tarasque / Unlimited Blade Works
        Dim tarLv As Integer = GetWeaponLevel(GameKeys.WeaponMiniTarasque)
        Dim hasUbw As Boolean = _player.Evolutions.Contains(GameKeys.EvoUnlimitedBladeWorks)
        If hasUbw Then
            _tarasqueTimer -= dt
            If _tarasqueTimer <= 0.0F Then
                _tarasqueTimer = 0.92F * cdMult
                Dim nearest As EnemyEntity = FindNearestEnemy(_player.X, _player.Y, 560.0F, False)
                Dim baseAng As Single = If(nearest IsNot Nothing, MathF.Atan2(nearest.Y - _player.Y, nearest.X - _player.X), _player.AimAngle)
                Dim dmg As Integer = CInt(Math.Round(48.0F * dmgMult))
                For i As Integer = 0 To 5
                    Dim ang As Single = baseAng + CSng(i) * (MathF.PI * 2.0F / 6.0F)
                    Dim isLight As Boolean = (i Mod 2 = 0)
                    _projectiles.Add(New ProjectileEntity() With {
                        .Kind = ProjectileKind.BoomerangBlade,
                        .SourceKey = GameKeys.EvoUnlimitedBladeWorks,
                        .X = _player.X,
                        .Y = _player.Y,
                        .VelX = MathF.Cos(ang) * 530.0F,
                        .VelY = MathF.Sin(ang) * 530.0F,
                        .Angle = ang,
                        .Radius = 24.0F * areaMult,
                        .Length = 34.0F * areaMult,
                        .Damage = dmg,
                        .PierceLeft = 99,
                        .Life = 1.45F,
                        .MaxLife = 1.45F,
                        .KnockbackForce = 95.0F,
                        .IsEvolvedProjectile = True,
                        .ColorPrimary = If(isLight, Color.FromArgb(236, 242, 255), Color.FromArgb(68, 76, 104)),
                        .ColorSecondary = If(isLight, Color.FromArgb(255, 224, 118), Color.FromArgb(145, 224, 255))
                    })
                Next
                AddShockwave(_player.X, _player.Y, 108.0F, 0.28F, Color.FromArgb(145, 224, 255))
                SpawnStarParticles(_player.X, _player.Y, 12, Color.FromArgb(255, 224, 118), 210.0F, 7.6F)
                SoundManager.PlayWeaponSlash(True)
            End If
        ElseIf tarLv > 0 Then
            _tarasqueTimer -= dt
            If _tarasqueTimer <= 0.0F Then
                _tarasqueTimer = (3.1F - CSng(tarLv - 1) * 0.28F) * cdMult
                _projectiles.Add(New ProjectileEntity() With {
                    .Kind = ProjectileKind.NovaRing,
                    .SourceKey = GameKeys.WeaponMiniTarasque,
                    .X = _player.X,
                    .Y = _player.Y,
                    .Length = (120.0F + CSng(tarLv - 1) * 18.0F) * areaMult,
                    .Width = 11.0F,
                    .Damage = CInt(Math.Round((28.0F + CSng(tarLv - 1) * 10.0F) * dmgMult)),
                    .Life = 0.36F,
                    .MaxLife = 0.36F,
                    .KnockbackForce = 165.0F,
                    .ColorPrimary = Color.FromArgb(152, 92, 224),
                    .ColorSecondary = Color.FromArgb(228, 198, 255)
                })
                SpawnStarParticles(_player.X, _player.Y, 10, Color.FromArgb(202, 148, 255), 215.0F, 7.4F)
                TriggerScreenShake(0.16F, 4.5F)
                SoundManager.PlayWeaponExplosion()
            End If
        End If

        ' 5. Shinpen Kidokushu / Kusanagi Great Sword
        Dim sakeLv As Integer = GetWeaponLevel(GameKeys.WeaponSakeGourd)
        Dim hasKusanagi As Boolean = _player.Evolutions.Contains(GameKeys.EvoKusanagi)
        If sakeLv > 0 OrElse hasKusanagi Then
            _sakeTimer -= dt
            If _sakeTimer <= 0.0F Then
                Dim firstTarget As EnemyEntity = FindNearestEnemy(_player.X, _player.Y, If(hasKusanagi, 580.0F, 470.0F), False)
                If firstTarget IsNot Nothing Then
                    _sakeTimer = If(hasKusanagi, 0.85F, 1.50F - CSng(sakeLv - 1) * 0.13F) * cdMult
                    SoundManager.PlayWeaponLightning(hasKusanagi)
                    Dim maxJumps As Integer = If(hasKusanagi, 10, 3 + sakeLv)
                    Dim hopRange As Single = If(hasKusanagi, 290.0F, 225.0F) * areaMult
                    Dim strikeDmg As Integer = If(hasKusanagi, CInt(Math.Round(58.0F * dmgMult)), CInt(Math.Round((22.0F + CSng(sakeLv - 1) * 7.0F) * dmgMult)))
                    Dim hitSet As New HashSet(Of Integer)()
                    Dim curX As Single = _player.X
                    Dim curY As Single = _player.Y
                    Dim currentTarget As EnemyEntity = firstTarget
                    Dim srcName As String = If(hasKusanagi, GameKeys.EvoKusanagi, GameKeys.WeaponSakeGourd)

                    For j As Integer = 1 To maxJumps
                        If currentTarget Is Nothing Then
                            Exit For
                        End If
                        Dim tx As Single = currentTarget.X
                        Dim ty As Single = currentTarget.Y
                        hitSet.Add(currentTarget.Id)

                        _projectiles.Add(New ProjectileEntity() With {
                            .Kind = ProjectileKind.LightningArc,
                            .SourceKey = srcName,
                            .X = curX,
                            .Y = curY,
                            .VelX = tx,
                            .VelY = ty,
                            .Width = If(hasKusanagi, 4.4F, 3.0F),
                            .Life = 0.24F,
                            .MaxLife = 0.24F,
                            .IsEvolvedProjectile = hasKusanagi,
                            .ColorPrimary = If(hasKusanagi, Color.FromArgb(92, 232, 255), Color.FromArgb(98, 152, 255)),
                            .ColorSecondary = If(hasKusanagi, Color.FromArgb(255, 244, 175), Color.White)
                        })

                        Dim targetIdx As Integer = _enemies.IndexOf(currentTarget)
                        If targetIdx >= 0 Then
                            If currentTarget.Kind <> EnemyKind.Boss Then
                                currentTarget.FreezeTimer = Math.Max(currentTarget.FreezeTimer, If(hasKusanagi, 0.55F, 0.25F))
                            End If
                            DamageEnemy(currentTarget, targetIdx, strikeDmg, 0.0F, 0.0F, hasKusanagi, srcName)
                            If hasKusanagi Then
                                If j <= 4 Then
                                    AddShockwave(tx, ty, 46.0F, 0.22F, Color.FromArgb(92, 232, 255))
                                End If
                                SpawnStarParticles(tx, ty, 7, Color.FromArgb(135, 242, 255), 175.0F, 7.8F)
                                SpawnStarParticles(tx, ty, 3, Color.FromArgb(255, 240, 145), 140.0F, 6.5F)
                            Else
                                SpawnStarParticles(tx, ty, 5, Color.FromArgb(128, 192, 255), 145.0F, 6.5F)
                            End If
                            If _gameState <> GameState.Playing Then
                                Exit For
                            End If
                        End If

                        curX = tx
                        curY = ty
                        currentTarget = FindNearestEnemy(curX, curY, hopRange, False, hitSet)
                    Next
                Else
                    _sakeTimer = 0.16F
                End If
            End If
        End If

        ' 6. Five Stones / Apollo Plush Toy (Partner Seeking + Explosive Plushies)
        Dim stoneLv As Integer = GetWeaponLevel(GameKeys.WeaponFiveStones)
        Dim hasApollo As Boolean = _player.Evolutions.Contains(GameKeys.EvoApolloPlush)
        If stoneLv > 0 OrElse hasApollo Then
            _stonesTimer -= dt
            If _stonesTimer <= 0.0F Then
                Dim target As EnemyEntity = FindNearestEnemy(_partner.X, _partner.Y, 640.0F, False)
                Dim baseAngle As Single = If(target IsNot Nothing,
                    MathF.Atan2(target.Y - _partner.Y, target.X - _partner.X),
                    _player.AimAngle)
                If hasApollo Then
                    _stonesTimer = 0.88F * cdMult
                    Dim dmg As Integer = CInt(Math.Round(66.0F * dmgMult))
                    For i As Integer = 0 To 1
                        Dim ang As Single = baseAngle + If(i = 0, -0.22F, 0.22F)
                        _projectiles.Add(New ProjectileEntity() With {
                            .Kind = ProjectileKind.HomingSpear,
                            .SourceKey = GameKeys.EvoApolloPlush,
                            .VisualTag = "apollo",
                            .X = _partner.X,
                            .Y = _partner.Y,
                            .VelX = MathF.Cos(ang) * 520.0F,
                            .VelY = MathF.Sin(ang) * 520.0F,
                            .Angle = ang,
                            .Radius = 15.0F * areaMult,
                            .Length = 26.0F,
                            .Damage = dmg,
                            .PierceLeft = 1,
                            .Life = 2.5F,
                            .MaxLife = 2.5F,
                            .HomingSpeed = 7.5F,
                            .ExplodeOnHit = True,
                            .ExplosionRadius = 96.0F * areaMult,
                            .KnockbackForce = 130.0F,
                            .IsEvolvedProjectile = True,
                            .ColorPrimary = Color.FromArgb(255, 224, 118),
                            .ColorSecondary = Color.FromArgb(255, 250, 238)
                        })
                    Next
                    SpawnStarParticles(_partner.X, _partner.Y, 8, Color.FromArgb(255, 224, 118), 165.0F, 7.2F)
                    SoundManager.PlayWeaponShot(False)
                Else
                    _stonesTimer = (1.15F - CSng(stoneLv - 1) * 0.10F) * cdMult
                    Dim count As Integer = 1 + (stoneLv \ 2)
                    Dim dmg As Integer = CInt(Math.Round((18.0F + CSng(stoneLv - 1) * 6.0F) * dmgMult))
                    For i As Integer = 0 To count - 1
                        Dim offset As Single = (CSng(i) - CSng(count - 1) / 2.0F) * 0.26F
                        Dim ang As Single = baseAngle + offset
                        _projectiles.Add(New ProjectileEntity() With {
                            .Kind = ProjectileKind.HomingSpear,
                            .SourceKey = GameKeys.WeaponFiveStones,
                            .VisualTag = "stone",
                            .X = _partner.X,
                            .Y = _partner.Y,
                            .VelX = MathF.Cos(ang) * 430.0F,
                            .VelY = MathF.Sin(ang) * 430.0F,
                            .Angle = ang,
                            .Radius = 8.5F,
                            .Length = 18.0F,
                            .Damage = dmg,
                            .PierceLeft = 1,
                            .Life = 2.2F,
                            .MaxLife = 2.2F,
                            .HomingSpeed = 5.8F,
                            .KnockbackForce = 75.0F,
                            .ColorPrimary = Color.FromArgb(164, 170, 182),
                            .ColorSecondary = Color.FromArgb(228, 234, 244)
                        })
                    Next
                    SoundManager.PlayWeaponShot(False)
                End If
            End If
        End If

        ' 7. Age of Babylon / Enuma Elish
        Dim babLv As Integer = GetWeaponLevel(GameKeys.WeaponAgeOfBabylon)
        Dim hasEa As Boolean = _player.Evolutions.Contains(GameKeys.EvoEnumaElish)
        If babLv > 0 OrElse hasEa Then
            _babylonTimer -= dt
            If _babylonTimer <= 0.0F Then
                If hasEa Then
                    Dim target As EnemyEntity = FindNearestEnemy(_player.X, _player.Y, 680.0F, True)
                    Dim angle As Single = If(target IsNot Nothing, MathF.Atan2(target.Y - _player.Y, target.X - _player.X), _player.AimAngle)
                    _babylonTimer = 1.72F * cdMult
                    Dim beamLength As Single = 660.0F * areaMult
                    Dim beamWidth As Single = 62.0F * areaMult
                    _projectiles.Add(New ProjectileEntity() With {
                        .Kind = ProjectileKind.VictoryBeam,
                        .SourceKey = GameKeys.EvoEnumaElish,
                        .VisualTag = "enuma",
                        .X = _player.X,
                        .Y = _player.Y,
                        .Angle = angle,
                        .Length = beamLength,
                        .Width = beamWidth,
                        .Damage = CInt(Math.Round(132.0F * dmgMult)),
                        .Life = 0.42F,
                        .MaxLife = 0.42F,
                        .KnockbackForce = 185.0F,
                        .IsEvolvedProjectile = True,
                        .ColorPrimary = Color.FromArgb(245, 58, 72),
                        .ColorSecondary = Color.FromArgb(255, 224, 108)
                    })
                    TriggerScreenShake(0.20F, 6.0F)
                    AddShockwave(_player.X, _player.Y, 140.0F, 0.34F, Color.FromArgb(245, 68, 82))
                    For sIdx As Integer = 1 To 5
                        Dim distS As Single = CSng(sIdx) * 95.0F
                        SpawnStarParticles(_player.X + MathF.Cos(angle) * distS, _player.Y + MathF.Sin(angle) * distS, 4, If(sIdx Mod 2 = 0, Color.FromArgb(255, 224, 108), Color.FromArgb(255, 78, 92)), 215.0F, 8.0F)
                    Next
                    SoundManager.PlayWeaponBeam()
                Else
                    Dim targets As List(Of EnemyEntity) = FindNearestEnemies(_partner.X, _partner.Y, 600.0F, 2 + (babLv \ 2))
                    If targets.Count > 0 Then
                        _babylonTimer = (0.92F - CSng(babLv - 1) * 0.10F) * cdMult
                        Dim dmg As Integer = CInt(Math.Round((18.0F + CSng(babLv - 1) * 6.0F) * dmgMult))
                        Dim pierce As Integer = If(babLv >= 4, 2, 1)
                        AddShockwave(_partner.X, _partner.Y, 46.0F, 0.22F, Color.FromArgb(255, 215, 78))
                        SpawnStarParticles(_partner.X, _partner.Y, 6, Color.FromArgb(255, 228, 105), 145.0F, 6.5F)
                        SoundManager.PlayWeaponShot(False)
                        For Each t As EnemyEntity In targets
                            Dim ang As Single = MathF.Atan2(t.Y - _partner.Y, t.X - _partner.X)
                            _projectiles.Add(New ProjectileEntity() With {
                                .Kind = ProjectileKind.VolleyBolt,
                                .SourceKey = GameKeys.WeaponAgeOfBabylon,
                                .X = _partner.X,
                                .Y = _partner.Y,
                                .VelX = MathF.Cos(ang) * 590.0F,
                                .VelY = MathF.Sin(ang) * 590.0F,
                                .Angle = ang,
                                .Radius = 7.5F,
                                .Damage = dmg,
                                .PierceLeft = pierce,
                                .Life = 1.7F,
                                .MaxLife = 1.7F,
                                .KnockbackForce = 55.0F,
                                .ColorPrimary = Color.FromArgb(255, 206, 68),
                                .ColorSecondary = Color.FromArgb(255, 248, 202)
                            })
                        Next
                    Else
                        _babylonTimer = 0.12F
                    End If
                End If
            End If
        End If

        ' 8. Excalibur / Unnamed Victory Sword (Crossed Twin Beams)
        Dim exLv As Integer = GetWeaponLevel(GameKeys.WeaponExcalibur)
        Dim hasSecret As Boolean = _player.Evolutions.Contains(GameKeys.EvoSecretCalibur)
        If exLv > 0 OrElse hasSecret Then
            _excaliburTimer -= dt
            If _excaliburTimer <= 0.0F Then
                Dim target As EnemyEntity = FindNearestEnemy(_player.X, _player.Y, If(hasSecret, 640.0F, 340.0F), False)
                Dim angle As Single = If(target IsNot Nothing,
                    MathF.Atan2(target.Y - _player.Y, target.X - _player.X),
                    _player.AimAngle)
                If hasSecret Then
                    _excaliburTimer = 1.55F * cdMult
                    Dim beamLength As Single = 580.0F * areaMult
                    Dim beamWidth As Single = 42.0F * areaMult
                    Dim beamDmg As Integer = CInt(Math.Round(86.0F * dmgMult))
                    For idxB As Integer = 0 To 1
                        Dim ang As Single = angle + If(idxB = 0, -0.17F, 0.17F)
                        _projectiles.Add(New ProjectileEntity() With {
                            .Kind = ProjectileKind.VictoryBeam,
                            .SourceKey = GameKeys.EvoSecretCalibur,
                            .VisualTag = "secret_calibur",
                            .X = _player.X,
                            .Y = _player.Y,
                            .Angle = ang,
                            .Length = beamLength,
                            .Width = beamWidth,
                            .Damage = beamDmg,
                            .Life = 0.36F,
                            .MaxLife = 0.36F,
                            .KnockbackForce = 145.0F,
                            .IsEvolvedProjectile = True,
                            .ColorPrimary = If(idxB = 0, Color.FromArgb(95, 198, 255), Color.FromArgb(168, 86, 232)),
                            .ColorSecondary = If(idxB = 0, Color.FromArgb(255, 246, 175), Color.FromArgb(245, 206, 255))
                        })
                        SpawnStarParticles(_player.X + MathF.Cos(ang) * 165.0F, _player.Y + MathF.Sin(ang) * 165.0F, 6, If(idxB = 0, Color.FromArgb(120, 218, 255), Color.FromArgb(215, 138, 255)), 185.0F, 7.6F)
                    Next
                    TriggerScreenShake(0.16F, 4.5F)
                    AddShockwave(_player.X, _player.Y, 105.0F, 0.30F, Color.FromArgb(255, 232, 118))
                    SpawnStarParticles(_player.X + MathF.Cos(angle) * 32.0F, _player.Y + MathF.Sin(angle) * 32.0F, 12, Color.FromArgb(255, 236, 128), 220.0F, 8.0F)
                    SoundManager.PlayWeaponBeam()
                Else
                    _excaliburTimer = (1.25F - CSng(exLv - 1) * 0.10F) * cdMult
                    Dim slashRadius As Single = (74.0F + CSng(exLv - 1) * 9.0F) * areaMult
                    Dim slashDamage As Integer = CInt(Math.Round((28.0F + CSng(exLv - 1) * 10.0F) * dmgMult))
                    _projectiles.Add(New ProjectileEntity() With {
                        .Kind = ProjectileKind.SlashArc,
                        .SourceKey = GameKeys.WeaponExcalibur,
                        .X = _player.X,
                        .Y = _player.Y,
                        .Angle = angle,
                        .Radius = slashRadius,
                        .Damage = slashDamage,
                        .Life = 0.24F,
                        .MaxLife = 0.24F,
                        .KnockbackForce = 105.0F,
                        .ColorPrimary = Color.FromArgb(248, 206, 78),
                        .ColorSecondary = Color.FromArgb(255, 248, 198)
                    })
                    SpawnStarParticles(_player.X + MathF.Cos(angle) * (slashRadius * 0.65F), _player.Y + MathF.Sin(angle) * (slashRadius * 0.65F), 6, Color.FromArgb(255, 224, 96), 155.0F, 6.8F)
                    SoundManager.PlayWeaponSlash(False)
                    If exLv >= 5 Then
                        _projectiles.Add(New ProjectileEntity() With {
                            .Kind = ProjectileKind.SlashArc,
                            .SourceKey = GameKeys.WeaponExcalibur,
                            .X = _player.X,
                            .Y = _player.Y,
                            .Angle = angle + MathF.PI,
                            .Radius = slashRadius,
                            .Damage = slashDamage,
                            .Life = 0.24F,
                            .MaxLife = 0.24F,
                            .KnockbackForce = 105.0F,
                            .ColorPrimary = Color.FromArgb(248, 206, 78),
                            .ColorSecondary = Color.FromArgb(255, 248, 198)
                        })
                    End If
                End If
            End If
        End If

        ' 9. Gae Bolg / Creed Coinhen (Anti-Boss Crimson Lance)
        Dim gbLv As Integer = GetWeaponLevel(GameKeys.WeaponGaeBolg)
        Dim hasCreed As Boolean = _player.Evolutions.Contains(GameKeys.EvoCurruidCoinhen)
        If gbLv > 0 OrElse hasCreed Then
            _gaeBolgTimer -= dt
            If _gaeBolgTimer <= 0.0F Then
                Dim target As EnemyEntity = FindNearestEnemy(_player.X, _player.Y, 740.0F, True)
                If target IsNot Nothing Then
                    Dim baseAng As Single = MathF.Atan2(target.Y - _player.Y, target.X - _player.X)
                    If hasCreed Then
                        _gaeBolgTimer = 0.80F * cdMult
                        Dim dmg As Integer = CInt(Math.Round(78.0F * dmgMult))
                        For Each spread As Single In New Single() {-0.10F, 0.0F, 0.10F}
                            Dim ang As Single = baseAng + spread
                            _projectiles.Add(New ProjectileEntity() With {
                                .Kind = ProjectileKind.CrimsonPiercer,
                                .SourceKey = GameKeys.EvoCurruidCoinhen,
                                .X = _player.X,
                                .Y = _player.Y,
                                .VelX = MathF.Cos(ang) * 860.0F,
                                .VelY = MathF.Sin(ang) * 860.0F,
                                .Angle = ang,
                                .Radius = 12.0F,
                                .Length = 38.0F,
                                .Damage = dmg,
                                .PierceLeft = 7,
                                .Life = 2.0F,
                                .MaxLife = 2.0F,
                                .HomingSpeed = 6.5F,
                                .PrioritizeBoss = True,
                                .KnockbackForce = 150.0F,
                                .IsEvolvedProjectile = True,
                                .ColorPrimary = Color.FromArgb(238, 42, 68),
                                .ColorSecondary = Color.FromArgb(255, 224, 152)
                            })
                        Next
                        AddShockwave(_player.X, _player.Y, 78.0F, 0.24F, Color.FromArgb(238, 48, 72))
                        SpawnStarParticles(_player.X + MathF.Cos(baseAng) * 24.0F, _player.Y + MathF.Sin(baseAng) * 24.0F, 10, Color.FromArgb(255, 86, 105), 195.0F, 7.6F)
                        SoundManager.PlayWeaponShot(True)
                    Else
                        _gaeBolgTimer = (1.38F - CSng(gbLv - 1) * 0.11F) * cdMult
                        Dim count As Integer = 1 + (gbLv \ 4)
                        Dim dmg As Integer = CInt(Math.Round((32.0F + CSng(gbLv - 1) * 10.0F) * dmgMult))
                        Dim pierce As Integer = 2 + (gbLv \ 2)
                        For i As Integer = 0 To count - 1
                            Dim spread As Single = (CSng(i) - CSng(count - 1) / 2.0F) * 0.10F
                            Dim ang As Single = baseAng + spread
                            _projectiles.Add(New ProjectileEntity() With {
                                .Kind = ProjectileKind.RailgunBullet,
                                .SourceKey = GameKeys.WeaponGaeBolg,
                                .X = _player.X,
                                .Y = _player.Y,
                                .VelX = MathF.Cos(ang) * 820.0F,
                                .VelY = MathF.Sin(ang) * 820.0F,
                                .Angle = ang,
                                .Radius = 9.5F,
                                .Length = 34.0F,
                                .Damage = dmg,
                                .PierceLeft = pierce,
                                .Life = 1.45F,
                                .MaxLife = 1.45F,
                                .PrioritizeBoss = True,
                                .KnockbackForce = 115.0F,
                                .ColorPrimary = Color.FromArgb(228, 48, 68),
                                .ColorSecondary = Color.FromArgb(255, 206, 206)
                            })
                        Next
                        SpawnStarParticles(_player.X + MathF.Cos(baseAng) * 22.0F, _player.Y + MathF.Sin(baseAng) * 22.0F, 5, Color.FromArgb(255, 88, 105), 150.0F, 6.5F)
                        SoundManager.PlayWeaponShot(False)
                    End If
                Else
                    _gaeBolgTimer = 0.16F
                End If
            End If
        End If

        ' 10. Fire Dragon Fan / Lingerie Pillow Fight
        Dim fanLv As Integer = GetWeaponLevel(GameKeys.WeaponFireDragonFan)
        Dim hasPillow As Boolean = _player.Evolutions.Contains(GameKeys.EvoPillowFight)
        If fanLv > 0 OrElse hasPillow Then
            _fanTimer -= dt
            If _fanTimer <= 0.0F Then
                Dim target As EnemyEntity = FindNearestEnemy(_player.X, _player.Y, 540.0F, False)
                Dim baseAng As Single = If(target IsNot Nothing, MathF.Atan2(target.Y - _player.Y, target.X - _player.X), _player.AimAngle)
                If hasPillow Then
                    _fanTimer = 0.62F * cdMult
                    Dim dmg As Integer = CInt(Math.Round(54.0F * dmgMult))
                    For i As Integer = 0 To 3
                        Dim ang As Single = baseAng + (CSng(i) - 1.5F) * 0.36F + CSng(_rng.NextDouble() - 0.5) * 0.16F
                        Dim isYes As Boolean = (i Mod 2 = 0)
                        _projectiles.Add(New ProjectileEntity() With {
                            .Kind = ProjectileKind.BoomerangBlade,
                            .SourceKey = GameKeys.EvoPillowFight,
                            .VisualTag = If(isYes, "pillow_yes", "pillow_no"),
                            .X = _player.X,
                            .Y = _player.Y,
                            .VelX = MathF.Cos(ang) * 470.0F,
                            .VelY = MathF.Sin(ang) * 470.0F,
                            .Angle = ang,
                            .Radius = 17.0F * areaMult,
                            .Length = 26.0F,
                            .Damage = dmg,
                            .PierceLeft = 1,
                            .Life = 1.35F,
                            .MaxLife = 1.35F,
                            .ExplodeOnHit = True,
                            .ExplosionRadius = 86.0F * areaMult,
                            .KnockbackForce = 215.0F,
                            .IsEvolvedProjectile = True,
                            .ColorPrimary = If(isYes, Color.FromArgb(248, 148, 188), Color.FromArgb(128, 208, 255)),
                            .ColorSecondary = If(isYes, Color.FromArgb(218, 46, 98), Color.FromArgb(36, 118, 206))
                        })
                    Next
                    SpawnStarParticles(_player.X, _player.Y, 6, Color.FromArgb(255, 165, 208), 165.0F, 7.2F)
                    SpawnStarParticles(_player.X, _player.Y, 6, Color.FromArgb(135, 218, 255), 165.0F, 7.2F)
                    SoundManager.PlayWeaponShot(True)
                Else
                    _fanTimer = (1.18F - CSng(fanLv - 1) * 0.09F) * cdMult
                    Dim count As Integer = 3 + (fanLv \ 2)
                    Dim dmg As Integer = CInt(Math.Round((16.0F + CSng(fanLv - 1) * 5.0F) * dmgMult))
                    For i As Integer = 0 To count - 1
                        Dim spread As Single = (CSng(i) - CSng(count - 1) / 2.0F) * 0.22F
                        Dim ang As Single = baseAng + spread
                        _projectiles.Add(New ProjectileEntity() With {
                            .Kind = ProjectileKind.GunBullet,
                            .SourceKey = GameKeys.WeaponFireDragonFan,
                            .VisualTag = "fan",
                            .X = _player.X,
                            .Y = _player.Y,
                            .VelX = MathF.Cos(ang) * 520.0F,
                            .VelY = MathF.Sin(ang) * 520.0F,
                            .Angle = ang,
                            .Radius = 10.5F * areaMult,
                            .Length = 22.0F,
                            .Damage = dmg,
                            .PierceLeft = 2,
                            .Life = 0.85F,
                            .MaxLife = 0.85F,
                            .KnockbackForce = 110.0F,
                            .ColorPrimary = Color.FromArgb(255, 112, 42),
                            .ColorSecondary = Color.FromArgb(255, 228, 92)
                        })
                    Next
                    SpawnStarParticles(_player.X + MathF.Cos(baseAng) * 20.0F, _player.Y + MathF.Sin(baseAng) * 20.0F, 6, Color.FromArgb(255, 152, 62), 160.0F, 6.8F)
                    SoundManager.PlayWeaponShot(False)
                End If
            End If
        End If
    End Sub

    Private Sub GetManaOrbParams(ByRef orbCount As Integer, ByRef orbitRadius As Single, ByRef orbSpeed As Single, ByRef orbSize As Single, ByRef damage As Integer, ByRef rehitCooldown As Single, ByRef knockback As Single, dmgMult As Single, areaMult As Single)
        Dim hasRamesseum As Boolean = _player.Evolutions.Contains(GameKeys.EvoRamesseum)
        Dim lv As Integer = GetWeaponLevel(GameKeys.WeaponMedjed)

        If hasRamesseum Then
            orbCount = 8
            orbitRadius = 148.0F * areaMult
            orbSpeed = 5.4F
            orbSize = 16.0F
            damage = CInt(Math.Round(46.0F * dmgMult))
            rehitCooldown = 0.22F
            knockback = 145.0F
        ElseIf lv > 0 Then
            orbCount = 1 + lv
            orbitRadius = (88.0F + CSng(lv - 1) * 8.0F) * areaMult
            orbSpeed = 2.8F + CSng(lv - 1) * 0.35F
            orbSize = 13.0F + CSng(lv)
            damage = CInt(Math.Round((15.0F + CSng(lv - 1) * 6.0F) * dmgMult))
            rehitCooldown = 0.40F
            knockback = 65.0F
        Else
            orbCount = 0
        End If
    End Sub

    Private Sub UpdateManaOrbs(dt As Single, dmgMult As Single, areaMult As Single)
        If _orbHitCooldowns.Count > 0 Then
            Dim keys As New List(Of Integer)(_orbHitCooldowns.Keys)
            For Each id As Integer In keys
                Dim remaining As Single = _orbHitCooldowns(id) - dt
                If remaining <= 0.0F Then
                    _orbHitCooldowns.Remove(id)
                Else
                    _orbHitCooldowns(id) = remaining
                End If
            Next
        End If

        Dim orbCount As Integer
        Dim orbitRadius As Single
        Dim orbSpeed As Single
        Dim orbSize As Single
        Dim damage As Integer
        Dim rehitCd As Single
        Dim knockback As Single
        GetManaOrbParams(orbCount, orbitRadius, orbSpeed, orbSize, damage, rehitCd, knockback, dmgMult, areaMult)

        If orbCount <= 0 Then
            Return
        End If

        _manaOrbAngle += orbSpeed * dt
        If _manaOrbAngle > MathF.PI * 2.0F Then
            _manaOrbAngle -= MathF.PI * 2.0F
        End If

        For orbIndex As Integer = 0 To orbCount - 1
            Dim ang As Single = _manaOrbAngle + CSng(orbIndex) * (MathF.PI * 2.0F / CSng(orbCount))
            Dim ox As Single = _player.X + MathF.Cos(ang) * orbitRadius
            Dim oy As Single = _player.Y + MathF.Sin(ang) * orbitRadius

            For eIdx As Integer = _enemies.Count - 1 To 0 Step -1
                Dim enemy As EnemyEntity = _enemies(eIdx)
                If _orbHitCooldowns.ContainsKey(enemy.Id) Then
                    Continue For
                End If

                Dim dx As Single = enemy.X - ox
                Dim dy As Single = enemy.Y - oy
                Dim hitDist As Single = orbSize + enemy.Radius
                If dx * dx + dy * dy <= hitDist * hitDist Then
                    _orbHitCooldowns(enemy.Id) = rehitCd
                    Dim kbDirX As Single = enemy.X - _player.X
                    Dim kbDirY As Single = enemy.Y - _player.Y
                    Dim kbLen As Single = MathF.Sqrt(kbDirX * kbDirX + kbDirY * kbDirY)
                    If kbLen > 0.001F Then
                        kbDirX /= kbLen
                        kbDirY /= kbLen
                    End If
                    DamageEnemy(enemy, eIdx, damage, kbDirX * knockback, kbDirY * knockback, _player.Evolutions.Contains(GameKeys.EvoRamesseum), If(_player.Evolutions.Contains(GameKeys.EvoRamesseum), GameKeys.EvoRamesseum, GameKeys.WeaponMedjed))
                    If enemy.Kind <> EnemyKind.Boss Then
                        enemy.FreezeTimer = Math.Max(enemy.FreezeTimer, 0.70F)
                    End If
                End If
            Next

            For dIdx As Integer = _destructibles.Count - 1 To 0 Step -1
                Dim obj As DestructibleObjectEntity = _destructibles(dIdx)
                If _orbHitCooldowns.ContainsKey(obj.Id) Then
                    Continue For
                End If
                Dim dx As Single = obj.X - ox
                Dim dy As Single = obj.Y - oy
                Dim hitDist As Single = orbSize + obj.Radius
                If dx * dx + dy * dy <= hitDist * hitDist Then
                    _orbHitCooldowns(obj.Id) = rehitCd
                    DamageDestructible(obj, dIdx, damage)
                End If
            Next
        Next
    End Sub

    Private Sub UpdateProjectiles(dt As Single)
        Dim emitTrail As Boolean = False
        _projTrailTimer -= dt
        If _projTrailTimer <= 0.0F Then
            _projTrailTimer = 0.048F
            emitTrail = True
        End If

        For pIdx As Integer = _projectiles.Count - 1 To 0 Step -1
            Dim proj As ProjectileEntity = _projectiles(pIdx)
            proj.Life -= dt
            If proj.Life <= 0.0F Then
                _projectiles.RemoveAt(pIdx)
                Continue For
            End If

            If emitTrail AndAlso _particles.Count < MaxParticles AndAlso (proj.IsEvolvedProjectile OrElse String.Equals(proj.VisualTag, "fan", StringComparison.Ordinal)) Then
                Dim trailCol As Color = If(proj.Kind = ProjectileKind.CrimsonPiercer, Color.FromArgb(255, 92, 112), proj.ColorPrimary)
                If proj.Kind = ProjectileKind.BoomerangBlade OrElse proj.Kind = ProjectileKind.HomingSpear OrElse proj.Kind = ProjectileKind.CrimsonPiercer OrElse String.Equals(proj.VisualTag, "fan", StringComparison.Ordinal) Then
                    _particles.Add(New ParticleEntity() With {
                        .X = proj.X + CSng(_rng.Next(-5, 6)),
                        .Y = proj.Y + CSng(_rng.Next(-5, 6)),
                        .VelX = -proj.VelX * 0.08F,
                        .VelY = -proj.VelY * 0.08F,
                        .Size = If(proj.IsEvolvedProjectile, 6.6F, 5.0F),
                        .Color = trailCol,
                        .Life = 0.20F,
                        .MaxLife = 0.20F,
                        .Shape = ParticleShape.Star
                    })
                End If
            End If

            Select Case proj.Kind
                Case ProjectileKind.SlashArc
                    proj.X = _player.X
                    proj.Y = _player.Y
                    CheckSlashHits(proj)

                Case ProjectileKind.VictoryBeam
                    CheckBeamHits(proj)

                Case ProjectileKind.NovaRing
                    proj.X = _player.X
                    proj.Y = _player.Y
                    CheckNovaHits(proj)

                Case ProjectileKind.LightningArc
                    ' Visual bolt only; damage applied cleanly on strike

                Case ProjectileKind.BoomerangBlade
                    proj.SpinAngle += dt * 16.0F
                    If Not proj.ReturnPhase AndAlso proj.Life <= proj.MaxLife * 0.56F Then
                        proj.ReturnPhase = True
                        proj.HitEnemyIds.Clear()
                    End If
                    If proj.ReturnPhase Then
                        Dim toPlayerX As Single = _player.X - proj.X
                        Dim toPlayerY As Single = _player.Y - proj.Y
                        Dim distP As Single = MathF.Sqrt(toPlayerX * toPlayerX + toPlayerY * toPlayerY)
                        If distP < 24.0F Then
                            _projectiles.RemoveAt(pIdx)
                            Continue For
                        End If
                        Dim retSpd As Single = If(proj.IsEvolvedProjectile, 620.0F, 540.0F)
                        proj.VelX = (toPlayerX / distP) * retSpd
                        proj.VelY = (toPlayerY / distP) * retSpd
                        proj.Angle = MathF.Atan2(proj.VelY, proj.VelX)
                    End If
                    proj.X += proj.VelX * dt
                    proj.Y += proj.VelY * dt
                    CheckLinearProjectileHits(proj, pIdx)

                Case ProjectileKind.HomingSpear, ProjectileKind.CrimsonPiercer
                    Dim target As EnemyEntity = FindNearestEnemy(proj.X, proj.Y, 720.0F, proj.PrioritizeBoss, proj.HitEnemyIds)
                    If target IsNot Nothing Then
                        Dim desiredAngle As Single = MathF.Atan2(target.Y - proj.Y, target.X - proj.X)
                        Dim angleDiff As Single = WrapAngle(desiredAngle - proj.Angle)
                        Dim maxTurn As Single = proj.HomingSpeed * dt
                        proj.Angle += Math.Clamp(angleDiff, -maxTurn, maxTurn)
                        Dim speed As Single = MathF.Sqrt(proj.VelX * proj.VelX + proj.VelY * proj.VelY)
                        proj.VelX = MathF.Cos(proj.Angle) * speed
                        proj.VelY = MathF.Sin(proj.Angle) * speed
                    End If
                    proj.X += proj.VelX * dt
                    proj.Y += proj.VelY * dt
                    CheckLinearProjectileHits(proj, pIdx)

                Case Else
                    proj.X += proj.VelX * dt
                    proj.Y += proj.VelY * dt
                    CheckLinearProjectileHits(proj, pIdx)
            End Select
        Next
    End Sub

    Private Function WrapAngle(angle As Single) As Single
        Dim a As Single = angle
        While a > MathF.PI
            a -= MathF.PI * 2.0F
        End While
        While a < -MathF.PI
            a += MathF.PI * 2.0F
        End While
        Return a
    End Function

    Private Sub CheckSlashHits(proj As ProjectileEntity)
        For eIdx As Integer = _enemies.Count - 1 To 0 Step -1
            Dim enemy As EnemyEntity = _enemies(eIdx)
            If proj.HitEnemyIds.Contains(enemy.Id) Then
                Continue For
            End If

            Dim dx As Single = enemy.X - proj.X
            Dim dy As Single = enemy.Y - proj.Y
            Dim distSq As Single = dx * dx + dy * dy
            Dim maxDist As Single = proj.Radius + enemy.Radius
            If distSq <= maxDist * maxDist Then
                Dim enemyAngle As Single = MathF.Atan2(dy, dx)
                If MathF.Abs(WrapAngle(enemyAngle - proj.Angle)) <= 1.32F Then
                    proj.HitEnemyIds.Add(enemy.Id)
                    Dim dist As Single = MathF.Sqrt(Math.Max(0.001F, distSq))
                    Dim srcName As String = If(Not String.IsNullOrEmpty(proj.SourceKey), proj.SourceKey, GetSourceNameForProjectile(proj.Kind))
                    DamageEnemy(enemy, eIdx, proj.Damage, (dx / dist) * proj.KnockbackForce, (dy / dist) * proj.KnockbackForce, proj.IsEvolvedProjectile, srcName)
                End If
            End If
        Next

        For dIdx As Integer = _destructibles.Count - 1 To 0 Step -1
            Dim obj As DestructibleObjectEntity = _destructibles(dIdx)
            If proj.HitEnemyIds.Contains(obj.Id) Then
                Continue For
            End If
            Dim dx As Single = obj.X - proj.X
            Dim dy As Single = obj.Y - proj.Y
            Dim maxDist As Single = proj.Radius + obj.Radius
            If dx * dx + dy * dy <= maxDist * maxDist Then
                If MathF.Abs(WrapAngle(MathF.Atan2(dy, dx) - proj.Angle)) <= 1.32F Then
                    proj.HitEnemyIds.Add(obj.Id)
                    DamageDestructible(obj, dIdx, proj.Damage)
                End If
            End If
        Next
    End Sub

    Private Sub CheckBeamHits(proj As ProjectileEntity)
        Dim x1 As Single = proj.X
        Dim y1 As Single = proj.Y
        Dim x2 As Single = proj.X + MathF.Cos(proj.Angle) * proj.Length
        Dim y2 As Single = proj.Y + MathF.Sin(proj.Angle) * proj.Length
        Dim halfWidth As Single = proj.Width * 0.5F

        For eIdx As Integer = _enemies.Count - 1 To 0 Step -1
            Dim enemy As EnemyEntity = _enemies(eIdx)
            If proj.HitEnemyIds.Contains(enemy.Id) Then
                Continue For
            End If

            Dim dist As Single = PointToSegmentDistance(enemy.X, enemy.Y, x1, y1, x2, y2)
            If dist <= halfWidth + enemy.Radius Then
                proj.HitEnemyIds.Add(enemy.Id)
                Dim srcName As String = If(Not String.IsNullOrEmpty(proj.SourceKey), proj.SourceKey, GetSourceNameForProjectile(proj.Kind))
                DamageEnemy(enemy, eIdx, proj.Damage, MathF.Cos(proj.Angle) * proj.KnockbackForce, MathF.Sin(proj.Angle) * proj.KnockbackForce, True, srcName)
            End If
        Next

        For dIdx As Integer = _destructibles.Count - 1 To 0 Step -1
            Dim obj As DestructibleObjectEntity = _destructibles(dIdx)
            If proj.HitEnemyIds.Contains(obj.Id) Then
                Continue For
            End If
            If PointToSegmentDistance(obj.X, obj.Y, x1, y1, x2, y2) <= halfWidth + obj.Radius Then
                proj.HitEnemyIds.Add(obj.Id)
                DamageDestructible(obj, dIdx, proj.Damage)
            End If
        Next
    End Sub

    Private Function PointToSegmentDistance(px As Single, py As Single, x1 As Single, y1 As Single, x2 As Single, y2 As Single) As Single
        Dim dx As Single = x2 - x1
        Dim dy As Single = y2 - y1
        Dim lenSq As Single = dx * dx + dy * dy
        If lenSq <= 0.0001F Then
            Return MathF.Sqrt((px - x1) * (px - x1) + (py - y1) * (py - y1))
        End If
        Dim t As Single = Math.Clamp(((px - x1) * dx + (py - y1) * dy) / lenSq, 0.0F, 1.0F)
        Dim projX As Single = x1 + t * dx
        Dim projY As Single = y1 + t * dy
        Return MathF.Sqrt((px - projX) * (px - projX) + (py - projY) * (py - projY))
    End Function

    Private Sub CheckNovaHits(proj As ProjectileEntity)
        Dim progress As Single = Math.Clamp(1.0F - (proj.Life / proj.MaxLife), 0.0F, 1.0F)
        Dim currentRadius As Single = proj.Length * progress

        For eIdx As Integer = _enemies.Count - 1 To 0 Step -1
            Dim enemy As EnemyEntity = _enemies(eIdx)
            If proj.HitEnemyIds.Contains(enemy.Id) Then
                Continue For
            End If

            Dim dx As Single = enemy.X - proj.X
            Dim dy As Single = enemy.Y - proj.Y
            Dim distSq As Single = dx * dx + dy * dy
            Dim hitDist As Single = currentRadius + enemy.Radius
            If distSq <= hitDist * hitDist Then
                proj.HitEnemyIds.Add(enemy.Id)
                Dim dist As Single = MathF.Sqrt(Math.Max(0.001F, distSq))
                Dim srcName As String = If(Not String.IsNullOrEmpty(proj.SourceKey), proj.SourceKey, GetSourceNameForProjectile(proj.Kind))
                DamageEnemy(enemy, eIdx, proj.Damage, (dx / dist) * proj.KnockbackForce, (dy / dist) * proj.KnockbackForce, proj.KnockbackForce > 200.0F, srcName)
                If enemy.Kind <> EnemyKind.Boss Then
                    enemy.FreezeTimer = Math.Max(enemy.FreezeTimer, 0.70F)
                End If
            End If
        Next

        For dIdx As Integer = _destructibles.Count - 1 To 0 Step -1
            Dim obj As DestructibleObjectEntity = _destructibles(dIdx)
            If proj.HitEnemyIds.Contains(obj.Id) Then
                Continue For
            End If
            Dim dx As Single = obj.X - proj.X
            Dim dy As Single = obj.Y - proj.Y
            Dim hitDist As Single = currentRadius + obj.Radius
            If dx * dx + dy * dy <= hitDist * hitDist Then
                proj.HitEnemyIds.Add(obj.Id)
                DamageDestructible(obj, dIdx, proj.Damage)
            End If
        Next
    End Sub

    Private Sub CheckLinearProjectileHits(proj As ProjectileEntity, projIndex As Integer)
        For dIdx As Integer = _destructibles.Count - 1 To 0 Step -1
            Dim obj As DestructibleObjectEntity = _destructibles(dIdx)
            If proj.HitEnemyIds.Contains(obj.Id) Then
                Continue For
            End If
            Dim dx As Single = obj.X - proj.X
            Dim dy As Single = obj.Y - proj.Y
            Dim hitDist As Single = proj.Radius + obj.Radius
            If dx * dx + dy * dy <= hitDist * hitDist Then
                proj.HitEnemyIds.Add(obj.Id)
                DamageDestructible(obj, dIdx, proj.Damage)
            End If
        Next

        For eIdx As Integer = _enemies.Count - 1 To 0 Step -1
            Dim enemy As EnemyEntity = _enemies(eIdx)
            If proj.HitEnemyIds.Contains(enemy.Id) Then
                Continue For
            End If

            Dim dx As Single = enemy.X - proj.X
            Dim dy As Single = enemy.Y - proj.Y
            Dim hitDist As Single = proj.Radius + enemy.Radius
            If dx * dx + dy * dy <= hitDist * hitDist Then
                proj.HitEnemyIds.Add(enemy.Id)
                Dim kbX As Single = MathF.Cos(proj.Angle) * proj.KnockbackForce
                Dim kbY As Single = MathF.Sin(proj.Angle) * proj.KnockbackForce
                Dim srcName As String = If(Not String.IsNullOrEmpty(proj.SourceKey), proj.SourceKey, GetSourceNameForProjectile(proj.Kind))
                DamageEnemy(enemy, eIdx, proj.Damage, kbX, kbY, proj.Kind = ProjectileKind.CrimsonPiercer OrElse proj.IsEvolvedProjectile, srcName)

                If proj.ExplodeOnHit AndAlso proj.ExplosionRadius > 0.0F Then
                    TriggerProjectileSplashExplosion(proj.X, proj.Y, proj.ExplosionRadius, CInt(Math.Round(proj.Damage * 0.72F)), enemy.Id, proj.ColorPrimary, srcName)
                    _projectiles.RemoveAt(projIndex)
                    Return
                End If

                proj.PierceLeft -= 1
                If proj.PierceLeft <= 0 Then
                    _projectiles.RemoveAt(projIndex)
                    Return
                End If
            End If
        Next
    End Sub

    Private Sub TriggerProjectileSplashExplosion(exX As Single, exY As Single, radius As Single, splashDmg As Integer, directHitId As Integer, flashColor As Color, sourceName As String)
        AddShockwave(exX, exY, radius, 0.30F, flashColor)
        AddShockwave(exX, exY, radius * 0.62F, 0.22F, Color.FromArgb(255, 248, 215))
        SpawnStarParticles(exX, exY, 12, flashColor, 225.0F, 8.2F)
        SpawnParticles(exX, exY, 8, Color.White, 165.0F)
        SoundManager.PlayWeaponExplosion()

        Dim rSq As Single = radius * radius
        Dim splashTargets As New List(Of EnemyEntity)()
        For Each candidate As EnemyEntity In _enemies
            If candidate.Id = directHitId Then
                Continue For
            End If
            Dim dx As Single = candidate.X - exX
            Dim dy As Single = candidate.Y - exY
            Dim effR As Single = radius + candidate.Radius
            If dx * dx + dy * dy <= effR * effR Then
                splashTargets.Add(candidate)
            End If
        Next

        For Each st As EnemyEntity In splashTargets
            If _gameState <> GameState.Playing Then
                Exit For
            End If
            Dim idx As Integer = _enemies.IndexOf(st)
            If idx >= 0 Then
                Dim dx As Single = st.X - exX
                Dim dy As Single = st.Y - exY
                Dim d As Single = MathF.Max(1.0F, MathF.Sqrt(dx * dx + dy * dy))
                DamageEnemy(st, idx, splashDmg, (dx / d) * 140.0F, (dy / d) * 140.0F, False, sourceName)
            End If
        Next
    End Sub

    Private Sub AddDamageText(x As Single, y As Single, text As String, color As Color, isBig As Boolean, Optional life As Single = 0.65F)
        If _damageTexts.Count >= MaxDamageTexts Then
            _damageTexts.RemoveAt(0)
        End If
        _damageTexts.Add(New DamageTextEntity() With {
            .X = x,
            .Y = y,
            .Text = text,
            .Color = color,
            .IsCritOrBig = isBig,
            .Life = life,
            .MaxLife = life
        })
    End Sub

    Private Sub AddExpOrb(x As Single, y As Single, value As Integer, isHeal As Boolean)
        If Not isHeal AndAlso _expOrbs.Count >= MaxExpOrbs Then
            For i As Integer = 0 To _expOrbs.Count - 1
                Dim existing As ExpOrbEntity = _expOrbs(i)
                If Not existing.IsHeal AndAlso Not existing.IsMagnetized Then
                    existing.Value += value
                    Return
                End If
            Next
            For i As Integer = 0 To _expOrbs.Count - 1
                Dim existing As ExpOrbEntity = _expOrbs(i)
                If Not existing.IsHeal Then
                    existing.Value += value
                    Return
                End If
            Next
        End If

        _expOrbs.Add(New ExpOrbEntity() With {
            .X = x,
            .Y = y,
            .Value = value,
            .IsHeal = isHeal,
            .BobPhase = CSng(_rng.NextDouble() * 6.28)
        })
    End Sub

    Private Sub AddNpGauge(amount As Single)
        If _player Is Nothing OrElse amount <= 0.0F Then
            Return
        End If
        Dim chaliceLv As Single = CSng(GetPassiveLevel(GameKeys.PassiveChalice))
        Dim gained As Single = amount * (GetCurrentPair().NpGainMult + 0.18F * chaliceLv + 0.12F * CSng(_highScore.MetaNpLevel))
        Dim wasFull As Boolean = (_player.NpGauge >= 100.0F)
        _player.NpGauge = Math.Min(100.0F, _player.NpGauge + gained)
        If Not wasFull AndAlso _player.NpGauge >= 100.0F Then
            ShowFloatingBanner(L("NP 100% READY!  [E / RIGHT CLICK]", "NP 100% SIAP!  [E / KLIK KANAN]"), Color.FromArgb(255, 224, 88), Color.FromArgb(46, 34, 16), 2.1F)
        End If
    End Sub

    Private Sub TryActivateNoblePhantasm()
        If _gameState <> GameState.Playing OrElse _player Is Nothing Then
            Return
        End If
        If _player.NpGauge < 100.0F OrElse _player.NpCutInTimer > 0.0F Then
            Return
        End If

        _player.NpGauge = 0.0F
        _player.NpCutInTimer = _player.NpCutInMax
        _player.InvulnTimer = Math.Max(_player.InvulnTimer, 1.8F)
        _highScore.TotalNpActivations += 1

        Dim pair As MasterServantPairSpec = GetCurrentPair()
        Dim accentCol As Color = pair.AccentColor

        SoundManager.PlayNoblePhantasm()
        TriggerScreenShake(0.55F, 12.0F)

        _bossShockwaves.Add(New BossShockwaveEffect() With {
            .X = _player.X,
            .Y = _player.Y,
            .MaxRadius = 640.0F,
            .Life = 0.62F,
            .MaxLife = 0.62F,
            .Color = accentCol
        })
        _bossShockwaves.Add(New BossShockwaveEffect() With {
            .X = _player.X,
            .Y = _player.Y,
            .MaxRadius = 400.0F,
            .Life = 0.45F,
            .MaxLife = 0.45F,
            .Color = Color.FromArgb(255, 244, 175)
        })
        SpawnDeathParticles(_player.X, _player.Y, True)

        Dim npMult As Single = If(pair.NpKind = PairNpKind.FirstSunXibalba, 1.35F, 1.0F)
        Dim npDmg As Integer = CInt(Math.Round((185.0F + CSng(_player.Level) * 18.0F) * GetDamageMultiplier() * npMult))
        Dim hitRangeSq As Single = 680.0F * 680.0F
        For eIdx As Integer = _enemies.Count - 1 To 0 Step -1
            Dim enemy As EnemyEntity = _enemies(eIdx)
            Dim dx As Single = enemy.X - _player.X
            Dim dy As Single = enemy.Y - _player.Y
            Dim distSq As Single = dx * dx + dy * dy
            If distSq <= hitRangeSq Then
                Dim dist As Single = MathF.Sqrt(Math.Max(1.0F, distSq))
                Dim nx As Single = dx / dist
                Dim ny As Single = dy / dist
                Dim hitDmg As Integer = If(pair.NpKind = PairNpKind.BolverkGram AndAlso enemy.Kind = EnemyKind.Boss, CInt(Math.Round(CSng(npDmg) * 1.6F)), npDmg)
                If pair.NpKind = PairNpKind.ViyViyViy Then
                    enemy.FreezeTimer = Math.Max(enemy.FreezeTimer, If(enemy.Kind = EnemyKind.Boss, 2.2F, 4.5F))
                End If
                DamageEnemy(enemy, eIdx, hitDmg, nx * 280.0F, ny * 280.0F, True, "Noble Phantasm")
                If _gameState <> GameState.Playing Then
                    Exit For
                End If
            End If
        Next

        ' Unique Pair Noble Phantasm Secondary Effects
        If _gameState = GameState.Playing Then
            Select Case pair.NpKind
                Case PairNpKind.LordCamelot
                    Dim healAmt As Integer = Math.Max(20, CInt(Math.Round(CSng(_player.MaxHP) * 0.35F)))
                    _player.HP = Math.Min(_player.MaxHP, _player.HP + healAmt)
                    _player.InvulnTimer = Math.Max(_player.InvulnTimer, 4.0F)
                    ShowFloatingBanner(L("LORD CAMELOT: +35% HP & SHIELD!", "LORD CAMELOT: +35% HP & PERISAI!"), accentCol, Color.FromArgb(20, 32, 62), 2.1F)

                Case PairNpKind.ViyViyViy
                    SpawnParticles(_player.X, _player.Y, 24, Color.FromArgb(148, 236, 255), 260.0F)
                    ShowFloatingBanner(L("VIY VIY VIY: PERMAFROST FREEZE!", "VIY VIY VIY: BEKU PERMAFROST!"), accentCol, Color.FromArgb(16, 38, 62), 2.1F)

                Case PairNpKind.BolverkGram
                    For i As Integer = 0 To 1
                        _projectiles.Add(New ProjectileEntity() With {
                            .Kind = ProjectileKind.SlashArc,
                            .SourceKey = "Noble Phantasm",
                            .X = _player.X,
                            .Y = _player.Y,
                            .Angle = _player.AimAngle + If(i = 0, 0.0F, MathF.PI),
                            .Radius = 260.0F,
                            .Damage = CInt(Math.Round(CSng(npDmg) * 0.65F)),
                            .Life = 0.35F,
                            .MaxLife = 0.35F,
                            .KnockbackForce = 220.0F,
                            .IsEvolvedProjectile = True,
                            .ColorPrimary = accentCol,
                            .ColorSecondary = Color.White
                        })
                    Next
                    ShowFloatingBanner(L("BOLVERK GRAM: DRAGON-SLAYER CLEAVE!", "BOLVERK GRAM: TEBASAN PEMBASMI NAGA!"), accentCol, Color.FromArgb(18, 30, 58), 2.1F)

                Case PairNpKind.ConquerorsWrath
                    _player.FrenzyTimer = 6.0F
                    ShowFloatingBanner(L("CONQUEROR'S WRATH: FRENZY 6s (+35% ATK • +20% SPD)!", "CONQUEROR'S WRATH: FRENZY 6d (+35% ATK • +20% SPD)!"), accentCol, Color.FromArgb(56, 16, 28), 2.3F)

                Case PairNpKind.SudarshanaChakra
                    Dim chakraTargets As List(Of EnemyEntity) = FindNearestEnemies(_player.X, _player.Y, 680.0F, 12)
                    Dim curX As Single = _player.X
                    Dim curY As Single = _player.Y
                    Dim boltDmg As Integer = CInt(Math.Round(CSng(npDmg) * 0.50F))
                    For Each ct As EnemyEntity In chakraTargets
                        If _gameState <> GameState.Playing Then Exit For
                        _projectiles.Add(New ProjectileEntity() With {
                            .Kind = ProjectileKind.LightningArc,
                            .SourceKey = "Noble Phantasm",
                            .X = curX,
                            .Y = curY,
                            .VelX = ct.X,
                            .VelY = ct.Y,
                            .Width = 5.0F,
                            .Life = 0.32F,
                            .MaxLife = 0.32F,
                            .IsEvolvedProjectile = True,
                            .ColorPrimary = accentCol,
                            .ColorSecondary = Color.FromArgb(255, 244, 168)
                        })
                        Dim ctIdx As Integer = _enemies.IndexOf(ct)
                        If ctIdx >= 0 Then
                            curX = ct.X
                            curY = ct.Y
                            DamageEnemy(ct, ctIdx, boltDmg, 0.0F, 0.0F, True, "Noble Phantasm")
                        End If
                    Next
                    ShowFloatingBanner(L("SUDARSHANA CHAKRA: LIGHTNING STORM!", "SUDARSHANA CHAKRA: BADAI PETIR!"), accentCol, Color.FromArgb(54, 24, 14), 2.1F)

                Case PairNpKind.AnimaAnimusphere
                    _player.DashCooldown = 0.0F
                    Dim meteorDmg As Integer = CInt(Math.Round(CSng(npDmg) * 0.55F))
                    For m As Integer = 0 To 2
                        Dim mAng As Single = CSng(m) * (MathF.PI * 2.0F / 3.0F) + CSng(_rng.NextDouble() * 0.6)
                        Dim mx As Single = Math.Clamp(_player.X + MathF.Cos(mAng) * 195.0F, 60.0F, WorldWidth - 60.0F)
                        Dim my As Single = Math.Clamp(_player.Y + MathF.Sin(mAng) * 195.0F, 60.0F, WorldHeight - 60.0F)
                        TriggerProjectileSplashExplosion(mx, my, 210.0F, meteorDmg, -999999, Color.FromArgb(255, 224, 96), "Noble Phantasm")
                        If _gameState <> GameState.Playing Then Exit For
                    Next
                    ShowFloatingBanner(L("ANIMA ANIMUSPHERE: METEOR RAIN & DASH RESET!", "ANIMA ANIMUSPHERE: HUJAN METEOR & DASH RESET!"), accentCol, Color.FromArgb(44, 34, 14), 2.2F)

                Case PairNpKind.FetchFailnaught
                    Dim healB As Integer = Math.Max(15, CInt(Math.Round(CSng(_player.MaxHP) * 0.20F)))
                    _player.HP = Math.Min(_player.MaxHP, _player.HP + healB)
                    Dim curseDmg As Integer = CInt(Math.Round(CSng(npDmg) * 0.60F))
                    Dim nearFoes As List(Of EnemyEntity) = FindNearestEnemies(_player.X, _player.Y, 720.0F, 6)
                    For i As Integer = 0 To 5
                        Dim ang As Single = If(i < nearFoes.Count,
                            MathF.Atan2(nearFoes(i).Y - _player.Y, nearFoes(i).X - _player.X),
                            _player.AimAngle + CSng(i) * (MathF.PI / 3.0F))
                        _projectiles.Add(New ProjectileEntity() With {
                            .Kind = ProjectileKind.CrimsonPiercer,
                            .SourceKey = "Noble Phantasm",
                            .X = _player.X,
                            .Y = _player.Y,
                            .VelX = MathF.Cos(ang) * 860.0F,
                            .VelY = MathF.Sin(ang) * 860.0F,
                            .Angle = ang,
                            .Radius = 13.0F,
                            .Length = 38.0F,
                            .Damage = curseDmg,
                            .PierceLeft = 6,
                            .Life = 2.0F,
                            .MaxLife = 2.0F,
                            .HomingSpeed = 7.5F,
                            .PrioritizeBoss = True,
                            .KnockbackForce = 150.0F,
                            .IsEvolvedProjectile = True,
                            .ColorPrimary = accentCol,
                            .ColorSecondary = Color.FromArgb(255, 224, 240)
                        })
                    Next
                    ShowFloatingBanner(L("FETCH FAILNAUGHT: CURSED LIFESTEAL +20% HP!", "FETCH FAILNAUGHT: LIFESTEAL +20% HP!"), accentCol, Color.FromArgb(52, 16, 38), 2.1F)

                Case PairNpKind.FirstSunXibalba
                    _player.InvulnTimer = Math.Max(_player.InvulnTimer, 3.8F)
                    ShowFloatingBanner(L("FIRST SUN XIBALBA: SMOKING MIRROR EXECUTION!", "FIRST SUN XIBALBA: EKSEKUSI CERMIN BERASAP!"), accentCol, Color.FromArgb(32, 18, 52), 2.1F)
            End Select
        End If

        Dim magRangeSq As Single = 520.0F * 520.0F
        For Each orb As ExpOrbEntity In _expOrbs
            Dim dx As Single = orb.X - _player.X
            Dim dy As Single = orb.Y - _player.Y
            If dx * dx + dy * dy <= magRangeSq Then
                orb.IsMagnetized = True
                orb.Speed = Math.Max(orb.Speed, 560.0F)
            End If
        Next

        For pIdx As Integer = _enemyProjectiles.Count - 1 To 0 Step -1
            Dim ep As EnemyProjectileEntity = _enemyProjectiles(pIdx)
            Dim dx As Single = ep.X - _player.X
            Dim dy As Single = ep.Y - _player.Y
            If dx * dx + dy * dy <= hitRangeSq Then
                _enemyProjectiles.RemoveAt(pIdx)
            End If
        Next

        For dIdx As Integer = _destructibles.Count - 1 To 0 Step -1
            Dim obj As DestructibleObjectEntity = _destructibles(dIdx)
            Dim dx As Single = obj.X - _player.X
            Dim dy As Single = obj.Y - _player.Y
            If dx * dx + dy * dy <= hitRangeSq Then
                DamageDestructible(obj, dIdx, npDmg)
            End If
        Next
    End Sub

    Private Sub RecordWeaponDamage(sourceName As String, amount As Integer)
        If amount <= 0 OrElse String.IsNullOrEmpty(sourceName) Then
            Return
        End If
        Dim existing As Long = 0L
        _weaponDamageTotals.TryGetValue(sourceName, existing)
        _weaponDamageTotals(sourceName) = existing + CLng(amount)
    End Sub

    Private Function GetSourceNameForProjectile(kind As ProjectileKind) As String
        Select Case kind
            Case ProjectileKind.SlashArc : Return GameKeys.WeaponExcalibur
            Case ProjectileKind.VictoryBeam : Return GameKeys.EvoSecretCalibur
            Case ProjectileKind.PartnerBolt : Return GameKeys.WeaponFiveStones
            Case ProjectileKind.VolleyBolt : Return GameKeys.WeaponAgeOfBabylon
            Case ProjectileKind.HomingSpear : Return GameKeys.WeaponFiveStones
            Case ProjectileKind.CrimsonPiercer : Return GameKeys.EvoCurruidCoinhen
            Case ProjectileKind.NovaRing
                Return If(_player.Evolutions.Contains(GameKeys.EvoRamesseum), GameKeys.EvoRamesseum, GameKeys.WeaponMiniTarasque)
            Case ProjectileKind.RailgunBullet
                Return If(_player.Evolutions.Contains(GameKeys.EvoCurruidCoinhen), GameKeys.EvoCurruidCoinhen, GameKeys.WeaponGaeBolg)
            Case ProjectileKind.BoomerangBlade
                Return If(_player.Evolutions.Contains(GameKeys.EvoUnlimitedBladeWorks), GameKeys.EvoUnlimitedBladeWorks, GameKeys.EvoPillowFight)
            Case ProjectileKind.GunBullet
                Return If(_player.Evolutions.Contains(GameKeys.EvoKnightOfOwner), GameKeys.EvoKnightOfOwner, GameKeys.WeaponBlackKeys)
            Case ProjectileKind.LightningArc
                Return If(_player.Evolutions.Contains(GameKeys.EvoKusanagi), GameKeys.EvoKusanagi, GameKeys.WeaponSakeGourd)
            Case Else : Return "Other"
        End Select
    End Function

    Private Sub DamageEnemy(enemy As EnemyEntity, enemyIndex As Integer, amount As Integer, kbX As Single, kbY As Single, isBig As Boolean, Optional sourceName As String = "")
        Dim pair As MasterServantPairSpec = GetCurrentPair()
        Dim maskLv As Integer = GetPassiveLevel(GameKeys.PassiveAssassinMask)
        Dim totalCrit As Single = Math.Min(0.85F, pair.CritChance + 0.07F * CSng(maskLv))
        Dim isCrit As Boolean = (totalCrit > 0.0F AndAlso _rng.NextDouble() < CDbl(totalCrit))
        Dim scaledAmount As Single = CSng(amount)
        Dim bossBonusApplied As Boolean = False
        If enemy.Kind = EnemyKind.Boss Then
            Dim cakeLv As Integer = GetPassiveLevel(GameKeys.PassiveCheesecake)
            Dim bossBonus As Single = pair.BossDamageBonus + 0.14F * CSng(cakeLv)
            If bossBonus > 0.0F Then
                scaledAmount *= (1.0F + bossBonus)
                bossBonusApplied = (cakeLv > 0)
            End If
        End If
        Dim finalAmount As Integer = If(isCrit, CInt(Math.Round(scaledAmount * 1.75F)), CInt(Math.Round(scaledAmount)))
        RecordWeaponDamage(sourceName, finalAmount)

        enemy.HP -= finalAmount
        enemy.HitFlashTimer = 0.08F
        AddNpGauge(0.35F)

        Dim kbResist As Single = If(enemy.Kind = EnemyKind.Boss, 0.25F, If(enemy.Kind = EnemyKind.Tank, 0.55F, 1.0F))
        enemy.KnockbackX += kbX * kbResist
        enemy.KnockbackY += kbY * kbResist
        Dim kbSq As Single = enemy.KnockbackX * enemy.KnockbackX + enemy.KnockbackY * enemy.KnockbackY
        If kbSq > 420.0F * 420.0F Then
            Dim invKb As Single = 420.0F / MathF.Sqrt(kbSq)
            enemy.KnockbackX *= invKb
            enemy.KnockbackY *= invKb
        End If

        Dim dmgLabel As String = If(isCrit,
            String.Format(CultureInfo.InvariantCulture, "CRIT {0}!", finalAmount),
            finalAmount.ToString(CultureInfo.InvariantCulture))
        Dim dmgColor As Color = If(isCrit,
            Color.FromArgb(255, 195, 58),
            If(isBig, Color.FromArgb(255, 225, 90), Color.White))
        AddDamageText(enemy.X + CSng(_rng.Next(-10, 11)), enemy.Y - enemy.Radius - 6.0F, dmgLabel, dmgColor, isBig OrElse isCrit)

        SpawnParticles(enemy.X, enemy.Y, If(isBig OrElse isCrit, 5, 2), If(isBig OrElse isCrit, Color.FromArgb(255, 215, 95), Color.FromArgb(185, 230, 255)), 125.0F)
        If isCrit Then
            SpawnStarParticles(enemy.X, enemy.Y, 6, Color.FromArgb(255, 206, 62), 185.0F, 7.6F)
            AddShockwave(enemy.X, enemy.Y, enemy.Radius + 24.0F, 0.16F, Color.FromArgb(255, 196, 68))
        End If
        If bossBonusApplied Then
            SpawnStarParticles(enemy.X, enemy.Y, 4, Color.FromArgb(255, 118, 68), 165.0F, 7.2F)
        End If
        SoundManager.PlayHit(isCrit)

        If enemy.HP <= 0 Then
            HandleEnemyDeath(enemy, enemyIndex)
        End If
    End Sub

    Private Sub HandleEnemyDeath(enemy As EnemyEntity, enemyIndex As Integer)
        _killCount += 1
        _score += enemy.ScoreValue
        _highScore.TotalKillsLifetime += 1
        If enemy.Kind = EnemyKind.Boss Then
            _highScore.TotalBossesDefeated += 1
        End If
        Dim originId As String = If(enemy.Kind = EnemyKind.Boss, AssetManager.SessionBossName, AssetManager.GetSessionEnemyName(enemy.SpriteIndex))
        If Not String.IsNullOrEmpty(originId) Then
            If ScoreManager.RecordDiscoveredOrigin(_highScore, originId) Then
                If Not _runNewOrigins.Contains(originId) Then
                    _runNewOrigins.Add(originId)
                End If
                If enemy.Kind = EnemyKind.Boss OrElse _runNewOrigins.Count <= 3 Then
                    ShowFloatingBanner(String.Format(CultureInfo.InvariantCulture, "{0}: {1}", L("NEW SPIRIT ORIGIN", "SPIRIT ORIGIN BARU"), originId.ToUpperInvariant()), Color.FromArgb(205, 162, 255), Color.FromArgb(30, 18, 52), 2.1F)
                End If
            End If
        End If
        _orbHitCooldowns.Remove(enemy.Id)
        AddNpGauge(If(enemy.Kind = EnemyKind.Boss, 25.0F, If(enemy.Kind = EnemyKind.Tank, 6.0F, 3.5F)))

        SpawnDeathParticles(enemy.X, enemy.Y, enemy.Kind = EnemyKind.Boss)

        If enemy.Kind = EnemyKind.Boss Then
            TriggerScreenShake(0.45F, If(enemy.IsFinalBoss, 12.0F, 7.5F))

            If enemy.IsFinalBoss Then
                Dim perOrbExp As Integer = Math.Max(12, enemy.ExpValue \ 12)
                For i As Integer = 1 To 16
                    Dim ang As Single = CSng(_rng.NextDouble() * Math.PI * 2.0)
                    Dim dist As Single = CSng(_rng.Next(14, 68))
                    AddExpOrb(enemy.X + MathF.Cos(ang) * dist, enemy.Y + MathF.Sin(ang) * dist, perOrbExp, False)
                Next
                For i As Integer = 1 To 3
                    Dim ang As Single = CSng(_rng.NextDouble() * Math.PI * 2.0)
                    AddExpOrb(enemy.X + MathF.Cos(ang) * 32.0F, enemy.Y + MathF.Sin(ang) * 32.0F, 30, True)
                Next

                SpawnSpecialPickup(PickupKind.BossChest, enemy.X, enemy.Y)
                _enemies.RemoveAt(enemyIndex)

                If _playMode = PlayMode.LevelMode Then
                    _escapePhaseActive = True
                    _escapeTimer = 60.0F
                    Dim pAng As Single = CSng(_rng.NextDouble() * Math.PI * 2.0)
                    _escapePortal.X = Math.Clamp(_player.X + MathF.Cos(pAng) * 310.0F, 140.0F, WorldWidth - 140.0F)
                    _escapePortal.Y = Math.Clamp(_player.Y + MathF.Sin(pAng) * 310.0F, 140.0F, WorldHeight - 140.0F)
                    _escapePortal.IsActive = True
                    _escapePortal.ChargeProgress = 0.0F
                    _escapePortal.AnimPhase = 0.0F
                    ShowFloatingBanner("BOSS DEFEATED! ENTER ESCAPE PORTAL!", Color.FromArgb(80, 240, 255), Color.FromArgb(14, 40, 56), 3.0F)
                Else
                    CompleteStageVictory()
                End If
                Return
            End If

            Dim miniOrbExp As Integer = Math.Max(8, enemy.ExpValue \ 10)
            For i As Integer = 1 To 12
                Dim ang As Single = CSng(_rng.NextDouble() * Math.PI * 2.0)
                Dim dist As Single = CSng(_rng.Next(12, 56))
                AddExpOrb(enemy.X + MathF.Cos(ang) * dist, enemy.Y + MathF.Sin(ang) * dist, miniOrbExp, False)
            Next

            For i As Integer = 1 To 2
                Dim ang As Single = CSng(_rng.NextDouble() * Math.PI * 2.0)
                AddExpOrb(enemy.X + MathF.Cos(ang) * 28.0F, enemy.Y + MathF.Sin(ang) * 28.0F, 25, True)
            Next

            SpawnSpecialPickup(PickupKind.BossChest, enemy.X, enemy.Y)
            AddDamageText(enemy.X, enemy.Y - 36.0F, "BOSS DEFEATED!", Color.FromArgb(255, 218, 82), True, 1.2F)
        Else
            AddExpOrb(enemy.X, enemy.Y, enemy.ExpValue, False)

            If _rng.Next(100) < 6 Then
                AddExpOrb(enemy.X + 10.0F, enemy.Y - 8.0F, 18, True)
            End If
            If enemy.Kind = EnemyKind.Tank AndAlso _rng.Next(100) < 5 Then
                SpawnSpecialPickup(PickupKind.MiniChest, enemy.X + 14.0F, enemy.Y + 8.0F)
            ElseIf _rng.Next(100) < 2 Then
                SpawnSpecialPickup(PickupKind.SuperMagnet, enemy.X - 10.0F, enemy.Y + 6.0F)
            End If
        End If

        _enemies.RemoveAt(enemyIndex)
    End Sub

    Private Sub DamagePlayer(amount As Integer)
        If _player.InvulnTimer > 0.0F OrElse _player.DashTimer > 0.0F OrElse _gameState <> GameState.Playing Then
            Return
        End If

        Dim dr As Single = GetCurrentPair().DamageReduction
        Dim reducedAmount As Integer = If(dr > 0.0F, Math.Max(1, CInt(Math.Round(CSng(amount) * (1.0F - dr)))), amount)
        _player.HP = Math.Max(0, _player.HP - reducedAmount)
        _player.InvulnTimer = 0.65F
        TriggerScreenShake(0.22F, 8.0F)
        SoundManager.PlayPlayerHurt()

        _damageTexts.Add(New DamageTextEntity() With {
            .X = _player.X,
            .Y = _player.Y - 26.0F,
            .Text = String.Format(CultureInfo.InvariantCulture, "-{0}", reducedAmount),
            .Color = Color.FromArgb(255, 85, 95),
            .IsCritOrBig = True
        })
        SpawnParticles(_player.X, _player.Y, 10, Color.FromArgb(255, 80, 95), 160.0F)

        If _player.HP <= 0 Then
            If _player.GutsAvailable Then
                _player.GutsRemaining = Math.Max(0, _player.GutsRemaining - 1)
                _player.HP = Math.Max(30, CInt(Math.Round(CSng(_player.MaxHP) * 0.35F)))
                _player.InvulnTimer = 2.0F

                For Each enemy As EnemyEntity In _enemies
                    Dim edx As Single = enemy.X - _player.X
                    Dim edy As Single = enemy.Y - _player.Y
                    Dim dSq As Single = edx * edx + edy * edy
                    If dSq > 0.001F AndAlso dSq <= 260.0F * 260.0F Then
                        Dim d As Single = MathF.Sqrt(dSq)
                        enemy.KnockbackX += (edx / d) * 360.0F
                        enemy.KnockbackY += (edy / d) * 360.0F
                    End If
                Next

                For pIdx As Integer = _enemyProjectiles.Count - 1 To 0 Step -1
                    Dim ep As EnemyProjectileEntity = _enemyProjectiles(pIdx)
                    Dim edx As Single = ep.X - _player.X
                    Dim edy As Single = ep.Y - _player.Y
                    If edx * edx + edy * edy <= 320.0F * 320.0F Then
                        _enemyProjectiles.RemoveAt(pIdx)
                    End If
                Next

                _bossShockwaves.Add(New BossShockwaveEffect() With {
                    .X = _player.X,
                    .Y = _player.Y,
                    .MaxRadius = 260.0F,
                    .Life = 0.45F,
                    .MaxLife = 0.45F,
                    .Color = Color.FromArgb(255, 218, 78)
                })
                SpawnDeathParticles(_player.X, _player.Y, True)
                TriggerScreenShake(0.35F, 9.0F)
                SoundManager.PlayLevelUp()
                AddDamageText(_player.X, _player.Y - 34.0F, "GUTS ACTIVATED!", Color.FromArgb(255, 224, 92), True, 1.3F)
                ShowFloatingBanner(String.Format(CultureInfo.InvariantCulture, "GUTS ACTIVATED! (+35% HP • {0} left)", _player.GutsRemaining), Color.FromArgb(255, 224, 92), Color.FromArgb(52, 26, 26), 2.2F)
            Else
                If _playMode = PlayMode.EndlessMode Then
                    _highScore.BestEndlessSeconds = Math.Max(_highScore.BestEndlessSeconds, Math.Max(0, CInt(Math.Floor(_elapsedTime))))
                End If
                _isNewRecord = ScoreManager.TryUpdateHighScore(_score, _elapsedTime, _killCount, _highScore)
                _lastEarnedQP = ScoreManager.AwardRunQP(_highScore, _score, _killCount, _elapsedTime, False)
                RecordNewlyUnlockedPairs(ScoreManager.SyncMilestonePairUnlocks(_highScore))
                SoundManager.PlayGameOver()
                _gameState = GameState.GameOver
                _pressedKeys.Clear()
            End If
        End If
    End Sub

    Private Sub SpawnStageHazard(stageId As String, targetX As Single, targetY As Single, Optional isBossTriggered As Boolean = False)
        Dim dmgMult As Single = GetDifficultyDamageMultiplier()
        Dim clampedX As Single = Math.Clamp(targetX, 90.0F, WorldWidth - 90.0F)
        Dim clampedY As Single = Math.Clamp(targetY, 90.0F, WorldHeight - 90.0F)

        If String.Equals(stageId, "babylon", StringComparison.OrdinalIgnoreCase) Then
            Dim dirX As Single = MathF.Cos(_player.AimAngle)
            Dim dirY As Single = MathF.Sin(_player.AimAngle)
            Dim strikeCount As Integer = If(isBossTriggered, 3, 2)
            For s As Integer = 0 To strikeCount - 1
                If _arenaHazards.Count >= MaxArenaHazards Then
                    _arenaHazards.RemoveAt(0)
                End If
                Dim offset As Single = (CSng(s) - 0.5F) * 74.0F
                Dim sx As Single = Math.Clamp(clampedX + dirX * offset, 80.0F, WorldWidth - 80.0F)
                Dim sy As Single = Math.Clamp(clampedY + dirY * offset, 80.0F, WorldHeight - 80.0F)
                Dim tel As Single = 0.85F + CSng(s) * 0.28F
                _arenaHazards.Add(New ArenaHazardEntity() With {
                    .Kind = ArenaHazardKind.GateVolley,
                    .X = sx,
                    .Y = sy,
                    .Radius = 66.0F,
                    .TelegraphTimer = tel,
                    .MaxTelegraph = tel,
                    .ActiveTimer = 0.42F,
                    .MaxActive = 0.42F,
                    .Damage = Math.Max(8, CInt(Math.Round(14.0F * dmgMult)))
                })
            Next
            Return
        End If

        If _arenaHazards.Count >= MaxArenaHazards Then
            _arenaHazards.RemoveAt(0)
        End If

        Select Case stageId
            Case "chaldea"
                _arenaHazards.Add(New ArenaHazardEntity() With {
                    .Kind = ArenaHazardKind.FrostZone,
                    .X = clampedX,
                    .Y = clampedY,
                    .Radius = 96.0F,
                    .TelegraphTimer = 1.05F,
                    .MaxTelegraph = 1.05F,
                    .ActiveTimer = 5.2F,
                    .MaxActive = 5.2F,
                    .Damage = Math.Max(4, CInt(Math.Round(6.0F * dmgMult)))
                })
            Case "fuyuki"
                _arenaHazards.Add(New ArenaHazardEntity() With {
                    .Kind = ArenaHazardKind.FlamePillar,
                    .X = clampedX,
                    .Y = clampedY,
                    .Radius = 84.0F,
                    .TelegraphTimer = 1.10F,
                    .MaxTelegraph = 1.10F,
                    .ActiveTimer = 3.6F,
                    .MaxActive = 3.6F,
                    .Damage = Math.Max(8, CInt(Math.Round(13.0F * dmgMult)))
                })
            Case "avalon"
                _arenaHazards.Add(New ArenaHazardEntity() With {
                    .Kind = ArenaHazardKind.FaeBloom,
                    .X = clampedX,
                    .Y = clampedY,
                    .Radius = 92.0F,
                    .TelegraphTimer = 0.90F,
                    .MaxTelegraph = 0.90F,
                    .ActiveTimer = 5.4F,
                    .MaxActive = 5.4F,
                    .Damage = Math.Max(8, CInt(Math.Round(10.0F * dmgMult)))
                })
            Case Else
                _arenaHazards.Add(New ArenaHazardEntity() With {
                    .Kind = ArenaHazardKind.GravityRift,
                    .X = clampedX,
                    .Y = clampedY,
                    .Radius = 112.0F,
                    .TelegraphTimer = 1.10F,
                    .MaxTelegraph = 1.10F,
                    .ActiveTimer = 4.8F,
                    .MaxActive = 4.8F,
                    .Damage = Math.Max(6, CInt(Math.Round(9.0F * dmgMult)))
                })
        End Select
    End Sub

    Private Sub UpdateArenaHazards(dt As Single)
        _playerPullX = 0.0F
        _playerPullY = 0.0F
        _activeStatusText = String.Empty

        _arenaHazardSpawnTimer -= dt
        If _arenaHazardSpawnTimer <= 0.0F Then
            _arenaHazardSpawnTimer = If(_playMode = PlayMode.EndlessMode,
                Math.Max(4.2F, 9.5F - GetEndlessElapsedMinutes() * 0.65F),
                Math.Max(5.8F, 9.5F - CSng(GetLevelDifficultyIndex()) * 0.45F))
            Dim ang As Single = CSng(_rng.NextDouble() * Math.PI * 2.0)
            Dim dist As Single = CSng(45 + _rng.Next(145))
            SpawnStageHazard(GetCurrentStage().Id, _player.X + MathF.Cos(ang) * dist, _player.Y + MathF.Sin(ang) * dist, False)
        End If

        For i As Integer = _arenaHazards.Count - 1 To 0 Step -1
            Dim hz As ArenaHazardEntity = _arenaHazards(i)
            hz.AnimPhase += dt * 4.5F

            If hz.TelegraphTimer > 0.0F Then
                hz.TelegraphTimer -= dt
                Continue For
            End If

            If Not hz.HasTriggeredBurst Then
                hz.HasTriggeredBurst = True
                Select Case hz.Kind
                    Case ArenaHazardKind.FlamePillar
                        Dim burstCol As Color = Color.FromArgb(255, 92, 52)
                        _bossShockwaves.Add(New BossShockwaveEffect() With {.X = hz.X, .Y = hz.Y, .MaxRadius = hz.Radius, .Life = 0.34F, .MaxLife = 0.34F, .Color = burstCol})
                        SpawnParticles(hz.X, hz.Y, 14, burstCol, 190.0F)
                        TriggerScreenShake(0.18F, 4.5F)
                        Dim pdx As Single = _player.X - hz.X
                        Dim pdy As Single = _player.Y - hz.Y
                        Dim hitR As Single = hz.Radius + _player.Radius * 0.45F
                        If pdx * pdx + pdy * pdy <= hitR * hitR Then
                            DamagePlayer(hz.Damage)
                        End If
                    Case ArenaHazardKind.GateVolley
                        Dim goldCol As Color = Color.FromArgb(255, 222, 82)
                        _bossShockwaves.Add(New BossShockwaveEffect() With {.X = hz.X, .Y = hz.Y, .MaxRadius = hz.Radius, .Life = 0.30F, .MaxLife = 0.30F, .Color = goldCol})
                        SpawnParticles(hz.X, hz.Y, 14, goldCol, 210.0F)
                        TriggerScreenShake(0.16F, 4.2F)
                        Dim pdx As Single = _player.X - hz.X
                        Dim pdy As Single = _player.Y - hz.Y
                        Dim hitR As Single = hz.Radius + _player.Radius * 0.45F
                        If pdx * pdx + pdy * pdy <= hitR * hitR Then
                            DamagePlayer(hz.Damage)
                        End If
                    Case ArenaHazardKind.FrostZone
                        SpawnParticles(hz.X, hz.Y, 10, Color.FromArgb(125, 228, 255), 140.0F)
                    Case ArenaHazardKind.FaeBloom
                        SpawnParticles(hz.X, hz.Y, 12, Color.FromArgb(115, 245, 178), 140.0F)
                    Case ArenaHazardKind.GravityRift
                        Dim vioCol As Color = Color.FromArgb(205, 125, 255)
                        _bossShockwaves.Add(New BossShockwaveEffect() With {.X = hz.X, .Y = hz.Y, .MaxRadius = hz.Radius, .Life = 0.36F, .MaxLife = 0.36F, .Color = vioCol})
                        SpawnParticles(hz.X, hz.Y, 12, vioCol, 160.0F)
                End Select
            End If

            hz.TickTimer -= dt
            Dim dxP As Single = _player.X - hz.X
            Dim dyP As Single = _player.Y - hz.Y
            Dim distSqP As Single = dxP * dxP + dyP * dyP

            Select Case hz.Kind
                Case ArenaHazardKind.FrostZone
                    If distSqP <= hz.Radius * hz.Radius Then
                        _playerSlowTimer = Math.Max(_playerSlowTimer, 0.25F)
                        _activeStatusText = L("CHILLED  -35% SPD", "BEKU  -35% KEC")
                        _activeStatusColor = Color.FromArgb(125, 228, 255)
                        If hz.TickTimer <= 0.0F Then
                            DamagePlayer(hz.Damage)
                            hz.TickTimer = 1.05F
                        End If
                    End If
                    For Each en As EnemyEntity In _enemies
                        If en.Kind <> EnemyKind.Boss Then
                            Dim edx As Single = en.X - hz.X
                            Dim edy As Single = en.Y - hz.Y
                            If edx * edx + edy * edy <= hz.Radius * hz.Radius Then
                                en.FreezeTimer = Math.Max(en.FreezeTimer, 0.22F)
                            End If
                        End If
                    Next
                Case ArenaHazardKind.FlamePillar
                    Dim innerR As Single = hz.Radius * 0.92F
                    If distSqP <= innerR * innerR Then
                        _activeStatusText = L("BURNING GROUND!", "TANAH MEMBARA!")
                        _activeStatusColor = Color.FromArgb(255, 118, 72)
                        If hz.TickTimer <= 0.0F Then
                            DamagePlayer(Math.Max(5, hz.Damage \ 2))
                            hz.TickTimer = 0.85F
                        End If
                    End If
                Case ArenaHazardKind.FaeBloom
                    Dim tickReady As Boolean = (hz.TickTimer <= 0.0F)
                    If distSqP <= hz.Radius * hz.Radius Then
                        _activeStatusText = L("FAE SANCTUARY  +HP / +NP", "SUAKA FAE  +HP / +NP")
                        _activeStatusColor = Color.FromArgb(115, 245, 178)
                        If tickReady Then
                            _player.HP = Math.Min(_player.MaxHP, _player.HP + 4)
                            AddNpGauge(4.5F)
                            AddDamageText(_player.X, _player.Y - 28.0F, "+4 HP", Color.FromArgb(115, 245, 178), False)
                        End If
                    End If
                    If tickReady Then
                        hz.TickTimer = 1.15F
                        Dim rSq As Single = hz.Radius * hz.Radius
                        For eIdx As Integer = _enemies.Count - 1 To 0 Step -1
                            Dim en As EnemyEntity = _enemies(eIdx)
                            Dim edx As Single = en.X - hz.X
                            Dim edy As Single = en.Y - hz.Y
                            If edx * edx + edy * edy <= rSq Then
                                DamageEnemy(en, eIdx, hz.Damage, 0.0F, 0.0F, False, "Fae Sanctuary")
                                If _gameState <> GameState.Playing Then
                                    Exit For
                                End If
                            End If
                        Next
                    End If
                Case ArenaHazardKind.GravityRift
                    Dim pullR As Single = hz.Radius * 1.25F
                    If distSqP <= pullR * pullR AndAlso distSqP > 4.0F Then
                        Dim d As Single = MathF.Sqrt(distSqP)
                        _playerPullX += (-dxP / d) * 135.0F
                        _playerPullY += (-dyP / d) * 135.0F
                        _activeStatusText = L("GRAVITY RIFT PULL!", "TARIKAN GRAVITASI!")
                        _activeStatusColor = Color.FromArgb(215, 145, 255)
                        Dim coreR As Single = hz.Radius * 0.55F
                        If distSqP <= coreR * coreR AndAlso hz.TickTimer <= 0.0F Then
                            DamagePlayer(hz.Damage)
                            hz.TickTimer = 0.85F
                        End If
                    End If
            End Select

            hz.ActiveTimer -= dt
            If hz.ActiveTimer <= 0.0F Then
                _arenaHazards.RemoveAt(i)
            End If
        Next
    End Sub

    Private Sub SpawnBossBolt(x As Single, y As Single, angle As Single, speed As Single, damage As Integer, color As Color)
        If _enemyProjectiles.Count >= MaxEnemyProjectiles Then
            Return
        End If
        _enemyProjectiles.Add(New EnemyProjectileEntity() With {
            .X = x,
            .Y = y,
            .VelX = MathF.Cos(angle) * speed,
            .VelY = MathF.Sin(angle) * speed,
            .Radius = 8.0F,
            .Damage = Math.Max(8, damage),
            .Life = 3.4F,
            .Color = color
        })
    End Sub

    Private Sub ExecuteBossSignatureAttack(boss As EnemyEntity)
        Dim sigDmg As Integer = Math.Max(10, CInt(Math.Round(CSng(boss.ContactDamage) * 0.90F)))
        Dim aimAngle As Single = MathF.Atan2(_player.Y - boss.Y, _player.X - boss.X)
        Dim stageCol As Color = GetCurrentStage().AccentColor

        _bossShockwaves.Add(New BossShockwaveEffect() With {
            .X = boss.X,
            .Y = boss.Y,
            .MaxRadius = boss.BossBlastRadius * 1.15F,
            .Life = 0.40F,
            .MaxLife = 0.40F,
            .Color = stageCol
        })
        TriggerScreenShake(0.24F, If(boss.IsFinalBoss, 8.0F, 5.5F))
        AddDamageText(boss.X, boss.Y - boss.Radius - 12.0F, "SIGNATURE NP!", Color.FromArgb(255, 232, 118), True, 1.0F)

        Select Case boss.BossStageId
            Case "chaldea"
                Dim count As Integer = If(boss.IsFinalBoss, 10, 8)
                For k As Integer = 0 To count - 1
                    Dim a As Single = aimAngle + CSng(k) * (MathF.PI * 2.0F / CSng(count))
                    SpawnBossBolt(boss.X, boss.Y, a, 245.0F, sigDmg, Color.FromArgb(115, 232, 255))
                Next
                SpawnStageHazard("chaldea", _player.X, _player.Y, True)
            Case "fuyuki"
                Dim count As Integer = If(boss.IsFinalBoss, 12, 9)
                For k As Integer = 0 To count - 1
                    Dim a As Single = aimAngle + CSng(k) * (MathF.PI * 2.0F / CSng(count))
                    SpawnBossBolt(boss.X, boss.Y, a, 235.0F, sigDmg, Color.FromArgb(255, 92, 68))
                Next
                SpawnStageHazard("fuyuki", _player.X, _player.Y, True)
                If boss.IsFinalBoss Then
                    SpawnStageHazard("fuyuki", _player.X + 115.0F, _player.Y - 65.0F, True)
                End If
            Case "avalon"
                Dim count As Integer = If(boss.IsFinalBoss, 10, 8)
                For k As Integer = 0 To count - 1
                    Dim a As Single = aimAngle + CSng(k) * (MathF.PI * 2.0F / CSng(count))
                    SpawnBossBolt(boss.X, boss.Y, a, 220.0F, sigDmg, Color.FromArgb(135, 248, 185))
                Next
                SpawnStageHazard("avalon", _player.X, _player.Y, True)
            Case "babylon"
                Dim fanCount As Integer = If(boss.IsFinalBoss, 7, 5)
                Dim halfSpread As Single = 0.52F
                For k As Integer = 0 To fanCount - 1
                    Dim frac As Single = If(fanCount > 1, CSng(k) / CSng(fanCount - 1) - 0.5F, 0.0F)
                    Dim a As Single = aimAngle + frac * 2.0F * halfSpread
                    SpawnBossBolt(boss.X, boss.Y, a, 305.0F, sigDmg, Color.FromArgb(255, 218, 82))
                Next
                SpawnStageHazard("babylon", _player.X, _player.Y, True)
            Case Else
                Dim count As Integer = If(boss.IsFinalBoss, 12, 10)
                For k As Integer = 0 To count - 1
                    Dim a As Single = aimAngle + CSng(k) * (MathF.PI * 2.0F / CSng(count))
                    SpawnBossBolt(boss.X, boss.Y, a, 230.0F, sigDmg, Color.FromArgb(215, 138, 255))
                Next
                SpawnStageHazard("singularity", _player.X, _player.Y, True)
        End Select

        SpawnParticles(boss.X, boss.Y, 16, stageCol, 220.0F)
    End Sub

    Private Sub UpdateEnemies(dt As Single)
        Dim count As Integer = _enemies.Count
        For i As Integer = 0 To count - 1
            Dim e As EnemyEntity = _enemies(i)
            If e.HitFlashTimer > 0.0F Then
                e.HitFlashTimer = Math.Max(0.0F, e.HitFlashTimer - dt)
            End If
            If e.FreezeTimer > 0.0F Then
                e.FreezeTimer = Math.Max(0.0F, e.FreezeTimer - dt)
            End If
            e.WalkPhase += dt * 7.5F

            Dim dx As Single = _player.X - e.X
            Dim dy As Single = _player.Y - e.Y
            Dim dist As Single = MathF.Sqrt(dx * dx + dy * dy)
            Dim freezeSlow As Single = If(e.FreezeTimer > 0.0F, 0.35F, 1.0F)
            Dim hasDir As Boolean = (dist > 0.001F)
            Dim nx As Single = If(hasDir, dx / dist, 1.0F)
            Dim ny As Single = If(hasDir, dy / dist, 0.0F)

            If e.Kind = EnemyKind.Boss Then
                Select Case e.BossAttackState
                    Case BossAttackPhase.Telegraphing
                        If dist > 0.001F Then
                            e.X += (dx / dist) * (e.Speed * 0.12F) * dt
                            e.Y += (dy / dist) * (e.Speed * 0.12F) * dt
                            e.FacingLeft = (e.BossTargetX < e.X)
                        End If

                        e.BossAttackTimer -= dt
                        If e.BossAttackTimer <= 0.0F Then
                            If e.BossAttackType = BossAttackKind.Signature Then
                                ExecuteBossSignatureAttack(e)
                                e.BossAttackState = BossAttackPhase.None
                                e.BossAttackCooldown = If(e.IsFinalBoss, 3.6F, 4.6F)
                            ElseIf e.BossAttackIsDash Then
                                e.BossAttackState = BossAttackPhase.Executing
                                e.BossAttackDuration = 0.34F
                                e.BossAttackTimer = 0.34F
                                TriggerScreenShake(0.18F, 5.0F)
                                SpawnParticles(e.X, e.Y, 10, Color.FromArgb(255, 85, 95), 170.0F)
                            Else
                                Dim blastCol As Color = If(e.IsFinalBoss, Color.FromArgb(255, 190, 58), Color.FromArgb(255, 62, 82))
                                _bossShockwaves.Add(New BossShockwaveEffect() With {
                                    .X = e.BossTargetX,
                                    .Y = e.BossTargetY,
                                    .MaxRadius = e.BossBlastRadius,
                                    .Life = 0.36F,
                                    .MaxLife = 0.36F,
                                    .Color = blastCol
                                })
                                SpawnParticles(e.BossTargetX, e.BossTargetY, 16, blastCol, 220.0F)
                                TriggerScreenShake(0.28F, If(e.IsFinalBoss, 9.5F, 6.5F))

                                Dim pdx As Single = _player.X - e.BossTargetX
                                Dim pdy As Single = _player.Y - e.BossTargetY
                                Dim hitRad As Single = e.BossBlastRadius + _player.Radius * 0.55F
                                If pdx * pdx + pdy * pdy <= hitRad * hitRad Then
                                    DamagePlayer(CInt(Math.Round(CSng(e.ContactDamage) * 1.25F)))
                                End If

                                e.BossAttackState = BossAttackPhase.None
                                e.BossAttackCooldown = If(e.IsFinalBoss, 3.6F, 4.6F)
                            End If
                        End If

                    Case BossAttackPhase.Executing
                        Dim dashSpd As Single = If(e.IsFinalBoss, 820.0F, 680.0F)
                        e.X = Math.Clamp(e.X + e.BossDashDirX * dashSpd * dt, e.Radius, WorldWidth - e.Radius)
                        e.Y = Math.Clamp(e.Y + e.BossDashDirY * dashSpd * dt, e.Radius, WorldHeight - e.Radius)
                        e.FacingLeft = (e.BossDashDirX < 0.0F)

                        If _rng.Next(100) < 45 Then
                            SpawnParticles(e.X, e.Y, 1, Color.FromArgb(255, 95, 105), 80.0F)
                        End If

                        e.BossAttackTimer -= dt
                        If e.BossAttackTimer <= 0.0F Then
                            Dim landCol As Color = If(e.IsFinalBoss, Color.FromArgb(255, 195, 65), Color.FromArgb(255, 72, 92))
                            _bossShockwaves.Add(New BossShockwaveEffect() With {
                                .X = e.X,
                                .Y = e.Y,
                                .MaxRadius = e.BossBlastRadius,
                                .Life = 0.32F,
                                .MaxLife = 0.32F,
                                .Color = landCol
                            })
                            SpawnParticles(e.X, e.Y, 12, landCol, 190.0F)
                            TriggerScreenShake(0.22F, 5.5F)

                            Dim pdx As Single = _player.X - e.X
                            Dim pdy As Single = _player.Y - e.Y
                            Dim hitRad As Single = e.BossBlastRadius + _player.Radius * 0.50F
                            If pdx * pdx + pdy * pdy <= hitRad * hitRad Then
                                DamagePlayer(CInt(Math.Round(CSng(e.ContactDamage) * 1.15F)))
                            End If

                            e.BossAttackState = BossAttackPhase.None
                            e.BossAttackCooldown = If(e.IsFinalBoss, 3.8F, 4.8F)
                        End If

                    Case Else
                        If dist > 0.001F Then
                            e.X += (dx / dist) * e.Speed * dt
                            e.Y += (dy / dist) * e.Speed * dt
                            e.FacingLeft = (dx < 0.0F)
                        End If

                        e.BossAttackCooldown -= dt
                        If e.BossAttackCooldown <= 0.0F AndAlso dist <= 560.0F Then
                            Dim roll As Integer = _rng.Next(3)
                            If roll = 0 AndAlso dist > 1.0F Then
                                e.BossAttackType = BossAttackKind.Dash
                                e.BossAttackIsDash = True
                                e.BossAttackState = BossAttackPhase.Telegraphing
                                e.BossAttackDuration = 0.80F
                                e.BossAttackTimer = 0.80F
                                e.BossDashDirX = dx / dist
                                e.BossDashDirY = dy / dist
                                Dim dashDist As Single = If(e.IsFinalBoss, 310.0F, 240.0F)
                                e.BossTargetX = Math.Clamp(e.X + e.BossDashDirX * dashDist, 50.0F, WorldWidth - 50.0F)
                                e.BossTargetY = Math.Clamp(e.Y + e.BossDashDirY * dashDist, 50.0F, WorldHeight - 50.0F)
                                e.BossBlastRadius = e.Radius + 34.0F
                            ElseIf roll = 1 Then
                                e.BossAttackType = BossAttackKind.Blast
                                e.BossAttackIsDash = False
                                e.BossAttackState = BossAttackPhase.Telegraphing
                                e.BossAttackDuration = 0.80F
                                e.BossAttackTimer = 0.80F
                                e.BossTargetX = _player.X
                                e.BossTargetY = _player.Y
                                e.BossBlastRadius = If(e.IsFinalBoss, 150.0F, 118.0F)
                            Else
                                e.BossAttackType = BossAttackKind.Signature
                                e.BossAttackIsDash = False
                                e.BossAttackState = BossAttackPhase.Telegraphing
                                e.BossAttackDuration = 0.85F
                                e.BossAttackTimer = 0.85F
                                e.BossTargetX = e.X
                                e.BossTargetY = e.Y
                                e.BossBlastRadius = If(e.IsFinalBoss, 140.0F, 112.0F)
                            End If
                        End If
                End Select
            ElseIf e.Kind = EnemyKind.Ranged Then
                ' Orbital Caster: keeps distance band 205..330px while strafing sideways to avoid clumping
                Dim radBias As Single = 0.0F
                If dist > 330.0F Then
                    radBias = 0.85F
                ElseIf dist < 195.0F Then
                    radBias = -0.58F
                End If
                Dim moveVecX As Single = nx * radBias + (-ny * e.StrafeDir) * 0.72F
                Dim moveVecY As Single = ny * radBias + (nx * e.StrafeDir) * 0.72F
                Dim moveVecLen As Single = MathF.Sqrt(moveVecX * moveVecX + moveVecY * moveVecY)
                If moveVecLen > 0.001F Then
                    e.X = Math.Clamp(e.X + (moveVecX / moveVecLen) * e.Speed * freezeSlow * dt, e.Radius, WorldWidth - e.Radius)
                    e.Y = Math.Clamp(e.Y + (moveVecY / moveVecLen) * e.Speed * freezeSlow * dt, e.Radius, WorldHeight - e.Radius)
                End If
                e.FacingLeft = (dx < 0.0F)

                e.AttackCooldown -= dt * If(e.FreezeTimer > 0.0F, 0.45F, 1.0F)
                If e.AttackCooldown <= 0.0F AndAlso dist <= 480.0F AndAlso hasDir AndAlso _enemyProjectiles.Count < MaxEnemyProjectiles Then
                    e.ShotPatternCounter += 1
                    If e.ShotPatternCounter Mod 3 = 0 Then
                        e.StrafeDir = -e.StrafeDir
                    End If
                    Dim projSpd As Single = 225.0F + Math.Min(80.0F, CSng(GetLevelDifficultyIndex()) * 14.0F + GetEndlessElapsedMinutes() * 10.0F)
                    Dim baseAngle As Single = MathF.Atan2(dy, dx)
                    If (e.ShotPatternCounter Mod 2 = 0) AndAlso (_elapsedTime >= 45.0F OrElse GetLevelDifficultyIndex() >= 1) Then
                        Dim offsets As Single() = {-0.28F, 0.0F, 0.28F}
                        For Each angOff As Single In offsets
                            If _enemyProjectiles.Count >= MaxEnemyProjectiles Then
                                Exit For
                            End If
                            Dim a As Single = baseAngle + angOff
                            _enemyProjectiles.Add(New EnemyProjectileEntity() With {
                                .X = e.X,
                                .Y = e.Y,
                                .VelX = MathF.Cos(a) * projSpd * 0.90F,
                                .VelY = MathF.Sin(a) * projSpd * 0.90F,
                                .Radius = 7.0F,
                                .Damage = Math.Max(7, CInt(Math.Round(CSng(e.ContactDamage) * 0.85F))),
                                .Life = 3.2F,
                                .Color = Color.FromArgb(255, 118, 210)
                            })
                        Next
                    Else
                        _enemyProjectiles.Add(New EnemyProjectileEntity() With {
                            .X = e.X,
                            .Y = e.Y,
                            .VelX = nx * projSpd * 1.08F,
                            .VelY = ny * projSpd * 1.08F,
                            .Radius = 7.5F,
                            .Damage = Math.Max(8, e.ContactDamage),
                            .Life = 3.4F,
                            .Color = Color.FromArgb(255, 72, 118)
                        })
                    End If
                    SpawnParticles(e.X, e.Y, 3, Color.FromArgb(255, 115, 225), 95.0F)
                    e.AttackCooldown = Math.Max(1.35F, 2.55F - CSng(GetLevelDifficultyIndex()) * 0.14F - GetEndlessElapsedMinutes() * 0.10F)
                End If
            ElseIf e.Kind = EnemyKind.Fast Then
                ' Zig-Zag Raider + Telegraphed Lunge Dash
                Select Case e.ActionState
                    Case 1
                        If hasDir Then
                            e.X += nx * (e.Speed * 0.15F) * freezeSlow * dt
                            e.Y += ny * (e.Speed * 0.15F) * freezeSlow * dt
                        End If
                        e.ActionTimer -= dt
                        If e.ActionTimer <= 0.0F Then
                            e.ActionState = 2
                            e.ActionTimer = 0.28F
                            SpawnParticles(e.X, e.Y, 4, Color.FromArgb(255, 165, 82), 115.0F)
                        End If
                    Case 2
                        Dim lungeSpd As Single = e.Speed * 2.35F * freezeSlow
                        e.X = Math.Clamp(e.X + e.ActionDirX * lungeSpd * dt, e.Radius, WorldWidth - e.Radius)
                        e.Y = Math.Clamp(e.Y + e.ActionDirY * lungeSpd * dt, e.Radius, WorldHeight - e.Radius)
                        e.FacingLeft = (e.ActionDirX < 0.0F)
                        If _rng.Next(100) < 30 Then
                            SpawnParticles(e.X, e.Y, 1, Color.FromArgb(255, 155, 78), 75.0F)
                        End If
                        e.ActionTimer -= dt
                        If e.ActionTimer <= 0.0F Then
                            e.ActionState = 0
                            e.StrafeDir = -e.StrafeDir
                            e.AttackCooldown = 2.6F + CSng(_rng.NextDouble() * 1.2)
                        End If
                    Case Else
                        If hasDir Then
                            Dim zig As Single = MathF.Sin(e.WalkPhase * 1.15F + e.StrafePhase) * 0.65F
                            Dim vx As Single = nx + (-ny * e.StrafeDir) * zig
                            Dim vy As Single = ny + (nx * e.StrafeDir) * zig
                            Dim vLen As Single = MathF.Sqrt(vx * vx + vy * vy)
                            If vLen > 0.001F Then
                                e.X += (vx / vLen) * e.Speed * freezeSlow * dt
                                e.Y += (vy / vLen) * e.Speed * freezeSlow * dt
                            End If
                            e.FacingLeft = (dx < 0.0F)
                        End If
                        e.AttackCooldown -= dt * freezeSlow
                        If e.AttackCooldown <= 0.0F AndAlso hasDir AndAlso dist >= 115.0F AndAlso dist <= 265.0F Then
                            e.ActionDirX = nx
                            e.ActionDirY = ny
                            e.ActionState = 1
                            e.ActionTimer = 0.42F
                        End If
                End Select
            ElseIf e.Kind = EnemyKind.Tank Then
                ' Juggernaut + Telegraphed Ground Slam Shockwave
                If e.ActionState = 1 Then
                    e.ActionTimer -= dt
                    e.FacingLeft = (dx < 0.0F)
                    If e.ActionTimer <= 0.0F Then
                        Dim slamRadius As Single = e.Radius + 48.0F
                        Dim slamCol As Color = Color.FromArgb(255, 148, 62)
                        _bossShockwaves.Add(New BossShockwaveEffect() With {
                            .X = e.X,
                            .Y = e.Y,
                            .MaxRadius = slamRadius,
                            .Life = 0.28F,
                            .MaxLife = 0.28F,
                            .Color = slamCol
                        })
                        SpawnParticles(e.X, e.Y, 10, slamCol, 160.0F)
                        TriggerScreenShake(0.12F, 3.0F)
                        Dim hitRad As Single = slamRadius + _player.Radius * 0.40F
                        If dist <= hitRad Then
                            DamagePlayer(CInt(Math.Round(CSng(e.ContactDamage) * 1.20F)))
                        End If
                        e.ActionState = 0
                        e.AttackCooldown = 3.6F + CSng(_rng.NextDouble() * 1.2)
                    End If
                Else
                    If hasDir Then
                        Dim flank As Single = If(dist > 110.0F, 0.22F * e.StrafeDir, 0.0F)
                        Dim vx As Single = nx + (-ny) * flank
                        Dim vy As Single = ny + nx * flank
                        Dim vLen As Single = MathF.Sqrt(vx * vx + vy * vy)
                        If vLen > 0.001F Then
                            e.X += (vx / vLen) * e.Speed * freezeSlow * dt
                            e.Y += (vy / vLen) * e.Speed * freezeSlow * dt
                        End If
                        e.FacingLeft = (dx < 0.0F)
                    End If
                    e.AttackCooldown -= dt * freezeSlow
                    If e.AttackCooldown <= 0.0F AndAlso dist <= 135.0F Then
                        e.ActionState = 1
                        e.ActionTimer = 0.68F
                    End If
                End If
            Else
                ' Normal Skirmisher: curved flanking approach so mobs surround rather than clump in one dot
                e.AttackCooldown -= dt
                If e.AttackCooldown <= 0.0F Then
                    e.StrafeDir = -e.StrafeDir
                    e.AttackCooldown = 2.6F + CSng(_rng.NextDouble() * 1.8)
                End If
                If hasDir Then
                    Dim flankWeight As Single = If(dist > 115.0F, 0.54F * (0.45F + 0.55F * MathF.Sin(e.WalkPhase * 0.45F + e.StrafePhase)), 0.20F)
                    Dim vx As Single = nx + (-ny * e.StrafeDir) * flankWeight
                    Dim vy As Single = ny + (nx * e.StrafeDir) * flankWeight
                    Dim vLen As Single = MathF.Sqrt(vx * vx + vy * vy)
                    If vLen > 0.001F Then
                        e.X += (vx / vLen) * e.Speed * freezeSlow * dt
                        e.Y += (vy / vLen) * e.Speed * freezeSlow * dt
                    End If
                    e.FacingLeft = (dx < 0.0F)
                End If
            End If

            If MathF.Abs(e.KnockbackX) > 1.0F OrElse MathF.Abs(e.KnockbackY) > 1.0F Then
                e.X = Math.Clamp(e.X + e.KnockbackX * dt, e.Radius, WorldWidth - e.Radius)
                e.Y = Math.Clamp(e.Y + e.KnockbackY * dt, e.Radius, WorldHeight - e.Radius)
                Dim decay As Single = MathF.Exp(-8.5F * dt)
                e.KnockbackX *= decay
                e.KnockbackY *= decay
            End If
        Next

        ' Stronger anti-clumping separation with AABB early-out
        For i As Integer = 0 To count - 2
            Dim a As EnemyEntity = _enemies(i)
            For j As Integer = i + 1 To count - 1
                Dim b As EnemyEntity = _enemies(j)
                Dim minDist As Single = (a.Radius + b.Radius) * 0.98F
                Dim dx As Single = b.X - a.X
                If MathF.Abs(dx) >= minDist Then
                    Continue For
                End If
                Dim dy As Single = b.Y - a.Y
                If MathF.Abs(dy) >= minDist Then
                    Continue For
                End If
                Dim distSq As Single = dx * dx + dy * dy
                If distSq > 0.001F AndAlso distSq < minDist * minDist Then
                    Dim d As Single = MathF.Sqrt(distSq)
                    Dim push As Single = (minDist - d) * 0.55F
                    Dim nxSep As Single = dx / d
                    Dim nySep As Single = dy / d
                    a.X = Math.Clamp(a.X - nxSep * push, a.Radius, WorldWidth - a.Radius)
                    a.Y = Math.Clamp(a.Y - nySep * push, a.Radius, WorldHeight - a.Radius)
                    b.X = Math.Clamp(b.X + nxSep * push, b.Radius, WorldWidth - b.Radius)
                    b.Y = Math.Clamp(b.Y + nySep * push, b.Radius, WorldHeight - b.Radius)
                End If
            Next
        Next

        ' Contact damage check against player (immune during Dash and brief InvulnTimer)
        If _player.InvulnTimer <= 0.0F AndAlso _player.DashTimer <= 0.0F AndAlso _gameState = GameState.Playing Then
            For Each enemy As EnemyEntity In _enemies
                Dim dx As Single = _player.X - enemy.X
                Dim dy As Single = _player.Y - enemy.Y
                Dim hitDist As Single = (_player.Radius * 0.85F) + enemy.Radius
                If dx * dx + dy * dy <= hitDist * hitDist Then
                    DamagePlayer(enemy.ContactDamage)
                    Exit For
                End If
            Next
        End If
    End Sub

    Private Sub UpdateEnemyProjectiles(dt As Single)
        For i As Integer = _enemyProjectiles.Count - 1 To 0 Step -1
            Dim p As EnemyProjectileEntity = _enemyProjectiles(i)
            p.X += p.VelX * dt
            p.Y += p.VelY * dt
            p.Life -= dt

            If p.Life <= 0.0F OrElse p.X < 0.0F OrElse p.X > WorldWidth OrElse p.Y < 0.0F OrElse p.Y > WorldHeight Then
                _enemyProjectiles.RemoveAt(i)
                Continue For
            End If

            If _gameState = GameState.Playing AndAlso _player.InvulnTimer <= 0.0F AndAlso _player.DashTimer <= 0.0F Then
                Dim dx As Single = _player.X - p.X
                Dim dy As Single = _player.Y - p.Y
                Dim hitDist As Single = p.Radius + _player.Radius * 0.72F
                If dx * dx + dy * dy <= hitDist * hitDist Then
                    _enemyProjectiles.RemoveAt(i)
                    DamagePlayer(p.Damage)
                End If
            End If
        Next
    End Sub

    Private Sub SpawnDestructibleNearPlayer(minDist As Single, maxDist As Single)
        If _player Is Nothing Then
            Return
        End If
        Dim ang As Single = CSng(_rng.NextDouble() * Math.PI * 2.0)
        Dim dist As Single = minDist + CSng(_rng.NextDouble()) * Math.Max(10.0F, maxDist - minDist)
        Dim sx As Single = Math.Clamp(_player.X + MathF.Cos(ang) * dist, 90.0F, WorldWidth - 90.0F)
        Dim sy As Single = Math.Clamp(_player.Y + MathF.Sin(ang) * dist, 90.0F, WorldHeight - 90.0F)
        Dim kind As CrateKind = If(_rng.Next(100) < 55, CrateKind.QuartzCrystal, CrateKind.SupplyCrate)
        Dim hpVal As Integer = 36 + GetLevelDifficultyIndex() * 14

        _destructibles.Add(New DestructibleObjectEntity() With {
            .Id = _nextDestructibleId,
            .Kind = kind,
            .X = sx,
            .Y = sy,
            .Radius = If(kind = CrateKind.QuartzCrystal, 20.0F, 22.0F),
            .HP = hpVal,
            .MaxHP = hpVal,
            .PulsePhase = CSng(_rng.NextDouble() * Math.PI * 2.0)
        })
        _nextDestructibleId -= 1
    End Sub

    Private Sub UpdateDestructibles(dt As Single)
        For Each obj As DestructibleObjectEntity In _destructibles
            obj.PulsePhase += dt * 4.0F
            If obj.HitFlashTimer > 0.0F Then
                obj.HitFlashTimer = Math.Max(0.0F, obj.HitFlashTimer - dt)
            End If
        Next

        _destructibleSpawnTimer -= dt
        If _destructibleSpawnTimer <= 0.0F Then
            _destructibleSpawnTimer = 10.5F
            If _destructibles.Count < MaxDestructibles Then
                SpawnDestructibleNearPlayer(360.0F, 740.0F)
            End If
        End If
    End Sub

    Private Sub DamageDestructible(obj As DestructibleObjectEntity, index As Integer, amount As Integer)
        obj.HP -= amount
        obj.HitFlashTimer = 0.08F
        AddDamageText(obj.X, obj.Y - obj.Radius - 4.0F, amount.ToString(CultureInfo.InvariantCulture), Color.White, False, 0.45F)
        SpawnParticles(obj.X, obj.Y, 2, Color.FromArgb(170, 232, 255), 110.0F)

        If obj.HP <= 0 Then
            _orbHitCooldowns.Remove(obj.Id)
            _destructibles.RemoveAt(index)
            TriggerScreenShake(0.10F, 3.0F)
            SpawnDeathParticles(obj.X, obj.Y, False)

            Dim roll As Integer = _rng.Next(100)
            If roll < 35 Then
                AddExpOrb(obj.X, obj.Y, 25, True)
                _score += 150
            ElseIf roll < 57 Then
                SpawnSpecialPickup(PickupKind.SuperMagnet, obj.X, obj.Y)
            ElseIf roll < 70 Then
                SpawnSpecialPickup(PickupKind.MiniChest, obj.X, obj.Y)
            Else
                For i As Integer = 1 To 4
                    Dim ang As Single = CSng(i) * (MathF.PI * 0.5F)
                    AddExpOrb(obj.X + MathF.Cos(ang) * 14.0F, obj.Y + MathF.Sin(ang) * 14.0F, 18, False)
                Next
                AddNpGauge(10.0F)
                _score += 300
                AddDamageText(obj.X, obj.Y - 18.0F, "+300  +10% NP", Color.FromArgb(255, 224, 92), True, 0.9F)
            End If
        End If
    End Sub

    Private Sub UpdateExpOrbs(dt As Single)
        Dim magnetSq As Single = _player.MagnetRadius * _player.MagnetRadius

        For i As Integer = _expOrbs.Count - 1 To 0 Step -1
            Dim orb As ExpOrbEntity = _expOrbs(i)
            orb.BobPhase += dt * 4.5F

            Dim dx As Single = _player.X - orb.X
            Dim dy As Single = _player.Y - orb.Y
            Dim distSq As Single = dx * dx + dy * dy

            If distSq <= magnetSq Then
                orb.IsMagnetized = True
            End If

            If orb.IsMagnetized AndAlso distSq > 1.0F Then
                Dim dist As Single = MathF.Sqrt(distSq)
                orb.Speed = Math.Min(900.0F, orb.Speed + 660.0F * dt)
                orb.X += (dx / dist) * orb.Speed * dt
                orb.Y += (dy / dist) * orb.Speed * dt
            End If

            Dim pickupDist As Single = _player.Radius + 10.0F
            If distSq <= pickupDist * pickupDist Then
                If orb.IsHeal Then
                    Dim beforeHp As Integer = _player.HP
                    _player.HP = Math.Min(_player.MaxHP, _player.HP + orb.Value)
                    Dim healed As Integer = _player.HP - beforeHp
                    _damageTexts.Add(New DamageTextEntity() With {
                        .X = _player.X,
                        .Y = _player.Y - 24.0F,
                        .Text = String.Format(CultureInfo.InvariantCulture, "+{0} HP", Math.Max(healed, orb.Value)),
                        .Color = Color.FromArgb(95, 240, 145),
                        .IsCritOrBig = False
                    })
                    SpawnParticles(_player.X, _player.Y, 6, Color.FromArgb(95, 240, 145), 100.0F)
                Else
                    _player.Exp += orb.Value
                    _score += orb.Value
                    AddNpGauge(0.8F)
                    SoundManager.PlayExpPickup()
                End If

                _expOrbs.RemoveAt(i)
            End If
        Next

        If _gameState = GameState.Playing AndAlso _player.Exp >= _player.ExpToNext Then
            TriggerNextLevelUp()
        End If
    End Sub

    Private Sub SpawnSpecialPickup(kind As PickupKind, x As Single, y As Single)
        _specialPickups.Add(New SpecialPickupEntity() With {
            .Kind = kind,
            .X = Math.Clamp(x, 40.0F, WorldWidth - 40.0F),
            .Y = Math.Clamp(y, 40.0F, WorldHeight - 40.0F),
            .BobPhase = CSng(_rng.NextDouble() * Math.PI * 2.0),
            .PulsePhase = CSng(_rng.NextDouble() * Math.PI * 2.0)
        })
    End Sub

    Private Sub UpdateSpecialPickups(dt As Single)
        For i As Integer = _specialPickups.Count - 1 To 0 Step -1
            Dim item As SpecialPickupEntity = _specialPickups(i)
            item.BobPhase += dt * 4.2F
            item.PulsePhase += dt * 6.5F

            Dim dx As Single = _player.X - item.X
            Dim dy As Single = _player.Y - item.Y
            Dim distSq As Single = dx * dx + dy * dy

            If item.Kind = PickupKind.SuperMagnet AndAlso distSq <= 95.0F * 95.0F AndAlso distSq > 1.0F Then
                Dim d As Single = MathF.Sqrt(distSq)
                item.X += (dx / d) * 320.0F * dt
                item.Y += (dy / d) * 320.0F * dt
            End If

            Dim pickDist As Single = _player.Radius + If(item.Kind = PickupKind.SuperMagnet, 16.0F, 20.0F)
            If distSq <= pickDist * pickDist Then
                If item.Kind = PickupKind.SuperMagnet Then
                    For Each orb As ExpOrbEntity In _expOrbs
                        orb.IsMagnetized = True
                        orb.Speed = Math.Max(orb.Speed, 620.0F)
                    Next
                    SpawnParticles(item.X, item.Y, 12, Color.FromArgb(95, 220, 255), 180.0F)
                    SoundManager.PlayLevelUp()
                    AddDamageText(_player.X, _player.Y - 30.0F, "SUPER MAGNET!", Color.FromArgb(95, 225, 255), True, 1.0F)
                    ShowFloatingBanner("SUPER MAGNET!", Color.FromArgb(80, 215, 255), Color.FromArgb(16, 36, 62), 2.0F)
                    _specialPickups.RemoveAt(i)
                ElseIf item.Kind = PickupKind.MiniChest Then
                    _specialPickups.RemoveAt(i)
                    SpawnParticles(item.X, item.Y, 14, Color.FromArgb(165, 225, 255), 195.0F)
                    ShowFloatingBanner("TREASURE CHEST!", Color.FromArgb(145, 225, 255), Color.FromArgb(20, 34, 58), 1.8F)
                    OpenTreasureChest(2)
                    Exit For
                Else
                    _specialPickups.RemoveAt(i)
                    SpawnParticles(item.X, item.Y, 20, Color.FromArgb(255, 218, 78), 220.0F)
                    ShowFloatingBanner("BOSS CHEST!", Color.FromArgb(255, 218, 78), Color.FromArgb(52, 36, 16), 2.0F)
                    Dim count As Integer = If(_escapePhaseActive OrElse (_playMode = PlayMode.EndlessMode AndAlso (_bossCount Mod 3 = 0)), 5, 3)
                    OpenTreasureChest(count)
                    Exit For
                End If
            End If
        Next
    End Sub

    Private Sub UpdateEscapePhase(dt As Single)
        If Not _escapePortal.IsActive Then
            Return
        End If
        _escapePortal.AnimPhase += dt * 4.5F
        _escapeTimer = Math.Max(0.0F, _escapeTimer - dt)

        Dim dx As Single = _player.X - _escapePortal.X
        Dim dy As Single = _player.Y - _escapePortal.Y
        Dim enterR As Single = _escapePortal.Radius + _player.Radius * 0.5F
        If dx * dx + dy * dy <= enterR * enterR Then
            _escapePortal.ChargeProgress = Math.Min(1.0F, _escapePortal.ChargeProgress + dt)
        Else
            _escapePortal.ChargeProgress = Math.Max(0.0F, _escapePortal.ChargeProgress - dt * 0.6F)
        End If

        If _escapePortal.ChargeProgress >= 1.0F OrElse _escapeTimer <= 0.0F Then
            CompleteStageVictory()
        End If
    End Sub

    Private Sub RecordNewlyUnlockedPairs(unlocked As List(Of MasterServantPairSpec))
        If unlocked Is Nothing OrElse unlocked.Count = 0 Then
            Return
        End If
        Dim names As New List(Of String)(unlocked.Count)
        For Each p As MasterServantPairSpec In unlocked
            names.Add(p.MasterName & " + " & p.ServantName)
        Next
        _newlyUnlockedPairMessage = String.Join(", ", names)
    End Sub

    Private Sub CompleteStageVictory()
        _escapePhaseActive = False
        _escapePortal.IsActive = False
        If _playMode = PlayMode.EndlessMode Then
            _highScore.BestEndlessSeconds = Math.Max(_highScore.BestEndlessSeconds, Math.Max(0, CInt(Math.Floor(_elapsedTime))))
        End If
        _isNewRecord = ScoreManager.TryUpdateHighScore(_score, _elapsedTime, _killCount, _highScore)
        If _playMode = PlayMode.LevelMode Then
            ScoreManager.TryUpdateLevelCleared(_selectedGameLevel, _highScore)
        End If
        _lastEarnedQP = ScoreManager.AwardRunQP(_highScore, _score, _killCount, _elapsedTime, True)
        RecordNewlyUnlockedPairs(ScoreManager.SyncMilestonePairUnlocks(_highScore))
        SoundManager.PlayVictory()
        _gameState = GameState.Victory
        _pressedKeys.Clear()
        _dashRequested = False
    End Sub

    Private Sub OpenTreasureChest(rewardCount As Integer)
        _chestRewards.Clear()
        _highScore.TotalChestsOpened += 1
        For n As Integer = 1 To rewardCount
            BuildUpgradeOptions()
            Dim picked As UpgradeOption = Nothing
            For Each opt As UpgradeOption In _upgradeOptions
                If opt.Kind = UpgradeKind.Evolution Then
                    picked = opt
                    Exit For
                End If
            Next
            If picked Is Nothing AndAlso _upgradeOptions.Count > 0 Then
                picked = _upgradeOptions(_rng.Next(_upgradeOptions.Count))
            End If

            If picked IsNot Nothing Then
                Select Case picked.Kind
                    Case UpgradeKind.Weapon
                        _player.Weapons(picked.TargetKey) = picked.NextLevel
                        _chestRewards.Add(New ChestRewardItem() With {
                            .ItemKey = picked.TargetKey,
                            .Title = String.Format(CultureInfo.InvariantCulture, "{0}  Lv.{1}", picked.Title, picked.NextLevel),
                            .Category = "WEAPON",
                            .DetailText = picked.Description,
                            .ShortCode = GameKeys.GetItemShortCode(picked.TargetKey),
                            .AccentColor = picked.AccentColor,
                            .IsEvolution = False
                        })
                    Case UpgradeKind.Passive
                        _player.Passives(picked.TargetKey) = picked.NextLevel
                        If String.Equals(picked.TargetKey, GameKeys.PassiveTutangohan, StringComparison.OrdinalIgnoreCase) Then
                            _player.MaxHP += 18
                            _player.HP = Math.Min(_player.MaxHP, _player.HP + 18)
                        End If
                        _chestRewards.Add(New ChestRewardItem() With {
                            .ItemKey = picked.TargetKey,
                            .Title = String.Format(CultureInfo.InvariantCulture, "{0}  Lv.{1}", picked.Title, picked.NextLevel),
                            .Category = "PASSIVE",
                            .DetailText = picked.Description,
                            .ShortCode = GameKeys.GetItemShortCode(picked.TargetKey),
                            .AccentColor = picked.AccentColor,
                            .IsEvolution = False
                        })
                    Case UpgradeKind.Evolution
                        _player.Evolutions.Add(picked.TargetKey)
                        _highScore.TotalEvolutionsUnlocked += 1
                        TriggerEvolutionAwakeningVfx(picked.Title, picked.AccentColor)
                        _chestRewards.Add(New ChestRewardItem() With {
                            .ItemKey = picked.TargetKey,
                            .Title = picked.Title,
                            .Category = "EVOLUTION",
                            .DetailText = picked.Description,
                            .ShortCode = GameKeys.GetItemShortCode(picked.TargetKey),
                            .AccentColor = picked.AccentColor,
                            .IsEvolution = True
                        })
                    Case Else
                        _player.HP = Math.Min(_player.MaxHP, _player.HP + 25)
                        _score += 500
                        _chestRewards.Add(New ChestRewardItem() With {
                            .ItemKey = GameKeys.ConsumableGoldenApple,
                            .Title = GameKeys.ConsumableGoldenApple,
                            .Category = "BONUS",
                            .DetailText = "Restores +25 HP immediately and grants +500 Score.",
                            .ShortCode = "GA",
                            .AccentColor = Color.FromArgb(255, 215, 95),
                            .IsEvolution = False
                        })
                End Select
            End If
        Next

        If _chestRewards.Count > 0 AndAlso Not _chestRewards.Exists(Function(r) r.IsEvolution) Then
            AddShockwave(_player.X, _player.Y, 125.0F, 0.40F, Color.FromArgb(255, 218, 82))
            SpawnStarParticles(_player.X, _player.Y, 16, Color.FromArgb(255, 224, 96), 210.0F, 8.0F)
        End If

        _upgradeOptions.Clear()
        _selectedChestRewardIndex = 0
        _chestFlashTimer = 0.35F
        TriggerScreenShake(0.24F, 6.0F)
        If Not _chestRewards.Exists(Function(r) r.IsEvolution) Then
            SoundManager.PlayChestOpen()
        End If
        _gameState = GameState.ChestReward
        _pressedKeys.Clear()
        _dashRequested = False
    End Sub

    Private Sub CloseChestRewardModal()
        _chestRewards.Clear()
        _chestFlashTimer = 0.0F
        If _player.Exp >= _player.ExpToNext Then
            TriggerNextLevelUp()
        Else
            _gameState = GameState.Playing
        End If
    End Sub

    Private Sub SkipLevelUpChoice()
        If _skipRemaining <= 0 Then
            Return
        End If
        _skipRemaining -= 1
        _player.HP = Math.Min(_player.MaxHP, _player.HP + 15)
        _score += 300
        _damageTexts.Add(New DamageTextEntity() With {
            .X = _player.X,
            .Y = _player.Y - 26.0F,
            .Text = "+15 HP  +300",
            .Color = Color.FromArgb(145, 225, 255),
            .IsCritOrBig = True
        })
        _upgradeOptions.Clear()
        If _player.Exp >= _player.ExpToNext Then
            TriggerNextLevelUp()
        Else
            _gameState = GameState.Playing
        End If
    End Sub

    Private Sub TriggerBonusUpgradeMenu(title As String, subtitle As String)
        _upgradeOverlayTitle = title
        _upgradeOverlaySubtitle = subtitle
        BuildUpgradeOptions()
        SoundManager.PlayLevelUp()
        _gameState = GameState.LevelUp
        _pressedKeys.Clear()
        _dashRequested = False
    End Sub

    Private Sub TriggerNextLevelUp()
        _player.Exp -= _player.ExpToNext
        _player.Level += 1
        _player.ExpToNext = 14 + _player.Level * 10 + (_player.Level * _player.Level)

        _upgradeOverlayTitle = "LEVEL UP!"
        _upgradeOverlaySubtitle = "Choose an upgrade (Click a card or press 1, 2, 3)"
        BuildUpgradeOptions()
        SoundManager.PlayLevelUp()
        _gameState = GameState.LevelUp
        _pressedKeys.Clear()
        _dashRequested = False
    End Sub

    Private Sub BuildUpgradeOptions()
        _upgradeOptions.Clear()

        Dim evoPool As New List(Of UpgradeOption)()
        Dim normalPool As New List(Of UpgradeOption)()

        ' Check eligible Noble Phantasm evolutions
        For Each recipe As EvolutionRecipe In GameKeys.AllEvolutions
            If _player.Evolutions.Contains(recipe.EvolutionKey) Then
                Continue For
            End If
            If GetWeaponLevel(recipe.WeaponKey) >= MaxItemLevel AndAlso GetPassiveLevel(recipe.PassiveKey) >= 1 Then
                evoPool.Add(New UpgradeOption() With {
                    .Title = recipe.EvolutionKey,
                    .Subtitle = String.Format(CultureInfo.InvariantCulture, "EVOLUTION  [{0} + {1}]", recipe.WeaponKey, recipe.PassiveKey),
                    .Description = recipe.Description,
                    .Kind = UpgradeKind.Evolution,
                    .TargetKey = recipe.EvolutionKey,
                    .NextLevel = 6,
                    .AccentColor = recipe.AccentColor,
                    .HasSynergyPartner = True,
                    .SynergyHint = "NOBLE PHANTASM EVOLUTION"
                })
            End If
        Next

        ' Eligible Weapons (respecting 5-slot cap)
        For Each weaponKey As String In GameKeys.AllWeapons
            Dim recipe As EvolutionRecipe = GameKeys.FindEvolutionForWeapon(weaponKey)
            If recipe IsNot Nothing AndAlso _player.Evolutions.Contains(recipe.EvolutionKey) Then
                Continue For
            End If

            Dim currentLv As Integer = GetWeaponLevel(weaponKey)
            Dim canAddNew As Boolean = (_player.Weapons.Count < MaxWeaponSlots)
            If (currentLv > 0 AndAlso currentLv < MaxItemLevel) OrElse (currentLv = 0 AndAlso canAddNew) Then
                Dim nextLv As Integer = currentLv + 1
                Dim hasPartner As Boolean = (recipe IsNot Nothing AndAlso GetPassiveLevel(recipe.PassiveKey) >= 1)
                Dim clue As String = If(recipe IsNot Nothing,
                    String.Format(CultureInfo.InvariantCulture, "Evo: + {0} -> {1}{2}", recipe.PassiveKey, recipe.EvolutionKey, If(hasPartner, "  [OWNED]", "")),
                    String.Empty)

                normalPool.Add(New UpgradeOption() With {
                    .Title = weaponKey,
                    .Subtitle = If(currentLv = 0, "NEW WEAPON  [LV.1]", String.Format(CultureInfo.InvariantCulture, "WEAPON  [LV.{0} -> LV.{1}]", currentLv, nextLv)),
                    .Description = GameKeys.GetItemDescription(weaponKey, nextLv),
                    .Kind = UpgradeKind.Weapon,
                    .TargetKey = weaponKey,
                    .NextLevel = nextLv,
                    .AccentColor = GameKeys.GetItemColor(weaponKey),
                    .HasSynergyPartner = hasPartner,
                    .SynergyHint = clue
                })
            End If
        Next

        ' Eligible Passives (respecting 5-slot cap)
        For Each passiveKey As String In GameKeys.AllPassives
            Dim currentLv As Integer = GetPassiveLevel(passiveKey)
            Dim canAddNew As Boolean = (_player.Passives.Count < MaxPassiveSlots)
            If (currentLv > 0 AndAlso currentLv < MaxItemLevel) OrElse (currentLv = 0 AndAlso canAddNew) Then
                Dim nextLv As Integer = currentLv + 1
                Dim recipe As EvolutionRecipe = GameKeys.FindEvolutionForPassive(passiveKey)
                Dim hasPartner As Boolean = (recipe IsNot Nothing AndAlso GetWeaponLevel(recipe.WeaponKey) >= 1)
                Dim clue As String = If(recipe IsNot Nothing,
                    String.Format(CultureInfo.InvariantCulture, "Evo: + {0} -> {1}{2}", recipe.WeaponKey, recipe.EvolutionKey, If(hasPartner, "  [OWNED]", "")),
                    String.Empty)

                normalPool.Add(New UpgradeOption() With {
                    .Title = passiveKey,
                    .Subtitle = If(currentLv = 0, "NEW PASSIVE  [LV.1]", String.Format(CultureInfo.InvariantCulture, "PASSIVE  [LV.{0} -> LV.{1}]", currentLv, nextLv)),
                    .Description = GameKeys.GetItemDescription(passiveKey, nextLv),
                    .Kind = UpgradeKind.Passive,
                    .TargetKey = passiveKey,
                    .NextLevel = nextLv,
                    .AccentColor = GameKeys.GetItemColor(passiveKey),
                    .HasSynergyPartner = hasPartner,
                    .SynergyHint = clue
                })
            End If
        Next

        ShuffleList(evoPool)
        ShuffleList(normalPool)

        For Each evoOpt As UpgradeOption In evoPool
            If _upgradeOptions.Count < 3 Then
                _upgradeOptions.Add(evoOpt)
            End If
        Next

        For Each normOpt As UpgradeOption In normalPool
            If _upgradeOptions.Count < 3 Then
                _upgradeOptions.Add(normOpt)
            End If
        Next

        While _upgradeOptions.Count < 3
            If _upgradeOptions.Count = 0 OrElse (evoPool.Count = 0 AndAlso normalPool.Count = 0) Then
                _upgradeOptions.Add(New UpgradeOption() With {
                    .Title = GameKeys.ConsumableGoldenApple,
                    .Subtitle = "CONSUMABLE  [MAXED BONUS]",
                    .Description = GameKeys.GetItemDescription(GameKeys.ConsumableGoldenApple, 1),
                    .Kind = UpgradeKind.Consumable,
                    .TargetKey = GameKeys.ConsumableGoldenApple,
                    .NextLevel = 1,
                    .AccentColor = GameKeys.GetItemColor(GameKeys.ConsumableGoldenApple)
                })
            Else
                Exit While
            End If
        End While
    End Sub

    Private Sub ShuffleList(Of T)(items As List(Of T))
        For i As Integer = items.Count - 1 To 1 Step -1
            Dim j As Integer = _rng.Next(i + 1)
            Dim temp As T = items(i)
            items(i) = items(j)
            items(j) = temp
        Next
    End Sub

    Private Sub ApplyUpgradeOption(opt As UpgradeOption)
        Select Case opt.Kind
            Case UpgradeKind.Weapon
                _player.Weapons(opt.TargetKey) = opt.NextLevel
                TriggerWeaponPickupVfx(opt.Title, opt.NextLevel, opt.AccentColor)
            Case UpgradeKind.Passive
                _player.Passives(opt.TargetKey) = opt.NextLevel
                If String.Equals(opt.TargetKey, GameKeys.PassiveTutangohan, StringComparison.OrdinalIgnoreCase) Then
                    _player.MaxHP += 18
                    _player.HP = Math.Min(_player.MaxHP, _player.HP + 18)
                End If
                TriggerPassivePickupVfx(opt.TargetKey, opt.NextLevel, opt.AccentColor)
            Case UpgradeKind.Evolution
                _player.Evolutions.Add(opt.TargetKey)
                _highScore.TotalEvolutionsUnlocked += 1
                TriggerEvolutionAwakeningVfx(opt.Title, opt.AccentColor)
            Case UpgradeKind.Consumable
                _player.HP = Math.Min(_player.MaxHP, _player.HP + 30)
                _score += 500
                AddShockwave(_player.X, _player.Y, 92.0F, 0.30F, Color.FromArgb(255, 220, 95))
                SpawnStarParticles(_player.X, _player.Y, 12, Color.FromArgb(255, 224, 96), 175.0F, 7.5F)
                AddDamageText(_player.X, _player.Y - 28.0F, "+30 HP  +500", Color.FromArgb(255, 220, 95), True, 0.95F)
        End Select

        _upgradeOptions.Clear()
        If _player.Exp >= _player.ExpToNext Then
            TriggerNextLevelUp()
        Else
            _gameState = GameState.Playing
        End If
    End Sub

    Private Sub AddShockwave(x As Single, y As Single, maxRadius As Single, life As Single, color As Color)
        If _bossShockwaves.Count >= 42 Then
            _bossShockwaves.RemoveAt(0)
        End If
        _bossShockwaves.Add(New BossShockwaveEffect() With {
            .X = x,
            .Y = y,
            .MaxRadius = maxRadius,
            .Life = life,
            .MaxLife = life,
            .Color = color
        })
    End Sub

    Private Sub SpawnStarParticles(x As Single, y As Single, count As Integer, color As Color, maxSpeed As Single, Optional size As Single = 7.5F, Optional lifeBase As Single = 0.30F)
        For i As Integer = 1 To count
            If _particles.Count >= MaxParticles Then
                Exit For
            End If
            Dim ang As Single = CSng(_rng.NextDouble() * Math.PI * 2.0)
            Dim spd As Single = CSng(0.35 + _rng.NextDouble() * 0.65) * maxSpeed
            Dim life As Single = lifeBase + CSng(_rng.NextDouble() * 0.22)
            _particles.Add(New ParticleEntity() With {
                .X = x,
                .Y = y,
                .VelX = MathF.Cos(ang) * spd,
                .VelY = MathF.Sin(ang) * spd,
                .Size = size * CSng(0.78 + _rng.NextDouble() * 0.44),
                .Color = color,
                .Life = life,
                .MaxLife = life,
                .Shape = ParticleShape.Star
            })
        Next
    End Sub

    Private Sub TriggerEvolutionAwakeningVfx(title As String, accentColor As Color)
        _evoFlashTimer = 0.85F
        _evoFlashColor = accentColor
        AddShockwave(_player.X, _player.Y, 215.0F, 0.56F, Color.FromArgb(255, 224, 92))
        AddShockwave(_player.X, _player.Y, 155.0F, 0.44F, accentColor)
        AddShockwave(_player.X, _player.Y, 102.0F, 0.32F, Color.White)
        SpawnStarParticles(_player.X, _player.Y, 26, accentColor, 295.0F, 9.5F, 0.46F)
        SpawnStarParticles(_player.X, _player.Y, 16, Color.FromArgb(255, 244, 162), 240.0F, 8.5F, 0.42F)
        TriggerScreenShake(0.32F, 7.5F)
        SoundManager.PlayEvolution()
        ShowFloatingBanner("NOBLE PHANTASM EVOLVED: " & title.ToUpperInvariant(), accentColor, Color.FromArgb(46, 28, 14), 2.8F)
        AddDamageText(_player.X, _player.Y - 38.0F, title.ToUpperInvariant() & " AWAKENED!", accentColor, True, 1.35F)
    End Sub

    Private Sub TriggerPassivePickupVfx(targetKey As String, nextLevel As Integer, accentColor As Color)
        Dim callout As String
        Select Case targetKey
            Case GameKeys.PassiveBushidoManga : callout = String.Format(CultureInfo.InvariantCulture, "ATK +{0}%!", nextLevel * 15)
            Case GameKeys.PassiveAssassinMask : callout = String.Format(CultureInfo.InvariantCulture, "CRIT +{0}%!", nextLevel * 7)
            Case GameKeys.PassiveTutangohan : callout = "MAX HP & REGEN UP!"
            Case GameKeys.PassiveSparrowBounty : callout = String.Format(CultureInfo.InvariantCulture, "AREA +{0}%!", nextLevel * 16)
            Case GameKeys.PassiveGoldenOnigiri : callout = String.Format(CultureInfo.InvariantCulture, "SPEED +{0}%!", nextLevel * 10)
            Case GameKeys.PassiveSpecialDango : callout = "MAGNET RANGE UP!"
            Case GameKeys.PassiveChalice : callout = "NP CHARGE UP!"
            Case GameKeys.PassiveAltrium : callout = String.Format(CultureInfo.InvariantCulture, "COOLDOWN -{0}%!", nextLevel * 10)
            Case GameKeys.PassiveCheesecake : callout = String.Format(CultureInfo.InvariantCulture, "BOSS DMG +{0}%!", nextLevel * 14)
            Case GameKeys.PassivePumpkinLantern : callout = "AREA & ATK UP!"
            Case Else : callout = "PASSIVE UP!"
        End Select
        AddShockwave(_player.X, _player.Y, 98.0F, 0.34F, accentColor)
        SpawnStarParticles(_player.X, _player.Y, 14, accentColor, 188.0F, 7.6F, 0.34F)
        AddDamageText(_player.X, _player.Y - 36.0F, callout, accentColor, True, 1.05F)
    End Sub

    Private Sub TriggerWeaponPickupVfx(title As String, nextLevel As Integer, accentColor As Color)
        AddShockwave(_player.X, _player.Y, 84.0F, 0.28F, accentColor)
        SpawnStarParticles(_player.X, _player.Y, 10, accentColor, 165.0F, 7.0F, 0.30F)
        AddDamageText(_player.X, _player.Y - 32.0F, String.Format(CultureInfo.InvariantCulture, "{0} LV.{1}", title.ToUpperInvariant(), nextLevel), accentColor, True, 0.95F)
    End Sub

    Private Sub SpawnParticles(x As Single, y As Single, count As Integer, color As Color, maxSpeed As Single)
        For i As Integer = 1 To count
            If _particles.Count >= MaxParticles Then
                Exit For
            End If
            Dim ang As Single = CSng(_rng.NextDouble() * Math.PI * 2.0)
            Dim spd As Single = CSng(0.35 + _rng.NextDouble() * 0.65) * maxSpeed
            Dim life As Single = 0.22F + CSng(_rng.NextDouble() * 0.22)
            _particles.Add(New ParticleEntity() With {
                .X = x,
                .Y = y,
                .VelX = MathF.Cos(ang) * spd,
                .VelY = MathF.Sin(ang) * spd,
                .Size = 3.0F + CSng(_rng.NextDouble() * 3.5),
                .Color = color,
                .Life = life,
                .MaxLife = life,
                .Shape = ParticleShape.Circle
            })
        Next
    End Sub

    Private Sub SpawnDeathParticles(x As Single, y As Single, isBoss As Boolean)
        Dim count As Integer = If(isBoss, 18, _rng.Next(4, 7))
        For i As Integer = 0 To count - 1
            If _particles.Count >= MaxParticles Then
                Exit For
            End If
            Dim ang As Single = CSng(_rng.NextDouble() * Math.PI * 2.0)
            Dim isStar As Boolean = (i Mod 2 = 0)
            If isStar Then
                Dim spd As Single = CSng(0.45 + _rng.NextDouble() * 0.55) * If(isBoss, 220.0F, 130.0F)
                Dim life As Single = 0.28F + CSng(_rng.NextDouble() * 0.20)
                Dim starCol As Color = If(isBoss, Color.FromArgb(255, 220, 95), If(i Mod 4 = 0, Color.FromArgb(255, 232, 130), Color.FromArgb(215, 185, 255)))
                _particles.Add(New ParticleEntity() With {
                    .X = x,
                    .Y = y,
                    .VelX = MathF.Cos(ang) * spd,
                    .VelY = MathF.Sin(ang) * spd,
                    .Size = If(isBoss, 8.5F, 5.5F + CSng(_rng.NextDouble() * 2.5)),
                    .Color = starCol,
                    .Life = life,
                    .MaxLife = life,
                    .Shape = ParticleShape.Star
                })
            Else
                Dim spd As Single = 45.0F + CSng(_rng.NextDouble() * 40.0) * If(isBoss, 2.2F, 1.0F)
                Dim life As Single = 0.32F + CSng(_rng.NextDouble() * 0.16)
                Dim smokeCol As Color = If(isBoss, Color.FromArgb(245, 195, 195), Color.FromArgb(230, 235, 245))
                _particles.Add(New ParticleEntity() With {
                    .X = x + CSng(_rng.Next(-6, 7)),
                    .Y = y + CSng(_rng.Next(-6, 7)),
                    .VelX = MathF.Cos(ang) * spd,
                    .VelY = MathF.Sin(ang) * spd - 14.0F,
                    .Size = If(isBoss, 12.0F, 6.0F + CSng(_rng.NextDouble() * 3.5)),
                    .Color = smokeCol,
                    .Life = life,
                    .MaxLife = life,
                    .Shape = ParticleShape.Smoke
                })
            End If
        Next
    End Sub

    Private Sub UpdateEffects(dt As Single)
        For i As Integer = _afterimages.Count - 1 To 0 Step -1
            _afterimages(i).Life -= dt
            If _afterimages(i).Life <= 0.0F Then
                _afterimages.RemoveAt(i)
            End If
        Next

        For i As Integer = _bossShockwaves.Count - 1 To 0 Step -1
            _bossShockwaves(i).Life -= dt
            If _bossShockwaves(i).Life <= 0.0F Then
                _bossShockwaves.RemoveAt(i)
            End If
        Next

        For i As Integer = _particles.Count - 1 To 0 Step -1
            Dim pt As ParticleEntity = _particles(i)
            pt.Life -= dt
            If pt.Life <= 0.0F Then
                _particles.RemoveAt(i)
            Else
                pt.X += pt.VelX * dt
                pt.Y += pt.VelY * dt
                pt.VelX *= 0.94F
                pt.VelY *= 0.94F
            End If
        Next

        For i As Integer = _damageTexts.Count - 1 To 0 Step -1
            Dim txt As DamageTextEntity = _damageTexts(i)
            txt.Life -= dt
            If txt.Life <= 0.0F Then
                _damageTexts.RemoveAt(i)
            Else
                txt.Y += txt.VelY * dt
                txt.VelY *= 0.93F
            End If
        Next
    End Sub

    Private Sub InitWeatherParticles()
        _weatherParticles.Clear()
        Dim viewW As Single = Math.Max(640.0F, CSng(ClientSize.Width))
        Dim viewH As Single = Math.Max(480.0F, CSng(ClientSize.Height))
        For i As Integer = 1 To WeatherParticleCount
            _weatherParticles.Add(New WeatherParticle() With {
                .X = CSng(_rng.NextDouble()) * viewW,
                .Y = CSng(_rng.NextDouble()) * viewH,
                .VelX = -16.0F + CSng(_rng.NextDouble()) * 32.0F,
                .VelY = 26.0F + CSng(_rng.NextDouble()) * 42.0F,
                .Size = 2.5F + CSng(_rng.NextDouble()) * 4.0F,
                .Alpha = _rng.Next(110, 215),
                .Phase = CSng(_rng.NextDouble() * Math.PI * 2.0)
            })
        Next
    End Sub

    Private Sub UpdateWeatherParticles(dt As Single, camDx As Single, camDy As Single)
        Dim viewW As Single = Math.Max(320.0F, CSng(ClientSize.Width))
        Dim viewH As Single = Math.Max(240.0F, CSng(ClientSize.Height))
        Dim themeId As String = GetCurrentStage().Id

        For Each wp As WeatherParticle In _weatherParticles
            wp.Phase += dt * 2.6F
            Dim driftX As Single = wp.VelX + MathF.Sin(wp.Phase) * 14.0F
            Dim driftY As Single = If(themeId = "babylon" OrElse themeId = "singularity", -wp.VelY * 0.55F, wp.VelY)

            wp.X += driftX * dt - camDx * 0.45F
            wp.Y += driftY * dt - camDy * 0.45F

            If wp.X < -16.0F Then wp.X += viewW + 32.0F
            If wp.X > viewW + 16.0F Then wp.X -= viewW + 32.0F
            If wp.Y < -16.0F Then wp.Y += viewH + 32.0F
            If wp.Y > viewH + 16.0F Then wp.Y -= viewH + 32.0F
        Next
    End Sub

    Private Sub DrawWeatherParticles(g As Graphics)
        If _weatherParticles.Count = 0 Then
            Return
        End If

        Dim themeId As String = GetCurrentStage().Id
        Using fillBrush As New SolidBrush(Color.White),
              outlinePen As New Pen(Color.FromArgb(120, 145, 190, 235), 1.0F)
            For Each wp As WeatherParticle In _weatherParticles
                Dim a As Integer = Math.Clamp(wp.Alpha, 30, 235)
                Select Case themeId
                    Case "chaldea"
                        fillBrush.Color = Color.FromArgb(a, 252, 254, 255)
                        g.FillEllipse(fillBrush, wp.X - wp.Size * 0.5F, wp.Y - wp.Size * 0.5F, wp.Size, wp.Size)
                        g.DrawEllipse(outlinePen, wp.X - wp.Size * 0.5F, wp.Y - wp.Size * 0.5F, wp.Size, wp.Size)
                    Case "avalon"
                        fillBrush.Color = Color.FromArgb(a, 255, 212, 224)
                        g.FillEllipse(fillBrush, wp.X - wp.Size * 0.55F, wp.Y - wp.Size * 0.35F, wp.Size * 1.2F, wp.Size * 0.72F)
                    Case "babylon"
                        fillBrush.Color = Color.FromArgb(a, 255, 208, 92)
                        g.FillEllipse(fillBrush, wp.X - wp.Size * 0.45F, wp.Y - wp.Size * 0.45F, wp.Size * 0.9F, wp.Size * 0.9F)
                    Case "singularity"
                        fillBrush.Color = Color.FromArgb(a, 215, 138, 255)
                        g.FillEllipse(fillBrush, wp.X - wp.Size * 0.45F, wp.Y - wp.Size * 0.45F, wp.Size * 0.9F, wp.Size * 0.9F)
                    Case Else
                        fillBrush.Color = Color.FromArgb(CInt(a * 0.75F), 145, 205, 255)
                        g.FillEllipse(fillBrush, wp.X - wp.Size * 0.45F, wp.Y - wp.Size * 0.45F, wp.Size * 0.9F, wp.Size * 0.9F)
                End Select
            Next
        End Using
    End Sub

    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        ' Handled completely inside OnPaint with OptimizedDoubleBuffer to prevent flicker
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        Dim g As Graphics = e.Graphics
        g.CompositingQuality = CompositingQuality.HighSpeed
        g.InterpolationMode = InterpolationMode.NearestNeighbor
        g.PixelOffsetMode = PixelOffsetMode.Default
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

        If _gameState = GameState.TitleScreen OrElse _gameState = GameState.MainMenu OrElse _gameState = GameState.PlayerSelect OrElse _gameState = GameState.Shop OrElse _gameState = GameState.Missions OrElse _gameState = GameState.Profile Then
            If ClientSize.Width <= 1 OrElse ClientSize.Height <= 1 Then
                Return
            End If
            g.CompositingQuality = CompositingQuality.HighSpeed
            g.InterpolationMode = InterpolationMode.HighQualityBilinear
            g.PixelOffsetMode = PixelOffsetMode.HighQuality
            g.SmoothingMode = SmoothingMode.AntiAlias
            Select Case _gameState
                Case GameState.TitleScreen
                    DrawTitleScreen(g)
                Case GameState.MainMenu
                    DrawChaldeaTerminalBackground(g)
                    DrawMainMenu(g)
                    If _showHelpModal Then
                        DrawHelpModal(g)
                    End If
                Case GameState.PlayerSelect
                    DrawPlayerSelectBackground(g)
                    DrawPlayerSelectScreen(g)
                Case GameState.Shop
                    DrawPlayerSelectBackground(g)
                    DrawShopOverlay(g)
                Case GameState.Missions
                    DrawPlayerSelectBackground(g)
                    DrawMissionsOverlay(g)
                Case GameState.Profile
                    DrawPlayerSelectBackground(g)
                    DrawProfileOverlay(g)
            End Select
            Return
        End If

        Dim worldState As GraphicsState = g.Save()
        Dim shakeX As Integer = 0
        Dim shakeY As Integer = 0
        If _shakeTimer > 0.0F AndAlso _shakeIntensity > 0.0F AndAlso _gameState = GameState.Playing Then
            Dim amp As Integer = Math.Max(1, CInt(Math.Round(_shakeIntensity * Math.Min(1.0F, _shakeTimer * 4.0F))))
            shakeX = _rng.Next(-amp, amp + 1)
            shakeY = _rng.Next(-amp, amp + 1)
        End If
        Dim camIntX As Integer = CInt(Math.Round(_cameraX))
        Dim camIntY As Integer = CInt(Math.Round(_cameraY))
        g.TranslateTransform(CSng(-camIntX + shakeX), CSng(-camIntY + shakeY))

        g.SmoothingMode = SmoothingMode.None
        DrawArena(g, camIntX, camIntY)

        If _arenaDimAlpha > 1.0F Then
            Using dimArenaBrush As New SolidBrush(Color.FromArgb(Math.Clamp(CInt(Math.Round(_arenaDimAlpha)), 0, 140), 18, 22, 34))
                g.FillRectangle(dimArenaBrush, _cameraX - 40.0F, _cameraY - 40.0F, CSng(ClientSize.Width) + 80.0F, CSng(ClientSize.Height) + 80.0F)
            End Using
        End If

        g.SmoothingMode = SmoothingMode.AntiAlias
        DrawArenaHazards(g)
        DrawBossTelegraphs(g)
        DrawEscapePortal(g)

        g.SmoothingMode = SmoothingMode.HighSpeed
        DrawExpOrbs(g)
        DrawSpecialPickups(g)
        DrawDestructibles(g)
        DrawDashTrail(g)
        g.InterpolationMode = InterpolationMode.Bilinear
        DrawEnemies(g)
        DrawPartner(g)
        DrawPlayer(g)
        g.InterpolationMode = InterpolationMode.NearestNeighbor
        DrawParticles(g)

        g.SmoothingMode = SmoothingMode.AntiAlias
        DrawManaOrbs(g)
        DrawProjectiles(g)
        DrawEnemyProjectiles(g)
        DrawDamageTexts(g)

        g.Restore(worldState)

        g.SmoothingMode = SmoothingMode.AntiAlias
        DrawWeatherParticles(g)
        If _evoFlashTimer > 0.0F Then
            Dim flashRatio As Single = Math.Clamp(_evoFlashTimer / 0.85F, 0.0F, 1.0F)
            Dim veilAlpha As Integer = CInt(Math.Round(68.0F * flashRatio))
            Dim rimAlpha As Integer = CInt(Math.Round(185.0F * flashRatio))
            Using veilBrush As New SolidBrush(Color.FromArgb(veilAlpha, _evoFlashColor)),
                  outerRimPen As New Pen(Color.FromArgb(CInt(rimAlpha * 0.55F), Color.FromArgb(255, 224, 92)), 26.0F),
                  innerRimPen As New Pen(Color.FromArgb(rimAlpha, _evoFlashColor), 6.0F)
                g.FillRectangle(veilBrush, 0.0F, 0.0F, CSng(ClientSize.Width), CSng(ClientSize.Height))
                g.DrawRectangle(outerRimPen, 4.0F, 4.0F, CSng(ClientSize.Width) - 8.0F, CSng(ClientSize.Height) - 8.0F)
                g.DrawRectangle(innerRimPen, 8.0F, 8.0F, CSng(ClientSize.Width) - 16.0F, CSng(ClientSize.Height) - 16.0F)
            End Using
        End If
        DrawHud(g)
        If _battleStartBannerTimer > 0.0F AndAlso _gameState = GameState.Playing Then
            DrawBattleStartBanner(g)
        End If
        If _player.NpCutInTimer > 0.0F Then
            DrawNpCutInOverlay(g)
        End If

        Select Case _gameState
            Case GameState.LevelUp
                DrawLevelUpOverlay(g)
            Case GameState.ChestReward
                DrawChestRewardOverlay(g)
            Case GameState.Paused
                DrawPauseOverlay(g)
            Case GameState.GameOver
                DrawGameOverOverlay(g)
            Case GameState.Victory
                DrawVictoryOverlay(g)
        End Select
    End Sub

    Private Sub EnsureStageTileCache()
        If _stageTileCache IsNot Nothing AndAlso _cachedStageIndex = _selectedStageIndex Then
            Return
        End If

        If _stageTileCache IsNot Nothing Then
            _stageTileCache.Dispose()
            _stageTileCache = Nothing
        End If

        _cachedStageIndex = _selectedStageIndex
        Dim theme As StageTheme = GetCurrentStage()
        _stageTileCache = New Bitmap(StageTileSize, StageTileSize, PixelFormat.Format32bppPArgb)

        Using cg As Graphics = Graphics.FromImage(_stageTileCache)
            cg.SmoothingMode = SmoothingMode.None
            cg.PixelOffsetMode = PixelOffsetMode.Default

            If AssetManager.BackgroundImage IsNot Nothing AndAlso _selectedStageIndex = 0 Then
                cg.DrawImage(AssetManager.BackgroundImage, 0, 0, StageTileSize, StageTileSize)
                Using veilBrush As New SolidBrush(Color.FromArgb(120, 10, 12, 20))
                    cg.FillRectangle(veilBrush, 0, 0, StageTileSize, StageTileSize)
                End Using
            Else
                Using bgBrush As New SolidBrush(theme.BaseColor),
                      tileBrush As New SolidBrush(theme.TileColor)
                    cg.FillRectangle(bgBrush, 0, 0, StageTileSize, StageTileSize)

                    ' Checkerboard flagstones / terrain patches
                    Dim block As Integer = GridCellSize * 2
                    For y As Integer = 0 To StageTileSize - 1 Step block
                        For x As Integer = 0 To StageTileSize - 1 Step block
                            If ((x \ block) + (y \ block)) Mod 2 = 0 Then
                                cg.FillRectangle(tileBrush, x + 2, y + 2, block - 4, block - 4)
                            End If
                        Next
                    Next
                End Using
            End If

            ' Sharp 1px/2px grid lines without anti-alias blur
            Using minorPen As New Pen(theme.GridMinorColor, 1.0F),
                  majorPen As New Pen(theme.GridMajorColor, 2.0F)
                Dim idx As Integer = 0
                For x As Integer = 0 To StageTileSize - 1 Step GridCellSize
                    cg.DrawLine(If(idx Mod 4 = 0, majorPen, minorPen), x, 0, x, StageTileSize)
                    idx += 1
                Next

                idx = 0
                For y As Integer = 0 To StageTileSize - 1 Step GridCellSize
                    cg.DrawLine(If(idx Mod 4 = 0, majorPen, minorPen), 0, y, StageTileSize, y)
                    idx += 1
                Next
            End Using

            ' Stage-specific seamless terrain motifs with anti-aliasing
            cg.SmoothingMode = SmoothingMode.AntiAlias
            Select Case theme.Id
                Case "chaldea"
                    Using baseSnow As New SolidBrush(Color.FromArgb(204, 214, 232)),
                          driftBrush As New SolidBrush(Color.FromArgb(170, 234, 240, 250)),
                          shadowSnowBrush As New SolidBrush(Color.FromArgb(120, 152, 168, 198)),
                          ripplePen As New Pen(Color.FromArgb(145, 162, 178, 206), 1.6F),
                          crystalPen As New Pen(Color.FromArgb(110, theme.AccentColor), 1.3F)
                        cg.FillRectangle(baseSnow, 0, 0, StageTileSize, StageTileSize)
                        cg.FillEllipse(driftBrush, 18, 28, 146, 52)
                        cg.FillEllipse(driftBrush, 202, 214, 154, 54)
                        cg.FillEllipse(shadowSnowBrush, 142, 128, 86, 26)
                        cg.FillEllipse(shadowSnowBrush, 36, 294, 96, 28)

                        cg.DrawArc(ripplePen, 28, 90, 96, 24, 10, 140)
                        cg.DrawArc(ripplePen, 224, 134, 110, 26, 200, 140)
                        cg.DrawArc(ripplePen, 92, 316, 118, 24, 15, 130)

                        For i As Integer = 0 To 5
                            Dim cx As Integer = ((i * 119 + 44) Mod (StageTileSize - 48)) + 24
                            Dim cy As Integer = ((i * 157 + 36) Mod (StageTileSize - 48)) + 24
                            cg.DrawLine(crystalPen, cx - 5, cy, cx + 5, cy)
                            cg.DrawLine(crystalPen, cx, cy - 5, cx, cy + 5)
                            cg.DrawLine(crystalPen, cx - 3, cy - 3, cx + 3, cy + 3)
                            cg.DrawLine(crystalPen, cx - 3, cy + 3, cx + 3, cy - 3)
                        Next
                    End Using

                Case "avalon"
                    Using grassPen As New Pen(Color.FromArgb(80, theme.AccentColor), 1.6F),
                          petalBrush As New SolidBrush(Color.FromArgb(110, theme.DecorColor))
                        For i As Integer = 0 To 11
                            Dim gx As Integer = ((i * 89 + 24) Mod (StageTileSize - 32)) + 16
                            Dim gy As Integer = ((i * 137 + 18) Mod (StageTileSize - 32)) + 16
                            cg.DrawLine(grassPen, gx, gy, gx - 4, gy - 8)
                            cg.DrawLine(grassPen, gx, gy, gx + 4, gy - 7)
                            If i Mod 2 = 0 Then
                                cg.FillEllipse(petalBrush, gx + 8, gy - 4, 6, 6)
                            End If
                        Next
                    End Using

                Case "babylon"
                    Using inlayPen As New Pen(Color.FromArgb(65, theme.AccentColor), 1.4F),
                          motifBrush As New SolidBrush(Color.FromArgb(45, theme.DecorColor))
                        For y As Integer = 0 To StageTileSize - 1 Step 192
                            For x As Integer = 0 To StageTileSize - 1 Step 192
                                cg.DrawRectangle(inlayPen, x + 10, y + 10, 172, 172)
                                cg.FillEllipse(motifBrush, x + 84, y + 84, 24, 24)
                            Next
                        Next
                    End Using

                Case "singularity"
                    Using riftPen As New Pen(Color.FromArgb(75, theme.DecorColor), 1.8F),
                          starBrush As New SolidBrush(Color.FromArgb(145, theme.AccentColor))
                        cg.DrawLine(riftPen, 28, 40, 130, 118)
                        cg.DrawLine(riftPen, 130, 118, 172, 224)
                        cg.DrawLine(riftPen, 240, 62, 326, 152)
                        cg.DrawLine(riftPen, 82, 290, 214, 342)
                        For i As Integer = 0 To 15
                            Dim sx As Integer = (i * 113 + 31) Mod StageTileSize
                            Dim sy As Integer = (i * 79 + 19) Mod StageTileSize
                            cg.FillEllipse(starBrush, sx, sy, 4, 4)
                        Next
                    End Using

                Case Else
                    Using crackPen As New Pen(Color.FromArgb(60, theme.DecorColor), 1.5F),
                          runeBrush As New SolidBrush(Color.FromArgb(55, theme.AccentColor))
                        cg.DrawLine(crackPen, 42, 54, 88, 92)
                        cg.DrawLine(crackPen, 220, 140, 276, 168)
                        cg.DrawLine(crackPen, 112, 274, 154, 318)
                        cg.FillEllipse(runeBrush, 186, 186, 10, 10)
                        cg.FillEllipse(runeBrush, 68, 304, 8, 8)
                    End Using
            End Select
        End Using
    End Sub

    Private Sub DrawScrollingMenuBackground(g As Graphics, scrollX As Integer, scrollY As Integer)
        EnsureStageTileCache()
        If _stageTileCache Is Nothing Then
            Return
        End If

        Dim viewW As Integer = ClientSize.Width
        Dim viewH As Integer = ClientSize.Height
        For ty As Integer = -scrollY To viewH Step StageTileSize
            For tx As Integer = -scrollX To viewW Step StageTileSize
                g.DrawImage(_stageTileCache, tx, ty, StageTileSize, StageTileSize)
            Next
        Next
    End Sub

    Private Sub DrawArenaTiles(g As Graphics, originX As Integer, originY As Integer, spanW As Integer, spanH As Integer)
        EnsureStageTileCache()
        If _stageTileCache Is Nothing Then
            Return
        End If

        Dim startTileX As Integer = (originX \ StageTileSize) * StageTileSize - StageTileSize
        Dim startTileY As Integer = (originY \ StageTileSize) * StageTileSize - StageTileSize
        Dim endX As Integer = originX + spanW + StageTileSize
        Dim endY As Integer = originY + spanH + StageTileSize

        For ty As Integer = startTileY To endY Step StageTileSize
            For tx As Integer = startTileX To endX Step StageTileSize
                g.DrawImage(_stageTileCache, tx, ty, StageTileSize, StageTileSize)
            Next
        Next
    End Sub

    Private Sub DrawArena(g As Graphics, camIntX As Integer, camIntY As Integer)
        DrawArenaTiles(g, camIntX, camIntY, ClientSize.Width, ClientSize.Height)

        Dim theme As StageTheme = GetCurrentStage()
        g.SmoothingMode = SmoothingMode.AntiAlias
        DrawWorldLandmarks(g, theme)

        ' World boundary glowing / snow wall
        Dim wallWidth As Single = If(theme.IsLightTheme, 16.0F, 8.0F)
        Dim wallAlpha As Integer = If(theme.IsLightTheme, 160, 90)
        Using borderGlowPen As New Pen(Color.FromArgb(wallAlpha, If(theme.IsLightTheme, Color.FromArgb(245, 250, 255), theme.BorderColor)), wallWidth),
              borderPen As New Pen(theme.BorderColor, 3.0F)
            g.DrawRectangle(borderGlowPen, 4.0F, 4.0F, WorldWidth - 8.0F, WorldHeight - 8.0F)
            g.DrawRectangle(borderPen, 4.0F, 4.0F, WorldWidth - 8.0F, WorldHeight - 8.0F)
        End Using
    End Sub

    Private Sub DrawWorldLandmarks(g As Graphics, theme As StageTheme)
        Dim viewLeft As Single = _cameraX - 200.0F
        Dim viewRight As Single = _cameraX + CSng(ClientSize.Width) + 200.0F
        Dim viewTop As Single = _cameraY - 200.0F
        Dim viewBottom As Single = _cameraY + CSng(ClientSize.Height) + 200.0F

        If theme.Id = "chaldea" Then
            Using outlinePen As New Pen(Color.FromArgb(42, 50, 68), 2.2F),
                  rockBrush As New SolidBrush(Color.FromArgb(90, 100, 122)),
                  shadeBrush As New SolidBrush(Color.FromArgb(143, 155, 184)),
                  snowBrush As New SolidBrush(Color.FromArgb(245, 248, 255)),
                  trunkBrush As New SolidBrush(Color.FromArgb(52, 58, 76)),
                  pineShadeBrush As New SolidBrush(Color.FromArgb(186, 206, 232))
                For Each lm As WorldLandmark In _landmarks
                    If lm.X < viewLeft OrElse lm.X > viewRight OrElse lm.Y < viewTop OrElse lm.Y > viewBottom Then
                        Continue For
                    End If

                    If lm.VariantIndex = 1 Then
                        ' Riyo-style snowdrift cliff outcrop
                        Dim rw As Single = lm.Radius * 1.15F
                        Dim rh As Single = lm.Radius * 0.65F
                        g.FillEllipse(rockBrush, lm.X - rw * 0.55F, lm.Y - rh * 0.10F, rw * 1.1F, rh * 0.72F)
                        g.DrawEllipse(outlinePen, lm.X - rw * 0.55F, lm.Y - rh * 0.10F, rw * 1.1F, rh * 0.72F)
                        g.FillEllipse(shadeBrush, lm.X - rw * 0.50F, lm.Y - rh * 0.34F, rw, rh * 0.68F)
                        g.FillEllipse(snowBrush, lm.X - rw * 0.46F, lm.Y - rh * 0.42F, rw * 0.92F, rh * 0.54F)
                        g.DrawEllipse(outlinePen, lm.X - rw * 0.46F, lm.Y - rh * 0.42F, rw * 0.92F, rh * 0.54F)
                    Else
                        ' Riyo-style snowy pine tree / central chaldea snow mound
                        Dim tr As Single = lm.Radius * 0.46F
                        g.FillRectangle(trunkBrush, lm.X - 6.0F, lm.Y + tr * 0.35F, 12.0F, 18.0F)
                        g.DrawRectangle(outlinePen, lm.X - 6.0F, lm.Y + tr * 0.35F, 12.0F, 18.0F)
                        For tier As Integer = 0 To 2
                            Dim tierY As Single = lm.Y + CSng(2 - tier) * 14.0F - tr * 0.65F
                            Dim tierW As Single = tr * (1.15F - CSng(tier) * 0.22F)
                            Dim tierPts As PointF() = {
                                New PointF(lm.X, tierY - 22.0F),
                                New PointF(lm.X + tierW, tierY + 12.0F),
                                New PointF(lm.X - tierW, tierY + 12.0F)
                            }
                            g.FillPolygon(If(tier Mod 2 = 0, pineShadeBrush, snowBrush), tierPts)
                            g.DrawPolygon(outlinePen, tierPts)
                        Next
                    End If
                Next
            End Using
            Return
        End If

        Using outerPen As New Pen(Color.FromArgb(65, theme.AccentColor), 2.2F),
              innerPen As New Pen(Color.FromArgb(45, theme.DecorColor), 1.4F),
              fillBrush As New SolidBrush(Color.FromArgb(16, theme.AccentColor))
            For Each lm As WorldLandmark In _landmarks
                If lm.X < viewLeft OrElse lm.X > viewRight OrElse lm.Y < viewTop OrElse lm.Y > viewBottom Then
                    Continue For
                End If

                Dim r As Single = lm.Radius
                g.FillEllipse(fillBrush, lm.X - r, lm.Y - r, r * 2.0F, r * 2.0F)
                g.DrawEllipse(outerPen, lm.X - r, lm.Y - r, r * 2.0F, r * 2.0F)
                g.DrawEllipse(innerPen, lm.X - r * 0.65F, lm.Y - r * 0.65F, r * 1.3F, r * 1.3F)

                If lm.VariantIndex = 0 Then
                    Dim diag As Single = r * 0.707F
                    g.DrawLine(innerPen, lm.X - r, lm.Y, lm.X + r, lm.Y)
                    g.DrawLine(innerPen, lm.X, lm.Y - r, lm.X, lm.Y + r)
                    g.DrawLine(innerPen, lm.X - diag, lm.Y - diag, lm.X + diag, lm.Y + diag)
                    g.DrawLine(innerPen, lm.X - diag, lm.Y + diag, lm.X + diag, lm.Y - diag)
                End If
            Next
        End Using
    End Sub

    Private Sub DrawExpOrbs(g As Graphics)
        If _expOrbs.Count = 0 Then
            Return
        End If

        Dim cullLeft As Single = _cameraX - 40.0F
        Dim cullRight As Single = _cameraX + CSng(ClientSize.Width) + 40.0F
        Dim cullTop As Single = _cameraY - 40.0F
        Dim cullBottom As Single = _cameraY + CSng(ClientSize.Height) + 40.0F

        Dim diamond(3) As PointF
        Using healGlowBrush As New SolidBrush(Color.FromArgb(75, 80, 245, 145)),
              healCoreBrush As New SolidBrush(Color.FromArgb(90, 235, 138)),
              whiteBrush As New SolidBrush(Color.White),
              smallGlowBrush As New SolidBrush(Color.FromArgb(70, 88, 198, 255)),
              smallCoreBrush As New SolidBrush(Color.FromArgb(88, 198, 255)),
              largeGlowBrush As New SolidBrush(Color.FromArgb(70, 255, 208, 78)),
              largeCoreBrush As New SolidBrush(Color.FromArgb(255, 208, 78))

            For Each orb As ExpOrbEntity In _expOrbs
                If orb.X < cullLeft OrElse orb.X > cullRight OrElse orb.Y < cullTop OrElse orb.Y > cullBottom Then
                    Continue For
                End If

                Dim bobY As Single = MathF.Sin(orb.BobPhase) * 2.0F
                Dim cy As Single = orb.Y + bobY

                If orb.IsHeal Then
                    g.FillEllipse(healGlowBrush, orb.X - 11.0F, cy - 11.0F, 22.0F, 22.0F)
                    g.FillEllipse(healCoreBrush, orb.X - 7.5F, cy - 7.5F, 15.0F, 15.0F)
                    g.FillRectangle(whiteBrush, orb.X - 4.0F, cy - 1.3F, 8.0F, 2.6F)
                    g.FillRectangle(whiteBrush, orb.X - 1.3F, cy - 4.0F, 2.6F, 8.0F)
                Else
                    Dim isLarge As Boolean = (orb.Value >= 15)
                    Dim r As Single = If(isLarge, 7.8F, 5.8F)
                    diamond(0) = New PointF(orb.X, cy - r)
                    diamond(1) = New PointF(orb.X + r * 0.8F, cy)
                    diamond(2) = New PointF(orb.X, cy + r)
                    diamond(3) = New PointF(orb.X - r * 0.8F, cy)

                    g.FillEllipse(If(isLarge, largeGlowBrush, smallGlowBrush), orb.X - r * 1.4F, cy - r * 1.4F, r * 2.8F, r * 2.8F)
                    g.FillPolygon(If(isLarge, largeCoreBrush, smallCoreBrush), diamond)
                End If
            Next
        End Using
    End Sub

    Private Sub DrawDashTrail(g As Graphics)
        For Each ghost As DashAfterimage In _afterimages
            Dim ratio As Single = Math.Clamp(ghost.Life / ghost.MaxLife, 0.0F, 1.0F)

            If AssetManager.PlayerVariant IsNot Nothing Then
                AssetManager.DrawSpriteVariant(g, AssetManager.PlayerVariant, ghost.X, ghost.Y - 8.0F, 74.0F, ghost.FacingLeft, False, 0.45F * ratio)
            Else
                Dim alphaFill As Integer = CInt(Math.Round(135.0F * ratio))
                Dim alphaStreak As Integer = CInt(Math.Round(90.0F * ratio))

                Dim savedState As GraphicsState = g.Save()
                g.TranslateTransform(ghost.X, ghost.Y)
                g.ScaleTransform(If(ghost.FacingLeft, -1.32F, 1.32F), 1.32F)

                Using streakBrush As New SolidBrush(Color.FromArgb(alphaStreak, 95, 210, 255)),
                      bodyBrush As New SolidBrush(Color.FromArgb(alphaFill, 80, 175, 255)),
                      headBrush As New SolidBrush(Color.FromArgb(alphaFill, 175, 230, 255))
                    g.FillEllipse(streakBrush, -24.0F, -10.0F, 34.0F, 26.0F)
                    g.FillEllipse(bodyBrush, -11.0F, -1.0F, 22.0F, 19.0F)
                    g.FillEllipse(headBrush, -13.0F, -22.0F, 26.0F, 24.0F)
                End Using

                g.Restore(savedState)
            End If
        Next
    End Sub

    Private Sub DrawManaOrbs(g As Graphics)
        Dim orbCount As Integer
        Dim orbitRadius As Single
        Dim orbSpeed As Single
        Dim orbSize As Single
        Dim damage As Integer
        Dim rehitCd As Single
        Dim knockback As Single
        GetManaOrbParams(orbCount, orbitRadius, orbSpeed, orbSize, damage, rehitCd, knockback, GetDamageMultiplier(), GetAreaMultiplier())

        If orbCount <= 0 Then
            Return
        End If

        Dim isRamesseum As Boolean = _player.Evolutions.Contains(GameKeys.EvoRamesseum)
        If isRamesseum Then
            Using ringGlowPen As New Pen(Color.FromArgb(65, 255, 198, 62), 11.0F),
                  ringPen As New Pen(Color.FromArgb(175, 255, 224, 96), 3.0F),
                  innerRunicPen As New Pen(Color.FromArgb(120, 255, 244, 175), 1.6F),
                  tetherPen As New Pen(Color.FromArgb(115, 255, 222, 92), 2.2F)
                innerRunicPen.DashStyle = DashStyle.Dash
                g.DrawEllipse(ringGlowPen, _player.X - orbitRadius, _player.Y - orbitRadius, orbitRadius * 2.0F, orbitRadius * 2.0F)
                g.DrawEllipse(ringPen, _player.X - orbitRadius, _player.Y - orbitRadius, orbitRadius * 2.0F, orbitRadius * 2.0F)
                g.DrawEllipse(innerRunicPen, _player.X - orbitRadius * 0.84F, _player.Y - orbitRadius * 0.84F, orbitRadius * 1.68F, orbitRadius * 1.68F)
                Dim polyPts(orbCount - 1) As PointF
                For idxP As Integer = 0 To orbCount - 1
                    Dim aP As Single = _manaOrbAngle + CSng(idxP) * (MathF.PI * 2.0F / CSng(orbCount))
                    polyPts(idxP) = New PointF(_player.X + MathF.Cos(aP) * orbitRadius, _player.Y + MathF.Sin(aP) * orbitRadius)
                Next
                g.DrawPolygon(tetherPen, polyPts)
            End Using
            Using glowBrush As New SolidBrush(Color.FromArgb(112, 255, 210, 72)),
                  pyrBrush As New SolidBrush(Color.FromArgb(250, 245, 194, 68)),
                  darkPyrBrush As New SolidBrush(Color.FromArgb(240, 198, 132, 34)),
                  inkPen As New Pen(Color.FromArgb(245, 48, 34, 42), 1.6F),
                  flarePen As New Pen(Color.FromArgb(185, 255, 245, 168), 1.8F),
                  coreBrush As New SolidBrush(Color.FromArgb(255, 252, 202))
                For i As Integer = 0 To orbCount - 1
                    Dim ang As Single = _manaOrbAngle + CSng(i) * (MathF.PI * 2.0F / CSng(orbCount))
                    Dim ox As Single = _player.X + MathF.Cos(ang) * orbitRadius
                    Dim oy As Single = _player.Y + MathF.Sin(ang) * orbitRadius
                    Dim s As Single = orbSize * 1.08F
                    g.FillEllipse(glowBrush, ox - s * 1.65F, oy - s * 1.65F, s * 3.3F, s * 3.3F)
                    g.DrawLine(flarePen, ox - s * 1.45F, oy, ox + s * 1.45F, oy)
                    g.DrawLine(flarePen, ox, oy - s * 1.45F, ox, oy + s * 1.45F)
                    Dim topPyr As PointF() = {New PointF(ox - s * 0.85F, oy - s), New PointF(ox + s * 0.85F, oy - s), New PointF(ox, oy)}
                    Dim botPyr As PointF() = {New PointF(ox - s * 0.85F, oy + s), New PointF(ox + s * 0.85F, oy + s), New PointF(ox, oy)}
                    g.FillPolygon(pyrBrush, topPyr)
                    g.FillPolygon(darkPyrBrush, New PointF() {New PointF(ox, oy - s), New PointF(ox + s * 0.85F, oy - s), New PointF(ox, oy)})
                    g.DrawPolygon(inkPen, topPyr)
                    g.FillPolygon(pyrBrush, botPyr)
                    g.FillPolygon(darkPyrBrush, New PointF() {New PointF(ox, oy + s), New PointF(ox + s * 0.85F, oy + s), New PointF(ox, oy)})
                    g.DrawPolygon(inkPen, botPyr)
                    g.FillEllipse(coreBrush, ox - 4.2F, oy - 4.2F, 8.4F, 8.4F)
                Next
            End Using
        Else
            Using ringGlowPen As New Pen(Color.FromArgb(46, 175, 205, 255), 5.0F),
                  ringPen As New Pen(Color.FromArgb(95, 225, 232, 252), 1.4F)
                g.DrawEllipse(ringGlowPen, _player.X - orbitRadius, _player.Y - orbitRadius, orbitRadius * 2.0F, orbitRadius * 2.0F)
                g.DrawEllipse(ringPen, _player.X - orbitRadius, _player.Y - orbitRadius, orbitRadius * 2.0F, orbitRadius * 2.0F)
            End Using
            Using trailBrush1 As New SolidBrush(Color.FromArgb(52, 165, 218, 255)),
                  trailBrush2 As New SolidBrush(Color.FromArgb(28, 195, 165, 255)),
                  auraBrush As New SolidBrush(Color.FromArgb(95, 175, 222, 255)),
                  sheetBrush As New SolidBrush(Color.FromArgb(248, 248, 246, 255)),
                  inkPen As New Pen(Color.FromArgb(235, 45, 34, 48), 1.6F),
                  eyeBrush As New SolidBrush(Color.FromArgb(255, 36, 28, 42)),
                  eyeGlint As New SolidBrush(Color.FromArgb(230, 118, 235, 255))
                For i As Integer = 0 To orbCount - 1
                    Dim ang As Single = _manaOrbAngle + CSng(i) * (MathF.PI * 2.0F / CSng(orbCount))
                    Dim ox As Single = _player.X + MathF.Cos(ang) * orbitRadius
                    Dim oy As Single = _player.Y + MathF.Sin(ang) * orbitRadius
                    Dim s As Single = orbSize
                    Dim tAng1 As Single = ang - 0.14F
                    Dim tAng2 As Single = ang - 0.27F
                    g.FillEllipse(trailBrush2, _player.X + MathF.Cos(tAng2) * orbitRadius - s * 0.65F, _player.Y + MathF.Sin(tAng2) * orbitRadius - s * 0.65F, s * 1.3F, s * 1.3F)
                    g.FillEllipse(trailBrush1, _player.X + MathF.Cos(tAng1) * orbitRadius - s * 0.85F, _player.Y + MathF.Sin(tAng1) * orbitRadius - s * 0.85F, s * 1.7F, s * 1.7F)
                    g.FillEllipse(auraBrush, ox - s * 1.50F, oy - s * 1.50F, s * 3.0F, s * 3.0F)
                    Dim ghostPts As PointF() = {
                        New PointF(ox - s * 0.78F, oy + s * 0.80F),
                        New PointF(ox - s * 0.78F, oy - s * 0.25F),
                        New PointF(ox - s * 0.45F, oy - s * 0.85F),
                        New PointF(ox, oy - s * 1.0F),
                        New PointF(ox + s * 0.45F, oy - s * 0.85F),
                        New PointF(ox + s * 0.78F, oy - s * 0.25F),
                        New PointF(ox + s * 0.78F, oy + s * 0.80F),
                        New PointF(ox + s * 0.35F, oy + s * 0.95F),
                        New PointF(ox, oy + s * 0.76F),
                        New PointF(ox - s * 0.35F, oy + s * 0.95F)
                    }
                    g.FillPolygon(sheetBrush, ghostPts)
                    g.DrawPolygon(inkPen, ghostPts)
                    g.FillEllipse(eyeBrush, ox - s * 0.42F, oy - s * 0.38F, s * 0.28F, s * 0.34F)
                    g.FillEllipse(eyeBrush, ox + s * 0.14F, oy - s * 0.38F, s * 0.28F, s * 0.34F)
                    g.FillEllipse(eyeGlint, ox - s * 0.36F, oy - s * 0.32F, s * 0.14F, s * 0.16F)
                    g.FillEllipse(eyeGlint, ox + s * 0.20F, oy - s * 0.32F, s * 0.14F, s * 0.16F)
                Next
            End Using
        End If
    End Sub

    Private Sub DrawArenaHazards(g As Graphics)
        If _arenaHazards.Count = 0 Then
            Return
        End If

        Dim cullLeft As Single = _cameraX - 180.0F
        Dim cullRight As Single = _cameraX + CSng(ClientSize.Width) + 180.0F
        Dim cullTop As Single = _cameraY - 180.0F
        Dim cullBottom As Single = _cameraY + CSng(ClientSize.Height) + 180.0F

        For Each hz As ArenaHazardEntity In _arenaHazards
            If hz.X < cullLeft OrElse hz.X > cullRight OrElse hz.Y < cullTop OrElse hz.Y > cullBottom Then
                Continue For
            End If

            Dim r As Single = hz.Radius
            Dim baseCol As Color
            Select Case hz.Kind
                Case ArenaHazardKind.FrostZone : baseCol = Color.FromArgb(95, 215, 255)
                Case ArenaHazardKind.FlamePillar : baseCol = Color.FromArgb(255, 92, 58)
                Case ArenaHazardKind.FaeBloom : baseCol = Color.FromArgb(108, 240, 175)
                Case ArenaHazardKind.GateVolley : baseCol = Color.FromArgb(255, 215, 78)
                Case Else : baseCol = Color.FromArgb(205, 118, 255)
            End Select

            If hz.TelegraphTimer > 0.0F Then
                Dim dur As Single = Math.Max(0.05F, hz.MaxTelegraph)
                Dim prog As Single = Math.Clamp(1.0F - (hz.TelegraphTimer / dur), 0.0F, 1.0F)
                Dim innerR As Single = Math.Max(4.0F, r * prog)
                Using fillWarn As New SolidBrush(Color.FromArgb(26 + CInt(prog * 38.0F), baseCol)),
                      innerWarn As New SolidBrush(Color.FromArgb(42, baseCol)),
                      ringPen As New Pen(Color.FromArgb(180, baseCol), 2.0F)
                    ringPen.DashStyle = DashStyle.Dash
                    g.FillEllipse(fillWarn, hz.X - r, hz.Y - r, r * 2.0F, r * 2.0F)
                    g.FillEllipse(innerWarn, hz.X - innerR, hz.Y - innerR, innerR * 2.0F, innerR * 2.0F)
                    g.DrawEllipse(ringPen, hz.X - r, hz.Y - r, r * 2.0F, r * 2.0F)
                End Using
                Continue For
            End If

            Dim fadeOut As Single = Math.Clamp(hz.ActiveTimer / Math.Min(0.85F, Math.Max(0.1F, hz.MaxActive)), 0.0F, 1.0F)
            Dim pulse As Single = 0.5F + 0.5F * MathF.Sin(hz.AnimPhase)
            Dim alphaFill As Integer = CInt(Math.Round((38.0F + 20.0F * pulse) * fadeOut))
            Dim alphaRim As Integer = CInt(Math.Round(195.0F * fadeOut))

            Using fillBrush As New SolidBrush(Color.FromArgb(alphaFill, baseCol)),
                  rimPen As New Pen(Color.FromArgb(alphaRim, baseCol), 2.2F),
                  innerPen As New Pen(Color.FromArgb(CInt(alphaRim * 0.72F), Color.White), 1.4F)
                g.FillEllipse(fillBrush, hz.X - r, hz.Y - r, r * 2.0F, r * 2.0F)
                g.DrawEllipse(rimPen, hz.X - r, hz.Y - r, r * 2.0F, r * 2.0F)

                Select Case hz.Kind
                    Case ArenaHazardKind.FrostZone
                        For spoke As Integer = 0 To 2
                            Dim ang As Single = hz.AnimPhase * 0.15F + CSng(spoke) * (MathF.PI / 3.0F)
                            Dim dx As Single = MathF.Cos(ang) * r * 0.85F
                            Dim dy As Single = MathF.Sin(ang) * r * 0.85F
                            g.DrawLine(innerPen, hz.X - dx, hz.Y - dy, hz.X + dx, hz.Y + dy)
                        Next
                    Case ArenaHazardKind.FlamePillar
                        Dim ir As Single = r * (0.45F + 0.25F * pulse)
                        Using coreBrush As New SolidBrush(Color.FromArgb(CInt(95.0F * fadeOut), 255, 165, 58))
                            g.FillEllipse(coreBrush, hz.X - ir, hz.Y - ir, ir * 2.0F, ir * 2.0F)
                        End Using
                    Case ArenaHazardKind.FaeBloom
                        Dim ir As Single = r * 0.62F
                        g.DrawArc(innerPen, hz.X - ir, hz.Y - ir, ir * 2.0F, ir * 2.0F, hz.AnimPhase * 35.0F, 110.0F)
                        g.DrawArc(innerPen, hz.X - ir, hz.Y - ir, ir * 2.0F, ir * 2.0F, hz.AnimPhase * 35.0F + 180.0F, 110.0F)
                        g.DrawLine(rimPen, hz.X - 10.0F, hz.Y, hz.X + 10.0F, hz.Y)
                        g.DrawLine(rimPen, hz.X, hz.Y - 10.0F, hz.X, hz.Y + 10.0F)
                    Case ArenaHazardKind.GateVolley
                        Using beamPen As New Pen(Color.FromArgb(CInt(225.0F * fadeOut), 255, 240, 145), 3.4F)
                            g.DrawLine(beamPen, hz.X, hz.Y - r * 1.4F, hz.X, hz.Y + 6.0F)
                            g.DrawLine(innerPen, hz.X - 12.0F, hz.Y - r * 0.95F, hz.X - 4.0F, hz.Y + 2.0F)
                            g.DrawLine(innerPen, hz.X + 12.0F, hz.Y - r * 0.95F, hz.X + 4.0F, hz.Y + 2.0F)
                        End Using
                    Case ArenaHazardKind.GravityRift
                        Dim ir As Single = r * 0.42F
                        Using coreBrush As New SolidBrush(Color.FromArgb(CInt(165.0F * fadeOut), 28, 12, 48))
                            g.FillEllipse(coreBrush, hz.X - ir, hz.Y - ir, ir * 2.0F, ir * 2.0F)
                        End Using
                        Dim swirlR As Single = r * 0.72F
                        g.DrawArc(rimPen, hz.X - swirlR, hz.Y - swirlR, swirlR * 2.0F, swirlR * 2.0F, -hz.AnimPhase * 70.0F, 140.0F)
                        g.DrawArc(rimPen, hz.X - swirlR, hz.Y - swirlR, swirlR * 2.0F, swirlR * 2.0F, -hz.AnimPhase * 70.0F + 180.0F, 140.0F)
                End Select
            End Using
        Next
    End Sub

    Private Sub DrawBossTelegraphs(g As Graphics)
        Dim cullLeft As Single = _cameraX - 180.0F
        Dim cullRight As Single = _cameraX + CSng(ClientSize.Width) + 180.0F
        Dim cullTop As Single = _cameraY - 180.0F
        Dim cullBottom As Single = _cameraY + CSng(ClientSize.Height) + 180.0F

        For Each enemy As EnemyEntity In _enemies
            If enemy.Kind <> EnemyKind.Boss Then
                If enemy.ActionState = 1 AndAlso enemy.X >= cullLeft AndAlso enemy.X <= cullRight AndAlso enemy.Y >= cullTop AndAlso enemy.Y <= cullBottom Then
                    If enemy.Kind = EnemyKind.Fast Then
                        Dim endX As Single = enemy.X + enemy.ActionDirX * 155.0F
                        Dim endY As Single = enemy.Y + enemy.ActionDirY * 155.0F
                        Using lungePen As New Pen(Color.FromArgb(185, 255, 145, 72), 2.2F),
                              ringBrush As New SolidBrush(Color.FromArgb(48, 255, 132, 62))
                            lungePen.DashStyle = DashStyle.Dash
                            g.DrawLine(lungePen, enemy.X, enemy.Y, endX, endY)
                            g.FillEllipse(ringBrush, enemy.X - enemy.Radius - 5.0F, enemy.Y - enemy.Radius - 5.0F, (enemy.Radius + 5.0F) * 2.0F, (enemy.Radius + 5.0F) * 2.0F)
                        End Using
                    ElseIf enemy.Kind = EnemyKind.Tank Then
                        Dim slamR As Single = enemy.Radius + 48.0F
                        Dim prog As Single = Math.Clamp(1.0F - (enemy.ActionTimer / 0.68F), 0.0F, 1.0F)
                        Using slamFill As New SolidBrush(Color.FromArgb(24 + CInt(prog * 44.0F), 255, 148, 62)),
                              slamInner As New SolidBrush(Color.FromArgb(40, 255, 178, 82)),
                              slamPen As New Pen(Color.FromArgb(185, 255, 152, 68), 2.0F)
                            g.FillEllipse(slamFill, enemy.X - slamR, enemy.Y - slamR, slamR * 2.0F, slamR * 2.0F)
                            Dim ir As Single = Math.Max(4.0F, slamR * prog)
                            g.FillEllipse(slamInner, enemy.X - ir, enemy.Y - ir, ir * 2.0F, ir * 2.0F)
                            g.DrawEllipse(slamPen, enemy.X - slamR, enemy.Y - slamR, slamR * 2.0F, slamR * 2.0F)
                        End Using
                    End If
                End If
                Continue For
            End If
            If enemy.BossAttackState <> BossAttackPhase.Telegraphing Then
                Continue For
            End If

            Dim dur As Single = Math.Max(0.05F, enemy.BossAttackDuration)
            Dim progress As Single = Math.Clamp(1.0F - (enemy.BossAttackTimer / dur), 0.0F, 1.0F)
            Dim r As Single = enemy.BossBlastRadius

            If enemy.BossAttackType = BossAttackKind.Signature Then
                Dim sigCol As Color = GetCurrentStage().AccentColor
                Dim sigFillAlpha As Integer = CInt(Math.Round(30.0F + 56.0F * progress))
                Dim sigBorderAlpha As Integer = CInt(Math.Round(165.0F + 85.0F * progress))
                Using sigFill As New SolidBrush(Color.FromArgb(sigFillAlpha, sigCol)),
                      sigPen As New Pen(Color.FromArgb(sigBorderAlpha, sigCol), 2.8F),
                      outerPen As New Pen(Color.FromArgb(sigBorderAlpha, Color.White), 1.6F)
                    outerPen.DashStyle = DashStyle.Dash
                    g.FillEllipse(sigFill, enemy.X - r, enemy.Y - r, r * 2.0F, r * 2.0F)
                    g.DrawEllipse(sigPen, enemy.X - r * progress, enemy.Y - r * progress, Math.Max(8.0F, r * 2.0F * progress), Math.Max(8.0F, r * 2.0F * progress))
                    g.DrawEllipse(outerPen, enemy.X - r, enemy.Y - r, r * 2.0F, r * 2.0F)
                End Using
                Continue For
            End If

            If enemy.BossAttackIsDash Then
                Using dashFillPen As New Pen(Color.FromArgb(46, 255, 58, 76), r * 1.15F),
                      dashLinePen As New Pen(Color.FromArgb(185, 255, 92, 102), 2.4F)
                    dashFillPen.StartCap = LineCap.Round
                    dashFillPen.EndCap = LineCap.Round
                    dashLinePen.DashStyle = DashStyle.Dash
                    g.DrawLine(dashFillPen, enemy.X, enemy.Y, enemy.BossTargetX, enemy.BossTargetY)
                    g.DrawLine(dashLinePen, enemy.X, enemy.Y, enemy.BossTargetX, enemy.BossTargetY)
                End Using
            End If

            Dim fillAlpha As Integer = CInt(Math.Round(34.0F + 64.0F * progress))
            Dim borderAlpha As Integer = CInt(Math.Round(155.0F + 90.0F * progress))
            Using warnBrush As New SolidBrush(Color.FromArgb(fillAlpha, 255, 48, 68)),
                  innerBrush As New SolidBrush(Color.FromArgb(CInt(Math.Round(65.0F * progress)), 255, 78, 92)),
                  borderPen As New Pen(Color.FromArgb(borderAlpha, 255, 68, 86), 2.4F)
                g.FillEllipse(warnBrush, enemy.BossTargetX - r, enemy.BossTargetY - r, r * 2.0F, r * 2.0F)
                Dim innerR As Single = Math.Max(4.0F, r * progress)
                g.FillEllipse(innerBrush, enemy.BossTargetX - innerR, enemy.BossTargetY - innerR, innerR * 2.0F, innerR * 2.0F)
                g.DrawEllipse(borderPen, enemy.BossTargetX - r, enemy.BossTargetY - r, r * 2.0F, r * 2.0F)
            End Using
        Next

        For Each fx As BossShockwaveEffect In _bossShockwaves
            Dim ratio As Single = Math.Clamp(fx.Life / Math.Max(0.01F, fx.MaxLife), 0.0F, 1.0F)
            Dim curR As Single = Math.Max(6.0F, fx.MaxRadius * (0.22F + 0.78F * (1.0F - ratio)))
            Dim alpha As Integer = CInt(Math.Round(232.0F * ratio))
            Using fxBrush As New SolidBrush(Color.FromArgb(CInt(alpha * 0.24F), fx.Color)),
                  fxGlowPen As New Pen(Color.FromArgb(CInt(alpha * 0.40F), fx.Color), 10.0F * ratio + 3.0F),
                  fxPen As New Pen(Color.FromArgb(alpha, fx.Color), 4.0F * ratio + 1.6F),
                  fxCorePen As New Pen(Color.FromArgb(CInt(alpha * 0.75F), Color.White), 1.6F)
                g.FillEllipse(fxBrush, fx.X - curR, fx.Y - curR, curR * 2.0F, curR * 2.0F)
                g.DrawEllipse(fxGlowPen, fx.X - curR, fx.Y - curR, curR * 2.0F, curR * 2.0F)
                g.DrawEllipse(fxPen, fx.X - curR, fx.Y - curR, curR * 2.0F, curR * 2.0F)
                g.DrawEllipse(fxCorePen, fx.X - curR * 0.96F, fx.Y - curR * 0.96F, curR * 1.92F, curR * 1.92F)
            End Using
        Next
    End Sub

    Private Sub DrawEscapePortal(g As Graphics)
        If Not _escapePortal.IsActive Then
            Return
        End If

        Dim r As Single = _escapePortal.Radius
        Dim pulse As Single = 0.5F + 0.5F * MathF.Sin(_escapePortal.AnimPhase)
        Dim outerR As Single = r + pulse * 8.0F

        Using outerGlow As New SolidBrush(Color.FromArgb(75 + CInt(pulse * 40.0F), 52, 232, 255)),
              innerGlow As New SolidBrush(Color.FromArgb(120, 120, 248, 255)),
              ringPen As New Pen(Color.FromArgb(235, 160, 252, 255), 3.0F),
              swirlPen As New Pen(Color.FromArgb(215, 255, 255, 255), 2.4F),
              chargePen As New Pen(Color.FromArgb(245, 255, 224, 82), 5.0F),
              pinFont As New Font("Segoe UI", 8.0F, FontStyle.Bold),
              pinBrush As New SolidBrush(Color.FromArgb(220, 14, 34, 48)),
              pinText As New SolidBrush(Color.FromArgb(135, 252, 255)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.FillEllipse(outerGlow, _escapePortal.X - outerR, _escapePortal.Y - outerR, outerR * 2.0F, outerR * 2.0F)
            g.FillEllipse(innerGlow, _escapePortal.X - r * 0.65F, _escapePortal.Y - r * 0.65F, r * 1.3F, r * 1.3F)
            g.DrawEllipse(ringPen, _escapePortal.X - r, _escapePortal.Y - r, r * 2.0F, r * 2.0F)
            g.DrawEllipse(ringPen, _escapePortal.X - r * 0.72F, _escapePortal.Y - r * 0.72F, r * 1.44F, r * 1.44F)

            Dim degOffset As Single = _escapePortal.AnimPhase * 42.0F
            g.DrawArc(swirlPen, _escapePortal.X - r * 0.45F, _escapePortal.Y - r * 0.45F, r * 0.9F, r * 0.9F, degOffset, 120.0F)
            g.DrawArc(swirlPen, _escapePortal.X - r * 0.45F, _escapePortal.Y - r * 0.45F, r * 0.9F, r * 0.9F, degOffset + 180.0F, 120.0F)

            If _escapePortal.ChargeProgress > 0.01F Then
                g.DrawArc(chargePen, _escapePortal.X - r - 6.0F, _escapePortal.Y - r - 6.0F, (r + 6.0F) * 2.0F, (r + 6.0F) * 2.0F, -90.0F, 360.0F * _escapePortal.ChargeProgress)
            End If

            Dim pinY As Single = _escapePortal.Y - r - 24.0F + MathF.Sin(_escapePortal.AnimPhase * 1.4F) * 4.0F
            Dim pinRect As New RectangleF(_escapePortal.X - 42.0F, pinY, 84.0F, 18.0F)
            g.FillRectangle(pinBrush, pinRect)
            g.DrawRectangle(ringPen, pinRect.X, pinRect.Y, pinRect.Width, pinRect.Height)
            g.DrawString("ESCAPE!", pinFont, pinText, pinRect, centerFmt)
        End Using
    End Sub

    Private Sub DrawSpecialPickups(g As Graphics)
        If _specialPickups.Count = 0 Then
            Return
        End If

        Dim cullLeft As Single = _cameraX - 60.0F
        Dim cullRight As Single = _cameraX + CSng(ClientSize.Width) + 60.0F
        Dim cullTop As Single = _cameraY - 60.0F
        Dim cullBottom As Single = _cameraY + CSng(ClientSize.Height) + 60.0F

        Using shadowBrush As New SolidBrush(Color.FromArgb(115, 6, 8, 14)),
              sparklePen As New Pen(Color.White, 1.6F)
            For Each item As SpecialPickupEntity In _specialPickups
                If item.X < cullLeft OrElse item.X > cullRight OrElse item.Y < cullTop OrElse item.Y > cullBottom Then
                    Continue For
                End If

                Dim bobY As Single = MathF.Sin(item.BobPhase) * 3.0F
                Dim cy As Single = item.Y + bobY
                Dim pulse As Single = 0.5F + 0.5F * MathF.Sin(item.PulsePhase)

                If item.Kind = PickupKind.SuperMagnet Then
                    g.FillEllipse(shadowBrush, item.X - 11.0F, item.Y + 10.0F, 22.0F, 7.5F)

                    Dim auraR As Single = 16.0F + pulse * 4.5F
                    Using auraBrush As New SolidBrush(Color.FromArgb(75 + CInt(pulse * 40.0F), 52, 195, 255)),
                          outerCrystalBrush As New SolidBrush(Color.FromArgb(48, 178, 255)),
                          innerCrystalBrush As New SolidBrush(Color.FromArgb(185, 244, 255)),
                          crystalBorderPen As New Pen(Color.White, 1.4F)
                        g.FillEllipse(auraBrush, item.X - auraR, cy - auraR, auraR * 2.0F, auraR * 2.0F)

                        Dim pts As PointF() = {
                            New PointF(item.X, cy - 13.0F),
                            New PointF(item.X + 9.0F, cy - 4.0F),
                            New PointF(item.X + 6.5F, cy + 9.0F),
                            New PointF(item.X, cy + 13.0F),
                            New PointF(item.X - 6.5F, cy + 9.0F),
                            New PointF(item.X - 9.0F, cy - 4.0F)
                        }
                        g.FillPolygon(outerCrystalBrush, pts)
                        g.DrawPolygon(crystalBorderPen, pts)

                        Dim innerPts As PointF() = {
                            New PointF(item.X, cy - 8.5F),
                            New PointF(item.X + 4.5F, cy),
                            New PointF(item.X, cy + 8.5F),
                            New PointF(item.X - 4.5F, cy)
                        }
                        g.FillPolygon(innerCrystalBrush, innerPts)
                    End Using

                    Dim sx As Single = item.X + MathF.Cos(item.PulsePhase * 0.7F) * 11.0F
                    Dim sy As Single = cy - 9.0F
                    g.DrawLine(sparklePen, sx - 3.0F, sy, sx + 3.0F, sy)
                    g.DrawLine(sparklePen, sx, sy - 3.0F, sx, sy + 3.0F)
                ElseIf item.Kind = PickupKind.MiniChest Then
                    g.FillEllipse(shadowBrush, item.X - 14.0F, item.Y + 10.0F, 28.0F, 9.0F)

                    Dim auraR As Single = 18.0F + pulse * 4.0F
                    Using auraBrush As New SolidBrush(Color.FromArgb(75 + CInt(pulse * 40.0F), 145, 215, 255)),
                          bodyBrush As New SolidBrush(Color.FromArgb(118, 134, 158)),
                          lidBrush As New SolidBrush(Color.FromArgb(165, 182, 206)),
                          trimPen As New Pen(Color.FromArgb(245, 215, 95), 1.6F),
                          crestBrush As New SolidBrush(Color.FromArgb(255, 224, 92))
                        g.FillEllipse(auraBrush, item.X - auraR, cy - auraR, auraR * 2.0F, auraR * 2.0F)

                        Dim chestRect As New RectangleF(item.X - 12.0F, cy - 3.5F, 24.0F, 13.5F)
                        Dim lidRect As New RectangleF(item.X - 13.0F, cy - 11.5F, 26.0F, 8.5F)
                        g.FillRectangle(bodyBrush, chestRect)
                        g.DrawRectangle(trimPen, chestRect.X, chestRect.Y, chestRect.Width, chestRect.Height)
                        g.FillRectangle(lidBrush, lidRect)
                        g.DrawRectangle(trimPen, lidRect.X, lidRect.Y, lidRect.Width, lidRect.Height)
                        g.FillRectangle(crestBrush, item.X - 3.0F, cy - 5.0F, 6.0F, 6.5F)
                    End Using
                Else
                    g.FillEllipse(shadowBrush, item.X - 16.0F, item.Y + 11.0F, 32.0F, 10.0F)

                    Dim auraR As Single = 21.0F + pulse * 5.0F
                    Using auraBrush As New SolidBrush(Color.FromArgb(80 + CInt(pulse * 50.0F), 255, 208, 62)),
                          bodyBrush As New SolidBrush(Color.FromArgb(188, 118, 34)),
                          lidBrush As New SolidBrush(Color.FromArgb(248, 194, 52)),
                          trimPen As New Pen(Color.FromArgb(255, 240, 155), 1.8F),
                          claspBrush As New SolidBrush(Color.FromArgb(255, 248, 210))
                        g.FillEllipse(auraBrush, item.X - auraR, cy - auraR, auraR * 2.0F, auraR * 2.0F)

                        Dim chestRect As New RectangleF(item.X - 14.0F, cy - 4.0F, 28.0F, 16.0F)
                        Dim lidRect As New RectangleF(item.X - 15.0F, cy - 13.0F, 30.0F, 10.0F)
                        g.FillRectangle(bodyBrush, chestRect)
                        g.DrawRectangle(trimPen, chestRect.X, chestRect.Y, chestRect.Width, chestRect.Height)
                        g.FillRectangle(lidBrush, lidRect)
                        g.DrawRectangle(trimPen, lidRect.X, lidRect.Y, lidRect.Width, lidRect.Height)
                        g.FillRectangle(claspBrush, item.X - 3.0F, cy - 6.0F, 6.0F, 7.0F)
                    End Using

                    Dim spX As Single = item.X + MathF.Sin(item.PulsePhase) * 12.0F
                    Dim spY As Single = cy - 16.0F
                    g.DrawLine(sparklePen, spX - 3.5F, spY, spX + 3.5F, spY)
                    g.DrawLine(sparklePen, spX, spY - 3.5F, spX, spY + 3.5F)
                End If
            Next
        End Using
    End Sub

    Private Sub DrawDestructibles(g As Graphics)
        If _destructibles.Count = 0 Then
            Return
        End If

        Dim cullLeft As Single = _cameraX - 70.0F
        Dim cullRight As Single = _cameraX + CSng(ClientSize.Width) + 70.0F
        Dim cullTop As Single = _cameraY - 70.0F
        Dim cullBottom As Single = _cameraY + CSng(ClientSize.Height) + 70.0F

        Using shadowBrush As New SolidBrush(Color.FromArgb(115, 6, 8, 14)),
              outlinePen As New Pen(Color.FromArgb(24, 28, 42), 2.0F),
              flashBrush As New SolidBrush(Color.FromArgb(165, 255, 255, 255)),
              hpTrack As New SolidBrush(Color.FromArgb(200, 18, 22, 32)),
              hpFill As New SolidBrush(Color.FromArgb(95, 225, 255))

            For Each obj As DestructibleObjectEntity In _destructibles
                If obj.X < cullLeft OrElse obj.X > cullRight OrElse obj.Y < cullTop OrElse obj.Y > cullBottom Then
                    Continue For
                End If

                Dim pulse As Single = 0.5F + 0.5F * MathF.Sin(obj.PulsePhase)
                Dim isFlashing As Boolean = (obj.HitFlashTimer > 0.0F)

                If obj.Kind = CrateKind.QuartzCrystal Then
                    g.FillEllipse(shadowBrush, obj.X - 15.0F, obj.Y + 12.0F, 30.0F, 10.0F)
                    Using auraBrush As New SolidBrush(Color.FromArgb(65 + CInt(pulse * 40.0F), 215, 130, 255)),
                          crystalBrush As New SolidBrush(If(isFlashing, Color.White, Color.FromArgb(135, 222, 255))),
                          facetBrush As New SolidBrush(If(isFlashing, Color.White, Color.FromArgb(245, 195, 248)))
                        Dim r As Single = obj.Radius
                        g.FillEllipse(auraBrush, obj.X - r * 1.15F, obj.Y - r * 1.15F, r * 2.3F, r * 2.3F)

                        Dim pts(11) As PointF
                        For k As Integer = 0 To 11
                            Dim ang As Single = CSng(k) * (MathF.PI / 6.0F) - MathF.PI * 0.5F
                            Dim rad As Single = If(k Mod 2 = 0, r, r * 0.52F)
                            pts(k) = New PointF(obj.X + MathF.Cos(ang) * rad, obj.Y + MathF.Sin(ang) * rad)
                        Next
                        g.FillPolygon(crystalBrush, pts)
                        g.DrawPolygon(outlinePen, pts)

                        Dim innerPts As PointF() = {
                            New PointF(obj.X, obj.Y - r * 0.52F),
                            New PointF(obj.X + r * 0.38F, obj.Y),
                            New PointF(obj.X, obj.Y + r * 0.52F),
                            New PointF(obj.X - r * 0.38F, obj.Y)
                        }
                        g.FillPolygon(facetBrush, innerPts)
                    End Using
                Else
                    g.FillEllipse(shadowBrush, obj.X - 18.0F, obj.Y + 13.0F, 36.0F, 11.0F)
                    Dim r As Single = obj.Radius
                    Dim boxRect As New RectangleF(obj.X - r * 0.88F, obj.Y - r * 0.78F, r * 1.76F, r * 1.56F)
                    Using crateBrush As New SolidBrush(If(isFlashing, Color.White, Color.FromArgb(68, 108, 168))),
                          strapBrush As New SolidBrush(If(isFlashing, Color.White, Color.FromArgb(236, 192, 74))),
                          coreBrush As New SolidBrush(Color.FromArgb(95 + CInt(pulse * 120.0F), 115, 238, 255))
                        g.FillRectangle(crateBrush, boxRect)
                        g.FillRectangle(strapBrush, boxRect.X, boxRect.Y, boxRect.Width, 6.0F)
                        g.FillRectangle(strapBrush, boxRect.X, boxRect.Bottom - 6.0F, boxRect.Width, 6.0F)
                        g.DrawRectangle(outlinePen, boxRect.X, boxRect.Y, boxRect.Width, boxRect.Height)
                        g.FillEllipse(coreBrush, obj.X - 6.0F, obj.Y - 6.0F, 12.0F, 12.0F)
                    End Using
                End If

                If isFlashing Then
                    g.FillEllipse(flashBrush, obj.X - obj.Radius, obj.Y - obj.Radius, obj.Radius * 2.0F, obj.Radius * 2.0F)
                End If

                If obj.HP < obj.MaxHP Then
                    Dim bw As Single = 32.0F
                    Dim ratio As Single = Math.Clamp(CSng(obj.HP) / CSng(obj.MaxHP), 0.0F, 1.0F)
                    g.FillRectangle(hpTrack, obj.X - bw * 0.5F, obj.Y + obj.Radius + 5.0F, bw, 4.0F)
                    If ratio > 0.0F Then
                        g.FillRectangle(hpFill, obj.X - bw * 0.5F, obj.Y + obj.Radius + 5.0F, bw * ratio, 4.0F)
                    End If
                End If
            Next
        End Using
    End Sub

    Private Sub DrawEnemyProjectiles(g As Graphics)
        If _enemyProjectiles.Count = 0 Then
            Return
        End If

        Dim cullLeft As Single = _cameraX - 40.0F
        Dim cullRight As Single = _cameraX + CSng(ClientSize.Width) + 40.0F
        Dim cullTop As Single = _cameraY - 40.0F
        Dim cullBottom As Single = _cameraY + CSng(ClientSize.Height) + 40.0F

        Using haloBrush As New SolidBrush(Color.FromArgb(115, 255, 62, 118)),
              coreBrush As New SolidBrush(Color.FromArgb(255, 72, 118)),
              centerBrush As New SolidBrush(Color.FromArgb(255, 240, 245)),
              rimPen As New Pen(Color.FromArgb(40, 12, 24), 1.6F)
            For Each ep As EnemyProjectileEntity In _enemyProjectiles
                If ep.X < cullLeft OrElse ep.X > cullRight OrElse ep.Y < cullTop OrElse ep.Y > cullBottom Then
                    Continue For
                End If
                Dim r As Single = ep.Radius
                g.FillEllipse(haloBrush, ep.X - r * 1.55F, ep.Y - r * 1.55F, r * 3.1F, r * 3.1F)
                g.FillEllipse(coreBrush, ep.X - r, ep.Y - r, r * 2.0F, r * 2.0F)
                g.DrawEllipse(rimPen, ep.X - r, ep.Y - r, r * 2.0F, r * 2.0F)
                g.FillEllipse(centerBrush, ep.X - r * 0.42F, ep.Y - r * 0.42F, r * 0.84F, r * 0.84F)
            Next
        End Using
    End Sub

    Private Sub DrawEnemies(g As Graphics)
        If _enemies.Count = 0 Then
            Return
        End If

        Dim cullLeft As Single = _cameraX - 140.0F
        Dim cullRight As Single = _cameraX + CSng(ClientSize.Width) + 140.0F
        Dim cullTop As Single = _cameraY - 140.0F
        Dim cullBottom As Single = _cameraY + CSng(ClientSize.Height) + 140.0F

        Using shadowBrush As New SolidBrush(Color.FromArgb(120, 6, 8, 14)),
              normalRingPen As New Pen(Color.FromArgb(175, 220, 75, 100), 2.0F),
              fastRingPen As New Pen(Color.FromArgb(200, 245, 145, 55), 2.0F),
              tankRingPen As New Pen(Color.FromArgb(215, 165, 95, 245), 2.8F),
              rangedRingPen As New Pen(Color.FromArgb(215, 235, 78, 215), 2.2F),
              bossRingPen As New Pen(Color.FromArgb(235, 255, 70, 105), 3.4F),
              bossGoldPen As New Pen(Color.FromArgb(200, 255, 212, 85), 2.2F),
              flashOverlayBrush As New SolidBrush(Color.FromArgb(145, 255, 86, 52)),
              iceFillBrush As New SolidBrush(Color.FromArgb(110, 115, 235, 255)),
              iceBorderPen As New Pen(Color.FromArgb(215, 220, 252, 255), 1.8F),
              hpTrackBrush As New SolidBrush(Color.FromArgb(220, 20, 24, 34)),
              hpFillBrush As New SolidBrush(Color.FromArgb(232, 62, 74)),
              hpOutlinePen As New Pen(Color.FromArgb(235, 12, 14, 22), 1.4F)

            For Each enemy As EnemyEntity In _enemies
                If enemy.X < cullLeft OrElse enemy.X > cullRight OrElse enemy.Y < cullTop OrElse enemy.Y > cullBottom Then
                    Continue For
                End If

                Dim bob As Single = MathF.Sin(enemy.WalkPhase) * 2.2F
                Dim isFlashing As Boolean = (enemy.HitFlashTimer > 0.0F)
                Dim wobbleAmp As Single = If(enemy.Kind = EnemyKind.Boss, If(enemy.BossAttackState = BossAttackPhase.Telegraphing, 2.5F, 4.5F), 6.0F)
                Dim wobbleDeg As Single = MathF.Sin(enemy.WalkPhase) * wobbleAmp

                Dim ringPen As Pen
                Select Case enemy.Kind
                    Case EnemyKind.Fast : ringPen = fastRingPen
                    Case EnemyKind.Tank : ringPen = tankRingPen
                    Case EnemyKind.Ranged : ringPen = rangedRingPen
                    Case EnemyKind.Boss : ringPen = bossRingPen
                    Case Else : ringPen = normalRingPen
                End Select

                Dim shadowRect As New RectangleF(enemy.X - enemy.Radius * 0.94F, enemy.Y + enemy.Radius * 0.52F, enemy.Radius * 1.88F, enemy.Radius * 0.64F)
                g.FillEllipse(shadowBrush, shadowRect)
                g.DrawEllipse(ringPen, shadowRect)
                If enemy.Kind = EnemyKind.Boss Then
                    g.DrawEllipse(bossGoldPen, enemy.X - enemy.Radius * 1.15F, enemy.Y + enemy.Radius * 0.42F, enemy.Radius * 2.3F, enemy.Radius * 0.84F)
                    If enemy.IsFinalBoss Then
                        g.DrawEllipse(bossRingPen, enemy.X - enemy.Radius * 1.32F, enemy.Y + enemy.Radius * 0.34F, enemy.Radius * 2.64F, enemy.Radius * 1.0F)
                    End If
                End If

                Dim spriteVar As SpriteVariant = If(enemy.Kind = EnemyKind.Boss,
                    AssetManager.SessionBossVariant,
                    AssetManager.GetEnemyVariant(enemy.SpriteIndex))

                Dim savedState As GraphicsState = g.Save()
                g.TranslateTransform(enemy.X, enemy.Y + bob)
                g.RotateTransform(wobbleDeg)

                If spriteVar IsNot Nothing Then
                    Dim targetH As Single
                    Select Case enemy.Kind
                        Case EnemyKind.Fast : targetH = 50.0F
                        Case EnemyKind.Tank : targetH = 80.0F
                        Case EnemyKind.Ranged : targetH = 58.0F
                        Case EnemyKind.Boss : targetH = If(enemy.IsFinalBoss, 160.0F, 128.0F)
                        Case Else : targetH = 62.0F
                    End Select
                    AssetManager.DrawSpriteVariant(g, spriteVar, 0.0F, -targetH * 0.08F, targetH, enemy.FacingLeft, isFlashing)
                    If isFlashing Then
                        g.FillEllipse(flashOverlayBrush, -enemy.Radius * 0.85F, -targetH * 0.46F, enemy.Radius * 1.7F, targetH * 0.78F)
                    End If
                Else
                    Dim fbScale As Single = If(enemy.Kind = EnemyKind.Boss, If(enemy.IsFinalBoss, 1.60F, 1.28F), 1.0F)
                    g.ScaleTransform(If(enemy.FacingLeft, -fbScale, fbScale), fbScale)

                    Select Case enemy.Kind
                        Case EnemyKind.Fast
                            Dim bodyCol As Color = If(isFlashing, Color.White, Color.FromArgb(238, 128, 62))
                            Dim pts As PointF() = {
                                New PointF(enemy.Radius, 0.0F),
                                New PointF(-enemy.Radius * 0.7F, -enemy.Radius * 0.85F),
                                New PointF(-enemy.Radius * 0.35F, 0.0F),
                                New PointF(-enemy.Radius * 0.7F, enemy.Radius * 0.85F)
                            }
                            Using bodyBrush As New SolidBrush(bodyCol),
                                  outlinePen As New Pen(Color.FromArgb(24, 18, 28), 1.5F),
                                  eyeBrush As New SolidBrush(Color.FromArgb(255, 245, 130))
                                g.FillPolygon(bodyBrush, pts)
                                g.DrawPolygon(outlinePen, pts)
                                g.FillEllipse(eyeBrush, 2.0F, -4.0F, 5.0F, 5.0F)
                            End Using

                        Case EnemyKind.Tank
                            Dim bodyCol As Color = If(isFlashing, Color.White, Color.FromArgb(128, 86, 178))
                            Dim r As Single = enemy.Radius
                            Using bodyBrush As New SolidBrush(bodyCol),
                                  armorBrush As New SolidBrush(If(isFlashing, Color.White, Color.FromArgb(84, 58, 126))),
                                  outlinePen As New Pen(Color.FromArgb(22, 18, 32), 2.0F),
                                  eyeBrush As New SolidBrush(Color.FromArgb(255, 110, 125))
                                g.FillEllipse(bodyBrush, -r, -r * 0.9F, r * 2.0F, r * 1.8F)
                                g.DrawEllipse(outlinePen, -r, -r * 0.9F, r * 2.0F, r * 1.8F)
                                g.FillRectangle(armorBrush, -r * 0.65F, -r * 0.45F, r * 1.3F, r * 0.55F)
                                g.FillEllipse(eyeBrush, 2.0F, -6.0F, 6.5F, 6.5F)
                            End Using

                        Case EnemyKind.Boss
                            Dim r As Single = enemy.Radius * 0.78F
                            Dim auraColor As Color = If(isFlashing, Color.White, Color.FromArgb(225, 58, 92))
                            Using auraPen As New Pen(Color.FromArgb(150, auraColor), 3.0F),
                                  cloakBrush As New SolidBrush(If(isFlashing, Color.White, Color.FromArgb(52, 26, 62))),
                                  trimBrush As New SolidBrush(If(isFlashing, Color.White, Color.FromArgb(232, 68, 104))),
                                  headBrush As New SolidBrush(If(isFlashing, Color.White, Color.FromArgb(224, 196, 210))),
                                  hairBrush As New SolidBrush(If(isFlashing, Color.White, Color.FromArgb(34, 24, 46))),
                                  eyeBrush As New SolidBrush(Color.FromArgb(255, 210, 75)),
                                  outlinePen As New Pen(Color.FromArgb(24, 12, 26), 2.0F)
                                g.DrawEllipse(auraPen, -r * 1.15F, -r * 1.15F, r * 2.3F, r * 2.3F)
                                Dim cloakPts As PointF() = {
                                    New PointF(-12.0F, -4.0F),
                                    New PointF(12.0F, -4.0F),
                                    New PointF(20.0F, 24.0F),
                                    New PointF(-20.0F, 24.0F)
                                }
                                g.FillPolygon(cloakBrush, cloakPts)
                                g.DrawPolygon(outlinePen, cloakPts)
                                g.FillRectangle(trimBrush, -16.0F, 18.0F, 32.0F, 4.0F)
                                g.FillEllipse(headBrush, -15.0F, -29.0F, 30.0F, 27.0F)
                                g.DrawEllipse(outlinePen, -15.0F, -29.0F, 30.0F, 27.0F)
                                g.FillPie(hairBrush, -16.5F, -31.0F, 33.0F, 22.0F, 180.0F, 180.0F)
                                g.FillEllipse(eyeBrush, -1.0F, -17.0F, 5.2F, 5.2F)
                                g.FillEllipse(eyeBrush, 7.5F, -17.0F, 5.2F, 5.2F)
                            End Using

                        Case EnemyKind.Ranged
                            Dim robeCol As Color = If(isFlashing, Color.White, Color.FromArgb(148, 62, 186))
                            Dim r As Single = enemy.Radius
                            Using robeBrush As New SolidBrush(robeCol),
                                  orbBrush As New SolidBrush(Color.FromArgb(255, 118, 228)),
                                  outlinePen As New Pen(Color.FromArgb(24, 14, 34), 1.8F),
                                  eyeBrush As New SolidBrush(Color.FromArgb(255, 225, 120))
                                Dim hoodPts As PointF() = {
                                    New PointF(0.0F, -r * 1.05F),
                                    New PointF(r * 0.85F, r * 0.78F),
                                    New PointF(-r * 0.85F, r * 0.78F)
                                }
                                g.FillPolygon(robeBrush, hoodPts)
                                g.DrawPolygon(outlinePen, hoodPts)
                                g.FillEllipse(eyeBrush, -1.0F, -5.0F, 4.5F, 4.5F)
                                g.FillEllipse(eyeBrush, 5.5F, -5.0F, 4.5F, 4.5F)
                                g.FillEllipse(orbBrush, r * 0.55F, -r * 0.35F, 8.0F, 8.0F)
                            End Using

                        Case Else
                            Dim bodyCol As Color = If(isFlashing, Color.White, Color.FromArgb(206, 70, 96))
                            Dim r As Single = enemy.Radius
                            Using bodyBrush As New SolidBrush(bodyCol),
                                  outlinePen As New Pen(Color.FromArgb(26, 18, 28), 1.6F),
                                  eyeBrush As New SolidBrush(Color.FromArgb(255, 225, 115))
                                g.FillEllipse(bodyBrush, -r * 0.9F, -r * 0.9F, r * 1.8F, r * 1.8F)
                                g.DrawEllipse(outlinePen, -r * 0.9F, -r * 0.9F, r * 1.8F, r * 1.8F)
                                g.FillEllipse(eyeBrush, 1.5F, -5.0F, 5.0F, 5.2F)
                                g.FillEllipse(eyeBrush, 9.0F, -5.0F, 5.0F, 5.2F)
                            End Using
                    End Select
                End If

                g.Restore(savedState)

                If enemy.FreezeTimer > 0.0F Then
                    Dim fr As Single = enemy.Radius * 1.15F
                    Dim icePts As PointF() = {
                        New PointF(enemy.X, enemy.Y - fr * 1.35F),
                        New PointF(enemy.X + fr * 0.72F, enemy.Y - fr * 0.65F),
                        New PointF(enemy.X + fr, enemy.Y + fr * 0.35F),
                        New PointF(enemy.X + fr * 0.55F, enemy.Y + fr * 0.85F),
                        New PointF(enemy.X - fr * 0.55F, enemy.Y + fr * 0.85F),
                        New PointF(enemy.X - fr, enemy.Y + fr * 0.35F),
                        New PointF(enemy.X - fr * 0.72F, enemy.Y - fr * 0.65F)
                    }
                    g.FillPolygon(iceFillBrush, icePts)
                    g.DrawPolygon(iceBorderPen, icePts)
                End If

                ' Boss red HP bar directly beneath feet (authentic Fate/Final Journey look)
                If enemy.Kind = EnemyKind.Boss Then
                    Dim barW As Single = enemy.Radius * 2.4F
                    Dim barX As Single = enemy.X - barW * 0.5F
                    Dim barY As Single = enemy.Y + enemy.Radius + 12.0F
                    Dim ratio As Single = If(enemy.MaxHP > 0, Math.Clamp(CSng(enemy.HP) / CSng(enemy.MaxHP), 0.0F, 1.0F), 0.0F)

                    g.FillRectangle(hpTrackBrush, barX, barY, barW, 8.0F)
                    If ratio > 0.0F Then
                        g.FillRectangle(hpFillBrush, barX, barY, barW * ratio, 8.0F)
                    End If
                    g.DrawRectangle(hpOutlinePen, barX, barY, barW, 8.0F)
                ElseIf enemy.HP < enemy.MaxHP Then
                    Dim barW As Single = enemy.Radius * 1.8F
                    Dim barX As Single = enemy.X - barW * 0.5F
                    Dim barY As Single = enemy.Y - enemy.Radius - 15.0F
                    Dim ratio As Single = Math.Clamp(CSng(enemy.HP) / CSng(enemy.MaxHP), 0.0F, 1.0F)

                    g.FillRectangle(hpTrackBrush, barX, barY, barW, 4.5F)
                    If ratio > 0.0F Then
                        g.FillRectangle(hpFillBrush, barX, barY, barW * ratio, 4.5F)
                    End If
                End If
            Next
        End Using
    End Sub

    Private Sub DrawPartner(g As Graphics)
        Dim bob As Single = MathF.Sin(_partner.BobPhase) * 2.8F
        Dim wobbleDeg As Single = MathF.Sin(_partner.BobPhase) * If(_isMoving, 6.0F, 3.5F)

        Using shadowBrush As New SolidBrush(Color.FromArgb(105, 8, 10, 18)),
              auraPen As New Pen(Color.FromArgb(125, 185, 138, 255), 1.8F)
            g.FillEllipse(shadowBrush, _partner.X - 15.0F, _partner.Y + 14.0F, 30.0F, 10.0F)
            g.DrawEllipse(auraPen, _partner.X - 16.0F, _partner.Y + 13.5F, 32.0F, 11.0F)
        End Using

        Dim wobbleState As GraphicsState = g.Save()
        g.TranslateTransform(_partner.X, _partner.Y + bob)
        g.RotateTransform(wobbleDeg)
        If AssetManager.PartnerVariant IsNot Nothing Then
            AssetManager.DrawSpriteVariant(g, AssetManager.PartnerVariant, 0.0F, -5.0F, 56.0F, _partner.FacingLeft)
        Else
            DrawFallbackPartnerChibi(g, 0.0F, 0.0F, _partner.FacingLeft)
        End If
        g.Restore(wobbleState)
    End Sub

    Private Sub DrawFallbackPartnerChibi(g As Graphics, x As Single, y As Single, facingLeft As Boolean)
        Dim pair As MasterServantPairSpec = If(_gameState = GameState.PlayerSelect, GetPreviewPair(), GetCurrentPair())
        Dim accentCol As Color = If(pair IsNot Nothing, pair.AccentColor, Color.FromArgb(128, 86, 202))
        Dim savedState As GraphicsState = g.Save()
        g.TranslateTransform(x, y)
        g.ScaleTransform(If(facingLeft, -1.32F, 1.32F), 1.32F)

        Using auraPen As New Pen(Color.FromArgb(155, accentCol), 1.8F),
              cloakBrush As New SolidBrush(accentCol),
              trimBrush As New SolidBrush(Color.FromArgb(228, 232, 248)),
              skinBrush As New SolidBrush(Color.FromArgb(255, 228, 212)),
              hairBrush As New SolidBrush(ControlPaint.Light(accentCol, 0.45F)),
              eyeBrush As New SolidBrush(Color.FromArgb(128, 224, 255)),
              outlinePen As New Pen(Color.FromArgb(28, 24, 42), 1.4F)
            g.DrawEllipse(auraPen, -16.0F, -19.0F, 32.0F, 34.0F)

            Dim robePts As PointF() = {
                New PointF(-6.5F, -1.5F),
                New PointF(6.5F, -1.5F),
                New PointF(9.5F, 11.0F),
                New PointF(-9.5F, 11.0F)
            }
            g.FillPolygon(cloakBrush, robePts)
            g.FillRectangle(trimBrush, -4.0F, -0.5F, 8.0F, 10.0F)
            g.DrawPolygon(outlinePen, robePts)

            g.FillEllipse(skinBrush, -9.5F, -17.5F, 19.0F, 18.0F)
            g.DrawEllipse(outlinePen, -9.5F, -17.5F, 19.0F, 18.0F)
            g.FillPie(hairBrush, -10.5F, -19.0F, 21.0F, 14.0F, 180.0F, 180.0F)
            g.FillEllipse(eyeBrush, -1.0F, -10.5F, 3.3F, 4.0F)
            g.FillEllipse(eyeBrush, 4.5F, -10.5F, 3.3F, 4.0F)
        End Using

        g.Restore(savedState)
    End Sub

    Private Sub DrawPlayerPassiveAuras(g As Graphics)
        If _player Is Nothing Then
            Return
        End If

        Dim prevSmooth As SmoothingMode = g.SmoothingMode
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim px As Single = _player.X
        Dim py As Single = _player.Y + 4.0F
        Dim t As Single = _elapsedTime

        Dim sparrowLv As Integer = GetPassiveLevel(GameKeys.PassiveSparrowBounty)
        Dim dangoLv As Integer = GetPassiveLevel(GameKeys.PassiveSpecialDango)
        Dim riceLv As Integer = GetPassiveLevel(GameKeys.PassiveTutangohan)
        Dim bushidoLv As Integer = GetPassiveLevel(GameKeys.PassiveBushidoManga)
        Dim altriumLv As Integer = GetPassiveLevel(GameKeys.PassiveAltrium)
        Dim lanternLv As Integer = GetPassiveLevel(GameKeys.PassivePumpkinLantern)
        Dim onigiriLv As Integer = GetPassiveLevel(GameKeys.PassiveGoldenOnigiri)
        Dim maskLv As Integer = GetPassiveLevel(GameKeys.PassiveAssassinMask)
        Dim chaliceLv As Integer = GetPassiveLevel(GameKeys.PassiveChalice)

        ' 1. Special Dango (Magnet): inward pulsing lavender pull ring
        If dangoLv > 0 Then
            Dim pullProgress As Single = (t * 1.45F) Mod 1.0F
            Dim pullR As Single = 62.0F - pullProgress * 26.0F
            Dim pullAlpha As Integer = CInt(Math.Round(105.0F * (1.0F - pullProgress)))
            Using dangoPen As New Pen(Color.FromArgb(pullAlpha, 215, 138, 255), 1.8F)
                dangoPen.DashStyle = DashStyle.Dot
                g.DrawEllipse(dangoPen, px - pullR, py - pullR * 0.72F, pullR * 2.0F, pullR * 1.44F)
            End Using
        End If

        ' 2. Sparrow's Bounty (Area): rotating cyan-gold area ring
        If sparrowLv > 0 Then
            Dim spR As Single = 45.0F + CSng(sparrowLv) * 3.5F
            Dim spDeg As Single = t * 42.0F
            Using spPen As New Pen(Color.FromArgb(115, 92, 224, 255), 1.8F)
                spPen.DashStyle = DashStyle.Dash
                g.DrawEllipse(spPen, px - spR, py - spR * 0.68F, spR * 2.0F, spR * 1.36F)
            End Using
            Using spArcPen As New Pen(Color.FromArgb(145, 255, 218, 118), 2.2F)
                g.DrawArc(spArcPen, px - spR, py - spR * 0.68F, spR * 2.0F, spR * 1.36F, spDeg, 45.0F)
                g.DrawArc(spArcPen, px - spR, py - spR * 0.68F, spR * 2.0F, spR * 1.36F, spDeg + 180.0F, 45.0F)
            End Using
        End If

        ' 3. Evolved Saint Graph Magic Circle (scales with number of evolutions)
        If _player.Evolutions.Count > 0 Then
            Dim evoCnt As Integer = _player.Evolutions.Count
            Dim sgR As Single = 38.0F + CSng(Math.Min(12, evoCnt * 2))
            Dim rotA As Single = t * 0.95F
            Dim starPts(7) As PointF
            For idxS As Integer = 0 To 7
                Dim ang As Single = rotA + CSng(idxS) * (MathF.PI / 4.0F)
                Dim rad As Single = If(idxS Mod 2 = 0, sgR, sgR * 0.68F)
                starPts(idxS) = New PointF(px + MathF.Cos(ang) * rad, py + MathF.Sin(ang) * rad * 0.62F)
            Next
            Using sgGlow As New Pen(Color.FromArgb(92, 255, 212, 82), 5.0F),
                  sgPen As New Pen(Color.FromArgb(185, 255, 232, 128), 1.8F)
                g.DrawEllipse(sgGlow, px - sgR, py - sgR * 0.62F, sgR * 2.0F, sgR * 1.24F)
                g.DrawEllipse(sgPen, px - sgR, py - sgR * 0.62F, sgR * 2.0F, sgR * 1.24F)
                g.DrawPolygon(sgPen, starPts)
            End Using
        End If

        ' 4. Tutankhamun Rice (HP + Regen): emerald vitality ring underfoot
        If riceLv > 0 Then
            Dim ricePulse As Single = 0.5F + 0.5F * MathF.Sin(t * 3.2F)
            Dim riceR As Single = 31.0F + ricePulse * 2.5F
            Using riceGlow As New Pen(Color.FromArgb(55 + CInt(ricePulse * 45.0F), 88, 242, 148), 4.2F),
                  ricePen As New Pen(Color.FromArgb(155, 138, 255, 182), 1.6F)
                g.DrawEllipse(riceGlow, px - riceR, py - riceR * 0.60F, riceR * 2.0F, riceR * 1.20F)
                g.DrawEllipse(ricePen, px - riceR, py - riceR * 0.60F, riceR * 2.0F, riceR * 1.20F)
            End Using
        End If

        ' 5. Magical Bushido Musashi (ATK): inner crimson-amber combat ring
        If bushidoLv > 0 Then
            Dim atkPulse As Single = 0.5F + 0.5F * MathF.Sin(t * 5.0F)
            Dim atkR As Single = 26.0F + atkPulse * 3.0F
            Using atkPen As New Pen(Color.FromArgb(130 + CInt(atkPulse * 65.0F), 255, 118, 68), 2.0F + CSng(bushidoLv) * 0.35F)
                g.DrawEllipse(atkPen, px - atkR, py - atkR * 0.58F, atkR * 2.0F, atkR * 1.16F)
            End Using
        End If

        ' 6. Chalice of Treasure / NP Ready Halo
        If _player.NpGauge >= 100.0F Then
            Dim npPulse As Single = 0.5F + 0.5F * MathF.Sin(t * 6.5F)
            Dim npR As Single = 35.0F + npPulse * 4.5F
            Using npGlow As New Pen(Color.FromArgb(125 + CInt(npPulse * 80.0F), 255, 218, 72), 4.5F),
                  npCore As New Pen(Color.FromArgb(225, 255, 248, 175), 1.8F),
                  npStarBrush As New SolidBrush(Color.FromArgb(240, 255, 232, 108))
                g.DrawEllipse(npGlow, px - npR, py - npR, npR * 2.0F, npR * 2.0F)
                g.DrawEllipse(npCore, px - npR, py - npR, npR * 2.0F, npR * 2.0F)
                For idxN As Integer = 0 To 3
                    Dim nAng As Single = t * 2.6F + CSng(idxN) * (MathF.PI * 0.5F)
                    Dim sx As Single = px + MathF.Cos(nAng) * (npR + 3.0F)
                    Dim sy As Single = _player.Y + MathF.Sin(nAng) * (npR + 3.0F)
                    Dim dPts As PointF() = {New PointF(sx, sy - 5.0F), New PointF(sx + 4.0F, sy), New PointF(sx, sy + 5.0F), New PointF(sx - 4.0F, sy)}
                    g.FillPolygon(npStarBrush, dPts)
                Next
            End Using
        ElseIf chaliceLv > 0 Then
            Dim chR As Single = 30.0F + MathF.Sin(t * 3.6F) * 2.0F
            Using chPen As New Pen(Color.FromArgb(95, 255, 212, 82), 1.8F)
                g.DrawEllipse(chPen, px - chR, py - chR * 0.62F, chR * 2.0F, chR * 1.24F)
            End Using
        End If

        ' 7. Frenzy Aura (Conqueror's Wrath active)
        If _player.FrenzyTimer > 0.0F Then
            Dim fPulse As Single = 0.5F + 0.5F * MathF.Sin(t * 14.0F)
            Dim frR As Single = 36.0F + fPulse * 6.0F
            Using frGlow As New Pen(Color.FromArgb(165, 255, 58, 72), 5.5F),
                  frCore As New Pen(Color.FromArgb(220, 255, 218, 92), 2.0F)
                g.DrawEllipse(frGlow, px - frR, _player.Y - frR, frR * 2.0F, frR * 2.0F)
                g.DrawEllipse(frCore, px - frR * 0.94F, _player.Y - frR * 0.94F, frR * 1.88F, frR * 1.88F)
            End Using
        End If

        ' 8. Golden Onigiri (Speed): cyan-gold wind streaks behind moving player
        If onigiriLv > 0 AndAlso _isMoving Then
            Dim backAng As Single = _player.AimAngle + MathF.PI
            Dim cosB As Single = MathF.Cos(backAng)
            Dim sinB As Single = MathF.Sin(backAng)
            Dim perpX As Single = -sinB
            Dim perpY As Single = cosB
            Using windPen As New Pen(Color.FromArgb(175, 135, 242, 255), 2.2F)
                windPen.StartCap = LineCap.Round
                windPen.EndCap = LineCap.Round
                For idxW As Integer = -1 To 1
                    Dim off As Single = CSng(idxW) * 9.0F
                    Dim lenW As Single = 18.0F + CSng(onigiriLv) * 3.0F + MathF.Sin(t * 18.0F + CSng(idxW)) * 4.0F
                    Dim sx As Single = _player.X + cosB * 18.0F + perpX * off
                    Dim sy As Single = _player.Y + sinB * 18.0F + perpY * off
                    g.DrawLine(windPen, sx, sy, sx + cosB * lenW, sy + sinB * lenW)
                Next
            End Using
        End If

        ' 9. Altrium (Cooldown): orbiting golden-cyan rune sparks
        If altriumLv > 0 Then
            Dim runeCount As Integer = 1 + altriumLv
            Using runeGlow As New SolidBrush(Color.FromArgb(110, 95, 232, 255)),
                  runeCore As New SolidBrush(Color.FromArgb(245, 255, 236, 128))
                For idxR As Integer = 0 To runeCount - 1
                    Dim rAng As Single = t * 3.8F + CSng(idxR) * (MathF.PI * 2.0F / CSng(runeCount))
                    Dim rx As Single = _player.X + MathF.Cos(rAng) * 36.0F
                    Dim ry As Single = _player.Y - 4.0F + MathF.Sin(rAng) * 24.0F
                    g.FillEllipse(runeGlow, rx - 6.0F, ry - 6.0F, 12.0F, 12.0F)
                    Dim rPts As PointF() = {New PointF(rx, ry - 4.5F), New PointF(rx + 3.5F, ry), New PointF(rx, ry + 4.5F), New PointF(rx - 3.5F, ry)}
                    g.FillPolygon(runeCore, rPts)
                Next
            End Using
        End If

        ' 10. Pumpkin Lantern (Area + ATK): warm amber orbiting lantern wisps
        If lanternLv > 0 Then
            Dim wispCount As Integer = 1 + (lanternLv \ 2)
            Using wispGlow As New SolidBrush(Color.FromArgb(105, 255, 138, 42)),
                  wispCore As New SolidBrush(Color.FromArgb(245, 255, 218, 96))
                For idxL As Integer = 0 To wispCount - 1
                    Dim lAng As Single = -t * 2.4F + CSng(idxL) * (MathF.PI * 2.0F / CSng(wispCount))
                    Dim lx As Single = _player.X + MathF.Cos(lAng) * 44.0F
                    Dim ly As Single = _player.Y - 6.0F + MathF.Sin(lAng) * 30.0F
                    g.FillEllipse(wispGlow, lx - 8.5F, ly - 8.5F, 17.0F, 17.0F)
                    g.FillEllipse(wispCore, lx - 3.8F, ly - 3.8F, 7.6F, 7.6F)
                Next
            End Using
        End If

        ' 11. Assassin's Mask (Crit): sharp crimson-violet diamond glint orbiting
        If maskLv > 0 Then
            Dim mAng As Single = t * 4.4F + 1.2F
            Dim mx As Single = _player.X + MathF.Cos(mAng) * 30.0F
            Dim my As Single = _player.Y - 8.0F + MathF.Sin(mAng) * 20.0F
            Using maskGlow As New SolidBrush(Color.FromArgb(120, 218, 62, 138)),
                  maskCore As New SolidBrush(Color.FromArgb(245, 255, 185, 224))
                g.FillEllipse(maskGlow, mx - 5.5F, my - 5.5F, 11.0F, 11.0F)
                Dim mPts As PointF() = {New PointF(mx, my - 4.5F), New PointF(mx + 3.2F, my), New PointF(mx, my + 4.5F), New PointF(mx - 3.2F, my)}
                g.FillPolygon(maskCore, mPts)
            End Using
        End If

        g.SmoothingMode = prevSmooth
    End Sub

    Private Sub DrawPlayer(g As Graphics)
        ' Blink subtly during invulnerability frames
        Dim invulnFlash As Boolean = (_player.InvulnTimer > 0.0F AndAlso (CInt(Math.Floor(_player.InvulnTimer * 18.0F)) Mod 2 = 0))
        If invulnFlash Then
            Using shieldPen As New Pen(Color.FromArgb(150, 255, 120, 120), 2.2F)
                g.DrawEllipse(shieldPen, _player.X - 32.0F, _player.Y - 32.0F, 64.0F, 64.0F)
            End Using
        End If

        Dim walkBob As Single = If(_isMoving AndAlso _player.DashTimer <= 0.0F, MathF.Sin(_walkAnimTime) * 2.6F, 0.0F)
        Dim wobbleDeg As Single = If(_isMoving AndAlso _player.DashTimer <= 0.0F, MathF.Sin(_walkAnimTime) * 6.0F, 0.0F)
        Dim shadowScale As Single = If(_player.DashTimer > 0.0F, 1.15F, 1.0F)

        Using shadowBrush As New SolidBrush(Color.FromArgb(120, 6, 8, 14))
            Dim sw As Single = 42.0F * shadowScale
            Dim sh As Single = 14.0F * shadowScale
            g.FillEllipse(shadowBrush, _player.X - sw / 2.0F, _player.Y + 18.0F, sw, sh)
        End Using

        DrawPlayerPassiveAuras(g)

        If _player.DashTimer > 0.0F Then
            Using auraPen As New Pen(Color.FromArgb(180, 110, 225, 255), 2.8F)
                g.DrawEllipse(auraPen, _player.X - 32.0F, _player.Y - 32.0F, 64.0F, 64.0F)
            End Using
        End If

        Dim wobbleState As GraphicsState = g.Save()
        g.TranslateTransform(_player.X, _player.Y + walkBob)
        g.RotateTransform(wobbleDeg)
        If AssetManager.PlayerVariant IsNot Nothing Then
            AssetManager.DrawSpriteVariant(g, AssetManager.PlayerVariant, 0.0F, -8.0F, 74.0F, _player.FacingLeft, invulnFlash)
        Else
            Dim footStride As Single = If(_isMoving AndAlso _player.DashTimer <= 0.0F, MathF.Sin(_walkAnimTime) * 3.0F, 0.0F)
            DrawFallbackPlayerChibi(g, 0.0F, 0.0F, _player.FacingLeft, footStride)
        End If
        g.Restore(wobbleState)

        ' Underfoot HP Bar & Dash Indicator
        Dim barW As Single = 58.0F
        Dim barX As Single = _player.X - barW * 0.5F
        Dim hpY As Single = _player.Y + 34.0F
        Dim hpRatio As Single = If(_player.MaxHP > 0, Math.Clamp(CSng(_player.HP) / CSng(_player.MaxHP), 0.0F, 1.0F), 0.0F)
        Dim hpColor As Color = If(hpRatio > 0.5F, Color.FromArgb(52, 215, 255), If(hpRatio > 0.28F, Color.FromArgb(245, 195, 65), Color.FromArgb(238, 68, 82)))

        Dim dashReady As Boolean = (_player.DashCooldown <= 0.0F)
        Dim dashCdTotal As Single = Math.Max(0.1F, GetDashCooldownDuration())
        Dim dashRatio As Single = Math.Clamp(1.0F - (_player.DashCooldown / dashCdTotal), 0.0F, 1.0F)
        Dim dashColor As Color = If(dashReady, Color.FromArgb(255, 218, 78), Color.FromArgb(145, 168, 200))

        Using trackBrush As New SolidBrush(Color.FromArgb(215, 18, 22, 34)),
              hpBrush As New SolidBrush(hpColor),
              dashBrush As New SolidBrush(dashColor),
              borderPen As New Pen(Color.FromArgb(220, 12, 16, 26), 1.2F)
            g.FillRectangle(trackBrush, barX, hpY, barW, 7.0F)
            If hpRatio > 0.0F Then
                g.FillRectangle(hpBrush, barX, hpY, barW * hpRatio, 7.0F)
            End If
            g.DrawRectangle(borderPen, barX, hpY, barW, 7.0F)

            g.FillRectangle(trackBrush, barX, hpY + 9.0F, barW, 4.0F)
            If dashRatio > 0.0F Then
                g.FillRectangle(dashBrush, barX, hpY + 9.0F, barW * dashRatio, 4.0F)
            End If
            g.DrawRectangle(borderPen, barX, hpY + 9.0F, barW, 4.0F)
        End Using
    End Sub

    Private Sub DrawFallbackPlayerChibi(g As Graphics, x As Single, y As Single, facingLeft As Boolean, footStride As Single)
        Dim pair As MasterServantPairSpec = If(_gameState = GameState.PlayerSelect, GetPreviewPair(), GetCurrentPair())
        Dim tunicCol As Color = If(pair IsNot Nothing, ControlPaint.Dark(pair.AccentColor, 0.15F), Color.FromArgb(44, 96, 198))
        Dim savedState As GraphicsState = g.Save()
        g.TranslateTransform(x, y)
        g.ScaleTransform(If(facingLeft, -1.32F, 1.32F), 1.32F)

        Using bootBrush As New SolidBrush(Color.FromArgb(52, 62, 92)),
              outlinePen As New Pen(Color.FromArgb(20, 24, 36), 1.6F)
            g.FillEllipse(bootBrush, -9.0F + footStride, 13.0F, 8.0F, 5.5F)
            g.DrawEllipse(outlinePen, -9.0F + footStride, 13.0F, 8.0F, 5.5F)
            g.FillEllipse(bootBrush, 1.5F - footStride, 13.0F, 8.0F, 5.5F)
            g.DrawEllipse(outlinePen, 1.5F - footStride, 13.0F, 8.0F, 5.5F)
        End Using

        Using bladeBrush As New SolidBrush(Color.FromArgb(218, 228, 242)),
              hiltBrush As New SolidBrush(Color.FromArgb(230, 185, 70)),
              outlinePen As New Pen(Color.FromArgb(28, 34, 52), 1.3F)
            Dim bladePoints As PointF() = {
                New PointF(11.0F, 5.0F),
                New PointF(24.0F, -7.0F),
                New PointF(26.0F, -4.0F),
                New PointF(13.0F, 8.0F)
            }
            g.FillPolygon(bladeBrush, bladePoints)
            g.DrawPolygon(outlinePen, bladePoints)
            g.FillRectangle(hiltBrush, 8.5F, 4.0F, 6.0F, 3.5F)
        End Using

        Using skirtBrush As New SolidBrush(tunicCol),
              apronBrush As New SolidBrush(Color.FromArgb(238, 242, 250)),
              trimBrush As New SolidBrush(Color.FromArgb(232, 190, 78)),
              outlinePen As New Pen(Color.FromArgb(20, 24, 38), 1.6F)
            Dim bodyPoints As PointF() = {
                New PointF(-8.0F, -2.0F),
                New PointF(8.0F, -2.0F),
                New PointF(12.5F, 14.5F),
                New PointF(-12.5F, 14.5F)
            }
            g.FillPolygon(skirtBrush, bodyPoints)
            g.FillRectangle(apronBrush, -5.0F, -1.0F, 10.0F, 14.5F)
            g.FillRectangle(trimBrush, -11.5F, 12.0F, 23.0F, 2.2F)
            g.DrawPolygon(outlinePen, bodyPoints)
        End Using

        Using skinBrush As New SolidBrush(Color.FromArgb(255, 224, 196)),
              hairBrush As New SolidBrush(Color.FromArgb(242, 200, 88)),
              hairShadeBrush As New SolidBrush(Color.FromArgb(216, 168, 56)),
              eyeBrush As New SolidBrush(Color.FromArgb(42, 168, 120)),
              ribbonBrush As New SolidBrush(Color.FromArgb(46, 98, 204)),
              outlinePen As New Pen(Color.FromArgb(26, 26, 38), 1.6F)
            g.FillEllipse(hairShadeBrush, -14.5F, -20.0F, 10.0F, 12.0F)
            g.DrawEllipse(outlinePen, -14.5F, -20.0F, 10.0F, 12.0F)
            g.FillRectangle(ribbonBrush, -12.0F, -17.0F, 4.5F, 6.0F)

            g.FillEllipse(skinBrush, -12.0F, -23.0F, 25.0F, 23.0F)
            g.DrawEllipse(outlinePen, -12.0F, -23.0F, 25.0F, 23.0F)

            g.FillPie(hairBrush, -13.0F, -24.5F, 27.0F, 18.0F, 185.0F, 170.0F)
            Dim bangPoints As PointF() = {
                New PointF(-10.0F, -16.0F),
                New PointF(-4.0F, -10.5F),
                New PointF(1.0F, -15.5F),
                New PointF(6.5F, -10.0F),
                New PointF(11.5F, -16.0F),
                New PointF(11.5F, -20.0F),
                New PointF(-10.0F, -20.0F)
            }
            g.FillPolygon(hairBrush, bangPoints)
            g.DrawArc(outlinePen, -13.0F, -24.5F, 27.0F, 18.0F, 185.0F, 170.0F)

            Using ahogePen As New Pen(Color.FromArgb(242, 200, 88), 2.6F)
                ahogePen.StartCap = LineCap.Round
                ahogePen.EndCap = LineCap.Round
                g.DrawBezier(ahogePen, 0.0F, -23.5F, -2.0F, -31.0F, 5.0F, -32.0F, 7.0F, -27.0F)
            End Using

            g.FillEllipse(eyeBrush, -1.5F, -13.5F, 4.2F, 5.2F)
            g.FillEllipse(eyeBrush, 5.5F, -13.5F, 4.2F, 5.2F)

            Using shineBrush As New SolidBrush(Color.White)
                g.FillEllipse(shineBrush, -0.5F, -12.8F, 1.7F, 1.7F)
                g.FillEllipse(shineBrush, 6.5F, -12.8F, 1.7F, 1.7F)
            End Using
        End Using

        g.Restore(savedState)
    End Sub

    Private Sub DrawProjectiles(g As Graphics)
        For Each proj As ProjectileEntity In _projectiles
            Dim lifeRatio As Single = Math.Clamp(proj.Life / proj.MaxLife, 0.0F, 1.0F)
            Dim alpha As Integer = CInt(Math.Round(255.0F * lifeRatio))

            Select Case proj.Kind
                Case ProjectileKind.SlashArc
                    Dim degCenter As Single = proj.Angle * (180.0F / MathF.PI)
                    Dim rect As New RectangleF(proj.X - proj.Radius, proj.Y - proj.Radius, proj.Radius * 2.0F, proj.Radius * 2.0F)
                    Dim auraW As Single = If(proj.IsEvolvedProjectile, 30.0F, 22.0F)
                    Dim mainW As Single = If(proj.IsEvolvedProjectile, 16.0F, 12.5F)
                    Using auraPen As New Pen(Color.FromArgb(CInt(alpha * 0.32F), proj.ColorPrimary), auraW),
                          outerPen As New Pen(Color.FromArgb(CInt(alpha * 0.78F), proj.ColorPrimary), mainW),
                          innerPen As New Pen(Color.FromArgb(alpha, proj.ColorSecondary), If(proj.IsEvolvedProjectile, 6.8F, 5.0F)),
                          razorPen As New Pen(Color.FromArgb(alpha, Color.White), 2.2F)
                        auraPen.StartCap = LineCap.Round : auraPen.EndCap = LineCap.Round
                        outerPen.StartCap = LineCap.Round : outerPen.EndCap = LineCap.Round
                        innerPen.StartCap = LineCap.Round : innerPen.EndCap = LineCap.Round
                        razorPen.StartCap = LineCap.Round : razorPen.EndCap = LineCap.Round
                        g.DrawArc(auraPen, rect, degCenter - 72.0F, 144.0F)
                        g.DrawArc(outerPen, rect, degCenter - 68.0F, 136.0F)
                        g.DrawArc(innerPen, rect, degCenter - 60.0F, 120.0F)
                        g.DrawArc(razorPen, rect, degCenter - 46.0F, 92.0F)
                    End Using
                    Dim tipAng As Single = proj.Angle + If(proj.IsEvolvedProjectile, 1.02F, 0.92F)
                    Dim tipX As Single = proj.X + MathF.Cos(tipAng) * proj.Radius
                    Dim tipY As Single = proj.Y + MathF.Sin(tipAng) * proj.Radius
                    Using tipBrush As New SolidBrush(Color.FromArgb(alpha, Color.White)),
                          tipGlow As New SolidBrush(Color.FromArgb(CInt(alpha * 0.55F), proj.ColorSecondary))
                        g.FillEllipse(tipGlow, tipX - 9.0F, tipY - 9.0F, 18.0F, 18.0F)
                        g.FillEllipse(tipBrush, tipX - 3.5F, tipY - 3.5F, 7.0F, 7.0F)
                    End Using

                Case ProjectileKind.VictoryBeam
                    Dim savedState As GraphicsState = g.Save()
                    g.TranslateTransform(proj.X, proj.Y)
                    g.RotateTransform(proj.Angle * (180.0F / MathF.PI))
                    Dim beamWidth As Single = proj.Width * (0.62F + 0.38F * lifeRatio)
                    Using bloomBrush As New SolidBrush(Color.FromArgb(CInt(alpha * 0.28F), proj.ColorPrimary)),
                          outerBrush As New SolidBrush(Color.FromArgb(CInt(alpha * 0.68F), proj.ColorPrimary)),
                          coreBrush As New SolidBrush(Color.FromArgb(alpha, proj.ColorSecondary)),
                          hotBrush As New SolidBrush(Color.FromArgb(alpha, Color.White)),
                          flareBrush As New SolidBrush(Color.FromArgb(alpha, 255, 248, 210)),
                          flarePen As New Pen(Color.FromArgb(alpha, proj.ColorSecondary), 2.6F)
                        g.FillRectangle(bloomBrush, 0.0F, -beamWidth * 0.78F, proj.Length, beamWidth * 1.56F)
                        g.FillRectangle(outerBrush, 0.0F, -beamWidth * 0.52F, proj.Length, beamWidth * 1.04F)
                        g.FillRectangle(coreBrush, 0.0F, -beamWidth * 0.27F, proj.Length, beamWidth * 0.54F)
                        g.FillRectangle(hotBrush, 0.0F, -beamWidth * 0.11F, proj.Length, beamWidth * 0.22F)
                        g.FillEllipse(bloomBrush, -26.0F, -beamWidth * 0.90F, 56.0F, beamWidth * 1.80F)
                        g.FillEllipse(flareBrush, -16.0F, -beamWidth * 0.58F, 36.0F, beamWidth * 1.16F)
                        g.DrawLine(flarePen, -22.0F, 0.0F, 28.0F, 0.0F)
                        g.DrawLine(flarePen, 0.0F, -beamWidth * 0.72F, 0.0F, beamWidth * 0.72F)

                        If String.Equals(proj.VisualTag, "enuma", StringComparison.Ordinal) Then
                            Using eaAbyssPen As New Pen(Color.FromArgb(CInt(alpha * 0.75F), 48, 8, 22), 3.6F),
                                  eaRingPen As New Pen(Color.FromArgb(alpha, 255, 224, 96), 2.8F),
                                  eaEdgePen As New Pen(Color.FromArgb(CInt(alpha * 0.85F), 255, 86, 98), 2.2F)
                                For seg As Single = 36.0F To proj.Length - 24.0F Step 52.0F
                                    g.DrawEllipse(eaRingPen, seg - 11.0F, -beamWidth * 0.50F, 22.0F, beamWidth)
                                    g.DrawEllipse(eaAbyssPen, seg - 6.0F, -beamWidth * 0.34F, 12.0F, beamWidth * 0.68F)
                                Next
                                For segE As Single = 0.0F To proj.Length - 45.0F Step 45.0F
                                    Dim jagY As Single = If((CInt(segE / 45.0F) Mod 2) = 0, beamWidth * 0.58F, beamWidth * 0.38F)
                                    g.DrawLine(eaEdgePen, segE, -jagY, segE + 45.0F, -beamWidth * 0.48F)
                                    g.DrawLine(eaEdgePen, segE, jagY, segE + 45.0F, beamWidth * 0.48F)
                                Next
                            End Using
                        Else
                            For segS As Single = 55.0F To proj.Length - 40.0F Step 90.0F
                                g.FillEllipse(hotBrush, segS - 5.0F, -5.0F, 10.0F, 10.0F)
                            Next
                        End If
                    End Using
                    g.Restore(savedState)

                Case ProjectileKind.NovaRing
                    Dim progN As Single = 1.0F - lifeRatio
                    Dim currentRadius As Single = Math.Max(6.0F, proj.Length * progN)
                    Using fillBrush As New SolidBrush(Color.FromArgb(CInt(alpha * 0.24F), proj.ColorPrimary)),
                          glowPen As New Pen(Color.FromArgb(CInt(alpha * 0.45F), proj.ColorPrimary), Math.Max(6.0F, proj.Width * 1.9F * lifeRatio)),
                          ringPen As New Pen(Color.FromArgb(alpha, proj.ColorSecondary), Math.Max(2.2F, proj.Width * lifeRatio)),
                          innerPen As New Pen(Color.FromArgb(CInt(alpha * 0.72F), Color.White), 2.0F),
                          runeBrush As New SolidBrush(Color.FromArgb(alpha, Color.White))
                        g.FillEllipse(fillBrush, proj.X - currentRadius, proj.Y - currentRadius, currentRadius * 2.0F, currentRadius * 2.0F)
                        g.DrawEllipse(glowPen, proj.X - currentRadius, proj.Y - currentRadius, currentRadius * 2.0F, currentRadius * 2.0F)
                        g.DrawEllipse(ringPen, proj.X - currentRadius, proj.Y - currentRadius, currentRadius * 2.0F, currentRadius * 2.0F)
                        g.DrawEllipse(innerPen, proj.X - currentRadius * 0.74F, proj.Y - currentRadius * 0.74F, currentRadius * 1.48F, currentRadius * 1.48F)
                        For rIdx As Integer = 0 To 7
                            Dim rAng As Single = progN * 2.4F + CSng(rIdx) * (MathF.PI / 4.0F)
                            Dim rx As Single = proj.X + MathF.Cos(rAng) * currentRadius
                            Dim ry As Single = proj.Y + MathF.Sin(rAng) * currentRadius
                            g.FillEllipse(runeBrush, rx - 3.2F, ry - 3.2F, 6.4F, 6.4F)
                        Next
                    End Using

                Case ProjectileKind.HomingSpear, ProjectileKind.CrimsonPiercer
                    If String.Equals(proj.VisualTag, "apollo", StringComparison.Ordinal) Then
                        Dim rAp As Single = Math.Max(11.0F, proj.Radius * 0.88F)
                        Dim tailX As Single = proj.X - MathF.Cos(proj.Angle) * 32.0F
                        Dim tailY As Single = proj.Y - MathF.Sin(proj.Angle) * 32.0F
                        Using apTail As New Pen(Color.FromArgb(CInt(alpha * 0.58F), Color.FromArgb(255, 224, 96)), 9.0F),
                              apHalo As New SolidBrush(Color.FromArgb(CInt(alpha * 0.52F), proj.ColorPrimary)),
                              apBody As New SolidBrush(Color.FromArgb(alpha, proj.ColorSecondary)),
                              apEar As New SolidBrush(Color.FromArgb(alpha, 248, 202, 72)),
                              apInk As New Pen(Color.FromArgb(alpha, 48, 34, 42), 1.6F)
                            apTail.StartCap = LineCap.Round : apTail.EndCap = LineCap.Round
                            g.DrawLine(apTail, tailX, tailY, proj.X, proj.Y)
                            g.FillEllipse(apHalo, proj.X - rAp * 1.70F, proj.Y - rAp * 1.70F, rAp * 3.4F, rAp * 3.4F)
                            g.FillEllipse(apEar, proj.X - rAp * 1.15F, proj.Y - rAp * 0.55F, rAp * 0.55F, rAp * 0.55F)
                            g.FillEllipse(apEar, proj.X + rAp * 0.60F, proj.Y - rAp * 0.55F, rAp * 0.55F, rAp * 0.55F)
                            g.FillEllipse(apBody, proj.X - rAp, proj.Y - rAp * 0.9F, rAp * 2.0F, rAp * 1.8F)
                            g.DrawEllipse(apInk, proj.X - rAp, proj.Y - rAp * 0.9F, rAp * 2.0F, rAp * 1.8F)
                            g.DrawLine(apInk, proj.X - rAp * 0.42F, proj.Y - 1.5F, proj.X - rAp * 0.14F, proj.Y - 1.5F)
                            g.DrawLine(apInk, proj.X + rAp * 0.14F, proj.Y - 1.5F, proj.X + rAp * 0.42F, proj.Y - 1.5F)
                        End Using
                    ElseIf String.Equals(proj.VisualTag, "stone", StringComparison.Ordinal) Then
                        Dim rSt As Single = Math.Max(7.0F, proj.Radius)
                        Dim tailX As Single = proj.X - MathF.Cos(proj.Angle) * 24.0F
                        Dim tailY As Single = proj.Y - MathF.Sin(proj.Angle) * 24.0F
                        Dim stPts As PointF() = {
                            New PointF(proj.X - rSt * 0.85F, proj.Y - rSt * 0.25F),
                            New PointF(proj.X - rSt * 0.15F, proj.Y - rSt * 0.90F),
                            New PointF(proj.X + rSt * 0.88F, proj.Y - rSt * 0.30F),
                            New PointF(proj.X + rSt * 0.62F, proj.Y + rSt * 0.82F),
                            New PointF(proj.X - rSt * 0.68F, proj.Y + rSt * 0.72F)
                        }
                        Using stTail As New Pen(Color.FromArgb(CInt(alpha * 0.45F), 215, 224, 245), 5.5F),
                              stBrush As New SolidBrush(Color.FromArgb(alpha, proj.ColorPrimary)),
                              stPen As New Pen(Color.FromArgb(alpha, 52, 46, 56), 1.6F)
                            stTail.StartCap = LineCap.Round : stTail.EndCap = LineCap.Round
                            g.DrawLine(stTail, tailX, tailY, proj.X, proj.Y)
                            g.FillPolygon(stBrush, stPts)
                            g.DrawPolygon(stPen, stPts)
                        End Using
                    Else
                        Dim savedState As GraphicsState = g.Save()
                        g.TranslateTransform(proj.X, proj.Y)
                        g.RotateTransform(proj.Angle * (180.0F / MathF.PI))
                        Dim len As Single = proj.Length
                        Dim halfH As Single = If(proj.Kind = ProjectileKind.CrimsonPiercer, 7.8F, 5.2F)
                        Dim spearPts As PointF() = {
                            New PointF(len * 0.65F, 0.0F),
                            New PointF(-len * 0.40F, -halfH),
                            New PointF(-len * 0.20F, 0.0F),
                            New PointF(-len * 0.40F, halfH)
                        }
                        Using bloomPen As New Pen(Color.FromArgb(CInt(alpha * 0.42F), proj.ColorPrimary), 12.0F),
                              glowPen As New Pen(Color.FromArgb(CInt(alpha * 0.75F), proj.ColorPrimary), 6.0F),
                              conePen As New Pen(Color.FromArgb(CInt(alpha * 0.82F), proj.ColorSecondary), 2.2F),
                              spearBrush As New SolidBrush(Color.FromArgb(alpha, proj.ColorPrimary)),
                              corePen As New Pen(Color.FromArgb(alpha, Color.White), 2.2F)
                            bloomPen.StartCap = LineCap.Round : bloomPen.EndCap = LineCap.Round
                            g.DrawLine(bloomPen, -len * 1.75F, 0.0F, len * 0.2F, 0.0F)
                            g.DrawLine(glowPen, -len * 1.15F, 0.0F, len * 0.35F, 0.0F)
                            g.DrawLine(conePen, len * 0.55F, 0.0F, -len * 0.35F, -halfH * 1.75F)
                            g.DrawLine(conePen, len * 0.55F, 0.0F, -len * 0.35F, halfH * 1.75F)
                            g.FillPolygon(spearBrush, spearPts)
                            g.DrawLine(corePen, -len * 0.30F, 0.0F, len * 0.58F, 0.0F)
                        End Using
                        g.Restore(savedState)
                    End If

                Case ProjectileKind.RailgunBullet
                    Dim savedState As GraphicsState = g.Save()
                    g.TranslateTransform(proj.X, proj.Y)
                    g.RotateTransform(proj.Angle * (180.0F / MathF.PI))
                    Dim len As Single = proj.Length
                    Dim halfW As Single = If(proj.IsEvolvedProjectile, 5.2F, 4.0F)
                    Dim lancePts As PointF() = {
                        New PointF(len * 0.62F, 0.0F),
                        New PointF(len * 0.08F, -halfW * 1.55F),
                        New PointF(len * 0.16F, -halfW * 0.55F),
                        New PointF(-len * 0.55F, -halfW * 0.55F),
                        New PointF(-len * 0.55F, halfW * 0.55F),
                        New PointF(len * 0.16F, halfW * 0.55F),
                        New PointF(len * 0.08F, halfW * 1.55F)
                    }
                    Using trailPen As New Pen(Color.FromArgb(CInt(alpha * 0.52F), proj.ColorPrimary), halfW * 2.8F),
                          conePen As New Pen(Color.FromArgb(CInt(alpha * 0.72F), proj.ColorSecondary), 1.8F),
                          slugBrush As New SolidBrush(Color.FromArgb(alpha, proj.ColorPrimary)),
                          coreBrush As New SolidBrush(Color.FromArgb(alpha, Color.White))
                        trailPen.StartCap = LineCap.Round : trailPen.EndCap = LineCap.Round
                        g.DrawLine(trailPen, -len * 1.55F, 0.0F, len * 0.35F, 0.0F)
                        g.DrawLine(conePen, len * 0.52F, 0.0F, -len * 0.25F, -halfW * 2.2F)
                        g.DrawLine(conePen, len * 0.52F, 0.0F, -len * 0.25F, halfW * 2.2F)
                        g.FillPolygon(slugBrush, lancePts)
                        g.FillRectangle(coreBrush, -len * 0.40F, -halfW * 0.32F, len * 0.88F, halfW * 0.64F)
                    End Using
                    g.Restore(savedState)

                Case ProjectileKind.GunBullet
                    Dim savedState As GraphicsState = g.Save()
                    g.TranslateTransform(proj.X, proj.Y)
                    g.RotateTransform(proj.Angle * (180.0F / MathF.PI))
                    Dim len As Single = Math.Max(14.0F, proj.Length)
                    If String.Equals(proj.VisualTag, "black_key", StringComparison.Ordinal) Then
                        Dim bkPts As PointF() = {New PointF(len * 0.72F, 0.0F), New PointF(-len * 0.45F, -4.4F), New PointF(-len * 0.45F, 4.4F)}
                        Using bkTrail As New Pen(Color.FromArgb(CInt(alpha * 0.48F), proj.ColorSecondary), 5.0F),
                              bkBrush As New SolidBrush(Color.FromArgb(alpha, proj.ColorPrimary)),
                              coreLine As New Pen(Color.FromArgb(alpha, Color.White), 1.6F),
                              hiltPen As New Pen(Color.FromArgb(alpha, proj.ColorSecondary), 2.8F)
                            bkTrail.StartCap = LineCap.Round : bkTrail.EndCap = LineCap.Round
                            g.DrawLine(bkTrail, -len * 1.15F, 0.0F, len * 0.35F, 0.0F)
                            g.FillPolygon(bkBrush, bkPts)
                            g.DrawLine(coreLine, -len * 0.30F, 0.0F, len * 0.60F, 0.0F)
                            g.DrawLine(hiltPen, -len * 0.55F, -6.5F, -len * 0.55F, 6.5F)
                        End Using
                    ElseIf String.Equals(proj.VisualTag, "fan", StringComparison.Ordinal) Then
                        Dim rf As Single = Math.Max(7.5F, proj.Radius * 0.88F)
                        Using flameTail As New Pen(Color.FromArgb(CInt(alpha * 0.50F), Color.FromArgb(255, 86, 36)), rf * 1.55F),
                              flameOuter As New SolidBrush(Color.FromArgb(CInt(alpha * 0.75F), proj.ColorPrimary)),
                              flameCore As New SolidBrush(Color.FromArgb(alpha, proj.ColorSecondary)),
                              flameHot As New SolidBrush(Color.FromArgb(alpha, Color.White))
                            flameTail.StartCap = LineCap.Round : flameTail.EndCap = LineCap.Round
                            g.DrawLine(flameTail, -rf * 2.2F, 0.0F, 0.0F, 0.0F)
                            g.FillEllipse(flameOuter, -rf * 1.35F, -rf * 1.15F, rf * 2.7F, rf * 2.3F)
                            g.FillEllipse(flameCore, -rf * 0.68F, -rf * 0.62F, rf * 1.36F, rf * 1.24F)
                            g.FillEllipse(flameHot, -rf * 0.30F, -rf * 0.28F, rf * 0.60F, rf * 0.56F)
                        End Using
                    Else
                        Dim isGat As Boolean = String.Equals(proj.VisualTag, "gatling", StringComparison.Ordinal)
                        Using bloomPen As New Pen(Color.FromArgb(CInt(alpha * 0.38F), proj.ColorPrimary), If(isGat, 11.0F, 7.0F)),
                              trailPen As New Pen(Color.FromArgb(CInt(alpha * 0.78F), proj.ColorSecondary), If(isGat, 5.5F, 3.8F)),
                              corePen As New Pen(Color.FromArgb(alpha, Color.White), If(isGat, 2.4F, 1.8F))
                            bloomPen.StartCap = LineCap.Round : bloomPen.EndCap = LineCap.Round
                            trailPen.StartCap = LineCap.Round : trailPen.EndCap = LineCap.Round
                            corePen.StartCap = LineCap.Round : corePen.EndCap = LineCap.Round
                            g.DrawLine(bloomPen, -len * 1.35F, 0.0F, len * 0.40F, 0.0F)
                            g.DrawLine(trailPen, -len * 0.90F, 0.0F, len * 0.45F, 0.0F)
                            g.DrawLine(corePen, -len * 0.35F, 0.0F, len * 0.52F, 0.0F)
                        End Using
                    End If
                    g.Restore(savedState)

                Case ProjectileKind.BoomerangBlade
                    Dim savedState As GraphicsState = g.Save()
                    g.TranslateTransform(proj.X, proj.Y)
                    g.RotateTransform(proj.SpinAngle * (180.0F / MathF.PI))
                    If String.Equals(proj.VisualTag, "pillow_yes", StringComparison.Ordinal) OrElse String.Equals(proj.VisualTag, "pillow_no", StringComparison.Ordinal) Then
                        Dim pw As Single = proj.Radius * 1.65F
                        Dim ph As Single = proj.Radius * 0.98F
                        Dim pilLabel As String = If(String.Equals(proj.VisualTag, "pillow_yes", StringComparison.Ordinal), "YES", "NO")
                        Using pilGlow As New SolidBrush(Color.FromArgb(CInt(alpha * 0.42F), proj.ColorPrimary)),
                              pilBrush As New SolidBrush(Color.FromArgb(alpha, proj.ColorPrimary)),
                              pilPen As New Pen(Color.FromArgb(alpha, 52, 36, 48), 2.0F),
                              pilRim As New Pen(Color.FromArgb(alpha, Color.White), 1.6F),
                              pilTxtBrush As New SolidBrush(Color.FromArgb(alpha, proj.ColorSecondary)),
                              pilFont As New Font("Segoe UI", 8.2F, FontStyle.Bold),
                              pilFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                            g.FillEllipse(pilGlow, -pw * 0.72F, -ph * 0.85F, pw * 1.44F, ph * 1.70F)
                            Dim pilRect As New RectangleF(-pw * 0.5F, -ph * 0.5F, pw, ph)
                            g.FillRectangle(pilBrush, pilRect)
                            g.DrawRectangle(pilPen, pilRect.X, pilRect.Y, pilRect.Width, pilRect.Height)
                            g.DrawRectangle(pilRim, pilRect.X + 2.5F, pilRect.Y + 2.5F, pilRect.Width - 5.0F, pilRect.Height - 5.0F)
                            g.DrawString(pilLabel, pilFont, pilTxtBrush, pilRect, pilFmt)
                        End Using
                    Else
                        Dim r As Single = proj.Radius * 1.08F
                        Dim arcPts As PointF() = {
                            New PointF(0.0F, -r),
                            New PointF(r * 0.54F, -r * 0.35F),
                            New PointF(r * 0.24F, 0.0F),
                            New PointF(r * 0.54F, r * 0.35F),
                            New PointF(0.0F, r),
                            New PointF(-r * 0.36F, 0.0F)
                        }
                        Using swirlGlow As New Pen(Color.FromArgb(CInt(alpha * 0.42F), proj.ColorSecondary), 6.0F),
                              ringPen As New Pen(Color.FromArgb(CInt(alpha * 0.85F), proj.ColorSecondary), 2.6F),
                              bladeBrush As New SolidBrush(Color.FromArgb(alpha, proj.ColorPrimary)),
                              edgePen As New Pen(Color.FromArgb(alpha, Color.White), 2.2F)
                            swirlGlow.StartCap = LineCap.Round : swirlGlow.EndCap = LineCap.Round
                            g.DrawArc(swirlGlow, -r, -r, r * 2.0F, r * 2.0F, 0.0F, 130.0F)
                            g.DrawArc(swirlGlow, -r, -r, r * 2.0F, r * 2.0F, 180.0F, 130.0F)
                            g.DrawEllipse(ringPen, -r * 0.96F, -r * 0.96F, r * 1.92F, r * 1.92F)
                            g.FillPolygon(bladeBrush, arcPts)
                            g.DrawPolygon(edgePen, arcPts)
                        End Using
                    End If
                    g.Restore(savedState)

                Case ProjectileKind.LightningArc
                    Dim x1 As Single = proj.X
                    Dim y1 As Single = proj.Y
                    Dim x2 As Single = proj.VelX
                    Dim y2 As Single = proj.VelY
                    Dim dxL As Single = x2 - x1
                    Dim dyL As Single = y2 - y1
                    Dim lenL As Single = MathF.Sqrt(dxL * dxL + dyL * dyL)
                    If lenL > 1.0F Then
                        Dim px As Single = -dyL / lenL
                        Dim py As Single = dxL / lenL
                        Dim flick As Single = MathF.Sin(_elapsedTime * 55.0F + x1 * 0.1F)
                        Dim jitter As Single = If(proj.IsEvolvedProjectile, 18.0F, 13.0F) * (0.75F + 0.35F * flick)
                        Dim pts(5) As PointF
                        pts(0) = New PointF(x1, y1)
                        pts(1) = New PointF(x1 + dxL * 0.20F + px * jitter, y1 + dyL * 0.20F + py * jitter)
                        pts(2) = New PointF(x1 + dxL * 0.42F - px * jitter * 0.95F, y1 + dyL * 0.42F - py * jitter * 0.95F)
                        pts(3) = New PointF(x1 + dxL * 0.64F + px * jitter * 0.85F, y1 + dyL * 0.64F + py * jitter * 0.85F)
                        pts(4) = New PointF(x1 + dxL * 0.84F - px * jitter * 0.65F, y1 + dyL * 0.84F - py * jitter * 0.65F)
                        pts(5) = New PointF(x2, y2)
                        Dim branchMid As New PointF(pts(2).X + px * jitter * 1.4F + dxL * 0.08F, pts(2).Y + py * jitter * 1.4F + dyL * 0.08F)
                        Dim branchTip As New PointF(branchMid.X + px * jitter * 0.8F + dxL * 0.12F, branchMid.Y + py * jitter * 0.8F + dyL * 0.12F)
                        Using bloomPen As New Pen(Color.FromArgb(CInt(alpha * 0.42F), proj.ColorPrimary), proj.Width * 4.2F),
                              glowPen As New Pen(Color.FromArgb(CInt(alpha * 0.82F), proj.ColorPrimary), proj.Width * 2.2F),
                              corePen As New Pen(Color.FromArgb(alpha, proj.ColorSecondary), Math.Max(2.0F, proj.Width * 0.80F)),
                              branchPen As New Pen(Color.FromArgb(CInt(alpha * 0.78F), proj.ColorSecondary), Math.Max(1.6F, proj.Width * 0.75F)),
                              nodeBrush As New SolidBrush(Color.FromArgb(alpha, Color.White))
                            bloomPen.StartCap = LineCap.Round : bloomPen.EndCap = LineCap.Round
                            glowPen.StartCap = LineCap.Round : glowPen.EndCap = LineCap.Round
                            corePen.StartCap = LineCap.Round : corePen.EndCap = LineCap.Round
                            g.DrawLines(bloomPen, pts)
                            g.DrawLines(glowPen, pts)
                            g.DrawLines(corePen, pts)
                            g.DrawLine(branchPen, pts(2), branchMid)
                            g.DrawLine(branchPen, branchMid, branchTip)
                            Dim nr As Single = If(proj.IsEvolvedProjectile, 6.5F, 4.5F)
                            g.FillEllipse(nodeBrush, x2 - nr, y2 - nr, nr * 2.0F, nr * 2.0F)
                        End Using
                    End If

                Case Else
                    Dim savedState As GraphicsState = g.Save()
                    g.TranslateTransform(proj.X, proj.Y)
                    g.RotateTransform(proj.Angle * (180.0F / MathF.PI))
                    Dim r As Single = Math.Max(7.0F, proj.Radius)
                    Dim swordPts As PointF() = {
                        New PointF(r * 1.95F, 0.0F),
                        New PointF(r * 0.35F, -r * 0.62F),
                        New PointF(-r * 1.15F, -r * 0.34F),
                        New PointF(-r * 1.15F, r * 0.34F),
                        New PointF(r * 0.35F, r * 0.62F)
                    }
                    Using tailPen As New Pen(Color.FromArgb(CInt(alpha * 0.50F), proj.ColorPrimary), r * 1.1F),
                          glowBrush As New SolidBrush(Color.FromArgb(CInt(alpha * 0.42F), proj.ColorPrimary)),
                          coreBrush As New SolidBrush(Color.FromArgb(alpha, proj.ColorPrimary)),
                          innerPen As New Pen(Color.FromArgb(alpha, proj.ColorSecondary), 2.0F),
                          guardPen As New Pen(Color.FromArgb(alpha, Color.White), 2.0F)
                        tailPen.StartCap = LineCap.Round : tailPen.EndCap = LineCap.Round
                        g.DrawLine(tailPen, -r * 2.6F, 0.0F, 0.0F, 0.0F)
                        g.FillEllipse(glowBrush, -r * 1.7F, -r * 1.25F, r * 3.4F, r * 2.5F)
                        g.FillPolygon(coreBrush, swordPts)
                        g.DrawLine(innerPen, -r * 0.9F, 0.0F, r * 1.75F, 0.0F)
                        g.DrawLine(guardPen, -r * 0.75F, -r * 0.68F, -r * 0.75F, r * 0.68F)
                    End Using
                    g.Restore(savedState)
            End Select
        Next
    End Sub

    Private Sub DrawParticles(g As Graphics)
        If _particles.Count = 0 Then
            Return
        End If

        Dim cullLeft As Single = _cameraX - 40.0F
        Dim cullRight As Single = _cameraX + CSng(ClientSize.Width) + 40.0F
        Dim cullTop As Single = _cameraY - 40.0F
        Dim cullBottom As Single = _cameraY + CSng(ClientSize.Height) + 40.0F

        Dim starPts(7) As PointF
        Using pBrush As New SolidBrush(Color.White)
            For Each pt As ParticleEntity In _particles
                If pt.X < cullLeft OrElse pt.X > cullRight OrElse pt.Y < cullTop OrElse pt.Y > cullBottom Then
                    Continue For
                End If
                Dim ratio As Single = Math.Clamp(pt.Life / Math.Max(0.01F, pt.MaxLife), 0.0F, 1.0F)
                Select Case pt.Shape
                    Case ParticleShape.Star
                        Dim alpha As Integer = CInt(Math.Round(245.0F * ratio))
                        Dim outerR As Single = Math.Max(2.5F, pt.Size * (0.45F + 0.65F * ratio))
                        Dim innerR As Single = outerR * 0.36F
                        starPts(0) = New PointF(pt.X, pt.Y - outerR)
                        starPts(1) = New PointF(pt.X + innerR, pt.Y - innerR)
                        starPts(2) = New PointF(pt.X + outerR, pt.Y)
                        starPts(3) = New PointF(pt.X + innerR, pt.Y + innerR)
                        starPts(4) = New PointF(pt.X, pt.Y + outerR)
                        starPts(5) = New PointF(pt.X - innerR, pt.Y + innerR)
                        starPts(6) = New PointF(pt.X - outerR, pt.Y)
                        starPts(7) = New PointF(pt.X - innerR, pt.Y - innerR)
                        pBrush.Color = Color.FromArgb(alpha, pt.Color)
                        g.FillPolygon(pBrush, starPts)

                    Case ParticleShape.Smoke
                        Dim alpha As Integer = CInt(Math.Round(150.0F * ratio))
                        Dim sz As Single = Math.Max(3.0F, pt.Size * (1.55F - 0.55F * ratio))
                        pBrush.Color = Color.FromArgb(alpha, pt.Color)
                        g.FillEllipse(pBrush, pt.X - sz * 0.5F, pt.Y - sz * 0.5F, sz, sz)

                    Case Else
                        Dim alpha As Integer = CInt(Math.Round(230.0F * ratio))
                        Dim sz As Single = Math.Max(1.5F, pt.Size * ratio)
                        pBrush.Color = Color.FromArgb(alpha, pt.Color)
                        g.FillEllipse(pBrush, pt.X - sz * 0.5F, pt.Y - sz * 0.5F, sz, sz)
                End Select
            Next
        End Using
    End Sub

    Private Sub DrawDamageTexts(g As Graphics)
        If _damageTexts.Count = 0 Then
            Return
        End If

        Dim cullLeft As Single = _cameraX - 80.0F
        Dim cullRight As Single = _cameraX + CSng(ClientSize.Width) + 80.0F
        Dim cullTop As Single = _cameraY - 80.0F
        Dim cullBottom As Single = _cameraY + CSng(ClientSize.Height) + 80.0F

        Using normalFont As New Font("Segoe UI", 9.5F, FontStyle.Bold),
              bigFont As New Font("Segoe UI", 11.5F, FontStyle.Bold),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center},
              shadowBrush As New SolidBrush(Color.Black),
              textBrush As New SolidBrush(Color.White)
            For Each txt As DamageTextEntity In _damageTexts
                If txt.X < cullLeft OrElse txt.X > cullRight OrElse txt.Y < cullTop OrElse txt.Y > cullBottom Then
                    Continue For
                End If
                Dim ratio As Single = Math.Clamp(txt.Life / txt.MaxLife, 0.0F, 1.0F)
                Dim alpha As Integer = CInt(Math.Round(255.0F * ratio))
                Dim f As Font = If(txt.IsCritOrBig, bigFont, normalFont)

                shadowBrush.Color = Color.FromArgb(alpha, 12, 14, 22)
                textBrush.Color = Color.FromArgb(alpha, txt.Color)
                g.DrawString(txt.Text, f, shadowBrush, txt.X - 1.0F, txt.Y, centerFmt)
                g.DrawString(txt.Text, f, shadowBrush, txt.X + 1.0F, txt.Y, centerFmt)
                g.DrawString(txt.Text, f, shadowBrush, txt.X, txt.Y - 1.0F, centerFmt)
                g.DrawString(txt.Text, f, shadowBrush, txt.X, txt.Y + 1.0F, centerFmt)
                g.DrawString(txt.Text, f, textBrush, txt.X, txt.Y, centerFmt)
            Next
        End Using
    End Sub

    Private Sub DrawHud(g As Graphics)
        _langButtonRect = RectangleF.Empty
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        ' 1. Top EXP Bar (stops cleanly before top-right portraits, gold trim + pointed end cap + Lv.XX)
        Dim expBarW As Single = Math.Max(320.0F, w - 165.0F)
        Dim expRatio As Single = If(_player.ExpToNext > 0, Math.Clamp(CSng(_player.Exp) / CSng(_player.ExpToNext), 0.0F, 1.0F), 0.0F)
        Using expTrackBrush As New SolidBrush(Color.FromArgb(230, 26, 20, 18)),
              expFillBrush As New SolidBrush(Color.FromArgb(232, 196, 48)),
              expShineBrush As New SolidBrush(Color.FromArgb(255, 236, 136)),
              expBorderPen As New Pen(Color.FromArgb(235, 224, 186, 86), 1.8F),
              lvFont As New Font("Segoe UI", 9.8F, FontStyle.Bold),
              outlineBrush As New SolidBrush(Color.FromArgb(245, 16, 18, 28)),
              whiteBrush As New SolidBrush(Color.FromArgb(248, 250, 255)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

            Dim capPts As PointF() = {
                New PointF(0.0F, 0.0F),
                New PointF(expBarW, 0.0F),
                New PointF(expBarW + 9.0F, 8.0F),
                New PointF(expBarW, 16.0F),
                New PointF(0.0F, 16.0F)
            }
            g.FillPolygon(expTrackBrush, capPts)
            If expRatio > 0.0F Then
                Dim fillW As Single = expBarW * expRatio
                g.FillRectangle(expFillBrush, 0.0F, 1.0F, fillW, 14.0F)
                g.FillRectangle(expShineBrush, 0.0F, 1.5F, fillW, 3.5F)
            End If
            g.DrawPolygon(expBorderPen, capPts)

            Dim lvText As String = String.Format(CultureInfo.InvariantCulture, "Lv.{0}", _player.Level)
            Dim lvRect As New RectangleF(expBarW - 64.0F, 1.0F, 60.0F, 18.0F)
            g.DrawString(lvText, lvFont, outlineBrush, New RectangleF(lvRect.X + 1.2F, lvRect.Y + 1.2F, lvRect.Width, lvRect.Height), centerFmt)
            g.DrawString(lvText, lvFont, whiteBrush, lvRect, centerFmt)

            ' 2. Top-Center Pill/Hex Timer Frame with Stopwatch Icon (Countdown / Escape / Endless)
            Dim cx As Single = w * 0.5F
            Dim hexPts As PointF() = {
                New PointF(cx - 74.0F, 37.0F),
                New PointF(cx - 58.0F, 21.0F),
                New PointF(cx + 58.0F, 21.0F),
                New PointF(cx + 74.0F, 37.0F),
                New PointF(cx + 58.0F, 53.0F),
                New PointF(cx - 58.0F, 53.0F)
            }
            Dim timerBorderCol As Color = If(_escapePhaseActive, Color.FromArgb(245, 78, 240, 255), Color.FromArgb(228, 212, 224, 242))
            Using hexBrush As New SolidBrush(Color.FromArgb(222, 16, 22, 36)),
                  hexPen As New Pen(timerBorderCol, 2.0F),
                  timerFont As New Font("Segoe UI", 12.5F, FontStyle.Bold),
                  timerBrush As New SolidBrush(If(_escapePhaseActive, Color.FromArgb(135, 250, 255), Color.White)),
                  clockPen As New Pen(If(_escapePhaseActive, Color.FromArgb(135, 250, 255), Color.White), 1.6F)
                g.FillPolygon(hexBrush, hexPts)
                g.DrawPolygon(hexPen, hexPts)

                ' Small stopwatch icon inside left of timer frame
                g.DrawEllipse(clockPen, cx - 50.0F, 30.0F, 14.0F, 14.0F)
                g.DrawLine(clockPen, cx - 43.0F, 37.0F, cx - 43.0F, 32.5F)
                g.DrawLine(clockPen, cx - 43.0F, 37.0F, cx - 39.5F, 37.0F)

                Dim displaySecs As Integer
                If _escapePhaseActive Then
                    displaySecs = Math.Max(0, CInt(Math.Ceiling(_escapeTimer)))
                ElseIf _playMode = PlayMode.LevelMode Then
                    displaySecs = Math.Max(0, LevelModeDurationSeconds - CInt(Math.Floor(_elapsedTime)))
                Else
                    displaySecs = CInt(Math.Floor(_elapsedTime))
                End If
                Dim mins As Integer = displaySecs \ 60
                Dim secs As Integer = displaySecs Mod 60
                Dim timerText As String = If(_escapePhaseActive,
                    String.Format(CultureInfo.InvariantCulture, "OUT {0:00}:{1:00}", mins, secs),
                    String.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}", mins, secs))
                g.DrawString(timerText, timerFont, timerBrush, New RectangleF(cx - 34.0F, 21.0F, 98.0F, 32.0F), centerFmt)
            End Using
        End Using

        ' 3. Top-Left: Gold-Bordered Unique Weapon Slot + 2x5 Grid + Gradient SCORE Bar
        DrawLoadoutPanel(g, 12.0F, 22.0F, 1.0F, True)

        ' 4. Top-Right: Overlapping Diamond Portraits (Partner upper-right, Player lower-left) + Diamond Pause + Mute + NP + GUTS + Class
        DrawDiamondPortrait(g, w - 50.0F, 56.0F, 34.0F, AssetManager.PartnerVariant, False, Color.FromArgb(208, 178, 92))
        DrawDiamondPortrait(g, w - 104.0F, 78.0F, 28.0F, AssetManager.PlayerVariant, True, Color.FromArgb(196, 212, 232))
        DrawDiamondPauseButton(g, w - 64.0F, 112.0F, 16.0F)
        DrawMuteButton(g, New RectangleF(w - 148.0F, 96.0F, 34.0F, 34.0F))

        Dim npRatio As Single = Math.Clamp(_player.NpGauge / 100.0F, 0.0F, 1.0F)
        Dim npReady As Boolean = (_player.NpGauge >= 100.0F)
        _hudNpButtonRect = New RectangleF(w - 166.0F, 138.0F, 154.0F, 30.0F)
        Dim npHovered As Boolean = _hudNpButtonRect.Contains(_mousePos)
        Dim npPulse As Single = If(npReady, 0.5F + 0.5F * MathF.Sin(_elapsedTime * 8.0F), 0.0F)

        Using npBg As New SolidBrush(If(npReady, Color.FromArgb(238, 48, 36, 16), Color.FromArgb(220, 16, 22, 36))),
              npFill As New SolidBrush(If(npReady, Color.FromArgb(245, 255, 214, 72), Color.FromArgb(220, 56, 178, 255))),
              npBorder As New Pen(If(npReady, Color.FromArgb(255, 255, CInt(215 + npPulse * 35.0F), CInt(80 + npPulse * 95.0F)), If(npHovered, Color.White, Color.FromArgb(170, 95, 195, 255))), If(npReady, 2.2F, 1.3F)),
              npFont As New Font("Segoe UI", 8.0F, FontStyle.Bold),
              npTextBrush As New SolidBrush(If(npReady, Color.FromArgb(25, 18, 12), Color.White)),
              gutsBg As New SolidBrush(If(_player.GutsAvailable, Color.FromArgb(220, 46, 32, 16), Color.FromArgb(180, 24, 28, 38))),
              gutsBorder As New Pen(If(_player.GutsAvailable, Color.FromArgb(235, 255, 215, 78), Color.FromArgb(110, 120, 140)), 1.3F),
              gutsFont As New Font("Segoe UI", 7.2F, FontStyle.Bold),
              gutsBrush As New SolidBrush(If(_player.GutsAvailable, Color.FromArgb(255, 224, 96), Color.FromArgb(145, 155, 175))),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.FillRectangle(npBg, _hudNpButtonRect)
            If npRatio > 0.0F Then
                g.FillRectangle(npFill, _hudNpButtonRect.X, _hudNpButtonRect.Y, _hudNpButtonRect.Width * npRatio, _hudNpButtonRect.Height)
            End If
            g.DrawRectangle(npBorder, _hudNpButtonRect.X, _hudNpButtonRect.Y, _hudNpButtonRect.Width, _hudNpButtonRect.Height)
            Dim npLabel As String = If(npReady, "★ NP 100% [E] ★", String.Format(CultureInfo.InvariantCulture, "NP {0}%", CInt(Math.Floor(_player.NpGauge))))
            g.DrawString(npLabel, npFont, npTextBrush, _hudNpButtonRect, centerFmt)

            Dim gutsRect As New RectangleF(w - 166.0F, 172.0F, 82.0F, 18.0F)
            g.FillRectangle(gutsBg, gutsRect)
            g.DrawRectangle(gutsBorder, gutsRect.X, gutsRect.Y, gutsRect.Width, gutsRect.Height)
            g.DrawString(If(_player.GutsAvailable, String.Format(CultureInfo.InvariantCulture, "★ GUTS x{0}", _player.GutsRemaining), "GUTS USED"), gutsFont, gutsBrush, gutsRect, centerFmt)

            Dim pairSpec As MasterServantPairSpec = GetCurrentPair()
            Dim clsRect As New RectangleF(w - 80.0F, 172.0F, 68.0F, 18.0F)
            Using clsBg As New SolidBrush(Color.FromArgb(225, 16, 22, 38)),
                  clsBorder As New Pen(pairSpec.AccentColor, 1.3F),
                  clsBrush As New SolidBrush(pairSpec.AccentColor)
                g.FillRectangle(clsBg, clsRect)
                g.DrawRectangle(clsBorder, clsRect.X, clsRect.Y, clsRect.Width, clsRect.Height)
                g.DrawString(pairSpec.ClassName.ToUpperInvariant(), gutsFont, clsBrush, clsRect, centerFmt)
            End Using
        End Using

        ' Boss Warning Banner & Floating Notification Banners
        Dim nextBannerY As Single = If(_playMode = PlayMode.EndlessMode, 82.0F, 62.0F)
        If _playMode = PlayMode.EndlessMode Then
            Using threatBg As New SolidBrush(Color.FromArgb(205, 28, 14, 24)),
                  threatPen As New Pen(Color.FromArgb(225, 255, 118, 92), 1.3F),
                  threatFont As New Font("Segoe UI", 7.8F, FontStyle.Bold),
                  threatBrush As New SolidBrush(Color.FromArgb(255, 212, 138)),
                  centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                Dim tRect As New RectangleF(w * 0.5F - 122.0F, 56.0F, 244.0F, 20.0F)
                g.FillRectangle(threatBg, tRect)
                g.DrawRectangle(threatPen, tRect.X, tRect.Y, tRect.Width, tRect.Height)
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0} LV.{1} • HP {2:0.0}x • MAX {3}",
                    L("THREAT", "ANCAMAN"), GetEndlessThreatLevel(), GetDifficultyHpMultiplier(), GetActiveRegularEnemyCap()),
                    threatFont, threatBrush, tRect, centerFmt)
            End Using
        End If
        If _bossWarningTimer > 0.0F Then
            Dim pulseAlpha As Integer = CInt(Math.Round(150.0F + 105.0F * MathF.Abs(MathF.Sin(_bossWarningTimer * 7.0F))))
            Using warnBg As New SolidBrush(Color.FromArgb(CInt(pulseAlpha * 0.72F), 130, 18, 32)),
                  warnBorder As New Pen(Color.FromArgb(pulseAlpha, 255, 195, 78), 1.8F),
                  warnFont As New Font("Segoe UI", 11.5F, FontStyle.Bold),
                  warnBrush As New SolidBrush(Color.FromArgb(pulseAlpha, 255, 232, 165)),
                  centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                Dim warnRect As New RectangleF(w * 0.5F - 190.0F, nextBannerY, 380.0F, 28.0F)
                g.FillRectangle(warnBg, warnRect)
                g.DrawRectangle(warnBorder, warnRect.X, warnRect.Y, warnRect.Width, warnRect.Height)
                g.DrawString(_bossWarningText, warnFont, warnBrush, warnRect, centerFmt)
            End Using
            nextBannerY += 34.0F
        End If

        If _floatingBanners.Count > 0 Then
            Using bannerFont As New Font("Segoe UI", 10.5F, FontStyle.Bold),
                  centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
                  bannerBg As New SolidBrush(Color.Black),
                  bannerTextBrush As New SolidBrush(Color.White),
                  bannerBorder As New Pen(Color.Gold, 1.8F)
                For i As Integer = _floatingBanners.Count - 1 To 0 Step -1
                    Dim banner As FloatingBannerEntity = _floatingBanners(i)
                    Dim fade As Single = Math.Clamp(banner.Life / Math.Min(1.2F, Math.Max(0.1F, banner.MaxLife)), 0.0F, 1.0F)
                    Dim slideY As Single = (1.0F - fade) * -6.0F
                    Dim bgAlpha As Integer = CInt(Math.Round(195.0F * fade))
                    Dim borderAlpha As Integer = CInt(Math.Round(240.0F * fade))
                    Dim textAlpha As Integer = CInt(Math.Round(255.0F * fade))

                    Dim bRect As New RectangleF(w * 0.5F - 170.0F, nextBannerY + slideY, 340.0F, 28.0F)
                    bannerBg.Color = Color.FromArgb(bgAlpha, banner.BgColor)
                    bannerBorder.Color = Color.FromArgb(borderAlpha, banner.AccentColor)
                    bannerTextBrush.Color = Color.FromArgb(textAlpha, banner.AccentColor)

                    g.FillRectangle(bannerBg, bRect)
                    g.DrawRectangle(bannerBorder, bRect.X, bRect.Y, bRect.Width, bRect.Height)
                    g.DrawString(banner.Text, bannerFont, bannerTextBrush, bRect, centerFmt)

                    nextBannerY += 32.0F
                Next
            End Using
        End If

        If Not String.IsNullOrEmpty(_activeStatusText) Then
            Using stFont As New Font("Segoe UI", 8.6F, FontStyle.Bold),
                  stBg As New SolidBrush(Color.FromArgb(205, 14, 20, 36)),
                  stPen As New Pen(_activeStatusColor, 1.6F),
                  stBrush As New SolidBrush(_activeStatusColor),
                  centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                Dim stRect As New RectangleF(w * 0.5F - 126.0F, nextBannerY, 252.0F, 24.0F)
                g.FillRectangle(stBg, stRect)
                g.DrawRectangle(stPen, stRect.X, stRect.Y, stRect.Width, stRect.Height)
                g.DrawString(_activeStatusText, stFont, stBrush, stRect, centerFmt)
            End Using
        End If

        DrawOffscreenIndicators(g, w, h)
        DrawMinimap(g)
    End Sub

    Private Sub DrawBattleStartBanner(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)
        Dim t As Single = Math.Clamp(1.0F - (_battleStartBannerTimer / 1.7F), 0.0F, 1.0F)
        Dim openFactor As Single = If(t < 0.16F, t / 0.16F, If(t > 0.78F, (1.0F - t) / 0.22F, 1.0F))
        openFactor = Math.Clamp(openFactor, 0.0F, 1.0F)
        Dim alpha As Integer = CInt(Math.Round(228.0F * openFactor))
        Dim ribbonH As Single = 88.0F * openFactor
        Dim ribbonY As Single = h * 0.36F + (88.0F - ribbonH) * 0.5F

        Using bgBrush As New SolidBrush(Color.FromArgb(CInt(alpha * 0.88F), 14, 72, 168)),
              borderPen As New Pen(Color.FromArgb(alpha, 120, 224, 255), 2.4F),
              linePen As New Pen(Color.FromArgb(alpha, 215, 245, 255), 1.5F),
              titleFont As New Font("Segoe UI", 22.0F, FontStyle.Bold),
              subFont As New Font("Segoe UI", 9.5F, FontStyle.Bold),
              whiteBrush As New SolidBrush(Color.FromArgb(alpha, 255, 255, 255)),
              cyanBrush As New SolidBrush(Color.FromArgb(alpha, 170, 238, 255)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.FillRectangle(bgBrush, 0.0F, ribbonY, w, ribbonH)
            g.DrawLine(borderPen, 0.0F, ribbonY, w, ribbonY)
            g.DrawLine(borderPen, 0.0F, ribbonY + ribbonH, w, ribbonY + ribbonH)
            If openFactor > 0.35F Then
                g.DrawString("- BATTLE START -", titleFont, whiteBrush, New RectangleF(0.0F, ribbonY + 6.0F, w, ribbonH * 0.56F), centerFmt)
                g.DrawLine(linePen, w * 0.22F, ribbonY + ribbonH * 0.62F, w * 0.78F, ribbonY + ribbonH * 0.62F)
                Dim st As StageTheme = GameKeys.AllStages(Math.Clamp(_selectedStageIndex, 0, GameKeys.AllStages.Length - 1))
                Dim hzName As String = GameKeys.GetStageHazardName(st.Id, IsIndonesian())
                Dim modeInfo As String = If(_playMode = PlayMode.EndlessMode,
                    String.Format(CultureInfo.InvariantCulture, "{0}  •  {1} ({2})", L("ENDLESS MODE", "MODE TAK TERBATAS"), st.Name, hzName),
                    String.Format(CultureInfo.InvariantCulture, "LEVEL {0}  •  {1} ({2})", _selectedGameLevel, st.Name, hzName))
                g.DrawString(modeInfo, subFont, cyanBrush, New RectangleF(0.0F, ribbonY + ribbonH * 0.64F, w, ribbonH * 0.32F), centerFmt)
            End If
        End Using
    End Sub

    Private Sub DrawNpCutInOverlay(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)
        Dim t As Single = Math.Clamp(1.0F - (_player.NpCutInTimer / Math.Max(0.01F, _player.NpCutInMax)), 0.0F, 1.0F)

        Dim pairCutIn As MasterServantPairSpec = GetCurrentPair()
        Dim accentCol As Color = pairCutIn.AccentColor

        If t < 0.28F Then
            Dim flashRatio As Single = 1.0F - (t / 0.28F)
            Using flashBrush As New SolidBrush(Color.FromArgb(CInt(Math.Round(115.0F * flashRatio)), accentCol))
                g.FillRectangle(flashBrush, ClientRectangle)
            End Using
        End If

        Dim openFactor As Single = If(t < 0.14F, t / 0.14F, If(t > 0.78F, (1.0F - t) / 0.22F, 1.0F))
        openFactor = Math.Clamp(openFactor, 0.0F, 1.0F)
        Dim stripH As Single = Math.Max(4.0F, 120.0F * openFactor)
        Dim stripY As Single = h * 0.28F + (120.0F - stripH) * 0.5F
        Dim stripAlpha As Integer = CInt(Math.Round(235.0F * openFactor))

        Dim stripRect As New RectangleF(0.0F, stripY, w, stripH)
        Using bgBrush As New SolidBrush(Color.FromArgb(CInt(stripAlpha * 0.92F), 12, 18, 36)),
              accentLinePen As New Pen(Color.FromArgb(stripAlpha, accentCol), 3.0F),
              goldLinePen As New Pen(Color.FromArgb(stripAlpha, 255, 224, 92), 1.8F),
              speedPen As New Pen(Color.FromArgb(CInt(stripAlpha * 0.35F), accentCol), 2.0F)
            g.FillRectangle(bgBrush, stripRect)

            Dim clipState As GraphicsState = g.Save()
            g.SetClip(stripRect)
            Dim shiftX As Single = t * 240.0F
            For sx As Single = -200.0F To w + 200.0F Step 64.0F
                g.DrawLine(speedPen, sx + shiftX, stripY + stripH, sx + shiftX + 90.0F, stripY)
            Next

            Dim portraitX As Single = w * 0.20F + (1.0F - openFactor) * -90.0F
            Dim portraitY As Single = stripY + stripH * 0.5F + 6.0F
            If AssetManager.PartnerVariant IsNot Nothing Then
                AssetManager.DrawSpriteVariant(g, AssetManager.PartnerVariant, portraitX + 92.0F, portraitY + 4.0F, 108.0F, False, False, 0.85F * openFactor)
            Else
                DrawFallbackPartnerChibi(g, portraitX + 92.0F, portraitY + 6.0F, False)
            End If
            If AssetManager.PlayerVariant IsNot Nothing Then
                AssetManager.DrawSpriteVariant(g, AssetManager.PlayerVariant, portraitX, portraitY, 146.0F, False, False, openFactor)
            Else
                DrawFallbackPlayerChibi(g, portraitX, portraitY + 8.0F, False, 0.0F)
            End If
            g.Restore(clipState)

            g.DrawLine(accentLinePen, 0.0F, stripY, w, stripY)
            g.DrawLine(accentLinePen, 0.0F, stripY + stripH, w, stripY + stripH)
            g.DrawLine(goldLinePen, 0.0F, stripY + 5.0F, w, stripY + 5.0F)
            g.DrawLine(goldLinePen, 0.0F, stripY + stripH - 5.0F, w, stripY + stripH - 5.0F)

            If openFactor > 0.25F Then
                Using subFont As New Font("Segoe UI", 10.0F, FontStyle.Bold),
                      titleFont As New Font("Segoe UI", 20.0F, FontStyle.Bold),
                      subBrush As New SolidBrush(Color.FromArgb(stripAlpha, 145, 225, 255)),
                      shadowBrush As New SolidBrush(Color.FromArgb(stripAlpha, 10, 12, 22)),
                      titleBrush As New SolidBrush(Color.FromArgb(stripAlpha, 255, 228, 96))
                    Dim textX As Single = w * 0.36F + (1.0F - openFactor) * 80.0F
                    g.DrawString("NOBLE PHANTASM RELEASED", subFont, subBrush, textX, stripY + 22.0F)
                    g.DrawString(_player.NpTitle, titleFont, shadowBrush, textX + 2.0F, stripY + 46.0F)
                    g.DrawString(_player.NpTitle, titleFont, titleBrush, textX, stripY + 44.0F)
                End Using
            End If
        End Using
    End Sub

    Private Sub DrawDiamondPortrait(g As Graphics, cx As Single, cy As Single, radius As Single, spriteVar As SpriteVariant, isPlayer As Boolean, accentColor As Color)
        Dim pts As PointF() = {
            New PointF(cx, cy - radius),
            New PointF(cx + radius, cy),
            New PointF(cx, cy + radius),
            New PointF(cx - radius, cy)
        }

        Using path As New GraphicsPath(),
              bgBrush As New SolidBrush(Color.FromArgb(230, 18, 24, 42)),
              borderPen As New Pen(accentColor, 2.2F)
            path.AddPolygon(pts)
            g.FillPath(bgBrush, path)

            Dim clipState As GraphicsState = g.Save()
            g.SetClip(path)
            If spriteVar IsNot Nothing Then
                AssetManager.DrawSpriteVariant(g, spriteVar, cx, cy + 3.0F, radius * 1.45F, False)
            ElseIf isPlayer Then
                DrawFallbackPlayerChibi(g, cx, cy + 5.0F, False, 0.0F)
            Else
                DrawFallbackPartnerChibi(g, cx, cy + 5.0F, True)
            End If
            g.Restore(clipState)

            g.DrawPolygon(borderPen, pts)
        End Using
    End Sub

    Private Sub DrawDiamondPauseButton(g As Graphics, cx As Single, cy As Single, radius As Single)
        _hudPauseRect = New RectangleF(cx - radius, cy - radius, radius * 2.0F, radius * 2.0F)
        Dim hovered As Boolean = _hudPauseRect.Contains(_mousePos)

        Dim pts As PointF() = {
            New PointF(cx, cy - radius),
            New PointF(cx + radius, cy),
            New PointF(cx, cy + radius),
            New PointF(cx - radius, cy)
        }

        Using bgBrush As New SolidBrush(Color.FromArgb(If(hovered, 245, 215), 24, 32, 52)),
              borderPen As New Pen(If(hovered, Color.White, Color.FromArgb(230, 215, 175, 85)), If(hovered, 2.0F, 1.5F)),
              barBrush As New SolidBrush(Color.White)
            g.FillPolygon(bgBrush, pts)
            g.DrawPolygon(borderPen, pts)
            g.FillRectangle(barBrush, cx - 5.0F, cy - 6.0F, 3.5F, 12.0F)
            g.FillRectangle(barBrush, cx + 1.5F, cy - 6.0F, 3.5F, 12.0F)
        End Using
    End Sub

    Private Sub DrawOffscreenIndicators(g As Graphics, viewW As Single, viewH As Single)
        Dim leftBound As Single = _cameraX
        Dim rightBound As Single = _cameraX + viewW
        Dim topBound As Single = _cameraY
        Dim bottomBound As Single = _cameraY + viewH

        Dim centerX As Single = viewW * 0.5F
        Dim centerY As Single = viewH * 0.5F
        Dim padX As Single = 26.0F
        Dim padTop As Single = 68.0F
        Dim padBottom As Single = 26.0F

        For Each enemy As EnemyEntity In _enemies
            If enemy.Kind <> EnemyKind.Boss Then
                Continue For
            End If
            If enemy.X >= leftBound AndAlso enemy.X <= rightBound AndAlso enemy.Y >= topBound AndAlso enemy.Y <= bottomBound Then
                Continue For
            End If
            DrawEdgeArrow(g, enemy.X - _cameraX, enemy.Y - _cameraY, centerX, centerY, padX, padTop, viewW - padX, viewH - padBottom, Color.FromArgb(245, 58, 72), Color.FromArgb(255, 215, 78), True)
        Next

        For Each orb As ExpOrbEntity In _expOrbs
            If Not orb.IsHeal Then
                Continue For
            End If
            If orb.X >= leftBound AndAlso orb.X <= rightBound AndAlso orb.Y >= topBound AndAlso orb.Y <= bottomBound Then
                Continue For
            End If
            DrawEdgeArrow(g, orb.X - _cameraX, orb.Y - _cameraY, centerX, centerY, padX, padTop, viewW - padX, viewH - padBottom, Color.FromArgb(72, 228, 132), Color.White, False)
        Next

        If _escapePortal.IsActive Then
            If _escapePortal.X < leftBound OrElse _escapePortal.X > rightBound OrElse _escapePortal.Y < topBound OrElse _escapePortal.Y > bottomBound Then
                DrawEdgeArrow(g, _escapePortal.X - _cameraX, _escapePortal.Y - _cameraY, centerX, centerY, padX, padTop, viewW - padX, viewH - padBottom, Color.FromArgb(72, 238, 255), Color.White, True)
            End If
        End If

        For Each item As SpecialPickupEntity In _specialPickups
            If item.X >= leftBound AndAlso item.X <= rightBound AndAlso item.Y >= topBound AndAlso item.Y <= bottomBound Then
                Continue For
            End If
            Dim isChest As Boolean = (item.Kind = PickupKind.BossChest OrElse item.Kind = PickupKind.MiniChest)
            Dim arrowCol As Color = If(isChest, Color.FromArgb(255, 185, 58), Color.FromArgb(72, 205, 255))
            DrawEdgeArrow(g, item.X - _cameraX, item.Y - _cameraY, centerX, centerY, padX, padTop, viewW - padX, viewH - padBottom, arrowCol, Color.White, isChest)
        Next
    End Sub

    Private Sub DrawEdgeArrow(g As Graphics, targetScreenX As Single, targetScreenY As Single, cx As Single, cy As Single, minX As Single, minY As Single, maxX As Single, maxY As Single, fillColor As Color, borderColor As Color, isBoss As Boolean)
        Dim dx As Single = targetScreenX - cx
        Dim dy As Single = targetScreenY - cy
        Dim len As Single = MathF.Sqrt(dx * dx + dy * dy)
        If len <= 1.0F Then
            Return
        End If

        Dim dirX As Single = dx / len
        Dim dirY As Single = dy / len

        Dim tX As Single = If(MathF.Abs(dirX) > 0.0001F,
            If(dirX > 0.0F, (maxX - cx) / dirX, (minX - cx) / dirX),
            Single.MaxValue)
        Dim tY As Single = If(MathF.Abs(dirY) > 0.0001F,
            If(dirY > 0.0F, (maxY - cy) / dirY, (minY - cy) / dirY),
            Single.MaxValue)
        Dim t As Single = Math.Min(tX, tY)

        Dim edgeX As Single = cx + dirX * t
        Dim edgeY As Single = cy + dirY * t
        Dim angle As Single = MathF.Atan2(dirY, dirX)
        Dim size As Single = If(isBoss, 13.0F, 9.5F)

        Dim savedState As GraphicsState = g.Save()
        g.TranslateTransform(edgeX, edgeY)
        g.RotateTransform(angle * (180.0F / MathF.PI))

        Dim triPts As PointF() = {
            New PointF(size, 0.0F),
            New PointF(-size * 0.75F, -size * 0.72F),
            New PointF(-size * 0.45F, 0.0F),
            New PointF(-size * 0.75F, size * 0.72F)
        }
        Using fillBrush As New SolidBrush(fillColor),
              borderPen As New Pen(borderColor, If(isBoss, 2.0F, 1.5F))
            g.FillPolygon(fillBrush, triPts)
            g.DrawPolygon(borderPen, triPts)
        End Using
        g.Restore(savedState)
    End Sub

    Private Sub DrawMinimap(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)
        Dim mapW As Single = 118.0F
        Dim mapH As Single = 118.0F
        Dim mapX As Single = w - mapW - 12.0F
        Dim mapY As Single = h - mapH - 12.0F
        Dim scaleX As Single = mapW / WorldWidth
        Dim scaleY As Single = mapH / WorldHeight
        Dim theme As StageTheme = GetCurrentStage()

        Using bgBrush As New SolidBrush(Color.FromArgb(180, 10, 14, 24)),
              borderPen As New Pen(Color.FromArgb(185, theme.BorderColor), 1.4F),
              viewPen As New Pen(Color.FromArgb(120, 220, 230, 255), 1.0F),
              enemyBrush As New SolidBrush(Color.FromArgb(225, 85, 105)),
              bossBrush As New SolidBrush(Color.FromArgb(255, 215, 78)),
              healBrush As New SolidBrush(Color.FromArgb(90, 238, 145)),
              partnerBrush As New SolidBrush(Color.FromArgb(190, 140, 255)),
              playerBrush As New SolidBrush(Color.FromArgb(95, 220, 255))

            g.FillRectangle(bgBrush, mapX, mapY, mapW, mapH)
            g.DrawRectangle(borderPen, mapX, mapY, mapW, mapH)

            ' Camera viewport rectangle
            Dim vx As Single = mapX + _cameraX * scaleX
            Dim vy As Single = mapY + _cameraY * scaleY
            Dim vw As Single = Math.Min(mapW, CSng(ClientSize.Width) * scaleX)
            Dim vh As Single = Math.Min(mapH, CSng(ClientSize.Height) * scaleY)
            g.DrawRectangle(viewPen, vx, vy, vw, vh)

            For Each orb As ExpOrbEntity In _expOrbs
                If orb.IsHeal Then
                    g.FillEllipse(healBrush, mapX + orb.X * scaleX - 1.5F, mapY + orb.Y * scaleY - 1.5F, 3.0F, 3.0F)
                End If
            Next

            For Each item As SpecialPickupEntity In _specialPickups
                Dim ix As Single = mapX + item.X * scaleX
                Dim iy As Single = mapY + item.Y * scaleY
                If item.Kind = PickupKind.BossChest OrElse item.Kind = PickupKind.MiniChest Then
                    g.FillEllipse(bossBrush, ix - 3.0F, iy - 3.0F, 6.0F, 6.0F)
                Else
                    g.FillEllipse(playerBrush, ix - 2.0F, iy - 2.0F, 4.0F, 4.0F)
                End If
            Next

            For Each obj As DestructibleObjectEntity In _destructibles
                g.FillRectangle(playerBrush, mapX + obj.X * scaleX - 1.5F, mapY + obj.Y * scaleY - 1.5F, 3.0F, 3.0F)
            Next

            If _escapePortal.IsActive Then
                Dim px As Single = mapX + _escapePortal.X * scaleX
                Dim py As Single = mapY + _escapePortal.Y * scaleY
                Using escBrush As New SolidBrush(Color.FromArgb(115, 252, 255))
                    g.FillEllipse(escBrush, px - 4.0F, py - 4.0F, 8.0F, 8.0F)
                End Using
            End If

            For Each enemy As EnemyEntity In _enemies
                Dim ex As Single = mapX + enemy.X * scaleX
                Dim ey As Single = mapY + enemy.Y * scaleY
                If enemy.Kind = EnemyKind.Boss Then
                    g.FillEllipse(bossBrush, ex - 3.5F, ey - 3.5F, 7.0F, 7.0F)
                Else
                    g.FillRectangle(enemyBrush, ex - 1.0F, ey - 1.0F, 2.2F, 2.2F)
                End If
            Next

            g.FillEllipse(partnerBrush, mapX + _partner.X * scaleX - 2.0F, mapY + _partner.Y * scaleY - 2.0F, 4.0F, 4.0F)
            g.FillEllipse(playerBrush, mapX + _player.X * scaleX - 3.0F, mapY + _player.Y * scaleY - 3.0F, 6.0F, 6.0F)
        End Using
    End Sub

    Private Sub DrawItemIcon(g As Graphics, itemKey As String, rect As RectangleF, fallbackCode As String, fallbackFont As Font, centerFmt As StringFormat, Optional isEvolved As Boolean = False)
        Dim iconBmp As Bitmap = AssetManager.GetItemIcon(itemKey)
        If iconBmp IsNot Nothing AndAlso iconBmp.Width > 0 AndAlso iconBmp.Height > 0 Then
            Dim pad As Single = Math.Max(2.0F, rect.Width * 0.08F)
            Dim drawRect As New RectangleF(rect.X + pad, rect.Y + pad, Math.Max(4.0F, rect.Width - pad * 2.0F), Math.Max(4.0F, rect.Height - pad * 2.0F))
            Dim prevInterp As InterpolationMode = g.InterpolationMode
            g.InterpolationMode = InterpolationMode.HighQualityBilinear
            g.DrawImage(iconBmp, drawRect)
            g.InterpolationMode = prevInterp
            If isEvolved Then
                Using starFont As New Font("Segoe UI", Math.Max(6.5F, rect.Width * 0.22F), FontStyle.Bold),
                      starBrush As New SolidBrush(Color.FromArgb(255, 232, 92))
                    g.DrawString("★", starFont, starBrush, rect.Right - Math.Max(10.0F, rect.Width * 0.28F), rect.Y + 1.0F)
                End Using
            End If
        Else
            Using txtBrush As New SolidBrush(Color.White)
                g.DrawString(fallbackCode, fallbackFont, txtBrush, rect, centerFmt)
            End Using
        End If
    End Sub

    Private Sub DrawLoadoutPanel(g As Graphics, startX As Single, startY As Single, scale As Single, showScoreBar As Boolean)
        Dim uniqueSize As Single = 52.0F * scale
        Dim slotSize As Single = 23.0F * scale
        Dim gap As Single = 4.0F * scale

        Dim pairLoadout As MasterServantPairSpec = GetCurrentPair()
        Dim uniqueKey As String = pairLoadout.PrimaryWeaponKey
        Dim uniqueLv As Integer = GetWeaponLevel(uniqueKey)
        Dim uniqueEvo As EvolutionRecipe = GameKeys.FindEvolutionForWeapon(uniqueKey)
        Dim uniqueEvolved As Boolean = (uniqueEvo IsNot Nothing AndAlso _player.Evolutions.Contains(uniqueEvo.EvolutionKey))
        Dim uniqueDisp As String = If(uniqueEvolved, uniqueEvo.EvolutionKey, uniqueKey)
        Dim uniqueCode As String = GameKeys.GetItemShortCode(uniqueDisp)
        Dim uniqueCol As Color = GameKeys.GetItemColor(uniqueDisp)

        Using uniqueBg As New SolidBrush(Color.FromArgb(220, 32, 26, 16)),
              uniqueBorder As New Pen(Color.FromArgb(245, 224, 178, 72), 2.0F * scale),
              uCodeFont As New Font("Segoe UI", 10.5F * scale, FontStyle.Bold),
              uLvFont As New Font("Segoe UI", 7.2F * scale, FontStyle.Bold),
              smallFont As New Font("Segoe UI", 6.5F * scale, FontStyle.Bold),
              whiteBrush As New SolidBrush(Color.White),
              goldBrush As New SolidBrush(Color.FromArgb(255, 224, 96)),
              mutedBrush As New SolidBrush(Color.FromArgb(145, 162, 194)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

            Dim uRect As New RectangleF(startX, startY, uniqueSize, uniqueSize)
            Using fillGlow As New SolidBrush(Color.FromArgb(65, uniqueCol))
                g.FillRectangle(uniqueBg, uRect)
                g.FillRectangle(fillGlow, uRect)
            End Using
            g.DrawRectangle(uniqueBorder, uRect.X, uRect.Y, uRect.Width, uRect.Height)
            DrawItemIcon(g, uniqueDisp, New RectangleF(uRect.X + 2.0F * scale, uRect.Y + 1.0F * scale, uRect.Width - 4.0F * scale, uRect.Height - 13.0F * scale), uniqueCode, uCodeFont, centerFmt, uniqueEvolved)
            Dim uLvStr As String = If(uniqueEvolved, "MAX*", String.Format(CultureInfo.InvariantCulture, "Lv.{0}", Math.Max(1, uniqueLv)))
            g.DrawString(uLvStr, uLvFont, goldBrush, New RectangleF(uRect.X, uRect.Bottom - 15.0F * scale, uRect.Width, 14.0F * scale), centerFmt)

            Dim gridX As Single = uRect.Right + 6.0F * scale
            DrawSlotRow(g, gridX, startY, True, smallFont, mutedBrush, slotSize, gap)
            DrawSlotRow(g, gridX, startY + slotSize + gap, False, smallFont, mutedBrush, slotSize, gap)

            If showScoreBar Then
                Dim scoreY As Single = uRect.Bottom + 5.0F
                Using labelFont As New Font("Segoe UI", 6.8F, FontStyle.Bold),
                      scoreFont As New Font("Segoe UI", 11.0F, FontStyle.Bold),
                      gradBrush As New LinearGradientBrush(New RectangleF(startX, scoreY + 11.0F, 180.0F, 22.0F), Color.FromArgb(195, 12, 16, 28), Color.FromArgb(0, 12, 16, 28), LinearGradientMode.Horizontal)
                    g.DrawString("SCORE", labelFont, whiteBrush, startX, scoreY)
                    g.FillRectangle(gradBrush, startX, scoreY + 11.0F, 180.0F, 22.0F)
                    g.DrawString(_score.ToString("N0", CultureInfo.InvariantCulture), scoreFont, whiteBrush, startX + 2.0F, scoreY + 11.0F)
                End Using
            End If
        End Using
    End Sub

    Private Sub DrawSlotRow(g As Graphics, startX As Single, startY As Single, isWeaponRow As Boolean, smallFont As Font, mutedBrush As Brush, Optional slotSize As Single = 23.0F, Optional gap As Single = 4.0F)
        Dim activeKeys As New List(Of String)()
        If isWeaponRow Then
            activeKeys.AddRange(_player.Weapons.Keys)
        Else
            activeKeys.AddRange(_player.Passives.Keys)
        End If

        Using centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              emptyBrush As New SolidBrush(Color.FromArgb(195, 22, 28, 44)),
              emptyPen As New Pen(Color.FromArgb(165, 92, 108, 142), 1.1F),
              gemBrush As New SolidBrush(Color.FromArgb(120, 125, 142, 178))

            For i As Integer = 0 To 4
                Dim sx As Single = startX + CSng(i) * (slotSize + gap)
                Dim sy As Single = startY
                Dim slotRect As New RectangleF(sx, sy, slotSize, slotSize)

                If i < activeKeys.Count Then
                    Dim itemKey As String = activeKeys(i)
                    Dim lv As Integer = If(isWeaponRow, GetWeaponLevel(itemKey), GetPassiveLevel(itemKey))
                    Dim evoRecipe As EvolutionRecipe = If(isWeaponRow, GameKeys.FindEvolutionForWeapon(itemKey), Nothing)
                    Dim isEvolved As Boolean = (evoRecipe IsNot Nothing AndAlso _player.Evolutions.Contains(evoRecipe.EvolutionKey))

                    Dim displayKey As String = If(isEvolved, evoRecipe.EvolutionKey, itemKey)
                    Dim code As String = GameKeys.GetItemShortCode(displayKey)
                    Dim accent As Color = GameKeys.GetItemColor(displayKey)
                    Dim borderColor As Color = If(isEvolved, Color.FromArgb(255, 215, 78), accent)

                    Using fillBrush As New SolidBrush(Color.FromArgb(215, 24, 30, 48)),
                          tintBrush As New SolidBrush(Color.FromArgb(62, accent)),
                          borderPen As New Pen(borderColor, If(isEvolved, 1.8F, 1.2F)),
                          lvBgBrush As New SolidBrush(Color.FromArgb(195, 10, 14, 24)),
                          lvBrush As New SolidBrush(borderColor)
                        g.FillRectangle(fillBrush, slotRect)
                        g.FillRectangle(tintBrush, slotRect)
                        g.DrawRectangle(borderPen, slotRect.X, slotRect.Y, slotRect.Width, slotRect.Height)
                        DrawItemIcon(g, displayKey, slotRect, code, smallFont, centerFmt, isEvolved)
                        Dim lvText As String = If(isEvolved, "MAX", String.Format(CultureInfo.InvariantCulture, "L{0}", lv))
                        Dim badgeRect As New RectangleF(sx + 1.0F, sy + slotSize - 9.5F, slotSize - 2.0F, 8.5F)
                        g.FillRectangle(lvBgBrush, badgeRect)
                        g.DrawString(lvText, smallFont, lvBrush, badgeRect, centerFmt)
                    End Using
                Else
                    g.FillRectangle(emptyBrush, slotRect)
                    g.DrawRectangle(emptyPen, slotRect.X, slotRect.Y, slotRect.Width, slotRect.Height)
                    Dim cx As Single = sx + slotSize * 0.5F
                    Dim cy As Single = sy + slotSize * 0.5F
                    Dim r As Single = slotSize * 0.16F
                    Dim dPts As PointF() = {New PointF(cx, cy - r), New PointF(cx + r, cy), New PointF(cx, cy + r), New PointF(cx - r, cy)}
                    g.FillPolygon(gemBrush, dPts)
                End If
            Next
        End Using
    End Sub

    Private Sub DrawLevelUpOverlay(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        Dim panelW As Single = 524.0F
        Dim panelH As Single = 472.0F
        Dim panelX As Single = (w - panelW) * 0.5F
        Dim panelY As Single = Math.Max(88.0F, (h - panelH) * 0.5F + 32.0F)
        Dim panelRect As New RectangleF(panelX, panelY, panelW, panelH)

        Using dimBrush As New SolidBrush(Color.FromArgb(168, 6, 10, 18)),
              panelGrad As New LinearGradientBrush(panelRect, Color.FromArgb(242, 34, 86, 152), Color.FromArgb(245, 18, 44, 88), LinearGradientMode.Vertical),
              panelBorderPen As New Pen(Color.FromArgb(245, 232, 196, 74), 2.5F),
              facetPen As New Pen(Color.FromArgb(42, 175, 228, 255), 1.4F),
              titleFont As New Font("Segoe UI", 20.0F, FontStyle.Bold),
              subFont As New Font("Segoe UI", 9.0F, FontStyle.Bold),
              pillFont As New Font("Segoe UI", 9.0F, FontStyle.Bold),
              tabFont As New Font("Segoe UI", 7.2F, FontStyle.Bold),
              cardTitleFont As New Font("Segoe UI", 11.0F, FontStyle.Bold),
              cardDescFont As New Font("Segoe UI", 8.6F, FontStyle.Regular),
              keyHintFont As New Font("Segoe UI", 7.4F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 220, 88)),
              orangeBrush As New SolidBrush(Color.FromArgb(228, 108, 22)),
              darkTextBrush As New SolidBrush(Color.FromArgb(24, 30, 44)),
              whiteBrush As New SolidBrush(Color.White),
              cyanBrush As New SolidBrush(Color.FromArgb(175, 234, 255)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              descFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Near}

            g.FillRectangle(dimBrush, ClientRectangle)

            ' Enlarged Loadout Preview above modal (like official Fate/Final Journey)
            Dim previewW As Single = 264.0F
            DrawLoadoutPanel(g, (w - previewW) * 0.5F, Math.Max(14.0F, panelY - 82.0F), 1.25F, False)

            g.FillRectangle(panelGrad, panelRect)
            Dim clipPanel As GraphicsState = g.Save()
            g.SetClip(panelRect)
            g.DrawLine(facetPen, panelX - 20.0F, panelY + 90.0F, panelX + panelW + 20.0F, panelY + 230.0F)
            g.DrawLine(facetPen, panelX - 20.0F, panelY + 340.0F, panelX + panelW + 20.0F, panelY + 170.0F)
            g.Restore(clipPanel)
            g.DrawRectangle(panelBorderPen, panelRect.X, panelRect.Y, panelRect.Width, panelRect.Height)

            g.DrawString(_upgradeOverlayTitle, titleFont, whiteBrush, New RectangleF(panelX, panelY + 12.0F, panelW, 34.0F), centerFmt)

            ' Shuffle [S] & Skip [X] glossy silver-white pill buttons
            _shuffleButtonRect = New RectangleF(panelX + 54.0F, panelY + 52.0F, 186.0F, 30.0F)
            _skipButtonRect = New RectangleF(panelRect.Right - 240.0F, panelY + 52.0F, 186.0F, 30.0F)
            DrawBeveledSilverButton(g, _shuffleButtonRect, String.Format(CultureInfo.InvariantCulture, "SHUFFLE [S] ({0})", _shuffleRemaining), _shuffleRemaining > 0, pillFont, centerFmt)
            DrawBeveledSilverButton(g, _skipButtonRect, String.Format(CultureInfo.InvariantCulture, "SKIP [X] ({0})", _skipRemaining), _skipRemaining > 0, pillFont, centerFmt)

            g.DrawString(_upgradeOverlaySubtitle, subFont, cyanBrush, New RectangleF(panelX, panelY + 92.0F, panelW, 20.0F), centerFmt)

            Dim count As Integer = _upgradeOptions.Count
            If count = 0 Then
                Return
            End If

            Dim cardW As Single = panelW - 44.0F
            Dim cardH As Single = 98.0F
            Dim cardGap As Single = 16.0F
            Dim startCardY As Single = panelY + 124.0F

            For i As Integer = 0 To count - 1
                Dim opt As UpgradeOption = _upgradeOptions(i)
                Dim cardX As Single = panelX + 22.0F
                Dim cardY As Single = startCardY + CSng(i) * (cardH + cardGap)
                Dim rect As New RectangleF(cardX, cardY, cardW, cardH)
                opt.CardRect = rect

                Dim isHovered As Boolean = rect.Contains(_mousePos)
                Dim isEvo As Boolean = (opt.Kind = UpgradeKind.Evolution)
                Dim cardBgCol As Color = If(isEvo,
                    If(isHovered, Color.FromArgb(255, 250, 224), Color.FromArgb(248, 236, 186)),
                    If(opt.Kind = UpgradeKind.Passive,
                        If(isHovered, Color.FromArgb(236, 248, 255), Color.FromArgb(218, 236, 252)),
                        If(isHovered, Color.FromArgb(252, 252, 255), Color.FromArgb(234, 240, 248))))
                Dim tabCol As Color = If(isEvo, Color.FromArgb(182, 124, 18), If(opt.Kind = UpgradeKind.Passive, Color.FromArgb(24, 118, 128), Color.FromArgb(32, 74, 148)))
                Dim tabText As String = If(isEvo, "EVOLUTION", If(opt.Kind = UpgradeKind.Passive, "PASSIVE ITEM", If(opt.Kind = UpgradeKind.Consumable, "BONUS", "WEAPON")))
                Dim borderCol As Color = If(isHovered, Color.FromArgb(255, 238, 115), Color.FromArgb(215, 178, 68))

                Using cardBrush As New SolidBrush(cardBgCol),
                      cardBorder As New Pen(borderCol, If(isHovered, 2.8F, 1.8F)),
                      tabBrush As New SolidBrush(tabCol),
                      iconBg As New SolidBrush(Color.FromArgb(230, 22, 30, 48)),
                      iconBorder As New Pen(opt.AccentColor, 2.0F),
                      synBg As New SolidBrush(Color.FromArgb(235, 18, 28, 48))

                    g.FillRectangle(cardBrush, rect)
                    g.DrawRectangle(cardBorder, rect.X, rect.Y, rect.Width, rect.Height)

                    ' Overlapping top-left category tab
                    Dim tabRect As New RectangleF(rect.X + 8.0F, rect.Y - 10.0F, 92.0F, 17.0F)
                    g.FillRectangle(tabBrush, tabRect)
                    g.DrawRectangle(cardBorder, tabRect.X, tabRect.Y, tabRect.Width, tabRect.Height)
                    g.DrawString(tabText, tabFont, whiteBrush, tabRect, centerFmt)

                    ' Left Icon Box
                    Dim iconRect As New RectangleF(rect.X + 12.0F, rect.Y + 18.0F, 62.0F, 62.0F)
                    Using tint As New SolidBrush(Color.FromArgb(55, opt.AccentColor))
                        g.FillRectangle(iconBg, iconRect)
                        g.FillRectangle(tint, iconRect)
                    End Using
                    g.DrawRectangle(iconBorder, iconRect.X, iconRect.Y, iconRect.Width, iconRect.Height)
                    DrawItemIcon(g, opt.TargetKey, iconRect, GameKeys.GetItemShortCode(opt.TargetKey), cardTitleFont, centerFmt, isEvo)

                    ' Center Title + Lv + Description
                    Dim synBoxW As Single = If(String.IsNullOrEmpty(opt.SynergyHint), 0.0F, 112.0F)
                    Dim textX As Single = iconRect.Right + 12.0F
                    Dim textW As Single = rect.Width - (textX - rect.X) - synBoxW - 18.0F
                    Dim lvSuffix As String = If(isEvo, "  ★MAX", If(opt.Kind = UpgradeKind.Consumable, "", String.Format(CultureInfo.InvariantCulture, "  Lv.{0}", opt.NextLevel)))
                    g.DrawString(opt.Title & lvSuffix, cardTitleFont, If(isEvo, tabBrush, orangeBrush), textX, rect.Y + 10.0F)
                    Using linePen As New Pen(Color.FromArgb(140, 150, 170), 1.0F)
                        g.DrawLine(linePen, textX, rect.Y + 32.0F, textX + textW, rect.Y + 32.0F)
                    End Using
                    g.DrawString(opt.Description, cardDescFont, darkTextBrush, New RectangleF(textX, rect.Y + 36.0F, textW, 44.0F), descFmt)
                    g.DrawString(String.Format(CultureInfo.InvariantCulture, "[PRESS {0}]", i + 1), keyHintFont, If(isHovered, orangeBrush, tabBrush), textX, rect.Bottom - 16.0F)

                    ' Right-side Synthesis / Partner Box
                    If synBoxW > 0.0F Then
                        Dim synRect As New RectangleF(rect.Right - synBoxW - 10.0F, rect.Y + 14.0F, synBoxW, rect.Height - 24.0F)
                        g.FillRectangle(synBg, synRect)
                        g.DrawRectangle(cardBorder, synRect.X, synRect.Y, synRect.Width, synRect.Height)
                        Dim synHeadCol As Color = If(opt.HasSynergyPartner, Color.FromArgb(115, 240, 165), Color.FromArgb(255, 212, 95))
                        Using synBrush As New SolidBrush(synHeadCol)
                            g.DrawString(If(isEvo, "NOBLE PHANTASM", "SYNTHESIS"), tabFont, synBrush, New RectangleF(synRect.X, synRect.Y + 3.0F, synRect.Width, 14.0F), centerFmt)
                            g.DrawString(opt.SynergyHint, tabFont, whiteBrush, New RectangleF(synRect.X + 4.0F, synRect.Y + 18.0F, synRect.Width - 8.0F, synRect.Height - 22.0F), centerFmt)
                        End Using
                    End If
                End Using
            Next
        End Using
    End Sub

    Private Sub DrawBeveledSilverButton(g As Graphics, rect As RectangleF, text As String, enabled As Boolean, font As Font, centerFmt As StringFormat)
        Dim hovered As Boolean = enabled AndAlso rect.Contains(_mousePos)
        Dim topCol As Color = If(Not enabled, Color.FromArgb(120, 128, 142), If(hovered, Color.FromArgb(252, 254, 255), Color.FromArgb(228, 236, 248)))
        Dim botCol As Color = If(Not enabled, Color.FromArgb(88, 94, 108), If(hovered, Color.FromArgb(215, 228, 245), Color.FromArgb(182, 198, 222)))
        Using fillGrad As New LinearGradientBrush(rect, topCol, botCol, LinearGradientMode.Vertical),
              borderPen As New Pen(If(hovered, Color.FromArgb(255, 224, 96), Color.FromArgb(60, 82, 122)), 1.6F),
              txtBrush As New SolidBrush(If(enabled, Color.FromArgb(24, 34, 58), Color.FromArgb(200, 206, 218)))
            g.FillRectangle(fillGrad, rect)
            g.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width, rect.Height)
            g.DrawString(text, font, txtBrush, rect, centerFmt)
        End Using
    End Sub

    Private Sub DrawChestRewardOverlay(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        Dim panelW As Single = 508.0F
        Dim panelH As Single = 446.0F
        Dim panelX As Single = (w - panelW) * 0.5F
        Dim panelY As Single = (h - panelH) * 0.5F
        Dim panelRect As New RectangleF(panelX, panelY, panelW, panelH)

        Using dimBrush As New SolidBrush(Color.FromArgb(172, 6, 10, 18)),
              panelGrad As New LinearGradientBrush(panelRect, Color.FromArgb(245, 32, 86, 152), Color.FromArgb(248, 16, 40, 82), LinearGradientMode.Vertical),
              panelBorder As New Pen(Color.FromArgb(248, 236, 198, 76), 2.6F),
              rayPen As New Pen(Color.FromArgb(65, 125, 238, 255), 3.0F),
              titleFont As New Font("Segoe UI", 21.0F, FontStyle.Bold),
              itemTitleFont As New Font("Segoe UI", 12.0F, FontStyle.Bold),
              detailFont As New Font("Segoe UI", 9.5F, FontStyle.Regular),
              codeFont As New Font("Segoe UI", 12.0F, FontStyle.Bold),
              catFont As New Font("Segoe UI", 8.0F, FontStyle.Bold),
              btnFont As New Font("Segoe UI", 10.5F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 222, 84)),
              orangeBrush As New SolidBrush(Color.FromArgb(255, 165, 62)),
              catTextBrush As New SolidBrush(Color.FromArgb(16, 20, 32)),
              whiteBrush As New SolidBrush(Color.White),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              descFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Near}

            g.FillRectangle(dimBrush, ClientRectangle)

            g.FillRectangle(panelGrad, panelRect)

            Dim burstCx As Single = w * 0.5F
            Dim burstCy As Single = panelY + 150.0F
            Dim clipState As GraphicsState = g.Save()
            g.SetClip(panelRect)
            For rIdx As Integer = 0 To 11
                Dim ang As Single = CSng(rIdx) * (MathF.PI / 6.0F) + CSng(_stopwatch.Elapsed.TotalSeconds) * 0.35F
                g.DrawLine(rayPen, burstCx, burstCy, burstCx + MathF.Cos(ang) * 240.0F, burstCy + MathF.Sin(ang) * 240.0F)
            Next
            g.Restore(clipState)
            g.DrawRectangle(panelBorder, panelRect.X, panelRect.Y, panelRect.Width, panelRect.Height)

            g.DrawString("CHEST REWARDS!", titleFont, goldBrush, New RectangleF(panelX, panelY + 14.0F, panelW, 38.0F), centerFmt)

            ' Floating Reward Icons (single row for <=3, 2+3 grid for 4-5 like Fate/Final Journey mega-chest)
            Dim cnt As Integer = _chestRewards.Count
            If cnt > 0 Then
                Dim iconSz As Single = 62.0F
                Dim topRowCount As Integer = If(cnt > 3, 2, cnt)
                Dim botRowCount As Integer = Math.Max(0, cnt - topRowCount)
                Dim iconGap As Single = 26.0F

                For idx As Integer = 0 To cnt - 1
                    Dim item As ChestRewardItem = _chestRewards(idx)
                    Dim inTop As Boolean = (idx < topRowCount)
                    Dim rowCount As Integer = If(inTop, topRowCount, botRowCount)
                    Dim colIdx As Integer = If(inTop, idx, idx - topRowCount)
                    Dim rowW As Single = CSng(rowCount) * iconSz + CSng(rowCount - 1) * iconGap
                    Dim ix As Single = (w - rowW) * 0.5F + CSng(colIdx) * (iconSz + iconGap)
                    Dim iy As Single = If(botRowCount > 0,
                        If(inTop, panelY + 68.0F, panelY + 146.0F),
                        panelY + 104.0F)
                    Dim iRect As New RectangleF(ix, iy, iconSz, iconSz)
                    item.IconRect = iRect

                    Dim isSel As Boolean = (_selectedChestRewardIndex = idx)
                    Using haloBrush As New SolidBrush(Color.FromArgb(If(isSel, 115, 65), item.AccentColor)),
                          slotBg As New SolidBrush(Color.FromArgb(232, 18, 26, 44)),
                          slotPen As New Pen(If(isSel, Color.FromArgb(255, 232, 92), item.AccentColor), If(isSel, 2.8F, 1.8F))
                        g.FillEllipse(haloBrush, ix - 8.0F, iy - 8.0F, iconSz + 16.0F, iconSz + 16.0F)
                        g.FillRectangle(slotBg, iRect)
                        g.DrawRectangle(slotPen, iRect.X, iRect.Y, iRect.Width, iRect.Height)
                        Dim keyForIcon As String = If(String.IsNullOrEmpty(item.ItemKey), item.Title, item.ItemKey)
                        DrawItemIcon(g, keyForIcon, iRect, item.ShortCode, codeFont, centerFmt, item.IsEvolution)
                    End Using
                Next

                Dim selIdx As Integer = Math.Clamp(_selectedChestRewardIndex, 0, cnt - 1)
                Dim sel As ChestRewardItem = _chestRewards(selIdx)
                Dim detailRect As New RectangleF(panelX + 24.0F, panelY + 230.0F, panelW - 48.0F, 142.0F)
                Using dBg As New SolidBrush(Color.FromArgb(230, 12, 20, 38)),
                      dBorder As New Pen(Color.FromArgb(230, 215, 178, 72), 1.8F),
                      catBg As New SolidBrush(sel.AccentColor)
                    g.FillRectangle(dBg, detailRect)
                    g.DrawRectangle(dBorder, detailRect.X, detailRect.Y, detailRect.Width, detailRect.Height)

                    Dim badgeRect As New RectangleF(detailRect.X + 14.0F, detailRect.Y + 12.0F, 88.0F, 20.0F)
                    g.FillRectangle(catBg, badgeRect)
                    g.DrawString(sel.Category, catFont, catTextBrush, badgeRect, centerFmt)

                    g.DrawString(sel.Title, itemTitleFont, If(sel.IsEvolution, goldBrush, orangeBrush), detailRect.X + 112.0F, detailRect.Y + 11.0F)
                    g.DrawString(sel.DetailText, detailFont, whiteBrush, New RectangleF(detailRect.X + 14.0F, detailRect.Y + 46.0F, detailRect.Width - 28.0F, 84.0F), descFmt)
                End Using
            End If

            _chestCloseButtonRect = New RectangleF(w * 0.5F - 95.0F, panelRect.Bottom - 54.0F, 190.0F, 36.0F)
            DrawBeveledSilverButton(g, _chestCloseButtonRect, "CLOSE  [ENTER]", True, btnFont, centerFmt)

            If _chestFlashTimer > 0.0F Then
                Dim fAlpha As Integer = CInt(Math.Round(235.0F * Math.Clamp(_chestFlashTimer / 0.35F, 0.0F, 1.0F)))
                Using whiteFlash As New SolidBrush(Color.FromArgb(fAlpha, 255, 255, 255))
                    g.FillRectangle(whiteFlash, ClientRectangle)
                End Using
            End If
        End Using
    End Sub

    Private Sub EnsureTitleBgCache()
        Dim sz As Size = ClientSize
        If sz.Width <= 1 OrElse sz.Height <= 1 Then
            Return
        End If
        If _titleBgCache IsNot Nothing AndAlso _cachedMenuSize = sz Then
            Return
        End If
        If _cachedMenuSize <> sz Then
            DisposeMenuBgCaches()
            _cachedMenuSize = sz
        End If

        _titleBgCache = New Bitmap(sz.Width, sz.Height, PixelFormat.Format32bppPArgb)
        Using bg As Graphics = Graphics.FromImage(_titleBgCache)
            bg.CompositingQuality = CompositingQuality.HighQuality
            bg.InterpolationMode = InterpolationMode.HighQualityBicubic
            bg.SmoothingMode = SmoothingMode.AntiAlias
            Dim w As Single = CSng(sz.Width)
            Dim h As Single = CSng(sz.Height)
            Dim fullRect As New RectangleF(0.0F, 0.0F, w, h)

            If AssetManager.TitleBgImage IsNot Nothing Then
                DrawBitmapCoverCrop(bg, AssetManager.TitleBgImage, fullRect)
            ElseIf AssetManager.TerminalBgImage IsNot Nothing Then
                DrawBitmapCoverCrop(bg, AssetManager.TerminalBgImage, fullRect)
            Else
                Using skyGrad As New LinearGradientBrush(fullRect, Color.FromArgb(26, 118, 224), Color.FromArgb(236, 248, 255), LinearGradientMode.Vertical)
                    bg.FillRectangle(skyGrad, fullRect)
                End Using
            End If

            ' Soft bottom vignette so Riyo parade and "Touch to Start" read crisply
            Dim botRect As New RectangleF(0.0F, h * 0.60F, w, h * 0.40F)
            Using botGrad As New LinearGradientBrush(botRect, Color.FromArgb(0, 12, 32, 72), Color.FromArgb(165, 10, 24, 58), LinearGradientMode.Vertical)
                bg.FillRectangle(botGrad, botRect)
            End Using
        End Using
    End Sub

    Private Sub DrawTitleScreen(g As Graphics)
        EnsureTitleBgCache()
        If _titleBgCache IsNot Nothing Then
            g.DrawImageUnscaled(_titleBgCache, 0, 0)
        End If

        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)
        Dim activePair As MasterServantPairSpec = GetCurrentPair()

        ' Drifting pastel sparkles & petals across the April Fools sky
        Using spPink As New SolidBrush(Color.FromArgb(150, 255, 188, 220)),
              spBlue As New SolidBrush(Color.FromArgb(150, 168, 232, 255)),
              spGold As New SolidBrush(Color.FromArgb(170, 255, 232, 138))
            For i As Integer = 0 To 23
                Dim sx As Single = ((CSng(i) * 167.0F + _menuAnimTime * (16.0F + CSng(i Mod 3) * 6.0F)) Mod (w + 60.0F)) - 30.0F
                Dim sy As Single = ((CSng(i) * 89.0F + _menuAnimTime * 11.0F + MathF.Sin(_menuAnimTime * 1.8F + CSng(i)) * 18.0F) Mod (h + 40.0F)) - 20.0F
                Dim sz As Single = 4.0F + CSng(i Mod 3) * 2.5F
                Dim br As SolidBrush = If(i Mod 3 = 0, spPink, If(i Mod 3 = 1, spBlue, spGold))
                g.FillEllipse(br, sx, sy, sz, sz)
            Next
        End Using

        ' Back row Riyo April Fools parade (Crypters + Servants)
        Dim paradeSpecs As (Candidates As String(), XRatio As Single, YRatio As Single, Size As Single, Phase As Single)() = {
            ({"Kadoc"}, 0.13F, 0.78F, 120.0F, 0.4F),
            ({"Anastasia"}, 0.22F, 0.77F, 114.0F, 1.3F),
            ({"Sigurd"}, 0.31F, 0.75F, 112.0F, 2.2F),
            ({"Caenis"}, 0.69F, 0.75F, 112.0F, 0.9F),
            ({"Wodime"}, 0.78F, 0.77F, 120.0F, 1.8F),
            ({"BaobhanSith"}, 0.87F, 0.78F, 114.0F, 2.7F)
        }
        Dim prevInterp As InterpolationMode = g.InterpolationMode
        g.InterpolationMode = InterpolationMode.HighQualityBicubic
        Using shadowBr As New SolidBrush(Color.FromArgb(85, 8, 18, 42))
            For idxP As Integer = 0 To paradeSpecs.Length - 1
                Dim item = paradeSpecs(idxP)
                Dim bmp As Bitmap = AssetManager.GetPlayableMiniPreview(item.Candidates, 160)
                If bmp IsNot Nothing Then
                    Dim parX As Single = w * item.XRatio
                    Dim parY As Single = h * item.YRatio
                    Dim bob As Single = MathF.Sin(_menuAnimTime * 3.1F + item.Phase) * 4.5F
                    g.FillEllipse(shadowBr, parX - item.Size * 0.28F, parY - 8.0F, item.Size * 0.56F, 14.0F)
                    AssetManager.DrawSpriteCentered(g, bmp, parX, parY - item.Size * 0.46F + bob, item.Size, idxP >= 3, False, 0.94F)
                End If
            Next

            ' Center showcase: Active Master + Servant pair
            Dim centerFloorY As Single = h * 0.83F
            Dim pX As Single = w * 0.5F - 66.0F
            Dim sX As Single = w * 0.5F + 66.0F
            g.FillEllipse(shadowBr, pX - 52.0F, centerFloorY - 10.0F, 104.0F, 18.0F)
            g.FillEllipse(shadowBr, sX - 48.0F, centerFloorY - 10.0F, 96.0F, 18.0F)

            Dim menuPartnerVar As SpriteVariant = If(AssetManager.PartnerMenuVariant, AssetManager.PartnerVariant)
            Dim menuPlayerVar As SpriteVariant = If(AssetManager.PlayerMenuVariant, AssetManager.PlayerVariant)
            DrawSmoothIdleChibi(g, menuPartnerVar, sX, centerFloorY - 4.0F, 152.0F, True, _menuAnimTime * 2.8F + 1.2F, False)
            DrawSmoothIdleChibi(g, menuPlayerVar, pX, centerFloorY, 166.0F, False, _menuAnimTime * 2.8F, True)
        End Using

        ' Upper-Center Official Fate/Final Journey Title Logo
        Dim logoFloatY As Single = MathF.Sin(_menuAnimTime * 1.9F) * 5.0F
        If AssetManager.TitleLogoImage IsNot Nothing AndAlso AssetManager.TitleLogoImage.Width > 0 Then
            Dim logoW As Single = Math.Clamp(w * 0.48F, 360.0F, 560.0F)
            Dim logoH As Single = logoW * (CSng(AssetManager.TitleLogoImage.Height) / CSng(AssetManager.TitleLogoImage.Width))
            Dim logoX As Single = (w - logoW) * 0.5F
            Dim logoY As Single = Math.Max(42.0F, h * 0.085F) + logoFloatY
            Using haloBrush As New SolidBrush(Color.FromArgb(72, 255, 245, 210))
                g.FillEllipse(haloBrush, logoX - 24.0F, logoY - 14.0F, logoW + 48.0F, logoH + 28.0F)
            End Using
            g.DrawImage(AssetManager.TitleLogoImage, logoX, logoY, logoW, logoH)
        Else
            Using logoFont As New Font("Georgia", 36.0F, FontStyle.Bold),
                  goldBr As New SolidBrush(Color.FromArgb(255, 224, 88)),
                  shadBr As New SolidBrush(Color.FromArgb(180, 12, 18, 42)),
                  cFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                g.DrawString("Fate / Final Journey", logoFont, shadBr, New RectangleF(2.0F, h * 0.14F + 2.0F + logoFloatY, w, 72.0F), cFmt)
                g.DrawString("Fate / Final Journey", logoFont, goldBr, New RectangleF(0.0F, h * 0.14F + logoFloatY, w, 72.0F), cFmt)
            End Using
        End If
        g.InterpolationMode = prevInterp

        Using tagFont As New Font("Segoe UI", 8.6F, FontStyle.Bold),
              promptFont As New Font("Georgia", If(ClientSize.Width < 760, 11.5F, 13.5F), FontStyle.Bold),
              subFont As New Font("Segoe UI", 8.4F, FontStyle.Bold),
              btnFont As New Font("Segoe UI", 8.8F, FontStyle.Bold),
              whiteBr As New SolidBrush(Color.White),
              goldBr As New SolidBrush(Color.FromArgb(255, 226, 98)),
              cyanBr As New SolidBrush(Color.FromArgb(148, 234, 255)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              promptFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center, .FormatFlags = StringFormatFlags.NoWrap}

            ' Top-Left FGO April Fools Edition Badge
            Dim edRect As New RectangleF(18.0F, 14.0F, 248.0F, 30.0F)
            Using edBg As New SolidBrush(Color.FromArgb(205, 16, 40, 88)),
                  edPen As New Pen(Color.FromArgb(225, 245, 212, 92), 1.6F)
                g.FillRectangle(edBg, edRect)
                g.DrawRectangle(edPen, edRect.X, edRect.Y, edRect.Width, edRect.Height)
                g.DrawString("FGO APRIL FOOLS  •  VER 2.0", tagFont, goldBr, edRect, centerFmt)
            End Using

            ' Top-Right Language & Mute Buttons
            DrawLanguageButton(g, New RectangleF(w - 104.0F, 12.0F, 44.0F, 36.0F))
            DrawMuteButton(g, New RectangleF(w - 52.0F, 12.0F, 38.0F, 36.0F))

            ' Pulsing "TOUCH SCREEN / PRESS ENTER TO START" Banner
            Dim pulse As Single = 0.55F + 0.45F * MathF.Abs(MathF.Sin(_menuAnimTime * 3.0F))
            Dim pAlpha As Integer = CInt(Math.Round(255.0F * pulse))
            Dim promptTxt As String = L("—  TOUCH SCREEN / PRESS ENTER TO START  —", "—  KLIK LAYAR / TEKAN ENTER UNTUK MULAI  —")
            Dim textSz As SizeF = g.MeasureString(promptTxt, promptFont)
            Dim barW As Single = Math.Min(w - 36.0F, Math.Max(580.0F, textSz.Width + 132.0F))
            Dim barH As Single = Math.Max(46.0F, textSz.Height + 16.0F)
            Dim barY As Single = Math.Min(h - 90.0F, h * 0.852F)
            Dim barRect As New RectangleF(w * 0.5F - barW * 0.5F, barY, barW, barH)
            Using ribGrad As New LinearGradientBrush(barRect, Color.FromArgb(0, 12, 34, 82), Color.FromArgb(215, 14, 42, 98), LinearGradientMode.Horizontal),
                  rimPen As New Pen(Color.FromArgb(CInt(185 * pulse), 255, 228, 112), 1.8F),
                  pulseBr As New SolidBrush(Color.FromArgb(pAlpha, 255, 255, 255)),
                  shadBr As New SolidBrush(Color.FromArgb(CInt(190 * pulse), 6, 12, 32))
                Dim cb As New ColorBlend(3)
                cb.Colors = {Color.FromArgb(0, 10, 28, 72), Color.FromArgb(220, 14, 42, 96), Color.FromArgb(0, 10, 28, 72)}
                cb.Positions = {0.0F, 0.5F, 1.0F}
                ribGrad.InterpolationColors = cb
                g.FillRectangle(ribGrad, barRect)
                g.DrawLine(rimPen, barRect.X + 48.0F, barRect.Y, barRect.Right - 48.0F, barRect.Y)
                g.DrawLine(rimPen, barRect.X + 48.0F, barRect.Bottom, barRect.Right - 48.0F, barRect.Bottom)

                g.DrawString(promptTxt, promptFont, shadBr, New RectangleF(barRect.X + 2.0F, barRect.Y + 2.0F, barRect.Width, barRect.Height), promptFmt)
                g.DrawString(promptTxt, promptFont, pulseBr, barRect, promptFmt)
            End Using

            ' Active Pair tag & Bottom Credits / Exit button
            Dim activeTxt As String = String.Format(CultureInfo.InvariantCulture, "{0}: {1} + {2}  [{3}]",
                L("ACTIVE DUO", "PASANGAN AKTIF"),
                GameKeys.GetPairMasterDisplayName(activePair, _highScore.MasterGender),
                activePair.ServantName,
                activePair.FactionTag)
            g.DrawString(activeTxt, subFont, cyanBr, New RectangleF(0.0F, h - 38.0F, w, 20.0F), centerFmt)

            _titleExitRect = New RectangleF(w - 118.0F, h - 42.0F, 100.0F, 30.0F)
            DrawInteractiveButton(g, _titleExitRect, L("EXIT [ESC]", "KELUAR [ESC]"), Color.FromArgb(92, 42, 58), btnFont, centerFmt)
        End Using

        ' White-Cyan Flash Transition into Terminal
        If _titleTransitionActive Then
            Dim frac As Single = Math.Clamp(1.0F - (_titleTransitionTimer / 0.34F), 0.0F, 1.0F)
            Dim flAlpha As Integer = CInt(Math.Round(230.0F * frac))
            Using flBrush As New SolidBrush(Color.FromArgb(flAlpha, 232, 248, 255))
                g.FillRectangle(flBrush, ClientRectangle)
            End Using
        End If
    End Sub

    Private Sub EnsureTerminalBgCache()
        Dim sz As Size = ClientSize
        If sz.Width <= 1 OrElse sz.Height <= 1 Then
            Return
        End If
        If _terminalBgCache IsNot Nothing AndAlso _cachedMenuSize = sz Then
            Return
        End If
        If _cachedMenuSize <> sz Then
            DisposeMenuBgCaches()
            _cachedMenuSize = sz
        End If

        _terminalBgCache = New Bitmap(sz.Width, sz.Height, PixelFormat.Format32bppPArgb)
        Using bg As Graphics = Graphics.FromImage(_terminalBgCache)
            bg.CompositingQuality = CompositingQuality.HighQuality
            bg.InterpolationMode = InterpolationMode.HighQualityBicubic
            bg.SmoothingMode = SmoothingMode.AntiAlias
            Dim w As Single = CSng(sz.Width)
            Dim h As Single = CSng(sz.Height)
            Dim fullRect As New RectangleF(0.0F, 0.0F, w, h)

            If AssetManager.TerminalBgImage IsNot Nothing Then
                DrawBitmapCoverCrop(bg, AssetManager.TerminalBgImage, fullRect)
            Else
                Using skyGrad As New LinearGradientBrush(fullRect, Color.FromArgb(14, 54, 152), Color.FromArgb(240, 248, 255), LinearGradientMode.Vertical)
                    Dim cb As New ColorBlend(4)
                    cb.Colors = {
                        Color.FromArgb(14, 54, 152),
                        Color.FromArgb(36, 114, 224),
                        Color.FromArgb(184, 220, 250),
                        Color.FromArgb(244, 250, 255)
                    }
                    cb.Positions = {0.0F, 0.36F, 0.72F, 1.0F}
                    skyGrad.InterpolationColors = cb
                    bg.FillRectangle(skyGrad, fullRect)
                End Using

                Dim cx As Single = w * 0.25F
                Dim cy As Single = h * 0.50F
                Dim radius As Single = Math.Clamp(Math.Min(w, h) * 0.34F, 160.0F, 270.0F)
                Dim globeRect As New RectangleF(cx - radius, cy - radius, radius * 2.0F, radius * 2.0F)
                Using outerGlow As New SolidBrush(Color.FromArgb(65, 110, 220, 255)),
                      globeGrad As New LinearGradientBrush(globeRect, Color.FromArgb(228, 72, 182, 255), Color.FromArgb(238, 12, 68, 168), LinearGradientMode.ForwardDiagonal),
                      rimPen As New Pen(Color.FromArgb(185, 195, 242, 255), 2.6F)
                    bg.FillEllipse(outerGlow, cx - radius * 1.12F, cy - radius * 1.12F, radius * 2.24F, radius * 2.24F)
                    bg.FillEllipse(globeGrad, globeRect)
                    bg.DrawEllipse(rimPen, globeRect)
                End Using

                Dim mistRect As New RectangleF(0.0F, h * 0.68F, w, h * 0.32F)
                Using mistGrad As New LinearGradientBrush(mistRect, Color.FromArgb(0, 245, 250, 255), Color.FromArgb(232, 245, 250, 255), LinearGradientMode.Vertical)
                    bg.FillRectangle(mistGrad, mistRect)
                End Using
            End If

            ' FGO Right-Side Translucent Royal-Blue Tech Grid Frame
            Dim gridX As Single = w * 0.435F
            Dim gridY As Single = 58.0F
            Dim gridW As Single = Math.Max(40.0F, w * 0.545F)
            Dim gridH As Single = Math.Max(40.0F, h - 104.0F)
            Dim gridRect As New RectangleF(gridX, gridY, gridW, gridH)

            Using panelGrad As New LinearGradientBrush(gridRect, Color.FromArgb(24, 14, 72, 212), Color.FromArgb(136, 12, 64, 196), LinearGradientMode.Horizontal),
                  gridPen As New Pen(Color.FromArgb(36, 125, 225, 255), 1.0F),
                  topGlowPen As New Pen(Color.FromArgb(120, 82, 215, 255), 6.0F),
                  topCyanPen As New Pen(Color.FromArgb(235, 145, 240, 255), 2.2F)
                bg.FillRectangle(panelGrad, gridRect)
                Dim clipGrid As GraphicsState = bg.Save()
                bg.SetClip(gridRect)
                Dim cell As Single = 26.0F
                For gx As Single = gridX To gridRect.Right Step cell
                    bg.DrawLine(gridPen, gx, gridY, gx, gridRect.Bottom)
                Next
                For gy As Single = gridY To gridRect.Bottom Step cell
                    bg.DrawLine(gridPen, gridX, gy, gridRect.Right, gy)
                Next
                bg.Restore(clipGrid)

                bg.DrawLine(topGlowPen, gridX - 18.0F, gridY, gridRect.Right, gridY)
                bg.DrawLine(topCyanPen, gridX - 18.0F, gridY, gridRect.Right, gridY)
            End Using
        End Using
    End Sub

    Private Sub DrawBitmapCoverCrop(g As Graphics, img As Image, destRect As RectangleF)
        If img Is Nothing OrElse img.Width <= 0 OrElse img.Height <= 0 OrElse destRect.Width <= 1.0F OrElse destRect.Height <= 1.0F Then
            Return
        End If
        Dim imgAspect As Single = CSng(img.Width) / CSng(img.Height)
        Dim dstAspect As Single = destRect.Width / destRect.Height
        Dim srcX As Single = 0.0F
        Dim srcY As Single = 0.0F
        Dim srcW As Single = CSng(img.Width)
        Dim srcH As Single = CSng(img.Height)

        If imgAspect > dstAspect Then
            srcW = srcH * dstAspect
            srcX = (CSng(img.Width) - srcW) * 0.5F
        Else
            srcH = srcW / dstAspect
            srcY = (CSng(img.Height) - srcH) * 0.5F
        End If

        g.DrawImage(img, destRect, New RectangleF(srcX, srcY, srcW, srcH), GraphicsUnit.Pixel)
    End Sub

    Private Sub DrawChaldeaTerminalBackground(g As Graphics)
        EnsureTerminalBgCache()
        If _terminalBgCache IsNot Nothing Then
            g.DrawImageUnscaled(_terminalBgCache, 0, 0)
        End If

        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)
        Using moteBrush As New SolidBrush(Color.FromArgb(145, 215, 245, 255))
            For i As Integer = 0 To 19
                Dim mx As Single = ((CSng(i) * 149.0F + _menuAnimTime * (12.0F + CSng(i Mod 4) * 5.0F)) Mod (w + 40.0F)) - 20.0F
                Dim my As Single = ((CSng(i) * 97.0F + MathF.Sin(_menuAnimTime * 1.6F + CSng(i)) * 18.0F) Mod Math.Max(120.0F, h * 0.78F))
                Dim sz As Single = 2.5F + CSng(i Mod 3) * 1.5F
                g.FillEllipse(moteBrush, mx, my, sz, sz)
            Next
        End Using
    End Sub

    Private Sub EnsurePlayerSelectBgCache()
        Dim sz As Size = ClientSize
        If sz.Width <= 1 OrElse sz.Height <= 1 Then
            Return
        End If
        If _playerSelectBgCache IsNot Nothing AndAlso _cachedMenuSize = sz Then
            Return
        End If
        If _cachedMenuSize <> sz Then
            DisposeMenuBgCaches()
            _cachedMenuSize = sz
        End If

        _playerSelectBgCache = New Bitmap(sz.Width, sz.Height, PixelFormat.Format32bppPArgb)
        Using bg As Graphics = Graphics.FromImage(_playerSelectBgCache)
            bg.CompositingQuality = CompositingQuality.HighQuality
            bg.SmoothingMode = SmoothingMode.AntiAlias
            Dim w As Single = CSng(sz.Width)
            Dim h As Single = CSng(sz.Height)
            Dim fullRect As New RectangleF(0.0F, 0.0F, w, h)

            Using bgGrad As New LinearGradientBrush(fullRect, Color.FromArgb(10, 42, 60), Color.FromArgb(18, 68, 92), LinearGradientMode.Vertical)
                Dim cb As New ColorBlend(3)
                cb.Colors = {
                    Color.FromArgb(9, 34, 48),
                    Color.FromArgb(20, 74, 98),
                    Color.FromArgb(9, 32, 46)
                }
                cb.Positions = {0.0F, 0.48F, 1.0F}
                bgGrad.InterpolationColors = cb
                bg.FillRectangle(bgGrad, fullRect)
            End Using

            Using facetLight As New SolidBrush(Color.FromArgb(18, 165, 232, 255)),
                  facetDark As New SolidBrush(Color.FromArgb(22, 6, 18, 28)),
                  facetEdge As New Pen(Color.FromArgb(24, 150, 224, 248), 1.0F)
                Dim cellW As Single = Math.Max(140.0F, w / 7.0F)
                Dim cellH As Single = Math.Max(110.0F, h / 5.0F)
                Dim idx As Integer = 0
                Dim yPos As Single = 0.0F
                While yPos < h
                    Dim xPos As Single = 0.0F
                    While xPos < w
                        Dim tri1 As PointF() = {
                            New PointF(xPos, yPos),
                            New PointF(xPos + cellW, yPos),
                            New PointF(xPos + cellW * 0.5F, yPos + cellH)
                        }
                        Dim tri2 As PointF() = {
                            New PointF(xPos + cellW, yPos),
                            New PointF(xPos + cellW * 1.5F, yPos + cellH),
                            New PointF(xPos + cellW * 0.5F, yPos + cellH)
                        }
                        bg.FillPolygon(If(idx Mod 3 = 0, facetLight, facetDark), tri1)
                        bg.DrawPolygon(facetEdge, tri1)
                        If (idx Mod 2) = 0 Then
                            bg.FillPolygon(facetLight, tri2)
                        End If
                        xPos += cellW
                        idx += 1
                    End While
                    yPos += cellH
                    idx += 1
                End While
            End Using
        End Using
    End Sub

    Private Sub DrawPlayerSelectBackground(g As Graphics)
        EnsurePlayerSelectBgCache()
        If _playerSelectBgCache IsNot Nothing Then
            g.DrawImageUnscaled(_playerSelectBgCache, 0, 0)
        End If
    End Sub

    Private Sub DrawSmoothIdleChibi(g As Graphics, spriteVar As SpriteVariant, footX As Single, footY As Single, baseHeight As Single, facingLeft As Boolean, phase As Single, isPlayer As Boolean)
        Dim breath As Single = MathF.Sin(phase)
        Dim scaleY As Single = 1.0F + breath * 0.022F
        Dim scaleX As Single = 1.0F - breath * 0.014F
        Dim tiltDeg As Single = MathF.Sin(phase * 0.5F) * 1.1F

        Dim saved As GraphicsState = g.Save()
        g.TranslateTransform(footX, footY)
        g.RotateTransform(tiltDeg)
        g.ScaleTransform(scaleX, scaleY)
        If spriteVar IsNot Nothing Then
            AssetManager.DrawSpriteVariant(g, spriteVar, 0.0F, -baseHeight * 0.48F, baseHeight, facingLeft)
        ElseIf isPlayer Then
            DrawFallbackPlayerChibi(g, 0.0F, -30.0F, facingLeft, 0.0F)
        Else
            DrawFallbackPartnerChibi(g, 0.0F, -22.0F, facingLeft)
        End If
        g.Restore(saved)
    End Sub

    Private Function CreateRoundedPillPath(rect As RectangleF, radius As Single) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim r As Single = Math.Clamp(radius, 2.0F, Math.Min(rect.Width, rect.Height) * 0.49F)
        Dim d As Single = r * 2.0F
        path.AddArc(rect.X, rect.Y, d, d, 180.0F, 90.0F)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270.0F, 90.0F)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0.0F, 90.0F)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90.0F, 90.0F)
        path.CloseFigure()
        Return path
    End Function

    Private Sub DrawFgoMetallicPill(g As Graphics, rect As RectangleF, title As String, subLabel As String, isAccent As Boolean, titleFont As Font, subFont As Font, centerFmt As StringFormat)
        Dim hovered As Boolean = rect.Contains(_mousePos)
        Dim topCol As Color = If(isAccent,
            If(hovered, Color.FromArgb(255, 250, 224), Color.FromArgb(248, 244, 226)),
            If(hovered, Color.FromArgb(255, 255, 255), Color.FromArgb(236, 244, 255)))
        Dim botCol As Color = If(isAccent,
            If(hovered, Color.FromArgb(228, 206, 132), Color.FromArgb(198, 178, 118)),
            If(hovered, Color.FromArgb(182, 210, 245), Color.FromArgb(156, 186, 225)))
        Dim rimCol As Color = If(hovered, Color.FromArgb(255, 224, 92), If(isAccent, Color.FromArgb(215, 168, 52), Color.FromArgb(72, 136, 210)))

        Dim shadowRect As New RectangleF(rect.X + 2.0F, rect.Y + 4.0F, rect.Width, rect.Height)
        Using shadowPath As GraphicsPath = CreateRoundedPillPath(shadowRect, rect.Height * 0.48F),
              pillPath As GraphicsPath = CreateRoundedPillPath(rect, rect.Height * 0.48F),
              shadowBrush As New SolidBrush(Color.FromArgb(115, 10, 22, 48)),
              fillGrad As New LinearGradientBrush(rect, topCol, botCol, LinearGradientMode.Vertical),
              rimPen As New Pen(rimCol, If(hovered, 2.8F, 2.0F)),
              innerGlowPen As New Pen(Color.FromArgb(190, 255, 255, 255), 1.4F),
              textBrush As New SolidBrush(Color.FromArgb(18, 34, 68)),
              subBrush As New SolidBrush(Color.FromArgb(52, 82, 132))
            g.FillPath(shadowBrush, shadowPath)
            g.FillPath(fillGrad, pillPath)
            g.DrawPath(rimPen, pillPath)

            Dim innerRect As New RectangleF(rect.X + 3.0F, rect.Y + 3.0F, rect.Width - 6.0F, rect.Height - 6.0F)
            Using innerPath As GraphicsPath = CreateRoundedPillPath(innerRect, innerRect.Height * 0.46F)
                g.DrawPath(innerGlowPen, innerPath)
            End Using

            If String.IsNullOrEmpty(subLabel) Then
                g.DrawString(title, titleFont, textBrush, rect, centerFmt)
            Else
                g.DrawString(title, titleFont, textBrush, New RectangleF(rect.X, rect.Y + 5.0F, rect.Width, rect.Height * 0.56F), centerFmt)
                g.DrawString(subLabel, subFont, subBrush, New RectangleF(rect.X, rect.Y + rect.Height * 0.55F, rect.Width, rect.Height * 0.36F), centerFmt)
            End If
        End Using
    End Sub

    Private Sub DrawFgoStatBar(g As Graphics, x As Single, y As Single, w As Single, label As String, fill01 As Single, rankText As String, labelFont As Font, rankFont As Font)
        Dim clamped As Single = Math.Clamp(fill01, 0.08F, 1.0F)
        Dim barX As Single = x + 78.0F
        Dim barW As Single = Math.Max(70.0F, w - 114.0F)
        Dim barH As Single = 8.0F
        Dim barY As Single = y + 5.0F
        Dim rankRect As New RectangleF(barX + barW + 6.0F, y, 30.0F, 18.0F)

        Using lblBrush As New SolidBrush(Color.FromArgb(205, 224, 245)),
              trackBrush As New SolidBrush(Color.FromArgb(220, 26, 20, 22)),
              trackPen As New Pen(Color.FromArgb(140, 120, 140, 165), 1.0F),
              rankBrush As New SolidBrush(If(rankText = "EX" OrElse rankText = "S" OrElse rankText = "A", Color.FromArgb(255, 218, 92), Color.FromArgb(238, 244, 252))),
              leftFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center},
              rightFmt As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}
            g.DrawString(label, labelFont, lblBrush, New RectangleF(x, y, 76.0F, 18.0F), leftFmt)

            Dim trackRect As New RectangleF(barX, barY, barW, barH)
            g.FillRectangle(trackBrush, trackRect)

            Dim fillRect As New RectangleF(barX + 1.0F, barY + 1.0F, Math.Max(4.0F, (barW - 2.0F) * clamped), barH - 2.0F)
            Using fillGrad As New LinearGradientBrush(fillRect, Color.FromArgb(255, 168, 62), Color.FromArgb(228, 56, 36), LinearGradientMode.Horizontal)
                g.FillRectangle(fillGrad, fillRect)
            End Using

            ' Segment tick marks across the bar
            Using segPen As New Pen(Color.FromArgb(145, 12, 16, 28), 1.2F)
                For s As Integer = 1 To 4
                    Dim sx As Single = barX + barW * (CSng(s) / 5.0F)
                    g.DrawLine(segPen, sx, barY, sx, barY + barH)
                Next
            End Using
            g.DrawRectangle(trackPen, trackRect.X, trackRect.Y, trackRect.Width, trackRect.Height)
            g.DrawString(rankText, rankFont, rankBrush, rankRect, rightFmt)
        End Using
    End Sub

    Private Function ComputeStatRank(ratio As Single) As String
        If ratio >= 0.92F Then Return "EX"
        If ratio >= 0.78F Then Return "A"
        If ratio >= 0.62F Then Return "B"
        If ratio >= 0.45F Then Return "C"
        If ratio >= 0.28F Then Return "D"
        Return "E"
    End Function

    Private Function IsIndonesian() As Boolean
        Return String.Equals(_highScore.Language, "ID", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Function L(enText As String, idText As String) As String
        Return If(IsIndonesian(), idText, enText)
    End Function

    Private Sub ToggleLanguage()
        _highScore.Language = If(IsIndonesian(), "EN", "ID")
        ScoreManager.SaveHighScore(_highScore)
    End Sub

    Private Sub DrawLanguageButton(g As Graphics, rect As RectangleF)
        _langButtonRect = rect
        Dim hovered As Boolean = rect.Contains(_mousePos)
        Dim isId As Boolean = IsIndonesian()
        Dim borderCol As Color = If(hovered, Color.White, If(isId, Color.FromArgb(235, 255, 200, 88), Color.FromArgb(145, 175, 225)))

        Using bgBrush As New SolidBrush(Color.FromArgb(If(hovered, 235, 200), 16, 22, 38)),
              borderPen As New Pen(borderCol, If(hovered, 1.8F, 1.2F)),
              langFont As New Font("Segoe UI", 8.8F, FontStyle.Bold),
              keyFont As New Font("Segoe UI", 6.4F, FontStyle.Bold),
              langBrush As New SolidBrush(If(isId, Color.FromArgb(255, 222, 86), Color.FromArgb(115, 225, 255))),
              keyBrush As New SolidBrush(Color.FromArgb(195, 210, 235)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center}
            g.FillRectangle(bgBrush, rect)
            g.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width, rect.Height)
            g.DrawString(If(isId, "ID", "EN"), langFont, langBrush, rect.X + rect.Width * 0.5F, rect.Y + 5.0F, centerFmt)
            g.DrawString("[L]", keyFont, keyBrush, rect.X + rect.Width * 0.5F, rect.Bottom - 12.0F, centerFmt)
        End Using
    End Sub

    Private Function GetAffordableMetaUpgradeCount() As Integer
        Dim count As Integer = 0
        For Each spec As MetaUpgradeSpec In GameKeys.AllMetaUpgrades
            Dim curLv As Integer = ScoreManager.GetMetaLevel(_highScore, spec.Id)
            If curLv < spec.MaxLevel Then
                Dim cost As Integer = ScoreManager.GetMetaUpgradeCost(spec, curLv)
                If _highScore.TotalQP >= cost Then
                    count += 1
                End If
            End If
        Next
        Return count
    End Function

    Private Function CreateFgoHexBannerPath(rect As RectangleF, tipW As Single) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim midY As Single = rect.Y + rect.Height * 0.5F
        Dim t As Single = Math.Min(tipW, rect.Width * 0.14F)
        path.AddPolygon({
            New PointF(rect.X, midY),
            New PointF(rect.X + t, rect.Y),
            New PointF(rect.Right - t, rect.Y),
            New PointF(rect.Right, midY),
            New PointF(rect.Right - t, rect.Bottom),
            New PointF(rect.X + t, rect.Bottom)
        })
        Return path
    End Function

    Private Sub DrawFgoOrangeBadge(g As Graphics, cx As Single, cy As Single, label As String, font As Font, centerFmt As StringFormat)
        Dim r As Single = 12.0F
        Dim badgeRect As New RectangleF(cx - r, cy - r, r * 2.0F, r * 2.0F)
        Using shadowBrush As New SolidBrush(Color.FromArgb(140, 12, 8, 6)),
              fillGrad As New LinearGradientBrush(badgeRect, Color.FromArgb(255, 245, 118, 42), Color.FromArgb(255, 205, 58, 22), LinearGradientMode.Vertical),
              rimPen As New Pen(Color.FromArgb(255, 248, 248, 255), 1.6F),
              txtBrush As New SolidBrush(Color.White)
            g.FillEllipse(shadowBrush, cx - r + 1.5F, cy - r + 2.0F, r * 2.0F, r * 2.0F)
            g.FillEllipse(fillGrad, badgeRect)
            g.DrawEllipse(rimPen, badgeRect)
            g.DrawString(label, font, txtBrush, badgeRect, centerFmt)
        End Using
    End Sub

    Private Sub DrawFgoTerminalDiamondBar(g As Graphics, x As Single, y As Single, w As Single, fill01 As Single, isGold As Boolean)
        Dim clamped As Single = Math.Clamp(fill01, 0.06F, 1.0F)
        Dim barRect As New RectangleF(x, y, w, 7.0F)
        Using trackBrush As New SolidBrush(Color.FromArgb(230, 18, 24, 38)),
              borderPen As New Pen(Color.FromArgb(220, 218, 186, 86), 1.3F),
              fillGrad As New LinearGradientBrush(barRect, If(isGold, Color.FromArgb(255, 252, 224, 92), Color.FromArgb(255, 110, 228, 255)), If(isGold, Color.FromArgb(255, 232, 168, 42), Color.FromArgb(255, 42, 148, 228)), LinearGradientMode.Horizontal),
              capBrush As New SolidBrush(Color.FromArgb(255, 238, 198, 92))
            g.FillRectangle(trackBrush, barRect)
            g.FillRectangle(fillGrad, x + 1.0F, y + 1.0F, Math.Max(4.0F, (w - 2.0F) * clamped), 5.0F)
            g.DrawRectangle(borderPen, barRect.X, barRect.Y, barRect.Width, barRect.Height)
            Dim cx As Single = x - 1.0F
            Dim cy As Single = y + 3.5F
            g.FillPolygon(capBrush, {New PointF(cx, cy - 5.0F), New PointF(cx + 5.0F, cy), New PointF(cx, cy + 5.0F), New PointF(cx - 5.0F, cy)})
        End Using
    End Sub

    Private Sub DrawMainMenu(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        Dim activePair As MasterServantPairSpec = GetCurrentPair()
        Dim isId As Boolean = IsIndonesian()
        Dim affordableUpgrades As Integer = GetAffordableMetaUpgradeCount()

        ' Reset stale hitboxes
        _modeLevelRect = RectangleF.Empty
        _modeEndlessRect = RectangleF.Empty
        _playerPrevRect = RectangleF.Empty
        _playerNextRect = RectangleF.Empty
        _partnerPrevRect = RectangleF.Empty
        _partnerNextRect = RectangleF.Empty
        _randomSpriteRect = RectangleF.Empty
        _stagePrevRect = RectangleF.Empty
        _stageNextRect = RectangleF.Empty
        _levelPrevRect = RectangleF.Empty
        _levelNextRect = RectangleF.Empty
        _terminalLevelCardRect = RectangleF.Empty
        _terminalEndlessCardRect = RectangleF.Empty
        For i As Integer = 0 To _terminalStageBannerRects.Length - 1
            _terminalStageBannerRects(i) = RectangleF.Empty
        Next

        Using terminalFont As New Font("Georgia", 22.0F, FontStyle.Bold Or FontStyle.Italic),
              bannerTitleFont As New Font("Georgia", 15.5F, FontStyle.Bold),
              bannerSubFont As New Font("Georgia", 8.6F, FontStyle.Regular),
              singularityFont As New Font("Georgia", 9.2F, FontStyle.Bold),
              arrowBtnFont As New Font("Segoe UI", 10.5F, FontStyle.Bold),
              hudNameFont As New Font("Segoe UI", 9.6F, FontStyle.Bold),
              hudBarFont As New Font("Segoe UI", 8.2F, FontStyle.Bold),
              tinyFont As New Font("Segoe UI", 7.0F, FontStyle.Bold),
              badgeFont As New Font("Segoe UI", 8.0F, FontStyle.Bold),
              dockTitleFont As New Font("Segoe UI", 10.5F, FontStyle.Bold),
              dockSubFont As New Font("Segoe UI", 6.8F, FontStyle.Bold),
              whiteBrush As New SolidBrush(Color.White),
              navyBrush As New SolidBrush(Color.FromArgb(14, 30, 68)),
              goldBrush As New SolidBrush(Color.FromArgb(255, 222, 86)),
              cyanBrush As New SolidBrush(Color.FromArgb(135, 232, 255)),
              shadowBrush As New SolidBrush(Color.FromArgb(190, 8, 14, 32)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              leftFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center},
              rightFmt As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}

            ' 1. Top-Left Beveled Left-Pointed Arrow Help Button + Title Return Button
            _terminalHelpRect = New RectangleF(20.0F, 14.0F, 114.0F, 34.0F)
            Dim helpHov As Boolean = _terminalHelpRect.Contains(_mousePos)
            Dim helpPts As PointF() = {
                New PointF(_terminalHelpRect.X, _terminalHelpRect.Y + _terminalHelpRect.Height * 0.5F),
                New PointF(_terminalHelpRect.X + 18.0F, _terminalHelpRect.Y),
                New PointF(_terminalHelpRect.Right, _terminalHelpRect.Y),
                New PointF(_terminalHelpRect.Right, _terminalHelpRect.Bottom),
                New PointF(_terminalHelpRect.X + 18.0F, _terminalHelpRect.Bottom)
            }
            Using helpGrad As New LinearGradientBrush(_terminalHelpRect, If(helpHov, Color.White, Color.FromArgb(245, 240, 244, 250)), Color.FromArgb(245, 195, 206, 224), LinearGradientMode.Vertical),
                  helpShadowBrush As New SolidBrush(Color.FromArgb(115, 8, 18, 42)),
                  helpBorder As New Pen(If(helpHov, Color.FromArgb(255, 255, 218, 86), Color.FromArgb(240, 42, 62, 98)), 1.8F)
                g.FillPolygon(helpShadowBrush, {
                    New PointF(helpPts(0).X + 2.0F, helpPts(0).Y + 3.0F),
                    New PointF(helpPts(1).X + 2.0F, helpPts(1).Y + 3.0F),
                    New PointF(helpPts(2).X + 2.0F, helpPts(2).Y + 3.0F),
                    New PointF(helpPts(3).X + 2.0F, helpPts(3).Y + 3.0F),
                    New PointF(helpPts(4).X + 2.0F, helpPts(4).Y + 3.0F)
                })
                g.FillPolygon(helpGrad, helpPts)
                g.DrawPolygon(helpBorder, helpPts)
                Dim dcx As Single = _terminalHelpRect.X + 26.0F
                Dim dcy As Single = _terminalHelpRect.Y + _terminalHelpRect.Height * 0.5F
                g.FillPolygon(navyBrush, {New PointF(dcx, dcy - 4.5F), New PointF(dcx + 4.5F, dcy), New PointF(dcx, dcy + 4.5F), New PointF(dcx - 4.5F, dcy)})
                g.DrawString(L("Help", "Bantuan"), arrowBtnFont, navyBrush, New RectangleF(_terminalHelpRect.X + 34.0F, _terminalHelpRect.Y, _terminalHelpRect.Width - 38.0F, _terminalHelpRect.Height), centerFmt)
            End Using

            _terminalTitleBtnRect = New RectangleF(_terminalHelpRect.Right + 8.0F, 16.0F, 92.0F, 30.0F)
            DrawInteractiveButton(g, _terminalTitleBtnRect, L("◀ TITLE", "◀ JUDUL"), Color.FromArgb(46, 86, 148), tinyFont, centerFmt)

            ' 2. Top-Right Italic Serif "Terminal" + Reflection + Language/Mute Controls
            Dim termRect As New RectangleF(w - 300.0F, 8.0F, 184.0F, 36.0F)
            g.DrawString("Terminal", terminalFont, shadowBrush, New RectangleF(termRect.X + 2.0F, termRect.Y + 2.0F, termRect.Width, termRect.Height), rightFmt)
            g.DrawString("Terminal", terminalFont, whiteBrush, termRect, rightFmt)
            Using reflBrush As New SolidBrush(Color.FromArgb(65, 220, 240, 255))
                g.DrawString("Terminal", terminalFont, reflBrush, New RectangleF(termRect.X, termRect.Bottom - 11.0F, termRect.Width, 24.0F), rightFmt)
            End Using
            DrawLanguageButton(g, New RectangleF(w - 104.0F, 10.0F, 44.0F, 36.0F))
            DrawMuteButton(g, New RectangleF(w - 52.0F, 10.0F, 38.0F, 36.0F))

            ' 3. Left-Center Commanding Hero & Partner Showcase (grounded in front of CHALDEAS)
            Dim heroX As Single = w * 0.235F
            Dim heroFloorY As Single = h * 0.80F
            Dim heroSize As Single = Math.Clamp(h * 0.44F, 225.0F, 330.0F)
            Dim partnerSize As Single = heroSize * 0.60F
            Dim partnerX As Single = heroX + heroSize * 0.39F
            Dim partnerFloorY As Single = heroFloorY - 16.0F

            Dim phaseP As Single = _menuAnimTime * 2.4F
            Dim phasePt As Single = _menuAnimTime * 2.4F + 1.4F
            Dim menuPartnerVar As SpriteVariant = If(AssetManager.PartnerMenuVariant, AssetManager.PartnerVariant)
            Dim menuPlayerVar As SpriteVariant = If(AssetManager.PlayerMenuVariant, AssetManager.PlayerVariant)

            Using floorShadow As New SolidBrush(Color.FromArgb(68, 22, 48, 102))
                Dim sPt As Single = 1.0F - MathF.Sin(phasePt) * 0.04F
                Dim sP As Single = 1.0F - MathF.Sin(phaseP) * 0.04F
                g.FillEllipse(floorShadow, partnerX - partnerSize * 0.30F * sPt, partnerFloorY - 8.0F, partnerSize * 0.60F * sPt, 16.0F)
                g.FillEllipse(floorShadow, heroX - heroSize * 0.34F * sP, heroFloorY - 12.0F, heroSize * 0.68F * sP, 22.0F)
            End Using

            DrawSmoothIdleChibi(g, menuPartnerVar, partnerX, partnerFloorY, partnerSize, True, phasePt, False)
            DrawSmoothIdleChibi(g, menuPlayerVar, heroX, heroFloorY, heroSize, False, phaseP, True)

            ' 4. Bottom-Left Authentic FGO Master Cluster (Diamond Portrait -> Master Profile + Command Spells + Quartz/Best Bars + Present Box + Mission Box)
            Dim diamondR As Single = 45.0F
            Dim diamondCx As Single = 74.0F
            Dim diamondCy As Single = h - 70.0F
            Dim statX As Single = diamondCx + diamondR + 10.0F
            Dim statW As Single = 166.0F

            _terminalProfileRect = New RectangleF(diamondCx - diamondR - 12.0F, diamondCy - diamondR - 12.0F, (statX + statW + 8.0F) - (diamondCx - diamondR - 12.0F), diamondR * 2.0F + 22.0F)
            Dim profHov As Boolean = _terminalProfileRect.Contains(_mousePos)

            Dim outerPts As PointF() = {
                New PointF(diamondCx, diamondCy - diamondR - 3.0F),
                New PointF(diamondCx + diamondR + 3.0F, diamondCy),
                New PointF(diamondCx, diamondCy + diamondR + 3.0F),
                New PointF(diamondCx - diamondR - 3.0F, diamondCy)
            }
            Using crimsonBg As New SolidBrush(Color.FromArgb(245, 168, 34, 48)),
                  goldOuterPen As New Pen(If(profHov, Color.White, Color.FromArgb(255, 232, 185, 68)), If(profHov, 3.6F, 3.0F)),
                  goldDarkPen As New Pen(Color.FromArgb(240, 96, 62, 12), 1.4F)
                g.FillPolygon(crimsonBg, outerPts)
                DrawDiamondPortrait(g, diamondCx, diamondCy, diamondR - 4.0F, menuPlayerVar, True, Color.FromArgb(255, 215, 78))
                g.DrawPolygon(goldOuterPen, outerPts)
                g.DrawPolygon(goldDarkPen, outerPts)
            End Using

            ' Compact Profile & Active Master tag directly above Master Bars
            Dim isMaleMaster As Boolean = String.Equals(_highScore.MasterGender, "Male", StringComparison.OrdinalIgnoreCase)
            Dim profTagRect As New RectangleF(statX - 6.0F, h - 124.0F, statW + 14.0F, 17.0F)
            Using profTagBg As New SolidBrush(If(profHov, Color.FromArgb(235, 34, 68, 128), Color.FromArgb(195, 16, 28, 56))),
                  profTagPen As New Pen(If(profHov, Color.White, Color.FromArgb(200, 145, 205, 245)), 1.2F)
                g.FillRectangle(profTagBg, profTagRect)
                g.DrawRectangle(profTagPen, profTagRect.X, profTagRect.Y, profTagRect.Width, profTagRect.Height)
                Dim masterShort As String = GameKeys.GetPairMasterDisplayName(activePair, _highScore.MasterGender).Split(" "c)(0)
                Dim profLabel As String = If(activePair.UsesGenderToggle,
                    String.Format(CultureInfo.InvariantCulture, "{0} {1} • {2} [P]", masterShort, If(isMaleMaster, "♂", "♀"), L("PROFILE", "PROFIL")),
                    String.Format(CultureInfo.InvariantCulture, "{0} [{1}] • {2} [P]", masterShort, activePair.FactionTag, L("PROFILE", "PROFIL")))
                g.DrawString(profLabel, tinyFont, If(profHov, goldBrush, cyanBrush), profTagRect, centerFmt)
            End Using

            ' Overlapping Crimson Command Spell Crest on bottom-left of Master Diamond
            Dim csX As Single = diamondCx - 38.0F
            Dim csY As Single = diamondCy + 24.0F
            Dim csR As Single = 21.0F
            Dim csPts As PointF() = {
                New PointF(csX, csY - csR),
                New PointF(csX + csR, csY),
                New PointF(csX, csY + csR),
                New PointF(csX - csR, csY)
            }
            Using csBg As New SolidBrush(Color.FromArgb(245, 44, 16, 24)),
                  csBorder As New Pen(Color.FromArgb(255, 236, 208, 128), 1.8F),
                  csStrokePen As New Pen(Color.FromArgb(255, 238, 48, 56), 2.4F)
                g.FillPolygon(csBg, csPts)
                g.DrawPolygon(csBorder, csPts)
                g.DrawLine(csStrokePen, csX, csY - 10.0F, csX, csY + 10.0F)
                g.DrawLine(csStrokePen, csX - 7.0F, csY - 5.0F, csX - 4.0F, csY + 7.0F)
                g.DrawLine(csStrokePen, csX + 7.0F, csY - 5.0F, csX + 4.0F, csY + 7.0F)
            End Using

            ' Master Bars beside Diamond (QP + Max Clear Level bar + Best Score bar)
            Using darkBackBrush As New SolidBrush(Color.FromArgb(145, 10, 18, 38))
                g.FillRectangle(darkBackBrush, statX - 6.0F, h - 106.0F, statW + 14.0F, 68.0F)
            End Using

            ' Rainbow Saint Quartz 4-pt diamond next to QP
            Dim sqX As Single = statX + 8.0F
            Dim sqY As Single = h - 94.0F
            Using sqBrush As New SolidBrush(Color.FromArgb(255, 165, 245, 255)),
                  sqPen As New Pen(Color.FromArgb(255, 255, 195, 235), 1.4F)
                Dim sqPts As PointF() = {New PointF(sqX, sqY - 7.0F), New PointF(sqX + 7.0F, sqY), New PointF(sqX, sqY + 7.0F), New PointF(sqX - 7.0F, sqY)}
                g.FillPolygon(sqBrush, sqPts)
                g.DrawPolygon(sqPen, sqPts)
            End Using

            g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0:N0} QP", _highScore.TotalQP), hudBarFont, whiteBrush, statX + 20.0F, h - 101.0F)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "Lv.{0}/99", Math.Max(1, _highScore.HighestLevelCleared)), hudNameFont, goldBrush, New RectangleF(statX + 80.0F, h - 102.0F, statW - 80.0F, 18.0F), rightFmt)
            DrawFgoTerminalDiamondBar(g, statX + 2.0F, h - 81.0F, statW - 4.0F, CSng(Math.Max(1, _highScore.HighestLevelCleared)) / 10.0F, True)

            g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0} {1:N0}", L("BEST", "TERBAIK"), _highScore.BestScore), hudBarFont, cyanBrush, statX + 4.0F, h - 68.0F)
            DrawFgoTerminalDiamondBar(g, statX + 2.0F, h - 50.0F, statW - 4.0F, Math.Clamp(CSng(_highScore.BestScore) / 50000.0F, 0.14F, 1.0F), False)

            ' Present Box -> Opens Chaldea QP Shop
            _terminalPresentBoxRect = New RectangleF(statX + statW + 14.0F, h - 92.0F, 52.0F, 54.0F)
            Dim presHov As Boolean = _terminalPresentBoxRect.Contains(_mousePos)
            Using boxPlaque As New SolidBrush(Color.FromArgb(If(presHov, 235, 195), 18, 28, 52)),
                  boxBorder As New Pen(If(presHov, Color.White, Color.FromArgb(200, 145, 195, 245)), 1.5F),
                  redTab As New SolidBrush(Color.FromArgb(235, 185, 34, 48)),
                  giftBody As New SolidBrush(Color.FromArgb(255, 214, 58, 62)),
                  giftRibbon As New SolidBrush(Color.FromArgb(255, 246, 204, 72))
                g.FillRectangle(boxPlaque, _terminalPresentBoxRect)
                g.DrawRectangle(boxBorder, _terminalPresentBoxRect.X, _terminalPresentBoxRect.Y, _terminalPresentBoxRect.Width, _terminalPresentBoxRect.Height)
                g.FillRectangle(giftBody, _terminalPresentBoxRect.X + 12.0F, _terminalPresentBoxRect.Y + 20.0F, 28.0F, 24.0F)
                g.FillRectangle(giftRibbon, _terminalPresentBoxRect.X + 23.0F, _terminalPresentBoxRect.Y + 20.0F, 6.0F, 24.0F)
                g.FillRectangle(giftRibbon, _terminalPresentBoxRect.X + 12.0F, _terminalPresentBoxRect.Y + 28.0F, 28.0F, 5.0F)
                g.FillRectangle(redTab, _terminalPresentBoxRect.X + 3.0F, _terminalPresentBoxRect.Y - 9.0F, 46.0F, 16.0F)
                g.DrawString(L("Shop", "Toko"), tinyFont, whiteBrush, New RectangleF(_terminalPresentBoxRect.X + 3.0F, _terminalPresentBoxRect.Y - 9.0F, 46.0F, 16.0F), centerFmt)
            End Using
            If affordableUpgrades > 0 Then
                DrawFgoOrangeBadge(g, _terminalPresentBoxRect.Right - 4.0F, _terminalPresentBoxRect.Y + 4.0F, affordableUpgrades.ToString(CultureInfo.InvariantCulture), badgeFont, centerFmt)
            End If

            ' Mission Clipboard Box -> Opens Master Missions & Spirit Origin Codex
            _terminalMissionBoxRect = New RectangleF(_terminalPresentBoxRect.Right + 8.0F, h - 92.0F, 52.0F, 54.0F)
            Dim misHov As Boolean = _terminalMissionBoxRect.Contains(_mousePos)
            Using boxPlaque As New SolidBrush(Color.FromArgb(If(misHov, 235, 195), 18, 28, 52)),
                  boxBorder As New Pen(If(misHov, Color.White, Color.FromArgb(200, 145, 195, 245)), 1.5F),
                  clsTab As New SolidBrush(Color.FromArgb(235, 42, 92, 168)),
                  clipSheet As New SolidBrush(Color.FromArgb(245, 224, 240, 255)),
                  clipLine As New Pen(Color.FromArgb(220, 48, 128, 205), 2.0F)
                g.FillRectangle(boxPlaque, _terminalMissionBoxRect)
                g.DrawRectangle(boxBorder, _terminalMissionBoxRect.X, _terminalMissionBoxRect.Y, _terminalMissionBoxRect.Width, _terminalMissionBoxRect.Height)
                g.FillRectangle(clipSheet, _terminalMissionBoxRect.X + 13.0F, _terminalMissionBoxRect.Y + 17.0F, 26.0F, 30.0F)
                g.DrawLine(clipLine, _terminalMissionBoxRect.X + 17.0F, _terminalMissionBoxRect.Y + 25.0F, _terminalMissionBoxRect.X + 35.0F, _terminalMissionBoxRect.Y + 25.0F)
                g.DrawLine(clipLine, _terminalMissionBoxRect.X + 17.0F, _terminalMissionBoxRect.Y + 32.0F, _terminalMissionBoxRect.X + 35.0F, _terminalMissionBoxRect.Y + 32.0F)
                g.DrawLine(clipLine, _terminalMissionBoxRect.X + 17.0F, _terminalMissionBoxRect.Y + 39.0F, _terminalMissionBoxRect.X + 31.0F, _terminalMissionBoxRect.Y + 39.0F)
                g.FillRectangle(clsTab, _terminalMissionBoxRect.X + 3.0F, _terminalMissionBoxRect.Y - 9.0F, 46.0F, 16.0F)
                g.DrawString(L("Mission", "Misi"), tinyFont, whiteBrush, New RectangleF(_terminalMissionBoxRect.X + 3.0F, _terminalMissionBoxRect.Y - 9.0F, 46.0F, 16.0F), centerFmt)
            End Using
            Dim claimableMissions As Integer = ScoreManager.GetClaimableMissionCount(_highScore)
            If claimableMissions > 0 Then
                DrawFgoOrangeBadge(g, _terminalMissionBoxRect.Right - 4.0F, _terminalMissionBoxRect.Y + 4.0F, claimableMissions.ToString(CultureInfo.InvariantCulture), badgeFont, centerFmt)
            End If

            ' 5. Right-Side Scrollable FGO Quest Banner Stack
            _terminalListViewportRect = New RectangleF(w * 0.448F, 68.0F, Math.Max(320.0F, w * 0.502F), Math.Max(180.0F, h - 162.0F))
            Dim listX As Single = _terminalListViewportRect.X + 26.0F
            Dim bannerW As Single = _terminalListViewportRect.Width - 46.0F
            Dim gateH As Single = 72.0F
            Dim stageBannerH As Single = 84.0F
            Dim stageRowStep As Single = 114.0F
            Dim totalContentH As Single = 14.0F + gateH + 18.0F + 6.0F * stageRowStep + 16.0F
            _terminalScrollMax = Math.Max(0.0F, totalContentH - _terminalListViewportRect.Height)
            _terminalScrollTarget = Math.Clamp(_terminalScrollTarget, 0.0F, _terminalScrollMax)
            _terminalScrollOffset = Math.Clamp(_terminalScrollOffset, 0.0F, _terminalScrollMax)

            Dim clipList As GraphicsState = g.Save()
            g.SetClip(_terminalListViewportRect)

            Dim curY As Single = _terminalListViewportRect.Y + 14.0F - _terminalScrollOffset

            ' 5a. Top Special Banner -> Chaldea Gate (Chaldea QP Shop)
            _shopButtonRect = New RectangleF(listX, curY, bannerW, gateH)
            Dim shopHov As Boolean = _shopButtonRect.Contains(_mousePos)
            Using gateInner As New SolidBrush(Color.FromArgb(230, 175, 212, 245)),
                  gateGloss As New LinearGradientBrush(_shopButtonRect, Color.FromArgb(110, 255, 255, 255), Color.FromArgb(30, 16, 48, 128), LinearGradientMode.Vertical),
                  gateBorder As New Pen(If(shopHov, Color.White, Color.FromArgb(245, 212, 226, 246)), If(shopHov, 2.8F, 2.0F)),
                  gateDarkPen As New Pen(Color.FromArgb(220, 24, 42, 82), 3.6F)
                g.FillRectangle(gateInner, _shopButtonRect)
                If AssetManager.BannerChaldeaGateImage IsNot Nothing Then
                    DrawBitmapCoverCrop(g, AssetManager.BannerChaldeaGateImage, _shopButtonRect)
                End If
                g.FillRectangle(gateGloss, _shopButtonRect)
                g.DrawRectangle(gateDarkPen, _shopButtonRect.X, _shopButtonRect.Y, _shopButtonRect.Width, _shopButtonRect.Height)
                g.DrawRectangle(gateBorder, _shopButtonRect.X, _shopButtonRect.Y, _shopButtonRect.Width, _shopButtonRect.Height)

                Dim gateTextRect As New RectangleF(_shopButtonRect.X + 16.0F, _shopButtonRect.Y + 6.0F, _shopButtonRect.Width - 32.0F, 36.0F)
                g.DrawString("Chaldea Gate", bannerTitleFont, shadowBrush, New RectangleF(gateTextRect.X + 2.0F, gateTextRect.Y + 2.0F, gateTextRect.Width, gateTextRect.Height), centerFmt)
                g.DrawString("Chaldea Gate", bannerTitleFont, whiteBrush, gateTextRect, centerFmt)

                Dim gateSub As String = String.Format(CultureInfo.InvariantCulture, "{0}  •  {1:N0} QP  [H]", L("Permanent QP Shop", "Toko Upgrade QP Permanen"), _highScore.TotalQP)
                Dim gateSubRect As New RectangleF(_shopButtonRect.X + 16.0F, _shopButtonRect.Y + 42.0F, _shopButtonRect.Width - 32.0F, 22.0F)
                g.DrawString(gateSub, bannerSubFont, shadowBrush, New RectangleF(gateSubRect.X + 1.0F, gateSubRect.Y + 1.0F, gateSubRect.Width, gateSubRect.Height), centerFmt)
                g.DrawString(gateSub, bannerSubFont, cyanBrush, gateSubRect, centerFmt)

                ' Overlapping NEW! gold tag top-left
                Dim gTagRect As New RectangleF(_shopButtonRect.X - 6.0F, _shopButtonRect.Y - 8.0F, 52.0F, 18.0F)
                Using gTagBrush As New SolidBrush(Color.FromArgb(255, 224, 62)),
                      gTagPen As New Pen(Color.FromArgb(28, 36, 60), 1.5F)
                    g.FillRectangle(gTagBrush, gTagRect)
                    g.DrawRectangle(gTagPen, gTagRect.X, gTagRect.Y, gTagRect.Width, gTagRect.Height)
                    g.DrawString("NEW!", tinyFont, navyBrush, gTagRect, centerFmt)
                End Using
            End Using
            If affordableUpgrades > 0 Then
                DrawFgoOrangeBadge(g, _shopButtonRect.Right - 10.0F, _shopButtonRect.Y + 4.0F, affordableUpgrades.ToString(CultureInfo.InvariantCulture), badgeFont, centerFmt)
            End If

            curY += gateH + 18.0F

            ' 5b. 6 Scrollable FGO Hexagonal Singularity / Mode Banners (5 Arenas + Endless Mode)
            For i As Integer = 0 To 5
                Dim isEndlessBanner As Boolean = (i = 5)
                Dim bannerTop As Single = curY + CSng(i) * stageRowStep + 18.0F
                Dim bRect As New RectangleF(listX, bannerTop, bannerW, stageBannerH)
                If bRect.Bottom < _terminalListViewportRect.Y - 26.0F OrElse bRect.Y - 20.0F > _terminalListViewportRect.Bottom Then
                    Continue For
                End If
                _terminalStageBannerRects(i) = bRect

                Dim isActive As Boolean = If(isEndlessBanner, (_playMode = PlayMode.EndlessMode), (_playMode = PlayMode.LevelMode AndAlso _selectedStageIndex = i))
                Dim isHov As Boolean = bRect.Contains(_mousePos)

                ' Header label directly above banner right-ish/top (matching FGO "Lostbelt No.X")
                Dim singHeader As String = If(isEndlessBanner,
                    L("Extra Singularity  [TAB]", "Singularitas Ekstra  [TAB]"),
                    String.Format(CultureInfo.InvariantCulture, "{0} No.{1}", L("Singularity", "Singularitas"), i + 1))
                g.DrawString(singHeader, singularityFont, shadowBrush, bRect.Right - 22.0F, bRect.Y - 16.0F, rightFmt)
                g.DrawString(singHeader, singularityFont, whiteBrush, bRect.Right - 23.0F, bRect.Y - 17.0F, rightFmt)

                Dim artBmp As Bitmap = Nothing
                Dim fallbackBgCol As Color = Color.FromArgb(24, 52, 82)
                Dim crestCol As Color = Color.FromArgb(125, 232, 255)
                Select Case i
                    Case 0, 1
                        artBmp = AssetManager.BannerStageBlueImage
                        fallbackBgCol = Color.FromArgb(16, 62, 88)
                        crestCol = Color.FromArgb(120, 238, 255)
                    Case 2
                        artBmp = AssetManager.BannerStageMagentaImage
                        fallbackBgCol = Color.FromArgb(146, 48, 128)
                        crestCol = Color.FromArgb(255, 198, 245)
                    Case 3
                        artBmp = AssetManager.BannerStageGoldImage
                        fallbackBgCol = Color.FromArgb(72, 44, 24)
                        crestCol = Color.FromArgb(255, 222, 118)
                    Case 4
                        artBmp = If(AssetManager.BannerStageMagentaImage, AssetManager.BannerStageBlueImage)
                        fallbackBgCol = Color.FromArgb(62, 28, 96)
                        crestCol = Color.FromArgb(210, 150, 255)
                    Case Else
                        artBmp = If(AssetManager.BannerStageGoldImage, AssetManager.BannerStageBlueImage)
                        fallbackBgCol = Color.FromArgb(22, 36, 78)
                        crestCol = Color.FromArgb(125, 238, 255)
                End Select

                Using hexPath As GraphicsPath = CreateFgoHexBannerPath(bRect, 20.0F),
                      outerHexPen As New Pen(Color.FromArgb(230, 14, 22, 42), 4.6F),
                      rimHexPen As New Pen(If(isActive, Color.FromArgb(255, 255, 222, 92), If(isHov, Color.White, Color.FromArgb(235, 205, 220, 242))), If(isActive OrElse isHov, 2.8F, 1.8F)),
                      fbBrush As New SolidBrush(fallbackBgCol),
                      vigBrush As New SolidBrush(Color.FromArgb(If(i = 2, 75, 92), 8, 12, 26)),
                      crestPen As New Pen(Color.FromArgb(185, crestCol), 2.0F),
                      crestGlow As New SolidBrush(Color.FromArgb(65, crestCol))

                    Dim clipHex As GraphicsState = g.Save()
                    g.SetClip(hexPath)
                    g.FillPath(fbBrush, hexPath)
                    If artBmp IsNot Nothing Then
                        DrawBitmapCoverCrop(g, artBmp, bRect)
                    End If
                    g.FillRectangle(vigBrush, bRect)

                    ' Decorative FGO Starburst Crest inside banner side
                    Dim emblemX As Single = If(i Mod 2 = 0, bRect.Right - 64.0F, bRect.X + 64.0F)
                    Dim emblemY As Single = bRect.Y + bRect.Height * 0.5F
                    g.FillEllipse(crestGlow, emblemX - 28.0F, emblemY - 28.0F, 56.0F, 56.0F)
                    For angIdx As Integer = 0 To 7
                        Dim a As Single = CSng(angIdx) * (MathF.PI / 4.0F)
                        Dim len As Single = If(angIdx Mod 2 = 0, 26.0F, 16.0F)
                        g.DrawLine(crestPen, emblemX, emblemY, emblemX + MathF.Cos(a) * len, emblemY + MathF.Sin(a) * len)
                    Next
                    g.DrawEllipse(crestPen, emblemX - 18.0F, emblemY - 18.0F, 36.0F, 36.0F)
                    g.Restore(clipHex)

                    g.DrawPath(outerHexPen, hexPath)
                    g.DrawPath(rimHexPen, hexPath)
                End Using

                Dim bTitle As String
                Dim bSub As String
                If isEndlessBanner Then
                    bTitle = L("Endless Singularity", "Singularitas Tak Terbatas")
                    bSub = String.Format(CultureInfo.InvariantCulture, "{0} • {1}: {2:N0}", L("No Time Limit (Boss / 60s)", "Tanpa Batas Waktu (Boss / 60d)"), L("Best Kills", "Kill Terbaik"), _highScore.BestKills)
                Else
                    Dim st As StageTheme = GameKeys.AllStages(i)
                    bTitle = st.Name
                    bSub = GameKeys.GetStageSubtitle(st, isId)
                End If

                Dim subRect As New RectangleF(bRect.X + 28.0F, bRect.Y + 12.0F, bRect.Width - 56.0F, 20.0F)
                Dim titleRect As New RectangleF(bRect.X + 28.0F, bRect.Y + 34.0F, bRect.Width - 56.0F, 36.0F)
                g.DrawString(bSub, bannerSubFont, shadowBrush, New RectangleF(subRect.X + 1.5F, subRect.Y + 1.5F, subRect.Width, subRect.Height), centerFmt)
                g.DrawString(bSub, bannerSubFont, whiteBrush, subRect, centerFmt)
                g.DrawString(bTitle, bannerTitleFont, shadowBrush, New RectangleF(titleRect.X + 2.0F, titleRect.Y + 2.0F, titleRect.Width, titleRect.Height), centerFmt)
                g.DrawString(bTitle, bannerTitleFont, If(isActive, goldBrush, whiteBrush), titleRect, centerFmt)

                ' -CLEAR- plaque at bottom-left when Level Mode stage was cleared at least once
                If Not isEndlessBanner AndAlso _highScore.HighestLevelCleared >= 1 Then
                    Dim clrRect As New RectangleF(bRect.X + 12.0F, bRect.Bottom - 14.0F, 72.0F, 18.0F)
                    Using clrGrad As New LinearGradientBrush(clrRect, Color.FromArgb(245, 240, 248, 255), Color.FromArgb(245, 175, 204, 236), LinearGradientMode.Vertical),
                          clrPen As New Pen(Color.FromArgb(230, 32, 62, 118), 1.5F)
                        g.FillRectangle(clrGrad, clrRect)
                        g.DrawRectangle(clrPen, clrRect.X, clrRect.Y, clrRect.Width, clrRect.Height)
                        g.DrawString("-CLEAR-", tinyFont, navyBrush, clrRect, centerFmt)
                    End Using
                End If

                ' Active NEXT ▼ golden indicator or orange badge
                Dim badgeStr As String = If(isEndlessBanner, "∞", _selectedGameLevel.ToString(CultureInfo.InvariantCulture))
                DrawFgoOrangeBadge(g, bRect.Right - 14.0F, bRect.Y + 4.0F, badgeStr, badgeFont, centerFmt)
                If isActive Then
                    Dim nextRect As New RectangleF(bRect.Right - 96.0F, bRect.Y - 12.0F, 64.0F, 20.0F)
                    Using nextBg As New SolidBrush(Color.FromArgb(255, 224, 62)),
                          nextPen As New Pen(Color.FromArgb(24, 34, 58), 1.5F)
                        g.FillRectangle(nextBg, nextRect)
                        g.DrawRectangle(nextPen, nextRect.X, nextRect.Y, nextRect.Width, nextRect.Height)
                        g.DrawString("NEXT ▼", tinyFont, navyBrush, nextRect, centerFmt)
                    End Using
                End If

                ' Compact Level [ - LV.N + ] tag on the left of the active Level Mode banner
                If Not isEndlessBanner AndAlso _playMode = PlayMode.LevelMode AndAlso _selectedStageIndex = i Then
                    Dim lvTagRect As New RectangleF(bRect.X - 18.0F, bRect.Y + 6.0F, 56.0F, 48.0F)
                    Using lvTagGrad As New LinearGradientBrush(lvTagRect, Color.FromArgb(250, 252, 254, 255), Color.FromArgb(250, 206, 218, 238), LinearGradientMode.Vertical),
                          lvTagPen As New Pen(Color.FromArgb(230, 38, 62, 112), 1.6F)
                        g.FillRectangle(lvTagGrad, lvTagRect)
                        g.DrawRectangle(lvTagPen, lvTagRect.X, lvTagRect.Y, lvTagRect.Width, lvTagRect.Height)
                        g.DrawString(String.Format(CultureInfo.InvariantCulture, "LV.{0}", _selectedGameLevel), tinyFont, navyBrush, New RectangleF(lvTagRect.X, lvTagRect.Y + 3.0F, lvTagRect.Width, 16.0F), centerFmt)
                    End Using
                    _levelPrevRect = New RectangleF(lvTagRect.X + 4.0F, lvTagRect.Y + 22.0F, 22.0F, 22.0F)
                    _levelNextRect = New RectangleF(lvTagRect.X + 30.0F, lvTagRect.Y + 22.0F, 22.0F, 22.0F)
                    DrawInteractiveButton(g, _levelPrevRect, "-", Color.FromArgb(34, 72, 134), tinyFont, centerFmt)
                    DrawInteractiveButton(g, _levelNextRect, "+", Color.FromArgb(34, 72, 134), tinyFont, centerFmt)
                End If
            Next

            g.Restore(clipList)

            ' 5c. Right-Edge FGO Vertical Scrollbar
            _terminalScrollbarRect = New RectangleF(_terminalListViewportRect.Right + 4.0F, _terminalListViewportRect.Y + 8.0F, 12.0F, _terminalListViewportRect.Height - 16.0F)
            Using sbTrack As New SolidBrush(Color.FromArgb(145, 16, 32, 64)),
                  sbThumbGrad As New LinearGradientBrush(_terminalScrollbarRect, Color.FromArgb(250, 252, 254, 255), Color.FromArgb(245, 185, 208, 238), LinearGradientMode.Horizontal),
                  sbBorder As New Pen(Color.FromArgb(220, 42, 74, 128), 1.4F)
                g.FillRectangle(sbTrack, _terminalScrollbarRect.X + 3.0F, _terminalScrollbarRect.Y, 6.0F, _terminalScrollbarRect.Height)
                Dim thumbH As Single = If(_terminalScrollMax > 0.0F, Math.Max(46.0F, _terminalScrollbarRect.Height * (_terminalListViewportRect.Height / totalContentH)), _terminalScrollbarRect.Height)
                Dim scrollFrac As Single = If(_terminalScrollMax > 0.0F, _terminalScrollOffset / _terminalScrollMax, 0.0F)
                Dim thumbY As Single = _terminalScrollbarRect.Y + scrollFrac * Math.Max(0.0F, _terminalScrollbarRect.Height - thumbH)
                Dim thumbRect As New RectangleF(_terminalScrollbarRect.X, thumbY, _terminalScrollbarRect.Width, thumbH)
                g.FillRectangle(sbThumbGrad, thumbRect)
                g.DrawRectangle(sbBorder, thumbRect.X, thumbRect.Y, thumbRect.Width, thumbRect.Height)
            End Using

            ' 6. Bottom-Right Glowing Cyan FGO MENU & SORTIE Dock
            Dim dockRect As New RectangleF(w - 374.0F, h - 76.0F, 354.0F, 64.0F)
            Using dockGrad As New LinearGradientBrush(dockRect, Color.FromArgb(190, 48, 168, 245), Color.FromArgb(210, 18, 92, 198), LinearGradientMode.Vertical),
                  dockGlowPen As New Pen(Color.FromArgb(220, 138, 234, 255), 2.2F)
                Using dockPath As GraphicsPath = CreateRoundedPillPath(dockRect, 12.0F)
                    g.FillPath(dockGrad, dockPath)
                    g.DrawPath(dockGlowPen, dockPath)
                End Using
            End Using

            _terminalServantBtnRect = New RectangleF(dockRect.X + 10.0F, dockRect.Y + 7.0F, 158.0F, 50.0F)
            _startButtonRect = New RectangleF(dockRect.X + 178.0F, dockRect.Y + 7.0F, 166.0F, 50.0F)
            Dim pairBtnSub As String = String.Format(CultureInfo.InvariantCulture, "{0} + {1} [C]",
                TruncateLabel(GameKeys.GetPairMasterDisplayName(activePair, _highScore.MasterGender).Split(" "c)(0), 9),
                TruncateLabel(activePair.ServantName.Split(" "c)(0), 9))
            DrawFgoMetallicPill(g, _terminalServantBtnRect, L("DUO [C]", "TIM [C]"), pairBtnSub, False, dockTitleFont, dockSubFont, centerFmt)
            Dim sortieSub As String = If(_playMode = PlayMode.EndlessMode, L("ENDLESS  [ENTER]", "TAK TERBATAS  [ENTER]"), String.Format(CultureInfo.InvariantCulture, "LV.{0}  [ENTER]", _selectedGameLevel))
            DrawFgoMetallicPill(g, _startButtonRect, L("SORTIE", "MULAI"), sortieSub, True, dockTitleFont, dockSubFont, centerFmt)
        End Using
    End Sub

    Private Sub DrawHelpModal(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)
        Dim panelW As Single = Math.Min(580.0F, w - 48.0F)
        Dim panelH As Single = 418.0F
        Dim panelRect As New RectangleF((w - panelW) * 0.5F, (h - panelH) * 0.5F, panelW, panelH)

        Using dimBrush As New SolidBrush(Color.FromArgb(165, 6, 12, 24)),
              panelGrad As New LinearGradientBrush(panelRect, Color.FromArgb(246, 22, 60, 118), Color.FromArgb(248, 12, 28, 62), LinearGradientMode.Vertical),
              borderPen As New Pen(Color.FromArgb(245, 236, 198, 76), 2.4F),
              titleFont As New Font("Segoe UI", 15.5F, FontStyle.Bold),
              rowFont As New Font("Segoe UI", 9.4F, FontStyle.Bold),
              descFont As New Font("Segoe UI", 9.0F, FontStyle.Regular),
              btnFont As New Font("Segoe UI", 10.0F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 222, 86)),
              cyanBrush As New SolidBrush(Color.FromArgb(145, 232, 255)),
              whiteBrush As New SolidBrush(Color.White),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(dimBrush, ClientRectangle)
            g.FillRectangle(panelGrad, panelRect)
            g.DrawRectangle(borderPen, panelRect.X, panelRect.Y, panelRect.Width, panelRect.Height)
            g.DrawString(L("CONTROLS GUIDE  •  TERMINAL HELP", "PANDUAN KONTROL  •  BANTUAN TERMINAL"), titleFont, goldBrush, New RectangleF(panelRect.X, panelRect.Y + 14.0F, panelRect.Width, 34.0F), centerFmt)

            Dim lines As (String, String)() = {
                (L("WASD / Arrows", "WASD / Panah"), L("Move your Servant (auto-attacks nearby enemies)", "Gerakkan Servant di arena (otomatis menyerang musuh)")),
                ("SPACE", L("Quick Dash toward movement direction (brief i-frames)", "Dash cepat ke arah gerak (kebal sesaat saat melesat)")),
                (L("E / Right Click", "E / Klik Kanan"), L("Unleash Noble Phantasm when NP Gauge hits 100%", "Aktifkan Noble Phantasm saat NP Gauge penuh 100%")),
                ("1 / 2 / 3 (Level Up)", L("Pick weapon/passive upgrade; [S] Shuffle, [X] Skip", "Pilih upgrade senjata/pasif; [S] Shuffle, [X] Skip")),
                (L("H  (Main Menu)", "H  (Menu Utama)"), L("Open Chaldea QP Shop for permanent upgrades", "Buka Toko QP Chaldea untuk upgrade permanen")),
                ("P  (Main Menu)", L("Open Master Profile & switch Master Gender", "Buka Profil Master & ubah Gender Master")),
                ("J / G  (Main Menu)", L("Open Master Missions / Spirit Origin Codex", "Buka Misi Master / Spirit Origin Codex")),
                ("C / Tab / Q & E", L("Open Servant Select / Switch Mode / Switch Stage", "Buka Pilih Servant / Ganti Mode / Ganti Arena")),
                ("P / Esc | L | U | F11", L("Pause | Language EN/ID | Mute | Fullscreen", "Jeda | Bahasa EN/ID | Bisu | Layar Penuh"))
            }

            Dim ly As Single = panelRect.Y + 62.0F
            For Each pair As (String, String) In lines
                g.DrawString(pair.Item1, rowFont, cyanBrush, panelRect.X + 24.0F, ly)
                g.DrawString(pair.Item2, descFont, whiteBrush, panelRect.X + 180.0F, ly)
                ly += 32.0F
            Next

            _terminalHelpCloseRect = New RectangleF(w * 0.5F - 88.0F, panelRect.Bottom - 54.0F, 176.0F, 36.0F)
            DrawBeveledSilverButton(g, _terminalHelpCloseRect, L("CLOSE  [ESC]", "TUTUP  [ESC]"), True, btnFont, centerFmt)
        End Using
    End Sub

    Private Sub DrawPlayerSelectScreen(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        Dim pair As MasterServantPairSpec = GetPreviewPair()
        Dim isUnlocked As Boolean = ScoreManager.IsPairUnlocked(_highScore, pair)
        Dim canAfford As Boolean = (_highScore.TotalQP >= pair.UnlockCostQP)
        Dim stage As StageTheme = GetCurrentStage()
        Dim isId As Boolean = IsIndonesian()
        Dim unlockedCount As Integer = ScoreManager.GetUnlockedPairCount(_highScore)
        Dim totalPairs As Integer = GameKeys.AllMasterServantPairs.Length

        Using screenTitleFont As New Font("Segoe UI", 14.0F, FontStyle.Bold),
              subHeaderFont As New Font("Segoe UI", 7.4F, FontStyle.Bold),
              tabPillFont As New Font("Segoe UI", 9.6F, FontStyle.Bold),
              nameFont As New Font("Segoe UI", 11.0F, FontStyle.Bold),
              hpFont As New Font("Segoe UI", 12.0F, FontStyle.Bold),
              statFont As New Font("Segoe UI", 8.2F, FontStyle.Bold),
              rankFont As New Font("Segoe UI", 10.5F, FontStyle.Bold),
              dividerFont As New Font("Segoe UI", 8.0F, FontStyle.Bold),
              smallFont As New Font("Segoe UI", 7.4F, FontStyle.Bold),
              tinyFont As New Font("Segoe UI", 6.5F, FontStyle.Regular),
              descFont As New Font("Segoe UI", 8.0F, FontStyle.Regular),
              btnFont As New Font("Segoe UI", 10.2F, FontStyle.Bold),
              chevronFont As New Font("Segoe UI", 24.0F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 222, 86)),
              navyBrush As New SolidBrush(Color.FromArgb(16, 36, 78)),
              cyanBrush As New SolidBrush(Color.FromArgb(128, 228, 255)),
              greenBrush As New SolidBrush(Color.FromArgb(98, 232, 150)),
              crimsonBrush As New SolidBrush(Color.FromArgb(255, 118, 128)),
              whiteBrush As New SolidBrush(Color.White),
              mutedBrush As New SolidBrush(Color.FromArgb(192, 212, 236)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              leftFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center},
              rightFmt As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center},
              descFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Near}

            ' 1. Top Silver-Blue Glossy Header Bar
            Dim headerH As Single = 50.0F
            Dim headerRect As New RectangleF(0.0F, 0.0F, w, headerH)
            Using headerGrad As New LinearGradientBrush(headerRect, Color.FromArgb(236, 232, 240, 252), Color.FromArgb(215, 165, 195, 232), LinearGradientMode.Horizontal),
                  headerBorder As New Pen(Color.FromArgb(225, 48, 86, 148), 2.0F)
                g.FillRectangle(headerGrad, headerRect)
                g.DrawLine(headerBorder, 0.0F, headerH, w, headerH)
            End Using

            _playerSelectBackRect = New RectangleF(16.0F, 9.0F, 128.0F, 32.0F)
            DrawFgoMetallicPill(g, _playerSelectBackRect, L("◀ BACK  [ESC]", "◀ KEMBALI  [ESC]"), "", False, smallFont, smallFont, centerFmt)

            Dim modeSummary As String = If(_playMode = PlayMode.EndlessMode,
                String.Format(CultureInfo.InvariantCulture, "{0} • {1} • {2:N0} QP", L("ENDLESS", "TAK TERBATAS"), stage.Name, _highScore.TotalQP),
                String.Format(CultureInfo.InvariantCulture, "LV.{0} ({1:0.00}x) • {2} • {3:N0} QP", _selectedGameLevel, GetDifficultyHpMultiplier(), stage.Name, _highScore.TotalQP))
            g.DrawString(modeSummary, statFont, navyBrush, 156.0F, 17.0F)

            Dim psTitleRect As New RectangleF(w - 392.0F, 3.0F, 278.0F, 26.0F)
            g.DrawString(L("MASTER & SERVANT SELECT", "PILIH MASTER & SERVANT"), screenTitleFont, navyBrush, New RectangleF(psTitleRect.X + 1.5F, psTitleRect.Y + 1.5F, psTitleRect.Width, psTitleRect.Height), rightFmt)
            g.DrawString(L("MASTER & SERVANT SELECT", "PILIH MASTER & SERVANT"), screenTitleFont, whiteBrush, psTitleRect, rightFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0}: {1}/{2}  {3}", L("DUOS UNLOCKED", "PASANGAN TERBUKA"), unlockedCount, totalPairs, L("• PICK [1-8]", "• PILIH [1-8]")),
                subHeaderFont, navyBrush, New RectangleF(w - 392.0F, 30.0F, 278.0F, 16.0F), rightFmt)
            DrawLanguageButton(g, New RectangleF(w - 102.0F, 6.0F, 46.0F, 38.0F))
            DrawMuteButton(g, New RectangleF(w - 50.0F, 6.0F, 38.0F, 38.0F))

            ' 2. Upper-Center Large Riyo Master + Servant Showcase
            Dim playerX As Single = w * 0.5F - 64.0F
            Dim partnerX As Single = w * 0.5F + 64.0F
            Dim footY As Single = 172.0F

            Using pairShadow As New SolidBrush(Color.FromArgb(105, 4, 10, 18))
                g.FillEllipse(pairShadow, playerX - 42.0F, footY - 6.0F, 84.0F, 16.0F)
                g.FillEllipse(pairShadow, partnerX - 38.0F, footY - 6.0F, 76.0F, 15.0F)
            End Using

            Dim menuPlayerVar As SpriteVariant = If(AssetManager.PlayerMenuVariant, AssetManager.PlayerVariant)
            Dim menuPartnerVar As SpriteVariant = If(AssetManager.PartnerMenuVariant, AssetManager.PartnerVariant)
            DrawSmoothIdleChibi(g, menuPlayerVar, playerX, footY, 108.0F, False, _menuAnimTime * 2.6F, True)
            DrawSmoothIdleChibi(g, menuPartnerVar, partnerX, footY, 96.0F, True, _menuAnimTime * 2.6F + 1.5F, False)

            _playerPrevRect = RectangleF.Empty
            _playerNextRect = RectangleF.Empty
            _partnerPrevRect = RectangleF.Empty
            _partnerNextRect = RectangleF.Empty
            _randomSpriteRect = RectangleF.Empty
            _pairUnlockBtnRect = RectangleF.Empty

            If pair.UsesGenderToggle Then
                _playerSelectProfileRect = New RectangleF(playerX - 178.0F, 128.0F, 126.0F, 30.0F)
                DrawInteractiveButton(g, _playerSelectProfileRect, L("GENDER / PROFILE [P]", "GENDER / PROFIL [P]"), Color.FromArgb(32, 82, 138), tinyFont, centerFmt)
            Else
                _playerSelectProfileRect = RectangleF.Empty
            End If

            Dim bondText As String = If(isUnlocked,
                String.Format(CultureInfo.InvariantCulture, "[{0}]  {1}  +  {2}", pair.FactionTag, GameKeys.GetPairMasterDisplayName(pair, _highScore.MasterGender), pair.ServantName),
                String.Format(CultureInfo.InvariantCulture, "LOCKED  •  [{0}]  {1}  +  {2}", pair.FactionTag, pair.MasterName, pair.ServantName))
            Dim bondRect As New RectangleF(w * 0.5F - 205.0F, 180.0F, 410.0F, 24.0F)
            Using bondBg As New SolidBrush(If(isUnlocked, Color.FromArgb(210, 18, 28, 52), Color.FromArgb(225, 48, 18, 28))),
                  bondPen As New Pen(If(isUnlocked, pair.AccentColor, Color.FromArgb(220, 255, 108, 118)), 1.3F)
                g.FillRectangle(bondBg, bondRect)
                g.DrawRectangle(bondPen, bondRect.X, bondRect.Y, bondRect.Width, bondRect.Height)
                g.DrawString(bondText.ToUpperInvariant(), smallFont, If(isUnlocked, goldBrush, crimsonBrush), bondRect, centerFmt)
            End Using

            If Not AssetManager.HasMasterCustomSprite OrElse Not AssetManager.HasServantCustomSprite Then
                Dim mStem As String = If(pair.MasterFileCandidates.Length > 0, pair.MasterFileCandidates(0), "Master")
                Dim sStem As String = If(pair.ServantFileCandidates.Length > 0, pair.ServantFileCandidates(0), "Servant")
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "PNG Slot: Assets\Playable\{0}.png + {1}.png", mStem, sStem),
                    tinyFont, mutedBrush, New RectangleF(partnerX + 62.0F, 128.0F, 220.0F, 34.0F), leftFmt)
            End If

            ' 3. Middle Twin Dark-Navy Parameter Boxes (MASTER & SERVANT)
            Dim pairAreaW As Single = Math.Clamp(w * 0.84F, 780.0F, 960.0F)
            Dim boxGap As Single = 18.0F
            Dim boxW As Single = (pairAreaW - boxGap) * 0.5F
            Dim boxH As Single = 264.0F
            Dim leftBoxX As Single = (w - pairAreaW) * 0.5F
            Dim rightBoxX As Single = leftBoxX + boxW + boxGap
            Dim boxY As Single = 216.0F

            Dim leftBoxRect As New RectangleF(leftBoxX, boxY, boxW, boxH)
            Dim rightBoxRect As New RectangleF(rightBoxX, boxY, boxW, boxH)

            Using boxBg As New SolidBrush(Color.FromArgb(232, 10, 18, 34)),
                  boxBorder As New Pen(Color.FromArgb(220, 164, 210, 242), 1.8F),
                  slotBg As New SolidBrush(Color.FromArgb(240, 18, 28, 48)),
                  slotBorder As New Pen(Color.FromArgb(220, 145, 205, 245), 1.5F),
                  goldBorder As New Pen(Color.FromArgb(250, 232, 186, 72), 2.2F),
                  divPen As New Pen(Color.FromArgb(125, 165, 210, 245), 1.2F)

                ' -- Left Box: MASTER + UNLOCK / PAIR PASSIVES --
                g.FillRectangle(boxBg, leftBoxRect)
                g.DrawRectangle(boxBorder, leftBoxRect.X, leftBoxRect.Y, leftBoxRect.Width, leftBoxRect.Height)
                Dim mPill As New RectangleF(leftBoxRect.X + leftBoxRect.Width * 0.5F - 68.0F, leftBoxRect.Y - 13.0F, 136.0F, 26.0F)
                DrawBeveledHeaderPill(g, mPill, "MASTER", tabPillFont, centerFmt)

                Dim pIconRect As New RectangleF(leftBoxRect.X + 16.0F, leftBoxRect.Y + 20.0F, 48.0F, 48.0F)
                g.FillRectangle(slotBg, pIconRect)
                If menuPlayerVar IsNot Nothing Then
                    AssetManager.DrawSpriteVariant(g, menuPlayerVar, pIconRect.X + 24.0F, pIconRect.Y + 25.0F, 42.0F, False)
                Else
                    DrawFallbackPlayerChibi(g, pIconRect.X + 24.0F, pIconRect.Y + 27.0F, False, 0.0F)
                End If
                g.DrawRectangle(slotBorder, pIconRect.X, pIconRect.Y, pIconRect.Width, pIconRect.Height)

                Dim calcMaxHp As Integer = Math.Max(60, 100 + pair.MaxHpBonus + (_highScore.MetaHpLevel * 15))
                Dim calcGuts As Integer = 1 + _highScore.MetaGutsLevel + pair.ExtraGutsBonus
                Dim calcSpdRatio As Single = (1.0F + pair.SpeedBonus + CSng(_highScore.MetaSpdLevel) * 0.06F) / 1.55F
                Dim calcMagRatio As Single = (125.0F + pair.MagnetBonus + CSng(_highScore.MetaMagLevel) * 20.0F) / 260.0F

                Dim mDispName As String = GameKeys.GetPairMasterDisplayName(pair, _highScore.MasterGender)
                g.DrawString(TruncateLabel(mDispName, 24), nameFont, whiteBrush, pIconRect.Right + 12.0F, leftBoxRect.Y + 18.0F)
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "HP {0}  •  GUTS x{1}  •  [{2}]", calcMaxHp, calcGuts, pair.FactionTag),
                    statFont, goldBrush, pIconRect.Right + 12.0F, leftBoxRect.Y + 44.0F)

                Dim statW As Single = leftBoxRect.Width - 32.0F
                DrawFgoStatBar(g, leftBoxRect.X + 16.0F, leftBoxRect.Y + 76.0F, statW, "HP / DEF", CSng(calcMaxHp) / 195.0F, ComputeStatRank(CSng(calcMaxHp) / 195.0F), statFont, rankFont)
                DrawFgoStatBar(g, leftBoxRect.X + 16.0F, leftBoxRect.Y + 99.0F, statW, "AGILITY", calcSpdRatio, ComputeStatRank(calcSpdRatio), statFont, rankFont)
                DrawFgoStatBar(g, leftBoxRect.X + 16.0F, leftBoxRect.Y + 122.0F, statW, "MAGNET", calcMagRatio, ComputeStatRank(calcMagRatio), statFont, rankFont)

                g.DrawLine(divPen, leftBoxRect.X + 16.0F, leftBoxRect.Y + 153.0F, leftBoxRect.Right - 16.0F, leftBoxRect.Y + 153.0F)
                g.DrawString(If(isUnlocked, L("PAIR TRAIT & PASSIVES", "SIFAT & PASIF PASANGAN"), L("UNLOCK REQUIREMENT", "SYARAT BUKA PASANGAN")),
                    dividerFont, If(isUnlocked, cyanBrush, crimsonBrush), New RectangleF(leftBoxRect.X + 16.0F, leftBoxRect.Y + 156.0F, statW, 18.0F), centerFmt)

                g.DrawString(GameKeys.GetPairTitle(pair, isId), nameFont, goldBrush, New RectangleF(leftBoxRect.X + 16.0F, leftBoxRect.Y + 177.0F, statW, 20.0F), centerFmt)
                g.DrawString(GameKeys.GetPairPassiveSummary(pair, isId), statFont, whiteBrush, New RectangleF(leftBoxRect.X + 16.0F, leftBoxRect.Y + 199.0F, statW, 20.0F), centerFmt)

                If isUnlocked Then
                    Dim readyRect As New RectangleF(leftBoxRect.X + 24.0F, leftBoxRect.Bottom - 36.0F, statW - 16.0F, 24.0F)
                    Using rBg As New SolidBrush(Color.FromArgb(190, 24, 72, 48)),
                          rPen As New Pen(Color.FromArgb(200, 98, 232, 150), 1.2F)
                        g.FillRectangle(rBg, readyRect)
                        g.DrawRectangle(rPen, readyRect.X, readyRect.Y, readyRect.Width, readyRect.Height)
                        g.DrawString(L("★ UNLOCKED & READY FOR SORTIE", "★ TERBUKA & SIAP BERTARUNG"), smallFont, greenBrush, readyRect, centerFmt)
                    End Using
                Else
                    _pairUnlockBtnRect = New RectangleF(leftBoxRect.X + 24.0F, leftBoxRect.Bottom - 40.0F, statW - 16.0F, 30.0F)
                    Dim btnCol As Color = If(canAfford, Color.FromArgb(196, 138, 24), Color.FromArgb(62, 68, 86))
                    Dim unlockLabel As String = String.Format(CultureInfo.InvariantCulture, "{0}  ({1:N0} QP)  [B]", L("UNLOCK NOW", "BUKA SEKARANG"), pair.UnlockCostQP)
                    DrawInteractiveButton(g, _pairUnlockBtnRect, unlockLabel, btnCol, smallFont, centerFmt)
                    g.DrawString(GameKeys.GetPairUnlockDesc(pair, isId), tinyFont, mutedBrush, New RectangleF(leftBoxRect.X + 16.0F, leftBoxRect.Y + 216.0F, statW, 14.0F), centerFmt)
                End If

                ' -- Right Box: SERVANT, STARTER WEAPONS & NOBLE PHANTASM --
                g.FillRectangle(boxBg, rightBoxRect)
                g.DrawRectangle(boxBorder, rightBoxRect.X, rightBoxRect.Y, rightBoxRect.Width, rightBoxRect.Height)
                Dim sPill As New RectangleF(rightBoxRect.X + rightBoxRect.Width * 0.5F - 68.0F, rightBoxRect.Y - 13.0F, 136.0F, 26.0F)
                DrawBeveledHeaderPill(g, sPill, "SERVANT", tabPillFont, centerFmt)

                Dim ptIconRect As New RectangleF(rightBoxRect.X + 16.0F, rightBoxRect.Y + 20.0F, 48.0F, 48.0F)
                g.FillRectangle(slotBg, ptIconRect)
                If menuPartnerVar IsNot Nothing Then
                    AssetManager.DrawSpriteVariant(g, menuPartnerVar, ptIconRect.X + 24.0F, ptIconRect.Y + 25.0F, 40.0F, True)
                Else
                    DrawFallbackPartnerChibi(g, ptIconRect.X + 24.0F, ptIconRect.Y + 27.0F, True)
                End If
                g.DrawRectangle(slotBorder, ptIconRect.X, ptIconRect.Y, ptIconRect.Width, ptIconRect.Height)

                g.DrawString(TruncateLabel(pair.ServantName, 22), nameFont, whiteBrush, ptIconRect.Right + 12.0F, rightBoxRect.Y + 18.0F)
                Using clsBrush As New SolidBrush(pair.AccentColor)
                    g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0} ({1})  •  {2}", pair.ClassName, pair.ClassShortCode, L("Partner", "Partner")),
                        smallFont, clsBrush, ptIconRect.Right + 12.0F, rightBoxRect.Y + 44.0F)
                End Using

                Dim calcAtkRatio As Single = (1.0F + pair.DamageBonus + CSng(_highScore.MetaAtkLevel) * 0.08F) / 1.80F
                Dim calcNpRatio As Single = (pair.NpGainMult + CSng(_highScore.MetaNpLevel) * 0.12F) / 2.05F
                Dim calcCritCdRatio As Single = (0.28F + pair.CritChance * 2.0F + Math.Max(0.0F, -pair.CooldownBonus) * 1.6F)
                DrawFgoStatBar(g, rightBoxRect.X + 16.0F, rightBoxRect.Y + 76.0F, statW, "ATK POW", calcAtkRatio, ComputeStatRank(calcAtkRatio), statFont, rankFont)
                DrawFgoStatBar(g, rightBoxRect.X + 16.0F, rightBoxRect.Y + 99.0F, statW, "NP GAIN", calcNpRatio, ComputeStatRank(calcNpRatio), statFont, rankFont)
                DrawFgoStatBar(g, rightBoxRect.X + 16.0F, rightBoxRect.Y + 122.0F, statW, "CRIT / CD", calcCritCdRatio, ComputeStatRank(calcCritCdRatio), statFont, rankFont)

                g.DrawLine(divPen, rightBoxRect.X + 16.0F, rightBoxRect.Y + 153.0F, rightBoxRect.Right - 16.0F, rightBoxRect.Y + 153.0F)
                g.DrawString(L("STARTER WEAPONS & NOBLE PHANTASM", "SENJATA AWAL & NOBLE PHANTASM"), dividerFont, goldBrush, New RectangleF(rightBoxRect.X + 16.0F, rightBoxRect.Y + 156.0F, statW, 18.0F), centerFmt)

                Dim wIcon1 As New RectangleF(rightBoxRect.X + 16.0F, rightBoxRect.Y + 180.0F, 44.0F, 44.0F)
                Dim wIcon2 As New RectangleF(wIcon1.Right + 8.0F, rightBoxRect.Y + 180.0F, 44.0F, 44.0F)
                Using wTint As New SolidBrush(Color.FromArgb(68, pair.AccentColor))
                    g.FillRectangle(slotBg, wIcon1)
                    g.FillRectangle(wTint, wIcon1)
                    g.DrawRectangle(goldBorder, wIcon1.X, wIcon1.Y, wIcon1.Width, wIcon1.Height)
                    DrawItemIcon(g, pair.PrimaryWeaponKey, wIcon1, GameKeys.GetItemShortCode(pair.PrimaryWeaponKey), smallFont, centerFmt, False)

                    g.FillRectangle(slotBg, wIcon2)
                    g.FillRectangle(wTint, wIcon2)
                    g.DrawRectangle(slotBorder, wIcon2.X, wIcon2.Y, wIcon2.Width, wIcon2.Height)
                    DrawItemIcon(g, pair.SecondaryWeaponKey, wIcon2, GameKeys.GetItemShortCode(pair.SecondaryWeaponKey), smallFont, centerFmt, False)
                End Using
                g.DrawString(pair.PrimaryWeaponKey & " + " & pair.SecondaryWeaponKey, smallFont, cyanBrush,
                    New RectangleF(rightBoxRect.X + 16.0F, rightBoxRect.Bottom - 28.0F, 195.0F, 18.0F), leftFmt)

                Dim npInfoX As Single = wIcon2.Right + 12.0F
                Dim npInfoW As Single = rightBoxRect.Right - npInfoX - 14.0F
                g.DrawString(TruncateLabel(pair.NpTitle, 32), smallFont, goldBrush, npInfoX, rightBoxRect.Y + 179.0F)
                g.DrawString(GameKeys.GetPairNpEffect(pair, isId), descFont, whiteBrush, New RectangleF(npInfoX, rightBoxRect.Y + 197.0F, npInfoW, 56.0F), descFmt)
            End Using

            ' 4. Bottom Silver-Lined Horizontal Carousel Strip (8 Master+Servant Pair Cards)
            Dim stripY As Single = Math.Max(492.0F, h - 186.0F)
            Dim stripH As Single = 96.0F
            Dim stripW As Single = pairAreaW
            Dim stripX As Single = leftBoxX
            Dim stripRect As New RectangleF(stripX, stripY, stripW, stripH)

            Using stripBg As New SolidBrush(Color.FromArgb(145, 6, 16, 28)),
                  stripLinePen As New Pen(Color.FromArgb(225, 226, 238, 250), 2.2F)
                g.FillRectangle(stripBg, stripRect)
                g.DrawLine(stripLinePen, stripRect.X, stripRect.Y, stripRect.Right, stripRect.Y)
                g.DrawLine(stripLinePen, stripRect.X, stripRect.Bottom, stripRect.Right, stripRect.Bottom)
            End Using

            _carouselPrevRect = New RectangleF(stripRect.X + 6.0F, stripRect.Y + 18.0F, 34.0F, 56.0F)
            _carouselNextRect = New RectangleF(stripRect.Right - 40.0F, stripRect.Y + 18.0F, 34.0F, 56.0F)
            g.DrawString("«", chevronFont, If(_carouselPrevRect.Contains(_mousePos), goldBrush, whiteBrush), _carouselPrevRect, centerFmt)
            g.DrawString("»", chevronFont, If(_carouselNextRect.Contains(_mousePos), goldBrush, whiteBrush), _carouselNextRect, centerFmt)

            Dim itemGap As Single = 6.0F
            Dim itemAreaW As Single = stripW - 88.0F
            Dim itemW As Single = (itemAreaW - itemGap * CSng(Math.Max(1, totalPairs - 1))) / CSng(Math.Max(1, totalPairs))
            Dim itemStartX As Single = stripX + 44.0F
            Dim prevInterpStrip As InterpolationMode = g.InterpolationMode
            g.InterpolationMode = InterpolationMode.HighQualityBilinear

            For i As Integer = 0 To totalPairs - 1
                Dim sp As MasterServantPairSpec = GameKeys.AllMasterServantPairs(i)
                Dim cardUnlocked As Boolean = ScoreManager.IsPairUnlocked(_highScore, sp)
                Dim isPreviewed As Boolean = (i = _previewPairIndex)
                Dim isActiveSelected As Boolean = (i = _selectedPairIndex)
                Dim pad As Single = If(isPreviewed, -3.0F, 3.0F)
                Dim pRect As New RectangleF(itemStartX + CSng(i) * (itemW + itemGap), stripY + 9.0F + pad, itemW, stripH - 18.0F - pad * 2.0F)
                _pairCardRects(i) = pRect
                Dim isHov As Boolean = pRect.Contains(_mousePos)

                Using pBg As New SolidBrush(If(isPreviewed, Color.FromArgb(240, 32, 62, 98), If(isHov, Color.FromArgb(228, 22, 42, 68), If(cardUnlocked, Color.FromArgb(215, 14, 24, 42), Color.FromArgb(215, 28, 16, 24))))),
                      pBorder As New Pen(If(isPreviewed, Color.FromArgb(255, 255, 224, 96), If(isHov, sp.AccentColor, If(cardUnlocked, Color.FromArgb(145, 140, 175, 210), Color.FromArgb(145, 160, 82, 96)))), If(isPreviewed, 2.6F, 1.3F))
                    g.FillRectangle(pBg, pRect)
                    g.DrawRectangle(pBorder, pRect.X, pRect.Y, pRect.Width, pRect.Height)

                    Dim mPrev As Bitmap = AssetManager.GetPlayableMiniPreview(If(sp.UsesGenderToggle, New String() {If(String.Equals(_highScore.MasterGender, "Male", StringComparison.OrdinalIgnoreCase), "Gudao", "Gudako")}, sp.MasterFileCandidates), 64)
                    Dim sPrev As Bitmap = AssetManager.GetPlayableMiniPreview(sp.ServantFileCandidates, 64)
                    Dim thumbY As Single = pRect.Y + 26.0F
                    If mPrev IsNot Nothing Then
                        AssetManager.DrawSpriteCentered(g, mPrev, pRect.X + pRect.Width * 0.36F, thumbY, 34.0F, False, False, If(cardUnlocked, 1.0F, 0.55F))
                    End If
                    If sPrev IsNot Nothing Then
                        AssetManager.DrawSpriteCentered(g, sPrev, pRect.X + pRect.Width * 0.66F, thumbY, 32.0F, True, False, If(cardUnlocked, 1.0F, 0.55F))
                    End If

                    Dim mTag As String = GameKeys.GetPairMasterDisplayName(sp, _highScore.MasterGender).Split(" "c)(0)
                    g.DrawString(String.Format(CultureInfo.InvariantCulture, "[{0}] {1}", i + 1, sp.FactionTag), tinyFont, If(isPreviewed, goldBrush, cyanBrush),
                        New RectangleF(pRect.X + 2.0F, pRect.Y + 1.0F, pRect.Width - 4.0F, 12.0F), centerFmt)
                    g.DrawString(TruncateLabel(mTag & "+" & sp.ServantName.Split(" "c)(0), 13), tinyFont, If(cardUnlocked, whiteBrush, mutedBrush),
                        New RectangleF(pRect.X + 2.0F, pRect.Bottom - 26.0F, pRect.Width - 4.0F, 13.0F), centerFmt)
                    Dim statusStr As String = If(isActiveSelected, L("★ ACTIVE", "★ AKTIF"), If(cardUnlocked, sp.ClassShortCode, L("LOCKED", "TERKUNCI")))
                    g.DrawString(statusStr, tinyFont, If(isActiveSelected, goldBrush, If(cardUnlocked, greenBrush, crimsonBrush)),
                        New RectangleF(pRect.X + 2.0F, pRect.Bottom - 14.0F, pRect.Width - 4.0F, 12.0F), centerFmt)
                End Using
            Next
            g.InterpolationMode = prevInterpStrip

            ' 5. Bottom-Right Confirm Pill
            _playerSelectConfirmRect = New RectangleF(stripRect.Right - 210.0F, h - 72.0F, 210.0F, 52.0F)
            If isUnlocked Then
                DrawFgoMetallicPill(g, _playerSelectConfirmRect, L("START BATTLE", "MULAI BERTARUNG"), L("SORTIE  [ENTER]", "BERANGKAT  [ENTER]"), True, btnFont, smallFont, centerFmt)
            ElseIf canAfford Then
                DrawFgoMetallicPill(g, _playerSelectConfirmRect, L("UNLOCK PAIR", "BUKA PASANGAN"), String.Format(CultureInfo.InvariantCulture, "{0:N0} QP  [B]", pair.UnlockCostQP), True, btnFont, smallFont, centerFmt)
            Else
                DrawFgoMetallicPill(g, _playerSelectConfirmRect, L("PAIR LOCKED", "TERKUNCI"), String.Format(CultureInfo.InvariantCulture, "{0:N0} QP", pair.UnlockCostQP), False, btnFont, smallFont, centerFmt)
            End If
        End Using
    End Sub

    Private Sub DrawBeveledHeaderPill(g As Graphics, rect As RectangleF, text As String, font As Font, centerFmt As StringFormat)
        Using pillPath As GraphicsPath = CreateRoundedPillPath(rect, rect.Height * 0.45F),
              fillGrad As New LinearGradientBrush(rect, Color.FromArgb(245, 58, 128, 212), Color.FromArgb(245, 22, 62, 134), LinearGradientMode.Vertical),
              borderPen As New Pen(Color.FromArgb(240, 212, 236, 255), 1.6F),
              txtBrush As New SolidBrush(Color.White)
            g.FillPath(fillGrad, pillPath)
            g.DrawPath(borderPen, pillPath)
            g.DrawString(text, font, txtBrush, rect, centerFmt)
        End Using
    End Sub

    Private Sub DrawShopOverlay(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        Dim panelW As Single = Math.Min(940.0F, w - 48.0F)
        Dim panelH As Single = Math.Min(596.0F, h - 44.0F)
        Dim panelX As Single = (w - panelW) * 0.5F
        Dim panelY As Single = (h - panelH) * 0.5F
        Dim panelRect As New RectangleF(panelX, panelY, panelW, panelH)

        Using dimBrush As New SolidBrush(Color.FromArgb(172, 6, 10, 18)),
              panelGrad As New LinearGradientBrush(panelRect, Color.FromArgb(244, 18, 30, 56), Color.FromArgb(246, 12, 20, 38), LinearGradientMode.Vertical),
              borderPen As New Pen(Color.FromArgb(235, 224, 186, 78), 2.2F),
              titleFont As New Font("Segoe UI", 18.5F, FontStyle.Bold),
              subFont As New Font("Segoe UI", 9.0F, FontStyle.Regular),
              qpFont As New Font("Segoe UI", 12.0F, FontStyle.Bold),
              cardTitleFont As New Font("Segoe UI", 10.5F, FontStyle.Bold),
              codeFont As New Font("Segoe UI", 11.0F, FontStyle.Bold),
              descFont As New Font("Segoe UI", 8.5F, FontStyle.Regular),
              btnFont As New Font("Segoe UI", 10.0F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 220, 86)),
              cyanBrush As New SolidBrush(Color.FromArgb(120, 222, 255)),
              whiteBrush As New SolidBrush(Color.FromArgb(242, 246, 255)),
              mutedBrush As New SolidBrush(Color.FromArgb(175, 190, 215)),
              greenBrush As New SolidBrush(Color.FromArgb(98, 232, 150)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(dimBrush, ClientRectangle)
            g.FillRectangle(panelGrad, panelRect)
            g.DrawRectangle(borderPen, panelRect.X, panelRect.Y, panelRect.Width, panelRect.Height)

            g.DrawString(L("CHALDEA QP SHOP  •  PERMANENT UPGRADES", "TOKO QP CHALDEA  •  UPGRADE PERMANEN"), titleFont, goldBrush, panelX + 24.0F, panelY + 16.0F)
            g.DrawString(L("Permanent bonuses apply across all Servants & Modes. Click a card or press [1-6] to buy, [R] for full refund.", "Bonus permanen aktif di semua Servant & Mode. Klik kartu atau tekan [1-6] untuk beli, [R] untuk refund penuh."), subFont, mutedBrush, panelX + 24.0F, panelY + 48.0F)

            Dim qpBadge As New RectangleF(panelRect.Right - 224.0F, panelY + 16.0F, 200.0F, 34.0F)
            Using qpBg As New SolidBrush(Color.FromArgb(220, 36, 30, 14)),
                  qpPen As New Pen(Color.FromArgb(230, 255, 215, 78), 1.6F)
                g.FillRectangle(qpBg, qpBadge)
                g.DrawRectangle(qpPen, qpBadge.X, qpBadge.Y, qpBadge.Width, qpBadge.Height)
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "QP : {0:N0}", _highScore.TotalQP), qpFont, goldBrush, qpBadge, centerFmt)
            End Using

            Dim gridX As Single = panelX + 24.0F
            Dim gridY As Single = panelY + 80.0F
            Dim colGap As Single = 16.0F
            Dim rowGap As Single = 14.0F
            Dim cardW As Single = (panelW - 48.0F - colGap) * 0.5F
            Dim cardH As Single = (panelH - 166.0F - rowGap * 2.0F) / 3.0F

            For i As Integer = 0 To Math.Min(GameKeys.AllMetaUpgrades.Length, _shopCardRects.Length) - 1
                Dim spec As MetaUpgradeSpec = GameKeys.AllMetaUpgrades(i)
                Dim col As Integer = i Mod 2
                Dim row As Integer = i \ 2
                Dim cx As Single = gridX + CSng(col) * (cardW + colGap)
                Dim cy As Single = gridY + CSng(row) * (cardH + rowGap)
                Dim rect As New RectangleF(cx, cy, cardW, cardH)
                _shopCardRects(i) = rect

                Dim curLv As Integer = ScoreManager.GetMetaLevel(_highScore, spec.Id)
                Dim isMax As Boolean = (curLv >= spec.MaxLevel)
                Dim cost As Integer = ScoreManager.GetMetaUpgradeCost(spec, curLv)
                Dim canAfford As Boolean = (Not isMax AndAlso _highScore.TotalQP >= cost)
                Dim hovered As Boolean = rect.Contains(_mousePos)

                Dim cardBgCol As Color = If(isMax,
                    Color.FromArgb(228, 28, 42, 34),
                    If(hovered AndAlso canAfford, Color.FromArgb(238, 32, 52, 86), Color.FromArgb(226, 20, 28, 48)))
                Dim cardBorderCol As Color = If(isMax,
                    Color.FromArgb(230, 98, 232, 150),
                    If(hovered AndAlso canAfford, Color.FromArgb(255, 255, 224, 96), If(canAfford, spec.AccentColor, Color.FromArgb(130, 88, 102, 130))))

                Using cardBg As New SolidBrush(cardBgCol),
                      cardBorder As New Pen(cardBorderCol, If(hovered AndAlso canAfford, 2.4F, 1.5F)),
                      iconBg As New SolidBrush(Color.FromArgb(235, 14, 18, 32)),
                      iconPen As New Pen(spec.AccentColor, 2.0F),
                      pipOffBrush As New SolidBrush(Color.FromArgb(65, 90, 105, 135)),
                      pipOnBrush As New SolidBrush(spec.AccentColor)

                    g.FillRectangle(cardBg, rect)
                    g.DrawRectangle(cardBorder, rect.X, rect.Y, rect.Width, rect.Height)

                    Dim iconRect As New RectangleF(rect.X + 12.0F, rect.Y + 14.0F, 56.0F, 56.0F)
                    Using tint As New SolidBrush(Color.FromArgb(48, spec.AccentColor))
                        g.FillRectangle(iconBg, iconRect)
                        g.FillRectangle(tint, iconRect)
                    End Using
                    g.DrawRectangle(iconPen, iconRect.X, iconRect.Y, iconRect.Width, iconRect.Height)
                    g.DrawString(spec.ShortCode, codeFont, whiteBrush, iconRect, centerFmt)

                    Dim textX As Single = iconRect.Right + 12.0F
                    Dim isId As Boolean = IsIndonesian()
                    g.DrawString(String.Format(CultureInfo.InvariantCulture, "[{0}] {1}", i + 1, GameKeys.GetMetaUpgradeName(spec, isId)), cardTitleFont, whiteBrush, textX, rect.Y + 12.0F)
                    g.DrawString(String.Format(CultureInfo.InvariantCulture, "Lv.{0} / {1}", curLv, spec.MaxLevel), subFont, If(isMax, greenBrush, goldBrush), rect.Right - 66.0F, rect.Y + 14.0F)
                    g.DrawString(GameKeys.GetMetaUpgradeEffect(spec, isId), descFont, cyanBrush, textX, rect.Y + 34.0F)

                    ' Level Pips
                    Dim pipW As Single = 24.0F
                    Dim pipH As Single = 7.0F
                    For lv As Integer = 1 To spec.MaxLevel
                        Dim pipRect As New RectangleF(textX + CSng(lv - 1) * (pipW + 5.0F), rect.Y + 56.0F, pipW, pipH)
                        g.FillRectangle(If(lv <= curLv, pipOnBrush, pipOffBrush), pipRect)
                    Next

                    ' Cost Pill
                    Dim costRect As New RectangleF(rect.Right - 134.0F, rect.Bottom - 36.0F, 122.0F, 26.0F)
                    Dim costLabel As String = If(isMax, "★ MAXED ★", String.Format(CultureInfo.InvariantCulture, "{0:N0} QP", cost))
                    Dim costBgCol As Color = If(isMax, Color.FromArgb(44, 138, 86), If(canAfford, Color.FromArgb(198, 142, 32), Color.FromArgb(58, 64, 82)))
                    Using costBg As New SolidBrush(costBgCol),
                          costPen As New Pen(If(isMax, Color.FromArgb(120, 240, 165), If(canAfford, Color.FromArgb(255, 224, 96), Color.FromArgb(110, 120, 140))), 1.2F)
                        g.FillRectangle(costBg, costRect)
                        g.DrawRectangle(costPen, costRect.X, costRect.Y, costRect.Width, costRect.Height)
                        g.DrawString(costLabel, subFont, If(isMax OrElse canAfford, whiteBrush, mutedBrush), costRect, centerFmt)
                    End Using
                End Using
            Next

            _shopRefundButtonRect = New RectangleF(panelX + 24.0F, panelRect.Bottom - 58.0F, 220.0F, 40.0F)
            _shopBackButtonRect = New RectangleF(panelRect.Right - 244.0F, panelRect.Bottom - 58.0F, 220.0F, 40.0F)
            DrawInteractiveButton(g, _shopRefundButtonRect, L("REFUND ALL QP  [R]", "REFUND SEMUA QP  [R]"), Color.FromArgb(158, 66, 76), btnFont, centerFmt)
            DrawInteractiveButton(g, _shopBackButtonRect, L("BACK  [ESC / H]", "KEMBALI  [ESC / H]"), Color.FromArgb(52, 92, 162), btnFont, centerFmt)
            DrawLanguageButton(g, New RectangleF(w - 104.0F, 14.0F, 46.0F, 38.0F))
            DrawMuteButton(g, New RectangleF(w - 52.0F, 14.0F, 38.0F, 38.0F))
        End Using
    End Sub

    Private Function GetFilteredCodexIds() As List(Of String)
        Dim result As New List(Of String)()
        For Each id As String In AssetManager.AllCodexIds
            Dim unlocked As Boolean = _highScore.DiscoveredOrigins.ContainsKey(id)
            If _codexFilterIndex = 0 OrElse (_codexFilterIndex = 1 AndAlso unlocked) OrElse (_codexFilterIndex = 2 AndAlso Not unlocked) Then
                result.Add(id)
            End If
        Next
        Return result
    End Function

    Private Function FormatMissionValue(statKey As String, value As Integer) As String
        If String.Equals(statKey, "endless", StringComparison.OrdinalIgnoreCase) Then
            Dim clamped As Integer = Math.Max(0, value)
            Return String.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}", clamped \ 60, clamped Mod 60)
        End If
        Return value.ToString("N0", CultureInfo.InvariantCulture)
    End Function

    Private Sub DrawMissionsOverlay(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)
        Dim isId As Boolean = IsIndonesian()

        Dim panelW As Single = Math.Min(980.0F, w - 44.0F)
        Dim panelH As Single = Math.Min(594.0F, h - 72.0F)
        Dim panelX As Single = (w - panelW) * 0.5F
        Dim panelY As Single = Math.Max(54.0F, (h - panelH) * 0.5F + 12.0F)
        Dim panelRect As New RectangleF(panelX, panelY, panelW, panelH)

        Dim claimableCount As Integer = ScoreManager.GetClaimableMissionCount(_highScore)
        Dim claimableQP As Integer = ScoreManager.GetTotalClaimableMissionQP(_highScore)
        Dim totalOrigins As Integer = AssetManager.AllCodexIds.Count
        Dim unlockedOrigins As Integer = 0
        For Each id As String In AssetManager.AllCodexIds
            If _highScore.DiscoveredOrigins.ContainsKey(id) Then
                unlockedOrigins += 1
            End If
        Next

        _missionClaimButtons.Clear()
        _missionsClaimAllRect = RectangleF.Empty
        _missionsViewportRect = RectangleF.Empty
        _missionsScrollbarRect = RectangleF.Empty
        _codexPrevPageRect = RectangleF.Empty
        _codexNextPageRect = RectangleF.Empty
        _codexFilterAllRect = RectangleF.Empty
        _codexFilterUnlockedRect = RectangleF.Empty
        _codexFilterLockedRect = RectangleF.Empty

        Using dimBrush As New SolidBrush(Color.FromArgb(172, 6, 10, 18)),
              panelGrad As New LinearGradientBrush(panelRect, Color.FromArgb(244, 18, 30, 56), Color.FromArgb(246, 12, 20, 38), LinearGradientMode.Vertical),
              borderPen As New Pen(Color.FromArgb(235, 224, 186, 78), 2.2F),
              titleFont As New Font("Segoe UI", 15.5F, FontStyle.Bold),
              tabFont As New Font("Segoe UI", 10.0F, FontStyle.Bold),
              qpFont As New Font("Segoe UI", 11.5F, FontStyle.Bold),
              cardTitleFont As New Font("Segoe UI", 10.2F, FontStyle.Bold),
              subFont As New Font("Segoe UI", 8.6F, FontStyle.Regular),
              smallBoldFont As New Font("Segoe UI", 8.2F, FontStyle.Bold),
              tinyFont As New Font("Segoe UI", 7.4F, FontStyle.Bold),
              badgeFont As New Font("Segoe UI", 7.8F, FontStyle.Bold),
              btnFont As New Font("Segoe UI", 9.6F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 220, 86)),
              cyanBrush As New SolidBrush(Color.FromArgb(125, 228, 255)),
              whiteBrush As New SolidBrush(Color.FromArgb(242, 246, 255)),
              mutedBrush As New SolidBrush(Color.FromArgb(175, 190, 215)),
              greenBrush As New SolidBrush(Color.FromArgb(98, 232, 150)),
              violetBrush As New SolidBrush(Color.FromArgb(210, 165, 255)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              leftFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center},
              rightFmt As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(dimBrush, ClientRectangle)
            g.FillRectangle(panelGrad, panelRect)
            g.DrawRectangle(borderPen, panelRect.X, panelRect.Y, panelRect.Width, panelRect.Height)

            ' Header Title & QP Badge
            Dim headerTitle As String = If(_missionsTabIndex = 0,
                L("CHALDEA MASTER MISSIONS", "MISI MASTER CHALDEA"),
                L("SPIRIT ORIGIN CODEX  •  SERVANT ARCHIVE", "KODEKS SPIRIT ORIGIN  •  ARSIP SERVANT"))
            g.DrawString(headerTitle, titleFont, goldBrush, panelX + 22.0F, panelY + 14.0F)

            Dim qpBadge As New RectangleF(panelRect.Right - 210.0F, panelY + 12.0F, 188.0F, 32.0F)
            Using qpBg As New SolidBrush(Color.FromArgb(220, 36, 30, 14)),
                  qpPen As New Pen(Color.FromArgb(230, 255, 215, 78), 1.5F)
                g.FillRectangle(qpBg, qpBadge)
                g.DrawRectangle(qpPen, qpBadge.X, qpBadge.Y, qpBadge.Width, qpBadge.Height)
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "QP : {0:N0}", _highScore.TotalQP), qpFont, goldBrush, qpBadge, centerFmt)
            End Using

            ' Tab Buttons
            _missionsTabMissionsRect = New RectangleF(panelX + 22.0F, panelY + 50.0F, 260.0F, 34.0F)
            _missionsTabCodexRect = New RectangleF(_missionsTabMissionsRect.Right + 10.0F, panelY + 50.0F, 310.0F, 34.0F)
            DrawInteractiveButton(g, _missionsTabMissionsRect, L("MASTER MISSIONS  [1]", "MISI MASTER  [1]"),
                If(_missionsTabIndex = 0, Color.FromArgb(46, 128, 208), Color.FromArgb(42, 54, 82)), tabFont, centerFmt)
            DrawInteractiveButton(g, _missionsTabCodexRect,
                String.Format(CultureInfo.InvariantCulture, "{0} ({1}/{2})  [2]", L("SPIRIT CODEX", "KODEKS ORIGIN"), unlockedOrigins, totalOrigins),
                If(_missionsTabIndex = 1, Color.FromArgb(128, 72, 186), Color.FromArgb(42, 54, 82)), tabFont, centerFmt)

            If claimableCount > 0 Then
                DrawFgoOrangeBadge(g, _missionsTabMissionsRect.Right - 8.0F, _missionsTabMissionsRect.Y + 4.0F, claimableCount.ToString(CultureInfo.InvariantCulture), badgeFont, centerFmt)
            End If

            _missionsBackRect = New RectangleF(panelX + 22.0F, panelRect.Bottom - 52.0F, 224.0F, 38.0F)
            DrawInteractiveButton(g, _missionsBackRect, L("BACK TO TERMINAL  [ESC]", "KEMBALI KE TERMINAL  [ESC]"), Color.FromArgb(52, 92, 162), btnFont, centerFmt)

            If _missionsTabIndex = 0 Then
                ' Tab 0: Master Missions
                Dim ordered As New List(Of MissionSpec)(GameKeys.AllMissions)
                ordered.Sort(Function(a As MissionSpec, b As MissionSpec) As Integer
                                 Dim rankA As Integer = If(ScoreManager.IsMissionClaimable(_highScore, a), 0, If(ScoreManager.IsMissionClaimed(_highScore, a), 2, 1))
                                 Dim rankB As Integer = If(ScoreManager.IsMissionClaimable(_highScore, b), 0, If(ScoreManager.IsMissionClaimed(_highScore, b), 2, 1))
                                 If rankA <> rankB Then
                                     Return rankA.CompareTo(rankB)
                                 End If
                                 Return Array.IndexOf(GameKeys.AllMissions, a).CompareTo(Array.IndexOf(GameKeys.AllMissions, b))
                             End Function)

                Dim vpX As Single = panelX + 22.0F
                Dim vpY As Single = panelY + 96.0F
                Dim vpW As Single = panelW - 64.0F
                Dim vpH As Single = panelRect.Bottom - 64.0F - vpY
                _missionsViewportRect = New RectangleF(vpX, vpY, vpW, vpH)

                Dim rowH As Single = 68.0F
                Dim rowGap As Single = 10.0F
                Dim totalListH As Single = CSng(ordered.Count) * (rowH + rowGap)
                _missionsScrollMax = Math.Max(0.0F, totalListH - vpH)
                _missionsScrollTarget = Math.Clamp(_missionsScrollTarget, 0.0F, _missionsScrollMax)
                _missionsScrollOffset = Math.Clamp(_missionsScrollOffset, 0.0F, _missionsScrollMax)

                Dim vpClip As GraphicsState = g.Save()
                g.SetClip(_missionsViewportRect)

                Dim completedTotal As Integer = 0
                For idx As Integer = 0 To ordered.Count - 1
                    Dim spec As MissionSpec = ordered(idx)
                    Dim curVal As Integer = ScoreManager.GetMissionProgress(_highScore, spec)
                    Dim isCompleted As Boolean = (curVal >= spec.TargetValue)
                    Dim isClaimed As Boolean = ScoreManager.IsMissionClaimed(_highScore, spec)
                    Dim isClaimable As Boolean = (isCompleted AndAlso Not isClaimed)
                    If isCompleted Then
                        completedTotal += 1
                    End If

                    Dim rowY As Single = vpY + CSng(idx) * (rowH + rowGap) - _missionsScrollOffset
                    Dim rowRect As New RectangleF(vpX, rowY, vpW - 6.0F, rowH)
                    If rowRect.Bottom < vpY - 4.0F OrElse rowRect.Y > vpY + vpH + 4.0F Then
                        Continue For
                    End If

                    Dim bgCol As Color = If(isClaimable, Color.FromArgb(236, 44, 38, 18), If(isClaimed, Color.FromArgb(222, 22, 36, 30), Color.FromArgb(226, 20, 28, 48)))
                    Dim bdCol As Color = If(isClaimable, Color.FromArgb(245, 255, 212, 82), If(isClaimed, Color.FromArgb(185, 88, 198, 134), Color.FromArgb(145, 96, 120, 158)))

                    Using rowBg As New SolidBrush(bgCol),
                          rowPen As New Pen(bdCol, If(isClaimable, 2.0F, 1.3F)),
                          iconBg As New SolidBrush(Color.FromArgb(230, 14, 18, 32)),
                          iconPen As New Pen(spec.AccentColor, 1.8F),
                          trackBg As New SolidBrush(Color.FromArgb(180, 12, 16, 28)),
                          fillBarBrush As New SolidBrush(If(isCompleted, Color.FromArgb(98, 232, 150), spec.AccentColor))

                        g.FillRectangle(rowBg, rowRect)
                        g.DrawRectangle(rowPen, rowRect.X, rowRect.Y, rowRect.Width, rowRect.Height)

                        Dim iconRect As New RectangleF(rowRect.X + 10.0F, rowRect.Y + 10.0F, 48.0F, 48.0F)
                        Using tint As New SolidBrush(Color.FromArgb(46, spec.AccentColor))
                            g.FillRectangle(iconBg, iconRect)
                            g.FillRectangle(tint, iconRect)
                        End Using
                        g.DrawRectangle(iconPen, iconRect.X, iconRect.Y, iconRect.Width, iconRect.Height)
                        g.DrawString(spec.ShortCode, smallBoldFont, whiteBrush, iconRect, centerFmt)

                        Dim textX As Single = iconRect.Right + 12.0F
                        Dim rightBlockW As Single = 216.0F
                        Dim contentW As Single = Math.Max(140.0F, rowRect.Width - (textX - rowRect.X) - rightBlockW - 14.0F)
                        g.DrawString(GameKeys.GetMissionTitle(spec, isId), cardTitleFont, If(isClaimable, goldBrush, whiteBrush), textX, rowRect.Y + 7.0F)
                        g.DrawString(GameKeys.GetMissionDesc(spec, isId), subFont, mutedBrush, textX, rowRect.Y + 27.0F)

                        ' Progress bar
                        Dim progRatio As Single = Math.Clamp(CSng(curVal) / CSng(Math.Max(1, spec.TargetValue)), 0.0F, 1.0F)
                        Dim barRect As New RectangleF(textX, rowRect.Bottom - 16.0F, contentW - 96.0F, 8.0F)
                        g.FillRectangle(trackBg, barRect)
                        If progRatio > 0.0F Then
                            g.FillRectangle(fillBarBrush, barRect.X, barRect.Y, Math.Max(4.0F, barRect.Width * progRatio), barRect.Height)
                        End If
                        Dim progText As String = String.Format(CultureInfo.InvariantCulture, "{0} / {1}",
                            FormatMissionValue(spec.StatKey, Math.Min(curVal, spec.TargetValue)),
                            FormatMissionValue(spec.StatKey, spec.TargetValue))
                        g.DrawString(progText, tinyFont, If(isCompleted, greenBrush, cyanBrush),
                            New RectangleF(barRect.Right + 6.0F, rowRect.Bottom - 20.0F, 90.0F, 16.0F), leftFmt)

                        ' Right QP Reward & Action Button
                        Dim rewardRect As New RectangleF(rowRect.Right - rightBlockW, rowRect.Y + 10.0F, 90.0F, rowH - 20.0F)
                        g.DrawString(String.Format(CultureInfo.InvariantCulture, "+{0:N0} QP", spec.RewardQP), smallBoldFont, goldBrush, rewardRect, centerFmt)

                        Dim actionRect As New RectangleF(rowRect.Right - 118.0F, rowRect.Y + 15.0F, 106.0F, 38.0F)
                        If isClaimable Then
                            DrawInteractiveButton(g, actionRect, L("CLAIM", "KLAIM"), Color.FromArgb(204, 148, 28), btnFont, centerFmt)
                            _missionClaimButtons.Add((actionRect, spec))
                        ElseIf isClaimed Then
                            Using clmBg As New SolidBrush(Color.FromArgb(190, 34, 92, 62)),
                                  clmPen As New Pen(Color.FromArgb(180, 98, 224, 148), 1.2F)
                                g.FillRectangle(clmBg, actionRect)
                                g.DrawRectangle(clmPen, actionRect.X, actionRect.Y, actionRect.Width, actionRect.Height)
                                g.DrawString(L("CLAIMED", "DIKLAIM"), smallBoldFont, greenBrush, actionRect, centerFmt)
                            End Using
                        Else
                            Using incBg As New SolidBrush(Color.FromArgb(165, 36, 44, 66)),
                                  incPen As New Pen(Color.FromArgb(120, 96, 112, 142), 1.1F)
                                g.FillRectangle(incBg, actionRect)
                                g.DrawRectangle(incPen, actionRect.X, actionRect.Y, actionRect.Width, actionRect.Height)
                                g.DrawString(L("IN PROGRESS", "PROSES"), tinyFont, mutedBrush, actionRect, centerFmt)
                            End Using
                        End If
                    End Using
                Next

                g.Restore(vpClip)

                ' Scrollbar for Missions
                _missionsScrollbarRect = New RectangleF(_missionsViewportRect.Right + 6.0F, _missionsViewportRect.Y, 12.0F, _missionsViewportRect.Height)
                If _missionsScrollMax > 0.0F Then
                    Using sbTrack As New SolidBrush(Color.FromArgb(150, 14, 24, 46)),
                          sbThumb As New SolidBrush(Color.FromArgb(220, 175, 205, 240)),
                          sbPen As New Pen(Color.FromArgb(210, 62, 92, 145), 1.2F)
                        g.FillRectangle(sbTrack, _missionsScrollbarRect.X + 3.0F, _missionsScrollbarRect.Y, 6.0F, _missionsScrollbarRect.Height)
                        Dim thumbH As Single = Math.Max(40.0F, _missionsScrollbarRect.Height * (vpH / Math.Max(1.0F, totalListH)))
                        Dim scrollFrac As Single = _missionsScrollOffset / Math.Max(1.0F, _missionsScrollMax)
                        Dim thumbY As Single = _missionsScrollbarRect.Y + scrollFrac * Math.Max(0.0F, _missionsScrollbarRect.Height - thumbH)
                        g.FillRectangle(sbThumb, _missionsScrollbarRect.X, thumbY, _missionsScrollbarRect.Width, thumbH)
                        g.DrawRectangle(sbPen, _missionsScrollbarRect.X, thumbY, _missionsScrollbarRect.Width, thumbH)
                    End Using
                End If

                ' Summary & Claim All Footer
                Dim sumText As String = String.Format(CultureInfo.InvariantCulture, "{0}: {1}/{2}",
                    L("Completed", "Selesai"), completedTotal, ordered.Count)
                g.DrawString(sumText, smallBoldFont, cyanBrush,
                    New RectangleF(_missionsBackRect.Right + 16.0F, panelRect.Bottom - 50.0F, 260.0F, 34.0F), leftFmt)

                _missionsClaimAllRect = New RectangleF(panelRect.Right - 278.0F, panelRect.Bottom - 52.0F, 256.0F, 38.0F)
                If claimableCount > 0 Then
                    DrawInteractiveButton(g, _missionsClaimAllRect,
                        String.Format(CultureInfo.InvariantCulture, "{0} (+{1:N0} QP) [C]", L("CLAIM ALL", "KLAIM SEMUA"), claimableQP),
                        Color.FromArgb(204, 142, 26), btnFont, centerFmt)
                Else
                    Using disBg As New SolidBrush(Color.FromArgb(170, 38, 44, 62)),
                          disPen As New Pen(Color.FromArgb(120, 96, 108, 134), 1.2F)
                        g.FillRectangle(disBg, _missionsClaimAllRect)
                        g.DrawRectangle(disPen, _missionsClaimAllRect.X, _missionsClaimAllRect.Y, _missionsClaimAllRect.Width, _missionsClaimAllRect.Height)
                        g.DrawString(L("NO REWARDS TO CLAIM", "TIDAK ADA HADIAH"), smallBoldFont, mutedBrush, _missionsClaimAllRect, centerFmt)
                    End Using
                End If
            Else
                ' Tab 1: Spirit Origin Codex
                Dim subBarY As Single = panelY + 94.0F
                Dim pct As Single = If(totalOrigins > 0, CSng(unlockedOrigins) * 100.0F / CSng(totalOrigins), 0.0F)
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0}: {1} / {2} ({3:0.0}%)",
                    L("COLLECTION", "KOLEKSI"), unlockedOrigins, totalOrigins, pct), smallBoldFont, violetBrush, panelX + 22.0F, subBarY + 2.0F)

                Dim cBarRect As New RectangleF(panelX + 22.0F, subBarY + 22.0F, 280.0F, 8.0F)
                Using trackBg As New SolidBrush(Color.FromArgb(180, 12, 16, 28)),
                      barFill As New SolidBrush(Color.FromArgb(195, 138, 255)),
                      barBorder As New Pen(Color.FromArgb(165, 140, 118, 210), 1.0F)
                    g.FillRectangle(trackBg, cBarRect)
                    If totalOrigins > 0 AndAlso unlockedOrigins > 0 Then
                        g.FillRectangle(barFill, cBarRect.X, cBarRect.Y, Math.Max(4.0F, cBarRect.Width * (CSng(unlockedOrigins) / CSng(totalOrigins))), cBarRect.Height)
                    End If
                    g.DrawRectangle(barBorder, cBarRect.X, cBarRect.Y, cBarRect.Width, cBarRect.Height)
                End Using

                ' Filter Pills
                _codexFilterLockedRect = New RectangleF(panelRect.Right - 134.0F, subBarY + 2.0F, 112.0F, 28.0F)
                _codexFilterUnlockedRect = New RectangleF(_codexFilterLockedRect.X - 122.0F, subBarY + 2.0F, 114.0F, 28.0F)
                _codexFilterAllRect = New RectangleF(_codexFilterUnlockedRect.X - 102.0F, subBarY + 2.0F, 94.0F, 28.0F)
                DrawInteractiveButton(g, _codexFilterAllRect, L("ALL", "SEMUA"), If(_codexFilterIndex = 0, Color.FromArgb(52, 134, 212), Color.FromArgb(44, 52, 78)), tinyFont, centerFmt)
                DrawInteractiveButton(g, _codexFilterUnlockedRect, L("UNLOCKED", "TERBUKA"), If(_codexFilterIndex = 1, Color.FromArgb(48, 152, 108), Color.FromArgb(44, 52, 78)), tinyFont, centerFmt)
                DrawInteractiveButton(g, _codexFilterLockedRect, L("LOCKED", "TERKUNCI"), If(_codexFilterIndex = 2, Color.FromArgb(148, 66, 86), Color.FromArgb(44, 52, 78)), tinyFont, centerFmt)

                Dim filteredIds As List(Of String) = GetFilteredCodexIds()
                Const itemsPerPage As Integer = 15
                Dim totalPages As Integer = Math.Max(1, (filteredIds.Count + itemsPerPage - 1) \ itemsPerPage)
                _codexPageIndex = Math.Clamp(_codexPageIndex, 0, totalPages - 1)

                Dim gridX As Single = panelX + 22.0F
                Dim gridY As Single = subBarY + 38.0F
                Dim gridW As Single = panelW - 44.0F
                Dim gridH As Single = panelRect.Bottom - 62.0F - gridY
                Dim colGap As Single = 10.0F
                Dim rowGap As Single = 10.0F
                Dim cardW As Single = (gridW - colGap * 4.0F) / 5.0F
                Dim cardH As Single = (gridH - rowGap * 2.0F) / 3.0F

                If filteredIds.Count = 0 Then
                    g.DrawString(L("No Spirit Origins match this filter yet.", "Belum ada Spirit Origin yang cocok dengan filter ini."), cardTitleFont, mutedBrush, New RectangleF(gridX, gridY, gridW, gridH), centerFmt)
                Else
                    Dim startIdx As Integer = _codexPageIndex * itemsPerPage
                    Dim endIdx As Integer = Math.Min(filteredIds.Count - 1, startIdx + itemsPerPage - 1)
                    Dim prevInterp As InterpolationMode = g.InterpolationMode
                    g.InterpolationMode = InterpolationMode.HighQualityBilinear

                    For i As Integer = startIdx To endIdx
                        Dim localIdx As Integer = i - startIdx
                        Dim col As Integer = localIdx Mod 5
                        Dim row As Integer = localIdx \ 5
                        Dim cx As Single = gridX + CSng(col) * (cardW + colGap)
                        Dim cy As Single = gridY + CSng(row) * (cardH + rowGap)
                        Dim cardRect As New RectangleF(cx, cy, cardW, cardH)

                        Dim originId As String = filteredIds(i)
                        Dim isPlayable As Boolean = AssetManager.IsPlayableOrigin(originId)
                        Dim defeatCount As Integer = 0
                        Dim unlocked As Boolean = _highScore.DiscoveredOrigins.TryGetValue(originId, defeatCount)

                        Using cardBg As New SolidBrush(If(unlocked, If(isPlayable, Color.FromArgb(232, 24, 42, 74), Color.FromArgb(228, 22, 26, 48)), Color.FromArgb(215, 14, 18, 30))),
                              cardPen As New Pen(If(unlocked, If(isPlayable, Color.FromArgb(245, 255, 218, 92), Color.FromArgb(200, 145, 195, 245)), Color.FromArgb(110, 68, 80, 108)), If(isPlayable AndAlso unlocked, 1.8F, 1.2F)),
                              unkRingPen As New Pen(Color.FromArgb(75, 120, 145, 195), 1.4F)
                            g.FillRectangle(cardBg, cardRect)
                            g.DrawRectangle(cardPen, cardRect.X, cardRect.Y, cardRect.Width, cardRect.Height)

                            Dim idxLabel As String = String.Format(CultureInfo.InvariantCulture, "{0}#{1:000}", If(isPlayable, "★ ", String.Empty), i + 1)
                            g.DrawString(idxLabel, tinyFont, If(unlocked, If(isPlayable, goldBrush, cyanBrush), mutedBrush), cardRect.X + 6.0F, cardRect.Y + 4.0F)

                            Dim artArea As New RectangleF(cardRect.X + 12.0F, cardRect.Y + 20.0F, cardRect.Width - 24.0F, Math.Max(28.0F, cardRect.Height - 58.0F))
                            If unlocked Then
                                Dim thumb As Bitmap = AssetManager.GetCodexThumbnail(originId)
                                If thumb IsNot Nothing AndAlso thumb.Width > 0 AndAlso thumb.Height > 0 Then
                                    Dim fitScale As Single = Math.Min(artArea.Width / CSng(thumb.Width), artArea.Height / CSng(thumb.Height))
                                    Dim drawW As Single = CSng(thumb.Width) * fitScale
                                    Dim drawH As Single = CSng(thumb.Height) * fitScale
                                    g.DrawImage(thumb, artArea.X + (artArea.Width - drawW) * 0.5F, artArea.Y + (artArea.Height - drawH) * 0.5F, drawW, drawH)
                                End If
                                g.DrawString(TruncateLabel(originId, 16), smallBoldFont, whiteBrush, New RectangleF(cardRect.X + 4.0F, cardRect.Bottom - 36.0F, cardRect.Width - 8.0F, 16.0F), centerFmt)
                                Dim statLabel As String = If(isPlayable,
                                    L("Playable Servant", "Servant Utama"),
                                    String.Format(CultureInfo.InvariantCulture, "{0}: {1}", L("Defeated", "Dikalahkan"), defeatCount))
                                g.DrawString(statLabel, tinyFont, If(isPlayable, goldBrush, cyanBrush), New RectangleF(cardRect.X + 4.0F, cardRect.Bottom - 19.0F, cardRect.Width - 8.0F, 15.0F), centerFmt)
                            Else
                                Dim r As Single = Math.Min(artArea.Width, artArea.Height) * 0.65F
                                g.DrawEllipse(unkRingPen, artArea.X + (artArea.Width - r) * 0.5F, artArea.Y + (artArea.Height - r) * 0.5F, r, r)
                                g.DrawString("?", titleFont, mutedBrush, artArea, centerFmt)
                                g.DrawString("???", smallBoldFont, mutedBrush, New RectangleF(cardRect.X + 4.0F, cardRect.Bottom - 36.0F, cardRect.Width - 8.0F, 16.0F), centerFmt)
                                g.DrawString(L("Undiscovered", "Belum Ditemukan"), tinyFont, mutedBrush, New RectangleF(cardRect.X + 4.0F, cardRect.Bottom - 19.0F, cardRect.Width - 8.0F, 15.0F), centerFmt)
                            End If
                        End Using
                    Next
                    g.InterpolationMode = prevInterp
                End If

                ' Pagination Controls
                _codexNextPageRect = New RectangleF(panelRect.Right - 154.0F, panelRect.Bottom - 52.0F, 132.0F, 38.0F)
                _codexPrevPageRect = New RectangleF(_codexNextPageRect.X - 244.0F, panelRect.Bottom - 52.0F, 132.0F, 38.0F)
                DrawInteractiveButton(g, _codexPrevPageRect, L("< PREV  [A]", "< SEBELUM  [A]"),
                    If(_codexPageIndex > 0, Color.FromArgb(48, 98, 168), Color.FromArgb(38, 46, 66)), btnFont, centerFmt)
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0} {1} / {2}", L("PAGE", "HAL"), _codexPageIndex + 1, totalPages),
                    smallBoldFont, whiteBrush, New RectangleF(_codexPrevPageRect.Right + 6.0F, panelRect.Bottom - 52.0F, 100.0F, 38.0F), centerFmt)
                DrawInteractiveButton(g, _codexNextPageRect, L("NEXT >  [D]", "LANJUT >  [D]"),
                    If(_codexPageIndex < totalPages - 1, Color.FromArgb(48, 98, 168), Color.FromArgb(38, 46, 66)), btnFont, centerFmt)
            End If

            DrawLanguageButton(g, New RectangleF(w - 104.0F, 14.0F, 46.0F, 38.0F))
            DrawMuteButton(g, New RectangleF(w - 52.0F, 14.0F, 38.0F, 38.0F))
        End Using
    End Sub

    Private Sub DrawProfileOverlay(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        Dim panelW As Single = Math.Min(920.0F, w - 44.0F)
        Dim panelH As Single = Math.Min(560.0F, h - 72.0F)
        Dim panelX As Single = (w - panelW) * 0.5F
        Dim panelY As Single = Math.Max(54.0F, (h - panelH) * 0.5F + 10.0F)
        Dim panelRect As New RectangleF(panelX, panelY, panelW, panelH)

        Dim isMale As Boolean = String.Equals(_highScore.MasterGender, "Male", StringComparison.OrdinalIgnoreCase)

        Dim totalOrigins As Integer = AssetManager.AllCodexIds.Count
        Dim unlockedOrigins As Integer = 0
        For Each id As String In AssetManager.AllCodexIds
            If _highScore.DiscoveredOrigins.ContainsKey(id) Then
                unlockedOrigins += 1
            End If
        Next
        Dim completedMissions As Integer = 0
        For Each spec As MissionSpec In GameKeys.AllMissions
            If ScoreManager.IsMissionCompleted(_highScore, spec) Then
                completedMissions += 1
            End If
        Next

        Using dimBrush As New SolidBrush(Color.FromArgb(172, 6, 10, 18)),
              panelGrad As New LinearGradientBrush(panelRect, Color.FromArgb(244, 18, 30, 56), Color.FromArgb(246, 12, 20, 38), LinearGradientMode.Vertical),
              borderPen As New Pen(Color.FromArgb(235, 224, 186, 78), 2.2F),
              titleFont As New Font("Segoe UI", 16.0F, FontStyle.Bold),
              subFont As New Font("Segoe UI", 8.8F, FontStyle.Regular),
              secFont As New Font("Segoe UI", 9.6F, FontStyle.Bold),
              nameFont As New Font("Segoe UI", 13.0F, FontStyle.Bold),
              statLblFont As New Font("Segoe UI", 8.8F, FontStyle.Regular),
              statValFont As New Font("Segoe UI", 9.2F, FontStyle.Bold),
              btnFont As New Font("Segoe UI", 9.6F, FontStyle.Bold),
              tinyFont As New Font("Segoe UI", 7.6F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 220, 86)),
              cyanBrush As New SolidBrush(Color.FromArgb(125, 228, 255)),
              whiteBrush As New SolidBrush(Color.FromArgb(242, 246, 255)),
              mutedBrush As New SolidBrush(Color.FromArgb(175, 190, 215)),
              pinkBrush As New SolidBrush(Color.FromArgb(255, 162, 208)),
              blueBrush As New SolidBrush(Color.FromArgb(118, 205, 255)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              leftFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center},
              rightFmt As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(dimBrush, ClientRectangle)
            g.FillRectangle(panelGrad, panelRect)
            g.DrawRectangle(borderPen, panelRect.X, panelRect.Y, panelRect.Width, panelRect.Height)

            g.DrawString(L("MASTER PROFILE  •  CHALDEA RECORD", "PROFIL MASTER  •  DATA CHALDEA"), titleFont, goldBrush, panelX + 24.0F, panelY + 14.0F)
            g.DrawString(L("Choose Master Gender (Gudako / Gudao). Masters lead in battle and cannot be assigned as Servants.",
                           "Pilih Gender Master (Gudako / Gudao). Master memimpin pertarungan dan tidak bisa dijadikan Servant."),
                         subFont, mutedBrush, panelX + 24.0F, panelY + 46.0F)

            Dim bodyY As Single = panelY + 76.0F
            Dim bodyH As Single = panelRect.Bottom - 68.0F - bodyY
            Dim leftW As Single = Math.Max(340.0F, (panelW - 64.0F) * 0.58F)
            Dim rightX As Single = panelX + 24.0F + leftW + 16.0F
            Dim rightW As Single = panelRect.Right - 24.0F - rightX

            ' Left Section: Master Gender Selection
            g.DrawString(L("MASTER GENDER SELECTION", "PILIH GENDER MASTER"), secFont, cyanBrush, panelX + 24.0F, bodyY)

            Dim cardGap As Single = 14.0F
            Dim cardW As Single = (leftW - cardGap) * 0.5F
            Dim cardY As Single = bodyY + 24.0F
            Dim cardH As Single = Math.Max(220.0F, bodyH - 28.0F)

            _profileFemaleCardRect = New RectangleF(panelX + 24.0F, cardY, cardW, cardH)
            _profileMaleCardRect = New RectangleF(_profileFemaleCardRect.Right + cardGap, cardY, cardW, cardH)

            Dim prevInterp As InterpolationMode = g.InterpolationMode
            g.InterpolationMode = InterpolationMode.HighQualityBilinear

            For gIdx As Integer = 0 To 1
                Dim cardIsMale As Boolean = (gIdx = 1)
                Dim cRect As RectangleF = If(cardIsMale, _profileMaleCardRect, _profileFemaleCardRect)
                Dim isActive As Boolean = (isMale = cardIsMale)
                Dim isHov As Boolean = cRect.Contains(_mousePos)
                Dim accentCol As Color = If(cardIsMale, Color.FromArgb(95, 195, 255), Color.FromArgb(255, 138, 192))

                Using cBg As New SolidBrush(If(isActive, Color.FromArgb(238, 28, 48, 86), If(isHov, Color.FromArgb(232, 22, 36, 66), Color.FromArgb(222, 16, 22, 40)))),
                      cPen As New Pen(If(isActive, Color.FromArgb(255, 255, 222, 86), If(isHov, accentCol, Color.FromArgb(135, 92, 112, 152))), If(isActive, 2.4F, 1.4F)),
                      pedestalBrush As New SolidBrush(Color.FromArgb(95, 8, 14, 28)),
                      activeBg As New SolidBrush(Color.FromArgb(230, 198, 138, 26)),
                      activePen As New Pen(Color.FromArgb(255, 255, 232, 128), 1.3F)

                    g.FillRectangle(cBg, cRect)
                    g.DrawRectangle(cPen, cRect.X, cRect.Y, cRect.Width, cRect.Height)

                    Dim keyTag As String = If(cardIsMale, "[2]  ♂ " & L("MALE", "LAKI-LAKI"), "[1]  ♀ " & L("FEMALE", "PEREMPUAN"))
                    g.DrawString(keyTag, secFont, If(cardIsMale, blueBrush, pinkBrush), New RectangleF(cRect.X + 8.0F, cRect.Y + 10.0F, cRect.Width - 16.0F, 22.0F), centerFmt)

                    Dim artBox As New RectangleF(cRect.X + 18.0F, cRect.Y + 40.0F, cRect.Width - 36.0F, Math.Max(90.0F, cRect.Height - 134.0F))
                    g.FillEllipse(pedestalBrush, artBox.X + artBox.Width * 0.16F, artBox.Bottom - 20.0F, artBox.Width * 0.68F, 18.0F)

                    Dim previewBmp As Bitmap = AssetManager.GetMasterPreview(cardIsMale)
                    If previewBmp IsNot Nothing AndAlso previewBmp.Width > 0 AndAlso previewBmp.Height > 0 Then
                        Dim sc As Single = Math.Min(artBox.Width / CSng(previewBmp.Width), artBox.Height / CSng(previewBmp.Height))
                        Dim dw As Single = CSng(previewBmp.Width) * sc
                        Dim dh As Single = CSng(previewBmp.Height) * sc
                        g.DrawImage(previewBmp, artBox.X + (artBox.Width - dw) * 0.5F, artBox.Y + (artBox.Height - dh) * 0.5F, dw, dh)
                    Else
                        DrawFallbackPlayerChibi(g, artBox.X + artBox.Width * 0.5F, artBox.Bottom - 24.0F, False, 0.0F)
                    End If

                    Dim mName As String = If(cardIsMale, "Gudao", "Gudako")
                    Dim mRole As String = If(cardIsMale, L("Male Master Protagonist", "Protagonis Master Laki-laki"), L("Female Master Protagonist", "Protagonis Master Perempuan"))
                    g.DrawString(mName, nameFont, If(isActive, goldBrush, whiteBrush), New RectangleF(cRect.X + 8.0F, cRect.Bottom - 84.0F, cRect.Width - 16.0F, 24.0F), centerFmt)
                    g.DrawString(mRole, subFont, mutedBrush, New RectangleF(cRect.X + 8.0F, cRect.Bottom - 60.0F, cRect.Width - 16.0F, 18.0F), centerFmt)

                    Dim pillRect As New RectangleF(cRect.X + cRect.Width * 0.5F - 66.0F, cRect.Bottom - 36.0F, 132.0F, 26.0F)
                    If isActive Then
                        g.FillRectangle(activeBg, pillRect)
                        g.DrawRectangle(activePen, pillRect.X, pillRect.Y, pillRect.Width, pillRect.Height)
                        g.DrawString(L("★ ACTIVE", "★ AKTIF"), tinyFont, whiteBrush, pillRect, centerFmt)
                    Else
                        Using selBg As New SolidBrush(Color.FromArgb(185, 34, 52, 92)),
                              selPen As New Pen(Color.FromArgb(180, accentCol), 1.2F)
                            g.FillRectangle(selBg, pillRect)
                            g.DrawRectangle(selPen, pillRect.X, pillRect.Y, pillRect.Width, pillRect.Height)
                            g.DrawString(L("CLICK TO SELECT", "KLIK UNTUK PILIH"), tinyFont, cyanBrush, pillRect, centerFmt)
                        End Using
                    End If
                End Using
            Next

            ' Right Section: Active Master-Servant Duo + Master Record
            Dim curPair As MasterServantPairSpec = GetCurrentPair()
            Dim unlockedDuos As Integer = ScoreManager.GetUnlockedPairCount(_highScore)
            g.DrawString(L("ACTIVE MASTER & SERVANT DUO", "PASANGAN MASTER & SERVANT AKTIF"), secFont, cyanBrush, rightX, bodyY)

            Dim servantCardRect As New RectangleF(rightX, cardY, rightW, 118.0F)
            Using sBg As New SolidBrush(Color.FromArgb(228, 22, 30, 56)),
                  sPen As New Pen(curPair.AccentColor, 1.5F),
                  thumbBg As New SolidBrush(Color.FromArgb(235, 14, 18, 34))
                g.FillRectangle(sBg, servantCardRect)
                g.DrawRectangle(sPen, servantCardRect.X, servantCardRect.Y, servantCardRect.Width, servantCardRect.Height)

                Dim sPortraitRect As New RectangleF(servantCardRect.X + 12.0F, servantCardRect.Y + 14.0F, 84.0F, 90.0F)
                g.FillRectangle(thumbBg, sPortraitRect)
                g.DrawRectangle(sPen, sPortraitRect.X, sPortraitRect.Y, sPortraitRect.Width, sPortraitRect.Height)
                Dim menuPartnerVar As SpriteVariant = If(AssetManager.PartnerMenuVariant, AssetManager.PartnerVariant)
                If menuPartnerVar IsNot Nothing Then
                    AssetManager.DrawSpriteVariant(g, menuPartnerVar, sPortraitRect.X + sPortraitRect.Width * 0.5F, sPortraitRect.Y + sPortraitRect.Height * 0.5F, 76.0F, False)
                Else
                    DrawFallbackPartnerChibi(g, sPortraitRect.X + sPortraitRect.Width * 0.5F, sPortraitRect.Y + sPortraitRect.Height * 0.55F, False)
                End If

                Dim sx As Single = sPortraitRect.Right + 12.0F
                Dim sw As Single = servantCardRect.Right - sx - 10.0F
                g.DrawString(TruncateLabel(curPair.ServantName, 19), nameFont, goldBrush, sx, servantCardRect.Y + 12.0F)
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "[{0}] {1} • {2}", curPair.FactionTag, curPair.ClassName, GameKeys.GetPairMasterDisplayName(curPair, _highScore.MasterGender)),
                    secFont, cyanBrush, sx, servantCardRect.Y + 38.0F)
                _profileSelectPairRect = New RectangleF(sx, servantCardRect.Bottom - 36.0F, Math.Min(178.0F, sw), 26.0F)
                DrawInteractiveButton(g, _profileSelectPairRect, L("CHANGE PAIR [C]", "GANTI PASANGAN [C]"), Color.FromArgb(46, 98, 168), tinyFont, centerFmt)
            End Using
            g.InterpolationMode = prevInterp

            Dim recHeaderY As Single = servantCardRect.Bottom + 10.0F
            g.DrawString(L("CHALDEA SERVICE RECORD", "CATATAN DINAS CHALDEA"), secFont, cyanBrush, rightX, recHeaderY)

            Dim audioBlockH As Single = 92.0F
            Dim recCardRect As New RectangleF(rightX, recHeaderY + 20.0F, rightW, Math.Max(118.0F, cardY + cardH - (recHeaderY + 20.0F) - audioBlockH))
            Using rBg As New SolidBrush(Color.FromArgb(224, 16, 22, 42)),
                  rPen As New Pen(Color.FromArgb(185, 130, 165, 215), 1.4F)
                g.FillRectangle(rBg, recCardRect)
                g.DrawRectangle(rPen, recCardRect.X, recCardRect.Y, recCardRect.Width, recCardRect.Height)

                Dim rows As (String, String)() = {
                    (L("Master-Servant Duos", "Pasangan Master-Servant"), String.Format(CultureInfo.InvariantCulture, "{0} / {1}", unlockedDuos, GameKeys.AllMasterServantPairs.Length)),
                    (L("Max Clear Level", "Level Tertinggi"), String.Format(CultureInfo.InvariantCulture, "Lv.{0}", Math.Max(1, _highScore.HighestLevelCleared))),
                    (L("Total QP", "Total QP"), String.Format(CultureInfo.InvariantCulture, "{0:N0} QP", _highScore.TotalQP)),
                    (L("Best Score", "Skor Terbaik"), String.Format(CultureInfo.InvariantCulture, "{0:N0}", _highScore.BestScore)),
                    (L("Lifetime Enemies Defeated", "Total Musuh Dikalahkan"), String.Format(CultureInfo.InvariantCulture, "{0:N0}", _highScore.TotalKillsLifetime)),
                    (L("Spirit Origins Discovered", "Spirit Origin Ditemukan"), String.Format(CultureInfo.InvariantCulture, "{0} / {1}", unlockedOrigins, totalOrigins)),
                    (L("Master Missions", "Misi Master"), String.Format(CultureInfo.InvariantCulture, "{0} / {1}", completedMissions, GameKeys.AllMissions.Length))
                }

                Dim ry As Single = recCardRect.Y + 6.0F
                Dim rowStep As Single = Math.Min(24.0F, (recCardRect.Height - 10.0F) / CSng(rows.Length))
                For Each pair As (String, String) In rows
                    g.DrawString(pair.Item1, statLblFont, mutedBrush, New RectangleF(recCardRect.X + 12.0F, ry, recCardRect.Width - 110.0F, rowStep), leftFmt)
                    g.DrawString(pair.Item2, statValFont, goldBrush, New RectangleF(recCardRect.X + 12.0F, ry, recCardRect.Width - 24.0F, rowStep), rightFmt)
                    ry += rowStep
                Next
            End Using

            ' Audio Settings Sliders (BGM & SFX)
            Dim audioHdrY As Single = recCardRect.Bottom + 8.0F
            g.DrawString(L("AUDIO SETTINGS", "PENGATURAN AUDIO"), secFont, cyanBrush, rightX, audioHdrY)
            Dim audioRect As New RectangleF(rightX, audioHdrY + 20.0F, rightW, Math.Max(58.0F, (cardY + cardH) - (audioHdrY + 20.0F)))
            Using aBg As New SolidBrush(Color.FromArgb(224, 16, 22, 42)),
                  aPen As New Pen(Color.FromArgb(185, 130, 165, 215), 1.4F)
                g.FillRectangle(aBg, audioRect)
                g.DrawRectangle(aPen, audioRect.X, audioRect.Y, audioRect.Width, audioRect.Height)
                Dim sliderX As Single = audioRect.X + 68.0F
                Dim sliderW As Single = Math.Max(80.0F, audioRect.Width - 126.0F)
                _bgmSliderRect = New RectangleF(sliderX, audioRect.Y + 8.0F, sliderW, 20.0F)
                _sfxSliderRect = New RectangleF(sliderX, audioRect.Y + 34.0F, sliderW, 20.0F)
                DrawVolumeSlider(g, "BGM", _bgmSliderRect, _highScore.BgmVolume, Color.FromArgb(88, 198, 255), statValFont)
                DrawVolumeSlider(g, "SFX", _sfxSliderRect, _highScore.SfxVolume, Color.FromArgb(255, 208, 86), statValFont)
            End Using

            ' Footer
            _profileBackRect = New RectangleF(panelX + 24.0F, panelRect.Bottom - 52.0F, 224.0F, 38.0F)
            DrawInteractiveButton(g, _profileBackRect, L("BACK TO TERMINAL  [ESC]", "KEMBALI KE TERMINAL  [ESC]"), Color.FromArgb(52, 92, 162), btnFont, centerFmt)
            g.DrawString(L("[1] Female (Gudako)   •   [2] Male (Gudao)", "[1] Perempuan (Gudako)   •   [2] Laki-laki (Gudao)"),
                         subFont, cyanBrush, New RectangleF(_profileBackRect.Right + 16.0F, panelRect.Bottom - 48.0F, panelRect.Right - _profileBackRect.Right - 40.0F, 30.0F), rightFmt)

            DrawLanguageButton(g, New RectangleF(w - 104.0F, 14.0F, 46.0F, 38.0F))
            DrawMuteButton(g, New RectangleF(w - 52.0F, 14.0F, 38.0F, 38.0F))
        End Using
    End Sub

    Private Sub DrawMuteButton(g As Graphics, rect As RectangleF)
        _muteButtonRect = rect
        Dim hovered As Boolean = rect.Contains(_mousePos)
        Dim muted As Boolean = SoundManager.IsMuted
        Dim borderCol As Color = If(muted, Color.FromArgb(225, 95, 105), If(hovered, Color.White, Color.FromArgb(145, 175, 225)))

        Using bgBrush As New SolidBrush(Color.FromArgb(If(hovered, 230, 195), 16, 20, 34)),
              borderPen As New Pen(borderCol, If(hovered, 1.8F, 1.2F)),
              iconBrush As New SolidBrush(If(muted, Color.FromArgb(225, 110, 120), Color.FromArgb(115, 225, 255))),
              wavePen As New Pen(iconBrush.Color, 1.6F),
              keyFont As New Font("Segoe UI", 6.5F, FontStyle.Bold),
              mutedTextBrush As New SolidBrush(Color.FromArgb(195, 210, 235)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center}

            g.FillRectangle(bgBrush, rect)
            g.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width, rect.Height)

            Dim cx As Single = rect.X + rect.Width * 0.5F - 4.0F
            Dim cy As Single = rect.Y + rect.Height * 0.42F
            Dim cone As PointF() = {
                New PointF(cx - 5.0F, cy - 3.0F),
                New PointF(cx - 1.0F, cy - 3.0F),
                New PointF(cx + 4.0F, cy - 7.0F),
                New PointF(cx + 4.0F, cy + 7.0F),
                New PointF(cx - 1.0F, cy + 3.0F),
                New PointF(cx - 5.0F, cy + 3.0F)
            }
            g.FillPolygon(iconBrush, cone)

            If muted Then
                g.DrawLine(wavePen, cx + 6.5F, cy - 4.0F, cx + 12.5F, cy + 4.0F)
                g.DrawLine(wavePen, cx + 12.5F, cy - 4.0F, cx + 6.5F, cy + 4.0F)
            Else
                g.DrawArc(wavePen, cx + 3.0F, cy - 4.5F, 6.0F, 9.0F, -60.0F, 120.0F)
                g.DrawArc(wavePen, cx + 4.5F, cy - 7.0F, 9.0F, 14.0F, -60.0F, 120.0F)
            End If

            g.DrawString("[U]", keyFont, mutedTextBrush, rect.X + rect.Width * 0.5F, rect.Bottom - 12.0F, centerFmt)
        End Using
    End Sub

    Private Function TruncateLabel(text As String, maxLen As Integer) As String
        If String.IsNullOrEmpty(text) OrElse text.Length <= maxLen Then
            Return text
        End If
        Return text.Substring(0, maxLen - 3) & "..."
    End Function

    Private Sub DrawPauseOverlay(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        Dim boxRect As New RectangleF(w * 0.5F - 195.0F, h * 0.5F - 172.0F, 390.0F, 344.0F)
        _pauseResumeRect = New RectangleF(w * 0.5F - 125.0F, boxRect.Y + 164.0F, 250.0F, 44.0F)
        _pauseRestartRect = New RectangleF(w * 0.5F - 125.0F, boxRect.Y + 218.0F, 250.0F, 44.0F)
        _pauseMenuRect = New RectangleF(w * 0.5F - 125.0F, boxRect.Y + 272.0F, 250.0F, 44.0F)

        Using dimBrush As New SolidBrush(Color.FromArgb(185, 8, 10, 18)),
              panelBrush As New SolidBrush(Color.FromArgb(238, 20, 26, 42)),
              audioBoxBrush As New SolidBrush(Color.FromArgb(215, 14, 20, 34)),
              audioBoxPen As New Pen(Color.FromArgb(150, 95, 145, 210), 1.2F),
              borderPen As New Pen(Color.FromArgb(220, 208, 172, 92), 2.0F),
              titleFont As New Font("Segoe UI", 22.0F, FontStyle.Bold),
              lblFont As New Font("Segoe UI", 8.8F, FontStyle.Bold),
              btnFont As New Font("Segoe UI", 10.6F, FontStyle.Bold),
              whiteBrush As New SolidBrush(Color.White),
              cyanBrush As New SolidBrush(Color.FromArgb(128, 224, 255)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(dimBrush, ClientRectangle)

            g.FillRectangle(panelBrush, boxRect)
            g.DrawRectangle(borderPen, boxRect.X, boxRect.Y, boxRect.Width, boxRect.Height)
            g.DrawString(L("PAUSED", "JEDA"), titleFont, whiteBrush, New RectangleF(boxRect.X, boxRect.Y + 10.0F, boxRect.Width, 44.0F), centerFmt)

            Dim audioBox As New RectangleF(boxRect.X + 22.0F, boxRect.Y + 60.0F, boxRect.Width - 44.0F, 88.0F)
            g.FillRectangle(audioBoxBrush, audioBox)
            g.DrawRectangle(audioBoxPen, audioBox.X, audioBox.Y, audioBox.Width, audioBox.Height)
            g.DrawString(L("AUDIO", "AUDIO"), lblFont, cyanBrush, audioBox.X + 10.0F, audioBox.Y + 6.0F)

            Dim sliderX As Single = audioBox.X + 66.0F
            Dim sliderW As Single = audioBox.Width - 124.0F
            _bgmSliderRect = New RectangleF(sliderX, audioBox.Y + 26.0F, sliderW, 22.0F)
            _sfxSliderRect = New RectangleF(sliderX, audioBox.Y + 56.0F, sliderW, 22.0F)
            DrawVolumeSlider(g, "BGM", _bgmSliderRect, _highScore.BgmVolume, Color.FromArgb(88, 198, 255), lblFont)
            DrawVolumeSlider(g, "SFX", _sfxSliderRect, _highScore.SfxVolume, Color.FromArgb(255, 208, 86), lblFont)

            DrawInteractiveButton(g, _pauseResumeRect, L("RESUME  [P / ESC]", "LANJUT  [P / ESC]"), Color.FromArgb(52, 130, 215), btnFont, centerFmt)
            DrawInteractiveButton(g, _pauseRestartRect, L("RESTART  [R]", "MAIN LAGI  [R]"), Color.FromArgb(165, 65, 82), btnFont, centerFmt)
            DrawInteractiveButton(g, _pauseMenuRect, L("MAIN MENU  [M]", "MENU UTAMA  [M]"), Color.FromArgb(72, 82, 112), btnFont, centerFmt)
            DrawMuteButton(g, New RectangleF(boxRect.Right - 98.0F, boxRect.Y + 12.0F, 38.0F, 34.0F))
            DrawLanguageButton(g, New RectangleF(boxRect.Right - 54.0F, boxRect.Y + 12.0F, 42.0F, 34.0F))
        End Using
    End Sub

    Private Sub DrawDamageBreakdown(g As Graphics, startX As Single, startY As Single, width As Single, height As Single)
        Dim boxRect As New RectangleF(startX, startY, width, height)
        Using bgBrush As New SolidBrush(Color.FromArgb(205, 12, 16, 30)),
              borderPen As New Pen(Color.FromArgb(145, 95, 165, 225), 1.3F),
              headFont As New Font("Segoe UI", 8.4F, FontStyle.Bold),
              rowFont As New Font("Segoe UI", 8.0F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 218, 86)),
              cyanBrush As New SolidBrush(Color.FromArgb(130, 225, 255)),
              whiteBrush As New SolidBrush(Color.FromArgb(238, 242, 252)),
              trackBrush As New SolidBrush(Color.FromArgb(150, 28, 36, 58)),
              rightFmt As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center},
              leftFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(bgBrush, boxRect)
            g.DrawRectangle(borderPen, boxRect.X, boxRect.Y, boxRect.Width, boxRect.Height)

            Dim entries As New List(Of KeyValuePair(Of String, Long))(_weaponDamageTotals)
            entries.Sort(Function(a, b) b.Value.CompareTo(a.Value))

            Dim totalDmg As Long = 0L
            For Each kv As KeyValuePair(Of String, Long) In entries
                totalDmg += kv.Value
            Next

            Dim elapsedSec As Single = Math.Max(1.0F, _elapsedTime)
            Dim totalDps As Single = CSng(totalDmg) / elapsedSec

            g.DrawString("WEAPON DAMAGE & DPS BREAKDOWN", headFont, cyanBrush, startX + 10.0F, startY + 6.0F)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "TOTAL: {0:N0} ({1:0.0} DPS)", totalDmg, totalDps), headFont, goldBrush, New RectangleF(startX + 10.0F, startY + 4.0F, width - 20.0F, 18.0F), rightFmt)

            If entries.Count = 0 OrElse totalDmg <= 0L Then
                Using centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                    g.DrawString(L("No damage recorded during this run.", "Belum ada damage tercatat pada run ini."), rowFont, whiteBrush, boxRect, centerFmt)
                End Using
                Return
            End If

            Dim maxDmg As Long = Math.Max(1L, entries(0).Value)
            Dim maxRows As Integer = Math.Min(6, entries.Count)
            Dim barStartX As Single = startX + 148.0F
            Dim barW As Single = Math.Max(80.0F, width - 310.0F)
            Dim rowY As Single = startY + 26.0F
            Dim rowStep As Single = 22.0F

            For i As Integer = 0 To maxRows - 1
                Dim kv As KeyValuePair(Of String, Long) = entries(i)
                Dim pct As Single = CSng(kv.Value) * 100.0F / CSng(totalDmg)
                Dim dps As Single = CSng(kv.Value) / elapsedSec
                Dim fillRatio As Single = Math.Clamp(CSng(kv.Value) / CSng(maxDmg), 0.02F, 1.0F)
                Dim barCol As Color = If(kv.Key = "Noble Phantasm", Color.FromArgb(255, 215, 78), GameKeys.GetItemColor(kv.Key))

                g.DrawString(TruncateLabel(kv.Key, 20), rowFont, whiteBrush, New RectangleF(startX + 10.0F, rowY, 134.0F, 18.0F), leftFmt)

                Dim trackRect As New RectangleF(barStartX, rowY + 3.0F, barW, 12.0F)
                g.FillRectangle(trackBrush, trackRect)
                Using fillBrush As New SolidBrush(barCol)
                    g.FillRectangle(fillBrush, trackRect.X, trackRect.Y, trackRect.Width * fillRatio, trackRect.Height)
                End Using

                Dim valText As String = String.Format(CultureInfo.InvariantCulture, "{0:N0} ({1:0.0}/s • {2:0}%)", kv.Value, dps, pct)
                g.DrawString(valText, rowFont, goldBrush, New RectangleF(barStartX + barW + 6.0F, rowY, width - (barStartX - startX + barW + 14.0F), 18.0F), rightFmt)
                rowY += rowStep
            Next
        End Using
    End Sub

    Private Sub DrawGameOverOverlay(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        Dim boxH As Single = Math.Min(596.0F, h - 32.0F)
        Dim boxY As Single = (h - boxH) * 0.5F
        Dim boxRect As New RectangleF(w * 0.5F - 295.0F, boxY, 590.0F, boxH)
        Dim btnY As Single = boxRect.Bottom - 56.0F

        _nextLevelButtonRect = RectangleF.Empty
        _restartButtonRect = New RectangleF(w * 0.5F - 210.0F, btnY, 196.0F, 42.0F)
        _menuButtonRect = New RectangleF(w * 0.5F + 14.0F, btnY, 196.0F, 42.0F)

        Dim totalSecs As Integer = CInt(Math.Floor(_elapsedTime))
        Dim mins As Integer = totalSecs \ 60
        Dim secs As Integer = totalSecs Mod 60
        Dim modeLabel As String = If(_playMode = PlayMode.EndlessMode,
            String.Format(CultureInfo.InvariantCulture, "{0} • {1} Lv.{2} ({3:0.0}x)", L("Endless Mode", "Mode Tak Terbatas"), L("Threat", "Ancaman"), GetEndlessThreatLevel(), GetDifficultyHpMultiplier()),
            String.Format(CultureInfo.InvariantCulture, "{0} Lv.{1} ({2:0.00}x)", L("Level Mode", "Mode Level"), _selectedGameLevel, GetDifficultyHpMultiplier()))

        Using dimBrush As New SolidBrush(Color.FromArgb(205, 14, 8, 16)),
              panelBrush As New SolidBrush(Color.FromArgb(242, 20, 22, 38)),
              borderPen As New Pen(Color.FromArgb(225, 225, 82, 98), 2.2F),
              titleFont As New Font("Segoe UI", 24.0F, FontStyle.Bold),
              badgeFont As New Font("Segoe UI", 10.0F, FontStyle.Bold),
              statFont As New Font("Segoe UI", 9.6F, FontStyle.Bold),
              btnFont As New Font("Segoe UI", 10.5F, FontStyle.Bold),
              crimsonBrush As New SolidBrush(Color.FromArgb(255, 92, 110)),
              whiteBrush As New SolidBrush(Color.FromArgb(240, 244, 252)),
              goldBrush As New SolidBrush(Color.FromArgb(255, 215, 88)),
              cyanBrush As New SolidBrush(Color.FromArgb(125, 228, 255)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(dimBrush, ClientRectangle)

            g.FillRectangle(panelBrush, boxRect)
            g.DrawRectangle(borderPen, boxRect.X, boxRect.Y, boxRect.Width, boxRect.Height)

            g.DrawString("RESULT  •  GAME OVER", titleFont, crimsonBrush, New RectangleF(boxRect.X, boxRect.Y + 10.0F, boxRect.Width, 38.0F), centerFmt)

            If _isNewRecord Then
                Using recBg As New SolidBrush(Color.FromArgb(55, 255, 215, 78)),
                      recPen As New Pen(Color.FromArgb(230, 255, 215, 78), 1.5F)
                    Dim recRect As New RectangleF(w * 0.5F - 104.0F, boxRect.Y + 50.0F, 208.0F, 22.0F)
                    g.FillRectangle(recBg, recRect)
                    g.DrawRectangle(recPen, recRect.X, recRect.Y, recRect.Width, recRect.Height)
                    g.DrawString("★ NEW RECORD! ★", badgeFont, goldBrush, recRect, centerFmt)
                End Using
            End If

            DrawResultChibiPair(g, w * 0.5F, boxRect.Y + 106.0F)

            Dim goPair As MasterServantPairSpec = GetCurrentPair()
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0}  •  {1} + {2} ({3})  •  Lv.{4}", modeLabel, GameKeys.GetPairMasterDisplayName(goPair, _highScore.MasterGender), goPair.ServantName, goPair.ClassName, _player.Level), statFont, cyanBrush, New RectangleF(boxRect.X, boxRect.Y + 142.0F, boxRect.Width, 20.0F), centerFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "SCORE: {0:N0}   |   KILLS: {1:N0}   |   TIME: {2:00}:{3:00}   |   BEST: {4:N0}", _score, _killCount, mins, secs, _highScore.BestScore), statFont, whiteBrush, New RectangleF(boxRect.X, boxRect.Y + 164.0F, boxRect.Width, 20.0F), centerFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "+{0:N0} QP EARNED   •   TOTAL QP: {1:N0} QP   •   Evolutions: {2}/5", _lastEarnedQP, _highScore.TotalQP, _player.Evolutions.Count), statFont, goldBrush, New RectangleF(boxRect.X, boxRect.Y + 186.0F, boxRect.Width, 22.0F), centerFmt)

            Dim hasNewOrigins As Boolean = (_runNewOrigins.Count > 0)
            Dim dmgH As Single = If(hasNewOrigins, Math.Min(132.0F, Math.Max(92.0F, boxH - 458.0F)), 164.0F)
            DrawDamageBreakdown(g, boxRect.X + 20.0F, boxRect.Y + 214.0F, boxRect.Width - 40.0F, dmgH)
            Dim loadoutY As Single = boxRect.Y + 214.0F + dmgH + 8.0F
            DrawLoadoutPanel(g, w * 0.5F - 88.0F, loadoutY, 0.88F, False)

            If hasNewOrigins Then
                Dim stripY As Single = loadoutY + 54.0F
                Dim stripH As Single = Math.Min(80.0F, btnY - stripY - 8.0F)
                If stripH >= 54.0F Then
                    DrawObtainedOriginsStrip(g, boxRect.X + 20.0F, stripY, boxRect.Width - 40.0F, stripH)
                End If
            ElseIf Not String.IsNullOrEmpty(_newlyUnlockedPairMessage) Then
                g.DrawString("★ " & L("NEW DUO UNLOCKED: ", "PASANGAN BARU TERBUKA: ") & _newlyUnlockedPairMessage,
                    statFont, goldBrush, New RectangleF(boxRect.X + 20.0F, btnY - 26.0F, boxRect.Width - 40.0F, 22.0F), centerFmt)
            Else
                Dim claimableMissions As Integer = ScoreManager.GetClaimableMissionCount(_highScore)
                If claimableMissions > 0 Then
                    g.DrawString(String.Format(CultureInfo.InvariantCulture, "★ {0} {1}", claimableMissions, L("Master Mission reward(s) ready in Terminal!", "hadiah Misi Master siap diklaim di Terminal!")),
                        statFont, goldBrush, New RectangleF(boxRect.X + 20.0F, btnY - 26.0F, boxRect.Width - 40.0F, 22.0F), centerFmt)
                End If
            End If

            DrawInteractiveButton(g, _restartButtonRect, L("PLAY AGAIN  [R]", "MAIN LAGI  [R]"), Color.FromArgb(205, 62, 84), btnFont, centerFmt)
            DrawInteractiveButton(g, _menuButtonRect, L("MAIN MENU  [M]", "MENU UTAMA  [M]"), Color.FromArgb(68, 86, 128), btnFont, centerFmt)
        End Using
    End Sub

    Private Sub DrawVictoryOverlay(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        Dim boxH As Single = Math.Min(612.0F, h - 24.0F)
        Dim boxY As Single = (h - boxH) * 0.5F
        Dim boxRect As New RectangleF(w * 0.5F - 300.0F, boxY, 600.0F, boxH)
        Dim btnY As Single = boxRect.Bottom - 56.0F

        If _playMode = PlayMode.LevelMode Then
            _nextLevelButtonRect = New RectangleF(w * 0.5F - 246.0F, btnY, 156.0F, 42.0F)
            _restartButtonRect = New RectangleF(w * 0.5F - 78.0F, btnY, 156.0F, 42.0F)
            _menuButtonRect = New RectangleF(w * 0.5F + 90.0F, btnY, 156.0F, 42.0F)
        Else
            _nextLevelButtonRect = RectangleF.Empty
            _restartButtonRect = New RectangleF(w * 0.5F - 210.0F, btnY, 196.0F, 42.0F)
            _menuButtonRect = New RectangleF(w * 0.5F + 14.0F, btnY, 196.0F, 42.0F)
        End If

        Dim totalSecs As Integer = CInt(Math.Floor(_elapsedTime))
        Dim mins As Integer = totalSecs \ 60
        Dim secs As Integer = totalSecs Mod 60

        Using dimBrush As New SolidBrush(Color.FromArgb(200, 10, 16, 28)),
              panelBrush As New SolidBrush(Color.FromArgb(242, 18, 26, 46)),
              borderPen As New Pen(Color.FromArgb(245, 255, 215, 78), 2.6F),
              ribbonBrush As New SolidBrush(Color.FromArgb(215, 22, 118, 122)),
              ribbonPen As New Pen(Color.FromArgb(240, 115, 245, 235), 2.0F),
              titleFont As New Font("Segoe UI", 21.0F, FontStyle.Bold),
              badgeFont As New Font("Segoe UI", 10.0F, FontStyle.Bold),
              statFont As New Font("Segoe UI", 9.6F, FontStyle.Bold),
              btnFont As New Font("Segoe UI", 10.2F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 222, 78)),
              cyanBrush As New SolidBrush(Color.FromArgb(125, 232, 255)),
              whiteBrush As New SolidBrush(Color.FromArgb(242, 246, 255)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(dimBrush, ClientRectangle)

            g.FillRectangle(panelBrush, boxRect)
            g.DrawRectangle(borderPen, boxRect.X, boxRect.Y, boxRect.Width, boxRect.Height)

            ' Emerald-Teal Victory Ribbon across top of Result card
            Dim ribRect As New RectangleF(boxRect.X + 4.0F, boxRect.Y + 8.0F, boxRect.Width - 8.0F, 40.0F)
            g.FillRectangle(ribbonBrush, ribRect)
            g.DrawLine(ribbonPen, ribRect.X, ribRect.Y, ribRect.Right, ribRect.Y)
            g.DrawLine(ribbonPen, ribRect.X, ribRect.Bottom, ribRect.Right, ribRect.Bottom)
            Dim titleText As String = If(_playMode = PlayMode.EndlessMode,
                L("- VICTORY!  ENDLESS CLEAR -", "- MENANG!  TAK TERBATAS SELESAI -"),
                String.Format(CultureInfo.InvariantCulture, "- VICTORY!  LEVEL {0} CLEAR -", _selectedGameLevel))
            g.DrawString(titleText, titleFont, goldBrush, ribRect, centerFmt)

            If _isNewRecord Then
                Using recBg As New SolidBrush(Color.FromArgb(65, 255, 215, 78)),
                      recPen As New Pen(Color.FromArgb(240, 255, 215, 78), 1.5F)
                    Dim recRect As New RectangleF(w * 0.5F - 104.0F, boxRect.Y + 52.0F, 208.0F, 22.0F)
                    g.FillRectangle(recBg, recRect)
                    g.DrawRectangle(recPen, recRect.X, recRect.Y, recRect.Width, recRect.Height)
                    g.DrawString("★ NEW RECORD! ★", badgeFont, goldBrush, recRect, centerFmt)
                End Using
            End If

            DrawResultChibiPair(g, w * 0.5F, boxRect.Y + 106.0F)

            Dim vicPair As MasterServantPairSpec = GetCurrentPair()
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0} + {1} ({2})  •  {3:0.00}x  •  {4}  •  Lv.{5}", GameKeys.GetPairMasterDisplayName(vicPair, _highScore.MasterGender), vicPair.ServantName, vicPair.ClassName, GetDifficultyHpMultiplier(), GetCurrentStage().Name, _player.Level), statFont, cyanBrush, New RectangleF(boxRect.X, boxRect.Y + 142.0F, boxRect.Width, 20.0F), centerFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "SCORE: {0:N0}   |   KILLS: {1:N0}   |   TIME: {2:00}:{3:00}   |   BEST: {4:N0}", _score, _killCount, mins, secs, _highScore.BestScore), statFont, whiteBrush, New RectangleF(boxRect.X, boxRect.Y + 164.0F, boxRect.Width, 20.0F), centerFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "+{0:N0} QP EARNED   •   TOTAL QP: {1:N0} QP   •   Evolutions: {2}/5", _lastEarnedQP, _highScore.TotalQP, _player.Evolutions.Count), statFont, goldBrush, New RectangleF(boxRect.X, boxRect.Y + 186.0F, boxRect.Width, 22.0F), centerFmt)

            Dim hasNewOrigins As Boolean = (_runNewOrigins.Count > 0)
            Dim dmgH As Single = If(hasNewOrigins, Math.Min(132.0F, Math.Max(92.0F, boxH - 458.0F)), 164.0F)
            DrawDamageBreakdown(g, boxRect.X + 20.0F, boxRect.Y + 214.0F, boxRect.Width - 40.0F, dmgH)
            Dim loadoutY As Single = boxRect.Y + 214.0F + dmgH + 8.0F
            DrawLoadoutPanel(g, w * 0.5F - 88.0F, loadoutY, 0.88F, False)

            If hasNewOrigins Then
                Dim stripY As Single = loadoutY + 54.0F
                Dim stripH As Single = Math.Min(80.0F, btnY - stripY - 8.0F)
                If stripH >= 54.0F Then
                    DrawObtainedOriginsStrip(g, boxRect.X + 20.0F, stripY, boxRect.Width - 40.0F, stripH)
                End If
            ElseIf Not String.IsNullOrEmpty(_newlyUnlockedPairMessage) Then
                g.DrawString("★ " & L("NEW DUO UNLOCKED: ", "PASANGAN BARU TERBUKA: ") & _newlyUnlockedPairMessage,
                    statFont, goldBrush, New RectangleF(boxRect.X + 20.0F, btnY - 26.0F, boxRect.Width - 40.0F, 22.0F), centerFmt)
            Else
                Dim claimableMissions As Integer = ScoreManager.GetClaimableMissionCount(_highScore)
                If claimableMissions > 0 Then
                    g.DrawString(String.Format(CultureInfo.InvariantCulture, "★ {0} {1}", claimableMissions, L("Master Mission reward(s) ready in Terminal!", "hadiah Misi Master siap diklaim di Terminal!")),
                        statFont, goldBrush, New RectangleF(boxRect.X + 20.0F, btnY - 26.0F, boxRect.Width - 40.0F, 22.0F), centerFmt)
                End If
            End If

            If _playMode = PlayMode.LevelMode Then
                Dim nextLv As Integer = Math.Min(99, _selectedGameLevel + 1)
                DrawInteractiveButton(g, _nextLevelButtonRect, String.Format(CultureInfo.InvariantCulture, "LEVEL {0}  [N]", nextLv), Color.FromArgb(46, 158, 108), btnFont, centerFmt)
            End If
            DrawInteractiveButton(g, _restartButtonRect, L("RETRY  [R]", "ULANGI  [R]"), Color.FromArgb(46, 138, 218), btnFont, centerFmt)
            DrawInteractiveButton(g, _menuButtonRect, L("MAIN MENU  [M]", "MENU UTAMA  [M]"), Color.FromArgb(68, 86, 128), btnFont, centerFmt)
        End Using
    End Sub

    Private Sub DrawObtainedOriginsStrip(g As Graphics, startX As Single, startY As Single, width As Single, height As Single)
        If _runNewOrigins.Count = 0 OrElse width <= 10.0F OrElse height <= 10.0F Then
            Return
        End If

        Dim stripRect As New RectangleF(startX, startY, width, height)
        Using bgBrush As New SolidBrush(Color.FromArgb(205, 28, 20, 48)),
              borderPen As New Pen(Color.FromArgb(220, 210, 158, 255), 1.5F),
              cardBg As New SolidBrush(Color.FromArgb(215, 16, 22, 42)),
              cardPen As New Pen(Color.FromArgb(220, 255, 215, 88), 1.3F),
              titleFont As New Font("Segoe UI", 8.2F, FontStyle.Bold),
              tinyFont As New Font("Segoe UI", 6.8F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 222, 86)),
              violetBrush As New SolidBrush(Color.FromArgb(215, 178, 255)),
              whiteBrush As New SolidBrush(Color.White),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(bgBrush, stripRect)
            g.DrawRectangle(borderPen, stripRect.X, stripRect.Y, stripRect.Width, stripRect.Height)

            Dim headerStr As String = String.Format(CultureInfo.InvariantCulture, "★ {0} ({1})",
                L("NEW SPIRIT ORIGINS OBTAINED", "SPIRIT ORIGIN BARU DIDAPAT"), _runNewOrigins.Count)
            g.DrawString(headerStr, titleFont, violetBrush, startX + 10.0F, startY + 4.0F)

            Dim maxVisible As Integer = Math.Min(6, _runNewOrigins.Count)
            Dim hasOverflow As Boolean = (_runNewOrigins.Count > 6)
            Dim slotTop As Single = startY + 23.0F
            Dim slotH As Single = Math.Max(26.0F, height - 28.0F)
            Dim slotW As Single = Math.Min(78.0F, (width - 20.0F - CSng(If(hasOverflow, 48, 0))) / CSng(Math.Max(1, maxVisible)) - 6.0F)
            Dim prevInterp As InterpolationMode = g.InterpolationMode
            g.InterpolationMode = InterpolationMode.HighQualityBilinear

            For i As Integer = 0 To maxVisible - 1
                Dim originId As String = _runNewOrigins(i)
                Dim cardRect As New RectangleF(startX + 10.0F + CSng(i) * (slotW + 6.0F), slotTop, slotW, slotH)
                g.FillRectangle(cardBg, cardRect)
                g.DrawRectangle(cardPen, cardRect.X, cardRect.Y, cardRect.Width, cardRect.Height)

                Dim thumb As Bitmap = AssetManager.GetCodexThumbnail(originId)
                If thumb IsNot Nothing AndAlso thumb.Width > 0 AndAlso thumb.Height > 0 Then
                    Dim artH As Single = Math.Max(14.0F, cardRect.Height - 16.0F)
                    Dim artW As Single = cardRect.Width - 8.0F
                    Dim sc As Single = Math.Min(artW / CSng(thumb.Width), artH / CSng(thumb.Height))
                    Dim dw As Single = CSng(thumb.Width) * sc
                    Dim dh As Single = CSng(thumb.Height) * sc
                    g.DrawImage(thumb, cardRect.X + (cardRect.Width - dw) * 0.5F, cardRect.Y + 2.0F + (artH - dh) * 0.5F, dw, dh)
                End If
                g.DrawString(TruncateLabel(originId, 11), tinyFont, whiteBrush, New RectangleF(cardRect.X + 2.0F, cardRect.Bottom - 14.0F, cardRect.Width - 4.0F, 13.0F), centerFmt)
            Next

            If hasOverflow Then
                Dim moreRect As New RectangleF(startX + 10.0F + CSng(maxVisible) * (slotW + 6.0F), slotTop, 42.0F, slotH)
                g.FillRectangle(cardBg, moreRect)
                g.DrawRectangle(cardPen, moreRect.X, moreRect.Y, moreRect.Width, moreRect.Height)
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "+{0}", _runNewOrigins.Count - 6), titleFont, goldBrush, moreRect, centerFmt)
            End If
            g.InterpolationMode = prevInterp
        End Using
    End Sub

    Private Sub DrawResultChibiPair(g As Graphics, cx As Single, cy As Single)
        Dim prevInterp As InterpolationMode = g.InterpolationMode
        g.InterpolationMode = InterpolationMode.HighQualityBicubic
        Dim menuPlayerVar As SpriteVariant = If(AssetManager.PlayerMenuVariant, AssetManager.PlayerVariant)
        If menuPlayerVar IsNot Nothing Then
            AssetManager.DrawSpriteVariant(g, menuPlayerVar, cx - 34.0F, cy, 56.0F, False)
        Else
            DrawFallbackPlayerChibi(g, cx - 34.0F, cy + 4.0F, False, 0.0F)
        End If
        Dim menuPartnerVar As SpriteVariant = If(AssetManager.PartnerMenuVariant, AssetManager.PartnerVariant)
        If menuPartnerVar IsNot Nothing Then
            AssetManager.DrawSpriteVariant(g, menuPartnerVar, cx + 34.0F, cy, 54.0F, True)
        Else
            DrawFallbackPartnerChibi(g, cx + 34.0F, cy + 4.0F, True)
        End If
        g.InterpolationMode = prevInterp
    End Sub

    Private Sub DrawInteractiveButton(g As Graphics, rect As RectangleF, text As String, baseColor As Color, font As Font, centerFmt As StringFormat)
        Dim hovered As Boolean = rect.Contains(_mousePos)
        Dim fillCol As Color = If(hovered, ControlPaint.Light(baseColor, 0.2F), baseColor)

        Using btnBrush As New SolidBrush(fillCol),
              btnPen As New Pen(If(hovered, Color.White, Color.FromArgb(215, 225, 240)), If(hovered, 2.0F, 1.3F)),
              textBrush As New SolidBrush(Color.White)
            g.FillRectangle(btnBrush, rect)
            g.DrawRectangle(btnPen, rect.X, rect.Y, rect.Width, rect.Height)
            g.DrawString(text, font, textBrush, rect, centerFmt)
        End Using
    End Sub
End Class
