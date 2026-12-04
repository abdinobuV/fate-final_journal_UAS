Option Strict On
Option Explicit On

Imports System.Diagnostics
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Drawing.Text
Imports System.Globalization

Partial Public Class Form1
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
                _bossWarningText = If(isFinalWarning,
                    String.Format(CultureInfo.InvariantCulture, "LOSTBELT KING {0} APPROACHING!", GetCurrentStage().LostbeltKingName.ToUpperInvariant()),
                    "WARNING: BOSS APPROACHING!")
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

        If _elapsedTime >= _nextFouRunnerTime Then
            _nextFouRunnerTime += If(_playMode = PlayMode.EndlessMode, 150.0F, 180.0F)
            SpawnFouRunner()
        End If

        If _elapsedTime >= _nextRingSwarmTime Then
            _nextRingSwarmTime += If(_playMode = PlayMode.EndlessMode, Math.Max(30.0F, 60.0F - endlessMins * 2.5F), 65.0F)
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
                Dim endProg As Single = Math.Clamp(_elapsedTime / 360.0F, 0.0F, 1.0F)
                interval = Math.Max(0.16F, 2.05F - 1.85F * MathF.Pow(endProg, 0.72F) - Math.Max(0.0F, endlessMins - 6.0F) * 0.02F)
                burstCount = Math.Min(12, 1 + CInt(Math.Floor(_elapsedTime / 75.0F)) + CInt(Math.Floor(Math.Max(0.0F, endlessMins - 5.0F) * 0.65F)))
            Else
                Dim progress As Single = Math.Clamp(_elapsedTime / 540.0F, 0.0F, 1.0F)
                Dim baseInterval As Single = 2.35F - 2.05F * MathF.Pow(progress, 0.72F)
                Dim diffFactor As Single = 1.0F - Math.Min(0.22F, CSng(lvlIdx) * 0.02F) * progress
                interval = Math.Max(0.24F, baseInterval * diffFactor)
                Dim timeBurst As Integer = 1 + CInt(Math.Floor(_elapsedTime / 110.0F))
                Dim lateDiffBurst As Integer = If(_elapsedTime >= 180.0F, lvlIdx \ 4, 0)
                burstCount = Math.Min(7, timeBurst + lateDiffBurst)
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
        Dim canFast As Boolean = (_elapsedTime >= 60.0F)
        Dim canRanged As Boolean = (_elapsedTime >= 105.0F)
        Dim canTank As Boolean = (_elapsedTime >= 180.0F)
        If canTank AndAlso roll < Math.Min(30, 10 + (waveTier + endlessBoost) * 2) Then
            kind = EnemyKind.Tank
        ElseIf canRanged AndAlso roll < Math.Min(52, 24 + (waveTier + endlessBoost) * 3) Then
            kind = EnemyKind.Ranged
        ElseIf canFast AndAlso roll < Math.Min(74, 44 + (waveTier + endlessBoost) * 4) Then
            kind = EnemyKind.Fast
        Else
            kind = EnemyKind.Normal
        End If

        SpawnEnemyAt(kind, pos.X, pos.Y, waveTier)
    End Sub

    Private Sub SpawnRingSwarm(waveTier As Integer)
        Dim regularCount As Integer = 0
        For Each enemy As EnemyEntity In _enemies
            If enemy.Kind <> EnemyKind.Boss Then
                regularCount += 1
            End If
        Next
        Dim enemyCap As Integer = GetActiveRegularEnemyCap()
        Dim maxAllowed As Integer = Math.Max(0, (enemyCap + 10) - regularCount)
        If maxAllowed < 6 Then
            Return
        End If

        Dim desiredCount As Integer
        If _playMode = PlayMode.EndlessMode Then
            desiredCount = Math.Min(34, 10 + CInt(Math.Floor(_elapsedTime / 45.0F)) * 2 + CInt(Math.Floor(GetEndlessElapsedMinutes() * 1.5F)))
        Else
            Dim lvlIdx As Integer = GetLevelDifficultyIndex()
            desiredCount = Math.Min(24, 8 + CInt(Math.Floor(_elapsedTime / 65.0F)) * 2 + If(_elapsedTime >= 240.0F, lvlIdx \ 3, 0))
        End If
        Dim count As Integer = Math.Min(desiredCount, maxAllowed)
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
            Dim kind As EnemyKind = If(_playMode = PlayMode.EndlessMode AndAlso _elapsedTime >= 240.0F AndAlso (i Mod 11 = 0),
                EnemyKind.Tank,
                If(_elapsedTime >= 90.0F AndAlso (i Mod 5 = 0), EnemyKind.Fast, EnemyKind.Normal))
            SpawnEnemyAt(kind, sx, sy, waveTier)
            SpawnParticles(sx, sy, 3, Color.FromArgb(255, 130, 90), 90.0F)
        Next

        ShowFloatingBanner("RING SWARM!", Color.FromArgb(255, 148, 78), Color.FromArgb(44, 22, 54), 2.1F)
        TriggerScreenShake(0.22F, 4.5F)
    End Sub

    Private Sub SpawnFouRunner()
        Dim pos As PointF = PickEdgeSpawnPosition(64.0F)
        Dim dxCenter As Single = _player.X + CSng(_rng.Next(-140, 141)) - pos.X
        Dim dyCenter As Single = _player.Y + CSng(_rng.Next(-140, 141)) - pos.Y
        Dim dLen As Single = MathF.Sqrt(dxCenter * dxCenter + dyCenter * dyCenter)
        Dim dirX As Single = If(dLen > 1.0F, dxCenter / dLen, 1.0F)
        Dim dirY As Single = If(dLen > 1.0F, dyCenter / dLen, 0.25F)
        Dim hpVal As Integer = Math.Max(90, CInt(Math.Round(160.0F * GetDifficultyHpMultiplier())))

        Dim fou As New EnemyEntity() With {
            .Id = _nextEnemyId,
            .Kind = EnemyKind.FouRunner,
            .X = pos.X,
            .Y = pos.Y,
            .Radius = 22.0F,
            .MaxHP = hpVal,
            .HP = hpVal,
            .Speed = 230.0F,
            .ContactDamage = 0,
            .ExpValue = 160,
            .ScoreValue = 800,
            .ActionTimer = 18.0F,
            .ActionDirX = dirX,
            .ActionDirY = dirY,
            .StrafePhase = CSng(_rng.NextDouble() * Math.PI * 2.0)
        }
        _nextEnemyId += 1
        _enemies.Add(fou)
        SoundManager.PlayLevelUp()
        ShowFloatingBanner(L("★ FOU RUNNER SPOTTED! CATCH FOR +120 QP & LOOT!", "★ FOU RUNNER MUNCUL! KEJAR UNTUK +120 QP & LOOT!"),
            Color.FromArgb(255, 226, 86), Color.FromArgb(42, 34, 14), 2.8F)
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
                enemy.ExpValue = 4
                enemy.ScoreValue = CInt(Math.Round(25.0F * scoreMult))
                enemy.AttackCooldown = 1.5F + CSng(_rng.NextDouble() * 1.4)
            Case EnemyKind.Tank
                enemy.Radius = 29.0F
                enemy.MaxHP = CInt(Math.Round(95.0F * hpScale))
                enemy.Speed = 66.0F * speedScale
                enemy.ContactDamage = CInt(Math.Round(18.0F * dmgMult))
                enemy.ExpValue = 10
                enemy.ScoreValue = CInt(Math.Round(55.0F * scoreMult))
                enemy.AttackCooldown = 2.0F + CSng(_rng.NextDouble() * 1.4)
            Case EnemyKind.Ranged
                enemy.Radius = 19.0F
                enemy.MaxHP = CInt(Math.Round(30.0F * hpScale))
                enemy.Speed = 84.0F * speedScale
                enemy.ContactDamage = CInt(Math.Round(10.0F * dmgMult))
                enemy.ExpValue = 7
                enemy.ScoreValue = CInt(Math.Round(35.0F * scoreMult))
                enemy.AttackCooldown = 1.4F + CSng(_rng.NextDouble() * 1.1)
            Case Else
                enemy.Radius = 21.0F
                enemy.MaxHP = CInt(Math.Round(36.0F * hpScale))
                enemy.Speed = 94.0F * speedScale
                enemy.ContactDamage = CInt(Math.Round(12.0F * dmgMult))
                enemy.ExpValue = 5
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
        Dim levelHpMult As Single = If(_playMode = PlayMode.EndlessMode,
            GetDifficultyHpMultiplier(),
            (1.0F + CSng(lvlIdx) * 0.40F) * (1.0F + CSng(GetLostbeltDifficultyIndex()) * 0.18F))
        Dim levelSpeedMult As Single = GetDifficultySpeedMultiplier()
        Dim levelDmgMult As Single = GetDifficultyDamageMultiplier()
        Dim levelScoreMult As Single = GetDifficultyScoreMultiplier()
        Dim stage As StageTheme = GetCurrentStage()
        Dim stageId As String = stage.Id

        If isFinalBoss Then
            bossHp = CInt(Math.Round(1850.0F * levelHpMult))
            radius = 56.0F
            speed = 90.0F * levelSpeedMult
            contactDmg = CInt(Math.Round(26.0F * levelDmgMult))
            expVal = 300
            scoreVal = CInt(Math.Round(2500.0F * levelScoreMult))
            title = String.Format(CultureInfo.InvariantCulture, "{0} LOSTBELT KING: {1}", stage.ChapterCode, stage.LostbeltKingName.ToUpperInvariant())
            If Not String.IsNullOrEmpty(stage.LostbeltKingTitle) Then
                ShowFloatingBanner(String.Format(CultureInfo.InvariantCulture, "{0} — {1}", stage.LostbeltKingName.ToUpperInvariant(), stage.LostbeltKingTitle.ToUpperInvariant()), stage.AccentColor, Color.FromArgb(32, 16, 40), 2.8F)
            End If
        ElseIf _playMode = PlayMode.EndlessMode AndAlso (_bossCount Mod 3 = 0) Then
            bossHp = CInt(Math.Round(CSng(460 + (_bossCount - 1) * 340) * 1.45F * levelHpMult))
            radius = 50.0F
            speed = (76.0F + CSng(Math.Min(6, _bossCount - 1)) * 7.0F) * levelSpeedMult
            contactDmg = CInt(Math.Round(CSng(20 + Math.Min(16, (_bossCount - 1) * 3)) * levelDmgMult))
            expVal = 200 + (_bossCount - 1) * 35
            scoreVal = CInt(Math.Round(CSng(1200 + (_bossCount - 1) * 300) * levelScoreMult))
            Dim overlordName As String
            Select Case stageId
                Case "lb1" : overlordName = "OPRICHNINA TITAN"
                Case "lb2" : overlordName = "SURTR ICE GIANT"
                Case "lb3" : overlordName = "IMPERIAL AUTOMATON"
                Case "lb4" : overlordName = "KALI AVATAR"
                Case "lb5" : overlordName = "MECHA OLYMPIAN"
                Case "lb6" : overlordName = "MORS CALAMITY"
                Case "lb7" : overlordName = "XIBALBA COLOSSUS"
                Case Else : overlordName = "LOSTBELT OVERLORD"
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
                Case "lb1" : miniTitles = {"YAGA VANGUARD", "FROST OPRICHNIK"}
                Case "lb2" : miniTitles = {"VALKYRIE SISTER", "JOTUN GUARDIAN"}
                Case "lb3" : miniTitles = {"XIANYANG CAPTAIN", "TERRACOTTA GUARD"}
                Case "lb4" : miniTitles = {"LOKAPALA KNIGHT", "YUGA CHIMERA"}
                Case "lb5" : miniTitles = {"ATLANTEAN CENTURION", "ROMAN TRIBUNE"}
                Case "lb6" : miniTitles = {"TAM LIN KNIGHT", "BOGGART WARLORD"}
                Case "lb7" : miniTitles = {"OCELOMEH WARRIOR", "DINOS CHAMPION"}
                Case Else : miniTitles = {"LOSTBELT WARDEN", "CRYPTIC EXECUTOR"}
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

    Private Function GetDirectionalAimAngle(maxRange As Single, Optional prioritizeBoss As Boolean = False) As Single
        If _useCursorAim Then
            Dim worldMouseX As Single = _cameraX + _mousePos.X
            Dim worldMouseY As Single = _cameraY + _mousePos.Y
            Dim dx As Single = worldMouseX - _player.X
            Dim dy As Single = worldMouseY - _player.Y
            If dx * dx + dy * dy > 4.0F Then
                Return MathF.Atan2(dy, dx)
            End If
            Return _player.AimAngle
        End If
        Dim target As EnemyEntity = FindNearestEnemy(_player.X, _player.Y, maxRange, prioritizeBoss)
        Return If(target IsNot Nothing, MathF.Atan2(target.Y - _player.Y, target.X - _player.X), _player.AimAngle)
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
                Dim angle As Single = GetDirectionalAimAngle(If(hasSixRealms, 340.0F, 260.0F), False)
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
                If _useCursorAim OrElse target IsNot Nothing Then
                    Dim baseAng As Single = GetDirectionalAimAngle(640.0F, False)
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
                    Dim angle As Single = GetDirectionalAimAngle(680.0F, True)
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
                Dim angle As Single = GetDirectionalAimAngle(If(hasSecret, 640.0F, 340.0F), False)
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
                If _useCursorAim OrElse target IsNot Nothing Then
                    Dim baseAng As Single = GetDirectionalAimAngle(740.0F, True)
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
                Dim baseAng As Single = GetDirectionalAimAngle(540.0F, False)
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

        SoundManager.PlayNoblePhantasm(pair.NpKind)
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
            If enemy.IsFinalBoss OrElse (_playMode = PlayMode.EndlessMode AndAlso (_bossCount Mod 3 = 0)) Then
                TriggerSlowMotion(0.28F, 0.25F)
            End If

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
        ElseIf enemy.Kind = EnemyKind.FouRunner Then
            _highScore.TotalQP += 120
            ScoreManager.SaveHighScore(_highScore)
            For i As Integer = 1 To 8
                Dim ang As Single = CSng(_rng.NextDouble() * Math.PI * 2.0)
                Dim dist As Single = CSng(_rng.Next(12, 48))
                AddExpOrb(enemy.X + MathF.Cos(ang) * dist, enemy.Y + MathF.Sin(ang) * dist, 18, False)
            Next
            AddExpOrb(enemy.X + 12.0F, enemy.Y - 10.0F, 28, True)
            SpawnSpecialPickup(PickupKind.MiniChest, enemy.X, enemy.Y)
            SoundManager.PlayChestOpen()
            SpawnStarParticles(enemy.X, enemy.Y, 18, Color.FromArgb(255, 224, 82), 230.0F, 8.2F)
            AddDamageText(enemy.X, enemy.Y - 32.0F, "+120 QP!", Color.FromArgb(255, 228, 86), True, 1.3F)
            ShowFloatingBanner(L("★ FOU CAUGHT! +120 QP & GOLDEN LOOT!", "★ FOU TERTANGKAP! +120 QP & LOOT EMAS!"), Color.FromArgb(255, 226, 86), Color.FromArgb(46, 36, 14), 2.4F)
        Else
            AddExpOrb(enemy.X, enemy.Y, enemy.ExpValue, False)

            If _rng.Next(100) < 6 Then
                AddExpOrb(enemy.X + 10.0F, enemy.Y - 8.0F, 18, True)
            End If
            If enemy.Kind = EnemyKind.Tank AndAlso _rng.Next(100) < 2 Then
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
                _lastEarnedQP = ScoreManager.AwardRunQP(_highScore, _score, _killCount, _elapsedTime, False, GetLostbeltQpMultiplier())
                RecordNewlyUnlockedPairs(ScoreManager.SyncMilestonePairUnlocks(_highScore))
                Dim goPair As MasterServantPairSpec = GetCurrentPair()
                Dim goPairLabel As String = GameKeys.GetPairMasterDisplayName(goPair, _highScore.MasterGender).Split(" "c)(0) & " + " & goPair.ServantName.Split(" "c)(0)
                ScoreManager.RecordRunHistory(_highScore, goPairLabel, _playMode = PlayMode.EndlessMode, If(_playMode = PlayMode.EndlessMode, "ENDLESS", GetCurrentStage().ChapterCode), _elapsedTime, _killCount, _player.Evolutions.Count, False)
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

        If String.Equals(stageId, "lb3", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(stageId, "lb5", StringComparison.OrdinalIgnoreCase) Then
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
            Case "lb1"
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
            Case "lb2"
                Dim useFlame As Boolean = (_rng.Next(2) = 0)
                _arenaHazards.Add(New ArenaHazardEntity() With {
                    .Kind = If(useFlame, ArenaHazardKind.FlamePillar, ArenaHazardKind.FrostZone),
                    .X = clampedX,
                    .Y = clampedY,
                    .Radius = If(useFlame, 84.0F, 94.0F),
                    .TelegraphTimer = 1.05F,
                    .MaxTelegraph = 1.05F,
                    .ActiveTimer = If(useFlame, 3.6F, 5.0F),
                    .MaxActive = If(useFlame, 3.6F, 5.0F),
                    .Damage = Math.Max(6, CInt(Math.Round(If(useFlame, 13.0F, 6.5F) * dmgMult)))
                })
            Case "lb6"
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
            Case "lb7"
                Dim useSolar As Boolean = (_rng.Next(2) = 0)
                _arenaHazards.Add(New ArenaHazardEntity() With {
                    .Kind = If(useSolar, ArenaHazardKind.FlamePillar, ArenaHazardKind.GravityRift),
                    .X = clampedX,
                    .Y = clampedY,
                    .Radius = If(useSolar, 88.0F, 112.0F),
                    .TelegraphTimer = 1.0F,
                    .MaxTelegraph = 1.0F,
                    .ActiveTimer = If(useSolar, 3.8F, 4.8F),
                    .MaxActive = If(useSolar, 3.8F, 4.8F),
                    .Damage = Math.Max(7, CInt(Math.Round(If(useSolar, 14.0F, 9.5F) * dmgMult)))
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
        Dim p2Bonus As Integer = If(boss.BossPhase2Triggered, 4, 0)
        AddDamageText(boss.X, boss.Y - boss.Radius - 12.0F, If(boss.BossPhase2Triggered, "OVERDRIVE NP!", "SIGNATURE NP!"), Color.FromArgb(255, 232, 118), True, 1.0F)

        Select Case boss.BossStageId
            Case "lb1"
                Dim count As Integer = If(boss.IsFinalBoss, 10, 8) + p2Bonus
                For k As Integer = 0 To count - 1
                    Dim a As Single = aimAngle + CSng(k) * (MathF.PI * 2.0F / CSng(count))
                    SpawnBossBolt(boss.X, boss.Y, a, 245.0F, sigDmg, Color.FromArgb(115, 232, 255))
                Next
                SpawnStageHazard("lb1", _player.X, _player.Y, True)
            Case "lb2"
                Dim count As Integer = If(boss.IsFinalBoss, 12, 9) + p2Bonus
                For k As Integer = 0 To count - 1
                    Dim a As Single = aimAngle + CSng(k) * (MathF.PI * 2.0F / CSng(count))
                    Dim boltCol As Color = If(k Mod 2 = 0, Color.FromArgb(118, 226, 255), Color.FromArgb(255, 118, 74))
                    SpawnBossBolt(boss.X, boss.Y, a, 235.0F, sigDmg, boltCol)
                Next
                SpawnStageHazard("lb2", _player.X, _player.Y, True)
                If boss.IsFinalBoss OrElse boss.BossPhase2Triggered Then
                    SpawnStageHazard("lb2", _player.X + 115.0F, _player.Y - 65.0F, True)
                End If
            Case "lb3"
                Dim count As Integer = If(boss.IsFinalBoss, 12, 8) + p2Bonus
                For k As Integer = 0 To count - 1
                    Dim a As Single = aimAngle + CSng(k) * (MathF.PI * 2.0F / CSng(count))
                    Dim boltCol As Color = If(k Mod 2 = 0, Color.FromArgb(255, 212, 86), Color.FromArgb(255, 92, 126))
                    SpawnBossBolt(boss.X, boss.Y, a, 265.0F, sigDmg, boltCol)
                Next
                SpawnStageHazard("lb3", _player.X, _player.Y, True)
            Case "lb4"
                Dim count As Integer = If(boss.IsFinalBoss, 12, 10) + p2Bonus
                For k As Integer = 0 To count - 1
                    Dim a As Single = aimAngle + CSng(k) * (MathF.PI * 2.0F / CSng(count))
                    SpawnBossBolt(boss.X, boss.Y, a, 235.0F, sigDmg, Color.FromArgb(215, 142, 255))
                    If boss.BossPhase2Triggered AndAlso (k Mod 2 = 0) Then
                        SpawnBossBolt(boss.X, boss.Y, a + 0.14F, 185.0F, sigDmg, Color.FromArgb(255, 208, 88))
                    End If
                Next
                SpawnStageHazard("lb4", _player.X, _player.Y, True)
            Case "lb5"
                Dim fanCount As Integer = If(boss.IsFinalBoss, 7, 5) + If(boss.BossPhase2Triggered, 2, 0)
                Dim halfSpread As Single = 0.58F
                For k As Integer = 0 To fanCount - 1
                    Dim frac As Single = If(fanCount > 1, CSng(k) / CSng(fanCount - 1) - 0.5F, 0.0F)
                    Dim a As Single = aimAngle + frac * 2.0F * halfSpread
                    SpawnBossBolt(boss.X, boss.Y, a, 315.0F, sigDmg, Color.FromArgb(255, 224, 98))
                Next
                SpawnStageHazard("lb5", _player.X, _player.Y, True)
            Case "lb6"
                Dim count As Integer = If(boss.IsFinalBoss, 11, 8) + p2Bonus
                For k As Integer = 0 To count - 1
                    Dim a As Single = aimAngle + CSng(k) * (MathF.PI * 2.0F / CSng(count))
                    Dim faeCol As Color = If(k Mod 2 = 0, Color.FromArgb(132, 248, 212), Color.FromArgb(255, 168, 218))
                    SpawnBossBolt(boss.X, boss.Y, a, 225.0F, sigDmg, faeCol)
                Next
                SpawnStageHazard("lb6", _player.X, _player.Y, True)
            Case Else
                Dim count As Integer = If(boss.IsFinalBoss, 12, 9) + p2Bonus
                For k As Integer = 0 To count - 1
                    Dim a As Single = aimAngle + CSng(k) * (MathF.PI * 2.0F / CSng(count))
                    Dim sunCol As Color = If(k Mod 2 = 0, Color.FromArgb(255, 218, 78), Color.FromArgb(95, 242, 175))
                    SpawnBossBolt(boss.X, boss.Y, a, 255.0F, sigDmg, sunCol)
                Next
                SpawnStageHazard("lb7", _player.X, _player.Y, True)
                If boss.IsFinalBoss OrElse boss.BossPhase2Triggered Then
                    SpawnStageHazard("lb7", _player.X - 95.0F, _player.Y + 75.0F, True)
                End If
        End Select

        SpawnParticles(boss.X, boss.Y, 16, stageCol, 220.0F)
    End Sub

    Private Sub UpdateEnemies(dt As Single)
        Dim escapedFous As List(Of Integer) = Nothing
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

            If e.Kind = EnemyKind.FouRunner Then
                e.StrafePhase += dt * 6.5F
                Dim perpX As Single = -e.ActionDirY
                Dim perpY As Single = e.ActionDirX
                Dim waveBias As Single = MathF.Sin(e.StrafePhase) * 0.45F
                Dim stepX As Single = (e.ActionDirX + perpX * waveBias) * e.Speed * freezeSlow * dt
                Dim stepY As Single = (e.ActionDirY + perpY * waveBias) * e.Speed * freezeSlow * dt
                e.X += stepX
                e.Y += stepY
                If e.X < e.Radius Then
                    e.X = e.Radius
                    e.ActionDirX = MathF.Abs(e.ActionDirX)
                ElseIf e.X > WorldWidth - e.Radius Then
                    e.X = WorldWidth - e.Radius
                    e.ActionDirX = -MathF.Abs(e.ActionDirX)
                End If
                If e.Y < e.Radius Then
                    e.Y = e.Radius
                    e.ActionDirY = MathF.Abs(e.ActionDirY)
                ElseIf e.Y > WorldHeight - e.Radius Then
                    e.Y = WorldHeight - e.Radius
                    e.ActionDirY = -MathF.Abs(e.ActionDirY)
                End If
                e.FacingLeft = (stepX < 0.0F)
                If _rng.Next(100) < 28 Then
                    SpawnParticles(e.X, e.Y, 1, Color.FromArgb(255, 224, 92), 65.0F)
                End If
                e.ActionTimer -= dt
                If e.ActionTimer <= 0.0F Then
                    AddDamageText(e.X, e.Y - 26.0F, L("FOU ESCAPED!", "FOU KABUR!"), Color.FromArgb(220, 228, 248), True, 1.0F)
                    If escapedFous Is Nothing Then
                        escapedFous = New List(Of Integer)()
                    End If
                    escapedFous.Add(i)
                End If
                Continue For
            End If

            If e.Kind = EnemyKind.Boss Then
                If Not e.BossPhase2Triggered AndAlso e.HP > 0 AndAlso e.HP <= (e.MaxHP \ 2) Then
                    e.BossPhase2Triggered = True
                    e.Speed *= 1.18F
                    e.BossAttackCooldown = Math.Min(e.BossAttackCooldown, 0.85F)
                    _bossShockwaves.Add(New BossShockwaveEffect() With {
                        .X = e.X,
                        .Y = e.Y,
                        .MaxRadius = e.Radius * 3.8F,
                        .Life = 0.48F,
                        .MaxLife = 0.48F,
                        .Color = Color.FromArgb(255, 88, 96)
                    })
                    SpawnStarParticles(e.X, e.Y, 22, Color.FromArgb(255, 198, 78), 240.0F, 8.0F)
                    TriggerScreenShake(0.45F, 11.0F)
                    SoundManager.PlayBossWarning()
                    Dim kingLabel As String = If(e.IsFinalBoss, GetCurrentStage().LostbeltKingName.ToUpperInvariant(), "BOSS")
                    ShowFloatingBanner(String.Format(CultureInfo.InvariantCulture, "PHASE 2: {0} OVERDRIVE!", kingLabel), Color.FromArgb(255, 92, 96), Color.FromArgb(46, 12, 24), 2.4F)
                End If
                Dim p2CdMult As Single = If(e.BossPhase2Triggered, 0.72F, 1.0F)
                Dim p2TelMult As Single = If(e.BossPhase2Triggered, 0.82F, 1.0F)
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
                                e.BossAttackCooldown = If(e.IsFinalBoss, 3.6F, 4.6F) * p2CdMult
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
                                e.BossAttackCooldown = If(e.IsFinalBoss, 3.6F, 4.6F) * p2CdMult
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
                            e.BossAttackCooldown = If(e.IsFinalBoss, 3.8F, 4.8F) * p2CdMult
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
                                e.BossAttackDuration = 0.80F * p2TelMult
                                e.BossAttackTimer = e.BossAttackDuration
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
                                e.BossAttackDuration = 0.80F * p2TelMult
                                e.BossAttackTimer = e.BossAttackDuration
                                e.BossTargetX = _player.X
                                e.BossTargetY = _player.Y
                                e.BossBlastRadius = If(e.IsFinalBoss, 150.0F, 118.0F)
                            Else
                                e.BossAttackType = BossAttackKind.Signature
                                e.BossAttackIsDash = False
                                e.BossAttackState = BossAttackPhase.Telegraphing
                                e.BossAttackDuration = 0.85F * p2TelMult
                                e.BossAttackTimer = e.BossAttackDuration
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
                    If (e.ShotPatternCounter Mod 2 = 0) AndAlso (_elapsedTime >= 135.0F) Then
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

        If escapedFous IsNot Nothing Then
            For ei As Integer = escapedFous.Count - 1 To 0 Step -1
                _enemies.RemoveAt(escapedFous(ei))
            Next
        End If

        ' Stronger anti-clumping separation with AABB early-out
        Dim sepCount As Integer = _enemies.Count
        For i As Integer = 0 To sepCount - 2
            Dim a As EnemyEntity = _enemies(i)
            For j As Integer = i + 1 To sepCount - 1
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
                If enemy.ContactDamage <= 0 Then
                    Continue For
                End If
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
            ElseIf roll < 63 Then
                SpawnSpecialPickup(PickupKind.MiniChest, obj.X, obj.Y)
            Else
                For i As Integer = 1 To 4
                    Dim ang As Single = CSng(i) * (MathF.PI * 0.5F)
                    AddExpOrb(obj.X + MathF.Cos(ang) * 14.0F, obj.Y + MathF.Sin(ang) * 14.0F, 8, False)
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
                    OpenTreasureChest(1)
                    Exit For
                Else
                    _specialPickups.RemoveAt(i)
                    SpawnParticles(item.X, item.Y, 20, Color.FromArgb(255, 218, 78), 220.0F)
                    ShowFloatingBanner("BOSS CHEST!", Color.FromArgb(255, 218, 78), Color.FromArgb(52, 36, 16), 2.0F)
                    Dim count As Integer = If(_escapePhaseActive OrElse (_playMode = PlayMode.EndlessMode AndAlso (_bossCount Mod 3 = 0)), 3, 2)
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
        Dim unlockedList As New List(Of MasterServantPairSpec)()
        _newlyUnlockedStageMessage = String.Empty
        If _playMode = PlayMode.LevelMode Then
            ScoreManager.TryUpdateLevelCleared(_selectedGameLevel, _highScore)
            Dim clearRes = ScoreManager.RecordLostbeltClear(_highScore, GetCurrentStage())
            _newlyUnlockedStageMessage = clearRes.NextStageName
            If clearRes.UnlockedPair IsNot Nothing Then
                unlockedList.Add(clearRes.UnlockedPair)
            End If
        End If
        _lastEarnedQP = ScoreManager.AwardRunQP(_highScore, _score, _killCount, _elapsedTime, True, GetLostbeltQpMultiplier())
        Dim milestoneUnlocked As List(Of MasterServantPairSpec) = ScoreManager.SyncMilestonePairUnlocks(_highScore)
        For Each mp As MasterServantPairSpec In milestoneUnlocked
            Dim exists As Boolean = False
            For Each ex As MasterServantPairSpec In unlockedList
                If String.Equals(ex.Id, mp.Id, StringComparison.OrdinalIgnoreCase) Then
                    exists = True
                    Exit For
                End If
            Next
            If Not exists Then
                unlockedList.Add(mp)
            End If
        Next
        RecordNewlyUnlockedPairs(unlockedList)
        Dim vicRunPair As MasterServantPairSpec = GetCurrentPair()
        Dim vicPairLabel As String = GameKeys.GetPairMasterDisplayName(vicRunPair, _highScore.MasterGender).Split(" "c)(0) & " + " & vicRunPair.ServantName.Split(" "c)(0)
        ScoreManager.RecordRunHistory(_highScore, vicPairLabel, _playMode = PlayMode.EndlessMode, If(_playMode = PlayMode.EndlessMode, "ENDLESS", GetCurrentStage().ChapterCode), _elapsedTime, _killCount, _player.Evolutions.Count, True)
        SoundManager.PlayVictory()
        _gameState = GameState.Victory
        _pressedKeys.Clear()
        _dashRequested = False
        If _playMode = PlayMode.LevelMode Then
            StartLostbeltDialogue(True)
        End If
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
        _player.ExpToNext = 20 + _player.Level * 18 + CInt(Math.Round(CSng(_player.Level * _player.Level) * 2.6F))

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
        TriggerSlowMotion(0.22F, 0.30F)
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
            Dim driftY As Single = If(themeId = "lb2" OrElse themeId = "lb4" OrElse themeId = "lb5" OrElse themeId = "lb7", -wp.VelY * 0.55F, wp.VelY)

            wp.X += driftX * dt - camDx * 0.45F
            wp.Y += driftY * dt - camDy * 0.45F

            If wp.X < -16.0F Then wp.X += viewW + 32.0F
            If wp.X > viewW + 16.0F Then wp.X -= viewW + 32.0F
            If wp.Y < -16.0F Then wp.Y += viewH + 32.0F
            If wp.Y > viewH + 16.0F Then wp.Y -= viewH + 32.0F
        Next
    End Sub
End Class
