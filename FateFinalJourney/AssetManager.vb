Option Strict On
Option Explicit On

Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Runtime.InteropServices

Public Class SpriteVariant
    Implements IDisposable

    Public Property Right As Bitmap
    Public Property Left As Bitmap
    Public Property FlashRight As Bitmap
    Public Property FlashLeft As Bitmap

    Public Sub Dispose() Implements IDisposable.Dispose
        If Right IsNot Nothing Then
            Right.Dispose()
            Right = Nothing
        End If
        If Left IsNot Nothing Then
            Left.Dispose()
            Left = Nothing
        End If
        If FlashRight IsNot Nothing Then
            FlashRight.Dispose()
            FlashRight = Nothing
        End If
        If FlashLeft IsNot Nothing Then
            FlashLeft.Dispose()
            FlashLeft = Nothing
        End If
    End Sub
End Class

Public Module AssetManager
    Private Const MaxCharacterSpriteSize As Integer = 144
    Private Const MaxMenuSpriteSize As Integer = 420
    Private Const MaxEnemySpriteSize As Integer = 96
    Private Const MaxBossSpriteSize As Integer = 148
    Private Const WorkingTrimLimit As Integer = 192

    Private ReadOnly _playablePaths As New List(Of String)()
    Private ReadOnly _enemyPaths As New List(Of String)()
    Private ReadOnly _sessionEnemyVariants As New List(Of SpriteVariant)()

    Private _initialized As Boolean = False
    Private _assetsRoot As String = String.Empty
    Private _backgroundImage As Bitmap = Nothing
    Private _playerVariant As SpriteVariant = Nothing
    Private _partnerVariant As SpriteVariant = Nothing
    Private _playerMenuVariant As SpriteVariant = Nothing
    Private _partnerMenuVariant As SpriteVariant = Nothing
    Private _sessionBossVariant As SpriteVariant = Nothing
    Private _playerSpriteIndex As Integer = 0
    Private _partnerSpriteIndex As Integer = 0

    Public ReadOnly Property PlayerVariant As SpriteVariant
        Get
            Return _playerVariant
        End Get
    End Property

    Public ReadOnly Property PartnerVariant As SpriteVariant
        Get
            Return _partnerVariant
        End Get
    End Property

    Public ReadOnly Property PlayerMenuVariant As SpriteVariant
        Get
            Return _playerMenuVariant
        End Get
    End Property

    Public ReadOnly Property PartnerMenuVariant As SpriteVariant
        Get
            Return _partnerMenuVariant
        End Get
    End Property

    Public ReadOnly Property SessionBossVariant As SpriteVariant
        Get
            Return _sessionBossVariant
        End Get
    End Property

    Public ReadOnly Property PlayerSprite As Bitmap
        Get
            Return If(_playerVariant IsNot Nothing, _playerVariant.Right, Nothing)
        End Get
    End Property

    Public ReadOnly Property PartnerSprite As Bitmap
        Get
            Return If(_partnerVariant IsNot Nothing, _partnerVariant.Right, Nothing)
        End Get
    End Property

    Public ReadOnly Property SessionBossSprite As Bitmap
        Get
            Return If(_sessionBossVariant IsNot Nothing, _sessionBossVariant.Right, Nothing)
        End Get
    End Property

    Public ReadOnly Property BackgroundImage As Bitmap
        Get
            Return _backgroundImage
        End Get
    End Property

    Public ReadOnly Property CharacterCatalogCount As Integer
        Get
            Return GetCharacterSourcePaths().Count
        End Get
    End Property

    Public ReadOnly Property EnemyCatalogCount As Integer
        Get
            Return _enemyPaths.Count
        End Get
    End Property

    Public ReadOnly Property SessionEnemyCount As Integer
        Get
            Return _sessionEnemyVariants.Count
        End Get
    End Property

    Public ReadOnly Property PlayerSpriteIndex As Integer
        Get
            Return _playerSpriteIndex
        End Get
    End Property

    Public ReadOnly Property PartnerSpriteIndex As Integer
        Get
            Return _partnerSpriteIndex
        End Get
    End Property

    Public ReadOnly Property PlayerSpriteName As String
        Get
            Dim src As List(Of String) = GetCharacterSourcePaths()
            If src.Count = 0 Then
                Return "Default Chibi (GDI+)"
            End If
            Dim idx As Integer = Math.Clamp(_playerSpriteIndex, 0, src.Count - 1)
            Return Path.GetFileNameWithoutExtension(src(idx))
        End Get
    End Property

    Public ReadOnly Property PartnerSpriteName As String
        Get
            Dim src As List(Of String) = GetCharacterSourcePaths()
            If src.Count = 0 Then
                Return "Default Partner (GDI+)"
            End If
            Dim idx As Integer = Math.Clamp(_partnerSpriteIndex, 0, src.Count - 1)
            Return Path.GetFileNameWithoutExtension(src(idx))
        End Get
    End Property

    Public Sub Initialize()
        If _initialized Then
            Return
        End If
        _initialized = True

        _assetsRoot = ResolveAssetsRoot()
        Dim playableDir As String = Path.Combine(_assetsRoot, "Playable")
        Dim enemiesDir As String = Path.Combine(_assetsRoot, "Enemies")
        Directory.CreateDirectory(playableDir)
        Directory.CreateDirectory(enemiesDir)

        RefreshCatalogPaths(playableDir, enemiesDir)

        Dim bgPath As String = Path.Combine(_assetsRoot, "bg.png")
        If File.Exists(bgPath) Then
            _backgroundImage = LoadBitmapUnlocked(bgPath)
        End If

        Dim charPaths As List(Of String) = GetCharacterSourcePaths()
        If charPaths.Count > 0 Then
            _playerSpriteIndex = 0
            _partnerSpriteIndex = If(charPaths.Count > 1, 1, 0)
            ReloadPlayerSprite()
            ReloadPartnerSprite()
        End If
    End Sub

    Private Function ResolveAssetsRoot() As String
        Dim baseAssets As String = Path.Combine(AppContext.BaseDirectory, "Assets")
        Dim projAssets As String = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..\..\..\Assets"))

        If Directory.Exists(baseAssets) AndAlso HasAnySpriteFiles(baseAssets) Then
            Return baseAssets
        End If
        If Directory.Exists(projAssets) AndAlso HasAnySpriteFiles(projAssets) Then
            Return projAssets
        End If
        If Directory.Exists(baseAssets) Then
            Return baseAssets
        End If
        Directory.CreateDirectory(baseAssets)
        Return baseAssets
    End Function

    Private Function HasAnySpriteFiles(rootPath As String) As Boolean
        Dim playableDir As String = Path.Combine(rootPath, "Playable")
        Dim enemiesDir As String = Path.Combine(rootPath, "Enemies")
        Dim hasPlayable As Boolean = Directory.Exists(playableDir) AndAlso Directory.GetFiles(playableDir, "*.png").Length > 0
        Dim hasEnemies As Boolean = Directory.Exists(enemiesDir) AndAlso Directory.GetFiles(enemiesDir, "*.png").Length > 0
        Dim hasBg As Boolean = File.Exists(Path.Combine(rootPath, "bg.png"))
        Return hasPlayable OrElse hasEnemies OrElse hasBg
    End Function

    Private Sub RefreshCatalogPaths(playableDir As String, enemiesDir As String)
        _playablePaths.Clear()
        _enemyPaths.Clear()

        If Directory.Exists(playableDir) Then
            Dim files As String() = Directory.GetFiles(playableDir, "*.png", SearchOption.TopDirectoryOnly)
            Array.Sort(files, StringComparer.OrdinalIgnoreCase)
            _playablePaths.AddRange(files)
        End If

        If Directory.Exists(enemiesDir) Then
            Dim files As String() = Directory.GetFiles(enemiesDir, "*.png", SearchOption.TopDirectoryOnly)
            Array.Sort(files, StringComparer.OrdinalIgnoreCase)
            _enemyPaths.AddRange(files)
        End If
    End Sub

    Private Function GetCharacterSourcePaths() As List(Of String)
        If _playablePaths.Count > 0 Then
            Return _playablePaths
        End If
        Return _enemyPaths
    End Function

    Public Sub CyclePlayerSprite(delta As Integer)
        Dim src As List(Of String) = GetCharacterSourcePaths()
        If src.Count = 0 Then
            Return
        End If
        _playerSpriteIndex = ((_playerSpriteIndex + delta) Mod src.Count + src.Count) Mod src.Count
        ReloadPlayerSprite()
    End Sub

    Public Sub CyclePartnerSprite(delta As Integer)
        Dim src As List(Of String) = GetCharacterSourcePaths()
        If src.Count = 0 Then
            Return
        End If
        _partnerSpriteIndex = ((_partnerSpriteIndex + delta) Mod src.Count + src.Count) Mod src.Count
        ReloadPartnerSprite()
    End Sub

    Public Sub RandomizeCharacterSprites(rng As Random)
        Dim src As List(Of String) = GetCharacterSourcePaths()
        If src.Count = 0 Then
            Return
        End If
        _playerSpriteIndex = rng.Next(src.Count)
        If src.Count > 1 Then
            Dim nextIdx As Integer = rng.Next(src.Count)
            If nextIdx = _playerSpriteIndex Then
                nextIdx = (_playerSpriteIndex + 1) Mod src.Count
            End If
            _partnerSpriteIndex = nextIdx
        Else
            _partnerSpriteIndex = 0
        End If
        ReloadPlayerSprite()
        ReloadPartnerSprite()
    End Sub

    Private Sub ReloadPlayerSprite()
        If _playerVariant IsNot Nothing Then
            _playerVariant.Dispose()
            _playerVariant = Nothing
        End If
        If _playerMenuVariant IsNot Nothing Then
            _playerMenuVariant.Dispose()
            _playerMenuVariant = Nothing
        End If

        Dim src As List(Of String) = GetCharacterSourcePaths()
        If src.Count = 0 Then
            Return
        End If
        Dim bmp As Bitmap = LoadProcessedSprite(src(_playerSpriteIndex), MaxCharacterSpriteSize)
        If bmp IsNot Nothing Then
            _playerVariant = CreateSpriteVariant(bmp)
        End If
        Dim menuBmp As Bitmap = LoadProcessedSprite(src(_playerSpriteIndex), MaxMenuSpriteSize)
        If menuBmp IsNot Nothing Then
            _playerMenuVariant = CreateSpriteVariant(menuBmp)
        End If
    End Sub

    Private Sub ReloadPartnerSprite()
        If _partnerVariant IsNot Nothing Then
            _partnerVariant.Dispose()
            _partnerVariant = Nothing
        End If
        If _partnerMenuVariant IsNot Nothing Then
            _partnerMenuVariant.Dispose()
            _partnerMenuVariant = Nothing
        End If

        Dim src As List(Of String) = GetCharacterSourcePaths()
        If src.Count = 0 Then
            Return
        End If
        Dim bmp As Bitmap = LoadProcessedSprite(src(_partnerSpriteIndex), MaxCharacterSpriteSize)
        If bmp IsNot Nothing Then
            _partnerVariant = CreateSpriteVariant(bmp)
        End If
        Dim menuBmp As Bitmap = LoadProcessedSprite(src(_partnerSpriteIndex), MaxMenuSpriteSize)
        If menuBmp IsNot Nothing Then
            _partnerMenuVariant = CreateSpriteVariant(menuBmp)
        End If
    End Sub

    Public Sub LoadSessionEnemyPool(Optional maxCount As Integer = 18, Optional rng As Random = Nothing)
        DisposeSessionEnemyPool()

        If _enemyPaths.Count = 0 Then
            Return
        End If

        Dim rand As Random = If(rng, New Random())
        Dim shuffled As New List(Of String)(_enemyPaths)
        For i As Integer = shuffled.Count - 1 To 1 Step -1
            Dim j As Integer = rand.Next(i + 1)
            Dim temp As String = shuffled(i)
            shuffled(i) = shuffled(j)
            shuffled(j) = temp
        Next

        ' 1 random Boss sprite
        Dim bossBmp As Bitmap = LoadProcessedSprite(shuffled(0), MaxBossSpriteSize)
        If bossBmp IsNot Nothing Then
            _sessionBossVariant = CreateSpriteVariant(bossBmp)
        End If

        ' Up to maxCount random enemy sprites
        Dim startIdx As Integer = If(shuffled.Count > 1, 1, 0)
        Dim loaded As Integer = 0
        For i As Integer = startIdx To shuffled.Count - 1
            If loaded >= maxCount Then
                Exit For
            End If
            Dim bmp As Bitmap = LoadProcessedSprite(shuffled(i), MaxEnemySpriteSize)
            If bmp IsNot Nothing Then
                _sessionEnemyVariants.Add(CreateSpriteVariant(bmp))
                loaded += 1
            End If
        Next

        If _sessionEnemyVariants.Count = 0 AndAlso _sessionBossVariant IsNot Nothing Then
            Dim fallbackBmp As Bitmap = LoadProcessedSprite(shuffled(0), MaxEnemySpriteSize)
            If fallbackBmp IsNot Nothing Then
                _sessionEnemyVariants.Add(CreateSpriteVariant(fallbackBmp))
            End If
        End If
    End Sub

    Public Function GetEnemyVariant(index As Integer) As SpriteVariant
        If index < 0 OrElse index >= _sessionEnemyVariants.Count Then
            Return Nothing
        End If
        Return _sessionEnemyVariants(index)
    End Function

    Public Function GetEnemySprite(index As Integer) As Bitmap
        Dim v As SpriteVariant = GetEnemyVariant(index)
        Return If(v IsNot Nothing, v.Right, Nothing)
    End Function

    Public Sub DisposeSessionEnemyPool()
        For Each sv As SpriteVariant In _sessionEnemyVariants
            sv.Dispose()
        Next
        _sessionEnemyVariants.Clear()

        If _sessionBossVariant IsNot Nothing Then
            _sessionBossVariant.Dispose()
            _sessionBossVariant = Nothing
        End If
    End Sub

    Public Sub DisposeAll()
        DisposeSessionEnemyPool()

        If _playerVariant IsNot Nothing Then
            _playerVariant.Dispose()
            _playerVariant = Nothing
        End If
        If _partnerVariant IsNot Nothing Then
            _partnerVariant.Dispose()
            _partnerVariant = Nothing
        End If
        If _playerMenuVariant IsNot Nothing Then
            _playerMenuVariant.Dispose()
            _playerMenuVariant = Nothing
        End If
        If _partnerMenuVariant IsNot Nothing Then
            _partnerMenuVariant.Dispose()
            _partnerMenuVariant = Nothing
        End If
        If _backgroundImage IsNot Nothing Then
            _backgroundImage.Dispose()
            _backgroundImage = Nothing
        End If
    End Sub

    Private Function CreateSpriteVariant(baseBmp As Bitmap) As SpriteVariant
        Dim w As Integer = baseBmp.Width
        Dim h As Integer = baseBmp.Height

        Dim leftBmp As Bitmap = baseBmp.Clone(New Rectangle(0, 0, w, h), PixelFormat.Format32bppPArgb)
        leftBmp.RotateFlip(RotateFlipType.RotateNoneFlipX)

        Dim flashRightBmp As New Bitmap(w, h, PixelFormat.Format32bppPArgb)
        Dim flashMatrix As New ColorMatrix(New Single()() {
            New Single() {1.0F, 0.0F, 0.0F, 0.0F, 0.0F},
            New Single() {0.0F, 1.0F, 0.0F, 0.0F, 0.0F},
            New Single() {0.0F, 0.0F, 1.0F, 0.0F, 0.0F},
            New Single() {0.0F, 0.0F, 0.0F, 1.0F, 0.0F},
            New Single() {0.72F, 0.72F, 0.72F, 0.0F, 1.0F}
        })

        Using g As Graphics = Graphics.FromImage(flashRightBmp),
              attr As New ImageAttributes()
            attr.SetColorMatrix(flashMatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap)
            g.CompositingMode = CompositingMode.SourceCopy
            g.DrawImage(baseBmp, New Rectangle(0, 0, w, h), 0, 0, w, h, GraphicsUnit.Pixel, attr)
        End Using

        Dim flashLeftBmp As Bitmap = flashRightBmp.Clone(New Rectangle(0, 0, w, h), PixelFormat.Format32bppPArgb)
        flashLeftBmp.RotateFlip(RotateFlipType.RotateNoneFlipX)

        Return New SpriteVariant() With {
            .Right = baseBmp,
            .Left = leftBmp,
            .FlashRight = flashRightBmp,
            .FlashLeft = flashLeftBmp
        }
    End Function

    Private Function LoadBitmapUnlocked(filePath As String) As Bitmap
        Try
            Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite),
                  srcImg As Image = Image.FromStream(fs, False, False)
                Dim copyBmp As New Bitmap(srcImg.Width, srcImg.Height, PixelFormat.Format32bppPArgb)
                Using g As Graphics = Graphics.FromImage(copyBmp)
                    g.CompositingMode = CompositingMode.SourceCopy
                    g.DrawImage(srcImg, 0, 0, srcImg.Width, srcImg.Height)
                End Using
                Return copyBmp
            End Using
        Catch
            Return Nothing
        End Try
    End Function

    Public Function LoadProcessedSprite(filePath As String, maxDim As Integer) As Bitmap
        Try
            Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite),
                  srcImg As Image = Image.FromStream(fs, False, False)
                If srcImg.Width <= 0 OrElse srcImg.Height <= 0 Then
                    Return Nothing
                End If

                ' Downscale huge PNGs (e.g., 1024x1024) first so auto-trim scans <= 192x192 pixels (zero LOH allocation)
                Dim workScale As Single = Math.Min(1.0F, CSng(WorkingTrimLimit) / CSng(Math.Max(srcImg.Width, srcImg.Height)))
                Dim workW As Integer = Math.Max(1, CInt(Math.Round(CSng(srcImg.Width) * workScale)))
                Dim workH As Integer = Math.Max(1, CInt(Math.Round(CSng(srcImg.Height) * workScale)))

                Using workBmp As New Bitmap(workW, workH, PixelFormat.Format32bppArgb)
                    Using wg As Graphics = Graphics.FromImage(workBmp)
                        wg.CompositingMode = CompositingMode.SourceCopy
                        wg.InterpolationMode = InterpolationMode.Bilinear
                        wg.DrawImage(srcImg, 0, 0, workW, workH)
                    End Using

                    Dim trimRect As Rectangle = FindNonTransparentBounds(workBmp)
                    Dim invScaleX As Single = CSng(srcImg.Width) / CSng(workW)
                    Dim invScaleY As Single = CSng(srcImg.Height) / CSng(workH)
                    Dim srcX As Integer = Math.Max(0, CInt(Math.Floor(CSng(trimRect.X) * invScaleX)) - 1)
                    Dim srcY As Integer = Math.Max(0, CInt(Math.Floor(CSng(trimRect.Y) * invScaleY)) - 1)
                    Dim srcRight As Integer = Math.Min(srcImg.Width, CInt(Math.Ceiling(CSng(trimRect.Right) * invScaleX)) + 1)
                    Dim srcBottom As Integer = Math.Min(srcImg.Height, CInt(Math.Ceiling(CSng(trimRect.Bottom) * invScaleY)) + 1)
                    Dim srcW As Integer = Math.Max(1, srcRight - srcX)
                    Dim srcH As Integer = Math.Max(1, srcBottom - srcY)

                    Dim finalScale As Single = Math.Min(1.0F, Math.Min(CSng(maxDim) / CSng(srcW), CSng(maxDim) / CSng(srcH)))
                    Dim dstW As Integer = Math.Max(1, CInt(Math.Round(CSng(srcW) * finalScale)))
                    Dim dstH As Integer = Math.Max(1, CInt(Math.Round(CSng(srcH) * finalScale)))

                    Dim result As New Bitmap(dstW, dstH, PixelFormat.Format32bppPArgb)
                    Using g As Graphics = Graphics.FromImage(result),
                          attr As New ImageAttributes()
                        g.CompositingMode = CompositingMode.SourceOver
                        g.CompositingQuality = CompositingQuality.HighQuality
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic
                        g.SmoothingMode = SmoothingMode.HighQuality
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality
                        attr.SetWrapMode(WrapMode.TileFlipXY)

                        g.DrawImage(srcImg,
                                    New Rectangle(0, 0, dstW, dstH),
                                    srcX, srcY, srcW, srcH,
                                    GraphicsUnit.Pixel,
                                    attr)
                    End Using

                    Return result
                End Using
            End Using
        Catch
            Return Nothing
        End Try
    End Function

    Private Function FindNonTransparentBounds(bmp As Bitmap) As Rectangle
        Dim w As Integer = bmp.Width
        Dim h As Integer = bmp.Height
        Dim fullRect As New Rectangle(0, 0, w, h)
        Dim bmpData As BitmapData = bmp.LockBits(fullRect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb)

        Try
            Dim stride As Integer = Math.Abs(bmpData.Stride)
            Dim bytes As Byte() = New Byte(stride * h - 1) {}
            Marshal.Copy(bmpData.Scan0, bytes, 0, bytes.Length)

            Dim minX As Integer = w
            Dim minY As Integer = h
            Dim maxX As Integer = -1
            Dim maxY As Integer = -1

            For y As Integer = 0 To h - 1
                Dim rowOffset As Integer = y * stride
                For x As Integer = 0 To w - 1
                    Dim alpha As Byte = bytes(rowOffset + x * 4 + 3)
                    If alpha > 10 Then
                        If x < minX Then minX = x
                        If x > maxX Then maxX = x
                        If y < minY Then minY = y
                        If y > maxY Then maxY = y
                    End If
                Next
            Next

            If maxX < minX OrElse maxY < minY Then
                Return fullRect
            End If

            Return New Rectangle(minX, minY, (maxX - minX) + 1, (maxY - minY) + 1)
        Finally
            bmp.UnlockBits(bmpData)
        End Try
    End Function

    Public Sub DrawSpriteVariant(g As Graphics, spriteVar As SpriteVariant, centerX As Single, centerY As Single, targetHeight As Single, facingLeft As Boolean, Optional hitFlash As Boolean = False, Optional opacity As Single = 1.0F)
        If spriteVar Is Nothing Then
            Return
        End If

        Dim bmp As Bitmap
        If hitFlash Then
            bmp = If(facingLeft, spriteVar.FlashLeft, spriteVar.FlashRight)
        Else
            bmp = If(facingLeft, spriteVar.Left, spriteVar.Right)
        End If
        If bmp Is Nothing Then
            bmp = spriteVar.Right
        End If
        If bmp Is Nothing OrElse bmp.Width <= 0 OrElse bmp.Height <= 0 Then
            Return
        End If

        Dim aspect As Single = CSng(bmp.Width) / CSng(bmp.Height)
        Dim drawH As Single = targetHeight
        Dim drawW As Single = drawH * aspect
        Dim maxW As Single = targetHeight * 1.45F
        If drawW > maxW Then
            Dim shrink As Single = maxW / drawW
            drawW *= shrink
            drawH *= shrink
        End If

        Dim fx As Single = centerX - drawW * 0.5F
        Dim fy As Single = centerY - drawH * 0.5F

        If opacity >= 0.999F Then
            g.DrawImage(bmp, fx, fy, drawW, drawH)
        Else
            Dim matrix As New ColorMatrix(New Single()() {
                New Single() {1.0F, 0.0F, 0.0F, 0.0F, 0.0F},
                New Single() {0.0F, 1.0F, 0.0F, 0.0F, 0.0F},
                New Single() {0.0F, 0.0F, 1.0F, 0.0F, 0.0F},
                New Single() {0.0F, 0.0F, 0.0F, Math.Clamp(opacity, 0.0F, 1.0F), 0.0F},
                New Single() {0.0F, 0.0F, 0.0F, 0.0F, 1.0F}
            })
            Dim destPts As PointF() = {
                New PointF(fx, fy),
                New PointF(fx + drawW, fy),
                New PointF(fx, fy + drawH)
            }
            Using attr As New ImageAttributes()
                attr.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap)
                g.DrawImage(bmp, destPts, New RectangleF(0.0F, 0.0F, CSng(bmp.Width), CSng(bmp.Height)), GraphicsUnit.Pixel, attr)
            End Using
        End If
    End Sub

    Public Sub DrawSpriteCentered(g As Graphics, sprite As Bitmap, centerX As Single, centerY As Single, targetHeight As Single, facingLeft As Boolean, Optional hitFlash As Boolean = False, Optional opacity As Single = 1.0F)
        If sprite Is Nothing OrElse sprite.Width <= 0 OrElse sprite.Height <= 0 Then
            Return
        End If

        Dim aspect As Single = CSng(sprite.Width) / CSng(sprite.Height)
        Dim drawH As Single = targetHeight
        Dim drawW As Single = drawH * aspect
        Dim maxW As Single = targetHeight * 1.45F
        If drawW > maxW Then
            Dim shrink As Single = maxW / drawW
            drawW *= shrink
            drawH *= shrink
        End If

        Dim savedState As GraphicsState = g.Save()
        g.TranslateTransform(centerX, centerY)
        If facingLeft Then
            g.ScaleTransform(-1.0F, 1.0F)
        End If

        If hitFlash OrElse opacity < 0.999F Then
            Dim flashBoost As Single = If(hitFlash, 0.72F, 0.0F)
            Dim matrix As New ColorMatrix(New Single()() {
                New Single() {1.0F, 0.0F, 0.0F, 0.0F, 0.0F},
                New Single() {0.0F, 1.0F, 0.0F, 0.0F, 0.0F},
                New Single() {0.0F, 0.0F, 1.0F, 0.0F, 0.0F},
                New Single() {0.0F, 0.0F, 0.0F, Math.Clamp(opacity, 0.0F, 1.0F), 0.0F},
                New Single() {flashBoost, flashBoost, flashBoost, 0.0F, 1.0F}
            })

            Using attr As New ImageAttributes()
                attr.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap)
                g.DrawImage(sprite,
                            New Rectangle(CInt(Math.Round(-drawW * 0.5F)), CInt(Math.Round(-drawH * 0.5F)), CInt(Math.Round(drawW)), CInt(Math.Round(drawH))),
                            0, 0, sprite.Width, sprite.Height,
                            GraphicsUnit.Pixel,
                            attr)
            End Using
        Else
            g.DrawImage(sprite, -drawW * 0.5F, -drawH * 0.5F, drawW, drawH)
        End If

        g.Restore(savedState)
    End Sub
End Module
