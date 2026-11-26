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

    Private ReadOnly _gameTimer As New System.Windows.Forms.Timer() With {.Interval = 16}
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
    Private ReadOnly _damageTexts As New List(Of DamageTextEntity)()
    Private ReadOnly _particles As New List(Of ParticleEntity)()
    Private ReadOnly _upgradeOptions As New List(Of UpgradeOption)()
    Private ReadOnly _orbHitCooldowns As New Dictionary(Of Integer, Single)()
    Private ReadOnly _landmarks As New List(Of WorldLandmark)()

    Private _gameState As GameState = GameState.MainMenu
    Private _highScore As New HighScoreData()
    Private _isNewRecord As Boolean = False
    Private _selectedPresetIndex As Integer = 0
    Private _selectedStageIndex As Integer = 0
    Private _menuAnimTime As Single = 0.0F
    Private _upgradeOverlayTitle As String = "LEVEL UP!"
    Private _upgradeOverlaySubtitle As String = "Choose an upgrade (Click a card or press 1, 2, 3)"

    Private _cameraX As Single = 0.0F
    Private _cameraY As Single = 0.0F

    Private _lastFrameTime As Double = 0.0
    Private _dashRequested As Boolean = False
    Private _player As PlayerEntity
    Private _partner As PartnerEntity
    Private _nextEnemyId As Integer = 1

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

    Private _slashTimer As Single = 0.35F
    Private _partnerTimer As Single = 0.45F
    Private _novaTimer As Single = 1.6F
    Private _spearTimer As Single = 0.9F
    Private _manaOrbAngle As Single = 0.0F

    Private _mousePos As PointF = PointF.Empty
    Private _startButtonRect As RectangleF = RectangleF.Empty
    Private ReadOnly _presetRects(2) As RectangleF
    Private _playerPrevRect As RectangleF = RectangleF.Empty
    Private _playerNextRect As RectangleF = RectangleF.Empty
    Private _partnerPrevRect As RectangleF = RectangleF.Empty
    Private _partnerNextRect As RectangleF = RectangleF.Empty
    Private _randomSpriteRect As RectangleF = RectangleF.Empty
    Private _stagePrevRect As RectangleF = RectangleF.Empty
    Private _stageNextRect As RectangleF = RectangleF.Empty
    Private _muteButtonRect As RectangleF = RectangleF.Empty
    Private _hudPauseRect As RectangleF = RectangleF.Empty
    Private _pauseResumeRect As RectangleF = RectangleF.Empty
    Private _pauseRestartRect As RectangleF = RectangleF.Empty
    Private _pauseMenuRect As RectangleF = RectangleF.Empty
    Private _restartButtonRect As RectangleF = RectangleF.Empty
    Private _menuButtonRect As RectangleF = RectangleF.Empty

    Private _isFullscreen As Boolean = False
    Private _savedBorderStyle As FormBorderStyle = FormBorderStyle.Sizable
    Private _savedWindowState As FormWindowState = FormWindowState.Normal
    Private _stageTileCache As Bitmap = Nothing
    Private _cachedStageIndex As Integer = -1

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
        _player = New PlayerEntity() With {
            .X = WorldWidth * 0.5F,
            .Y = WorldHeight * 0.5F
        }
        Dim preset As StarterPreset = GameKeys.StarterPresets(Math.Clamp(_selectedPresetIndex, 0, GameKeys.StarterPresets.Length - 1))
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
        _damageTexts.Clear()
        _particles.Clear()
        _upgradeOptions.Clear()
        _orbHitCooldowns.Clear()

        _upgradeOverlayTitle = "LEVEL UP!"
        _upgradeOverlaySubtitle = "Choose an upgrade (Click a card or press 1, 2, 3)"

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
    End Sub

    Private Sub TriggerScreenShake(duration As Single, intensity As Single)
        _shakeTimer = Math.Max(_shakeTimer, duration)
        _shakeIntensity = Math.Max(_shakeIntensity, intensity)
    End Sub

    Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
        Dim keyCode As Keys = keyData And Keys.KeyCode
        Select Case keyCode
            Case Keys.Up, Keys.Down, Keys.Left, Keys.Right, Keys.Space, Keys.Enter,
                 Keys.W, Keys.A, Keys.S, Keys.D, Keys.Q, Keys.E,
                 Keys.P, Keys.Escape, Keys.R, Keys.M, Keys.U, Keys.F11,
                 Keys.D1, Keys.D2, Keys.D3, Keys.NumPad1, Keys.NumPad2, Keys.NumPad3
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

        Select Case _gameState
            Case GameState.MainMenu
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
                ElseIf e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space Then
                    StartNewGame()
                End If

            Case GameState.Playing
                If e.KeyCode = Keys.P OrElse e.KeyCode = Keys.Escape Then
                    _gameState = GameState.Paused
                    _pressedKeys.Clear()
                    _dashRequested = False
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

            Case GameState.GameOver, GameState.Victory
                If e.KeyCode = Keys.R Then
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

            Select Case _gameState
                Case GameState.MainMenu
                    If _startButtonRect.Contains(clickPt) Then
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
                    ElseIf _stagePrevRect.Contains(clickPt) Then
                        CycleStage(-1)
                    ElseIf _stageNextRect.Contains(clickPt) Then
                        CycleStage(1)
                    Else
                        For i As Integer = 0 To _presetRects.Length - 1
                            If _presetRects(i).Contains(clickPt) Then
                                _selectedPresetIndex = i
                                Exit For
                            End If
                        Next
                    End If

                Case GameState.Playing
                    If _hudPauseRect.Contains(clickPt) Then
                        _gameState = GameState.Paused
                        _pressedKeys.Clear()
                        _dashRequested = False
                    End If

                Case GameState.LevelUp
                    For Each opt As UpgradeOption In _upgradeOptions
                        If opt.CardRect.Contains(clickPt) Then
                            ApplyUpgradeOption(opt)
                            Exit For
                        End If
                    Next

                Case GameState.Paused
                    If _pauseResumeRect.Contains(clickPt) Then
                        _gameState = GameState.Playing
                    ElseIf _pauseRestartRect.Contains(clickPt) Then
                        StartNewGame()
                    ElseIf _pauseMenuRect.Contains(clickPt) Then
                        _gameState = GameState.MainMenu
                    End If

                Case GameState.GameOver, GameState.Victory
                    If _restartButtonRect.Contains(clickPt) Then
                        StartNewGame()
                    ElseIf _menuButtonRect.Contains(clickPt) Then
                        _gameState = GameState.MainMenu
                    End If
            End Select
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
        AssetManager.DisposeAll()
        MyBase.OnFormClosing(e)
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
        ElseIf _gameState = GameState.MainMenu Then
            _menuAnimTime += dt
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

    Private Function GetDamageMultiplier() As Single
        Return 1.0F + 0.18F * CSng(GetPassiveLevel(GameKeys.PassiveAttackCrest))
    End Function

    Private Function GetMoveSpeed() As Single
        Return _player.BaseSpeed * (1.0F + 0.10F * CSng(GetPassiveLevel(GameKeys.PassiveAgilityBoots)))
    End Function

    Private Function GetCooldownMultiplier() As Single
        Return Math.Max(0.45F, 1.0F - 0.10F * CSng(GetPassiveLevel(GameKeys.PassiveHasteRune)))
    End Function

    Private Function GetAreaMultiplier() As Single
        Return 1.0F + 0.16F * CSng(GetPassiveLevel(GameKeys.PassiveAreaTome))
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
        For i As Integer = _floatingBanners.Count - 1 To 0 Step -1
            _floatingBanners(i).Life -= dt
            If _floatingBanners(i).Life <= 0.0F Then
                _floatingBanners.RemoveAt(i)
            End If
        Next

        _player.MagnetRadius = 125.0F + 38.0F * CSng(GetPassiveLevel(GameKeys.PassiveQuartzMagnet))

        UpdatePlayer(dt)
        UpdateCamera(dt)
        UpdatePartner(dt)
        UpdateSpawning(dt)
        UpdateWeapons(dt)
        UpdateProjectiles(dt)
        UpdateEnemies(dt)
        UpdateExpOrbs(dt)
        UpdateSpecialPickups(dt)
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
            _player.DashCooldown = DashCooldownDuration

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
        If Not _finalBossSpawned Then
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
            Dim interval As Single = Math.Max(0.28F, 1.15F - CSng(waveTier) * 0.13F)
            _spawnTimer = interval

            If regularCount < MaxActiveRegularEnemies Then
                Dim burstCount As Integer = Math.Min(5, 1 + (waveTier \ 2))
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
        If waveTier >= 2 AndAlso roll < Math.Min(26, 10 + waveTier * 3) Then
            kind = EnemyKind.Tank
        ElseIf waveTier >= 1 AndAlso roll < Math.Min(58, 28 + waveTier * 5) Then
            kind = EnemyKind.Fast
        Else
            kind = EnemyKind.Normal
        End If

        SpawnEnemyAt(kind, pos.X, pos.Y, waveTier)
    End Sub

    Private Sub SpawnRingSwarm(waveTier As Integer)
        Dim count As Integer = 18 + Math.Min(6, waveTier * 2)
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
        Dim hpScale As Single = 1.0F + CSng(waveTier) * 0.32F
        Dim speedScale As Single = 1.0F + Math.Min(0.45F, CSng(waveTier) * 0.045F)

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
                enemy.ContactDamage = 9
                enemy.ExpValue = 10
                enemy.ScoreValue = 25
            Case EnemyKind.Tank
                enemy.Radius = 29.0F
                enemy.MaxHP = CInt(Math.Round(95.0F * hpScale))
                enemy.Speed = 66.0F * speedScale
                enemy.ContactDamage = 18
                enemy.ExpValue = 22
                enemy.ScoreValue = 55
            Case Else
                enemy.Radius = 21.0F
                enemy.MaxHP = CInt(Math.Round(36.0F * hpScale))
                enemy.Speed = 94.0F * speedScale
                enemy.ContactDamage = 12
                enemy.ExpValue = 11
                enemy.ScoreValue = 20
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

        If isFinalBoss Then
            bossHp = 1850
            radius = 56.0F
            speed = 90.0F
            contactDmg = 26
            expVal = 300
            scoreVal = 2500
            title = "FINAL BOSS: GRAND SINGULARITY ALTER"
        Else
            bossHp = 460 + (_bossCount - 1) * 420
            radius = 42.0F + CSng(_bossCount - 1) * 4.0F
            speed = 76.0F + CSng(_bossCount - 1) * 8.0F
            contactDmg = 18 + (_bossCount - 1) * 4
            expVal = 120 + (_bossCount - 1) * 40
            scoreVal = 600 + (_bossCount - 1) * 250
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
            .BossAttackCooldown = If(isFinalBoss, 2.8F, 3.6F)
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
                    DamageEnemy(enemy, eIdx, damage, kbDirX * knockback, kbDirY * knockback, _player.Evolutions.Contains(GameKeys.EvoCelestialRing))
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
                    DamageEnemy(enemy, eIdx, proj.Damage, (dx / dist) * proj.KnockbackForce, (dy / dist) * proj.KnockbackForce, False)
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
                DamageEnemy(enemy, eIdx, proj.Damage, MathF.Cos(proj.Angle) * proj.KnockbackForce, MathF.Sin(proj.Angle) * proj.KnockbackForce, True)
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
                DamageEnemy(enemy, eIdx, proj.Damage, (dx / dist) * proj.KnockbackForce, (dy / dist) * proj.KnockbackForce, proj.KnockbackForce > 200.0F)
            End If
        Next
    End Sub

    Private Sub CheckLinearProjectileHits(proj As ProjectileEntity, projIndex As Integer)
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
                DamageEnemy(enemy, eIdx, proj.Damage, kbX, kbY, proj.Kind = ProjectileKind.CrimsonPiercer)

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

    Private Sub DamageEnemy(enemy As EnemyEntity, enemyIndex As Integer, amount As Integer, kbX As Single, kbY As Single, isBig As Boolean)
        enemy.HP -= amount
        enemy.HitFlashTimer = 0.08F

        Dim kbResist As Single = If(enemy.Kind = EnemyKind.Boss, 0.25F, If(enemy.Kind = EnemyKind.Tank, 0.55F, 1.0F))
        enemy.KnockbackX += kbX * kbResist
        enemy.KnockbackY += kbY * kbResist
        Dim kbSq As Single = enemy.KnockbackX * enemy.KnockbackX + enemy.KnockbackY * enemy.KnockbackY
        If kbSq > 420.0F * 420.0F Then
            Dim invKb As Single = 420.0F / MathF.Sqrt(kbSq)
            enemy.KnockbackX *= invKb
            enemy.KnockbackY *= invKb
        End If

        AddDamageText(enemy.X + CSng(_rng.Next(-10, 11)), enemy.Y - enemy.Radius - 6.0F, amount.ToString(CultureInfo.InvariantCulture), If(isBig, Color.FromArgb(255, 225, 90), Color.White), isBig)

        SpawnParticles(enemy.X, enemy.Y, If(isBig, 5, 2), If(isBig, Color.FromArgb(255, 215, 95), Color.FromArgb(185, 230, 255)), 125.0F)

        If enemy.HP <= 0 Then
            HandleEnemyDeath(enemy, enemyIndex)
        End If
    End Sub

    Private Sub HandleEnemyDeath(enemy As EnemyEntity, enemyIndex As Integer)
        _killCount += 1
        _score += enemy.ScoreValue
        _orbHitCooldowns.Remove(enemy.Id)

        SpawnDeathParticles(enemy.X, enemy.Y, enemy.Kind = EnemyKind.Boss)

        If enemy.Kind = EnemyKind.Boss Then
            TriggerScreenShake(0.45F, If(enemy.IsFinalBoss, 12.0F, 7.5F))

            If enemy.IsFinalBoss Then
                _enemies.RemoveAt(enemyIndex)
                _isNewRecord = ScoreManager.TryUpdateHighScore(_score, _elapsedTime, _killCount, _highScore)
                SoundManager.PlayVictory()
                _gameState = GameState.Victory
                _pressedKeys.Clear()
                _dashRequested = False
                Return
            End If

            Dim perOrbExp As Integer = Math.Max(8, enemy.ExpValue \ 10)
            For i As Integer = 1 To 12
                Dim ang As Single = CSng(_rng.NextDouble() * Math.PI * 2.0)
                Dim dist As Single = CSng(_rng.Next(12, 56))
                AddExpOrb(enemy.X + MathF.Cos(ang) * dist, enemy.Y + MathF.Sin(ang) * dist, perOrbExp, False)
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
            If _rng.Next(100) < 2 Then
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
            _isNewRecord = ScoreManager.TryUpdateHighScore(_score, _elapsedTime, _killCount, _highScore)
            SoundManager.PlayGameOver()
            _gameState = GameState.GameOver
            _pressedKeys.Clear()
        End If
    End Sub

    Private Sub UpdateEnemies(dt As Single)
        Dim count As Integer = _enemies.Count
        For i As Integer = 0 To count - 1
            Dim e As EnemyEntity = _enemies(i)
            If e.HitFlashTimer > 0.0F Then
                e.HitFlashTimer = Math.Max(0.0F, e.HitFlashTimer - dt)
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
            Else
                If dist > 0.001F Then
                    e.X += (dx / dist) * e.Speed * dt
                    e.Y += (dy / dist) * e.Speed * dt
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

            Dim pickDist As Single = _player.Radius + If(item.Kind = PickupKind.BossChest, 18.0F, 16.0F)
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
                Else
                    _specialPickups.RemoveAt(i)
                    SpawnParticles(item.X, item.Y, 16, Color.FromArgb(255, 218, 78), 210.0F)
                    TriggerScreenShake(0.20F, 5.0F)
                    ShowFloatingBanner("BOSS CHEST!", Color.FromArgb(255, 218, 78), Color.FromArgb(52, 36, 16), 2.1F)
                    TriggerBonusUpgradeMenu("BOSS CHEST BONUS!", "Choose a bonus upgrade or Noble Phantasm Evolution (1, 2, 3)")
                    Exit For
                End If
            End If
        Next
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

        If _gameState = GameState.MainMenu Then
            g.SmoothingMode = SmoothingMode.None
            Dim scrollX As Integer = CInt(Math.Floor(_menuAnimTime * 24.0F)) Mod StageTileSize
            Dim scrollY As Integer = CInt(Math.Floor(_menuAnimTime * 14.0F)) Mod StageTileSize
            DrawScrollingMenuBackground(g, scrollX, scrollY)
            g.SmoothingMode = SmoothingMode.AntiAlias
            DrawMainMenu(g)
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

        g.SmoothingMode = SmoothingMode.AntiAlias
        DrawBossTelegraphs(g)

        g.SmoothingMode = SmoothingMode.HighSpeed
        DrawExpOrbs(g)
        DrawSpecialPickups(g)
        DrawDashTrail(g)
        DrawEnemies(g)
        DrawPartner(g)
        DrawPlayer(g)
        DrawParticles(g)

        g.SmoothingMode = SmoothingMode.AntiAlias
        DrawManaOrbs(g)
        DrawProjectiles(g)
        DrawDamageTexts(g)

        g.Restore(worldState)

        g.SmoothingMode = SmoothingMode.AntiAlias
        DrawHud(g)

        Select Case _gameState
            Case GameState.LevelUp
                DrawLevelUpOverlay(g)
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
                    Using driftBrush As New SolidBrush(Color.FromArgb(145, 245, 250, 255)),
                          glintBrush As New SolidBrush(Color.FromArgb(110, 178, 212, 245)),
                          crystalPen As New Pen(Color.FromArgb(135, theme.AccentColor), 1.4F)
                        cg.FillEllipse(driftBrush, 24, 34, 128, 44)
                        cg.FillEllipse(driftBrush, 210, 218, 140, 48)
                        cg.FillEllipse(glintBrush, 148, 124, 72, 24)
                        cg.FillEllipse(glintBrush, 42, 290, 86, 28)

                        For i As Integer = 0 To 7
                            Dim cx As Integer = ((i * 107 + 44) Mod (StageTileSize - 48)) + 24
                            Dim cy As Integer = ((i * 151 + 36) Mod (StageTileSize - 48)) + 24
                            cg.DrawLine(crystalPen, cx - 6, cy, cx + 6, cy)
                            cg.DrawLine(crystalPen, cx, cy - 6, cx, cy + 6)
                            cg.DrawLine(crystalPen, cx - 4, cy - 4, cx + 4, cy + 4)
                            cg.DrawLine(crystalPen, cx - 4, cy + 4, cx + 4, cy - 4)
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
              bossRingPen As New Pen(Color.FromArgb(235, 255, 70, 105), 3.4F),
              bossGoldPen As New Pen(Color.FromArgb(200, 255, 212, 85), 2.2F),
              flashOverlayBrush As New SolidBrush(Color.FromArgb(145, 255, 255, 255)),
              hpTrackBrush As New SolidBrush(Color.FromArgb(180, 20, 24, 34)),
              hpFillBrush As New SolidBrush(Color.FromArgb(230, 74, 88))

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

                ' Mini HP bar for damaged non-boss enemies
                If enemy.Kind <> EnemyKind.Boss AndAlso enemy.HP < enemy.MaxHP Then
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
        Dim dashRatio As Single = Math.Clamp(1.0F - (_player.DashCooldown / DashCooldownDuration), 0.0F, 1.0F)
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
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        ' 1. Top Full-Width Golden EXP Bar + Lv.XX Badge on Right
        Dim expRatio As Single = If(_player.ExpToNext > 0, Math.Clamp(CSng(_player.Exp) / CSng(_player.ExpToNext), 0.0F, 1.0F), 0.0F)
        Using expTrackBrush As New SolidBrush(Color.FromArgb(230, 18, 22, 34)),
              expFillBrush As New SolidBrush(Color.FromArgb(248, 204, 58)),
              expShineBrush As New SolidBrush(Color.FromArgb(255, 238, 132)),
              expBorderPen As New Pen(Color.FromArgb(215, 255, 224, 115), 1.4F),
              lvBadgeBrush As New SolidBrush(Color.FromArgb(240, 22, 26, 40)),
              lvBorderPen As New Pen(Color.FromArgb(245, 255, 212, 78), 1.6F),
              lvFont As New Font("Segoe UI", 9.5F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 224, 96)),
              whiteBrush As New SolidBrush(Color.FromArgb(244, 248, 255)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(expTrackBrush, 0.0F, 0.0F, w, 16.0F)
            If expRatio > 0.0F Then
                Dim fillW As Single = w * expRatio
                g.FillRectangle(expFillBrush, 0.0F, 0.0F, fillW, 16.0F)
                g.FillRectangle(expShineBrush, 0.0F, 1.0F, fillW, 4.0F)
            End If
            g.DrawLine(expBorderPen, 0.0F, 16.0F, w, 16.0F)

            Dim lvRect As New RectangleF(w - 86.0F, 2.0F, 78.0F, 22.0F)
            g.FillRectangle(lvBadgeBrush, lvRect)
            g.DrawRectangle(lvBorderPen, lvRect.X, lvRect.Y, lvRect.Width, lvRect.Height)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "Lv.{0:00}", _player.Level), lvFont, goldBrush, lvRect, centerFmt)

            ' 2. Top-Center Hexagonal Survival Timer (MM:SS)
            Dim cx As Single = w * 0.5F
            Dim hexPts As PointF() = {
                New PointF(cx - 66.0F, 37.0F),
                New PointF(cx - 50.0F, 20.0F),
                New PointF(cx + 50.0F, 20.0F),
                New PointF(cx + 66.0F, 37.0F),
                New PointF(cx + 50.0F, 54.0F),
                New PointF(cx - 50.0F, 54.0F)
            }
            Using hexBrush As New SolidBrush(Color.FromArgb(232, 16, 22, 36)),
                  hexPen As New Pen(Color.FromArgb(230, 218, 232, 250), 2.0F),
                  timerFont As New Font("Segoe UI", 14.5F, FontStyle.Bold)
                g.FillPolygon(hexBrush, hexPts)
                g.DrawPolygon(hexPen, hexPts)

                Dim totalSecs As Integer = CInt(Math.Floor(_elapsedTime))
                Dim mins As Integer = totalSecs \ 60
                Dim secs As Integer = totalSecs Mod 60
                Dim timerText As String = String.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}", mins, secs)
                g.DrawString(timerText, timerFont, whiteBrush, New RectangleF(cx - 58.0F, 20.0F, 116.0F, 34.0F), centerFmt)
            End Using
        End Using

        ' 3. Top-Left: 2-Row Weapon (5) & Passive (5) Grid + Bold SCORE
        Dim panelRect As New RectangleF(12.0F, 24.0F, 186.0F, 114.0F)
        Using panelBrush As New SolidBrush(Color.FromArgb(205, 14, 18, 28)),
              panelBorderPen As New Pen(Color.FromArgb(185, 208, 172, 92), 1.3F),
              smallFont As New Font("Segoe UI", 6.8F, FontStyle.Bold),
              scoreFont As New Font("Segoe UI", 10.5F, FontStyle.Bold),
              metaFont As New Font("Segoe UI", 7.6F, FontStyle.Bold),
              whiteBrush As New SolidBrush(Color.FromArgb(242, 246, 255)),
              goldBrush As New SolidBrush(Color.FromArgb(255, 215, 82)),
              mutedBrush As New SolidBrush(Color.FromArgb(165, 182, 212))

            g.FillRectangle(panelBrush, panelRect)
            g.DrawRectangle(panelBorderPen, panelRect.X, panelRect.Y, panelRect.Width, panelRect.Height)

            DrawSlotRow(g, 20.0F, 32.0F, True, smallFont, mutedBrush)
            DrawSlotRow(g, 20.0F, 64.0F, False, smallFont, mutedBrush)

            g.DrawString(String.Format(CultureInfo.InvariantCulture, "SCORE {0:000000}", _score), scoreFont, goldBrush, 18.0F, 97.0F)
            Dim waveNumber As Integer = 1 + CInt(Math.Floor(_elapsedTime / 30.0F))
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "KILLS: {0}  •  W{1} ({2})", _killCount, waveNumber, GetCurrentStage().Name), metaFont, whiteBrush, 18.0F, 118.0F)
        End Using

        ' 4. Top-Right: Diamond Portraits (Player & Partner) + Diamond Pause + Mute
        DrawDiamondPortrait(g, w - 114.0F, 64.0F, 32.0F, AssetManager.PlayerVariant, True, Color.FromArgb(95, 205, 255))
        DrawDiamondPortrait(g, w - 46.0F, 64.0F, 28.0F, AssetManager.PartnerVariant, False, Color.FromArgb(190, 140, 255))
        DrawDiamondPauseButton(g, w - 80.0F, 110.0F, 18.0F)
        DrawMuteButton(g, New RectangleF(w - 148.0F, 93.0F, 34.0F, 34.0F))

        ' 5. Active Boss HP Bar (below Hex Timer)
        Dim activeBoss As EnemyEntity = Nothing
        For Each enemy As EnemyEntity In _enemies
            If enemy.Kind = EnemyKind.Boss Then
                activeBoss = enemy
                Exit For
            End If
        Next

        If activeBoss IsNot Nothing Then
            Dim bossBarW As Single = If(activeBoss.IsFinalBoss, 380.0F, 320.0F)
            Dim bossBarX As Single = w * 0.5F - bossBarW * 0.5F
            Dim bossBarY As Single = 80.0F
            Dim bossRatio As Single = If(activeBoss.MaxHP > 0, Math.Clamp(CSng(activeBoss.HP) / CSng(activeBoss.MaxHP), 0.0F, 1.0F), 0.0F)
            Dim fillCol As Color = If(activeBoss.IsFinalBoss, Color.FromArgb(255, 195, 58), Color.FromArgb(228, 52, 84))
            Dim borderCol As Color = If(activeBoss.IsFinalBoss, Color.FromArgb(255, 225, 95), Color.FromArgb(220, 175, 92))

            Using panelBrush As New SolidBrush(Color.FromArgb(215, 22, 12, 22)),
                  trackBrush As New SolidBrush(Color.FromArgb(46, 22, 34)),
                  fillBrush As New SolidBrush(fillCol),
                  borderPen As New Pen(borderCol, If(activeBoss.IsFinalBoss, 2.0F, 1.4F)),
                  titleFont As New Font("Segoe UI", 8.2F, FontStyle.Bold),
                  titleBrush As New SolidBrush(Color.FromArgb(255, 224, 150)),
                  centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center}
                g.FillRectangle(panelBrush, bossBarX - 6.0F, bossBarY - 17.0F, bossBarW + 12.0F, 32.0F)
                g.DrawRectangle(borderPen, bossBarX - 6.0F, bossBarY - 17.0F, bossBarW + 12.0F, 32.0F)
                g.DrawString(activeBoss.BossTitle, titleFont, titleBrush, w * 0.5F, bossBarY - 15.0F, centerFmt)

                g.FillRectangle(trackBrush, bossBarX, bossBarY, bossBarW, 10.0F)
                If bossRatio > 0.0F Then
                    g.FillRectangle(fillBrush, bossBarX, bossBarY, bossBarW * bossRatio, 10.0F)
                End If
            End Using
        End If

        ' Boss Warning Banner & Floating Notification Banners
        Dim nextBannerY As Single = If(activeBoss IsNot Nothing, 106.0F, 64.0F)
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

        For Each item As SpecialPickupEntity In _specialPickups
            If item.X >= leftBound AndAlso item.X <= rightBound AndAlso item.Y >= topBound AndAlso item.Y <= bottomBound Then
                Continue For
            End If
            Dim arrowCol As Color = If(item.Kind = PickupKind.BossChest, Color.FromArgb(255, 212, 72), Color.FromArgb(72, 205, 255))
            DrawEdgeArrow(g, item.X - _cameraX, item.Y - _cameraY, centerX, centerY, padX, padTop, viewW - padX, viewH - padBottom, arrowCol, Color.White, item.Kind = PickupKind.BossChest)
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
                If item.Kind = PickupKind.BossChest Then
                    g.FillEllipse(bossBrush, ix - 3.0F, iy - 3.0F, 6.0F, 6.0F)
                Else
                    g.FillEllipse(playerBrush, ix - 2.0F, iy - 2.0F, 4.0F, 4.0F)
                End If
            Next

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

    Private Sub DrawSlotRow(g As Graphics, startX As Single, startY As Single, isWeaponRow As Boolean, smallFont As Font, mutedBrush As Brush)
        Dim slotSize As Single = 25.0F
        Dim gap As Single = 5.0F

        Dim activeKeys As New List(Of String)()
        If isWeaponRow Then
            activeKeys.AddRange(_player.Weapons.Keys)
        Else
            activeKeys.AddRange(_player.Passives.Keys)
        End If

        Using centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              emptyBrush As New SolidBrush(Color.FromArgb(30, 36, 52)),
              emptyPen As New Pen(Color.FromArgb(65, 75, 102), 1.0F)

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

                    Using fillBrush As New SolidBrush(Color.FromArgb(46, accent)),
                          borderPen As New Pen(borderColor, If(isEvolved, 1.8F, 1.2F)),
                          textBrush As New SolidBrush(Color.White),
                          lvBrush As New SolidBrush(borderColor)
                        g.FillRectangle(fillBrush, slotRect)
                        g.DrawRectangle(borderPen, slotRect.X, slotRect.Y, slotRect.Width, slotRect.Height)
                        g.DrawString(code, smallFont, textBrush, New RectangleF(sx, sy + 1.0F, slotSize, 14.0F), centerFmt)
                        Dim lvText As String = If(isEvolved, "MAX*", String.Format(CultureInfo.InvariantCulture, "Lv{0}", lv))
                        g.DrawString(lvText, smallFont, lvBrush, New RectangleF(sx, sy + 13.0F, slotSize, 11.0F), centerFmt)
                    End Using
                Else
                    g.FillRectangle(emptyBrush, slotRect)
                    g.DrawRectangle(emptyPen, slotRect.X, slotRect.Y, slotRect.Width, slotRect.Height)
                    g.DrawString(If(isWeaponRow, "W", "P"), smallFont, mutedBrush, slotRect, centerFmt)
                End If
            Next
        End Using
    End Sub

    Private Sub DrawLevelUpOverlay(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        Using dimBrush As New SolidBrush(Color.FromArgb(185, 8, 10, 18)),
              titleFont As New Font("Segoe UI", 24.0F, FontStyle.Bold),
              subFont As New Font("Segoe UI", 10.5F, FontStyle.Regular),
              cardTitleFont As New Font("Segoe UI", 13.0F, FontStyle.Bold),
              cardSubFont As New Font("Segoe UI", 8.5F, FontStyle.Bold),
              cardDescFont As New Font("Segoe UI", 9.5F, FontStyle.Regular),
              keyHintFont As New Font("Segoe UI", 9.0F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 218, 92)),
              whiteBrush As New SolidBrush(Color.FromArgb(240, 244, 252)),
              mutedBrush As New SolidBrush(Color.FromArgb(180, 192, 216)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center},
              descFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Near}

            g.FillRectangle(dimBrush, ClientRectangle)
            g.DrawString(_upgradeOverlayTitle, titleFont, goldBrush, w * 0.5F, 82.0F, centerFmt)
            g.DrawString(_upgradeOverlaySubtitle, subFont, mutedBrush, w * 0.5F, 128.0F, centerFmt)

            Dim count As Integer = _upgradeOptions.Count
            If count = 0 Then
                Return
            End If

            Dim cardW As Single = 290.0F
            Dim cardH As Single = 344.0F
            Dim gap As Single = 26.0F
            Dim totalW As Single = CSng(count) * cardW + CSng(count - 1) * gap
            Dim startX As Single = (w - totalW) * 0.5F
            Dim cardY As Single = 160.0F

            For i As Integer = 0 To count - 1
                Dim opt As UpgradeOption = _upgradeOptions(i)
                Dim cardX As Single = startX + CSng(i) * (cardW + gap)
                Dim rect As New RectangleF(cardX, cardY, cardW, cardH)
                opt.CardRect = rect

                Dim isHovered As Boolean = rect.Contains(_mousePos)
                Dim isEvo As Boolean = (opt.Kind = UpgradeKind.Evolution)
                Dim borderColor As Color = If(isEvo, Color.FromArgb(255, 215, 78), opt.AccentColor)
                Dim bgColor As Color = If(isHovered,
                    If(isEvo, Color.FromArgb(245, 52, 42, 22), Color.FromArgb(245, 34, 42, 64)),
                    If(isEvo, Color.FromArgb(235, 36, 28, 16), Color.FromArgb(235, 22, 28, 44)))

                Using cardBrush As New SolidBrush(bgColor),
                      cardBorderPen As New Pen(borderColor, If(isHovered OrElse isEvo, 3.0F, 1.8F)),
                      badgeBrush As New SolidBrush(Color.FromArgb(55, borderColor)),
                      accentBrush As New SolidBrush(borderColor)

                    g.FillRectangle(cardBrush, rect)
                    g.DrawRectangle(cardBorderPen, rect.X, rect.Y, rect.Width, rect.Height)

                    ' Top accent badge
                    Dim iconRect As New RectangleF(rect.X + rect.Width * 0.5F - 28.0F, rect.Y + 24.0F, 56.0F, 56.0F)
                    g.FillEllipse(badgeBrush, iconRect)
                    g.DrawEllipse(cardBorderPen, iconRect)

                    Using iconFont As New Font("Segoe UI", 13.0F, FontStyle.Bold),
                          iconCenterFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                        g.DrawString(GameKeys.GetItemShortCode(opt.TargetKey), iconFont, whiteBrush, iconRect, iconCenterFmt)
                    End Using

                    g.DrawString(opt.Title, cardTitleFont, If(isEvo, goldBrush, whiteBrush), rect.X + rect.Width * 0.5F, rect.Y + 94.0F, centerFmt)
                    g.DrawString(opt.Subtitle, cardSubFont, accentBrush, rect.X + rect.Width * 0.5F, rect.Y + 122.0F, centerFmt)

                    Dim descRect As New RectangleF(rect.X + 20.0F, rect.Y + 150.0F, rect.Width - 40.0F, 78.0F)
                    g.DrawString(opt.Description, cardDescFont, mutedBrush, descRect, descFmt)

                    If Not String.IsNullOrEmpty(opt.SynergyHint) Then
                        Dim clueRect As New RectangleF(rect.X + 16.0F, rect.Bottom - 98.0F, rect.Width - 32.0F, 52.0F)
                        Dim clueColor As Color = If(isEvo,
                            Color.FromArgb(255, 215, 78),
                            If(opt.HasSynergyPartner, Color.FromArgb(110, 235, 165), Color.FromArgb(185, 175, 130)))
                        Dim clueBg As Color = If(opt.HasSynergyPartner, Color.FromArgb(42, clueColor), Color.FromArgb(28, 34, 52))

                        Using clueBgBrush As New SolidBrush(clueBg),
                              clueBorderPen As New Pen(Color.FromArgb(170, clueColor), 1.2F),
                              clueFont As New Font("Segoe UI", 8.2F, FontStyle.Bold),
                              clueTextBrush As New SolidBrush(clueColor),
                              clueFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                            g.FillRectangle(clueBgBrush, clueRect)
                            g.DrawRectangle(clueBorderPen, clueRect.X, clueRect.Y, clueRect.Width, clueRect.Height)
                            g.DrawString(opt.SynergyHint, clueFont, clueTextBrush, clueRect, clueFmt)
                        End Using
                    End If

                    Dim keyLabel As String = String.Format(CultureInfo.InvariantCulture, "[ {0} ]  SELECT", i + 1)
                    g.DrawString(keyLabel, keyHintFont, If(isHovered, goldBrush, whiteBrush), rect.X + rect.Width * 0.5F, rect.Bottom - 34.0F, centerFmt)
                End Using
            Next
        End Using
    End Sub

    Private Sub DrawMainMenu(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        Dim contentW As Single = Math.Min(980.0F, w - 48.0F)
        Dim leftX As Single = (w - contentW) * 0.5F
        Dim topY As Single = Math.Max(14.0F, (h - 650.0F) * 0.35F)

        Using dimBrush As New SolidBrush(Color.FromArgb(148, 8, 10, 18)),
              titleFont As New Font("Segoe UI", 26.0F, FontStyle.Bold),
              subtitleFont As New Font("Segoe UI", 9.5F, FontStyle.Bold),
              sectionFont As New Font("Segoe UI", 10.0F, FontStyle.Bold),
              bodyFont As New Font("Segoe UI", 8.8F, FontStyle.Regular),
              boldBodyFont As New Font("Segoe UI", 8.8F, FontStyle.Bold),
              smallFont As New Font("Segoe UI", 7.8F, FontStyle.Regular),
              btnFont As New Font("Segoe UI", 12.5F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 215, 82)),
              cyanBrush As New SolidBrush(Color.FromArgb(110, 218, 255)),
              whiteBrush As New SolidBrush(Color.FromArgb(240, 244, 252)),
              mutedBrush As New SolidBrush(Color.FromArgb(175, 188, 214)),
              panelBrush As New SolidBrush(Color.FromArgb(222, 16, 20, 34)),
              panelBorderPen As New Pen(Color.FromArgb(185, 208, 172, 92), 1.5F),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              topCenterFmt As New StringFormat() With {.Alignment = StringAlignment.Center}

            g.FillRectangle(dimBrush, ClientRectangle)

            ' Title Header
            g.DrawString("FATE / FINAL JOURNEY", titleFont, goldBrush, w * 0.5F, topY, topCenterFmt)
            g.DrawString("2D TOP-DOWN SURVIVAL ACTION", subtitleFont, cyanBrush, w * 0.5F, topY + 42.0F, topCenterFmt)

            ' Top Row: High Score + Controls (left) & Character/Partner Selector (right)
            Dim row1Y As Single = topY + 68.0F
            Dim row1H As Single = 228.0F
            Dim leftColW As Single = contentW * 0.42F
            Dim rightColW As Single = contentW - leftColW - 18.0F
            Dim rightColX As Single = leftX + leftColW + 18.0F

            ' Left Panel: High Score & Controls
            Dim hsRect As New RectangleF(leftX, row1Y, leftColW, row1H)
            g.FillRectangle(panelBrush, hsRect)
            g.DrawRectangle(panelBorderPen, hsRect.X, hsRect.Y, hsRect.Width, hsRect.Height)

            g.DrawString("REKOR TERTINGGI LOKAL", sectionFont, goldBrush, hsRect.X + 16.0F, hsRect.Y + 12.0F)
            Dim bestMins As Integer = _highScore.BestTimeSeconds \ 60
            Dim bestSecs As Integer = _highScore.BestTimeSeconds Mod 60
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "Best Score : {0}", _highScore.BestScore), boldBodyFont, whiteBrush, hsRect.X + 16.0F, hsRect.Y + 38.0F)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "Best Time  : {0:00}:{1:00}", bestMins, bestSecs), boldBodyFont, whiteBrush, hsRect.X + 16.0F, hsRect.Y + 58.0F)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "Best Kills : {0}", _highScore.BestKills), boldBodyFont, whiteBrush, hsRect.X + 16.0F, hsRect.Y + 78.0F)

            Using dividerPen As New Pen(Color.FromArgb(90, 140, 160, 205), 1.0F)
                g.DrawLine(dividerPen, hsRect.X + 14.0F, hsRect.Y + 106.0F, hsRect.Right - 14.0F, hsRect.Y + 106.0F)
            End Using

            g.DrawString("PANDUAN KONTROL", sectionFont, cyanBrush, hsRect.X + 16.0F, hsRect.Y + 114.0F)
            g.DrawString("WASD / Panah : Bergerak (auto-aim)", bodyFont, mutedBrush, hsRect.X + 16.0F, hsRect.Y + 138.0F)
            g.DrawString("Space        : Dash Cepat (CD 2s)", bodyFont, mutedBrush, hsRect.X + 16.0F, hsRect.Y + 158.0F)
            g.DrawString("P / Esc      : Pause  |  Q/E : Lokasi", bodyFont, mutedBrush, hsRect.X + 16.0F, hsRect.Y + 178.0F)
            g.DrawString("1/2/3 : Pilih  |  F11 : Fullscreen", bodyFont, mutedBrush, hsRect.X + 16.0F, hsRect.Y + 198.0F)

            ' Right Panel: Character & Partner Sprite Selector
            Dim charRect As New RectangleF(rightColX, row1Y, rightColW, row1H)
            g.FillRectangle(panelBrush, charRect)
            g.DrawRectangle(panelBorderPen, charRect.X, charRect.Y, charRect.Width, charRect.Height)

            g.DrawString("PILIH KARAKTER & PARTNER", sectionFont, goldBrush, charRect.X + 16.0F, charRect.Y + 12.0F)
            Dim catalogText As String = String.Format(CultureInfo.InvariantCulture, "Playable: {0} PNG  |  Enemies: {1} PNG", AssetManager.CharacterCatalogCount, AssetManager.EnemyCatalogCount)
            Using rightFmt As New StringFormat() With {.Alignment = StringAlignment.Far}
                g.DrawString(catalogText, smallFont, mutedBrush, charRect.Right - 16.0F, charRect.Y + 14.0F, rightFmt)
            End Using

            Dim previewBob As Single = MathF.Sin(_menuAnimTime * 4.2F) * 3.0F
            Dim pCenterX As Single = charRect.X + charRect.Width * 0.27F
            Dim ptCenterX As Single = charRect.X + charRect.Width * 0.73F
            Dim previewY As Single = charRect.Y + 96.0F

            Using slotBgBrush As New SolidBrush(Color.FromArgb(42, 34, 46, 74)),
                  slotPen As New Pen(Color.FromArgb(145, 110, 185, 255), 1.3F),
                  pSlotPen As New Pen(Color.FromArgb(145, 190, 138, 255), 1.3F)
                g.FillEllipse(slotBgBrush, pCenterX - 42.0F, previewY - 40.0F, 84.0F, 84.0F)
                g.DrawEllipse(slotPen, pCenterX - 42.0F, previewY - 40.0F, 84.0F, 84.0F)
                g.FillEllipse(slotBgBrush, ptCenterX - 38.0F, previewY - 36.0F, 76.0F, 76.0F)
                g.DrawEllipse(pSlotPen, ptCenterX - 38.0F, previewY - 36.0F, 76.0F, 76.0F)
            End Using

            g.DrawString("PLAYER", smallFont, cyanBrush, pCenterX, charRect.Y + 40.0F, topCenterFmt)
            If AssetManager.PlayerVariant IsNot Nothing Then
                AssetManager.DrawSpriteVariant(g, AssetManager.PlayerVariant, pCenterX, previewY + previewBob, 68.0F, False)
            Else
                DrawFallbackPlayerChibi(g, pCenterX, previewY + previewBob + 4.0F, False, MathF.Sin(_menuAnimTime * 6.0F) * 2.0F)
            End If
            g.DrawString(TruncateLabel(AssetManager.PlayerSpriteName, 20), smallFont, whiteBrush, pCenterX, charRect.Y + 142.0F, topCenterFmt)

            Using partnerLabelBrush As New SolidBrush(Color.FromArgb(196, 150, 255))
                g.DrawString("PARTNER", smallFont, partnerLabelBrush, ptCenterX, charRect.Y + 40.0F, topCenterFmt)
            End Using
            If AssetManager.PartnerVariant IsNot Nothing Then
                AssetManager.DrawSpriteVariant(g, AssetManager.PartnerVariant, ptCenterX, previewY - previewBob, 56.0F, True)
            Else
                DrawFallbackPartnerChibi(g, ptCenterX, previewY - previewBob + 4.0F, True)
            End If
            g.DrawString(TruncateLabel(AssetManager.PartnerSpriteName, 20), smallFont, whiteBrush, ptCenterX, charRect.Y + 142.0F, topCenterFmt)

            ' < / > Selector buttons
            _playerPrevRect = New RectangleF(pCenterX - 72.0F, charRect.Y + 162.0F, 34.0F, 24.0F)
            _playerNextRect = New RectangleF(pCenterX + 38.0F, charRect.Y + 162.0F, 34.0F, 24.0F)
            _partnerPrevRect = New RectangleF(ptCenterX - 72.0F, charRect.Y + 162.0F, 34.0F, 24.0F)
            _partnerNextRect = New RectangleF(ptCenterX + 38.0F, charRect.Y + 162.0F, 34.0F, 24.0F)
            _randomSpriteRect = New RectangleF(charRect.X + charRect.Width * 0.5F - 52.0F, charRect.Y + 192.0F, 104.0F, 26.0F)

            DrawInteractiveButton(g, _playerPrevRect, "<", Color.FromArgb(46, 72, 118), boldBodyFont, centerFmt)
            DrawInteractiveButton(g, _playerNextRect, ">", Color.FromArgb(46, 72, 118), boldBodyFont, centerFmt)
            DrawInteractiveButton(g, _partnerPrevRect, "<", Color.FromArgb(84, 58, 128), boldBodyFont, centerFmt)
            DrawInteractiveButton(g, _partnerNextRect, ">", Color.FromArgb(84, 58, 128), boldBodyFont, centerFmt)
            DrawInteractiveButton(g, _randomSpriteRect, "ACAK SPRITE", Color.FromArgb(60, 82, 122), smallFont, centerFmt)

            ' Arena / Stage Location Selector Bar
            Dim stageY As Single = row1Y + row1H + 14.0F
            Dim stageRect As New RectangleF(leftX, stageY, contentW, 54.0F)
            Dim stage As StageTheme = GetCurrentStage()
            Using stagePen As New Pen(stage.BorderColor, 1.6F),
                  stageAccentBrush As New SolidBrush(stage.AccentColor),
                  swatchBrush As New SolidBrush(stage.BaseColor),
                  swatchTileBrush As New SolidBrush(stage.TileColor)
                g.FillRectangle(panelBrush, stageRect)
                g.DrawRectangle(stagePen, stageRect.X, stageRect.Y, stageRect.Width, stageRect.Height)

                Dim swRect As New RectangleF(stageRect.X + 14.0F, stageRect.Y + 11.0F, 32.0F, 32.0F)
                g.FillRectangle(swatchBrush, swRect)
                g.FillRectangle(swatchTileBrush, swRect.X + 4.0F, swRect.Y + 4.0F, 12.0F, 12.0F)
                g.FillRectangle(swatchTileBrush, swRect.X + 16.0F, swRect.Y + 16.0F, 12.0F, 12.0F)
                g.DrawRectangle(stagePen, swRect.X, swRect.Y, swRect.Width, swRect.Height)

                g.DrawString(String.Format(CultureInfo.InvariantCulture, "LOKASI ARENA ({0}/{1}): {2}", _selectedStageIndex + 1, GameKeys.AllStages.Length, stage.Name), sectionFont, stageAccentBrush, stageRect.X + 58.0F, stageRect.Y + 9.0F)
                g.DrawString(stage.Subtitle & "  (Area luas 3200x2200 • Tekan Q/E atau klik < >)", bodyFont, mutedBrush, stageRect.X + 58.0F, stageRect.Y + 30.0F)

                _stagePrevRect = New RectangleF(stageRect.Right - 96.0F, stageRect.Y + 13.0F, 36.0F, 28.0F)
                _stageNextRect = New RectangleF(stageRect.Right - 50.0F, stageRect.Y + 13.0F, 36.0F, 28.0F)
                DrawInteractiveButton(g, _stagePrevRect, "<", Color.FromArgb(46, 72, 118), boldBodyFont, centerFmt)
                DrawInteractiveButton(g, _stageNextRect, ">", Color.FromArgb(46, 72, 118), boldBodyFont, centerFmt)
            End Using

            ' Middle Row: 3 Starter Weapon Presets
            Dim row2Y As Single = stageY + 66.0F
            g.DrawString("PILIH PRESET SENJATA AWAL  [1 / 2 / 3]", sectionFont, whiteBrush, leftX, row2Y)

            Dim presetY As Single = row2Y + 24.0F
            Dim presetGap As Single = 16.0F
            Dim presetW As Single = (contentW - presetGap * 2.0F) / 3.0F
            Dim presetH As Single = 110.0F

            For i As Integer = 0 To GameKeys.StarterPresets.Length - 1
                Dim preset As StarterPreset = GameKeys.StarterPresets(i)
                Dim px As Single = leftX + CSng(i) * (presetW + presetGap)
                Dim pRect As New RectangleF(px, presetY, presetW, presetH)
                _presetRects(i) = pRect

                Dim isSelected As Boolean = (_selectedPresetIndex = i)
                Dim isHovered As Boolean = pRect.Contains(_mousePos)
                Dim borderColor As Color = If(isSelected, Color.FromArgb(255, 215, 78), If(isHovered, preset.AccentColor, Color.FromArgb(88, 102, 142)))
                Dim fillColor As Color = If(isSelected, Color.FromArgb(240, 38, 34, 22), If(isHovered, Color.FromArgb(235, 30, 38, 60), Color.FromArgb(220, 20, 25, 42)))

                Using cardBrush As New SolidBrush(fillColor),
                      cardPen As New Pen(borderColor, If(isSelected, 2.8F, 1.5F)),
                      accentBrush As New SolidBrush(preset.AccentColor),
                      descFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Near}
                    g.FillRectangle(cardBrush, pRect)
                    g.DrawRectangle(cardPen, pRect.X, pRect.Y, pRect.Width, pRect.Height)
                    g.DrawString(String.Format(CultureInfo.InvariantCulture, "[{0}] {1}", i + 1, preset.Title), sectionFont, If(isSelected, goldBrush, whiteBrush), pRect.X + 12.0F, pRect.Y + 10.0F)
                    g.DrawString(preset.PrimaryWeaponKey & " + Partner", smallFont, accentBrush, pRect.X + 12.0F, pRect.Y + 34.0F)
                    g.DrawString(preset.Description, bodyFont, mutedBrush, New RectangleF(pRect.X + 12.0F, pRect.Y + 54.0F, pRect.Width - 24.0F, 48.0F), descFmt)
                End Using
            Next

            ' Start Button & Mute Toggle
            _startButtonRect = New RectangleF(w * 0.5F - 145.0F, presetY + presetH + 18.0F, 290.0F, 48.0F)
            DrawInteractiveButton(g, _startButtonRect, "MULAI  [ENTER]", Color.FromArgb(46, 138, 218), btnFont, centerFmt)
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
            g.DrawString("PAUSED", titleFont, whiteBrush, New RectangleF(boxRect.X, boxRect.Y + 18.0F, boxRect.Width, 50.0F), centerFmt)

            DrawInteractiveButton(g, _pauseResumeRect, "LANJUT  [P / ESC]", Color.FromArgb(52, 130, 215), btnFont, centerFmt)
            DrawInteractiveButton(g, _pauseRestartRect, "MAIN LAGI  [R]", Color.FromArgb(165, 65, 82), btnFont, centerFmt)
            DrawInteractiveButton(g, _pauseMenuRect, "MENU UTAMA  [M]", Color.FromArgb(72, 82, 112), btnFont, centerFmt)
        End Using
    End Sub

    Private Sub DrawGameOverOverlay(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        _restartButtonRect = New RectangleF(w * 0.5F - 210.0F, h * 0.5F + 116.0F, 196.0F, 48.0F)
        _menuButtonRect = New RectangleF(w * 0.5F + 14.0F, h * 0.5F + 116.0F, 196.0F, 48.0F)

        Dim totalSecs As Integer = CInt(Math.Floor(_elapsedTime))
        Dim mins As Integer = totalSecs \ 60
        Dim secs As Integer = totalSecs Mod 60

        Using dimBrush As New SolidBrush(Color.FromArgb(205, 18, 8, 14)),
              panelBrush As New SolidBrush(Color.FromArgb(240, 24, 20, 34)),
              borderPen As New Pen(Color.FromArgb(225, 225, 82, 98), 2.2F),
              titleFont As New Font("Segoe UI", 28.0F, FontStyle.Bold),
              badgeFont As New Font("Segoe UI", 11.0F, FontStyle.Bold),
              statFont As New Font("Segoe UI", 11.0F, FontStyle.Bold),
              btnFont As New Font("Segoe UI", 11.0F, FontStyle.Bold),
              crimsonBrush As New SolidBrush(Color.FromArgb(255, 92, 110)),
              whiteBrush As New SolidBrush(Color.FromArgb(240, 244, 252)),
              goldBrush As New SolidBrush(Color.FromArgb(255, 215, 88)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(dimBrush, ClientRectangle)

            Dim boxRect As New RectangleF(w * 0.5F - 240.0F, h * 0.5F - 180.0F, 480.0F, 372.0F)
            g.FillRectangle(panelBrush, boxRect)
            g.DrawRectangle(borderPen, boxRect.X, boxRect.Y, boxRect.Width, boxRect.Height)

            g.DrawString("GAME OVER", titleFont, crimsonBrush, New RectangleF(boxRect.X, boxRect.Y + 18.0F, boxRect.Width, 48.0F), centerFmt)

            If _isNewRecord Then
                Using recBg As New SolidBrush(Color.FromArgb(55, 255, 215, 78)),
                      recPen As New Pen(Color.FromArgb(230, 255, 215, 78), 1.5F)
                    Dim recRect As New RectangleF(w * 0.5F - 110.0F, boxRect.Y + 68.0F, 220.0F, 28.0F)
                    g.FillRectangle(recBg, recRect)
                    g.DrawRectangle(recPen, recRect.X, recRect.Y, recRect.Width, recRect.Height)
                    g.DrawString("★ NEW RECORD! ★", badgeFont, goldBrush, recRect, centerFmt)
                End Using
            End If

            g.DrawString(String.Format(CultureInfo.InvariantCulture, "Waktu Bertahan : {0:00}:{1:00}", mins, secs), statFont, whiteBrush, New RectangleF(boxRect.X, boxRect.Y + 108.0F, boxRect.Width, 26.0F), centerFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "Level Tercapai : {0}", _player.Level), statFont, whiteBrush, New RectangleF(boxRect.X, boxRect.Y + 138.0F, boxRect.Width, 26.0F), centerFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "Skor Akhir : {0}   |   Kill : {1}", _score, _killCount), statFont, whiteBrush, New RectangleF(boxRect.X, boxRect.Y + 168.0F, boxRect.Width, 26.0F), centerFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "Noble Phantasm : {0} / 5   (Best: {1})", _player.Evolutions.Count, _highScore.BestScore), statFont, goldBrush, New RectangleF(boxRect.X, boxRect.Y + 198.0F, boxRect.Width, 26.0F), centerFmt)

            DrawInteractiveButton(g, _restartButtonRect, "MAIN LAGI  [R]", Color.FromArgb(205, 62, 84), btnFont, centerFmt)
            DrawInteractiveButton(g, _menuButtonRect, "KE MENU  [M]", Color.FromArgb(68, 86, 128), btnFont, centerFmt)
        End Using
    End Sub

    Private Sub DrawVictoryOverlay(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        _restartButtonRect = New RectangleF(w * 0.5F - 210.0F, h * 0.5F + 116.0F, 196.0F, 48.0F)
        _menuButtonRect = New RectangleF(w * 0.5F + 14.0F, h * 0.5F + 116.0F, 196.0F, 48.0F)

        Dim totalSecs As Integer = CInt(Math.Floor(_elapsedTime))
        Dim mins As Integer = totalSecs \ 60
        Dim secs As Integer = totalSecs Mod 60

        Using dimBrush As New SolidBrush(Color.FromArgb(200, 12, 16, 28)),
              panelBrush As New SolidBrush(Color.FromArgb(242, 22, 26, 44)),
              borderPen As New Pen(Color.FromArgb(245, 255, 215, 78), 2.6F),
              titleFont As New Font("Segoe UI", 24.0F, FontStyle.Bold),
              badgeFont As New Font("Segoe UI", 11.0F, FontStyle.Bold),
              statFont As New Font("Segoe UI", 11.0F, FontStyle.Bold),
              btnFont As New Font("Segoe UI", 11.0F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 218, 82)),
              cyanBrush As New SolidBrush(Color.FromArgb(115, 225, 255)),
              whiteBrush As New SolidBrush(Color.FromArgb(242, 246, 255)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(dimBrush, ClientRectangle)

            Dim boxRect As New RectangleF(w * 0.5F - 255.0F, h * 0.5F - 180.0F, 510.0F, 372.0F)
            g.FillRectangle(panelBrush, boxRect)
            g.DrawRectangle(borderPen, boxRect.X, boxRect.Y, boxRect.Width, boxRect.Height)

            g.DrawString("STAGE CLEAR / VICTORY!", titleFont, goldBrush, New RectangleF(boxRect.X, boxRect.Y + 18.0F, boxRect.Width, 48.0F), centerFmt)

            If _isNewRecord Then
                Using recBg As New SolidBrush(Color.FromArgb(65, 255, 215, 78)),
                      recPen As New Pen(Color.FromArgb(240, 255, 215, 78), 1.5F)
                    Dim recRect As New RectangleF(w * 0.5F - 110.0F, boxRect.Y + 68.0F, 220.0F, 28.0F)
                    g.FillRectangle(recBg, recRect)
                    g.DrawRectangle(recPen, recRect.X, recRect.Y, recRect.Width, recRect.Height)
                    g.DrawString("★ NEW RECORD! ★", badgeFont, goldBrush, recRect, centerFmt)
                End Using
            End If

            g.DrawString(String.Format(CultureInfo.InvariantCulture, "Final Boss Dikalahkan  •  {0}", GetCurrentStage().Name), statFont, cyanBrush, New RectangleF(boxRect.X, boxRect.Y + 104.0F, boxRect.Width, 26.0F), centerFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "Waktu Clear : {0:00}:{1:00}   |   Level : {2}", mins, secs, _player.Level), statFont, whiteBrush, New RectangleF(boxRect.X, boxRect.Y + 136.0F, boxRect.Width, 26.0F), centerFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "Skor Akhir : {0}   |   Total Kill : {1}", _score, _killCount), statFont, whiteBrush, New RectangleF(boxRect.X, boxRect.Y + 168.0F, boxRect.Width, 26.0F), centerFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "Noble Phantasm : {0} / 5   (Best: {1})", _player.Evolutions.Count, _highScore.BestScore), statFont, goldBrush, New RectangleF(boxRect.X, boxRect.Y + 200.0F, boxRect.Width, 26.0F), centerFmt)

            DrawInteractiveButton(g, _restartButtonRect, "MAIN LAGI  [R]", Color.FromArgb(46, 138, 218), btnFont, centerFmt)
            DrawInteractiveButton(g, _menuButtonRect, "KE MENU  [M]", Color.FromArgb(68, 86, 128), btnFont, centerFmt)
        End Using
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
