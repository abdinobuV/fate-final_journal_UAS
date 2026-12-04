Option Strict On
Option Explicit On

Imports System.Diagnostics
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Drawing.Text
Imports System.Globalization

Partial Public Class Form1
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

            Dim aimRect As New RectangleF(w - 166.0F, 194.0F, 154.0F, 17.0F)
            Using aimBg As New SolidBrush(Color.FromArgb(210, 14, 20, 34)),
                  aimPen As New Pen(If(_useCursorAim, Color.FromArgb(235, 255, 214, 78), Color.FromArgb(145, 95, 185, 245)), 1.2F),
                  aimBrush As New SolidBrush(If(_useCursorAim, Color.FromArgb(255, 224, 92), Color.FromArgb(135, 228, 255)))
                g.FillRectangle(aimBg, aimRect)
                g.DrawRectangle(aimPen, aimRect.X, aimRect.Y, aimRect.Width, aimRect.Height)
                Dim aimTxt As String = If(_useCursorAim, L("[F] AIM: CURSOR", "[F] BIDIK: KURSOR"), L("[F] AIM: AUTO", "[F] BIDIK: OTOMATIS"))
                g.DrawString(aimTxt, gutsFont, aimBrush, aimRect, centerFmt)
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
                    String.Format(CultureInfo.InvariantCulture, "REC. LV.{0}  •  {1} ({2})", _selectedGameLevel, st.Name, hzName))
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
            If enemy.Kind <> EnemyKind.Boss AndAlso enemy.Kind <> EnemyKind.FouRunner Then
                Continue For
            End If
            If enemy.X >= leftBound AndAlso enemy.X <= rightBound AndAlso enemy.Y >= topBound AndAlso enemy.Y <= bottomBound Then
                Continue For
            End If
            Dim isFou As Boolean = (enemy.Kind = EnemyKind.FouRunner)
            Dim distWorld As Single = MathF.Sqrt((enemy.X - _player.X) * (enemy.X - _player.X) + (enemy.Y - _player.Y) * (enemy.Y - _player.Y))
            DrawEdgeArrow(g, enemy.X - _cameraX, enemy.Y - _cameraY, centerX, centerY, padX, padTop, viewW - padX, viewH - padBottom,
                If(isFou, Color.FromArgb(255, 218, 72), Color.FromArgb(245, 58, 72)),
                If(isFou, Color.White, Color.FromArgb(255, 215, 78)),
                True, If(isFou, "FOU", "BOSS"), distWorld)
        Next

        For Each orb As ExpOrbEntity In _expOrbs
            If Not orb.IsHeal Then
                Continue For
            End If
            If orb.X >= leftBound AndAlso orb.X <= rightBound AndAlso orb.Y >= topBound AndAlso orb.Y <= bottomBound Then
                Continue For
            End If
            Dim distWorld As Single = MathF.Sqrt((orb.X - _player.X) * (orb.X - _player.X) + (orb.Y - _player.Y) * (orb.Y - _player.Y))
            DrawEdgeArrow(g, orb.X - _cameraX, orb.Y - _cameraY, centerX, centerY, padX, padTop, viewW - padX, viewH - padBottom, Color.FromArgb(72, 228, 132), Color.White, False, "APPLE", distWorld)
        Next

        If _escapePortal.IsActive Then
            If _escapePortal.X < leftBound OrElse _escapePortal.X > rightBound OrElse _escapePortal.Y < topBound OrElse _escapePortal.Y > bottomBound Then
                Dim distWorld As Single = MathF.Sqrt((_escapePortal.X - _player.X) * (_escapePortal.X - _player.X) + (_escapePortal.Y - _player.Y) * (_escapePortal.Y - _player.Y))
                DrawEdgeArrow(g, _escapePortal.X - _cameraX, _escapePortal.Y - _cameraY, centerX, centerY, padX, padTop, viewW - padX, viewH - padBottom, Color.FromArgb(72, 238, 255), Color.White, True, "PORTAL", distWorld)
            End If
        End If

        For Each item As SpecialPickupEntity In _specialPickups
            If item.X >= leftBound AndAlso item.X <= rightBound AndAlso item.Y >= topBound AndAlso item.Y <= bottomBound Then
                Continue For
            End If
            Dim isChest As Boolean = (item.Kind = PickupKind.BossChest OrElse item.Kind = PickupKind.MiniChest)
            Dim arrowCol As Color = If(isChest, Color.FromArgb(255, 185, 58), Color.FromArgb(72, 205, 255))
            Dim distWorld As Single = MathF.Sqrt((item.X - _player.X) * (item.X - _player.X) + (item.Y - _player.Y) * (item.Y - _player.Y))
            DrawEdgeArrow(g, item.X - _cameraX, item.Y - _cameraY, centerX, centerY, padX, padTop, viewW - padX, viewH - padBottom, arrowCol, Color.White, isChest, If(isChest, "CHEST", "MAG"), distWorld)
        Next
    End Sub

    Private Sub DrawEdgeArrow(g As Graphics, targetScreenX As Single, targetScreenY As Single, cx As Single, cy As Single, minX As Single, minY As Single, maxX As Single, maxY As Single, fillColor As Color, borderColor As Color, isBoss As Boolean, Optional tag As String = "", Optional distancePx As Single = 0.0F)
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

        If Not String.IsNullOrEmpty(tag) Then
            Dim meters As Integer = Math.Max(1, CInt(Math.Round(distancePx / 32.0F)))
            Dim lbl As String = String.Format(CultureInfo.InvariantCulture, "{0} {1}m", tag, meters)
            Dim lblW As Single = 62.0F
            Dim lblH As Single = 15.0F
            Dim lblCx As Single = Math.Clamp(edgeX - dirX * 36.0F, minX + lblW * 0.5F - 8.0F, maxX - lblW * 0.5F + 8.0F)
            Dim lblCy As Single = Math.Clamp(edgeY - dirY * 22.0F, minY + lblH * 0.5F, maxY - lblH * 0.5F)
            Dim lblRect As New RectangleF(lblCx - lblW * 0.5F, lblCy - lblH * 0.5F, lblW, lblH)
            Using tagBg As New SolidBrush(Color.FromArgb(205, 12, 16, 30)),
                  tagPen As New Pen(fillColor, 1.1F),
                  tagText As New SolidBrush(fillColor)
                g.FillRectangle(tagBg, lblRect)
                g.DrawRectangle(tagPen, lblRect.X, lblRect.Y, lblRect.Width, lblRect.Height)
                g.DrawString(lbl, _offscreenTagFont, tagText, lblRect, _fmtCenter)
            End Using
        End If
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

            ' Shuffle [S], Skip [X], & Recipes [TAB] glossy silver-white pill buttons
            _shuffleButtonRect = New RectangleF(panelX + 22.0F, panelY + 52.0F, 154.0F, 30.0F)
            _skipButtonRect = New RectangleF(panelX + 186.0F, panelY + 52.0F, 146.0F, 30.0F)
            _recipeButtonRect = New RectangleF(panelX + 342.0F, panelY + 52.0F, 160.0F, 30.0F)
            DrawBeveledSilverButton(g, _shuffleButtonRect, String.Format(CultureInfo.InvariantCulture, "SHUFFLE [S] ({0})", _shuffleRemaining), _shuffleRemaining > 0, pillFont, centerFmt)
            DrawBeveledSilverButton(g, _skipButtonRect, String.Format(CultureInfo.InvariantCulture, "SKIP [X] ({0})", _skipRemaining), _skipRemaining > 0, pillFont, centerFmt)
            DrawBeveledSilverButton(g, _recipeButtonRect, L("RECIPES [TAB]", "RESEP [TAB]"), True, pillFont, centerFmt)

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
        Dim badgeW As Single = If(label.Length >= 3, 32.0F, r * 2.0F)
        Dim badgeRect As New RectangleF(cx - badgeW * 0.5F, cy - r, badgeW, r * 2.0F)
        Using shadowBrush As New SolidBrush(Color.FromArgb(140, 12, 8, 6)),
              fillGrad As New LinearGradientBrush(badgeRect, Color.FromArgb(255, 245, 118, 42), Color.FromArgb(255, 205, 58, 22), LinearGradientMode.Vertical),
              rimPen As New Pen(Color.FromArgb(255, 248, 248, 255), 1.6F),
              txtBrush As New SolidBrush(Color.White)
            g.FillEllipse(shadowBrush, badgeRect.X + 1.5F, badgeRect.Y + 2.0F, badgeRect.Width, badgeRect.Height)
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
        _terminalLevelPillRect = RectangleF.Empty
        _terminalQuestBackRect = RectangleF.Empty
        _terminalLevelCardRect = RectangleF.Empty
        _terminalEndlessCardRect = RectangleF.Empty
        _shopButtonRect = RectangleF.Empty
        _terminalScrollbarRect = RectangleF.Empty
        For i As Integer = 0 To _terminalStageBannerRects.Length - 1
            _terminalStageBannerRects(i) = RectangleF.Empty
        Next
        For i As Integer = 0 To _terminalStageUnlockRects.Length - 1
            _terminalStageUnlockRects(i) = RectangleF.Empty
        Next
        For i As Integer = 0 To _terminalQuestCardRects.Length - 1
            _terminalQuestCardRects(i) = RectangleF.Empty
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

            Dim clearedLostbelts As Integer = ScoreManager.GetClearedLostbeltCount(_highScore)
            Dim maxClearedText As String = If(_highScore.HighestLevelCleared >= 10,
                String.Format(CultureInfo.InvariantCulture, "Lv.{0}", _highScore.HighestLevelCleared),
                "--")
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0:N0} QP", _highScore.TotalQP), hudBarFont, whiteBrush, statX + 20.0F, h - 101.0F)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "LB {0}/7 • Max {1}", clearedLostbelts, maxClearedText), hudNameFont, goldBrush, New RectangleF(statX + 76.0F, h - 102.0F, statW - 76.0F, 18.0F), rightFmt)
            DrawFgoTerminalDiamondBar(g, statX + 2.0F, h - 81.0F, statW - 4.0F, Math.Max(0.14F, CSng(clearedLostbelts) / 7.0F), True)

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

            ' 5. Right-Side Panel: FGO Quest Difficulty Node Picker OR Scrollable Lostbelt Banner Stack
            _terminalListViewportRect = New RectangleF(w * 0.448F, 68.0F, Math.Max(320.0F, w * 0.502F), Math.Max(180.0F, h - 162.0F))
            If _terminalQuestPickerOpen AndAlso _playMode = PlayMode.LevelMode Then
                DrawTerminalQuestDifficultyPicker(g, _terminalListViewportRect)
            Else
                Dim listX As Single = _terminalListViewportRect.X + 26.0F
                Dim bannerW As Single = _terminalListViewportRect.Width - 46.0F
                Dim gateH As Single = 72.0F
                Dim stageBannerH As Single = 84.0F
                Dim stageRowStep As Single = 114.0F
                Dim totalContentH As Single = 14.0F + gateH + 18.0F + 8.0F * stageRowStep + 16.0F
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

                ' 5b. 8 Scrollable FGO Hexagonal Lostbelt / Mode Banners (7 Lostbelts + Endless Mode)
                For i As Integer = 0 To 7
                    Dim isEndlessBanner As Boolean = (i = 7)
                    Dim bannerTop As Single = curY + CSng(i) * stageRowStep + 18.0F
                    Dim bRect As New RectangleF(listX, bannerTop, bannerW, stageBannerH)
                    If bRect.Bottom < _terminalListViewportRect.Y - 26.0F OrElse bRect.Y - 20.0F > _terminalListViewportRect.Bottom Then
                        Continue For
                    End If
                    _terminalStageBannerRects(i) = bRect

                    Dim st As StageTheme = If(isEndlessBanner, Nothing, GameKeys.AllStages(i))
                    Dim isStageUnlocked As Boolean = If(isEndlessBanner, True, ScoreManager.IsStageUnlocked(_highScore, st))
                    Dim isStageCleared As Boolean = If(isEndlessBanner, False, ScoreManager.IsStageCleared(_highScore, st.Id))
                    Dim isActive As Boolean = If(isEndlessBanner, (_playMode = PlayMode.EndlessMode), (_playMode = PlayMode.LevelMode AndAlso _selectedStageIndex = i))
                    Dim isHov As Boolean = bRect.Contains(_mousePos)

                    ' Header label directly above banner right-ish/top (matching FGO "Lostbelt No.X")
                    Dim singHeader As String = If(isEndlessBanner,
                        L("Extra Singularity  [TAB]", "Singularitas Ekstra  [TAB]"),
                        String.Format(CultureInfo.InvariantCulture, "Lostbelt No.{0}", st.LostbeltNumber))
                    g.DrawString(singHeader, singularityFont, shadowBrush, bRect.Right - 22.0F, bRect.Y - 16.0F, rightFmt)
                    g.DrawString(singHeader, singularityFont, whiteBrush, bRect.Right - 23.0F, bRect.Y - 17.0F, rightFmt)

                    Dim artBmp As Bitmap = Nothing
                    Dim fallbackBgCol As Color = Color.FromArgb(24, 52, 82)
                    Dim crestCol As Color = Color.FromArgb(125, 232, 255)
                    Select Case i
                        Case 0, 1, 4
                            artBmp = AssetManager.BannerStageBlueImage
                            fallbackBgCol = If(i = 0, Color.FromArgb(24, 72, 108), If(i = 1, Color.FromArgb(32, 48, 86), Color.FromArgb(22, 42, 76)))
                            crestCol = If(i = 4, Color.FromArgb(255, 222, 118), Color.FromArgb(120, 238, 255))
                        Case 2, 3, 5
                            artBmp = AssetManager.BannerStageMagentaImage
                            fallbackBgCol = If(i = 2, Color.FromArgb(126, 36, 62), If(i = 3, Color.FromArgb(62, 28, 96), Color.FromArgb(18, 68, 72)))
                            crestCol = If(i = 5, Color.FromArgb(132, 245, 212), Color.FromArgb(255, 198, 245))
                        Case 6
                            artBmp = AssetManager.BannerStageGoldImage
                            fallbackBgCol = Color.FromArgb(72, 48, 20)
                            crestCol = Color.FromArgb(255, 222, 98)
                        Case Else
                            artBmp = If(AssetManager.BannerStageGoldImage, AssetManager.BannerStageBlueImage)
                            fallbackBgCol = Color.FromArgb(22, 36, 78)
                            crestCol = Color.FromArgb(125, 238, 255)
                    End Select

                    Using hexPath As GraphicsPath = CreateFgoHexBannerPath(bRect, 20.0F),
                          outerHexPen As New Pen(Color.FromArgb(230, 14, 22, 42), 4.6F),
                          rimHexPen As New Pen(If(isActive, Color.FromArgb(255, 255, 222, 92), If(isHov, Color.White, Color.FromArgb(235, 205, 220, 242))), If(isActive OrElse isHov, 2.8F, 1.8F)),
                          fbBrush As New SolidBrush(fallbackBgCol),
                          vigBrush As New SolidBrush(Color.FromArgb(If(isStageUnlocked, 86, 165), 8, 12, 26)),
                          crestPen As New Pen(Color.FromArgb(If(isStageUnlocked, 185, 85), crestCol), 2.0F),
                          crestGlow As New SolidBrush(Color.FromArgb(If(isStageUnlocked, 65, 24), crestCol))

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
                        bTitle = String.Format(CultureInfo.InvariantCulture, "{0}: {1}", st.ChapterCode, st.Name)
                        bSub = String.Format(CultureInfo.InvariantCulture, "{0}: {1}  •  {2}", L("King", "Raja"), st.LostbeltKingName, GameKeys.GetStageSubtitle(st, isId))
                    End If

                    Dim subRect As New RectangleF(bRect.X + 28.0F, bRect.Y + 10.0F, bRect.Width - 56.0F, 20.0F)
                    Dim titleRect As New RectangleF(bRect.X + 28.0F, bRect.Y + 30.0F, bRect.Width - 56.0F, 34.0F)
                    g.DrawString(bSub, bannerSubFont, shadowBrush, New RectangleF(subRect.X + 1.5F, subRect.Y + 1.5F, subRect.Width, subRect.Height), centerFmt)
                    g.DrawString(bSub, bannerSubFont, whiteBrush, subRect, centerFmt)
                    g.DrawString(bTitle, bannerTitleFont, shadowBrush, New RectangleF(titleRect.X + 2.0F, titleRect.Y + 2.0F, titleRect.Width, titleRect.Height), centerFmt)
                    g.DrawString(bTitle, bannerTitleFont, If(Not isStageUnlocked, cyanBrush, If(isActive, goldBrush, whiteBrush)), titleRect, centerFmt)

                    ' -CLEAR- plaque at bottom-left when this Lostbelt was cleared
                    If isStageCleared Then
                        Dim clrRect As New RectangleF(bRect.X + 12.0F, bRect.Bottom - 14.0F, 72.0F, 18.0F)
                        Using clrGrad As New LinearGradientBrush(clrRect, Color.FromArgb(245, 240, 248, 255), Color.FromArgb(245, 175, 204, 236), LinearGradientMode.Vertical),
                              clrPen As New Pen(Color.FromArgb(230, 32, 62, 118), 1.5F)
                            g.FillRectangle(clrGrad, clrRect)
                            g.DrawRectangle(clrPen, clrRect.X, clrRect.Y, clrRect.Width, clrRect.Height)
                            g.DrawString("-CLEAR-", tinyFont, navyBrush, clrRect, centerFmt)
                        End Using
                    End If

                    ' Locked Lostbelt -> Unlock button with QP directly inside banner
                    If Not isEndlessBanner AndAlso Not isStageUnlocked Then
                        Dim canBuyStage As Boolean = (_highScore.TotalQP >= st.UnlockCostQP)
                        Dim uBtnRect As New RectangleF(bRect.Right - 166.0F, bRect.Bottom - 22.0F, 148.0F, 20.0F)
                        _terminalStageUnlockRects(i) = uBtnRect
                        Dim uHov As Boolean = uBtnRect.Contains(_mousePos)
                        Using uBg As New SolidBrush(If(canBuyStage, If(uHov, Color.FromArgb(245, 235, 175, 42), Color.FromArgb(240, 198, 138, 24)), Color.FromArgb(225, 58, 66, 86))),
                              uPen As New Pen(If(canBuyStage, Color.FromArgb(255, 255, 234, 138), Color.FromArgb(190, 140, 152, 178)), 1.4F)
                            g.FillRectangle(uBg, uBtnRect)
                            g.DrawRectangle(uPen, uBtnRect.X, uBtnRect.Y, uBtnRect.Width, uBtnRect.Height)
                            g.DrawString(String.Format(CultureInfo.InvariantCulture, "🔓 {0:N0} QP", st.UnlockCostQP), tinyFont, If(canBuyStage, navyBrush, whiteBrush), uBtnRect, centerFmt)
                        End Using
                        Dim lockTagRect As New RectangleF(bRect.X + 18.0F, bRect.Bottom - 21.0F, 158.0F, 18.0F)
                        Using lockBg As New SolidBrush(Color.FromArgb(215, 36, 18, 28)),
                              lockPen As New Pen(Color.FromArgb(220, 255, 118, 128), 1.2F)
                            g.FillRectangle(lockBg, lockTagRect)
                            g.DrawRectangle(lockPen, lockTagRect.X, lockTagRect.Y, lockTagRect.Width, lockTagRect.Height)
                            g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0} LB{1}", L("LOCKED • Clear", "TERKUNCI • Selesaikan"), st.LostbeltNumber - 1), tinyFont, whiteBrush, lockTagRect, centerFmt)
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

                    ' Clickable FGO Recommend Lv. pill on active unlocked Level Mode banner
                    If Not isEndlessBanner AndAlso isStageUnlocked AndAlso _playMode = PlayMode.LevelMode AndAlso _selectedStageIndex = i Then
                        Dim pillRect As New RectangleF(bRect.X + 18.0F, bRect.Y - 13.0F, 126.0F, 22.0F)
                        _terminalLevelPillRect = RectangleF.Intersect(pillRect, _terminalListViewportRect)
                        Dim pillHov As Boolean = pillRect.Contains(_mousePos)
                        Using lvPillGrad As New LinearGradientBrush(pillRect, If(pillHov, Color.FromArgb(255, 255, 248, 222), Color.FromArgb(252, 248, 236, 198)), Color.FromArgb(250, 226, 198, 134), LinearGradientMode.Vertical),
                              lvPillPen As New Pen(If(pillHov, Color.White, Color.FromArgb(240, 42, 68, 126)), If(pillHov, 2.0F, 1.6F))
                            g.FillRectangle(lvPillGrad, pillRect)
                            g.DrawRectangle(lvPillPen, pillRect.X, pillRect.Y, pillRect.Width, pillRect.Height)
                            g.DrawString(String.Format(CultureInfo.InvariantCulture, "REC. LV.{0} ▾", _selectedGameLevel), tinyFont, navyBrush, pillRect, centerFmt)
                        End Using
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
            End If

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
            Dim curStage As StageTheme = GetCurrentStage()
            Dim curStageOpen As Boolean = (_playMode = PlayMode.EndlessMode) OrElse ScoreManager.IsStageUnlocked(_highScore, curStage)
            Dim sortieSub As String = If(_playMode = PlayMode.EndlessMode,
                L("ENDLESS  [ENTER]", "TAK TERBATAS  [ENTER]"),
                If(curStageOpen,
                    String.Format(CultureInfo.InvariantCulture, "{0} • REC. LV.{1}  [ENTER]", curStage.ChapterCode, _selectedGameLevel),
                    String.Format(CultureInfo.InvariantCulture, "LOCKED ({0:N0} QP)", curStage.UnlockCostQP)))
            DrawFgoMetallicPill(g, _startButtonRect, If(curStageOpen, L("SORTIE", "MULAI"), L("LOCKED", "TERKUNCI")), sortieSub, curStageOpen, dockTitleFont, dockSubFont, centerFmt)

            If _terminalToastTimer > 0.0F AndAlso Not String.IsNullOrEmpty(_terminalToastText) Then
                Dim tAlpha As Integer = CInt(Math.Round(235.0F * Math.Clamp(_terminalToastTimer / 0.55F, 0.0F, 1.0F)))
                Dim toastRect As New RectangleF(dockRect.X - 24.0F, dockRect.Y - 34.0F, dockRect.Width + 24.0F, 26.0F)
                Using tBg As New SolidBrush(Color.FromArgb(tAlpha, 54, 18, 28)),
                      tPen As New Pen(Color.FromArgb(tAlpha, 255, 138, 128), 1.6F),
                      tBrush As New SolidBrush(Color.FromArgb(tAlpha, 255, 224, 118))
                    g.FillRectangle(tBg, toastRect)
                    g.DrawRectangle(tPen, toastRect.X, toastRect.Y, toastRect.Width, toastRect.Height)
                    g.DrawString(_terminalToastText, hudBarFont, tBrush, toastRect, centerFmt)
                End Using
            End If
        End Using
    End Sub

    Private Sub DrawTerminalQuestDifficultyPicker(g As Graphics, vpRect As RectangleF)
        Dim st As StageTheme = GetCurrentStage()
        Dim isId As Boolean = IsIndonesian()
        Dim lbIdx As Integer = GetLostbeltDifficultyIndex()

        Using panelBg As New SolidBrush(Color.FromArgb(215, 12, 24, 48)),
              panelPen As New Pen(Color.FromArgb(230, 145, 195, 245), 1.8F),
              headerBg As New LinearGradientBrush(New RectangleF(vpRect.X + 8.0F, vpRect.Y + 6.0F, vpRect.Width - 16.0F, 50.0F), Color.FromArgb(236, 232, 240, 252), Color.FromArgb(215, 165, 195, 232), LinearGradientMode.Horizontal),
              headerPen As New Pen(Color.FromArgb(225, 48, 86, 148), 1.6F),
              titleFont As New Font("Georgia", 11.2F, FontStyle.Bold),
              subFont As New Font("Segoe UI", 7.3F, FontStyle.Bold),
              btnFont As New Font("Segoe UI", 7.8F, FontStyle.Bold),
              recHdrFont As New Font("Segoe UI", 6.4F, FontStyle.Bold),
              lvFont As New Font("Segoe UI", 11.0F, FontStyle.Bold),
              rankFont As New Font("Segoe UI", 8.6F, FontStyle.Bold),
              statFont As New Font("Segoe UI", 7.2F, FontStyle.Bold),
              tinyFont As New Font("Segoe UI", 6.4F, FontStyle.Bold),
              navyBrush As New SolidBrush(Color.FromArgb(14, 30, 68)),
              whiteBrush As New SolidBrush(Color.White),
              goldBrush As New SolidBrush(Color.FromArgb(255, 224, 92)),
              brownBrush As New SolidBrush(Color.FromArgb(92, 62, 24)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              leftFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center},
              rightFmt As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(panelBg, vpRect)
            g.DrawRectangle(panelPen, vpRect.X, vpRect.Y, vpRect.Width, vpRect.Height)

            Dim hdrRect As New RectangleF(vpRect.X + 8.0F, vpRect.Y + 6.0F, vpRect.Width - 16.0F, 50.0F)
            g.FillRectangle(headerBg, hdrRect)
            g.DrawRectangle(headerPen, hdrRect.X, hdrRect.Y, hdrRect.Width, hdrRect.Height)

            _terminalQuestBackRect = New RectangleF(hdrRect.X + 8.0F, hdrRect.Y + 9.0F, 92.0F, 32.0F)
            DrawFgoMetallicPill(g, _terminalQuestBackRect, L("◀ BACK", "◀ KEMBALI"), "", False, btnFont, btnFont, centerFmt)

            Dim hdrTitleRect As New RectangleF(_terminalQuestBackRect.Right + 10.0F, hdrRect.Y + 4.0F, hdrRect.Right - _terminalQuestBackRect.Right - 18.0F, 24.0F)
            Dim hdrSubRect As New RectangleF(_terminalQuestBackRect.Right + 10.0F, hdrRect.Y + 27.0F, hdrRect.Right - _terminalQuestBackRect.Right - 18.0F, 18.0F)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0}: {1} — {2}", st.ChapterCode, st.Name, L("QUEST LEVEL (10–120)", "LEVEL QUEST (10–120)")), titleFont, navyBrush, hdrTitleRect, leftFmt)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0}: {1}  •  {2}", L("King", "Raja"), st.LostbeltKingName, L("Click to pick • Click active for Duo Select", "Klik untuk pilih • Klik lagi ke Pilih Tim")), subFont, navyBrush, hdrSubRect, leftFmt)

            Dim cols As Integer = 2
            Dim rows As Integer = 6
            Dim padX As Single = 10.0F
            Dim gapX As Single = 10.0F
            Dim padTop As Single = 62.0F
            Dim padBottom As Single = 8.0F
            Dim gapY As Single = 5.0F
            Dim cardW As Single = (vpRect.Width - padX * 2.0F - gapX) / CSng(cols)
            Dim cardH As Single = (vpRect.Height - padTop - padBottom - gapY * CSng(rows - 1)) / CSng(rows)

            For qIdx As Integer = 0 To GameKeys.QuestDifficultyTiers.Length - 1
                Dim tier As QuestDifficultyTier = GameKeys.QuestDifficultyTiers(qIdx)
                Dim col As Integer = qIdx Mod cols
                Dim row As Integer = qIdx \ cols
                Dim cx As Single = vpRect.X + padX + CSng(col) * (cardW + gapX)
                Dim cy As Single = vpRect.Y + padTop + CSng(row) * (cardH + gapY)
                Dim cRect As New RectangleF(cx, cy, cardW, cardH)
                _terminalQuestCardRects(qIdx) = cRect

                Dim isSel As Boolean = (_selectedGameLevel = tier.Level)
                Dim isHov As Boolean = cRect.Contains(_mousePos)
                Dim isClearedTier As Boolean = (_highScore.HighestLevelCleared >= tier.Level)
                Dim rankName As String = If(isId, tier.RankId, tier.RankEn)
                Dim hpMult As Single = (1.0F + CSng(qIdx) * 0.35F) * (1.0F + CSng(lbIdx) * 0.18F)
                Dim dmgMult As Single = (1.0F + CSng(qIdx) * 0.22F) * (1.0F + CSng(lbIdx) * 0.10F)
                Dim qpBonusPct As Integer = qIdx * 20

                Dim topParchCol As Color = If(tier.IsGrailTier, Color.FromArgb(255, 255, 245, 206), Color.FromArgb(252, 252, 246, 228))
                Dim botParchCol As Color = If(tier.IsGrailTier, Color.FromArgb(255, 236, 198, 114), Color.FromArgb(252, 229, 214, 174))
                Dim borderCol As Color = If(isSel, Color.FromArgb(255, 255, 216, 72), If(isHov, Color.White, If(tier.IsGrailTier, Color.FromArgb(240, 195, 128, 32), Color.FromArgb(220, 62, 84, 128))))

                Using plateGrad As New LinearGradientBrush(cRect, topParchCol, botParchCol, LinearGradientMode.Vertical),
                      outerPen As New Pen(Color.FromArgb(225, 16, 26, 52), 2.8F),
                      rimPen As New Pen(borderCol, If(isSel OrElse isHov, 2.3F, 1.5F))
                    g.FillRectangle(plateGrad, cRect)
                    g.DrawRectangle(outerPen, cRect.X, cRect.Y, cRect.Width, cRect.Height)
                    g.DrawRectangle(rimPen, cRect.X, cRect.Y, cRect.Width, cRect.Height)
                End Using

                ' Left FGO Recommend Lv. Plaque
                Dim lvBox As New RectangleF(cRect.X + 5.0F, cRect.Y + 5.0F, 72.0F, cRect.Height - 10.0F)
                Dim lvTopCol As Color = If(tier.IsGrailTier, Color.FromArgb(245, 112, 26, 44), Color.FromArgb(245, 26, 54, 108))
                Dim lvBotCol As Color = If(tier.IsGrailTier, Color.FromArgb(245, 64, 14, 28), Color.FromArgb(245, 14, 28, 62))
                Using lvGrad As New LinearGradientBrush(lvBox, lvTopCol, lvBotCol, LinearGradientMode.Vertical),
                      lvPen As New Pen(If(tier.IsGrailTier, Color.FromArgb(245, 255, 212, 92), Color.FromArgb(225, 125, 178, 235)), 1.3F)
                    g.FillRectangle(lvGrad, lvBox)
                    g.DrawRectangle(lvPen, lvBox.X, lvBox.Y, lvBox.Width, lvBox.Height)
                End Using
                g.DrawString("Recommend", recHdrFont, goldBrush, New RectangleF(lvBox.X, lvBox.Y + 4.0F, lvBox.Width, 14.0F), centerFmt)
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "Lv.{0}", tier.Level), lvFont, whiteBrush, New RectangleF(lvBox.X, lvBox.Y + 17.0F, lvBox.Width, lvBox.Height - 20.0F), centerFmt)

                ' Right Quest Details (3 crisp lines)
                Dim infoX As Single = lvBox.Right + 8.0F
                Dim infoW As Single = cRect.Right - infoX - 8.0F
                Dim row1Rect As New RectangleF(infoX, cRect.Y + 4.0F, infoW, 18.0F)
                Dim row2Rect As New RectangleF(infoX, cRect.Y + (cRect.Height - 18.0F) * 0.5F, infoW, 18.0F)
                Dim row3Rect As New RectangleF(infoX, cRect.Bottom - 22.0F, infoW, 18.0F)

                g.DrawString(rankName, rankFont, navyBrush, row1Rect, leftFmt)
                Using starBrush As New SolidBrush(If(tier.IsGrailTier, Color.FromArgb(165, 32, 42), Color.FromArgb(172, 110, 12)))
                    g.DrawString(tier.StarsLabel, statFont, starBrush, row1Rect, rightFmt)
                End Using

                g.DrawString(String.Format(CultureInfo.InvariantCulture, "HP {0:0.00}x", hpMult), statFont, brownBrush, row2Rect, leftFmt)
                If qpBonusPct > 0 Then
                    Dim qpBadgeRect As New RectangleF(row2Rect.Right - 64.0F, row2Rect.Y + 1.0F, 64.0F, 16.0F)
                    Using qpBg As New SolidBrush(Color.FromArgb(235, 206, 142, 22)),
                          qpPen As New Pen(Color.FromArgb(220, 110, 68, 12), 1.1F)
                        g.FillRectangle(qpBg, qpBadgeRect)
                        g.DrawRectangle(qpPen, qpBadgeRect.X, qpBadgeRect.Y, qpBadgeRect.Width, qpBadgeRect.Height)
                        g.DrawString(String.Format(CultureInfo.InvariantCulture, "+{0}% QP", qpBonusPct), tinyFont, navyBrush, qpBadgeRect, centerFmt)
                    End Using
                Else
                    g.DrawString(L("Standard QP", "QP Standar"), tinyFont, brownBrush, row2Rect, rightFmt)
                End If

                g.DrawString(String.Format(CultureInfo.InvariantCulture, "DMG {0:0.00}x", dmgMult), statFont, brownBrush, row3Rect, leftFmt)
                If isClearedTier Then
                    Dim clrTag As New RectangleF(row3Rect.Right - 58.0F, row3Rect.Y + 1.0F, 58.0F, 16.0F)
                    Using clrGrad As New LinearGradientBrush(clrTag, Color.FromArgb(245, 240, 248, 255), Color.FromArgb(245, 175, 204, 236), LinearGradientMode.Vertical),
                          clrPen As New Pen(Color.FromArgb(230, 32, 62, 118), 1.2F)
                        g.FillRectangle(clrGrad, clrTag)
                        g.DrawRectangle(clrPen, clrTag.X, clrTag.Y, clrTag.Width, clrTag.Height)
                        g.DrawString("-CLEAR-", tinyFont, navyBrush, clrTag, centerFmt)
                    End Using
                End If

                If isSel Then
                    Dim pickTag As New RectangleF(cRect.Right - 54.0F, cRect.Y - 4.0F, 50.0F, 14.0F)
                    Using pickBg As New SolidBrush(Color.FromArgb(255, 224, 62)),
                          pickPen As New Pen(Color.FromArgb(24, 34, 58), 1.3F)
                        g.FillRectangle(pickBg, pickTag)
                        g.DrawRectangle(pickPen, pickTag.X, pickTag.Y, pickTag.Width, pickTag.Height)
                        g.DrawString("NEXT ▼", tinyFont, navyBrush, pickTag, centerFmt)
                    End Using
                End If
            Next
        End Using
    End Sub

    Private Sub DrawHelpModal(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)
        Dim panelW As Single = Math.Min(610.0F, w - 40.0F)
        Dim panelH As Single = Math.Min(476.0F, h - 28.0F)
        Dim panelRect As New RectangleF((w - panelW) * 0.5F, (h - panelH) * 0.5F, panelW, panelH)

        Using dimBrush As New SolidBrush(Color.FromArgb(165, 6, 12, 24)),
              panelGrad As New LinearGradientBrush(panelRect, Color.FromArgb(246, 22, 60, 118), Color.FromArgb(248, 12, 28, 62), LinearGradientMode.Vertical),
              borderPen As New Pen(Color.FromArgb(245, 236, 198, 76), 2.4F),
              titleFont As New Font("Segoe UI", 15.0F, FontStyle.Bold),
              rowFont As New Font("Segoe UI", 9.0F, FontStyle.Bold),
              descFont As New Font("Segoe UI", 8.8F, FontStyle.Regular),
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
                (L("F  (Battle / Pause)", "F  (Laga / Jeda)"), L("Toggle Aim Mode: AUTO vs CURSOR (manual mouse aim)", "Ubah Mode Bidik: OTOMATIS vs KURSOR (arah mouse)")),
                ("TAB (Pause / LvUp)", L("Open Noble Phantasm Evolution Recipe Guide", "Buka Panduan Resep Evolusi Noble Phantasm")),
                ("1 / 2 / 3 (Level Up)", L("Pick weapon/passive upgrade; [S] Shuffle, [X] Skip", "Pilih upgrade senjata/pasif; [S] Shuffle, [X] Skip")),
                (L("H / P  (Main Menu)", "H / P  (Menu Utama)"), L("Chaldea QP Shop / Master Profile, Run History & Mute", "Toko QP Chaldea / Profil Master, Riwayat & Mute")),
                ("J / G  (Main Menu)", L("Open Master Missions / Spirit Origin Codex", "Buka Misi Master / Spirit Origin Codex")),
                ("C / Tab / Q & E", L("Servant Select / Endless / Switch Lostbelt + Rec.Lv", "Pilih Servant / Tak Terbatas / Ganti Lostbelt & Lv")),
                ("P / Esc | L | U | F11", L("Pause | Language EN/ID | Mute All | Fullscreen", "Jeda | Bahasa EN/ID | Bisu Total | Layar Penuh"))
            }

            Dim ly As Single = panelRect.Y + 54.0F
            Dim rowStep As Single = (panelRect.Bottom - 62.0F - ly) / CSng(lines.Length)
            For Each pair As (String, String) In lines
                g.DrawString(pair.Item1, rowFont, cyanBrush, panelRect.X + 22.0F, ly)
                g.DrawString(pair.Item2, descFont, whiteBrush, panelRect.X + 178.0F, ly)
                ly += rowStep
            Next

            _terminalHelpCloseRect = New RectangleF(w * 0.5F - 88.0F, panelRect.Bottom - 50.0F, 176.0F, 34.0F)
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

            _playerSelectLevelPrevRect = RectangleF.Empty
            _playerSelectLevelNextRect = RectangleF.Empty
            If _playMode = PlayMode.EndlessMode Then
                Dim modeSummary As String = String.Format(CultureInfo.InvariantCulture, "{0} • {1} • {2:N0} QP", L("ENDLESS", "TAK TERBATAS"), stage.Name, _highScore.TotalQP)
                g.DrawString(modeSummary, statFont, navyBrush, 156.0F, 17.0F)
            Else
                _playerSelectLevelPrevRect = New RectangleF(154.0F, 11.0F, 24.0F, 28.0F)
                _playerSelectLevelNextRect = New RectangleF(320.0F, 11.0F, 24.0F, 28.0F)
                DrawInteractiveButton(g, _playerSelectLevelPrevRect, "◀", Color.FromArgb(34, 72, 134), smallFont, centerFmt)
                Dim lvBadgeRect As New RectangleF(182.0F, 11.0F, 134.0F, 28.0F)
                Using lvBadgeBg As New SolidBrush(Color.FromArgb(245, 252, 244, 212)),
                      lvBadgePen As New Pen(Color.FromArgb(220, 42, 72, 132), 1.4F)
                    g.FillRectangle(lvBadgeBg, lvBadgeRect)
                    g.DrawRectangle(lvBadgePen, lvBadgeRect.X, lvBadgeRect.Y, lvBadgeRect.Width, lvBadgeRect.Height)
                    g.DrawString(String.Format(CultureInfo.InvariantCulture, "REC. LV.{0} ({1:0.00}x)", _selectedGameLevel, GetDifficultyHpMultiplier()), smallFont, navyBrush, lvBadgeRect, centerFmt)
                End Using
                DrawInteractiveButton(g, _playerSelectLevelNextRect, "▶", Color.FromArgb(34, 72, 134), smallFont, centerFmt)
                g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0} • {1:N0} QP", stage.Name, _highScore.TotalQP), statFont, navyBrush, 352.0F, 17.0F)
            End If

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
            _profileTabHistoryRect = New RectangleF(rightX + rightW - 88.0F, recHeaderY - 2.0F, 88.0F, 19.0F)
            _profileTabStatsRect = New RectangleF(_profileTabHistoryRect.X - 84.0F, recHeaderY - 2.0F, 78.0F, 19.0F)
            g.DrawString(If(_profileRecordTabIndex = 1, L("RECENT RUNS", "RIWAYAT RUN"), L("SERVICE RECORD", "CATATAN DINAS")), secFont, cyanBrush, rightX, recHeaderY)
            DrawInteractiveButton(g, _profileTabStatsRect, L("STATS", "STAT"), If(_profileRecordTabIndex = 0, Color.FromArgb(46, 118, 198), Color.FromArgb(42, 50, 76)), tinyFont, centerFmt)
            DrawInteractiveButton(g, _profileTabHistoryRect, L("HISTORY", "RIWAYAT"), If(_profileRecordTabIndex = 1, Color.FromArgb(46, 118, 198), Color.FromArgb(42, 50, 76)), tinyFont, centerFmt)

            Dim audioBlockH As Single = 92.0F
            Dim recCardRect As New RectangleF(rightX, recHeaderY + 20.0F, rightW, Math.Max(118.0F, cardY + cardH - (recHeaderY + 20.0F) - audioBlockH))
            Using rBg As New SolidBrush(Color.FromArgb(224, 16, 22, 42)),
                  rPen As New Pen(Color.FromArgb(185, 130, 165, 215), 1.4F)
                g.FillRectangle(rBg, recCardRect)
                g.DrawRectangle(rPen, recCardRect.X, recCardRect.Y, recCardRect.Width, recCardRect.Height)

                If _profileRecordTabIndex = 1 Then
                    If _highScore.RecentRuns.Count = 0 Then
                        g.DrawString(L("No runs recorded yet. Complete or finish a run!", "Belum ada riwayat run. Selesaikan 1 permainan!"),
                            statLblFont, mutedBrush, recCardRect, centerFmt)
                    Else
                        Dim visibleCount As Integer = Math.Min(6, _highScore.RecentRuns.Count)
                        Dim ry As Single = recCardRect.Y + 6.0F
                        Dim rowStep As Single = (recCardRect.Height - 10.0F) / CSng(visibleCount)
                        For rIdx As Integer = 0 To visibleCount - 1
                            Dim runItem As RunHistoryEntry = _highScore.RecentRuns(rIdx)
                            Dim rm As Integer = runItem.DurationSeconds \ 60
                            Dim rs As Integer = runItem.DurationSeconds Mod 60
                            Dim leftInfo As String = String.Format(CultureInfo.InvariantCulture, "[{0}] {1} • {2}",
                                If(runItem.Victory, "WIN", "KO"), runItem.StageCode, TruncateLabel(runItem.PairName, 16))
                            Dim rightInfo As String = String.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00} • {2:N0}k • ★{3}",
                                rm, rs, runItem.Kills, runItem.Evolutions)
                            g.DrawString(leftInfo, tinyFont, If(runItem.Victory, goldBrush, mutedBrush), New RectangleF(recCardRect.X + 10.0F, ry, recCardRect.Width * 0.56F, rowStep), leftFmt)
                            g.DrawString(rightInfo, tinyFont, cyanBrush, New RectangleF(recCardRect.X + 10.0F, ry, recCardRect.Width - 20.0F, rowStep), rightFmt)
                            ry += rowStep
                        Next
                    End If
                Else
                    Dim rows As (String, String)() = {
                        (L("Master-Servant Duos", "Pasangan Master-Servant"), String.Format(CultureInfo.InvariantCulture, "{0} / {1}", unlockedDuos, GameKeys.AllMasterServantPairs.Length)),
                        (L("Lostbelts Cleared", "Lostbelt Selesai"), String.Format(CultureInfo.InvariantCulture, "{0} / 7", ScoreManager.GetClearedLostbeltCount(_highScore))),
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
                End If
            End Using

            ' Audio Settings Sliders (BGM & SFX with clickable per-channel mute icons)
            Dim audioHdrY As Single = recCardRect.Bottom + 8.0F
            g.DrawString(L("AUDIO SETTINGS", "PENGATURAN AUDIO"), secFont, cyanBrush, rightX, audioHdrY)
            Dim audioRect As New RectangleF(rightX, audioHdrY + 20.0F, rightW, Math.Max(58.0F, (cardY + cardH) - (audioHdrY + 20.0F)))
            Using aBg As New SolidBrush(Color.FromArgb(224, 16, 22, 42)),
                  aPen As New Pen(Color.FromArgb(185, 130, 165, 215), 1.4F)
                g.FillRectangle(aBg, audioRect)
                g.DrawRectangle(aPen, audioRect.X, audioRect.Y, audioRect.Width, audioRect.Height)
                Dim sliderX As Single = audioRect.X + 74.0F
                Dim sliderW As Single = Math.Max(70.0F, audioRect.Width - 130.0F)
                _bgmSliderRect = New RectangleF(sliderX, audioRect.Y + 8.0F, sliderW, 20.0F)
                _sfxSliderRect = New RectangleF(sliderX, audioRect.Y + 34.0F, sliderW, 20.0F)
                DrawVolumeSlider(g, "BGM", _bgmSliderRect, _highScore.BgmVolume, Color.FromArgb(88, 198, 255), statValFont, _highScore.BgmMuted, _bgmMuteIconRect)
                DrawVolumeSlider(g, "SFX", _sfxSliderRect, _highScore.SfxVolume, Color.FromArgb(255, 208, 86), statValFont, _highScore.SfxMuted, _sfxMuteIconRect)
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

        Dim boxW As Single = Math.Min(710.0F, w - 36.0F)
        Dim boxH As Single = Math.Min(438.0F, h - 32.0F)
        Dim boxRect As New RectangleF((w - boxW) * 0.5F, (h - boxH) * 0.5F, boxW, boxH)
        Dim leftColW As Single = Math.Min(326.0F, boxW * 0.48F)
        Dim leftColX As Single = boxRect.X + 20.0F
        Dim rightColX As Single = leftColX + leftColW + 18.0F
        Dim rightColW As Single = boxRect.Right - 20.0F - rightColX

        Dim audioBox As New RectangleF(leftColX, boxRect.Y + 56.0F, leftColW, 82.0F)
        Dim btnY As Single = audioBox.Bottom + 10.0F
        Dim btnH As Single = 35.0F
        Dim btnGap As Single = 7.0F
        _pauseAimModeRect = New RectangleF(leftColX, btnY, leftColW, btnH)
        _recipeButtonRect = New RectangleF(leftColX, btnY + (btnH + btnGap) * 1.0F, leftColW, btnH)
        _pauseResumeRect = New RectangleF(leftColX, btnY + (btnH + btnGap) * 2.0F, leftColW, btnH)
        _pauseRestartRect = New RectangleF(leftColX, btnY + (btnH + btnGap) * 3.0F, leftColW, btnH)
        _pauseMenuRect = New RectangleF(leftColX, btnY + (btnH + btnGap) * 4.0F, leftColW, btnH)

        Using dimBrush As New SolidBrush(Color.FromArgb(185, 8, 10, 18)),
              panelBrush As New SolidBrush(Color.FromArgb(238, 20, 26, 42)),
              audioBoxBrush As New SolidBrush(Color.FromArgb(215, 14, 20, 34)),
              audioBoxPen As New Pen(Color.FromArgb(150, 95, 145, 210), 1.2F),
              borderPen As New Pen(Color.FromArgb(220, 208, 172, 92), 2.0F),
              titleFont As New Font("Segoe UI", 20.0F, FontStyle.Bold),
              lblFont As New Font("Segoe UI", 8.5F, FontStyle.Bold),
              statLblFont As New Font("Segoe UI", 8.6F, FontStyle.Regular),
              statValFont As New Font("Segoe UI", 9.0F, FontStyle.Bold),
              btnFont As New Font("Segoe UI", 9.8F, FontStyle.Bold),
              whiteBrush As New SolidBrush(Color.White),
              cyanBrush As New SolidBrush(Color.FromArgb(128, 224, 255)),
              goldBrush As New SolidBrush(Color.FromArgb(255, 222, 86)),
              mutedBrush As New SolidBrush(Color.FromArgb(182, 198, 224)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              leftFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center},
              rightFmt As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(dimBrush, ClientRectangle)

            g.FillRectangle(panelBrush, boxRect)
            g.DrawRectangle(borderPen, boxRect.X, boxRect.Y, boxRect.Width, boxRect.Height)
            g.DrawString(L("PAUSED", "JEDA"), titleFont, whiteBrush, New RectangleF(boxRect.X, boxRect.Y + 8.0F, boxRect.Width, 40.0F), centerFmt)

            ' Left Column: Audio Sliders + Aim/Recipe/Action buttons
            g.FillRectangle(audioBoxBrush, audioBox)
            g.DrawRectangle(audioBoxPen, audioBox.X, audioBox.Y, audioBox.Width, audioBox.Height)
            g.DrawString(L("AUDIO (Click speaker icon to mute)", "AUDIO (Klik ikon speaker untuk mute)"), lblFont, cyanBrush, audioBox.X + 10.0F, audioBox.Y + 5.0F)

            Dim sliderX As Single = audioBox.X + 74.0F
            Dim sliderW As Single = audioBox.Width - 128.0F
            _bgmSliderRect = New RectangleF(sliderX, audioBox.Y + 25.0F, sliderW, 22.0F)
            _sfxSliderRect = New RectangleF(sliderX, audioBox.Y + 52.0F, sliderW, 22.0F)
            DrawVolumeSlider(g, "BGM", _bgmSliderRect, _highScore.BgmVolume, Color.FromArgb(88, 198, 255), lblFont, _highScore.BgmMuted, _bgmMuteIconRect)
            DrawVolumeSlider(g, "SFX", _sfxSliderRect, _highScore.SfxVolume, Color.FromArgb(255, 208, 86), lblFont, _highScore.SfxMuted, _sfxMuteIconRect)

            Dim aimBtnLabel As String = If(_useCursorAim, L("AIM MODE: CURSOR  [F]", "MODE BIDIK: KURSOR  [F]"), L("AIM MODE: AUTO  [F]", "MODE BIDIK: OTOMATIS  [F]"))
            DrawInteractiveButton(g, _pauseAimModeRect, aimBtnLabel, If(_useCursorAim, Color.FromArgb(46, 134, 168), Color.FromArgb(48, 84, 148)), btnFont, centerFmt)
            DrawInteractiveButton(g, _recipeButtonRect, L("RECIPES  [TAB]", "RESEP EVOLUSI  [TAB]"), Color.FromArgb(172, 124, 28), btnFont, centerFmt)
            DrawInteractiveButton(g, _pauseResumeRect, L("RESUME  [P / ESC]", "LANJUT  [P / ESC]"), Color.FromArgb(52, 130, 215), btnFont, centerFmt)
            DrawInteractiveButton(g, _pauseRestartRect, L("RESTART  [R]", "MAIN LAGI  [R]"), Color.FromArgb(165, 65, 82), btnFont, centerFmt)
            DrawInteractiveButton(g, _pauseMenuRect, L("MAIN MENU  [M]", "MENU UTAMA  [M]"), Color.FromArgb(72, 82, 112), btnFont, centerFmt)

            ' Right Column: Live Combat Stats Summary
            Dim statsBox As New RectangleF(rightColX, boxRect.Y + 56.0F, rightColW, boxRect.Bottom - 20.0F - (boxRect.Y + 56.0F))
            g.FillRectangle(audioBoxBrush, statsBox)
            g.DrawRectangle(audioBoxPen, statsBox.X, statsBox.Y, statsBox.Width, statsBox.Height)

            Dim pairSpec As MasterServantPairSpec = GetCurrentPair()
            g.DrawString(L("LIVE COMBAT STATS", "STATISTIK TEMPUR AKTIF"), lblFont, goldBrush, statsBox.X + 12.0F, statsBox.Y + 8.0F)
            g.DrawString(String.Format(CultureInfo.InvariantCulture, "{0} + {1}",
                GameKeys.GetPairMasterDisplayName(pairSpec, _highScore.MasterGender).Split(" "c)(0), pairSpec.ServantName),
                lblFont, cyanBrush, statsBox.X + 12.0F, statsBox.Y + 26.0F)

            Dim dmgBonusPct As Integer = CInt(Math.Round((GetDamageMultiplier() - 1.0F) * 100.0F))
            Dim spdVal As Integer = CInt(Math.Round(GetMoveSpeed()))
            Dim areaPct As Integer = CInt(Math.Round((GetAreaMultiplier() - 1.0F) * 100.0F))
            Dim cdPct As Integer = CInt(Math.Round((1.0F - GetCooldownMultiplier()) * 100.0F))
            Dim critPct As Integer = CInt(Math.Round(GetCritChanceTotal() * 100.0F))
            Dim bossDmgPct As Integer = CInt(Math.Round(GetBossDamageBonusTotal() * 100.0F))
            Dim npGainPct As Integer = CInt(Math.Round(GetNpGainMultiplierTotal() * 100.0F))
            Dim magPx As Integer = CInt(Math.Round(_player.MagnetRadius))

            Dim liveRows As (String, String)() = {
                ("HP", String.Format(CultureInfo.InvariantCulture, "{0} / {1}", _player.HP, _player.MaxHP)),
                (L("ATK Bonus", "Bonus ATK"), String.Format(CultureInfo.InvariantCulture, "+{0}%", dmgBonusPct)),
                (L("Move Speed", "Kecepatan"), String.Format(CultureInfo.InvariantCulture, "{0} px/s", spdVal)),
                (L("Area Size", "Luas Area"), String.Format(CultureInfo.InvariantCulture, "+{0}%", areaPct)),
                (L("Cooldown Reduction", "Kurangi Cooldown"), String.Format(CultureInfo.InvariantCulture, "-{0}%", cdPct)),
                (L("Crit Chance", "Peluang Krit"), String.Format(CultureInfo.InvariantCulture, "{0}%", critPct)),
                (L("Boss Damage", "Damage Boss"), String.Format(CultureInfo.InvariantCulture, "+{0}%", bossDmgPct)),
                (L("NP Gain Rate", "Laju Isi NP"), String.Format(CultureInfo.InvariantCulture, "{0}%", npGainPct)),
                (L("Magnet Radius", "Radius Magnet"), String.Format(CultureInfo.InvariantCulture, "{0} px", magPx)),
                (L("Guts / Revives", "Guts / Bangkit"), String.Format(CultureInfo.InvariantCulture, "{0}", _player.GutsRemaining)),
                (L("Weapon Evolutions", "Evolusi Senjata"), String.Format(CultureInfo.InvariantCulture, "{0} / 5", _player.Evolutions.Count))
            }

            Dim rowTop As Single = statsBox.Y + 48.0F
            Dim rowH As Single = (statsBox.Bottom - 10.0F - rowTop) / CSng(liveRows.Length)
            For Each statPair As (String, String) In liveRows
                g.DrawString(statPair.Item1, statLblFont, mutedBrush, New RectangleF(statsBox.X + 12.0F, rowTop, statsBox.Width - 110.0F, rowH), leftFmt)
                g.DrawString(statPair.Item2, statValFont, whiteBrush, New RectangleF(statsBox.X + 12.0F, rowTop, statsBox.Width - 24.0F, rowH), rightFmt)
                rowTop += rowH
            Next

            DrawMuteButton(g, New RectangleF(boxRect.Right - 98.0F, boxRect.Y + 10.0F, 38.0F, 34.0F))
            DrawLanguageButton(g, New RectangleF(boxRect.Right - 54.0F, boxRect.Y + 10.0F, 42.0F, 34.0F))
        End Using
    End Sub

    Private Sub DrawEvolutionRecipeModal(g As Graphics)
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        Dim panelW As Single = Math.Min(920.0F, w - 40.0F)
        Dim panelH As Single = Math.Min(568.0F, h - 46.0F)
        Dim panelX As Single = (w - panelW) * 0.5F
        Dim panelY As Single = (h - panelH) * 0.5F
        _recipePanelRect = New RectangleF(panelX, panelY, panelW, panelH)

        Using dimBrush As New SolidBrush(Color.FromArgb(196, 5, 8, 16)),
              panelGrad As New LinearGradientBrush(_recipePanelRect, Color.FromArgb(248, 16, 28, 56), Color.FromArgb(248, 10, 18, 36), LinearGradientMode.Vertical),
              borderPen As New Pen(Color.FromArgb(245, 232, 192, 74), 2.4F),
              titleFont As New Font("Segoe UI", 16.0F, FontStyle.Bold),
              subFont As New Font("Segoe UI", 8.8F, FontStyle.Regular),
              evoNameFont As New Font("Segoe UI", 9.6F, FontStyle.Bold),
              ingFont As New Font("Segoe UI", 7.8F, FontStyle.Regular),
              tinyFont As New Font("Segoe UI", 7.2F, FontStyle.Bold),
              symFont As New Font("Segoe UI", 12.0F, FontStyle.Bold),
              btnFont As New Font("Segoe UI", 9.6F, FontStyle.Bold),
              goldBrush As New SolidBrush(Color.FromArgb(255, 222, 88)),
              cyanBrush As New SolidBrush(Color.FromArgb(135, 228, 255)),
              greenBrush As New SolidBrush(Color.FromArgb(115, 244, 162)),
              whiteBrush As New SolidBrush(Color.FromArgb(242, 246, 255)),
              mutedBrush As New SolidBrush(Color.FromArgb(165, 182, 208)),
              slotBgBrush As New SolidBrush(Color.FromArgb(236, 18, 26, 44)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              leftFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(dimBrush, ClientRectangle)
            g.FillRectangle(panelGrad, _recipePanelRect)
            g.DrawRectangle(borderPen, _recipePanelRect.X, _recipePanelRect.Y, _recipePanelRect.Width, _recipePanelRect.Height)

            g.DrawString(L("NOBLE PHANTASM EVOLUTION RECIPES", "RESEP EVOLUSI NOBLE PHANTASM"), titleFont, goldBrush, New RectangleF(panelX + 20.0F, panelY + 12.0F, panelW - 40.0F, 30.0F), centerFmt)
            g.DrawString(L("Max a Weapon (Lv.5) + own its paired Passive (Lv.1+) to unlock the Synthesis Evolution via Level-Up or Boss Chest.",
                           "Maksimalkan Senjata (Lv.5) + miliki Pasif pasangannya (Lv.1+) untuk membuka Evolusi lewat Level-Up atau Boss Chest."),
                         subFont, cyanBrush, New RectangleF(panelX + 20.0F, panelY + 42.0F, panelW - 40.0F, 20.0F), centerFmt)

            Dim recipes As EvolutionRecipe() = GameKeys.AllEvolutions
            Dim cols As Integer = 2
            Dim rows As Integer = (recipes.Length + 1) \ 2
            Dim gridX As Single = panelX + 18.0F
            Dim gridY As Single = panelY + 70.0F
            Dim gridW As Single = panelW - 36.0F
            Dim gridH As Single = panelH - 128.0F
            Dim colGap As Single = 12.0F
            Dim rowGap As Single = 8.0F
            Dim cellW As Single = (gridW - colGap) / CSng(cols)
            Dim cellH As Single = (gridH - rowGap * CSng(Math.Max(0, rows - 1))) / CSng(Math.Max(1, rows))

            For idx As Integer = 0 To recipes.Length - 1
                Dim rec As EvolutionRecipe = recipes(idx)
                Dim colIdx As Integer = idx Mod cols
                Dim rowIdx As Integer = idx \ cols
                Dim cx As Single = gridX + CSng(colIdx) * (cellW + colGap)
                Dim cy As Single = gridY + CSng(rowIdx) * (cellH + rowGap)
                Dim cellRect As New RectangleF(cx, cy, cellW, cellH)

                Dim wLv As Integer = GetWeaponLevel(rec.WeaponKey)
                Dim pLv As Integer = GetPassiveLevel(rec.PassiveKey)
                Dim isEvolved As Boolean = _player IsNot Nothing AndAlso _player.Evolutions.Contains(rec.EvolutionKey)
                Dim isReady As Boolean = (Not isEvolved) AndAlso (wLv >= MaxItemLevel AndAlso pLv >= 1)
                Dim hasAny As Boolean = (wLv > 0 OrElse pLv > 0)

                Dim cellBgCol As Color = If(isEvolved, Color.FromArgb(232, 46, 38, 18), If(isReady, Color.FromArgb(232, 18, 52, 42), If(hasAny, Color.FromArgb(228, 22, 34, 62), Color.FromArgb(215, 14, 20, 36))))
                Dim cellBorderCol As Color = If(isEvolved, Color.FromArgb(255, 226, 92), If(isReady, Color.FromArgb(108, 244, 162), If(hasAny, Color.FromArgb(125, 178, 232), Color.FromArgb(95, 110, 142))))

                Using cBg As New SolidBrush(cellBgCol),
                      cPen As New Pen(cellBorderCol, If(isEvolved OrElse isReady, 1.8F, 1.1F))
                    g.FillRectangle(cBg, cellRect)
                    g.DrawRectangle(cPen, cellRect.X, cellRect.Y, cellRect.Width, cellRect.Height)
                End Using

                Dim iconY As Single = cy + (cellH - 38.0F) * 0.5F
                Dim wRect As New RectangleF(cx + 8.0F, iconY, 38.0F, 38.0F)
                Dim pRect As New RectangleF(wRect.Right + 16.0F, iconY, 38.0F, 38.0F)
                Dim eRect As New RectangleF(pRect.Right + 18.0F, iconY - 1.0F, 40.0F, 40.0F)

                Using wPen As New Pen(If(isEvolved OrElse wLv >= MaxItemLevel, Color.FromArgb(255, 220, 88), If(wLv > 0, Color.FromArgb(105, 240, 158), Color.FromArgb(120, 138, 172))), If(wLv > 0 OrElse isEvolved, 1.7F, 1.0F)),
                      pPen As New Pen(If(isEvolved OrElse pLv > 0, Color.FromArgb(105, 240, 158), Color.FromArgb(120, 138, 172)), If(pLv > 0 OrElse isEvolved, 1.7F, 1.0F)),
                      ePen As New Pen(If(isEvolved, Color.FromArgb(255, 224, 92), rec.AccentColor), If(isEvolved, 2.0F, 1.4F))
                    g.FillRectangle(slotBgBrush, wRect)
                    DrawItemIcon(g, rec.WeaponKey, wRect, GameKeys.GetItemShortCode(rec.WeaponKey), tinyFont, centerFmt, False)
                    g.DrawRectangle(wPen, wRect.X, wRect.Y, wRect.Width, wRect.Height)

                    g.DrawString("+", symFont, mutedBrush, New RectangleF(wRect.Right, iconY, 16.0F, 38.0F), centerFmt)

                    g.FillRectangle(slotBgBrush, pRect)
                    DrawItemIcon(g, rec.PassiveKey, pRect, GameKeys.GetItemShortCode(rec.PassiveKey), tinyFont, centerFmt, False)
                    g.DrawRectangle(pPen, pRect.X, pRect.Y, pRect.Width, pRect.Height)

                    g.DrawString("→", symFont, If(isEvolved OrElse isReady, goldBrush, mutedBrush), New RectangleF(pRect.Right, iconY, 18.0F, 38.0F), centerFmt)

                    g.FillRectangle(slotBgBrush, eRect)
                    DrawItemIcon(g, rec.EvolutionKey, eRect, rec.ShortCode, tinyFont, centerFmt, True)
                    g.DrawRectangle(ePen, eRect.X, eRect.Y, eRect.Width, eRect.Height)
                End Using

                ' Live level badges on Weapon & Passive slots
                If isEvolved OrElse wLv > 0 Then
                    Dim wTag As String = If(isEvolved OrElse wLv >= MaxItemLevel, "MAX", String.Format(CultureInfo.InvariantCulture, "Lv{0}", wLv))
                    Using bBg As New SolidBrush(Color.FromArgb(220, 14, 20, 34))
                        Dim bRect As New RectangleF(wRect.X, wRect.Bottom - 12.0F, wRect.Width, 12.0F)
                        g.FillRectangle(bBg, bRect)
                        g.DrawString(wTag, tinyFont, If(isEvolved OrElse wLv >= MaxItemLevel, goldBrush, greenBrush), bRect, centerFmt)
                    End Using
                End If
                If pLv > 0 Then
                    Dim pTag As String = String.Format(CultureInfo.InvariantCulture, "Lv{0}", pLv)
                    Using bBg As New SolidBrush(Color.FromArgb(220, 14, 20, 34))
                        Dim bRect As New RectangleF(pRect.X, pRect.Bottom - 12.0F, pRect.Width, 12.0F)
                        g.FillRectangle(bBg, bRect)
                        g.DrawString(pTag, tinyFont, greenBrush, bRect, centerFmt)
                    End Using
                End If

                ' Right-side Evolution title, pair names & status badge
                Dim txtX As Single = eRect.Right + 10.0F
                Dim txtW As Single = cellRect.Right - txtX - 8.0F
                Dim statusText As String = If(isEvolved, L("★ EVOLVED", "★ EVOLUSI"), If(isReady, L("READY!", "SIAP!"), If(hasAny, String.Format(CultureInfo.InvariantCulture, "{0}/2", If(wLv > 0, 1, 0) + If(pLv > 0, 1, 0)), "")))
                Dim statusW As Single = If(String.IsNullOrEmpty(statusText), 0.0F, 68.0F)

                g.DrawString(TruncateLabel(rec.EvolutionKey, 24), evoNameFont, If(isEvolved, goldBrush, whiteBrush), New RectangleF(txtX, cy + 8.0F, txtW - statusW, 20.0F), leftFmt)
                If statusW > 0.0F Then
                    Dim stRect As New RectangleF(cellRect.Right - statusW - 6.0F, cy + 8.0F, statusW, 18.0F)
                    Using stBg As New SolidBrush(If(isEvolved, Color.FromArgb(220, 152, 102, 18), If(isReady, Color.FromArgb(220, 26, 118, 72), Color.FromArgb(210, 28, 56, 98))))
                        g.FillRectangle(stBg, stRect)
                        g.DrawString(statusText, tinyFont, If(isEvolved OrElse isReady, whiteBrush, cyanBrush), stRect, centerFmt)
                    End Using
                End If

                Dim pairLine As String = TruncateLabel(rec.WeaponKey, 20) & " + " & TruncateLabel(rec.PassiveKey, 20)
                g.DrawString(pairLine, ingFont, If(hasAny OrElse isEvolved, cyanBrush, mutedBrush), New RectangleF(txtX, cy + 31.0F, txtW, cellH - 36.0F), leftFmt)
            Next

            _recipeCloseRect = New RectangleF(w * 0.5F - 115.0F, _recipePanelRect.Bottom - 46.0F, 230.0F, 34.0F)
            DrawInteractiveButton(g, _recipeCloseRect, L("CLOSE  [TAB / ESC]", "TUTUP  [TAB / ESC]"), Color.FromArgb(52, 108, 185), btnFont, centerFmt)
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
            String.Format(CultureInfo.InvariantCulture, "{0} Rec. Lv.{1} ({2:0.00}x)", L("Level Mode", "Mode Level"), _selectedGameLevel, GetDifficultyHpMultiplier()))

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
                String.Format(CultureInfo.InvariantCulture, "- VICTORY!  {0} CLEAR (REC. LV.{1}) -", GetCurrentStage().ChapterCode, _selectedGameLevel))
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
            Dim hasUnlocksBanner As Boolean = (Not String.IsNullOrEmpty(_newlyUnlockedPairMessage) OrElse Not String.IsNullOrEmpty(_newlyUnlockedStageMessage))
            Dim reservedBot As Single = If(hasUnlocksBanner, 28.0F, 0.0F)
            Dim dmgH As Single = If(hasNewOrigins, Math.Min(126.0F, Math.Max(82.0F, boxH - 462.0F - reservedBot)), 160.0F)
            DrawDamageBreakdown(g, boxRect.X + 20.0F, boxRect.Y + 214.0F, boxRect.Width - 40.0F, dmgH)
            Dim loadoutY As Single = boxRect.Y + 214.0F + dmgH + 8.0F
            DrawLoadoutPanel(g, w * 0.5F - 88.0F, loadoutY, 0.88F, False)

            If hasNewOrigins Then
                Dim stripY As Single = loadoutY + 54.0F
                Dim stripH As Single = Math.Min(76.0F, (btnY - reservedBot) - stripY - 6.0F)
                If stripH >= 52.0F Then
                    DrawObtainedOriginsStrip(g, boxRect.X + 20.0F, stripY, boxRect.Width - 40.0F, stripH)
                End If
            End If

            If hasUnlocksBanner Then
                Dim unlockBannerParts As New List(Of String)()
                If Not String.IsNullOrEmpty(_newlyUnlockedStageMessage) Then
                    unlockBannerParts.Add(L("LOSTBELT UNLOCKED: ", "LOSTBELT TERBUKA: ") & _newlyUnlockedStageMessage)
                End If
                If Not String.IsNullOrEmpty(_newlyUnlockedPairMessage) Then
                    unlockBannerParts.Add(L("DUO UNLOCKED: ", "TIM TERBUKA: ") & _newlyUnlockedPairMessage)
                End If
                g.DrawString("★ " & String.Join("  |  ", unlockBannerParts),
                    statFont, goldBrush, New RectangleF(boxRect.X + 16.0F, btnY - 26.0F, boxRect.Width - 32.0F, 22.0F), centerFmt)
            ElseIf Not hasNewOrigins Then
                Dim claimableMissions As Integer = ScoreManager.GetClaimableMissionCount(_highScore)
                If claimableMissions > 0 Then
                    g.DrawString(String.Format(CultureInfo.InvariantCulture, "★ {0} {1}", claimableMissions, L("Master Mission reward(s) ready in Terminal!", "hadiah Misi Master siap diklaim di Terminal!")),
                        statFont, goldBrush, New RectangleF(boxRect.X + 20.0F, btnY - 26.0F, boxRect.Width - 40.0F, 22.0F), centerFmt)
                End If
            End If

            If _playMode = PlayMode.LevelMode Then
                Dim nextLv As Integer = NormalizeGameLevel(_selectedGameLevel + GameLevelStep)
                Dim nextBtnLabel As String = If(_selectedStageIndex < GameKeys.AllStages.Length - 1,
                    String.Format(CultureInfo.InvariantCulture, "NEXT: LB{0}  [N]", _selectedStageIndex + 2),
                    String.Format(CultureInfo.InvariantCulture, "REC. LV.{0}  [N]", nextLv))
                DrawInteractiveButton(g, _nextLevelButtonRect, nextBtnLabel, Color.FromArgb(46, 158, 108), btnFont, centerFmt)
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

    Private Sub DrawStoryDialogueOverlay(g As Graphics)
        If Not _storyDialogueActive OrElse _storyDialogueLines.Count = 0 Then
            _storyBoxRect = RectangleF.Empty
            _storySkipRect = RectangleF.Empty
            Return
        End If

        Dim idx As Integer = Math.Clamp(_storyDialogueIndex, 0, _storyDialogueLines.Count - 1)
        Dim line As StoryDialogueLine = _storyDialogueLines(idx)
        Dim stage As StageTheme = GetCurrentStage()
        Dim w As Single = CSng(ClientSize.Width)
        Dim h As Single = CSng(ClientSize.Height)

        Dim panelW As Single = Math.Min(940.0F, w - 40.0F)
        Dim panelH As Single = 164.0F
        Dim panelX As Single = (w - panelW) * 0.5F
        Dim panelY As Single = h - panelH - 18.0F
        _storyBoxRect = New RectangleF(panelX, panelY, panelW, panelH)
        _storySkipRect = New RectangleF(_storyBoxRect.Right - 104.0F, _storyBoxRect.Y + 12.0F, 88.0F, 26.0F)

        Using dimBrush As New SolidBrush(Color.FromArgb(132, 6, 10, 22)),
              panelGrad As New LinearGradientBrush(_storyBoxRect, Color.FromArgb(242, 18, 28, 56), Color.FromArgb(246, 10, 16, 34), LinearGradientMode.Vertical),
              borderPen As New Pen(Color.FromArgb(242, 232, 192, 82), 2.4F),
              innerPen As New Pen(Color.FromArgb(110, line.AccentColor), 1.4F),
              nameBg As New SolidBrush(Color.FromArgb(238, 26, 42, 84)),
              namePen As New Pen(line.AccentColor, 1.8F),
              tagBg As New SolidBrush(Color.FromArgb(225, 42, 24, 62)),
              tagPen As New Pen(stage.AccentColor, 1.3F),
              speakerFont As New Font("Segoe UI", 11.5F, FontStyle.Bold),
              tagFont As New Font("Segoe UI", 8.0F, FontStyle.Bold),
              bodyFont As New Font("Segoe UI", 11.2F, FontStyle.Regular),
              hintFont As New Font("Segoe UI", 8.6F, FontStyle.Bold),
              speakerBrush As New SolidBrush(line.AccentColor),
              whiteBrush As New SolidBrush(Color.FromArgb(245, 248, 255)),
              goldBrush As New SolidBrush(Color.FromArgb(255, 222, 86)),
              cyanBrush As New SolidBrush(Color.FromArgb(135, 232, 255)),
              centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              bodyFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Near},
              rightFmt As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}

            g.FillRectangle(dimBrush, ClientRectangle)

            ' Draw Left (Master + Servant) and Right (Lostbelt King) Riyo Portraits above VN box
            Dim prevInterp As InterpolationMode = g.InterpolationMode
            g.InterpolationMode = InterpolationMode.HighQualityBicubic
            Dim heroOpacity As Single = If(line.IsBossSide, 0.45F, 1.0F)
            Dim bossOpacity As Single = If(line.IsBossSide, 1.0F, 0.45F)
            Dim portraitCy As Single = panelY - 46.0F

            Dim mVar As SpriteVariant = If(AssetManager.PlayerMenuVariant, AssetManager.PlayerVariant)
            Dim sVar As SpriteVariant = If(AssetManager.PartnerMenuVariant, AssetManager.PartnerVariant)
            If sVar IsNot Nothing Then
                AssetManager.DrawSpriteVariant(g, sVar, panelX + 168.0F, portraitCy - 4.0F, 138.0F, False, False, heroOpacity)
            End If
            If mVar IsNot Nothing Then
                AssetManager.DrawSpriteVariant(g, mVar, panelX + 94.0F, portraitCy + 4.0F, 146.0F, False, False, heroOpacity)
            End If

            Dim bossBmp As Bitmap = AssetManager.GetEnemyPortraitByStem(_storyDialogueBossStem, 210)
            If bossBmp IsNot Nothing Then
                AssetManager.DrawSpriteCentered(g, bossBmp, _storyBoxRect.Right - 118.0F, portraitCy - 4.0F, 158.0F, True, False, bossOpacity)
            End If
            g.InterpolationMode = prevInterp

            ' VN Dialogue Box
            g.FillRectangle(panelGrad, _storyBoxRect)
            g.DrawRectangle(borderPen, _storyBoxRect.X, _storyBoxRect.Y, _storyBoxRect.Width, _storyBoxRect.Height)
            g.DrawRectangle(innerPen, _storyBoxRect.X + 4.0F, _storyBoxRect.Y + 4.0F, _storyBoxRect.Width - 8.0F, _storyBoxRect.Height - 8.0F)

            ' Speaker Nameplate
            Dim nameRect As New RectangleF(panelX + 18.0F, panelY - 22.0F, 260.0F, 34.0F)
            g.FillRectangle(nameBg, nameRect)
            g.DrawRectangle(namePen, nameRect.X, nameRect.Y, nameRect.Width, nameRect.Height)
            g.DrawString(line.SpeakerName, speakerFont, speakerBrush, nameRect, centerFmt)

            ' Stage Intro/Clear Badge
            Dim phaseTag As String = String.Format(CultureInfo.InvariantCulture, "{0}: {1}  •  {2}  ({3}/{4})",
                stage.ChapterCode, stage.Name.ToUpperInvariant(),
                If(_storyDialogueIsOutro, L("CLEAR", "SELESAI"), L("INTRO", "PROLOG")),
                idx + 1, _storyDialogueLines.Count)
            Dim tagRect As New RectangleF(nameRect.Right + 10.0F, panelY - 18.0F, 290.0F, 26.0F)
            g.FillRectangle(tagBg, tagRect)
            g.DrawRectangle(tagPen, tagRect.X, tagRect.Y, tagRect.Width, tagRect.Height)
            g.DrawString(phaseTag, tagFont, cyanBrush, tagRect, centerFmt)

            ' Skip button
            DrawInteractiveButton(g, _storySkipRect, L("SKIP [ESC]", "LEWATI [ESC]"), Color.FromArgb(62, 78, 118), hintFont, centerFmt)

            ' Dialogue Text
            Dim textRect As New RectangleF(panelX + 26.0F, panelY + 28.0F, panelW - 52.0F, panelH - 68.0F)
            g.DrawString(L(line.TextEn, line.TextId), bodyFont, whiteBrush, textRect, bodyFmt)

            ' Pulsing Next Prompt
            Dim pulseY As Single = MathF.Sin(_menuAnimTime * 7.5F) * 2.5F
            Dim nextLabel As String = If(idx >= _storyDialogueLines.Count - 1,
                If(_storyDialogueIsOutro, L("▼ CLOSE [CLICK / SPACE]", "▼ TUTUP [KLIK / SPASI]"), L("▼ BEGIN BATTLE! [CLICK / SPACE]", "▼ MULAI PERTARUNGAN! [KLIK / SPASI]")),
                L("▼ NEXT [CLICK / SPACE]", "▼ LANJUT [KLIK / SPASI]"))
            g.DrawString(nextLabel, hintFont, goldBrush, _storyBoxRect.Right - 22.0F, _storyBoxRect.Bottom - 26.0F + pulseY, rightFmt)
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
