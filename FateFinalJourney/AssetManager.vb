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
    Private Const MaxCodexThumbCache As Integer = 48
    Private Const CodexThumbSize As Integer = 78
    Private Const MasterPreviewSize As Integer = 220

    Private ReadOnly _playablePaths As New List(Of String)()
    Private ReadOnly _servantPlayablePaths As New List(Of String)()
    Private ReadOnly _playableFileByStem As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _enemyPaths As New List(Of String)()
    Private ReadOnly _enemyPathByStem As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _sessionEnemyVariants As New List(Of SpriteVariant)()
    Private ReadOnly _sessionEnemyNames As New List(Of String)()
    Private ReadOnly _codexPathById As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _playableIdSet As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _allCodexIds As New List(Of String)()
    Private ReadOnly _codexThumbCache As New Dictionary(Of String, Bitmap)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _codexThumbOrder As New Queue(Of String)()
    Private ReadOnly _miniPreviewCache As New Dictionary(Of String, Bitmap)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _itemIcons As New Dictionary(Of String, Bitmap)(StringComparer.OrdinalIgnoreCase)

    Private _initialized As Boolean = False
    Private _assetsRoot As String = String.Empty
    Private _sessionBossName As String = String.Empty
    Private _masterFemalePath As String = String.Empty
    Private _masterMalePath As String = String.Empty
    Private _masterGender As String = "Female"
    Private _activePair As MasterServantPairSpec = GameKeys.AllMasterServantPairs(0)
    Private _hasMasterCustomSprite As Boolean = False
    Private _hasServantCustomSprite As Boolean = False
    Private _masterFemalePreview As Bitmap = Nothing
    Private _masterMalePreview As Bitmap = Nothing
    Private _backgroundImage As Bitmap = Nothing
    Private _terminalBgImage As Bitmap = Nothing
    Private _titleLogoImage As Bitmap = Nothing
    Private _titleBgImage As Bitmap = Nothing
    Private _bannerChaldeaGateImage As Bitmap = Nothing
    Private _bannerStageBlueImage As Bitmap = Nothing
    Private _bannerStageMagentaImage As Bitmap = Nothing
    Private _bannerStageGoldImage As Bitmap = Nothing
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

    Public ReadOnly Property SessionBossName As String
        Get
            Return _sessionBossName
        End Get
    End Property

    Public ReadOnly Property AllCodexIds As IReadOnlyList(Of String)
        Get
            Return _allCodexIds
        End Get
    End Property

    Public ReadOnly Property BackgroundImage As Bitmap
        Get
            Return _backgroundImage
        End Get
    End Property

    Public ReadOnly Property TerminalBgImage As Bitmap
        Get
            Return _terminalBgImage
        End Get
    End Property

    Public ReadOnly Property TitleLogoImage As Bitmap
        Get
            Return _titleLogoImage
        End Get
    End Property

    Public ReadOnly Property TitleBgImage As Bitmap
        Get
            Return _titleBgImage
        End Get
    End Property

    Public ReadOnly Property ActivePair As MasterServantPairSpec
        Get
            Return _activePair
        End Get
    End Property

    Public ReadOnly Property HasMasterCustomSprite As Boolean
        Get
            Return _hasMasterCustomSprite
        End Get
    End Property

    Public ReadOnly Property HasServantCustomSprite As Boolean
        Get
            Return _hasServantCustomSprite
        End Get
    End Property

    Public ReadOnly Property BannerChaldeaGateImage As Bitmap
        Get
            Return _bannerChaldeaGateImage
        End Get
    End Property

    Public ReadOnly Property BannerStageBlueImage As Bitmap
        Get
            Return _bannerStageBlueImage
        End Get
    End Property

    Public ReadOnly Property BannerStageMagentaImage As Bitmap
        Get
            Return _bannerStageMagentaImage
        End Get
    End Property

    Public ReadOnly Property BannerStageGoldImage As Bitmap
        Get
            Return _bannerStageGoldImage
        End Get
    End Property

    Public ReadOnly Property CharacterCatalogCount As Integer
        Get
            Return GetServantSourcePaths().Count
        End Get
    End Property

    Public ReadOnly Property ServantCatalogCount As Integer
        Get
            Return _servantPlayablePaths.Count
        End Get
    End Property

    Public ReadOnly Property MasterGender As String
        Get
            Return _masterGender
        End Get
    End Property

    Public ReadOnly Property HasMasterGenderChoice As Boolean
        Get
            Return Not String.IsNullOrEmpty(_masterFemalePath) AndAlso Not String.IsNullOrEmpty(_masterMalePath)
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
            If _activePair IsNot Nothing Then
                Return GameKeys.GetPairMasterDisplayName(_activePair, _masterGender)
            End If
            Dim p As String = GetMasterPathForGender(_masterGender)
            If Not String.IsNullOrEmpty(p) Then
                Return Path.GetFileNameWithoutExtension(p)
            End If
            Return If(String.Equals(_masterGender, "Male", StringComparison.OrdinalIgnoreCase), "Gudao", "Gudako")
        End Get
    End Property

    Public ReadOnly Property PartnerSpriteName As String
        Get
            If _activePair IsNot Nothing Then
                Return _activePair.ServantName
            End If
            Dim src As List(Of String) = GetServantSourcePaths()
            If src.Count = 0 Then
                Return "Default Servant (GDI+)"
            End If
            Dim idx As Integer = Math.Clamp(_partnerSpriteIndex, 0, src.Count - 1)
            Return Path.GetFileNameWithoutExtension(src(idx))
        End Get
    End Property

    Public Function IsMasterCharacterId(id As String) As Boolean
        If String.IsNullOrWhiteSpace(id) Then
            Return False
        End If
        Dim trimmed As String = id.Trim()
        Dim masters As String() = {
            "Gudako", "Gudao", "Kadoc", "Ophelia", "Hinako", "Akuta",
            "Peperoncino", "Pepe", "Wodime", "Kirschtaria", "Beryl", "Daybit"
        }
        For Each m As String In masters
            If String.Equals(trimmed, m, StringComparison.OrdinalIgnoreCase) Then
                Return True
            End If
        Next
        Return False
    End Function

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

        Dim uiDir As String = Path.Combine(_assetsRoot, "UI")
        _terminalBgImage = LoadOptionalUiBitmap(uiDir, "fgo_terminal_bg.png")
        _titleLogoImage = LoadOptionalUiBitmap(uiDir, "title_logo.png")
        _titleBgImage = LoadOptionalUiBitmap(uiDir, "title_bg_april_fools.png")
        _bannerChaldeaGateImage = LoadOptionalUiBitmap(uiDir, "fgo_banner_chaldea_gate.png")
        _bannerStageBlueImage = LoadOptionalUiBitmap(uiDir, "fgo_banner_stage_blue.png")
        _bannerStageMagentaImage = LoadOptionalUiBitmap(uiDir, "fgo_banner_stage_magenta.png")
        _bannerStageGoldImage = LoadOptionalUiBitmap(uiDir, "fgo_banner_stage_gold.png")
        LoadItemIcons(Path.Combine(uiDir, "Icons"))

        _playerSpriteIndex = 0
        _partnerSpriteIndex = 0
        SetActivePair(GameKeys.AllMasterServantPairs(0), _masterGender)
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
        _servantPlayablePaths.Clear()
        _playableFileByStem.Clear()
        _enemyPaths.Clear()
        _enemyPathByStem.Clear()
        _codexPathById.Clear()
        _playableIdSet.Clear()
        _allCodexIds.Clear()
        _masterFemalePath = String.Empty
        _masterMalePath = String.Empty

        If Directory.Exists(playableDir) Then
            Dim files As String() = Directory.GetFiles(playableDir, "*.png", SearchOption.TopDirectoryOnly)
            Array.Sort(files, StringComparer.OrdinalIgnoreCase)
            _playablePaths.AddRange(files)
            For Each f As String In files
                Dim id As String = Path.GetFileNameWithoutExtension(f)
                If Not String.IsNullOrEmpty(id) AndAlso Not _playableFileByStem.ContainsKey(id) Then
                    _playableFileByStem(id) = f
                End If
                If String.Equals(id, "Gudako", StringComparison.OrdinalIgnoreCase) Then
                    _masterFemalePath = f
                    Continue For
                ElseIf String.Equals(id, "Gudao", StringComparison.OrdinalIgnoreCase) Then
                    _masterMalePath = f
                    Continue For
                ElseIf IsMasterCharacterId(id) Then
                    Continue For
                End If
                _servantPlayablePaths.Add(f)
                If Not String.IsNullOrEmpty(id) AndAlso Not _codexPathById.ContainsKey(id) Then
                    _codexPathById(id) = f
                    _playableIdSet.Add(id)
                    _allCodexIds.Add(id)
                End If
            Next
        End If

        If Directory.Exists(enemiesDir) Then
            Dim files As String() = Directory.GetFiles(enemiesDir, "*.png", SearchOption.TopDirectoryOnly)
            Array.Sort(files, StringComparer.OrdinalIgnoreCase)
            _enemyPaths.AddRange(files)
            For Each f As String In files
                Dim id As String = Path.GetFileNameWithoutExtension(f)
                If Not String.IsNullOrEmpty(id) AndAlso Not _enemyPathByStem.ContainsKey(id) Then
                    _enemyPathByStem(id) = f
                End If
                If IsMasterCharacterId(id) Then
                    Continue For
                End If
                If Not String.IsNullOrEmpty(id) AndAlso Not _codexPathById.ContainsKey(id) Then
                    _codexPathById(id) = f
                    _allCodexIds.Add(id)
                End If
            Next
        End If
    End Sub

    Private Function GetMasterPathForGender(gender As String) As String
        If String.Equals(gender, "Male", StringComparison.OrdinalIgnoreCase) Then
            If Not String.IsNullOrEmpty(_masterMalePath) Then Return _masterMalePath
            If Not String.IsNullOrEmpty(_masterFemalePath) Then Return _masterFemalePath
        Else
            If Not String.IsNullOrEmpty(_masterFemalePath) Then Return _masterFemalePath
            If Not String.IsNullOrEmpty(_masterMalePath) Then Return _masterMalePath
        End If
        If _playablePaths.Count > 0 Then
            Return _playablePaths(0)
        End If
        If _enemyPaths.Count > 0 Then
            Return _enemyPaths(0)
        End If
        Return String.Empty
    End Function

    Private Function GetServantSourcePaths() As List(Of String)
        If _servantPlayablePaths.Count > 0 Then
            Return _servantPlayablePaths
        End If
        Return _enemyPaths
    End Function

    Private Function FindPlayablePath(candidates As String()) As String
        If candidates Is Nothing Then
            Return String.Empty
        End If
        For Each stem As String In candidates
            If String.IsNullOrWhiteSpace(stem) Then
                Continue For
            End If
            Dim foundPath As String = Nothing
            If _playableFileByStem.TryGetValue(stem.Trim(), foundPath) Then
                Return foundPath
            End If
        Next
        Return String.Empty
    End Function

    Public Sub SetActivePair(pair As MasterServantPairSpec, masterGender As String)
        _activePair = If(pair, GameKeys.AllMasterServantPairs(0))
        _masterGender = If(String.Equals(masterGender, "Male", StringComparison.OrdinalIgnoreCase), "Male", "Female")
        ReloadPlayerSprite()
        ReloadPartnerSprite()
    End Sub

    Public Function GetPlayableMiniPreview(candidates As String(), Optional size As Integer = 96) As Bitmap
        Dim pathToLoad As String = FindPlayablePath(candidates)
        If String.IsNullOrEmpty(pathToLoad) Then
            Return Nothing
        End If
        Dim cacheKey As String = pathToLoad & "|" & size.ToString()
        Dim cached As Bitmap = Nothing
        If _miniPreviewCache.TryGetValue(cacheKey, cached) Then
            Return cached
        End If
        Dim bmp As Bitmap = LoadProcessedSprite(pathToLoad, size)
        If bmp IsNot Nothing Then
            _miniPreviewCache(cacheKey) = bmp
        End If
        Return bmp
    End Function

    Public Sub SetMasterGender(gender As String)
        Dim norm As String = If(String.Equals(gender, "Male", StringComparison.OrdinalIgnoreCase), "Male", "Female")
        _masterGender = norm
        If _activePair Is Nothing OrElse _activePair.UsesGenderToggle Then
            ReloadPlayerSprite()
        End If
    End Sub

    Public Sub ToggleMasterGender()
        SetMasterGender(If(String.Equals(_masterGender, "Male", StringComparison.OrdinalIgnoreCase), "Female", "Male"))
    End Sub

    Public Function GetMasterPreview(isMale As Boolean) As Bitmap
        If isMale Then
            If _masterMalePreview Is Nothing AndAlso Not String.IsNullOrEmpty(_masterMalePath) Then
                _masterMalePreview = LoadProcessedSprite(_masterMalePath, MasterPreviewSize)
            End If
            Return _masterMalePreview
        Else
            If _masterFemalePreview Is Nothing AndAlso Not String.IsNullOrEmpty(_masterFemalePath) Then
                _masterFemalePreview = LoadProcessedSprite(_masterFemalePath, MasterPreviewSize)
            End If
            Return _masterFemalePreview
        End If
    End Function

    Public Sub CyclePlayerSprite(delta As Integer)
        ToggleMasterGender()
    End Sub

    Public Sub CyclePartnerSprite(delta As Integer)
        Dim src As List(Of String) = GetServantSourcePaths()
        If src.Count = 0 Then
            Return
        End If
        _partnerSpriteIndex = ((_partnerSpriteIndex + delta) Mod src.Count + src.Count) Mod src.Count
        ReloadPartnerSprite()
    End Sub

    Public Sub RandomizeCharacterSprites(rng As Random)
        Dim src As List(Of String) = GetServantSourcePaths()
        If src.Count = 0 Then
            Return
        End If
        If src.Count > 1 Then
            _partnerSpriteIndex = rng.Next(src.Count)
        Else
            _partnerSpriteIndex = 0
        End If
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
        _hasMasterCustomSprite = False

        Dim pathToLoad As String
        If _activePair IsNot Nothing AndAlso Not _activePair.UsesGenderToggle Then
            pathToLoad = FindPlayablePath(_activePair.MasterFileCandidates)
        Else
            pathToLoad = GetMasterPathForGender(_masterGender)
        End If
        If String.IsNullOrEmpty(pathToLoad) Then
            Return
        End If
        Dim bmp As Bitmap = LoadProcessedSprite(pathToLoad, MaxCharacterSpriteSize)
        If bmp IsNot Nothing Then
            _playerVariant = CreateSpriteVariant(bmp)
            _hasMasterCustomSprite = True
        End If
        Dim menuBmp As Bitmap = LoadProcessedSprite(pathToLoad, MaxMenuSpriteSize)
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
        _hasServantCustomSprite = False

        Dim pathToLoad As String = String.Empty
        If _activePair IsNot Nothing Then
            pathToLoad = FindPlayablePath(_activePair.ServantFileCandidates)
        Else
            Dim src As List(Of String) = GetServantSourcePaths()
            If src.Count > 0 Then
                pathToLoad = src(Math.Clamp(_partnerSpriteIndex, 0, src.Count - 1))
            End If
        End If
        If String.IsNullOrEmpty(pathToLoad) Then
            Return
        End If
        Dim bmp As Bitmap = LoadProcessedSprite(pathToLoad, MaxCharacterSpriteSize)
        If bmp IsNot Nothing Then
            _partnerVariant = CreateSpriteVariant(bmp)
            _hasServantCustomSprite = True
        End If
        Dim menuBmp As Bitmap = LoadProcessedSprite(pathToLoad, MaxMenuSpriteSize)
        If menuBmp IsNot Nothing Then
            _partnerMenuVariant = CreateSpriteVariant(menuBmp)
        End If
    End Sub

    Public Sub LoadSessionEnemyPool(Optional maxCount As Integer = 18, Optional rng As Random = Nothing, Optional pinnedBossStem As String = "")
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

        ' Pinned Lostbelt King sprite (or fallback random Boss sprite)
        Dim pinnedBossPath As String = String.Empty
        If Not String.IsNullOrWhiteSpace(pinnedBossStem) Then
            _enemyPathByStem.TryGetValue(pinnedBossStem.Trim(), pinnedBossPath)
        End If
        Dim bossPath As String = If(Not String.IsNullOrEmpty(pinnedBossPath), pinnedBossPath, shuffled(0))
        Dim bossBmp As Bitmap = LoadProcessedSprite(bossPath, MaxBossSpriteSize)
        If bossBmp IsNot Nothing Then
            _sessionBossVariant = CreateSpriteVariant(bossBmp)
            _sessionBossName = Path.GetFileNameWithoutExtension(bossPath)
        End If

        ' Up to maxCount random enemy sprites (skipping the pinned/chosen Boss sprite path)
        Dim loaded As Integer = 0
        For i As Integer = 0 To shuffled.Count - 1
            If loaded >= maxCount Then
                Exit For
            End If
            If String.Equals(shuffled(i), bossPath, StringComparison.OrdinalIgnoreCase) AndAlso shuffled.Count > 1 Then
                Continue For
            End If
            Dim bmp As Bitmap = LoadProcessedSprite(shuffled(i), MaxEnemySpriteSize)
            If bmp IsNot Nothing Then
                _sessionEnemyVariants.Add(CreateSpriteVariant(bmp))
                _sessionEnemyNames.Add(Path.GetFileNameWithoutExtension(shuffled(i)))
                loaded += 1
            End If
        Next

        If _sessionEnemyVariants.Count = 0 AndAlso _sessionBossVariant IsNot Nothing Then
            Dim fallbackBmp As Bitmap = LoadProcessedSprite(bossPath, MaxEnemySpriteSize)
            If fallbackBmp IsNot Nothing Then
                _sessionEnemyVariants.Add(CreateSpriteVariant(fallbackBmp))
                _sessionEnemyNames.Add(Path.GetFileNameWithoutExtension(bossPath))
            End If
        End If
    End Sub

    Public Function GetEnemyPortraitByStem(stem As String, Optional maxSize As Integer = 184) As Bitmap
        If String.IsNullOrWhiteSpace(stem) Then
            Return Nothing
        End If
        Dim normStem As String = stem.Trim()
        Dim cacheKey As String = "boss_portrait:" & normStem & ":" & maxSize.ToString(System.Globalization.CultureInfo.InvariantCulture)
        Dim cached As Bitmap = Nothing
        If _miniPreviewCache.TryGetValue(cacheKey, cached) Then
            Return cached
        End If
        Dim fullPath As String = String.Empty
        If Not _enemyPathByStem.TryGetValue(normStem, fullPath) Then
            _codexPathById.TryGetValue(normStem, fullPath)
        End If
        If String.IsNullOrEmpty(fullPath) Then
            Return Nothing
        End If
        Dim bmp As Bitmap = LoadProcessedSprite(fullPath, maxSize)
        If bmp IsNot Nothing Then
            _miniPreviewCache(cacheKey) = bmp
        End If
        Return bmp
    End Function

    Public Function GetSessionEnemyName(index As Integer) As String
        If index < 0 OrElse index >= _sessionEnemyNames.Count Then
            Return String.Empty
        End If
        Return _sessionEnemyNames(index)
    End Function

    Public Function IsPlayableOrigin(originId As String) As Boolean
        If String.IsNullOrEmpty(originId) Then
            Return False
        End If
        Return _playableIdSet.Contains(originId)
    End Function

    Public Function GetCodexThumbnail(originId As String) As Bitmap
        If String.IsNullOrEmpty(originId) Then
            Return Nothing
        End If
        Dim cached As Bitmap = Nothing
        If _codexThumbCache.TryGetValue(originId, cached) Then
            Return cached
        End If
        Dim fullPath As String = String.Empty
        If Not _codexPathById.TryGetValue(originId, fullPath) Then
            Return Nothing
        End If
        Dim bmp As Bitmap = LoadProcessedSprite(fullPath, CodexThumbSize)
        If bmp Is Nothing Then
            Return Nothing
        End If
        While _codexThumbCache.Count >= MaxCodexThumbCache AndAlso _codexThumbOrder.Count > 0
            Dim evictKey As String = _codexThumbOrder.Dequeue()
            Dim evictBmp As Bitmap = Nothing
            If _codexThumbCache.TryGetValue(evictKey, evictBmp) Then
                _codexThumbCache.Remove(evictKey)
                If evictBmp IsNot Nothing Then
                    evictBmp.Dispose()
                End If
            End If
        End While
        _codexThumbCache(originId) = bmp
        _codexThumbOrder.Enqueue(originId)
        Return bmp
    End Function

    Public Sub ClearCodexThumbCache()
        For Each kv As KeyValuePair(Of String, Bitmap) In _codexThumbCache
            If kv.Value IsNot Nothing Then
                kv.Value.Dispose()
            End If
        Next
        _codexThumbCache.Clear()
        _codexThumbOrder.Clear()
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
        _sessionEnemyNames.Clear()
        _sessionBossName = String.Empty

        If _sessionBossVariant IsNot Nothing Then
            _sessionBossVariant.Dispose()
            _sessionBossVariant = Nothing
        End If
    End Sub

    Public Sub DisposeAll()
        DisposeSessionEnemyPool()
        ClearCodexThumbCache()
        For Each kv As KeyValuePair(Of String, Bitmap) In _miniPreviewCache
            If kv.Value IsNot Nothing Then
                kv.Value.Dispose()
            End If
        Next
        _miniPreviewCache.Clear()
        For Each kv As KeyValuePair(Of String, Bitmap) In _itemIcons
            If kv.Value IsNot Nothing Then
                kv.Value.Dispose()
            End If
        Next
        _itemIcons.Clear()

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
        If _masterFemalePreview IsNot Nothing Then
            _masterFemalePreview.Dispose()
            _masterFemalePreview = Nothing
        End If
        If _masterMalePreview IsNot Nothing Then
            _masterMalePreview.Dispose()
            _masterMalePreview = Nothing
        End If
        If _backgroundImage IsNot Nothing Then
            _backgroundImage.Dispose()
            _backgroundImage = Nothing
        End If
        If _terminalBgImage IsNot Nothing Then
            _terminalBgImage.Dispose()
            _terminalBgImage = Nothing
        End If
        If _titleLogoImage IsNot Nothing Then
            _titleLogoImage.Dispose()
            _titleLogoImage = Nothing
        End If
        If _titleBgImage IsNot Nothing Then
            _titleBgImage.Dispose()
            _titleBgImage = Nothing
        End If
        If _bannerChaldeaGateImage IsNot Nothing Then
            _bannerChaldeaGateImage.Dispose()
            _bannerChaldeaGateImage = Nothing
        End If
        If _bannerStageBlueImage IsNot Nothing Then
            _bannerStageBlueImage.Dispose()
            _bannerStageBlueImage = Nothing
        End If
        If _bannerStageMagentaImage IsNot Nothing Then
            _bannerStageMagentaImage.Dispose()
            _bannerStageMagentaImage = Nothing
        End If
        If _bannerStageGoldImage IsNot Nothing Then
            _bannerStageGoldImage.Dispose()
            _bannerStageGoldImage = Nothing
        End If
    End Sub

    Private Sub LoadItemIcons(iconsDir As String)
        If Not Directory.Exists(iconsDir) Then
            Return
        End If
        For Each f As String In Directory.GetFiles(iconsDir, "icon_*.png", SearchOption.TopDirectoryOnly)
            Dim stem As String = Path.GetFileNameWithoutExtension(f)
            If stem.Length > 5 Then
                Dim slug As String = stem.Substring(5)
                Dim bmp As Bitmap = LoadBitmapUnlocked(f)
                If bmp IsNot Nothing Then
                    _itemIcons(slug) = bmp
                End If
            End If
        Next
    End Sub

    Public Function GetItemIcon(itemKey As String) As Bitmap
        Dim slug As String = GameKeys.GetItemIconSlug(itemKey)
        Dim bmp As Bitmap = Nothing
        _itemIcons.TryGetValue(slug, bmp)
        Return bmp
    End Function

    Private Function LoadOptionalUiBitmap(uiDir As String, fileName As String) As Bitmap
        Dim fullPath As String = Path.Combine(uiDir, fileName)
        If File.Exists(fullPath) Then
            Return LoadBitmapUnlocked(fullPath)
        End If
        Return Nothing
    End Function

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
