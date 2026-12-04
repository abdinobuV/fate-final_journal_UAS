Option Strict On
Option Explicit On

Imports System.Diagnostics
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Drawing.Text
Imports System.Globalization

Partial Public Class Form1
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
                    Case "lb1"
                        fillBrush.Color = Color.FromArgb(a, 252, 254, 255)
                        g.FillEllipse(fillBrush, wp.X - wp.Size * 0.5F, wp.Y - wp.Size * 0.5F, wp.Size, wp.Size)
                        g.DrawEllipse(outlinePen, wp.X - wp.Size * 0.5F, wp.Y - wp.Size * 0.5F, wp.Size, wp.Size)
                    Case "lb2"
                        Dim isFlameMote As Boolean = (CInt(Math.Floor(wp.Phase * 2.0F)) Mod 2 = 0)
                        fillBrush.Color = If(isFlameMote, Color.FromArgb(a, 255, 142, 78), Color.FromArgb(a, 210, 242, 255))
                        g.FillEllipse(fillBrush, wp.X - wp.Size * 0.45F, wp.Y - wp.Size * 0.45F, wp.Size * 0.95F, wp.Size * 0.95F)
                    Case "lb3"
                        Dim isGoldPetal As Boolean = (wp.Alpha Mod 3 = 0)
                        fillBrush.Color = If(isGoldPetal, Color.FromArgb(a, 255, 208, 92), Color.FromArgb(a, 255, 118, 142))
                        g.FillEllipse(fillBrush, wp.X - wp.Size * 0.55F, wp.Y - wp.Size * 0.35F, wp.Size * 1.15F, wp.Size * 0.72F)
                    Case "lb4"
                        Dim isChakraGold As Boolean = (wp.Alpha Mod 2 = 0)
                        fillBrush.Color = If(isChakraGold, Color.FromArgb(a, 255, 210, 96), Color.FromArgb(a, 210, 140, 255))
                        g.FillEllipse(fillBrush, wp.X - wp.Size * 0.45F, wp.Y - wp.Size * 0.45F, wp.Size * 0.92F, wp.Size * 0.92F)
                    Case "lb5"
                        fillBrush.Color = Color.FromArgb(a, 215, 246, 255)
                        g.FillEllipse(fillBrush, wp.X - wp.Size * 0.5F, wp.Y - wp.Size * 0.5F, wp.Size, wp.Size)
                    Case "lb6"
                        fillBrush.Color = Color.FromArgb(a, 165, 248, 224)
                        g.FillEllipse(fillBrush, wp.X - wp.Size * 0.55F, wp.Y - wp.Size * 0.35F, wp.Size * 1.2F, wp.Size * 0.72F)
                    Case "lb7"
                        fillBrush.Color = Color.FromArgb(a, 255, 216, 84)
                        g.FillEllipse(fillBrush, wp.X - wp.Size * 0.48F, wp.Y - wp.Size * 0.48F, wp.Size * 0.96F, wp.Size * 0.96F)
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
        If _gameState = GameState.Playing AndAlso _useCursorAim AndAlso Not _storyDialogueActive Then
            Using retOuter As New Pen(Color.FromArgb(205, 255, 224, 86), 1.8F),
                  retInner As New Pen(Color.FromArgb(225, 118, 232, 255), 1.4F),
                  retDot As New SolidBrush(Color.FromArgb(245, 255, 234, 120))
                Dim rx As Single = _mousePos.X
                Dim ry As Single = _mousePos.Y
                g.DrawEllipse(retOuter, rx - 13.0F, ry - 13.0F, 26.0F, 26.0F)
                g.DrawLine(retInner, rx - 18.0F, ry, rx - 6.0F, ry)
                g.DrawLine(retInner, rx + 6.0F, ry, rx + 18.0F, ry)
                g.DrawLine(retInner, rx, ry - 18.0F, rx, ry - 6.0F)
                g.DrawLine(retInner, rx, ry + 6.0F, rx, ry + 18.0F)
                g.FillEllipse(retDot, rx - 2.5F, ry - 2.5F, 5.0F, 5.0F)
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

        If _storyDialogueActive AndAlso (_gameState = GameState.Playing OrElse _gameState = GameState.Victory) Then
            DrawStoryDialogueOverlay(g)
        End If

        If _showRecipeModal AndAlso (_gameState = GameState.Paused OrElse _gameState = GameState.LevelUp) Then
            DrawEvolutionRecipeModal(g)
        End If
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
                Case "lb1"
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

                Case "lb2"
                    Using frostCrackPen As New Pen(Color.FromArgb(75, theme.AccentColor), 1.6F),
                          flameVeinPen As New Pen(Color.FromArgb(72, theme.DecorColor), 1.8F),
                          runeGlow As New SolidBrush(Color.FromArgb(40, theme.AccentColor))
                        cg.DrawLine(frostCrackPen, 22, 46, 118, 112)
                        cg.DrawLine(frostCrackPen, 248, 210, 344, 286)
                        cg.DrawLine(flameVeinPen, 212, 32, 312, 118)
                        cg.DrawLine(flameVeinPen, 48, 250, 168, 338)
                        cg.FillEllipse(runeGlow, 168, 168, 48, 48)
                    End Using

                Case "lb3"
                    Using lacqPen As New Pen(Color.FromArgb(72, theme.AccentColor), 1.5F),
                          plumBrush As New SolidBrush(Color.FromArgb(52, theme.DecorColor))
                        For y As Integer = 0 To StageTileSize - 1 Step 192
                            For x As Integer = 0 To StageTileSize - 1 Step 192
                                cg.DrawRectangle(lacqPen, x + 12, y + 12, 168, 168)
                                cg.DrawRectangle(lacqPen, x + 26, y + 26, 140, 140)
                                cg.FillEllipse(plumBrush, x + 84, y + 84, 24, 24)
                            Next
                        Next
                    End Using

                Case "lb4"
                    Using riftPen As New Pen(Color.FromArgb(78, theme.DecorColor), 1.6F),
                          lotusPen As New Pen(Color.FromArgb(65, theme.AccentColor), 1.4F),
                          starBrush As New SolidBrush(Color.FromArgb(145, theme.AccentColor))
                        cg.DrawEllipse(lotusPen, 112, 112, 160, 160)
                        cg.DrawEllipse(riftPen, 146, 146, 92, 92)
                        For i As Integer = 0 To 11
                            Dim sx As Integer = (i * 113 + 31) Mod StageTileSize
                            Dim sy As Integer = (i * 79 + 19) Mod StageTileSize
                            cg.FillEllipse(starBrush, sx, sy, 4, 4)
                        Next
                    End Using

                Case "lb5"
                    Using marblePen As New Pen(Color.FromArgb(72, theme.AccentColor), 1.5F),
                          starBrush As New SolidBrush(Color.FromArgb(120, theme.DecorColor))
                        For y As Integer = 0 To StageTileSize - 1 Step 192
                            For x As Integer = 0 To StageTileSize - 1 Step 192
                                cg.DrawRectangle(marblePen, x + 10, y + 10, 172, 172)
                                cg.DrawEllipse(marblePen, x + 64, y + 64, 64, 64)
                            Next
                        Next
                        For i As Integer = 0 To 9
                            Dim sx As Integer = (i * 97 + 23) Mod StageTileSize
                            Dim sy As Integer = (i * 131 + 17) Mod StageTileSize
                            cg.FillEllipse(starBrush, sx, sy, 3, 3)
                        Next
                    End Using

                Case "lb6"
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

                Case "lb7"
                    Using sunPen As New Pen(Color.FromArgb(72, theme.AccentColor), 1.5F),
                          jadeBrush As New SolidBrush(Color.FromArgb(52, theme.DecorColor))
                        For y As Integer = 0 To StageTileSize - 1 Step 192
                            For x As Integer = 0 To StageTileSize - 1 Step 192
                                cg.DrawPolygon(sunPen, {New PointF(x + 96, y + 18), New PointF(x + 174, y + 96), New PointF(x + 96, y + 174), New PointF(x + 18, y + 96)})
                                cg.FillEllipse(jadeBrush, x + 84, y + 84, 24, 24)
                            Next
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

        If theme.Id = "lb1" Then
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

        Dim appleIcon As Bitmap = AssetManager.GetItemIcon(GameKeys.ConsumableGoldenApple)
        Dim flameOuter(4) As PointF
        Dim flameInner(4) As PointF
        Using healGlowBrush As New SolidBrush(Color.FromArgb(88, 255, 206, 72)),
              appleCoreBrush As New SolidBrush(Color.FromArgb(255, 214, 62)),
              appleRimPen As New Pen(Color.FromArgb(235, 138, 82, 14), 1.3F),
              appleLeafBrush As New SolidBrush(Color.FromArgb(84, 224, 118)),
              appleStemPen As New Pen(Color.FromArgb(128, 78, 36), 1.6F),
              whiteBrush As New SolidBrush(Color.White),
              bronzeGlowBrush As New SolidBrush(Color.FromArgb(72, 242, 152, 68)),
              bronzeBodyBrush As New SolidBrush(Color.FromArgb(245, 162, 74)),
              silverGlowBrush As New SolidBrush(Color.FromArgb(78, 92, 218, 255)),
              silverBodyBrush As New SolidBrush(Color.FromArgb(108, 226, 255)),
              goldGlowBrush As New SolidBrush(Color.FromArgb(88, 255, 218, 72)),
              goldBodyBrush As New SolidBrush(Color.FromArgb(255, 218, 72)),
              innerCoreBrush As New SolidBrush(Color.FromArgb(235, 255, 252, 232))

            For Each orb As ExpOrbEntity In _expOrbs
                If orb.X < cullLeft OrElse orb.X > cullRight OrElse orb.Y < cullTop OrElse orb.Y > cullBottom Then
                    Continue For
                End If

                Dim bobY As Single = MathF.Sin(orb.BobPhase) * 2.0F
                Dim cy As Single = orb.Y + bobY

                If orb.IsHeal Then
                    g.FillEllipse(healGlowBrush, orb.X - 13.0F, cy - 13.0F, 26.0F, 26.0F)
                    If appleIcon IsNot Nothing Then
                        g.DrawImage(appleIcon, orb.X - 9.0F, cy - 9.0F, 18.0F, 18.0F)
                    Else
                        g.FillEllipse(appleCoreBrush, orb.X - 7.5F, cy - 6.0F, 15.0F, 14.0F)
                        g.DrawEllipse(appleRimPen, orb.X - 7.5F, cy - 6.0F, 15.0F, 14.0F)
                        g.DrawLine(appleStemPen, orb.X, cy - 5.5F, orb.X + 1.5F, cy - 9.5F)
                        g.FillEllipse(appleLeafBrush, orb.X + 1.0F, cy - 10.0F, 6.0F, 3.6F)
                        g.FillEllipse(whiteBrush, orb.X - 4.0F, cy - 3.5F, 3.5F, 3.5F)
                    End If
                Else
                    Dim sway As Single = MathF.Sin(orb.BobPhase * 2.3F) * 2.0F
                    Dim isGold As Boolean = (orb.Value >= 12)
                    Dim isSilver As Boolean = (Not isGold AndAlso orb.Value >= 7)
                    Dim r As Single = If(isGold, 8.8F, If(isSilver, 7.2F, 6.2F))

                    flameOuter(0) = New PointF(orb.X + sway, cy - r * 1.45F)
                    flameOuter(1) = New PointF(orb.X + r * 0.88F, cy - r * 0.12F)
                    flameOuter(2) = New PointF(orb.X + r * 0.45F, cy + r * 0.86F)
                    flameOuter(3) = New PointF(orb.X - r * 0.45F, cy + r * 0.86F)
                    flameOuter(4) = New PointF(orb.X - r * 0.88F, cy - r * 0.12F)

                    flameInner(0) = New PointF(orb.X + sway * 0.55F, cy - r * 0.72F)
                    flameInner(1) = New PointF(orb.X + r * 0.44F, cy + r * 0.05F)
                    flameInner(2) = New PointF(orb.X + r * 0.22F, cy + r * 0.52F)
                    flameInner(3) = New PointF(orb.X - r * 0.22F, cy + r * 0.52F)
                    flameInner(4) = New PointF(orb.X - r * 0.44F, cy + r * 0.05F)

                    Dim gBrush As SolidBrush = If(isGold, goldGlowBrush, If(isSilver, silverGlowBrush, bronzeGlowBrush))
                    Dim bBrush As SolidBrush = If(isGold, goldBodyBrush, If(isSilver, silverBodyBrush, bronzeBodyBrush))
                    g.FillEllipse(gBrush, orb.X - r * 1.35F, cy - r * 1.25F, r * 2.7F, r * 2.6F)
                    g.FillPolygon(bBrush, flameOuter)
                    g.FillPolygon(innerCoreBrush, flameInner)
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
              pinBrush As New SolidBrush(Color.FromArgb(220, 14, 34, 48)),
              pinText As New SolidBrush(Color.FromArgb(135, 252, 255))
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
            g.DrawString("ESCAPE!", _worldPinFont, pinText, pinRect, _fmtCenter)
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
              fouRingPen As New Pen(Color.FromArgb(240, 255, 224, 82), 2.8F),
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
                    Case EnemyKind.FouRunner : ringPen = fouRingPen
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

                        Case EnemyKind.FouRunner
                            Dim furCol As Color = If(isFlashing, Color.White, Color.FromArgb(248, 248, 255))
                            Dim earTipCol As Color = If(isFlashing, Color.White, Color.FromArgb(215, 206, 235))
                            Dim r As Single = enemy.Radius * 0.92F
                            Using furBr As New SolidBrush(furCol),
                                  earBr As New SolidBrush(earTipCol),
                                  eyeBr As New SolidBrush(Color.FromArgb(235, 62, 118)),
                                  goldGemBr As New SolidBrush(Color.FromArgb(255, 216, 72)),
                                  outlinePen As New Pen(Color.FromArgb(32, 26, 46), 1.8F)
                                ' Fluffy tail
                                g.FillEllipse(furBr, -r * 1.15F, -r * 0.25F, r * 0.72F, r * 0.68F)
                                g.DrawEllipse(outlinePen, -r * 1.15F, -r * 0.25F, r * 0.72F, r * 0.68F)
                                ' Body + chest fluff
                                g.FillEllipse(furBr, -r * 0.85F, -r * 0.45F, r * 1.70F, r * 1.28F)
                                g.DrawEllipse(outlinePen, -r * 0.85F, -r * 0.45F, r * 1.70F, r * 1.28F)
                                ' Long squirrel-cat Fou ears
                                g.FillEllipse(earBr, -r * 0.55F, -r * 1.45F, r * 0.46F, r * 0.95F)
                                g.DrawEllipse(outlinePen, -r * 0.55F, -r * 1.45F, r * 0.46F, r * 0.95F)
                                g.FillEllipse(earBr, r * 0.12F, -r * 1.45F, r * 0.46F, r * 0.95F)
                                g.DrawEllipse(outlinePen, r * 0.12F, -r * 1.45F, r * 0.46F, r * 0.95F)
                                ' Head
                                g.FillEllipse(furBr, -r * 0.65F, -r * 0.92F, r * 1.32F, r * 1.05F)
                                g.DrawEllipse(outlinePen, -r * 0.65F, -r * 0.92F, r * 1.32F, r * 1.05F)
                                ' Cute ruby eyes & golden crown charm
                                g.FillEllipse(eyeBr, r * 0.05F, -r * 0.52F, 4.5F, 5.2F)
                                g.FillEllipse(eyeBr, r * 0.36F, -r * 0.52F, 4.5F, 5.2F)
                                g.FillEllipse(goldGemBr, -3.0F, -r * 1.06F, 7.0F, 7.0F)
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
                ElseIf enemy.Kind = EnemyKind.FouRunner Then
                    Dim barW As Single = enemy.Radius * 2.1F
                    Dim barX As Single = enemy.X - barW * 0.5F
                    Dim barY As Single = enemy.Y - enemy.Radius - 22.0F
                    Dim ratio As Single = Math.Clamp(CSng(enemy.HP) / CSng(Math.Max(1, enemy.MaxHP)), 0.0F, 1.0F)
                    g.FillRectangle(hpTrackBrush, barX, barY, barW, 5.0F)
                    If ratio > 0.0F Then
                        Using goldBarBr As New SolidBrush(Color.FromArgb(255, 218, 72))
                            g.FillRectangle(goldBarBr, barX, barY, barW * ratio, 5.0F)
                        End Using
                    End If
                    g.DrawString("FOU!", _worldPinFont, Brushes.Gold, enemy.X, barY - 12.0F, _fmtTopCenter)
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
                              pilTxtBrush As New SolidBrush(Color.FromArgb(alpha, proj.ColorSecondary))
                            g.FillEllipse(pilGlow, -pw * 0.72F, -ph * 0.85F, pw * 1.44F, ph * 1.70F)
                            Dim pilRect As New RectangleF(-pw * 0.5F, -ph * 0.5F, pw, ph)
                            g.FillRectangle(pilBrush, pilRect)
                            g.DrawRectangle(pilPen, pilRect.X, pilRect.Y, pilRect.Width, pilRect.Height)
                            g.DrawRectangle(pilRim, pilRect.X + 2.5F, pilRect.Y + 2.5F, pilRect.Width - 5.0F, pilRect.Height - 5.0F)
                            g.DrawString(pilLabel, _worldPillowFont, pilTxtBrush, pilRect, _fmtCenter)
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

        Using shadowBrush As New SolidBrush(Color.Black),
              textBrush As New SolidBrush(Color.White)
            For Each txt As DamageTextEntity In _damageTexts
                If txt.X < cullLeft OrElse txt.X > cullRight OrElse txt.Y < cullTop OrElse txt.Y > cullBottom Then
                    Continue For
                End If
                Dim ratio As Single = Math.Clamp(txt.Life / txt.MaxLife, 0.0F, 1.0F)
                Dim alpha As Integer = CInt(Math.Round(255.0F * ratio))
                Dim f As Font = If(txt.IsCritOrBig, _dmgBigFont, _dmgNormalFont)

                shadowBrush.Color = Color.FromArgb(alpha, 12, 14, 22)
                textBrush.Color = Color.FromArgb(alpha, txt.Color)
                g.DrawString(txt.Text, f, shadowBrush, txt.X - 1.0F, txt.Y, _fmtTopCenter)
                g.DrawString(txt.Text, f, shadowBrush, txt.X + 1.0F, txt.Y, _fmtTopCenter)
                g.DrawString(txt.Text, f, shadowBrush, txt.X, txt.Y - 1.0F, _fmtTopCenter)
                g.DrawString(txt.Text, f, shadowBrush, txt.X, txt.Y + 1.0F, _fmtTopCenter)
                g.DrawString(txt.Text, f, textBrush, txt.X, txt.Y, _fmtTopCenter)
            Next
        End Using
    End Sub
End Class
