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
    Private Const MaxParticles As Integer = 120
    Private Const MaxDamageTexts As Integer = 45
    Private Const MaxExpOrbs As Integer = 120
    Private Const WeatherParticleCount As Integer = 42
    Private Const MaxDestructibles As Integer = 10
    Private Const MaxEnemyProjectiles As Integer = 55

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
    Private _selectedPresetIndex As Integer = 0
    Private _selectedStageIndex As Integer = 0
    Private _selectedClassIndex As Integer = 0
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
    Private _selectedChestRewardIndex As Integer = 0
    Private _escapePhaseActive As Boolean = False
    Private _escapeTimer As Single = 60.0F
    Private _battleStartBannerTimer As Single = 0.0F
    Private _arenaDimAlpha As Single = 0.0F
    Private _chestFlashTimer As Single = 0.0F
    Private _shuffleRemaining As Integer = 5
    Private _skipRemaining As Integer = 5

    Private _slashTimer As Single = 0.35F
    Private _partnerTimer As Single = 0.45F
    Private _novaTimer As Single = 1.6F
    Private _spearTimer As Single = 0.9F
    Private _manaOrbAngle As Single = 0.0F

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
    Private _playerSelectBackRect As RectangleF = RectangleF.Empty
    Private _playerSelectConfirmRect As RectangleF = RectangleF.Empty
    Private _carouselPrevRect As RectangleF = RectangleF.Empty
    Private _carouselNextRect As RectangleF = RectangleF.Empty
    Private ReadOnly _shopCardRects(5) As RectangleF
    Private ReadOnly _presetRects(2) As RectangleF
    Private ReadOnly _classRects(4) As RectangleF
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

    Private _isFullscreen As Boolean = False
    Private _savedBorderStyle As FormBorderStyle = FormBorderStyle.Sizable
    Private _savedWindowState As FormWindowState = FormWindowState.Normal
    Private _stageTileCache As Bitmap = Nothing
    Private _cachedStageIndex As Integer = -1
    Private _terminalBgCache As Bitmap = Nothing
    Private _playerSelectBgCache As Bitmap = Nothing
    Private _cachedMenuSize As Size = Size.Empty

    Public Sub New()
        InitializeComponent()

        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer, True)
        UpdateStyles()

        KeyPreview = True
        StartPosition = FormStartPosition.CenterScreen
        ClientSize = New Size(1120, 700)

        AssetManager.Initialize()
        SoundManager.Initialize()
        SoundManager.StartBgm()
        _highScore = ScoreManager.LoadHighScore()
        PrepareInitialEntities()
        InitWeatherParticles()
        _gameState = GameState.MainMenu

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
        Dim presetIdx As Integer = Math.Clamp(_selectedPresetIndex, 0, GameKeys.StarterPresets.Length - 1)
        Dim preset As StarterPreset = GameKeys.StarterPresets(presetIdx)
        Dim cls As ServantClassSpec = GetCurrentServantClass()
        Dim maxHpVal As Integer = Math.Max(60, 100 + cls.MaxHpBonus + (_highScore.MetaHpLevel * 15))
        Dim npTitles As String() = {
            "EXCALIBUR: SWORD OF PROMISED VICTORY",
            "LORD CAMELOT: ASTRAL CONVERGENCE",
            "GAE BOLG: CRIMSON FINALITY"
        }

        _player = New PlayerEntity() With {
            .X = WorldWidth * 0.5F,
            .Y = WorldHeight * 0.5F,
            .MaxHP = maxHpVal,
            .HP = maxHpVal,
            .NpGauge = 0.0F,
            .GutsRemaining = 1 + _highScore.MetaGutsLevel,
            .NpCutInTimer = 0.0F,
            .NpTitle = npTitles(presetIdx)
        }
        _player.Weapons(preset.PrimaryWeaponKey) = 1
        _player.Weapons(GameKeys.WeaponPartnerBarrage) = 1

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

    Private Sub ResetGame()
        _gameState = GameState.Playing
        _isNewRecord = False
        _pressedKeys.Clear()
        _dashRequested = False
        _nextEnemyId = 1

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
        _damageTexts.Clear()
        _particles.Clear()
        _upgradeOptions.Clear()
        _orbHitCooldowns.Clear()
        _weaponDamageTotals.Clear()
        _lastEarnedQP = 0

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
        _nextBossTime = 60.0F
        _bossWarningTriggered = False
        _bossWarningTimer = 0.0F
        _bossWarningText = "WARNING: BOSS APPROACHING!"
        _bossCount = 0
        _finalBossSpawned = False
        _nextRingSwarmTime = 40.0F

        _slashTimer = 0.35F
        _partnerTimer = 0.45F
        _novaTimer = 1.5F
        _spearTimer = 0.85F
        _manaOrbAngle = 0.0F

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
                 Keys.W, Keys.A, Keys.S, Keys.D, Keys.Q, Keys.E, Keys.C, Keys.H, Keys.L, Keys.N, Keys.X,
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
            SoundManager.ToggleMute()
            MyBase.OnKeyDown(e)
            Return
        End If
        If e.KeyCode = Keys.L AndAlso _gameState <> GameState.Playing Then
            ToggleLanguage()
            MyBase.OnKeyDown(e)
            Return
        End If

        Select Case _gameState
            Case GameState.MainMenu
                If _showHelpModal Then
                    If e.KeyCode = Keys.Escape OrElse e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.H Then
                        _showHelpModal = False
                    End If
                    MyBase.OnKeyDown(e)
                    Return
                End If
                If e.KeyCode = Keys.D1 OrElse e.KeyCode = Keys.NumPad1 Then
                    _selectedPresetIndex = 0
                ElseIf e.KeyCode = Keys.D2 OrElse e.KeyCode = Keys.NumPad2 Then
                    _selectedPresetIndex = 1
                ElseIf e.KeyCode = Keys.D3 OrElse e.KeyCode = Keys.NumPad3 Then
                    _selectedPresetIndex = 2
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
                    _gameState = GameState.PlayerSelect
                ElseIf e.KeyCode = Keys.H Then
                    _gameState = GameState.Shop
                ElseIf e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space Then
                    StartNewGame()
                End If

            Case GameState.PlayerSelect
                Dim presetCount As Integer = GameKeys.StarterPresets.Length
                If e.KeyCode = Keys.Escape OrElse e.KeyCode = Keys.Back Then
                    _gameState = GameState.MainMenu
                ElseIf e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space Then
                    StartNewGame()
                ElseIf e.KeyCode = Keys.Left OrElse e.KeyCode = Keys.A Then
                    _selectedPresetIndex = ((_selectedPresetIndex - 1) Mod presetCount + presetCount) Mod presetCount
                ElseIf e.KeyCode = Keys.Right OrElse e.KeyCode = Keys.D Then
                    _selectedPresetIndex = (_selectedPresetIndex + 1) Mod presetCount
                ElseIf e.KeyCode = Keys.D1 OrElse e.KeyCode = Keys.NumPad1 Then
                    _selectedPresetIndex = 0
                ElseIf e.KeyCode = Keys.D2 OrElse e.KeyCode = Keys.NumPad2 Then
                    _selectedPresetIndex = 1
                ElseIf e.KeyCode = Keys.D3 OrElse e.KeyCode = Keys.NumPad3 Then
                    _selectedPresetIndex = 2
                ElseIf e.KeyCode = Keys.C Then
                    CycleServantClass(1)
                ElseIf e.KeyCode = Keys.Q Then
                    AssetManager.CyclePlayerSprite(-1)
                ElseIf e.KeyCode = Keys.E Then
                    AssetManager.CyclePlayerSprite(1)
                ElseIf e.KeyCode = Keys.R Then
                    AssetManager.RandomizeCharacterSprites(_rng)
                ElseIf e.KeyCode = Keys.H Then
                    _gameState = GameState.Shop
                End If

            Case GameState.Shop
                If e.KeyCode = Keys.Escape OrElse e.KeyCode = Keys.H OrElse e.KeyCode = Keys.M Then
                    _gameState = GameState.MainMenu
                ElseIf e.KeyCode = Keys.R Then
                    If ScoreManager.RefundAllMetaUpgrades(_highScore) > 0 Then
                        SoundManager.PlayLevelUp()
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
                            SoundManager.PlayLevelUp()
                        End If
                    End If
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
                    _gameState = GameState.MainMenu
                End If

            Case GameState.LevelUp
                If e.KeyCode = Keys.S AndAlso _shuffleRemaining > 0 Then
                    _shuffleRemaining -= 1
                    BuildUpgradeOptions()
                    SoundManager.PlayDash()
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
        MyBase.OnMouseMove(e)
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            Dim clickPt As New PointF(CSng(e.X), CSng(e.Y))
            _mousePos = clickPt

            If _muteButtonRect.Contains(clickPt) Then
                SoundManager.ToggleMute()
                MyBase.OnMouseDown(e)
                Return
            End If
            If _langButtonRect.Contains(clickPt) Then
                ToggleLanguage()
                MyBase.OnMouseDown(e)
                Return
            End If

            Select Case _gameState
                Case GameState.MainMenu
                    If _showHelpModal Then
                        _showHelpModal = False
                        MyBase.OnMouseDown(e)
                        Return
                    End If
                    If _terminalHelpRect.Contains(clickPt) Then
                        _showHelpModal = True
                    ElseIf _shopButtonRect.Contains(clickPt) Then
                        _gameState = GameState.Shop
                    ElseIf _stagePrevRect.Contains(clickPt) Then
                        CycleStage(-1)
                    ElseIf _stageNextRect.Contains(clickPt) Then
                        CycleStage(1)
                    ElseIf _levelPrevRect.Contains(clickPt) Then
                        _playMode = PlayMode.LevelMode
                        ChangeGameLevel(-1)
                    ElseIf _levelNextRect.Contains(clickPt) Then
                        _playMode = PlayMode.LevelMode
                        ChangeGameLevel(1)
                    ElseIf _terminalLevelCardRect.Contains(clickPt) Then
                        _playMode = PlayMode.LevelMode
                        _gameState = GameState.PlayerSelect
                    ElseIf _terminalEndlessCardRect.Contains(clickPt) Then
                        _playMode = PlayMode.EndlessMode
                        _gameState = GameState.PlayerSelect
                    ElseIf _terminalServantBtnRect.Contains(clickPt) Then
                        _gameState = GameState.PlayerSelect
                    ElseIf _startButtonRect.Contains(clickPt) Then
                        StartNewGame()
                    End If

                Case GameState.PlayerSelect
                    Dim presetCount As Integer = GameKeys.StarterPresets.Length
                    If _playerSelectBackRect.Contains(clickPt) Then
                        _gameState = GameState.MainMenu
                    ElseIf _playerSelectConfirmRect.Contains(clickPt) Then
                        StartNewGame()
                    ElseIf _playerPrevRect.Contains(clickPt) Then
                        AssetManager.CyclePlayerSprite(-1)
                    ElseIf _playerNextRect.Contains(clickPt) Then
                        AssetManager.CyclePlayerSprite(1)
                    ElseIf _partnerPrevRect.Contains(clickPt) Then
                        AssetManager.CyclePartnerSprite(-1)
                    ElseIf _partnerNextRect.Contains(clickPt) Then
                        AssetManager.CyclePartnerSprite(1)
                    ElseIf _randomSpriteRect.Contains(clickPt) Then
                        AssetManager.RandomizeCharacterSprites(_rng)
                    ElseIf _carouselPrevRect.Contains(clickPt) Then
                        _selectedPresetIndex = ((_selectedPresetIndex - 1) Mod presetCount + presetCount) Mod presetCount
                    ElseIf _carouselNextRect.Contains(clickPt) Then
                        _selectedPresetIndex = (_selectedPresetIndex + 1) Mod presetCount
                    Else
                        Dim matched As Boolean = False
                        For i As Integer = 0 To _classRects.Length - 1
                            If _classRects(i).Contains(clickPt) Then
                                _selectedClassIndex = i
                                matched = True
                                Exit For
                            End If
                        Next
                        If Not matched Then
                            For i As Integer = 0 To _presetRects.Length - 1
                                If _presetRects(i).Contains(clickPt) Then
                                    _selectedPresetIndex = i
                                    Exit For
                                End If
                            Next
                        End If
                    End If

                Case GameState.Shop
                    If _shopBackButtonRect.Contains(clickPt) Then
                        _gameState = GameState.MainMenu
                    ElseIf _shopRefundButtonRect.Contains(clickPt) Then
                        If ScoreManager.RefundAllMetaUpgrades(_highScore) > 0 Then
                            SoundManager.PlayLevelUp()
                        End If
                    Else
                        Dim cardCount As Integer = Math.Min(_shopCardRects.Length, GameKeys.AllMetaUpgrades.Length)
                        For i As Integer = 0 To cardCount - 1
                            If _shopCardRects(i).Contains(clickPt) Then
                                If ScoreManager.TryBuyMetaUpgrade(_highScore, GameKeys.AllMetaUpgrades(i)) Then
                                    SoundManager.PlayLevelUp()
                                End If
                                Exit For
                            End If
                        Next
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
                        SoundManager.PlayDash()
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
        ElseIf _gameState = GameState.MainMenu OrElse _gameState = GameState.PlayerSelect OrElse _gameState = GameState.Shop Then
            _menuAnimTime += dt
            UpdateWeatherParticles(dt, 0.0F, 0.0F)
        End If

        Invalidate()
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

    Private Function GetCurrentServantClass() As ServantClassSpec
        Dim idx As Integer = Math.Clamp(_selectedClassIndex, 0, GameKeys.AllServantClasses.Length - 1)
        Return GameKeys.AllServantClasses(idx)
    End Function

    Private Sub CycleServantClass(delta As Integer)
        Dim count As Integer = GameKeys.AllServantClasses.Length
        _selectedClassIndex = ((_selectedClassIndex + delta) Mod count + count) Mod count
    End Sub

    Private Sub ChangeGameLevel(delta As Integer)
        _selectedGameLevel = Math.Clamp(_selectedGameLevel + delta, 1, 99)
    End Sub

    Private Function GetLevelDifficultyIndex() As Integer
        Return If(_playMode = PlayMode.LevelMode, Math.Max(0, _selectedGameLevel - 1), 0)
    End Function

    Private Function GetDifficultyHpMultiplier() As Single
        Return 1.0F + CSng(GetLevelDifficultyIndex()) * 0.35F
    End Function

    Private Function GetDifficultySpeedMultiplier() As Single
        Return 1.0F + Math.Min(0.50F, CSng(GetLevelDifficultyIndex()) * 0.08F)
    End Function

    Private Function GetDifficultyDamageMultiplier() As Single
        Return 1.0F + CSng(GetLevelDifficultyIndex()) * 0.22F
    End Function

    Private Function GetDifficultyScoreMultiplier() As Single
        Return 1.0F + CSng(GetLevelDifficultyIndex()) * 0.25F
    End Function

    Private Function GetDashCooldownDuration() As Single
        Return DashCooldownDuration * GetCurrentServantClass().DashCooldownMult
    End Function

    Private Function GetDamageMultiplier() As Single
        Return 1.0F + GetCurrentServantClass().DamageBonus + 0.18F * CSng(GetPassiveLevel(GameKeys.PassiveAttackCrest)) + 0.08F * CSng(_highScore.MetaAtkLevel)
    End Function

    Private Function GetMoveSpeed() As Single
        Return _player.BaseSpeed * (1.0F + GetCurrentServantClass().SpeedBonus + 0.10F * CSng(GetPassiveLevel(GameKeys.PassiveAgilityBoots)) + 0.06F * CSng(_highScore.MetaSpdLevel))
    End Function

    Private Function GetCooldownMultiplier() As Single
        Return Math.Max(0.40F, 1.0F + GetCurrentServantClass().CooldownBonus - 0.10F * CSng(GetPassiveLevel(GameKeys.PassiveHasteRune)))
    End Function

    Private Function GetAreaMultiplier() As Single
        Return 1.0F + GetCurrentServantClass().AreaBonus + 0.16F * CSng(GetPassiveLevel(GameKeys.PassiveAreaTome))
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

        _player.MagnetRadius = 125.0F + GetCurrentServantClass().MagnetBonus + 38.0F * CSng(GetPassiveLevel(GameKeys.PassiveQuartzMagnet)) + 20.0F * CSng(_highScore.MetaMagLevel)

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
            Dim moveSpeed As Single = GetMoveSpeed()
            _player.X += moveX * moveSpeed * dt
            _player.Y += moveY * moveSpeed * dt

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
                Dim isFinalWarning As Boolean = (_bossCount >= 2)
                _bossWarningText = If(isFinalWarning, "FINAL BOSS APPROACHING!", "WARNING: BOSS APPROACHING!")
                SoundManager.PlayBossWarning()
                TriggerScreenShake(0.30F, If(isFinalWarning, 9.0F, 5.5F))
            End If

            If _elapsedTime >= _nextBossTime Then
                _bossCount += 1
                _bossWarningTriggered = False
                If _bossCount >= 3 Then
                    _finalBossSpawned = True
                    SpawnBossEnemy(True)
                Else
                    _nextBossTime += 60.0F
                    SpawnBossEnemy(False)
                End If
            End If
        End If

        Dim waveTier As Integer = CInt(Math.Floor(_elapsedTime / 30.0F))
        Dim lvlIdx As Integer = GetLevelDifficultyIndex()

        If _elapsedTime >= _nextRingSwarmTime Then
            _nextRingSwarmTime += 40.0F
            SpawnRingSwarm(waveTier)
        End If
        Dim regularCount As Integer = 0
        For Each enemy As EnemyEntity In _enemies
            If enemy.Kind <> EnemyKind.Boss Then
                regularCount += 1
            End If
        Next

        _spawnTimer -= dt
        If _spawnTimer <= 0.0F Then
            Dim interval As Single = Math.Max(0.22F, 1.15F - CSng(waveTier) * 0.13F - CSng(lvlIdx) * 0.06F)
            _spawnTimer = interval

            If regularCount < MaxActiveRegularEnemies Then
                Dim burstCount As Integer = Math.Min(7, 1 + (waveTier \ 2) + (lvlIdx \ 2))
                For i As Integer = 1 To burstCount
                    If regularCount + i > MaxActiveRegularEnemies Then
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
        Dim canRanged As Boolean = (waveTier >= 1 OrElse GetLevelDifficultyIndex() >= 1)
        If waveTier >= 2 AndAlso roll < Math.Min(22, 10 + waveTier * 2) Then
            kind = EnemyKind.Tank
        ElseIf canRanged AndAlso roll < Math.Min(44, 24 + waveTier * 3) Then
            kind = EnemyKind.Ranged
        ElseIf waveTier >= 1 AndAlso roll < Math.Min(70, 44 + waveTier * 4) Then
            kind = EnemyKind.Fast
        Else
            kind = EnemyKind.Normal
        End If

        SpawnEnemyAt(kind, pos.X, pos.Y, waveTier)
    End Sub

    Private Sub SpawnRingSwarm(waveTier As Integer)
        Dim count As Integer = 18 + Math.Min(10, waveTier * 2 + GetLevelDifficultyIndex() * 2)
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
            Dim kind As EnemyKind = If(i Mod 5 = 0 AndAlso waveTier >= 1, EnemyKind.Fast, EnemyKind.Normal)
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
            .SpriteIndex = If(AssetManager.SessionEnemyCount > 0, _rng.Next(AssetManager.SessionEnemyCount), -1)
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
            Case EnemyKind.Tank
                enemy.Radius = 29.0F
                enemy.MaxHP = CInt(Math.Round(95.0F * hpScale))
                enemy.Speed = 66.0F * speedScale
                enemy.ContactDamage = CInt(Math.Round(18.0F * dmgMult))
                enemy.ExpValue = 22
                enemy.ScoreValue = CInt(Math.Round(55.0F * scoreMult))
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
        Dim levelHpMult As Single = 1.0F + CSng(lvlIdx) * 0.40F
        Dim levelSpeedMult As Single = GetDifficultySpeedMultiplier()
        Dim levelDmgMult As Single = GetDifficultyDamageMultiplier()
        Dim levelScoreMult As Single = GetDifficultyScoreMultiplier()

        If isFinalBoss Then
            bossHp = CInt(Math.Round(1850.0F * levelHpMult))
            radius = 56.0F
            speed = 90.0F * levelSpeedMult
            contactDmg = CInt(Math.Round(26.0F * levelDmgMult))
            expVal = 300
            scoreVal = CInt(Math.Round(2500.0F * levelScoreMult))
            title = String.Format(CultureInfo.InvariantCulture, "LV.{0} FINAL BOSS: GRAND SINGULARITY ALTER", _selectedGameLevel)
        ElseIf _playMode = PlayMode.EndlessMode AndAlso (_bossCount Mod 3 = 0) Then
            bossHp = CInt(Math.Round(CSng(460 + (_bossCount - 1) * 420) * 1.45F))
            radius = 50.0F
            speed = (76.0F + CSng(Math.Min(6, _bossCount - 1)) * 7.0F)
            contactDmg = 20 + Math.Min(16, (_bossCount - 1) * 3)
            expVal = 200 + (_bossCount - 1) * 35
            scoreVal = 1200 + (_bossCount - 1) * 300
            title = String.Format(CultureInfo.InvariantCulture, "OVERLORD BOSS #{0}: SINGULARITY ALTER", _bossCount \ 3)
        Else
            bossHp = CInt(Math.Round(CSng(460 + (_bossCount - 1) * 420) * levelHpMult))
            radius = 42.0F + CSng(Math.Min(4, _bossCount - 1)) * 3.0F
            speed = (76.0F + CSng(Math.Min(5, _bossCount - 1)) * 6.5F) * levelSpeedMult
            contactDmg = CInt(Math.Round(CSng(18 + (_bossCount - 1) * 4) * levelDmgMult))
            expVal = 120 + (_bossCount - 1) * 40
            scoreVal = CInt(Math.Round(CSng(600 + (_bossCount - 1) * 250) * levelScoreMult))
            Dim titles As String() = {"SHADOW ALTER", "CRIMSON LANCER"}
            title = String.Format(CultureInfo.InvariantCulture, "MINI-BOSS: {0}", titles((_bossCount - 1) Mod titles.Length))
        End If

        Dim boss As New EnemyEntity() With {
            .Id = _nextEnemyId,
            .Kind = EnemyKind.Boss,
            .IsFinalBoss = isFinalBoss,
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
            .BossAttackCooldown = Math.Max(1.8F, If(isFinalBoss, 2.8F, 3.6F) - CSng(lvlIdx) * 0.25F)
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

        ' 1. Excalibur Slash / Victory Beam
        Dim exLv As Integer = GetWeaponLevel(GameKeys.WeaponExcalibur)
        Dim hasBeam As Boolean = _player.Evolutions.Contains(GameKeys.EvoVictoryBeam)
        If exLv > 0 OrElse hasBeam Then
            _slashTimer -= dt
            If _slashTimer <= 0.0F Then
                Dim target As EnemyEntity = FindNearestEnemy(_player.X, _player.Y, If(hasBeam, 640.0F, 340.0F), False)
                Dim angle As Single = If(target IsNot Nothing,
                    MathF.Atan2(target.Y - _player.Y, target.X - _player.X),
                    _player.AimAngle)

                If hasBeam Then
                    _slashTimer = 1.65F * cdMult
                    Dim beamLength As Single = 620.0F * areaMult
                    Dim beamWidth As Single = 54.0F * areaMult
                    _projectiles.Add(New ProjectileEntity() With {
                        .Kind = ProjectileKind.VictoryBeam,
                        .X = _player.X,
                        .Y = _player.Y,
                        .Angle = angle,
                        .Length = beamLength,
                        .Width = beamWidth,
                        .Damage = CInt(Math.Round(115.0F * dmgMult)),
                        .Life = 0.38F,
                        .MaxLife = 0.38F,
                        .KnockbackForce = 160.0F,
                        .ColorPrimary = Color.FromArgb(255, 224, 90),
                        .ColorSecondary = Color.FromArgb(255, 250, 200)
                    })
                    TriggerScreenShake(0.16F, 4.5F)
                    SpawnParticles(_player.X + MathF.Cos(angle) * 28.0F, _player.Y + MathF.Sin(angle) * 28.0F, 12, Color.FromArgb(255, 230, 110), 210.0F)
                Else
                    _slashTimer = (1.25F - CSng(exLv - 1) * 0.10F) * cdMult
                    Dim slashRadius As Single = (74.0F + CSng(exLv - 1) * 9.0F) * areaMult
                    Dim slashDamage As Integer = CInt(Math.Round((28.0F + CSng(exLv - 1) * 10.0F) * dmgMult))

                    _projectiles.Add(New ProjectileEntity() With {
                        .Kind = ProjectileKind.SlashArc,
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

                    If exLv >= 5 Then
                        _projectiles.Add(New ProjectileEntity() With {
                            .Kind = ProjectileKind.SlashArc,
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

        ' 2. Mana Orb / Celestial Ring
        UpdateManaOrbs(dt, dmgMult, areaMult)

        ' 3. Partner Barrage / Unlimited Volley
        Dim pbLv As Integer = GetWeaponLevel(GameKeys.WeaponPartnerBarrage)
        Dim hasVolley As Boolean = _player.Evolutions.Contains(GameKeys.EvoUnlimitedVolley)
        If pbLv > 0 OrElse hasVolley Then
            _partnerTimer -= dt
            If _partnerTimer <= 0.0F Then
                If hasVolley Then
                    Dim targets As List(Of EnemyEntity) = FindNearestEnemies(_partner.X, _partner.Y, 640.0F, 4)
                    If targets.Count > 0 Then
                        _partnerTimer = 0.28F * cdMult
                        Dim volleyDmg As Integer = CInt(Math.Round(30.0F * dmgMult))
                        For Each t As EnemyEntity In targets
                            Dim ang As Single = MathF.Atan2(t.Y - _partner.Y, t.X - _partner.X)
                            _projectiles.Add(New ProjectileEntity() With {
                                .Kind = ProjectileKind.VolleyBolt,
                                .X = _partner.X,
                                .Y = _partner.Y,
                                .VelX = MathF.Cos(ang) * 680.0F,
                                .VelY = MathF.Sin(ang) * 680.0F,
                                .Angle = ang,
                                .Radius = 7.5F,
                                .Damage = volleyDmg,
                                .PierceLeft = 2,
                                .Life = 1.6F,
                                .MaxLife = 1.6F,
                                .KnockbackForce = 65.0F,
                                .ColorPrimary = Color.FromArgb(202, 145, 255),
                                .ColorSecondary = Color.FromArgb(245, 228, 255)
                            })
                        Next
                    Else
                        _partnerTimer = 0.12F
                    End If
                Else
                    Dim target As EnemyEntity = FindNearestEnemy(_partner.X, _partner.Y, 580.0F, False)
                    If target IsNot Nothing Then
                        _partnerTimer = (0.95F - CSng(pbLv - 1) * 0.11F) * cdMult
                        Dim baseAngle As Single = MathF.Atan2(target.Y - _partner.Y, target.X - _partner.X)
                        Dim boltCount As Integer = 1 + (pbLv \ 2)
                        Dim spreadStep As Single = 0.14F
                        Dim boltDmg As Integer = CInt(Math.Round((18.0F + CSng(pbLv - 1) * 6.0F) * dmgMult))
                        Dim pierce As Integer = If(pbLv >= 5, 2, 1)

                        For i As Integer = 0 To boltCount - 1
                            Dim offset As Single = (CSng(i) - CSng(boltCount - 1) / 2.0F) * spreadStep
                            Dim ang As Single = baseAngle + offset
                            _projectiles.Add(New ProjectileEntity() With {
                                .Kind = ProjectileKind.PartnerBolt,
                                .X = _partner.X,
                                .Y = _partner.Y,
                                .VelX = MathF.Cos(ang) * 520.0F,
                                .VelY = MathF.Sin(ang) * 520.0F,
                                .Angle = ang,
                                .Radius = 6.5F,
                                .Damage = boltDmg,
                                .PierceLeft = pierce,
                                .Life = 1.8F,
                                .MaxLife = 1.8F,
                                .KnockbackForce = 50.0F,
                                .ColorPrimary = Color.FromArgb(140, 215, 255),
                                .ColorSecondary = Color.White
                            })
                        Next
                    Else
                        _partnerTimer = 0.12F
                    End If
                End If
            End If
        End If

        ' 4. Command Nova / Grand Singularity
        Dim novaLv As Integer = GetWeaponLevel(GameKeys.WeaponCommandNova)
        Dim hasSingularity As Boolean = _player.Evolutions.Contains(GameKeys.EvoGrandSingularity)
        If novaLv > 0 OrElse hasSingularity Then
            _novaTimer -= dt
            If _novaTimer <= 0.0F Then
                If hasSingularity Then
                    _novaTimer = 2.4F * cdMult
                    _projectiles.Add(New ProjectileEntity() With {
                        .Kind = ProjectileKind.NovaRing,
                        .X = _player.X,
                        .Y = _player.Y,
                        .Length = 265.0F * areaMult,
                        .Width = 18.0F,
                        .Damage = CInt(Math.Round(88.0F * dmgMult)),
                        .Life = 0.50F,
                        .MaxLife = 0.50F,
                        .KnockbackForce = 360.0F,
                        .ColorPrimary = Color.FromArgb(255, 118, 72),
                        .ColorSecondary = Color.FromArgb(255, 232, 165)
                    })
                    TriggerScreenShake(0.32F, 10.0F)
                Else
                    _novaTimer = (3.2F - CSng(novaLv - 1) * 0.30F) * cdMult
                    _projectiles.Add(New ProjectileEntity() With {
                        .Kind = ProjectileKind.NovaRing,
                        .X = _player.X,
                        .Y = _player.Y,
                        .Length = (118.0F + CSng(novaLv - 1) * 18.0F) * areaMult,
                        .Width = 10.0F,
                        .Damage = CInt(Math.Round((26.0F + CSng(novaLv - 1) * 10.0F) * dmgMult)),
                        .Life = 0.36F,
                        .MaxLife = 0.36F,
                        .KnockbackForce = 145.0F,
                        .ColorPrimary = Color.FromArgb(245, 130, 82),
                        .ColorSecondary = Color.FromArgb(255, 215, 145)
                    })
                    TriggerScreenShake(0.18F, 5.0F)
                End If
            End If
        End If

        ' 5. Homing Spear / Crimson Piercer
        Dim spearLv As Integer = GetWeaponLevel(GameKeys.WeaponHomingSpear)
        Dim hasPiercer As Boolean = _player.Evolutions.Contains(GameKeys.EvoCrimsonPiercer)
        If spearLv > 0 OrElse hasPiercer Then
            _spearTimer -= dt
            If _spearTimer <= 0.0F Then
                If hasPiercer Then
                    _spearTimer = 0.95F * cdMult
                    Dim dmg As Integer = CInt(Math.Round(72.0F * dmgMult))
                    Dim target As EnemyEntity = FindNearestEnemy(_player.X, _player.Y, 760.0F, True)
                    Dim baseAngle As Single = If(target IsNot Nothing,
                        MathF.Atan2(target.Y - _player.Y, target.X - _player.X),
                        _player.AimAngle)

                    For i As Integer = 0 To 1
                        Dim ang As Single = baseAngle + If(i = 0, -0.18F, 0.18F)
                        _projectiles.Add(New ProjectileEntity() With {
                            .Kind = ProjectileKind.CrimsonPiercer,
                            .X = _player.X,
                            .Y = _player.Y,
                            .VelX = MathF.Cos(ang) * 700.0F,
                            .VelY = MathF.Sin(ang) * 700.0F,
                            .Angle = ang,
                            .Radius = 11.0F,
                            .Length = 34.0F,
                            .Damage = dmg,
                            .PierceLeft = 6,
                            .Life = 2.6F,
                            .MaxLife = 2.6F,
                            .HomingSpeed = 9.0F,
                            .PrioritizeBoss = True,
                            .KnockbackForce = 120.0F,
                            .ColorPrimary = Color.FromArgb(255, 58, 86),
                            .ColorSecondary = Color.FromArgb(255, 210, 215)
                        })
                    Next
                Else
                    _spearTimer = (1.65F - CSng(spearLv - 1) * 0.14F) * cdMult
                    Dim count As Integer = 1 + ((spearLv - 1) \ 2)
                    Dim dmg As Integer = CInt(Math.Round((24.0F + CSng(spearLv - 1) * 8.0F) * dmgMult))
                    Dim target As EnemyEntity = FindNearestEnemy(_player.X, _player.Y, 620.0F, False)
                    Dim baseAngle As Single = If(target IsNot Nothing,
                        MathF.Atan2(target.Y - _player.Y, target.X - _player.X),
                        _player.AimAngle)

                    For i As Integer = 0 To count - 1
                        Dim offset As Single = (CSng(i) - CSng(count - 1) / 2.0F) * 0.25F
                        Dim ang As Single = baseAngle + offset
                        _projectiles.Add(New ProjectileEntity() With {
                            .Kind = ProjectileKind.HomingSpear,
                            .X = _player.X,
                            .Y = _player.Y,
                            .VelX = MathF.Cos(ang) * 440.0F,
                            .VelY = MathF.Sin(ang) * 440.0F,
                            .Angle = ang,
                            .Radius = 9.0F,
                            .Length = 26.0F,
                            .Damage = dmg,
                            .PierceLeft = 1,
                            .Life = 2.4F,
                            .MaxLife = 2.4F,
                            .HomingSpeed = 5.5F,
                            .PrioritizeBoss = False,
                            .KnockbackForce = 75.0F,
                            .ColorPrimary = Color.FromArgb(235, 92, 118),
                            .ColorSecondary = Color.FromArgb(255, 228, 232)
                        })
                    Next
                End If
            End If
        End If
    End Sub

    Private Sub GetManaOrbParams(ByRef orbCount As Integer, ByRef orbitRadius As Single, ByRef orbSpeed As Single, ByRef orbSize As Single, ByRef damage As Integer, ByRef rehitCooldown As Single, ByRef knockback As Single, dmgMult As Single, areaMult As Single)
        Dim hasRing As Boolean = _player.Evolutions.Contains(GameKeys.EvoCelestialRing)
        Dim lv As Integer = GetWeaponLevel(GameKeys.WeaponManaOrb)

        If hasRing Then
            orbCount = 8
            orbitRadius = 142.0F * areaMult
            orbSpeed = 5.4F
            orbSize = 14.0F
            damage = CInt(Math.Round(42.0F * dmgMult))
            rehitCooldown = 0.22F
            knockback = 130.0F
        ElseIf lv > 0 Then
            orbCount = 1 + lv
            orbitRadius = (86.0F + CSng(lv - 1) * 8.0F) * areaMult
            orbSpeed = 2.8F + CSng(lv - 1) * 0.35F
            orbSize = 11.0F + CSng(lv)
            damage = CInt(Math.Round((14.0F + CSng(lv - 1) * 6.0F) * dmgMult))
            rehitCooldown = 0.42F
            knockback = 55.0F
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
                    DamageEnemy(enemy, eIdx, damage, kbDirX * knockback, kbDirY * knockback, _player.Evolutions.Contains(GameKeys.EvoCelestialRing), If(_player.Evolutions.Contains(GameKeys.EvoCelestialRing), GameKeys.EvoCelestialRing, GameKeys.WeaponManaOrb))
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
        For pIdx As Integer = _projectiles.Count - 1 To 0 Step -1
            Dim proj As ProjectileEntity = _projectiles(pIdx)
            proj.Life -= dt
            If proj.Life <= 0.0F Then
                _projectiles.RemoveAt(pIdx)
                Continue For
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
                    DamageEnemy(enemy, eIdx, proj.Damage, (dx / dist) * proj.KnockbackForce, (dy / dist) * proj.KnockbackForce, False, GameKeys.WeaponExcalibur)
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
                DamageEnemy(enemy, eIdx, proj.Damage, MathF.Cos(proj.Angle) * proj.KnockbackForce, MathF.Sin(proj.Angle) * proj.KnockbackForce, True, GameKeys.EvoVictoryBeam)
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
                DamageEnemy(enemy, eIdx, proj.Damage, (dx / dist) * proj.KnockbackForce, (dy / dist) * proj.KnockbackForce, proj.KnockbackForce > 200.0F, GetSourceNameForProjectile(proj.Kind))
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
                DamageEnemy(enemy, eIdx, proj.Damage, kbX, kbY, proj.Kind = ProjectileKind.CrimsonPiercer, GetSourceNameForProjectile(proj.Kind))

                proj.PierceLeft -= 1
                If proj.PierceLeft <= 0 Then
                    _projectiles.RemoveAt(projIndex)
                    Return
                End If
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
        Dim gained As Single = amount * (GetCurrentServantClass().NpGainMult + 0.12F * CSng(_highScore.MetaNpLevel))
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

        Dim preset As StarterPreset = GameKeys.StarterPresets(Math.Clamp(_selectedPresetIndex, 0, GameKeys.StarterPresets.Length - 1))
        Dim accentCol As Color = preset.AccentColor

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

        Dim npDmg As Integer = CInt(Math.Round((180.0F + CSng(_player.Level) * 18.0F) * GetDamageMultiplier()))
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
                DamageEnemy(enemy, eIdx, npDmg, nx * 280.0F, ny * 280.0F, True, "Noble Phantasm")
                If _gameState <> GameState.Playing Then
                    Exit For
                End If
            End If
        Next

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
            Case ProjectileKind.VictoryBeam : Return GameKeys.EvoVictoryBeam
            Case ProjectileKind.PartnerBolt : Return GameKeys.WeaponPartnerBarrage
            Case ProjectileKind.VolleyBolt : Return GameKeys.EvoUnlimitedVolley
            Case ProjectileKind.HomingSpear : Return GameKeys.WeaponHomingSpear
            Case ProjectileKind.CrimsonPiercer : Return GameKeys.EvoCrimsonPiercer
            Case ProjectileKind.NovaRing
                Return If(_player.Evolutions.Contains(GameKeys.EvoGrandSingularity), GameKeys.EvoGrandSingularity, GameKeys.WeaponCommandNova)
            Case Else : Return "Other"
        End Select
    End Function

    Private Sub DamageEnemy(enemy As EnemyEntity, enemyIndex As Integer, amount As Integer, kbX As Single, kbY As Single, isBig As Boolean, Optional sourceName As String = "")
        Dim cls As ServantClassSpec = GetCurrentServantClass()
        Dim isCrit As Boolean = (cls.CritChance > 0.0F AndAlso _rng.NextDouble() < CDbl(cls.CritChance))
        Dim finalAmount As Integer = If(isCrit, CInt(Math.Round(CSng(amount) * 1.75F)), amount)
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

        If enemy.HP <= 0 Then
            HandleEnemyDeath(enemy, enemyIndex)
        End If
    End Sub

    Private Sub HandleEnemyDeath(enemy As EnemyEntity, enemyIndex As Integer)
        _killCount += 1
        _score += enemy.ScoreValue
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

        _player.HP = Math.Max(0, _player.HP - amount)
        _player.InvulnTimer = 0.65F
        TriggerScreenShake(0.22F, 8.0F)

        _damageTexts.Add(New DamageTextEntity() With {
            .X = _player.X,
            .Y = _player.Y - 26.0F,
            .Text = String.Format(CultureInfo.InvariantCulture, "-{0}", amount),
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
                _isNewRecord = ScoreManager.TryUpdateHighScore(_score, _elapsedTime, _killCount, _highScore)
                _lastEarnedQP = ScoreManager.AwardRunQP(_highScore, _score, _killCount, _elapsedTime, False)
                SoundManager.PlayGameOver()
                _gameState = GameState.GameOver
                _pressedKeys.Clear()
            End If
        End If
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
                            If e.BossAttackIsDash Then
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
                        If e.BossAttackCooldown <= 0.0F AndAlso dist <= 540.0F Then
                            e.BossAttackIsDash = (_rng.Next(2) = 0)
                            e.BossAttackState = BossAttackPhase.Telegraphing
                            e.BossAttackDuration = 0.8F
                            e.BossAttackTimer = 0.8F

                            If e.BossAttackIsDash AndAlso dist > 1.0F Then
                                e.BossDashDirX = dx / dist
                                e.BossDashDirY = dy / dist
                                Dim dashDist As Single = If(e.IsFinalBoss, 310.0F, 240.0F)
                                e.BossTargetX = Math.Clamp(e.X + e.BossDashDirX * dashDist, 50.0F, WorldWidth - 50.0F)
                                e.BossTargetY = Math.Clamp(e.Y + e.BossDashDirY * dashDist, 50.0F, WorldHeight - 50.0F)
                                e.BossBlastRadius = e.Radius + 34.0F
                            Else
                                e.BossAttackIsDash = False
                                e.BossTargetX = _player.X
                                e.BossTargetY = _player.Y
                                e.BossBlastRadius = If(e.IsFinalBoss, 150.0F, 118.0F)
                            End If
                        End If
                End Select
            ElseIf e.Kind = EnemyKind.Ranged Then
                Dim freezeSlow As Single = If(e.FreezeTimer > 0.0F, 0.35F, 1.0F)
                If dist > 290.0F AndAlso dist > 0.001F Then
                    e.X += (dx / dist) * e.Speed * freezeSlow * dt
                    e.Y += (dy / dist) * e.Speed * freezeSlow * dt
                ElseIf dist < 175.0F AndAlso dist > 1.0F Then
                    e.X = Math.Clamp(e.X - (dx / dist) * e.Speed * 0.45F * freezeSlow * dt, e.Radius, WorldWidth - e.Radius)
                    e.Y = Math.Clamp(e.Y - (dy / dist) * e.Speed * 0.45F * freezeSlow * dt, e.Radius, WorldHeight - e.Radius)
                End If
                e.FacingLeft = (dx < 0.0F)

                e.AttackCooldown -= dt * If(e.FreezeTimer > 0.0F, 0.45F, 1.0F)
                If e.AttackCooldown <= 0.0F AndAlso dist <= 460.0F AndAlso dist > 1.0F AndAlso _enemyProjectiles.Count < MaxEnemyProjectiles Then
                    Dim projSpd As Single = 225.0F + Math.Min(75.0F, CSng(GetLevelDifficultyIndex()) * 14.0F)
                    _enemyProjectiles.Add(New EnemyProjectileEntity() With {
                        .X = e.X,
                        .Y = e.Y,
                        .VelX = (dx / dist) * projSpd,
                        .VelY = (dy / dist) * projSpd,
                        .Radius = 7.5F,
                        .Damage = Math.Max(8, e.ContactDamage),
                        .Life = 3.4F,
                        .Color = Color.FromArgb(255, 72, 118)
                    })
                    SpawnParticles(e.X, e.Y, 3, Color.FromArgb(255, 115, 225), 95.0F)
                    e.AttackCooldown = Math.Max(1.45F, 2.55F - CSng(GetLevelDifficultyIndex()) * 0.14F)
                End If
            Else
                If dist > 0.001F Then
                    Dim freezeSlow As Single = If(e.FreezeTimer > 0.0F, 0.35F, 1.0F)
                    e.X += (dx / dist) * e.Speed * freezeSlow * dt
                    e.Y += (dy / dist) * e.Speed * freezeSlow * dt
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

        ' Gentle separation with AABB early-out so enemies do not collapse onto one pixel
        For i As Integer = 0 To count - 2
            Dim a As EnemyEntity = _enemies(i)
            For j As Integer = i + 1 To count - 1
                Dim b As EnemyEntity = _enemies(j)
                Dim minDist As Single = (a.Radius + b.Radius) * 0.78F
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
                    Dim push As Single = (minDist - d) * 0.45F
                    Dim nx As Single = dx / d
                    Dim ny As Single = dy / d
                    a.X -= nx * push
                    a.Y -= ny * push
                    b.X += nx * push
                    b.Y += ny * push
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

    Private Sub CompleteStageVictory()
        _escapePhaseActive = False
        _escapePortal.IsActive = False
        _isNewRecord = ScoreManager.TryUpdateHighScore(_score, _elapsedTime, _killCount, _highScore)
        If _playMode = PlayMode.LevelMode Then
            ScoreManager.TryUpdateLevelCleared(_selectedGameLevel, _highScore)
        End If
        _lastEarnedQP = ScoreManager.AwardRunQP(_highScore, _score, _killCount, _elapsedTime, True)
        SoundManager.PlayVictory()
        _gameState = GameState.Victory
        _pressedKeys.Clear()
        _dashRequested = False
    End Sub

    Private Sub OpenTreasureChest(rewardCount As Integer)
        _chestRewards.Clear()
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
                            .Title = String.Format(CultureInfo.InvariantCulture, "{0}  Lv.{1}", picked.Title, picked.NextLevel),
                            .Category = "WEAPON",
                            .DetailText = picked.Description,
                            .ShortCode = GameKeys.GetItemShortCode(picked.TargetKey),
                            .AccentColor = picked.AccentColor,
                            .IsEvolution = False
                        })
                    Case UpgradeKind.Passive
                        _player.Passives(picked.TargetKey) = picked.NextLevel
                        _chestRewards.Add(New ChestRewardItem() With {
                            .Title = String.Format(CultureInfo.InvariantCulture, "{0}  Lv.{1}", picked.Title, picked.NextLevel),
                            .Category = "PASSIVE",
                            .DetailText = picked.Description,
                            .ShortCode = GameKeys.GetItemShortCode(picked.TargetKey),
                            .AccentColor = picked.AccentColor,
                            .IsEvolution = False
                        })
                    Case UpgradeKind.Evolution
                        _player.Evolutions.Add(picked.TargetKey)
                        ShowFloatingBanner("NOBLE PHANTASM EVOLVED!", picked.AccentColor, Color.FromArgb(48, 32, 18), 2.2F)
                        _chestRewards.Add(New ChestRewardItem() With {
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

        _upgradeOptions.Clear()
        _selectedChestRewardIndex = 0
        _chestFlashTimer = 0.35F
        TriggerScreenShake(0.24F, 6.0F)
        SoundManager.PlayLevelUp()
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
            Case UpgradeKind.Passive
                _player.Passives(opt.TargetKey) = opt.NextLevel
            Case UpgradeKind.Evolution
                _player.Evolutions.Add(opt.TargetKey)
                SpawnParticles(_player.X, _player.Y, 24, opt.AccentColor, 220.0F)
                TriggerScreenShake(0.22F, 5.5F)
                ShowFloatingBanner("NOBLE PHANTASM EVOLVED!", opt.AccentColor, Color.FromArgb(48, 32, 18), 2.2F)
                _damageTexts.Add(New DamageTextEntity() With {
                    .X = _player.X,
                    .Y = _player.Y - 34.0F,
                    .Text = opt.Title.ToUpperInvariant() & "!",
                    .Color = opt.AccentColor,
                    .IsCritOrBig = True,
                    .Life = 1.2F,
                    .MaxLife = 1.2F
                })
            Case UpgradeKind.Consumable
                _player.HP = Math.Min(_player.MaxHP, _player.HP + 30)
                _score += 500
                _damageTexts.Add(New DamageTextEntity() With {
                    .X = _player.X,
                    .Y = _player.Y - 26.0F,
                    .Text = "+30 HP  +500",
                    .Color = Color.FromArgb(255, 220, 95),
                    .IsCritOrBig = True
                })
        End Select

        _upgradeOptions.Clear()
        If _player.Exp >= _player.ExpToNext Then
            TriggerNextLevelUp()
        Else
            _gameState = GameState.Playing
        End If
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

        If _gameState = GameState.MainMenu OrElse _gameState = GameState.PlayerSelect OrElse _gameState = GameState.Shop Then
            If ClientSize.Width <= 1 OrElse ClientSize.Height <= 1 Then
                Return
            End If
            g.CompositingQuality = CompositingQuality.HighSpeed
            g.InterpolationMode = InterpolationMode.HighQualityBilinear
            g.PixelOffsetMode = PixelOffsetMode.HighQuality
            g.SmoothingMode = SmoothingMode.AntiAlias
            Select Case _gameState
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

        Dim isCelestial As Boolean = _player.Evolutions.Contains(GameKeys.EvoCelestialRing)
        If isCelestial Then
            Using ringPen As New Pen(Color.FromArgb(95, 110, 228, 255), 3.0F)
                g.DrawEllipse(ringPen, _player.X - orbitRadius, _player.Y - orbitRadius, orbitRadius * 2.0F, orbitRadius * 2.0F)
            End Using
        Else
            Using ringPen As New Pen(Color.FromArgb(35, 95, 195, 255), 1.2F)
                g.DrawEllipse(ringPen, _player.X - orbitRadius, _player.Y - orbitRadius, orbitRadius * 2.0F, orbitRadius * 2.0F)
            End Using
        End If

        Dim outerColor As Color = If(isCelestial, Color.FromArgb(115, 232, 255), Color.FromArgb(88, 175, 255))
        Using glowBrush As New SolidBrush(Color.FromArgb(85, outerColor)),
              coreBrush As New SolidBrush(outerColor),
              centerBrush As New SolidBrush(Color.White)
            For i As Integer = 0 To orbCount - 1
                Dim ang As Single = _manaOrbAngle + CSng(i) * (MathF.PI * 2.0F / CSng(orbCount))
                Dim ox As Single = _player.X + MathF.Cos(ang) * orbitRadius
                Dim oy As Single = _player.Y + MathF.Sin(ang) * orbitRadius

                g.FillEllipse(glowBrush, ox - orbSize * 1.45F, oy - orbSize * 1.45F, orbSize * 2.9F, orbSize * 2.9F)
                g.FillEllipse(coreBrush, ox - orbSize, oy - orbSize, orbSize * 2.0F, orbSize * 2.0F)
                g.FillEllipse(centerBrush, ox - orbSize * 0.42F, oy - orbSize * 0.42F, orbSize * 0.84F, orbSize * 0.84F)
            Next
        End Using
    End Sub

    Private Sub DrawBossTelegraphs(g As Graphics)
        For Each enemy As EnemyEntity In _enemies
            If enemy.Kind <> EnemyKind.Boss OrElse enemy.BossAttackState <> BossAttackPhase.Telegraphing Then
                Continue For
            End If

            Dim dur As Single = Math.Max(0.05F, enemy.BossAttackDuration)
            Dim progress As Single = Math.Clamp(1.0F - (enemy.BossAttackTimer / dur), 0.0F, 1.0F)
            Dim r As Single = enemy.BossBlastRadius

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
            Dim curR As Single = Math.Max(6.0F, fx.MaxRadius * (0.25F + 0.75F * (1.0F - ratio)))
            Dim alpha As Integer = CInt(Math.Round(220.0F * ratio))
            Using fxBrush As New SolidBrush(Color.FromArgb(CInt(alpha * 0.25F), fx.Color)),
                  fxPen As New Pen(Color.FromArgb(alpha, fx.Color), 4.0F * ratio + 1.5F)
                g.FillEllipse(fxBrush, fx.X - curR, fx.Y - curR, curR * 2.0F, curR * 2.0F)
                g.DrawEllipse(fxPen, fx.X - curR, fx.Y - curR, curR * 2.0F, curR * 2.0F)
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
        Dim savedState As GraphicsState = g.Save()
        g.TranslateTransform(x, y)
        g.ScaleTransform(If(facingLeft, -1.32F, 1.32F), 1.32F)

        Using auraPen As New Pen(Color.FromArgb(130, 185, 138, 255), 1.8F),
              cloakBrush As New SolidBrush(Color.FromArgb(128, 86, 202)),
              trimBrush As New SolidBrush(Color.FromArgb(228, 232, 248)),
              skinBrush As New SolidBrush(Color.FromArgb(255, 228, 212)),
              hairBrush As New SolidBrush(Color.FromArgb(204, 182, 242)),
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

        Using skirtBrush As New SolidBrush(Color.FromArgb(44, 96, 198)),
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
                    Using outerPen As New Pen(Color.FromArgb(CInt(alpha * 0.7F), proj.ColorPrimary), 14.0F),
                          innerPen As New Pen(Color.FromArgb(alpha, proj.ColorSecondary), 5.0F)
                        outerPen.StartCap = LineCap.Round
                        outerPen.EndCap = LineCap.Round
                        innerPen.StartCap = LineCap.Round
                        innerPen.EndCap = LineCap.Round
                        g.DrawArc(outerPen, rect, degCenter - 68.0F, 136.0F)
                        g.DrawArc(innerPen, rect, degCenter - 60.0F, 120.0F)
                    End Using

                Case ProjectileKind.VictoryBeam
                    Dim savedState As GraphicsState = g.Save()
                    g.TranslateTransform(proj.X, proj.Y)
                    g.RotateTransform(proj.Angle * (180.0F / MathF.PI))
                    Dim beamWidth As Single = proj.Width * (0.6F + 0.4F * lifeRatio)
                    Using outerBrush As New SolidBrush(Color.FromArgb(CInt(alpha * 0.55F), proj.ColorPrimary)),
                          coreBrush As New SolidBrush(Color.FromArgb(alpha, proj.ColorSecondary)),
                          flareBrush As New SolidBrush(Color.FromArgb(alpha, 255, 250, 210))
                        g.FillRectangle(outerBrush, 0.0F, -beamWidth * 0.5F, proj.Length, beamWidth)
                        g.FillRectangle(coreBrush, 0.0F, -beamWidth * 0.24F, proj.Length, beamWidth * 0.48F)
                        g.FillEllipse(flareBrush, -16.0F, -beamWidth * 0.6F, 36.0F, beamWidth * 1.2F)
                    End Using
                    g.Restore(savedState)

                Case ProjectileKind.NovaRing
                    Dim currentRadius As Single = Math.Max(4.0F, proj.Length * (1.0F - lifeRatio))
                    Using fillBrush As New SolidBrush(Color.FromArgb(CInt(alpha * 0.22F), proj.ColorPrimary)),
                          ringPen As New Pen(Color.FromArgb(alpha, proj.ColorSecondary), Math.Max(2.0F, proj.Width * lifeRatio))
                        g.FillEllipse(fillBrush, proj.X - currentRadius, proj.Y - currentRadius, currentRadius * 2.0F, currentRadius * 2.0F)
                        g.DrawEllipse(ringPen, proj.X - currentRadius, proj.Y - currentRadius, currentRadius * 2.0F, currentRadius * 2.0F)
                    End Using

                Case ProjectileKind.HomingSpear, ProjectileKind.CrimsonPiercer
                    Dim savedState As GraphicsState = g.Save()
                    g.TranslateTransform(proj.X, proj.Y)
                    g.RotateTransform(proj.Angle * (180.0F / MathF.PI))
                    Dim len As Single = proj.Length
                    Dim halfH As Single = If(proj.Kind = ProjectileKind.CrimsonPiercer, 6.5F, 4.5F)
                    Dim spearPts As PointF() = {
                        New PointF(len * 0.6F, 0.0F),
                        New PointF(-len * 0.4F, -halfH),
                        New PointF(-len * 0.22F, 0.0F),
                        New PointF(-len * 0.4F, halfH)
                    }
                    Using glowPen As New Pen(Color.FromArgb(115, proj.ColorPrimary), 5.0F),
                          spearBrush As New SolidBrush(proj.ColorPrimary),
                          corePen As New Pen(proj.ColorSecondary, 1.8F)
                        g.DrawLine(glowPen, -len * 0.85F, 0.0F, 0.0F, 0.0F)
                        g.FillPolygon(spearBrush, spearPts)
                        g.DrawLine(corePen, -len * 0.25F, 0.0F, len * 0.5F, 0.0F)
                    End Using
                    g.Restore(savedState)

                Case Else
                    Using glowBrush As New SolidBrush(Color.FromArgb(95, proj.ColorPrimary)),
                          coreBrush As New SolidBrush(proj.ColorPrimary),
                          innerBrush As New SolidBrush(proj.ColorSecondary)
                        Dim r As Single = proj.Radius
                        g.FillEllipse(glowBrush, proj.X - r * 1.55F, proj.Y - r * 1.55F, r * 3.1F, r * 3.1F)
                        g.FillEllipse(coreBrush, proj.X - r, proj.Y - r, r * 2.0F, r * 2.0F)
                        g.FillEllipse(innerBrush, proj.X - r * 0.45F, proj.Y - r * 0.45F, r * 0.9F, r * 0.9F)
                    End Using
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
                    displaySecs = Math.Max(0, 180 - CInt(Math.Floor(_elapsedTime)))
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

            Dim cls As ServantClassSpec = GetCurrentServantClass()
            Dim clsRect As New RectangleF(w - 80.0F, 172.0F, 68.0F, 18.0F)
            Using clsBg As New SolidBrush(Color.FromArgb(225, 16, 22, 38)),
                  clsBorder As New Pen(cls.AccentColor, 1.3F),
                  clsBrush As New SolidBrush(cls.AccentColor)
                g.FillRectangle(clsBg, clsRect)
                g.DrawRectangle(clsBorder, clsRect.X, clsRect.Y, clsRect.Width, clsRect.Height)
                g.DrawString(cls.Name.ToUpperInvariant(), gutsFont, clsBrush, clsRect, centerFmt)
            End Using
        End Using

        ' Boss Warning Banner & Floating Notification Banners
        Dim nextBannerY As Single = 62.0F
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
                Dim modeInfo As String = If(_playMode = PlayMode.EndlessMode, L("ENDLESS MODE", "MODE TAK TERBATAS"), String.Format(CultureInfo.InvariantCulture, "LEVEL {0}  •  {1}", _selectedGameLevel, GetCurrentStage().Name))
                g.DrawString(modeInfo, subFont, cyanBrush, New RectangleF(0.0F, ribbonY + ribbonH * 0.64F, w, ribbonH * 0.32F), centerFmt)
            End If
        End Using
    End Sub

    Private Sub DrawNpCutInOverlay(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)
        Dim t As Single = Math.Clamp(1.0F - (_player.NpCutInTimer / Math.Max(0.01F, _player.NpCutInMax)), 0.0F, 1.0F)

        Dim preset As StarterPreset = GameKeys.StarterPresets(Math.Clamp(_selectedPresetIndex, 0, GameKeys.StarterPresets.Length - 1))
        Dim accentCol As Color = preset.AccentColor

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

    Private Sub DrawLoadoutPanel(g As Graphics, startX As Single, startY As Single, scale As Single, showScoreBar As Boolean)
        Dim uniqueSize As Single = 52.0F * scale
        Dim slotSize As Single = 23.0F * scale
        Dim gap As Single = 4.0F * scale

        Dim preset As StarterPreset = GameKeys.StarterPresets(Math.Clamp(_selectedPresetIndex, 0, GameKeys.StarterPresets.Length - 1))
        Dim uniqueKey As String = preset.PrimaryWeaponKey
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
            g.DrawString(uniqueCode, uCodeFont, whiteBrush, New RectangleF(uRect.X, uRect.Y + 4.0F * scale, uRect.Width, uRect.Height * 0.56F), centerFmt)
            Dim uLvStr As String = If(uniqueEvolved, "MAX*", String.Format(CultureInfo.InvariantCulture, "Lv.{0}", Math.Max(1, uniqueLv)))
            g.DrawString(uLvStr, uLvFont, goldBrush, New RectangleF(uRect.X, uRect.Bottom - 16.0F * scale, uRect.Width, 14.0F * scale), centerFmt)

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
                          textBrush As New SolidBrush(Color.White),
                          lvBrush As New SolidBrush(borderColor)
                        g.FillRectangle(fillBrush, slotRect)
                        g.FillRectangle(tintBrush, slotRect)
                        g.DrawRectangle(borderPen, slotRect.X, slotRect.Y, slotRect.Width, slotRect.Height)
                        g.DrawString(code, smallFont, textBrush, New RectangleF(sx, sy + 1.0F, slotSize, slotSize * 0.56F), centerFmt)
                        Dim lvText As String = If(isEvolved, "MAX", String.Format(CultureInfo.InvariantCulture, "L{0}", lv))
                        g.DrawString(lvText, smallFont, lvBrush, New RectangleF(sx, sy + slotSize * 0.52F, slotSize, slotSize * 0.44F), centerFmt)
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
                    g.DrawString(GameKeys.GetItemShortCode(opt.TargetKey), cardTitleFont, whiteBrush, iconRect, centerFmt)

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
                        g.DrawString(item.ShortCode, codeFont, whiteBrush, iRect, centerFmt)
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
            bg.SmoothingMode = SmoothingMode.AntiAlias
            Dim w As Single = CSng(sz.Width)
            Dim h As Single = CSng(sz.Height)
            Dim fullRect As New RectangleF(0.0F, 0.0F, w, h)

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

            Using gridPen As New Pen(Color.FromArgb(30, 212, 238, 255), 1.0F),
                  scanPen As New Pen(Color.FromArgb(18, 255, 255, 255), 1.0F)
                Dim stepSize As Single = 56.0F
                Dim maxSpan As Single = w + h
                For d As Single = -h To maxSpan Step stepSize
                    bg.DrawLine(gridPen, d, 0.0F, d + h, h)
                    bg.DrawLine(gridPen, d + h, 0.0F, d, h)
                Next
                For sy As Single = 60.0F To h * 0.72F Step 8.0F
                    bg.DrawLine(scanPen, 0.0F, sy, w, sy)
                Next
            End Using

            Dim cx As Single = w * 0.30F
            Dim cy As Single = h * 0.54F
            Dim radius As Single = Math.Clamp(Math.Min(w, h) * 0.33F, 155.0F, 260.0F)
            Dim globeRect As New RectangleF(cx - radius, cy - radius, radius * 2.0F, radius * 2.0F)

            Using outerGlow1 As New SolidBrush(Color.FromArgb(38, 80, 195, 255)),
                  outerGlow2 As New SolidBrush(Color.FromArgb(68, 125, 225, 255)),
                  globeGrad As New LinearGradientBrush(globeRect, Color.FromArgb(228, 72, 182, 255), Color.FromArgb(238, 12, 68, 168), LinearGradientMode.ForwardDiagonal),
                  rimPen As New Pen(Color.FromArgb(175, 195, 242, 255), 2.6F),
                  latPen As New Pen(Color.FromArgb(62, 220, 248, 255), 1.2F),
                  landBrush As New SolidBrush(Color.FromArgb(68, 218, 248, 255)),
                  specBrush As New SolidBrush(Color.FromArgb(72, 255, 255, 255))

                bg.FillEllipse(outerGlow1, cx - radius * 1.16F, cy - radius * 1.16F, radius * 2.32F, radius * 2.32F)
                bg.FillEllipse(outerGlow2, cx - radius * 1.07F, cy - radius * 1.07F, radius * 2.14F, radius * 2.14F)
                bg.FillEllipse(globeGrad, globeRect)

                Using globePath As New GraphicsPath()
                    globePath.AddEllipse(globeRect)
                    Dim savedGlobe As GraphicsState = bg.Save()
                    bg.SetClip(globePath)

                    bg.FillEllipse(landBrush, cx - radius * 0.55F, cy - radius * 0.52F, radius * 0.85F, radius * 0.42F)
                    bg.FillEllipse(landBrush, cx - radius * 0.80F, cy + radius * 0.08F, radius * 0.72F, radius * 0.36F)
                    bg.FillEllipse(landBrush, cx + radius * 0.15F, cy + radius * 0.12F, radius * 0.78F, radius * 0.40F)

                    For i As Integer = -2 To 2
                        Dim latY As Single = cy + CSng(i) * (radius * 0.28F)
                        Dim halfW As Single = MathF.Sqrt(Math.Max(1.0F, radius * radius - (latY - cy) * (latY - cy)))
                        bg.DrawArc(latPen, cx - halfW, latY - radius * 0.10F, halfW * 2.0F, radius * 0.20F, 0.0F, 180.0F)
                    Next
                    bg.DrawEllipse(latPen, cx - radius * 0.48F, cy - radius, radius * 0.96F, radius * 2.0F)
                    bg.FillEllipse(specBrush, cx - radius * 0.62F, cy - radius * 0.72F, radius * 0.72F, radius * 0.44F)

                    bg.Restore(savedGlobe)
                End Using

                bg.DrawEllipse(rimPen, globeRect)
            End Using

            Dim mistRect As New RectangleF(0.0F, h * 0.66F, w, h * 0.34F)
            Using mistGrad As New LinearGradientBrush(mistRect, Color.FromArgb(0, 245, 250, 255), Color.FromArgb(228, 244, 249, 255), LinearGradientMode.Vertical)
                bg.FillRectangle(mistGrad, mistRect)
            End Using
        End Using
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

    Private Sub DrawMainMenu(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        Dim cls As ServantClassSpec = GetCurrentServantClass()
        Dim preset As StarterPreset = GameKeys.StarterPresets(Math.Clamp(_selectedPresetIndex, 0, GameKeys.StarterPresets.Length - 1))
        Dim stage As StageTheme = GetCurrentStage()

        ' Reset unused rects from legacy layout
        _modeLevelRect = RectangleF.Empty
        _modeEndlessRect = RectangleF.Empty
        _playerPrevRect = RectangleF.Empty
        _playerNextRect = RectangleF.Empty
        _partnerPrevRect = RectangleF.Empty
        _partnerNextRect = RectangleF.Empty
        _randomSpriteRect = RectangleF.Empty

        Using topHeaderFont As New Font("Segoe UI", 13.5F, FontStyle.Bold),
              screenTitleFont As New Font("Segoe UI", 14.5F, FontStyle.Bold),
              subHeaderFont As New Font("Segoe UI", 7.4F, FontStyle.Bold),
              cardHeadFont As New Font("Segoe UI", 10.2F, FontStyle.Bold),
              cardSubFont As New Font("Segoe UI", 8.2F, FontStyle.Regular),
              badgeFont As New Font("Segoe UI", 8.4F, FontStyle.Bold),
              statFont As New Font("Segoe UI", 8.5F, FontStyle.Bold),
              smallFont As New Font("Segoe UI", 7.4F, FontStyle.Bold),
              pillFont As New Font("Segoe UI", 11.5F, FontStyle.Bold),
              pillSubFont As New Font("Segoe UI", 7.4F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 222, 84)),
              navyBrush As New SolidBrush(Color.FromArgb(16, 36, 82)),
              cyanBrush As New SolidBrush(Color.FromArgb(128, 228, 255)),
              whiteBrush As New SolidBrush(Color.White),
              mutedBrush As New SolidBrush(Color.FromArgb(196, 214, 238)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              leftFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center},
              rightFmt As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}

            ' 1. Top Metallic Silver-Blue Header Bar
            Dim headerH As Single = 52.0F
            Dim headerRect As New RectangleF(0.0F, 0.0F, w, headerH)
            Using headerGrad As New LinearGradientBrush(headerRect, Color.FromArgb(236, 232, 240, 252), Color.FromArgb(215, 168, 198, 234), LinearGradientMode.Horizontal),
                  headerBorder As New Pen(Color.FromArgb(220, 48, 86, 148), 2.0F),
                  headerShine As New Pen(Color.FromArgb(190, 255, 255, 255), 1.4F)
                g.FillRectangle(headerGrad, headerRect)
                g.DrawLine(headerShine, 0.0F, 1.0F, w, 1.0F)
                g.DrawLine(headerBorder, 0.0F, headerH, w, headerH)
            End Using

            g.DrawString("FATE / FINAL JOURNEY", topHeaderFont, navyBrush, 20.0F, 7.0F)
            Dim activeCfgText As String = String.Format(CultureInfo.InvariantCulture, "{0}: {1}   •   PRESET: {2}   •   BEST: {3:N0}", L("CLASS", "KELAS"), cls.Name.ToUpperInvariant(), preset.Title.ToUpperInvariant(), _highScore.BestScore)
            g.DrawString(activeCfgText, subHeaderFont, navyBrush, 21.0F, 31.0F)

            ' Right-aligned Screen Title + Language Toggle + Mute Button
            Dim termRect As New RectangleF(w - 318.0F, 4.0F, 204.0F, 26.0F)
            g.DrawString("TERMINAL", screenTitleFont, navyBrush, New RectangleF(termRect.X + 1.5F, termRect.Y + 1.5F, termRect.Width, termRect.Height), rightFmt)
            g.DrawString("TERMINAL", screenTitleFont, whiteBrush, termRect, rightFmt)
            g.DrawString(L("CHALDEA COMMAND", "MARKAS CHALDEA"), subHeaderFont, navyBrush, New RectangleF(w - 318.0F, 31.0F, 204.0F, 16.0F), rightFmt)
            DrawLanguageButton(g, New RectangleF(w - 102.0F, 7.0F, 46.0F, 38.0F))
            DrawMuteButton(g, New RectangleF(w - 50.0F, 7.0F, 38.0F, 38.0F))

            ' 2. Center-Left Hero Chibi Showcase in front of CHALDEAS
            Dim heroX As Single = w * 0.29F
            Dim heroFloorY As Single = h * 0.72F
            Dim heroSize As Single = Math.Clamp(h * 0.36F, 195.0F, 275.0F)
            Dim partnerSize As Single = heroSize * 0.62F
            Dim partnerX As Single = heroX + heroSize * 0.42F
            Dim partnerFloorY As Single = heroFloorY - 14.0F

            Dim phaseP As Single = _menuAnimTime * 2.4F
            Dim phasePt As Single = _menuAnimTime * 2.4F + 1.4F
            Dim menuPartnerVar As SpriteVariant = If(AssetManager.PartnerMenuVariant, AssetManager.PartnerVariant)
            Dim menuPlayerVar As SpriteVariant = If(AssetManager.PlayerMenuVariant, AssetManager.PlayerVariant)

            Using floorShadow As New SolidBrush(Color.FromArgb(62, 24, 52, 108))
                Dim sPt As Single = 1.0F - MathF.Sin(phasePt) * 0.04F
                Dim sP As Single = 1.0F - MathF.Sin(phaseP) * 0.04F
                g.FillEllipse(floorShadow, partnerX - partnerSize * 0.30F * sPt, partnerFloorY - 8.0F, partnerSize * 0.60F * sPt, 16.0F)
                g.FillEllipse(floorShadow, heroX - heroSize * 0.34F * sP, heroFloorY - 12.0F, heroSize * 0.68F * sP, 22.0F)
            End Using

            DrawSmoothIdleChibi(g, menuPartnerVar, partnerX, partnerFloorY, partnerSize, True, phasePt, False)
            DrawSmoothIdleChibi(g, menuPlayerVar, heroX, heroFloorY, heroSize, False, phaseP, True)

            ' 3. Bottom-Left Authentic Master Diamond Profile Plate + HELP Pill
            Dim plateH As Single = 62.0F
            Dim diamondR As Single = 40.0F
            Dim diamondCx As Single = 64.0F
            Dim diamondCy As Single = h - 54.0F
            Dim plateRect As New RectangleF(diamondCx, diamondCy - plateH * 0.46F, 290.0F, plateH)

            Using plateGrad As New LinearGradientBrush(plateRect, Color.FromArgb(228, 14, 24, 48), Color.FromArgb(205, 8, 16, 36), LinearGradientMode.Horizontal),
                  plateBorder As New Pen(Color.FromArgb(200, 130, 175, 228), 1.5F),
                  xpTrack As New SolidBrush(Color.FromArgb(220, 18, 22, 32)),
                  xpFill As New SolidBrush(Color.FromArgb(255, 212, 72))
                g.FillRectangle(plateGrad, plateRect)
                g.DrawRectangle(plateBorder, plateRect.X, plateRect.Y, plateRect.Width, plateRect.Height)

                Dim tx As Single = diamondCx + diamondR + 10.0F
                g.DrawString(TruncateLabel(AssetManager.PlayerSpriteName, 20), cardHeadFont, whiteBrush, tx, plateRect.Y + 6.0F)
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "Max Lv.{0}/99", Math.Max(1, _highScore.HighestLevelCleared)), smallFont, cyanBrush, plateRect.Right - 72.0F, plateRect.Y + 8.0F)

                Dim barRect As New RectangleF(tx, plateRect.Y + 27.0F, plateRect.Right - tx - 14.0F, 6.0F)
                g.FillRectangle(xpTrack, barRect)
                Dim clrRatio As Single = Math.Clamp(CSng(Math.Max(1, _highScore.HighestLevelCleared)) / 10.0F, 0.12F, 1.0F)
                g.FillRectangle(xpFill, barRect.X, barRect.Y, barRect.Width * clrRatio, barRect.Height)

                g.DrawString(String.Format(CultureInfo.InvariantCulture, "QP: {0:N0}   •   {1}: {2:N0}", _highScore.TotalQP, L("Best Kills", "Kill Terbaik"), _highScore.BestKills), badgeFont, goldBrush, tx, plateRect.Y + 38.0F)
            End Using

            ' Crimson-Gold 45-deg Diamond Portrait Frame overlapping nameplate left
            Dim outerPts As PointF() = {
                New PointF(diamondCx, diamondCy - diamondR - 3.0F),
                New PointF(diamondCx + diamondR + 3.0F, diamondCy),
                New PointF(diamondCx, diamondCy + diamondR + 3.0F),
                New PointF(diamondCx - diamondR - 3.0F, diamondCy)
            }
            Using crimsonBg As New SolidBrush(Color.FromArgb(245, 168, 34, 48)),
                  goldOuterPen As New Pen(Color.FromArgb(255, 232, 185, 68), 3.0F),
                  goldDarkPen As New Pen(Color.FromArgb(240, 96, 62, 12), 1.4F)
                g.FillPolygon(crimsonBg, outerPts)
                DrawDiamondPortrait(g, diamondCx, diamondCy, diamondR - 4.0F, menuPlayerVar, True, Color.FromArgb(255, 215, 78))
                g.DrawPolygon(goldOuterPen, outerPts)
                g.DrawPolygon(goldDarkPen, outerPts)
            End Using

            ' Help button above-left of Diamond Portrait
            _terminalHelpRect = New RectangleF(16.0F, diamondCy - diamondR - 28.0F, 82.0F, 22.0F)
            DrawFgoMetallicPill(g, _terminalHelpRect, L("HELP", "BANTUAN"), "", False, smallFont, smallFont, centerFmt)

            ' 4. Right-Side FGO Terminal Banner & Quest Cards Stack
            Dim colW As Single = Math.Clamp(w * 0.43F, 430.0F, 510.0F)
            Dim rightX As Single = w - colW - 30.0F
            Dim availTop As Single = headerH + 14.0F
            Dim availBottom As Single = h - 84.0F
            Dim totalStackH As Single = 80.0F + 14.0F + 162.0F + 14.0F + 120.0F
            Dim stackY As Single = availTop + Math.Max(4.0F, (availBottom - availTop - totalStackH) * 0.42F)

            ' 4a. Top Feature Banner -> CHALDEA QP SHOP [H]
            _shopButtonRect = New RectangleF(rightX, stackY, colW, 80.0F)
            Dim shopHov As Boolean = _shopButtonRect.Contains(_mousePos)
            Using bannerGrad As New LinearGradientBrush(_shopButtonRect, Color.FromArgb(245, 36, 98, 198), Color.FromArgb(245, 16, 48, 122), LinearGradientMode.Horizontal),
                  bannerBorder As New Pen(If(shopHov, Color.White, Color.FromArgb(255, 232, 178, 56)), If(shopHov, 3.0F, 2.2F)),
                  rayPen As New Pen(Color.FromArgb(55, 255, 238, 140), 2.5F),
                  qpPillBg As New SolidBrush(Color.FromArgb(230, 32, 24, 12)),
                  qpPillPen As New Pen(Color.FromArgb(255, 224, 96), 1.6F)
                g.FillRectangle(bannerGrad, _shopButtonRect)
                Dim clipBan As GraphicsState = g.Save()
                g.SetClip(_shopButtonRect)
                For r As Integer = 0 To 5
                    g.DrawLine(rayPen, _shopButtonRect.X + CSng(r) * 75.0F, _shopButtonRect.Bottom, _shopButtonRect.X + CSng(r) * 75.0F + 64.0F, _shopButtonRect.Y)
                Next
                g.Restore(clipBan)
                g.DrawRectangle(bannerBorder, _shopButtonRect.X, _shopButtonRect.Y, _shopButtonRect.Width, _shopButtonRect.Height)

                g.DrawString(L("★ CHALDEA QP SHOP  [H]", "★ TOKO QP CHALDEA  [H]"), cardHeadFont, goldBrush, _shopButtonRect.X + 16.0F, _shopButtonRect.Y + 12.0F)
                g.DrawString(L("Permanent Upgrades: Max HP • ATK • Speed • NP • Magnet • Guts", "Upgrade Permanen: Max HP • ATK • Speed • NP • Magnet • Guts"), cardSubFont, whiteBrush, _shopButtonRect.X + 16.0F, _shopButtonRect.Y + 34.0F)
                g.DrawString(L("Click this banner or press [H] to enter Workshop", "Klik banner ini atau tekan [H] untuk masuk Workshop"), smallFont, cyanBrush, _shopButtonRect.X + 16.0F, _shopButtonRect.Y + 55.0F)

                Dim qpBadge As New RectangleF(_shopButtonRect.Right - 134.0F, _shopButtonRect.Y + 10.0F, 120.0F, 26.0F)
                g.FillRectangle(qpPillBg, qpBadge)
                g.DrawRectangle(qpPillPen, qpBadge.X, qpBadge.Y, qpBadge.Width, qpBadge.Height)
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0:N0} QP", _highScore.TotalQP), badgeFont, goldBrush, qpBadge, centerFmt)
            End Using

            ' 4b. Primary Quest Card -> LEVEL MODE (with Stage & Level selectors embedded cleanly)
            Dim lvlCardY As Single = stackY + 80.0F + 14.0F
            _terminalLevelCardRect = New RectangleF(rightX, lvlCardY, colW, 162.0F)
            Dim lvlActive As Boolean = (_playMode = PlayMode.LevelMode)
            Dim lvlHov As Boolean = _terminalLevelCardRect.Contains(_mousePos)
            DrawFgoQuestCardBase(g, _terminalLevelCardRect, lvlActive, lvlHov, Color.FromArgb(245, 255, 214, 72))

            ' Top header ribbon inside Level Mode Quest Card + Stage < >
            Dim qHeadRect As New RectangleF(_terminalLevelCardRect.X + 3.0F, _terminalLevelCardRect.Y + 3.0F, _terminalLevelCardRect.Width - 6.0F, 30.0F)
            Using qHeadGrad As New LinearGradientBrush(qHeadRect, Color.FromArgb(245, 30, 86, 168), Color.FromArgb(245, 18, 52, 114), LinearGradientMode.Horizontal),
                  swatchBg As New SolidBrush(stage.BaseColor),
                  swatchPen As New Pen(stage.AccentColor, 1.4F)
                g.FillRectangle(qHeadGrad, qHeadRect)
                Dim swRect As New RectangleF(qHeadRect.X + 66.0F, qHeadRect.Y + 6.0F, 18.0F, 18.0F)
                g.FillRectangle(swatchBg, swRect)
                g.DrawRectangle(swatchPen, swRect.X, swRect.Y, swRect.Width, swRect.Height)
                Dim qTitle As String = String.Format(CultureInfo.InvariantCulture, "{0} ({1}/5): {2}", L("STAGE", "ARENA"), _selectedStageIndex + 1, TruncateLabel(stage.Name, 16))
                g.DrawString(qTitle, cardHeadFont, whiteBrush, New RectangleF(qHeadRect.X + 90.0F, qHeadRect.Y + 2.0F, qHeadRect.Width - 166.0F, 26.0F), leftFmt)
            End Using

            _stagePrevRect = New RectangleF(_terminalLevelCardRect.Right - 64.0F, _terminalLevelCardRect.Y + 6.0F, 26.0F, 22.0F)
            _stageNextRect = New RectangleF(_terminalLevelCardRect.Right - 34.0F, _terminalLevelCardRect.Y + 6.0F, 26.0F, 22.0F)
            DrawInteractiveButton(g, _stagePrevRect, "<", Color.FromArgb(42, 82, 146), statFont, centerFmt)
            DrawInteractiveButton(g, _stageNextRect, ">", Color.FromArgb(42, 82, 146), statFont, centerFmt)

            ' Overlapping NEW! / CLEAR! ribbon badge at top-left of Quest Card
            Dim tagText As String = If(_highScore.HighestLevelCleared >= _selectedGameLevel, "CLEAR!", "NEW!")
            Dim tagRect As New RectangleF(_terminalLevelCardRect.X - 6.0F, _terminalLevelCardRect.Y - 11.0F, 64.0F, 21.0F)
            Using tagBg As New SolidBrush(If(tagText = "NEW!", Color.FromArgb(255, 224, 52), Color.FromArgb(105, 232, 148))),
                  tagPen As New Pen(Color.FromArgb(24, 34, 58), 1.8F)
                g.FillRectangle(tagBg, tagRect)
                g.DrawRectangle(tagPen, tagRect.X, tagRect.Y, tagRect.Width, tagRect.Height)
                g.DrawString(tagText, badgeFont, navyBrush, tagRect, centerFmt)
            End Using

            ' Left Beveled Icon Frame inside Quest Card
            Dim qIconRect As New RectangleF(_terminalLevelCardRect.X + 14.0F, _terminalLevelCardRect.Y + 46.0F, 72.0F, 72.0F)
            Using qIconBg As New SolidBrush(Color.FromArgb(240, 14, 20, 36)),
                  qIconBorder As New Pen(Color.FromArgb(245, 228, 186, 72), 2.4F),
                  qIconFont As New Font("Segoe UI", 16.0F, FontStyle.Bold)
                g.FillRectangle(qIconBg, qIconRect)
                g.DrawRectangle(qIconBorder, qIconRect.X, qIconRect.Y, qIconRect.Width, qIconRect.Height)
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "LV.{0}", _selectedGameLevel), qIconFont, goldBrush, qIconRect, centerFmt)
            End Using

            ' Right Quest Details + Embedded Level < > Selector
            Dim detX As Single = qIconRect.Right + 14.0F
            _levelPrevRect = New RectangleF(detX, _terminalLevelCardRect.Y + 44.0F, 26.0F, 24.0F)
            _levelNextRect = New RectangleF(_terminalLevelCardRect.Right - 40.0F, _terminalLevelCardRect.Y + 44.0F, 26.0F, 24.0F)
            DrawInteractiveButton(g, _levelPrevRect, "<", Color.FromArgb(46, 78, 132), statFont, centerFmt)
            DrawInteractiveButton(g, _levelNextRect, ">", Color.FromArgb(46, 78, 132), statFont, centerFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "LEVEL {0}  ({1} {2:0.00}x)", _selectedGameLevel, L("Enemy", "Musuh"), GetDifficultyHpMultiplier()), statFont, goldBrush, New RectangleF(_levelPrevRect.Right + 6.0F, _terminalLevelCardRect.Y + 44.0F, _levelNextRect.Left - _levelPrevRect.Right - 12.0F, 24.0F), centerFmt)

            Dim bestMins As Integer = _highScore.BestTimeSeconds \ 60
            Dim bestSecs As Integer = _highScore.BestTimeSeconds Mod 60
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "HIGH SCORE : {0:N0}     |     BEST TIME : {1:00}:{2:00}", _highScore.BestScore, bestMins, bestSecs), statFont, whiteBrush, detX, _terminalLevelCardRect.Y + 76.0F)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0} : {1}  &  {2}", L("TEAM", "TIM"), TruncateLabel(AssetManager.PlayerSpriteName, 14), TruncateLabel(AssetManager.PartnerSpriteName, 14)), cardSubFont, mutedBrush, detX, _terminalLevelCardRect.Y + 98.0F)
            g.DrawString(L("Click card to enter Servant Select  →", "Klik kartu ini untuk masuk Layar Pilihan Servant  →"), smallFont, cyanBrush, detX, _terminalLevelCardRect.Y + 124.0F)

            ' 4c. Secondary Quest Card -> ENDLESS MODE
            Dim endCardY As Single = lvlCardY + 162.0F + 14.0F
            _terminalEndlessCardRect = New RectangleF(rightX, endCardY, colW, 120.0F)
            Dim endActive As Boolean = (_playMode = PlayMode.EndlessMode)
            Dim endHov As Boolean = _terminalEndlessCardRect.Contains(_mousePos)
            DrawFgoQuestCardBase(g, _terminalEndlessCardRect, endActive, endHov, Color.FromArgb(245, 92, 224, 255))

            Dim eHeadRect As New RectangleF(_terminalEndlessCardRect.X + 3.0F, _terminalEndlessCardRect.Y + 3.0F, _terminalEndlessCardRect.Width - 6.0F, 28.0F)
            Using eHeadGrad As New LinearGradientBrush(eHeadRect, Color.FromArgb(245, 20, 96, 126), Color.FromArgb(245, 14, 52, 78), LinearGradientMode.Horizontal)
                g.FillRectangle(eHeadGrad, eHeadRect)
                g.DrawString(L("ENDLESS SURVIVAL MODE  [TAB]", "MODE BERTAHAN TAK TERBATAS  [TAB]"), cardHeadFont, whiteBrush, eHeadRect.X + 12.0F, eHeadRect.Y + 4.0F)
            End Using

            Dim eIconRect As New RectangleF(_terminalEndlessCardRect.X + 14.0F, _terminalEndlessCardRect.Y + 42.0F, 62.0F, 62.0F)
            Using eIconBg As New SolidBrush(Color.FromArgb(240, 12, 24, 38)),
                  eIconBorder As New Pen(Color.FromArgb(235, 105, 224, 255), 2.2F),
                  infFont As New Font("Segoe UI", 22.0F, FontStyle.Bold)
                g.FillRectangle(eIconBg, eIconRect)
                g.DrawRectangle(eIconBorder, eIconRect.X, eIconRect.Y, eIconRect.Width, eIconRect.Height)
                g.DrawString("∞", infFont, cyanBrush, eIconRect, centerFmt)
            End Using

            Dim eDetX As Single = eIconRect.Right + 14.0F
            g.DrawString(L("Survive without time limit — Boss spawns every 60 seconds", "Bertahan tanpa batas waktu — Boss hadir setiap 60 detik"), cardSubFont, whiteBrush, eDetX, _terminalEndlessCardRect.Y + 44.0F)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0} : {1:N0}   •   {2} : {3}", L("BEST KILLS", "KILL TERBAIK"), _highScore.BestKills, L("STAGE", "ARENA"), stage.Name), statFont, goldBrush, eDetX, _terminalEndlessCardRect.Y + 67.0F)
            g.DrawString(L("Click card for Endless Mode & Servant Select  →", "Klik kartu untuk Mode Tak Terbatas & Pilih Servant  →"), smallFont, cyanBrush, eDetX, _terminalEndlessCardRect.Y + 91.0F)

            ' 5. Bottom-Right Glossy FGO Metallic Pills (SERVANT [C] & SORTIE [ENTER])
            _terminalServantBtnRect = New RectangleF(w - 384.0F, h - 72.0F, 162.0F, 54.0F)
            _startButtonRect = New RectangleF(w - 210.0F, h - 72.0F, 182.0F, 54.0F)
            DrawFgoMetallicPill(g, _terminalServantBtnRect, "SERVANT", L("TEAM SETUP  [C]", "ATUR TIM  [C]"), False, pillFont, pillSubFont, centerFmt)
            Dim sortieSub As String = If(_playMode = PlayMode.EndlessMode, L("ENDLESS  [ENTER]", "TAK TERBATAS  [ENTER]"), String.Format(CultureInfo.InvariantCulture, "LEVEL {0}  [ENTER]", _selectedGameLevel))
            DrawFgoMetallicPill(g, _startButtonRect, L("SORTIE", "MULAI"), sortieSub, True, pillFont, pillSubFont, centerFmt)
        End Using
    End Sub

    Private Sub DrawFgoQuestCardBase(g As Graphics, rect As RectangleF, isSelected As Boolean, isHovered As Boolean, activeAccent As Color)
        Dim borderCol As Color = If(isSelected, activeAccent, If(isHovered, Color.FromArgb(220, 210, 235, 255), Color.FromArgb(185, 118, 152, 205)))
        Using cardGrad As New LinearGradientBrush(rect, Color.FromArgb(236, 18, 34, 68), Color.FromArgb(242, 10, 18, 38), LinearGradientMode.Vertical),
              borderPen As New Pen(borderCol, If(isSelected OrElse isHovered, 2.8F, 1.8F)),
              facetPen As New Pen(Color.FromArgb(28, 145, 210, 255), 1.3F)
            g.FillRectangle(cardGrad, rect)
            Dim clipCard As GraphicsState = g.Save()
            g.SetClip(rect)
            g.DrawLine(facetPen, rect.X - 10.0F, rect.Y + 45.0F, rect.Right + 10.0F, rect.Bottom - 10.0F)
            g.DrawLine(facetPen, rect.X + 40.0F, rect.Bottom + 10.0F, rect.Right + 10.0F, rect.Y + 25.0F)
            g.Restore(clipCard)
            g.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width, rect.Height)
        End Using
    End Sub

    Private Sub DrawHelpModal(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)
        Dim panelW As Single = Math.Min(580.0F, w - 48.0F)
        Dim panelH As Single = 356.0F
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

        Dim cls As ServantClassSpec = GetCurrentServantClass()
        Dim presetIdx As Integer = Math.Clamp(_selectedPresetIndex, 0, GameKeys.StarterPresets.Length - 1)
        Dim preset As StarterPreset = GameKeys.StarterPresets(presetIdx)
        Dim stage As StageTheme = GetCurrentStage()
        Dim isId As Boolean = IsIndonesian()

        Using screenTitleFont As New Font("Segoe UI", 14.5F, FontStyle.Bold),
              subHeaderFont As New Font("Segoe UI", 7.4F, FontStyle.Bold),
              tabPillFont As New Font("Segoe UI", 9.6F, FontStyle.Bold),
              nameFont As New Font("Segoe UI", 11.0F, FontStyle.Bold),
              hpFont As New Font("Segoe UI", 12.5F, FontStyle.Bold),
              statFont As New Font("Segoe UI", 8.2F, FontStyle.Bold),
              rankFont As New Font("Segoe UI", 10.5F, FontStyle.Bold),
              dividerFont As New Font("Segoe UI", 8.0F, FontStyle.Bold),
              smallFont As New Font("Segoe UI", 7.5F, FontStyle.Bold),
              tinyFont As New Font("Segoe UI", 6.6F, FontStyle.Regular),
              descFont As New Font("Segoe UI", 8.3F, FontStyle.Regular),
              btnFont As New Font("Segoe UI", 10.5F, FontStyle.Bold),
              chevronFont As New Font("Segoe UI", 24.0F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 222, 86)),
              navyBrush As New SolidBrush(Color.FromArgb(16, 36, 78)),
              cyanBrush As New SolidBrush(Color.FromArgb(128, 228, 255)),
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
                String.Format(CultureInfo.InvariantCulture, "{0}   •   {1}: {2}", L("ENDLESS MODE", "MODE TAK TERBATAS"), L("STAGE", "ARENA"), stage.Name),
                String.Format(CultureInfo.InvariantCulture, "{0} {1} ({2:0.00}x)   •   {3}: {4}", L("LEVEL MODE", "MODE LEVEL"), _selectedGameLevel, GetDifficultyHpMultiplier(), L("STAGE", "ARENA"), stage.Name))
            g.DrawString(modeSummary, statFont, navyBrush, 158.0F, 17.0F)

            Dim psTitleRect As New RectangleF(w - 332.0F, 3.0F, 218.0F, 26.0F)
            g.DrawString(L("SERVANT SELECT", "PILIH SERVANT"), screenTitleFont, navyBrush, New RectangleF(psTitleRect.X + 1.5F, psTitleRect.Y + 1.5F, psTitleRect.Width, psTitleRect.Height), rightFmt)
            g.DrawString(L("SERVANT SELECT", "PILIH SERVANT"), screenTitleFont, whiteBrush, psTitleRect, rightFmt)
            g.DrawString(L("TEAM PREPARATION", "PERSIAPAN TIM"), subHeaderFont, navyBrush, New RectangleF(w - 332.0F, 30.0F, 218.0F, 16.0F), rightFmt)
            DrawLanguageButton(g, New RectangleF(w - 102.0F, 6.0F, 46.0F, 38.0F))
            DrawMuteButton(g, New RectangleF(w - 50.0F, 6.0F, 38.0F, 38.0F))

            ' 2. Upper-Center Large Riyo Player + Partner Pair Showcase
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

            _playerPrevRect = New RectangleF(playerX - 102.0F, 114.0F, 30.0F, 26.0F)
            _playerNextRect = New RectangleF(playerX - 102.0F, 144.0F, 30.0F, 26.0F)
            _partnerPrevRect = New RectangleF(partnerX + 72.0F, 114.0F, 30.0F, 26.0F)
            _partnerNextRect = New RectangleF(partnerX + 72.0F, 144.0F, 30.0F, 26.0F)
            _randomSpriteRect = New RectangleF(w * 0.5F - 64.0F, 180.0F, 128.0F, 24.0F)

            DrawInteractiveButton(g, _playerPrevRect, "▲", Color.FromArgb(26, 76, 122), smallFont, centerFmt)
            DrawInteractiveButton(g, _playerNextRect, "▼", Color.FromArgb(26, 76, 122), smallFont, centerFmt)
            DrawInteractiveButton(g, _partnerPrevRect, "▲", Color.FromArgb(62, 58, 124), smallFont, centerFmt)
            DrawInteractiveButton(g, _partnerNextRect, "▼", Color.FromArgb(62, 58, 124), smallFont, centerFmt)
            DrawInteractiveButton(g, _randomSpriteRect, L("RANDOMIZE  [R]", "ACAK SPRITE  [R]"), Color.FromArgb(32, 84, 122), smallFont, centerFmt)

            ' 3. Middle Twin Dark-Navy Parameter Boxes (Master & Servant)
            Dim pairAreaW As Single = Math.Clamp(w * 0.80F, 760.0F, 920.0F)
            Dim boxGap As Single = 18.0F
            Dim boxW As Single = (pairAreaW - boxGap) * 0.5F
            Dim boxH As Single = 262.0F
            Dim leftBoxX As Single = (w - pairAreaW) * 0.5F
            Dim rightBoxX As Single = leftBoxX + boxW + boxGap
            Dim boxY As Single = 218.0F

            Dim leftBoxRect As New RectangleF(leftBoxX, boxY, boxW, boxH)
            Dim rightBoxRect As New RectangleF(rightBoxX, boxY, boxW, boxH)

            Using boxBg As New SolidBrush(Color.FromArgb(230, 10, 18, 34)),
                  boxBorder As New Pen(Color.FromArgb(220, 164, 210, 242), 1.8F),
                  slotBg As New SolidBrush(Color.FromArgb(240, 18, 28, 48)),
                  slotBorder As New Pen(Color.FromArgb(220, 145, 205, 245), 1.5F),
                  goldBorder As New Pen(Color.FromArgb(250, 232, 186, 72), 2.2F),
                  divPen As New Pen(Color.FromArgb(125, 165, 210, 245), 1.2F)

                ' -- Left Box: MASTER & CLASS --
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

                Dim calcMaxHp As Integer = Math.Max(60, 100 + cls.MaxHpBonus + (_highScore.MetaHpLevel * 15))
                Dim calcSpdRatio As Single = (1.0F + cls.SpeedBonus + CSng(_highScore.MetaSpdLevel) * 0.06F) / 1.55F
                Dim calcMagRatio As Single = (125.0F + cls.MagnetBonus + CSng(_highScore.MetaMagLevel) * 20.0F) / 260.0F

                g.DrawString(TruncateLabel(AssetManager.PlayerSpriteName, 22), nameFont, whiteBrush, pIconRect.Right + 12.0F, leftBoxRect.Y + 20.0F)
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "HP  {0}", calcMaxHp), hpFont, goldBrush, pIconRect.Right + 12.0F, leftBoxRect.Y + 42.0F)

                Dim statW As Single = leftBoxRect.Width - 32.0F
                DrawFgoStatBar(g, leftBoxRect.X + 16.0F, leftBoxRect.Y + 76.0F, statW, "HP / DEF", CSng(calcMaxHp) / 195.0F, ComputeStatRank(CSng(calcMaxHp) / 195.0F), statFont, rankFont)
                DrawFgoStatBar(g, leftBoxRect.X + 16.0F, leftBoxRect.Y + 99.0F, statW, "AGILITY", calcSpdRatio, ComputeStatRank(calcSpdRatio), statFont, rankFont)
                DrawFgoStatBar(g, leftBoxRect.X + 16.0F, leftBoxRect.Y + 122.0F, statW, "MAGNET", calcMagRatio, ComputeStatRank(calcMagRatio), statFont, rankFont)

                g.DrawLine(divPen, leftBoxRect.X + 16.0F, leftBoxRect.Y + 153.0F, leftBoxRect.Right - 16.0F, leftBoxRect.Y + 153.0F)
                g.DrawString(L("SERVANT CLASS  [C]", "KELAS SERVANT  [C]"), dividerFont, cyanBrush, New RectangleF(leftBoxRect.X + 16.0F, leftBoxRect.Y + 156.0F, statW, 18.0F), centerFmt)

                Dim clsGap As Single = 6.0F
                Dim clsW As Single = (statW - clsGap * 4.0F) / 5.0F
                Dim clsY As Single = leftBoxRect.Y + 178.0F
                For i As Integer = 0 To GameKeys.AllServantClasses.Length - 1
                    Dim sp As ServantClassSpec = GameKeys.AllServantClasses(i)
                    Dim cRect As New RectangleF(leftBoxRect.X + 16.0F + CSng(i) * (clsW + clsGap), clsY, clsW, 38.0F)
                    _classRects(i) = cRect
                    Dim isSel As Boolean = (_selectedClassIndex = i)
                    Dim isHov As Boolean = cRect.Contains(_mousePos)
                    Using cBg As New SolidBrush(If(isSel, Color.FromArgb(240, 32, 54, 92), If(isHov, Color.FromArgb(230, 26, 40, 68), Color.FromArgb(220, 16, 22, 38)))),
                          cPen As New Pen(If(isSel, sp.AccentColor, If(isHov, Color.White, Color.FromArgb(120, 130, 160))), If(isSel, 2.2F, 1.2F)),
                          cBrush As New SolidBrush(sp.AccentColor)
                        g.FillRectangle(cBg, cRect)
                        g.DrawRectangle(cPen, cRect.X, cRect.Y, cRect.Width, cRect.Height)
                        g.DrawString(sp.ShortCode, smallFont, If(isSel, cBrush, whiteBrush), New RectangleF(cRect.X, cRect.Y + 4.0F, cRect.Width, 16.0F), centerFmt)
                        g.DrawString(sp.Name, tinyFont, If(isSel, whiteBrush, mutedBrush), New RectangleF(cRect.X, cRect.Y + 20.0F, cRect.Width, 14.0F), centerFmt)
                    End Using
                Next

                g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0}: {1}", cls.Title, cls.PassiveSummary), descFont, goldBrush, New RectangleF(leftBoxRect.X + 16.0F, leftBoxRect.Y + 224.0F, statW, 28.0F), centerFmt)

                ' -- Right Box: SERVANT & UNIQUE WEAPON --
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

                g.DrawString(TruncateLabel(AssetManager.PartnerSpriteName, 22), nameFont, whiteBrush, ptIconRect.Right + 12.0F, rightBoxRect.Y + 20.0F)
                Using clsBrush As New SolidBrush(cls.AccentColor)
                    g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0}  •  {1}", L("Partner Support", "Dukungan Partner"), cls.Name), smallFont, clsBrush, ptIconRect.Right + 12.0F, rightBoxRect.Y + 44.0F)
                End Using

                Dim calcAtkRatio As Single = (1.0F + cls.DamageBonus + CSng(_highScore.MetaAtkLevel) * 0.08F) / 1.80F
                Dim calcNpRatio As Single = (cls.NpGainMult + CSng(_highScore.MetaNpLevel) * 0.12F) / 2.05F
                Dim calcCritCdRatio As Single = (0.28F + cls.CritChance * 2.0F + Math.Max(0.0F, -cls.CooldownBonus) * 1.6F)
                DrawFgoStatBar(g, rightBoxRect.X + 16.0F, rightBoxRect.Y + 76.0F, statW, "ATK POW", calcAtkRatio, ComputeStatRank(calcAtkRatio), statFont, rankFont)
                DrawFgoStatBar(g, rightBoxRect.X + 16.0F, rightBoxRect.Y + 99.0F, statW, "NP GAIN", calcNpRatio, ComputeStatRank(calcNpRatio), statFont, rankFont)
                DrawFgoStatBar(g, rightBoxRect.X + 16.0F, rightBoxRect.Y + 122.0F, statW, "CRIT / CD", calcCritCdRatio, ComputeStatRank(calcCritCdRatio), statFont, rankFont)

                g.DrawLine(divPen, rightBoxRect.X + 16.0F, rightBoxRect.Y + 153.0F, rightBoxRect.Right - 16.0F, rightBoxRect.Y + 153.0F)
                g.DrawString(L("UNIQUE WEAPON", "SENJATA UNIK"), dividerFont, goldBrush, New RectangleF(rightBoxRect.X + 16.0F, rightBoxRect.Y + 156.0F, statW, 18.0F), centerFmt)

                Dim wIconRect As New RectangleF(rightBoxRect.X + 16.0F, rightBoxRect.Y + 182.0F, 56.0F, 56.0F)
                Using wTint As New SolidBrush(Color.FromArgb(72, preset.AccentColor))
                    g.FillRectangle(slotBg, wIconRect)
                    g.FillRectangle(wTint, wIconRect)
                    g.DrawRectangle(goldBorder, wIconRect.X, wIconRect.Y, wIconRect.Width, wIconRect.Height)
                    g.DrawString(GameKeys.GetItemShortCode(preset.PrimaryWeaponKey), hpFont, whiteBrush, wIconRect, centerFmt)
                End Using

                Dim wInfoX As Single = wIconRect.Right + 14.0F
                Dim wInfoW As Single = rightBoxRect.Right - wInfoX - 16.0F
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0}  ({1})", preset.PrimaryWeaponKey, preset.Title), nameFont, goldBrush, wInfoX, rightBoxRect.Y + 180.0F)
                Dim presetDesc As String = GameKeys.GetPresetDescription(preset, isId)
                g.DrawString(presetDesc & Environment.NewLine & L("Partner Weapon: Partner Barrage Lv.1", "Senjata Partner: Partner Barrage Lv.1"), descFont, mutedBrush, New RectangleF(wInfoX, rightBoxRect.Y + 202.0F, wInfoW, 48.0F), descFmt)
            End Using

            ' 4. Bottom Silver-Lined Horizontal Carousel Strip (« Preset Cards »)
            Dim stripY As Single = Math.Max(494.0F, h - 184.0F)
            Dim stripH As Single = 92.0F
            Dim stripW As Single = pairAreaW
            Dim stripX As Single = leftBoxX
            Dim stripRect As New RectangleF(stripX, stripY, stripW, stripH)

            Using stripBg As New SolidBrush(Color.FromArgb(145, 6, 16, 28)),
                  stripLinePen As New Pen(Color.FromArgb(225, 226, 238, 250), 2.2F)
                g.FillRectangle(stripBg, stripRect)
                g.DrawLine(stripLinePen, stripRect.X, stripRect.Y, stripRect.Right, stripRect.Y)
                g.DrawLine(stripLinePen, stripRect.X, stripRect.Bottom, stripRect.Right, stripRect.Bottom)
            End Using

            _carouselPrevRect = New RectangleF(stripRect.X + 8.0F, stripRect.Y + 18.0F, 48.0F, 56.0F)
            _carouselNextRect = New RectangleF(stripRect.Right - 56.0F, stripRect.Y + 18.0F, 48.0F, 56.0F)
            g.DrawString("«", chevronFont, If(_carouselPrevRect.Contains(_mousePos), goldBrush, whiteBrush), _carouselPrevRect, centerFmt)
            g.DrawString("»", chevronFont, If(_carouselNextRect.Contains(_mousePos), goldBrush, whiteBrush), _carouselNextRect, centerFmt)

            Dim itemGap As Single = 14.0F
            Dim itemAreaW As Single = stripW - 140.0F
            Dim itemW As Single = (itemAreaW - itemGap * 2.0F) / 3.0F
            Dim itemStartX As Single = stripX + 70.0F

            For i As Integer = 0 To GameKeys.StarterPresets.Length - 1
                Dim sp As StarterPreset = GameKeys.StarterPresets(i)
                Dim isSel As Boolean = (i = _selectedPresetIndex)
                Dim pad As Single = If(isSel, -4.0F, 3.0F)
                Dim pRect As New RectangleF(itemStartX + CSng(i) * (itemW + itemGap), stripY + 10.0F + pad, itemW, stripH - 20.0F - pad * 2.0F)
                _presetRects(i) = pRect
                Dim isHov As Boolean = pRect.Contains(_mousePos)

                Using pBg As New SolidBrush(If(isSel, Color.FromArgb(238, 30, 58, 92), If(isHov, Color.FromArgb(228, 22, 42, 68), Color.FromArgb(215, 14, 24, 42)))),
                      pBorder As New Pen(If(isSel, Color.FromArgb(255, 255, 224, 96), If(isHov, sp.AccentColor, Color.FromArgb(145, 140, 175, 210))), If(isSel, 2.8F, 1.4F)),
                      badgeBg As New SolidBrush(Color.FromArgb(225, 18, 24, 42)),
                      badgeBorder As New Pen(sp.AccentColor, 1.6F)
                    g.FillRectangle(pBg, pRect)
                    g.DrawRectangle(pBorder, pRect.X, pRect.Y, pRect.Width, pRect.Height)

                    Dim miniIcon As New RectangleF(pRect.X + 10.0F, pRect.Y + (pRect.Height - 40.0F) * 0.5F, 40.0F, 40.0F)
                    g.FillRectangle(badgeBg, miniIcon)
                    g.DrawRectangle(badgeBorder, miniIcon.X, miniIcon.Y, miniIcon.Width, miniIcon.Height)
                    g.DrawString(GameKeys.GetItemShortCode(sp.PrimaryWeaponKey), smallFont, whiteBrush, miniIcon, centerFmt)

                    Dim tx As Single = miniIcon.Right + 10.0F
                    g.DrawString(String.Format(CultureInfo.InvariantCulture, "[{0}] {1}", i + 1, sp.Title), statFont, If(isSel, goldBrush, whiteBrush), tx, pRect.Y + 10.0F)
                    g.DrawString(sp.PrimaryWeaponKey, smallFont, cyanBrush, tx, pRect.Y + 28.0F)
                    g.DrawString(If(isSel, L("★ SELECTED", "★ DIPILIH"), L("Click to select", "Klik untuk pilih")), smallFont, If(isSel, goldBrush, mutedBrush), tx, pRect.Bottom - 20.0F)
                End Using
            Next

            ' 5. Bottom-Right Confirm Pill
            _playerSelectConfirmRect = New RectangleF(stripRect.Right - 196.0F, h - 72.0F, 196.0F, 52.0F)
            DrawFgoMetallicPill(g, _playerSelectConfirmRect, L("START BATTLE", "MULAI BERTARUNG"), L("SORTIE  [ENTER]", "BERANGKAT  [ENTER]"), True, btnFont, smallFont, centerFmt)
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

        _pauseResumeRect = New RectangleF(w * 0.5F - 120.0F, h * 0.5F - 32.0F, 240.0F, 44.0F)
        _pauseRestartRect = New RectangleF(w * 0.5F - 120.0F, h * 0.5F + 22.0F, 240.0F, 44.0F)
        _pauseMenuRect = New RectangleF(w * 0.5F - 120.0F, h * 0.5F + 76.0F, 240.0F, 44.0F)

        Using dimBrush As New SolidBrush(Color.FromArgb(185, 8, 10, 18)),
              panelBrush As New SolidBrush(Color.FromArgb(235, 20, 26, 42)),
              borderPen As New Pen(Color.FromArgb(220, 208, 172, 92), 2.0F),
              titleFont As New Font("Segoe UI", 24.0F, FontStyle.Bold),
              btnFont As New Font("Segoe UI", 11.0F, FontStyle.Bold),
              whiteBrush As New SolidBrush(Color.White),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(dimBrush, ClientRectangle)

            Dim boxRect As New RectangleF(w * 0.5F - 175.0F, h * 0.5F - 125.0F, 350.0F, 270.0F)
            g.FillRectangle(panelBrush, boxRect)
            g.DrawRectangle(borderPen, boxRect.X, boxRect.Y, boxRect.Width, boxRect.Height)
            g.DrawString(L("PAUSED", "JEDA"), titleFont, whiteBrush, New RectangleF(boxRect.X, boxRect.Y + 18.0F, boxRect.Width, 50.0F), centerFmt)

            DrawInteractiveButton(g, _pauseResumeRect, L("RESUME  [P / ESC]", "LANJUT  [P / ESC]"), Color.FromArgb(52, 130, 215), btnFont, centerFmt)
            DrawInteractiveButton(g, _pauseRestartRect, L("RESTART  [R]", "MAIN LAGI  [R]"), Color.FromArgb(165, 65, 82), btnFont, centerFmt)
            DrawInteractiveButton(g, _pauseMenuRect, L("MAIN MENU  [M]", "MENU UTAMA  [M]"), Color.FromArgb(72, 82, 112), btnFont, centerFmt)
            DrawLanguageButton(g, New RectangleF(boxRect.Right - 56.0F, boxRect.Y + 14.0F, 42.0F, 36.0F))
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
            L("Endless Mode", "Mode Tak Terbatas"),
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

            g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0}  •  Class: {1}  •  Master Lv.{2}", modeLabel, GetCurrentServantClass().Name, _player.Level), statFont, cyanBrush, New RectangleF(boxRect.X, boxRect.Y + 142.0F, boxRect.Width, 20.0F), centerFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "SCORE: {0:N0}   |   KILLS: {1:N0}   |   TIME: {2:00}:{3:00}   |   BEST: {4:N0}", _score, _killCount, mins, secs, _highScore.BestScore), statFont, whiteBrush, New RectangleF(boxRect.X, boxRect.Y + 164.0F, boxRect.Width, 20.0F), centerFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "+{0:N0} QP EARNED   •   TOTAL QP: {1:N0} QP   •   Evolutions: {2}/5", _lastEarnedQP, _highScore.TotalQP, _player.Evolutions.Count), statFont, goldBrush, New RectangleF(boxRect.X, boxRect.Y + 186.0F, boxRect.Width, 22.0F), centerFmt)

            DrawDamageBreakdown(g, boxRect.X + 20.0F, boxRect.Y + 214.0F, boxRect.Width - 40.0F, 164.0F)
            DrawLoadoutPanel(g, w * 0.5F - 92.0F, boxRect.Y + 390.0F, 0.90F, False)

            DrawInteractiveButton(g, _restartButtonRect, L("PLAY AGAIN  [R]", "MAIN LAGI  [R]"), Color.FromArgb(205, 62, 84), btnFont, centerFmt)
            DrawInteractiveButton(g, _menuButtonRect, L("MAIN MENU  [M]", "MENU UTAMA  [M]"), Color.FromArgb(68, 86, 128), btnFont, centerFmt)
        End Using
    End Sub

    Private Sub DrawVictoryOverlay(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        Dim boxH As Single = Math.Min(596.0F, h - 32.0F)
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
            Dim titleText As String = String.Format(CultureInfo.InvariantCulture, "- VICTORY!  LEVEL {0} CLEAR -", _selectedGameLevel)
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

            g.DrawString(String.Format(CultureInfo.InvariantCulture, "Class: {0}  •  Difficulty {1:0.00}x  •  {2}  •  Master Lv.{3}", GetCurrentServantClass().Name, GetDifficultyHpMultiplier(), GetCurrentStage().Name, _player.Level), statFont, cyanBrush, New RectangleF(boxRect.X, boxRect.Y + 142.0F, boxRect.Width, 20.0F), centerFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "SCORE: {0:N0}   |   KILLS: {1:N0}   |   TIME: {2:00}:{3:00}   |   BEST: {4:N0}", _score, _killCount, mins, secs, _highScore.BestScore), statFont, whiteBrush, New RectangleF(boxRect.X, boxRect.Y + 164.0F, boxRect.Width, 20.0F), centerFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "+{0:N0} QP EARNED   •   TOTAL QP: {1:N0} QP   •   Evolutions: {2}/5", _lastEarnedQP, _highScore.TotalQP, _player.Evolutions.Count), statFont, goldBrush, New RectangleF(boxRect.X, boxRect.Y + 186.0F, boxRect.Width, 22.0F), centerFmt)

            DrawDamageBreakdown(g, boxRect.X + 20.0F, boxRect.Y + 214.0F, boxRect.Width - 40.0F, 164.0F)
            DrawLoadoutPanel(g, w * 0.5F - 92.0F, boxRect.Y + 390.0F, 0.90F, False)

            If _playMode = PlayMode.LevelMode Then
                Dim nextLv As Integer = Math.Min(99, _selectedGameLevel + 1)
                DrawInteractiveButton(g, _nextLevelButtonRect, String.Format(CultureInfo.InvariantCulture, "LEVEL {0}  [N]", nextLv), Color.FromArgb(46, 158, 108), btnFont, centerFmt)
            End If
            DrawInteractiveButton(g, _restartButtonRect, L("RETRY  [R]", "ULANGI  [R]"), Color.FromArgb(46, 138, 218), btnFont, centerFmt)
            DrawInteractiveButton(g, _menuButtonRect, L("MAIN MENU  [M]", "MENU UTAMA  [M]"), Color.FromArgb(68, 86, 128), btnFont, centerFmt)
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
