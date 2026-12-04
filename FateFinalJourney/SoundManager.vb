Option Strict On
Option Explicit On

Imports System.Diagnostics
Imports System.IO
Imports System.Threading
Imports NAudio.Wave
Imports NAudio.Wave.SampleProviders

Public Enum BgmTrack
    None = 0
    Title = 1
    Terminal = 2
    Battle = 3
    Boss = 4
    Victory = 5
End Enum

Public Module SoundManager
    Private Const SampleRate As Integer = 44100
    Private Const Channels As Integer = 2
    Private Const MaxConcurrentSfx As Integer = 24
    Private Const BgmMaxGainScale As Single = 0.56F

    Private ReadOnly MixerFormat As WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(SampleRate, Channels)
    Private ReadOnly _audioWatch As Stopwatch = Stopwatch.StartNew()
    Private ReadOnly _syncLock As New Object()
    Private ReadOnly _retiredDisposables As New List(Of IDisposable)()
    Private ReadOnly _lastPlayMs As New Dictionary(Of String, Long)(StringComparer.Ordinal)

    Private _initialized As Boolean = False
    Private _audioAvailable As Boolean = False
    Private _isMuted As Boolean = False
    Private _bgmMuted As Boolean = False
    Private _sfxMuted As Boolean = False
    Private _bgmVolume As Single = 0.70F
    Private _sfxVolume As Single = 0.80F
    Private _duckGain As Single = 1.0F
    Private _duckTarget As Single = 0.35F
    Private _duckUntilMs As Long = 0L
    Private _currentTrack As BgmTrack = BgmTrack.None
    Private _audioRoot As String = String.Empty

    Private _waveOut As WaveOutEvent = Nothing
    Private _mixer As MixingSampleProvider = Nothing
    Private _activeBgm As BgmFadeProvider = Nothing
    Private _activeSfxCount As Integer = 0

    Private _expStreakStep As Integer = 0
    Private _lastExpPickupMs As Long = -10000L

    ' Pre-decoded polyphonic SFX buffers (44.1 kHz Stereo IEEE Float)
    Private _sfxUiClick As CachedSound = Nothing
    Private _sfxUiUnlock As CachedSound = Nothing
    Private _sfxUiError As CachedSound = Nothing
    Private _sfxDash As CachedSound = Nothing
    Private _sfxExp As CachedSound = Nothing
    Private _sfxHit As CachedSound = Nothing
    Private _sfxCrit As CachedSound = Nothing
    Private _sfxHurt As CachedSound = Nothing
    Private _sfxSlash As CachedSound = Nothing
    Private _sfxSlashEvolved As CachedSound = Nothing
    Private _sfxShot As CachedSound = Nothing
    Private _sfxGatling As CachedSound = Nothing
    Private _sfxLightning As CachedSound = Nothing
    Private _sfxExplosion As CachedSound = Nothing
    Private _sfxBeam As CachedSound = Nothing
    Private _sfxLevelUp As CachedSound = Nothing
    Private _sfxEvolution As CachedSound = Nothing
    Private _sfxChest As CachedSound = Nothing
    Private _sfxBoss As CachedSound = Nothing
    Private _sfxNp As CachedSound = Nothing
    Private ReadOnly _sfxNpByKind As New Dictionary(Of PairNpKind, CachedSound)()
    Private _sfxVictory As CachedSound = Nothing
    Private _sfxGameOver As CachedSound = Nothing

    Public Property BgmVolume As Single
        Get
            Return _bgmVolume
        End Get
        Set(value As Single)
            _bgmVolume = Math.Clamp(value, 0.0F, 1.0F)
        End Set
    End Property

    Public Property SfxVolume As Single
        Get
            Return _sfxVolume
        End Get
        Set(value As Single)
            _sfxVolume = Math.Clamp(value, 0.0F, 1.0F)
        End Set
    End Property

    Public Property IsMuted As Boolean
        Get
            Return _isMuted
        End Get
        Set(value As Boolean)
            _isMuted = value
        End Set
    End Property

    Public Property BgmMuted As Boolean
        Get
            Return _bgmMuted
        End Get
        Set(value As Boolean)
            _bgmMuted = value
        End Set
    End Property

    Public Property SfxMuted As Boolean
        Get
            Return _sfxMuted
        End Get
        Set(value As Boolean)
            _sfxMuted = value
        End Set
    End Property

    Public ReadOnly Property CurrentBgmTrack As BgmTrack
        Get
            Return _currentTrack
        End Get
    End Property

    Private Function GetEffectiveBgmGain() As Single
        If _isMuted OrElse _bgmMuted Then
            Return 0.0F
        End If
        Return _bgmVolume * BgmMaxGainScale
    End Function

    Private Function GetEffectiveSfxGain() As Single
        If _isMuted OrElse _sfxMuted Then
            Return 0.0F
        End If
        Return _sfxVolume
    End Function

    Public Sub TriggerBgmDuck(Optional targetScale As Single = 0.35F, Optional durationMs As Long = 1250L)
        Volatile.Write(_duckTarget, Math.Clamp(targetScale, 0.15F, 1.0F))
        Interlocked.Exchange(_duckUntilMs, _audioWatch.ElapsedMilliseconds + Math.Max(200L, durationMs))
    End Sub

    Public Sub Initialize()
        If _initialized Then
            Return
        End If
        _initialized = True

        _audioRoot = ResolveAudioRoot()
        Try
            Directory.CreateDirectory(_audioRoot)
        Catch
        End Try

        Try
            _mixer = New MixingSampleProvider(MixerFormat) With {.ReadFully = True}
            _waveOut = New WaveOutEvent() With {.DesiredLatency = 85}
            _waveOut.Init(_mixer)
            _waveOut.Play()
            _audioAvailable = True
        Catch
            _audioAvailable = False
            _mixer = Nothing
            _waveOut = Nothing
        End Try

        ' Load optional custom WAV files or generate Fate-style synthesized SFX buffers
        _sfxUiClick = LoadOrSynthSfx("sfx_ui_click.wav", Function() SynthUiClick())
        _sfxUiUnlock = LoadOrSynthSfx("sfx_ui_unlock.wav", Function() SynthArpeggio({587.33, 739.99, 880.0, 1174.66}, 0.055, 0.34, True))
        _sfxUiError = LoadOrSynthSfx("sfx_ui_error.wav", Function() SynthDoubleThud())
        _sfxDash = LoadOrSynthSfx("sfx_dash.wav", Function() SynthDash())
        _sfxExp = LoadOrSynthSfx("sfx_exp.wav", Function() SynthExpGem())
        _sfxHit = LoadOrSynthSfx("sfx_hit.wav", Function() SynthHit(False))
        _sfxCrit = LoadOrSynthSfx("sfx_crit.wav", Function() SynthHit(True))
        _sfxHurt = LoadOrSynthSfx("sfx_hurt.wav", Function() SynthPlayerHurt())
        _sfxSlash = LoadOrSynthSfx("sfx_slash.wav", Function() SynthSlash(False))
        _sfxSlashEvolved = LoadOrSynthSfx("sfx_slash_evolved.wav", Function() SynthSlash(True))
        _sfxShot = LoadOrSynthSfx("sfx_shot.wav", Function() SynthShot(False))
        _sfxGatling = LoadOrSynthSfx("sfx_gatling.wav", Function() SynthShot(True))
        _sfxLightning = LoadOrSynthSfx("sfx_lightning.wav", Function() SynthLightning())
        _sfxExplosion = LoadOrSynthSfx("sfx_explosion.wav", Function() SynthExplosion())
        _sfxBeam = LoadOrSynthSfx("sfx_beam.wav", Function() SynthBeam())
        _sfxLevelUp = LoadOrSynthSfx("sfx_levelup.wav", Function() SynthArpeggio({523.25, 659.25, 783.99, 1046.5, 1318.5}, 0.075, 0.38, True))
        _sfxEvolution = LoadOrSynthSfx("sfx_evolution.wav", Function() SynthEvolutionFanfare())
        _sfxChest = LoadOrSynthSfx("sfx_chest.wav", Function() SynthArpeggio({440.0, 554.37, 659.25, 880.0, 1108.73, 1318.5}, 0.068, 0.36, True))
        _sfxBoss = LoadOrSynthSfx("sfx_boss.wav", Function() SynthBossAlert())
        _sfxNp = LoadOrSynthSfx("sfx_np.wav", Function() SynthNoblePhantasm())
        For Each kindVal As PairNpKind In DirectCast([Enum].GetValues(GetType(PairNpKind)), PairNpKind())
            Dim capturedKind As PairNpKind = kindVal
            Dim fileStem As String = "sfx_np_" & capturedKind.ToString().ToLowerInvariant() & ".wav"
            _sfxNpByKind(capturedKind) = LoadOrSynthSfx(fileStem, Function() SynthNpForKind(capturedKind))
        Next
        _sfxVictory = LoadOrSynthSfx("sfx_victory.wav", Function() SynthArpeggio({523.25, 659.25, 783.99, 1046.5, 1318.5, 1567.98}, 0.105, 0.40, True))
        _sfxGameOver = LoadOrSynthSfx("sfx_gameover.wav", Function() SynthGameOver())
    End Sub

    Private Function ResolveAudioRoot() As String
        Dim baseAudio As String = Path.Combine(AppContext.BaseDirectory, "Assets", "Audio")
        Dim projAudio As String = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..\..\..\Assets\Audio"))

        If Directory.Exists(baseAudio) AndAlso HasAudioFiles(baseAudio) Then
            Return baseAudio
        End If
        If Directory.Exists(projAudio) AndAlso HasAudioFiles(projAudio) Then
            Return projAudio
        End If
        Return baseAudio
    End Function

    Private Function HasAudioFiles(folder As String) As Boolean
        Return Directory.GetFiles(folder, "*.mp3").Length > 0 OrElse Directory.GetFiles(folder, "*.wav").Length > 0
    End Function

    Private Function ResolveBgmPath(track As BgmTrack) As String
        If String.IsNullOrEmpty(_audioRoot) OrElse track = BgmTrack.None Then
            Return String.Empty
        End If

        Dim candidates As New List(Of String)()
        Select Case track
            Case BgmTrack.Title
                candidates.Add("bgm_title")
                candidates.Add("bgm_terminal")
            Case BgmTrack.Terminal
                candidates.Add("bgm_terminal")
            Case BgmTrack.Battle
                candidates.Add("bgm_battle")
            Case BgmTrack.Boss
                candidates.Add("bgm_boss")
                candidates.Add("bgm_battle")
            Case BgmTrack.Victory
                candidates.Add("bgm_victory")
                candidates.Add("bgm_terminal")
        End Select
        candidates.Add("bgm")

        For Each stem As String In candidates
            For Each ext As String In New String() {".mp3", ".wav"}
                Dim fullPath As String = Path.Combine(_audioRoot, stem & ext)
                If File.Exists(fullPath) Then
                    Return fullPath
                End If
            Next
        Next
        Return String.Empty
    End Function

    Public Sub StartBgm()
        SetBgmTrack(BgmTrack.Title)
    End Sub

    Public Sub SetBgmTrack(track As BgmTrack)
        DrainRetiredDisposables()
        If Not _audioAvailable OrElse _mixer Is Nothing Then
            _currentTrack = track
            Return
        End If

        If _currentTrack = track Then
            If track = BgmTrack.None OrElse (_activeBgm IsNot Nothing AndAlso Not _activeBgm.IsFadingOut) Then
                Return
            End If
        End If

        _currentTrack = track

        If _activeBgm IsNot Nothing Then
            _activeBgm.TargetFade = 0.0F
            _activeBgm = Nothing
        End If

        If track = BgmTrack.None Then
            Return
        End If

        Dim filePath As String = ResolveBgmPath(track)
        If String.IsNullOrEmpty(filePath) Then
            Return
        End If

        Try
            Dim reader As New AudioFileReader(filePath)
            Dim loopProvider As New LoopingSampleProvider(reader, True)
            Dim stereoSrc As ISampleProvider = loopProvider
            If stereoSrc.WaveFormat.Channels = 1 Then
                stereoSrc = New MonoToStereoSampleProvider(stereoSrc)
            End If
            If stereoSrc.WaveFormat.SampleRate <> SampleRate Then
                stereoSrc = New WdlResamplingSampleProvider(stereoSrc, SampleRate)
            End If

            Dim fadeProvider As New BgmFadeProvider(stereoSrc, reader)
            _activeBgm = fadeProvider
            _mixer.AddMixerInput(fadeProvider)
        Catch
            ' Keep game running cleanly if audio file cannot be decoded
        End Try
    End Sub

    Public Sub ToggleMute()
        IsMuted = Not IsMuted
    End Sub

    Public Sub PlayUiClick()
        PlayCachedSfx(_sfxUiClick, "ui_click", 40, 0.48F)
    End Sub

    Public Sub PlayUiUnlock()
        PlayCachedSfx(_sfxUiUnlock, "ui_unlock", 80, 0.68F)
    End Sub

    Public Sub PlayUiError()
        PlayCachedSfx(_sfxUiError, "ui_error", 100, 0.52F)
    End Sub

    Public Sub PlayDash()
        PlayCachedSfx(_sfxDash, "dash", 80, 0.62F)
    End Sub

    Public Sub PlayExpPickup()
        Dim nowMs As Long = _audioWatch.ElapsedMilliseconds
        If nowMs - _lastExpPickupMs > 460L Then
            _expStreakStep = 0
        Else
            _expStreakStep = Math.Min(7, _expStreakStep + 1)
        End If
        _lastExpPickupMs = nowMs

        Dim pentatonicPitches As Single() = {1.0F, 1.122F, 1.260F, 1.498F, 1.682F, 1.782F, 2.0F, 2.245F}
        Dim pitch As Single = pentatonicPitches(Math.Clamp(_expStreakStep, 0, pentatonicPitches.Length - 1))
        PlayCachedSfx(_sfxExp, "exp", 55, 0.42F, pitch)
    End Sub

    Public Sub PlayHit(isCrit As Boolean)
        If isCrit Then
            PlayCachedSfx(_sfxCrit, "crit", 60, 0.46F, 0.96F + CSng((_audioWatch.ElapsedMilliseconds Mod 9) * 0.015))
        Else
            PlayCachedSfx(_sfxHit, "hit", 72, 0.30F, 0.94F + CSng((_audioWatch.ElapsedMilliseconds Mod 7) * 0.02))
        End If
    End Sub

    Public Sub PlayPlayerHurt()
        PlayCachedSfx(_sfxHurt, "hurt", 180, 0.68F)
    End Sub

    Public Sub PlayWeaponSlash(isEvolved As Boolean)
        If isEvolved Then
            PlayCachedSfx(_sfxSlashEvolved, "slash_evo", 150, 0.42F)
        Else
            PlayCachedSfx(_sfxSlash, "slash", 145, 0.32F)
        End If
    End Sub

    Public Sub PlayWeaponShot(isGatling As Boolean)
        If isGatling Then
            PlayCachedSfx(_sfxGatling, "gatling", 105, 0.28F)
        Else
            PlayCachedSfx(_sfxShot, "shot", 125, 0.26F)
        End If
    End Sub

    Public Sub PlayWeaponLightning(isEvolved As Boolean)
        PlayCachedSfx(_sfxLightning, "lightning", 150, If(isEvolved, 0.44F, 0.32F), If(isEvolved, 1.08F, 1.0F))
    End Sub

    Public Sub PlayWeaponExplosion()
        PlayCachedSfx(_sfxExplosion, "explosion", 130, 0.46F)
    End Sub

    Public Sub PlayWeaponBeam()
        PlayCachedSfx(_sfxBeam, "beam", 180, 0.50F)
    End Sub

    Public Sub PlayLevelUp()
        PlayCachedSfx(_sfxLevelUp, "levelup", 80, 0.78F)
    End Sub

    Public Sub PlayEvolution()
        TriggerBgmDuck(0.35F, 1250L)
        PlayCachedSfx(_sfxEvolution, "evolution", 120, 0.88F)
    End Sub

    Public Sub PlayChestOpen()
        PlayCachedSfx(_sfxChest, "chest", 100, 0.76F)
    End Sub

    Public Sub PlayBossWarning()
        PlayCachedSfx(_sfxBoss, "boss", 350, 0.85F)
    End Sub

    Public Sub PlayNoblePhantasm(Optional npKind As PairNpKind = PairNpKind.LordCamelot)
        TriggerBgmDuck(0.35F, 1350L)
        Dim chosen As CachedSound = Nothing
        If Not _sfxNpByKind.TryGetValue(npKind, chosen) OrElse chosen Is Nothing Then
            chosen = _sfxNp
        End If
        PlayCachedSfx(chosen, "np", 300, 0.92F)
    End Sub

    Public Sub PlayVictory()
        PlayCachedSfx(_sfxVictory, "victory", 300, 0.82F)
    End Sub

    Public Sub PlayGameOver()
        PlayCachedSfx(_sfxGameOver, "gameover", 300, 0.78F)
    End Sub

    Private Sub PlayCachedSfx(sound As CachedSound, throttleKey As String, minIntervalMs As Long, relativeGain As Single, Optional pitch As Single = 1.0F)
        DrainRetiredDisposables()
        If Not _audioAvailable OrElse _mixer Is Nothing OrElse sound Is Nothing OrElse _isMuted Then
            Return
        End If
        If GetEffectiveSfxGain() <= 0.001F Then
            Return
        End If

        Dim nowMs As Long = _audioWatch.ElapsedMilliseconds
        SyncLock _syncLock
            Dim prevMs As Long = 0L
            If _lastPlayMs.TryGetValue(throttleKey, prevMs) AndAlso (nowMs - prevMs) < minIntervalMs Then
                Return
            End If
            _lastPlayMs(throttleKey) = nowMs
        End SyncLock

        If Volatile.Read(_activeSfxCount) >= MaxConcurrentSfx Then
            Return
        End If

        Try
            Interlocked.Increment(_activeSfxCount)
            Dim provider As New CachedSoundSampleProvider(sound, relativeGain, pitch)
            _mixer.AddMixerInput(provider)
        Catch
            Interlocked.Decrement(_activeSfxCount)
        End Try
    End Sub

    Public Sub StopAll()
        _currentTrack = BgmTrack.None
        _activeBgm = Nothing
        If _waveOut IsNot Nothing Then
            Try
                _waveOut.Stop()
                _waveOut.Dispose()
            Catch
            End Try
            _waveOut = Nothing
        End If
        _mixer = Nothing
        _audioAvailable = False
        DrainRetiredDisposables()
    End Sub

    Private Sub QueueRetiredDisposable(item As IDisposable)
        If item Is Nothing Then
            Return
        End If
        SyncLock _syncLock
            _retiredDisposables.Add(item)
        End SyncLock
    End Sub

    Private Sub DrainRetiredDisposables()
        Dim toDispose As List(Of IDisposable) = Nothing
        SyncLock _syncLock
            If _retiredDisposables.Count > 0 Then
                toDispose = New List(Of IDisposable)(_retiredDisposables)
                _retiredDisposables.Clear()
            End If
        End SyncLock
        If toDispose IsNot Nothing Then
            For Each d As IDisposable In toDispose
                Try
                    d.Dispose()
                Catch
                End Try
            Next
        End If
    End Sub

    Private Function LoadOrSynthSfx(fileName As String, fallbackFactory As Func(Of Single())) As CachedSound
        If Not String.IsNullOrEmpty(_audioRoot) Then
            Dim fullPath As String = Path.Combine(_audioRoot, fileName)
            If File.Exists(fullPath) Then
                Try
                    Using reader As New AudioFileReader(fullPath)
                        Dim src As ISampleProvider = reader
                        If src.WaveFormat.Channels = 1 Then
                            src = New MonoToStereoSampleProvider(src)
                        End If
                        If src.WaveFormat.SampleRate <> SampleRate Then
                            src = New WdlResamplingSampleProvider(src, SampleRate)
                        End If
                        Dim chunks As New List(Of Single)()
                        Dim buf(4095) As Single
                        Dim readCount As Integer = src.Read(buf, 0, buf.Length)
                        While readCount > 0
                            For i As Integer = 0 To readCount - 1
                                chunks.Add(buf(i))
                            Next
                            readCount = src.Read(buf, 0, buf.Length)
                        End While
                        If chunks.Count > 0 Then
                            Return New CachedSound(chunks.ToArray())
                        End If
                    End Using
                Catch
                    ' Fallback to procedural synthesis
                End Try
            End If
        End If
        Return New CachedSound(fallbackFactory())
    End Function

    ' --- Fate-Styled Procedural SFX Synthesis (44.1 kHz Stereo IEEE Float) ---
    Private Function MonoToStereoBuffer(mono As Single()) As Single()
        Dim stereo(mono.Length * 2 - 1) As Single
        For i As Integer = 0 To mono.Length - 1
            Dim v As Single = Math.Clamp(mono(i), -0.95F, 0.95F)
            stereo(i * 2) = v
            stereo(i * 2 + 1) = v
        Next
        Return stereo
    End Function

    Private Function SynthUiClick() As Single()
        Dim len As Integer = CInt(0.055 * SampleRate)
        Dim mono(len - 1) As Single
        For i As Integer = 0 To len - 1
            Dim t As Double = CDbl(i) / CDbl(SampleRate)
            Dim env As Double = Math.Exp(-t * 58.0)
            Dim w As Double = 0.65 * Math.Sin(2.0 * Math.PI * 1046.5 * t) + 0.35 * Math.Sin(2.0 * Math.PI * 1567.98 * t)
            mono(i) = CSng(w * env * 0.42)
        Next
        Return MonoToStereoBuffer(mono)
    End Function

    Private Function SynthDoubleThud() As Single()
        Dim len As Integer = CInt(0.16 * SampleRate)
        Dim mono(len - 1) As Single
        For i As Integer = 0 To len - 1
            Dim t As Double = CDbl(i) / CDbl(SampleRate)
            Dim p1 As Double = Math.Exp(-t * 36.0) * Math.Sin(2.0 * Math.PI * 190.0 * t)
            Dim p2 As Double = If(t >= 0.065, Math.Exp(-(t - 0.065) * 32.0) * Math.Sin(2.0 * Math.PI * 145.0 * (t - 0.065)), 0.0)
            mono(i) = CSng((p1 + p2) * 0.45)
        Next
        Return MonoToStereoBuffer(mono)
    End Function

    Private Function SynthDash() As Single()
        Dim len As Integer = CInt(0.14 * SampleRate)
        Dim mono(len - 1) As Single
        Dim rng As New Random(101)
        Dim phase As Double = 0.0
        Dim lp As Double = 0.0
        For i As Integer = 0 To len - 1
            Dim frac As Double = CDbl(i) / CDbl(len)
            Dim freq As Double = 460.0 + 520.0 * frac
            phase += 2.0 * Math.PI * freq / CDbl(SampleRate)
            Dim env As Double = Math.Sin(Math.PI * frac) * (1.0 - 0.35 * frac)
            Dim noise As Double = (rng.NextDouble() * 2.0 - 1.0)
            lp = lp * 0.78 + noise * 0.22
            Dim w As Double = 0.55 * Math.Sin(phase) + 0.45 * lp
            mono(i) = CSng(w * env * 0.45)
        Next
        Return MonoToStereoBuffer(mono)
    End Function

    Private Function SynthExpGem() As Single()
        Dim len As Integer = CInt(0.12 * SampleRate)
        Dim mono(len - 1) As Single
        For i As Integer = 0 To len - 1
            Dim t As Double = CDbl(i) / CDbl(SampleRate)
            Dim env As Double = Math.Exp(-t * 28.0) * Math.Min(1.0, t / 0.004)
            Dim w As Double = 0.65 * Math.Sin(2.0 * Math.PI * 880.0 * t) + 0.25 * Math.Sin(2.0 * Math.PI * 1760.0 * t) + 0.10 * Math.Sin(2.0 * Math.PI * 2640.0 * t)
            mono(i) = CSng(w * env * 0.42)
        Next
        Return MonoToStereoBuffer(mono)
    End Function

    Private Function SynthHit(isCrit As Boolean) As Single()
        Dim len As Integer = CInt(If(isCrit, 0.14, 0.085) * SampleRate)
        Dim mono(len - 1) As Single
        Dim rng As New Random(If(isCrit, 202, 203))
        Dim phase As Double = 0.0
        For i As Integer = 0 To len - 1
            Dim t As Double = CDbl(i) / CDbl(SampleRate)
            Dim frac As Double = CDbl(i) / CDbl(len)
            Dim freq As Double = If(isCrit, 380.0 - 190.0 * frac, 260.0 - 150.0 * frac)
            phase += 2.0 * Math.PI * freq / CDbl(SampleRate)
            Dim env As Double = Math.Exp(-t * If(isCrit, 24.0, 38.0))
            Dim noise As Double = (rng.NextDouble() * 2.0 - 1.0) * Math.Exp(-t * 48.0)
            Dim ping As Double = If(isCrit, 0.45 * Math.Exp(-t * 18.0) * Math.Sin(2.0 * Math.PI * 1480.0 * t), 0.0)
            mono(i) = CSng((0.65 * Math.Sin(phase) * env + 0.35 * noise + ping) * 0.48)
        Next
        Return MonoToStereoBuffer(mono)
    End Function

    Private Function SynthPlayerHurt() As Single()
        Dim len As Integer = CInt(0.20 * SampleRate)
        Dim mono(len - 1) As Single
        Dim rng As New Random(303)
        Dim phase As Double = 0.0
        For i As Integer = 0 To len - 1
            Dim t As Double = CDbl(i) / CDbl(SampleRate)
            Dim frac As Double = CDbl(i) / CDbl(len)
            Dim freq As Double = 195.0 - 110.0 * frac
            phase += 2.0 * Math.PI * freq / CDbl(SampleRate)
            Dim env As Double = Math.Exp(-t * 15.0)
            Dim grit As Double = (rng.NextDouble() * 2.0 - 1.0) * 0.35 * Math.Exp(-t * 25.0)
            mono(i) = CSng((0.75 * Math.Sin(phase) * env + grit) * 0.56)
        Next
        Return MonoToStereoBuffer(mono)
    End Function

    Private Function SynthSlash(isEvolved As Boolean) As Single()
        Dim len As Integer = CInt(If(isEvolved, 0.22, 0.14) * SampleRate)
        Dim mono(len - 1) As Single
        Dim rng As New Random(If(isEvolved, 404, 405))
        Dim lp As Double = 0.0
        Dim bp As Double = 0.0
        For i As Integer = 0 To len - 1
            Dim t As Double = CDbl(i) / CDbl(SampleRate)
            Dim frac As Double = CDbl(i) / CDbl(len)
            Dim env As Double = Math.Sin(Math.PI * frac) * (1.0 - frac * 0.35)
            Dim noise As Double = (rng.NextDouble() * 2.0 - 1.0)
            lp = lp * 0.65 + noise * 0.35
            bp = noise - lp
            Dim ring As Double = Math.Sin(2.0 * Math.PI * If(isEvolved, 1320.0, 980.0) * t) * Math.Exp(-t * 20.0) * If(isEvolved, 0.38, 0.22)
            mono(i) = CSng((bp * 0.65 * env + ring) * 0.45)
        Next
        Return MonoToStereoBuffer(mono)
    End Function

    Private Function SynthShot(isGatling As Boolean) As Single()
        Dim len As Integer = CInt(If(isGatling, 0.075, 0.10) * SampleRate)
        Dim mono(len - 1) As Single
        Dim rng As New Random(If(isGatling, 505, 506))
        Dim phase As Double = 0.0
        For i As Integer = 0 To len - 1
            Dim t As Double = CDbl(i) / CDbl(SampleRate)
            Dim frac As Double = CDbl(i) / CDbl(len)
            Dim freq As Double = If(isGatling, 640.0 - 380.0 * frac, 860.0 - 520.0 * frac)
            phase += 2.0 * Math.PI * freq / CDbl(SampleRate)
            Dim env As Double = Math.Exp(-t * 42.0)
            Dim snap As Double = (rng.NextDouble() * 2.0 - 1.0) * Math.Exp(-t * 65.0)
            mono(i) = CSng((0.60 * Math.Sin(phase) * env + 0.40 * snap) * 0.44)
        Next
        Return MonoToStereoBuffer(mono)
    End Function

    Private Function SynthLightning() As Single()
        Dim len As Integer = CInt(0.18 * SampleRate)
        Dim mono(len - 1) As Single
        Dim rng As New Random(606)
        For i As Integer = 0 To len - 1
            Dim t As Double = CDbl(i) / CDbl(SampleRate)
            Dim crackle As Double = If((i Mod 140) < 35, (rng.NextDouble() * 2.0 - 1.0), (rng.NextDouble() * 0.5 - 0.25))
            Dim env As Double = Math.Exp(-t * 18.0)
            Dim buzz As Double = 0.35 * Math.Sin(2.0 * Math.PI * 190.0 * t + 1.8 * Math.Sin(2.0 * Math.PI * 75.0 * t))
            mono(i) = CSng((crackle * 0.65 + buzz) * env * 0.45)
        Next
        Return MonoToStereoBuffer(mono)
    End Function

    Private Function SynthExplosion() As Single()
        Dim len As Integer = CInt(0.28 * SampleRate)
        Dim mono(len - 1) As Single
        Dim rng As New Random(707)
        Dim lp As Double = 0.0
        Dim phase As Double = 0.0
        For i As Integer = 0 To len - 1
            Dim t As Double = CDbl(i) / CDbl(SampleRate)
            Dim frac As Double = CDbl(i) / CDbl(len)
            Dim freq As Double = 145.0 - 95.0 * frac
            phase += 2.0 * Math.PI * freq / CDbl(SampleRate)
            Dim env As Double = Math.Exp(-t * 10.5)
            Dim noise As Double = (rng.NextDouble() * 2.0 - 1.0)
            lp = lp * 0.86 + noise * 0.14
            mono(i) = CSng((0.55 * Math.Sin(phase) + 0.55 * lp) * env * 0.56)
        Next
        Return MonoToStereoBuffer(mono)
    End Function

    Private Function SynthBeam() As Single()
        Dim len As Integer = CInt(0.36 * SampleRate)
        Dim mono(len - 1) As Single
        For i As Integer = 0 To len - 1
            Dim t As Double = CDbl(i) / CDbl(SampleRate)
            Dim frac As Double = CDbl(i) / CDbl(len)
            Dim env As Double = Math.Min(1.0, t / 0.015) * (1.0 - frac * 0.85)
            Dim baseW As Double = 0.42 * Math.Sin(2.0 * Math.PI * 220.0 * t) +
                                   0.34 * Math.Sin(2.0 * Math.PI * 440.0 * t) +
                                   0.24 * Math.Sin(2.0 * Math.PI * 660.0 * t + 0.6 * Math.Sin(2.0 * Math.PI * 18.0 * t))
            mono(i) = CSng(baseW * env * 0.50)
        Next
        Return MonoToStereoBuffer(mono)
    End Function

    Private Function SynthArpeggio(notes As Double(), noteDurSec As Double, volume As Double, shimmer As Boolean) As Single()
        Dim noteSamples As Integer = Math.Max(1, CInt(Math.Round(noteDurSec * SampleRate)))
        Dim tailSamples As Integer = CInt(0.18 * SampleRate)
        Dim totalSamples As Integer = noteSamples * notes.Length + tailSamples
        Dim mono(totalSamples - 1) As Single

        For n As Integer = 0 To notes.Length - 1
            Dim freq As Double = notes(n)
            Dim startIdx As Integer = n * noteSamples
            Dim durSamples As Integer = noteSamples + tailSamples
            For i As Integer = 0 To durSamples - 1
                If startIdx + i >= totalSamples Then
                    Exit For
                End If
                Dim t As Double = CDbl(i) / CDbl(SampleRate)
                Dim env As Double = Math.Min(1.0, t / 0.008) * Math.Exp(-t * If(n = notes.Length - 1, 7.5, 13.0))
                Dim w As Double = 0.68 * Math.Sin(2.0 * Math.PI * freq * t) +
                                  0.24 * Math.Sin(4.0 * Math.PI * freq * t)
                If shimmer Then
                    w += 0.12 * Math.Sin(6.0 * Math.PI * freq * t)
                End If
                mono(startIdx + i) += CSng(w * env * volume)
            Next
        Next
        Return MonoToStereoBuffer(mono)
    End Function

    Private Function SynthEvolutionFanfare() As Single()
        Dim notes As Double() = {523.25, 659.25, 783.99, 1046.5, 1318.5, 1567.98}
        Dim baseBuf As Single() = SynthArpeggio(notes, 0.075, 0.44, True)
        Dim len As Integer = baseBuf.Length \ 2
        For i As Integer = 0 To len - 1
            Dim t As Double = CDbl(i) / CDbl(SampleRate)
            Dim swell As Double = Math.Min(1.0, t / 0.10) * Math.Exp(-t * 3.8)
            Dim chord As Double = 0.16 * (Math.Sin(2.0 * Math.PI * 130.81 * t) + Math.Sin(2.0 * Math.PI * 261.63 * t)) * swell
            baseBuf(i * 2) = Math.Clamp(baseBuf(i * 2) + CSng(chord), -0.95F, 0.95F)
            baseBuf(i * 2 + 1) = Math.Clamp(baseBuf(i * 2 + 1) + CSng(chord), -0.95F, 0.95F)
        Next
        Return baseBuf
    End Function

    Private Function SynthBossAlert() As Single()
        Dim notes As Double() = {220.0, 185.0, 220.0, 164.81}
        Return SynthArpeggio(notes, 0.13, 0.45, False)
    End Function

    Private Function SynthNoblePhantasm() As Single()
        Dim len As Integer = CInt(0.72 * SampleRate)
        Dim mono(len - 1) As Single
        For i As Integer = 0 To len - 1
            Dim t As Double = CDbl(i) / CDbl(SampleRate)
            Dim frac As Double = CDbl(i) / CDbl(len)
            Dim charge As Double = If(frac < 0.35, (frac / 0.35) * Math.Sin(2.0 * Math.PI * (320.0 + 620.0 * frac) * t) * 0.35, 0.0)
            Dim burst As Double = 0.0
            If frac >= 0.30 Then
                Dim bt As Double = t - 0.30 * 0.72
                Dim bEnv As Double = Math.Min(1.0, bt / 0.02) * Math.Exp(-bt * 4.5)
                burst = (0.36 * Math.Sin(2.0 * Math.PI * 392.0 * bt) +
                         0.30 * Math.Sin(2.0 * Math.PI * 587.33 * bt) +
                         0.28 * Math.Sin(2.0 * Math.PI * 783.99 * bt) +
                         0.22 * Math.Sin(2.0 * Math.PI * 1174.66 * bt)) * bEnv
            End If
            mono(i) = CSng((charge + burst) * 0.55)
        Next
        Return MonoToStereoBuffer(mono)
    End Function

    Private Function SynthGameOver() As Single()
        Dim notes As Double() = {392.0, 349.23, 311.13, 261.63}
        Return SynthArpeggio(notes, 0.16, 0.42, False)
    End Function

    Private Function SynthNpForKind(kind As PairNpKind) As Single()
        Select Case kind
            Case PairNpKind.LordCamelot
                ' Metallic fortress shield gong + bright hero chord
                Dim len As Integer = CInt(0.82 * SampleRate)
                Dim mono(len - 1) As Single
                For i As Integer = 0 To len - 1
                    Dim t As Double = CDbl(i) / CDbl(SampleRate)
                    Dim clang As Double = (0.36 * Math.Sin(2.0 * Math.PI * 587.33 * t) + 0.28 * Math.Sin(2.0 * Math.PI * 880.0 * t) + 0.22 * Math.Sin(2.0 * Math.PI * 1396.91 * t)) * Math.Exp(-t * 5.2)
                    Dim swell As Double = If(t >= 0.12, (0.28 * Math.Sin(2.0 * Math.PI * 293.66 * (t - 0.12)) + 0.26 * Math.Sin(2.0 * Math.PI * 440.0 * (t - 0.12))) * Math.Exp(-(t - 0.12) * 3.8), 0.0)
                    mono(i) = CSng((clang + swell) * 0.56)
                Next
                Return MonoToStereoBuffer(mono)

            Case PairNpKind.ViyViyViy
                ' Shimmering frost chime + crisp icy wind
                Dim chimes As Single() = SynthArpeggio({1046.5, 1318.5, 1567.98, 2093.0, 2637.02}, 0.068, 0.42, True)
                Dim len As Integer = chimes.Length \ 2
                Dim rng As New Random(812)
                Dim bp As Double = 0.0
                For i As Integer = 0 To len - 1
                    Dim t As Double = CDbl(i) / CDbl(SampleRate)
                    Dim env As Double = Math.Min(1.0, t / 0.06) * Math.Exp(-t * 4.4)
                    bp = bp * 0.72 + (rng.NextDouble() * 2.0 - 1.0) * 0.28
                    Dim frost As Single = CSng(bp * env * 0.22)
                    chimes(i * 2) = Math.Clamp(chimes(i * 2) + frost, -0.95F, 0.95F)
                    chimes(i * 2 + 1) = Math.Clamp(chimes(i * 2 + 1) + frost, -0.95F, 0.95F)
                Next
                Return chimes

            Case PairNpKind.BolverkGram
                ' Heavy twin-blade dragon-slayer cleave + deep sub boom
                Dim len As Integer = CInt(0.76 * SampleRate)
                Dim mono(len - 1) As Single
                Dim phase As Double = 0.0
                For i As Integer = 0 To len - 1
                    Dim t As Double = CDbl(i) / CDbl(SampleRate)
                    Dim sweepFreq As Double = 960.0 - 760.0 * Math.Min(1.0, t / 0.26)
                    phase += 2.0 * Math.PI * sweepFreq / CDbl(SampleRate)
                    Dim slash1 As Double = Math.Sin(phase) * Math.Exp(-t * 8.5) * 0.42
                    Dim slash2 As Double = If(t >= 0.18, Math.Sin(2.0 * Math.PI * 196.0 * (t - 0.18)) * 0.45 * Math.Exp(-(t - 0.18) * 5.2), 0.0)
                    Dim subBass As Double = If(t >= 0.16, Math.Sin(2.0 * Math.PI * 73.42 * (t - 0.16)) * 0.48 * Math.Exp(-(t - 0.16) * 4.0), 0.0)
                    mono(i) = CSng((slash1 + slash2 + subBass) * 0.62)
                Next
                Return MonoToStereoBuffer(mono)

            Case PairNpKind.ConquerorsWrath
                ' War horn brass + seismic rumble
                Dim len As Integer = CInt(0.80 * SampleRate)
                Dim mono(len - 1) As Single
                Dim rng As New Random(834)
                Dim lp As Double = 0.0
                For i As Integer = 0 To len - 1
                    Dim t As Double = CDbl(i) / CDbl(SampleRate)
                    Dim env As Double = Math.Min(1.0, t / 0.05) * Math.Exp(-t * 3.2)
                    Dim horn As Double = 0.38 * Math.Sin(2.0 * Math.PI * 146.83 * t) + 0.28 * Math.Sin(2.0 * Math.PI * 220.0 * t) + 0.20 * Math.Sin(2.0 * Math.PI * 293.66 * t)
                    lp = lp * 0.90 + (rng.NextDouble() * 2.0 - 1.0) * 0.10
                    mono(i) = CSng((horn + lp * 0.55) * env * 0.58)
                Next
                Return MonoToStereoBuffer(mono)

            Case PairNpKind.SudarshanaChakra
                ' Spinning solar chakra pulse + crisp voltage crackle
                Dim len As Integer = CInt(0.75 * SampleRate)
                Dim mono(len - 1) As Single
                Dim rng As New Random(856)
                For i As Integer = 0 To len - 1
                    Dim t As Double = CDbl(i) / CDbl(SampleRate)
                    Dim env As Double = Math.Min(1.0, t / 0.02) * Math.Exp(-t * 4.8)
                    Dim spin As Double = 0.34 * Math.Sin(2.0 * Math.PI * (420.0 + 380.0 * Math.Sin(2.0 * Math.PI * 9.0 * t)) * t)
                    Dim zap As Double = If((i Mod 95) < 24, (rng.NextDouble() * 2.0 - 1.0) * 0.42, 0.0)
                    mono(i) = CSng((spin + zap) * env * 0.56)
                Next
                Return MonoToStereoBuffer(mono)

            Case PairNpKind.AnimaAnimusphere
                ' Cosmic astral arpeggio + triple meteor impact
                Dim astro As Single() = SynthArpeggio({587.33, 880.0, 1174.66, 1760.0}, 0.075, 0.40, True)
                Dim len As Integer = astro.Length \ 2
                For i As Integer = 0 To len - 1
                    Dim t As Double = CDbl(i) / CDbl(SampleRate)
                    Dim impact As Double = 0.0
                    For wIdx As Integer = 0 To 2
                        Dim wt As Double = t - (0.14 + CDbl(wIdx) * 0.16)
                        If wt >= 0.0 Then
                            impact += Math.Sin(2.0 * Math.PI * (110.0 - wt * 65.0) * wt) * Math.Exp(-wt * 11.0) * 0.28
                        End If
                    Next
                    astro(i * 2) = Math.Clamp(astro(i * 2) + CSng(impact), -0.95F, 0.95F)
                    astro(i * 2 + 1) = Math.Clamp(astro(i * 2 + 1) + CSng(impact), -0.95F, 0.95F)
                Next
                Return astro

            Case PairNpKind.FetchFailnaught
                ' 6 rapid piercing cursed arrows + dark minor chord
                Dim len As Integer = CInt(0.74 * SampleRate)
                Dim mono(len - 1) As Single
                For aIdx As Integer = 0 To 5
                    Dim startSample As Integer = CInt(CDbl(aIdx) * 0.075 * SampleRate)
                    Dim durSamples As Integer = CInt(0.14 * SampleRate)
                    For k As Integer = 0 To durSamples - 1
                        If startSample + k >= len Then Exit For
                        Dim kt As Double = CDbl(k) / CDbl(SampleRate)
                        Dim f As Double = 1280.0 - kt * 2800.0 + CDbl(aIdx) * 90.0
                        mono(startSample + k) += CSng(Math.Sin(2.0 * Math.PI * f * kt) * Math.Exp(-kt * 22.0) * 0.28)
                    Next
                Next
                Return MonoToStereoBuffer(mono)

            Case Else
                ' First Sun Xibalba: obsidian drone + golden solar detonation
                Dim len As Integer = CInt(0.84 * SampleRate)
                Dim mono(len - 1) As Single
                For i As Integer = 0 To len - 1
                    Dim t As Double = CDbl(i) / CDbl(SampleRate)
                    Dim drone As Double = 0.30 * Math.Sin(2.0 * Math.PI * 98.0 * t) * Math.Exp(-t * 2.8)
                    Dim burst As Double = If(t >= 0.18, (0.34 * Math.Sin(2.0 * Math.PI * 329.63 * (t - 0.18)) + 0.28 * Math.Sin(2.0 * Math.PI * 659.25 * (t - 0.18)) + 0.20 * Math.Sin(2.0 * Math.PI * 987.77 * (t - 0.18))) * Math.Exp(-(t - 0.18) * 3.8), 0.0)
                    mono(i) = CSng((drone + burst) * 0.56)
                Next
                Return MonoToStereoBuffer(mono)
        End Select
    End Function

    ' --- NAudio Helper Providers ---
    Private NotInheritable Class CachedSound
        Public ReadOnly AudioData As Single()
        Public Sub New(data As Single())
            AudioData = data
        End Sub
    End Class

    Private NotInheritable Class CachedSoundSampleProvider
        Implements ISampleProvider

        Private ReadOnly _sound As CachedSound
        Private ReadOnly _relativeGain As Single
        Private ReadOnly _pitch As Single
        Private _framePos As Double = 0.0
        Private _finished As Boolean = False

        Public Sub New(sound As CachedSound, relativeGain As Single, pitch As Single)
            _sound = sound
            _relativeGain = relativeGain
            _pitch = Math.Clamp(pitch, 0.5F, 2.5F)
        End Sub

        Public ReadOnly Property WaveFormat As WaveFormat Implements ISampleProvider.WaveFormat
            Get
                Return MixerFormat
            End Get
        End Property

        Public Function Read(buffer As Single(), offset As Integer, count As Integer) As Integer Implements ISampleProvider.Read
            If _finished OrElse _sound Is Nothing OrElse _sound.AudioData.Length < 2 Then
                MarkFinished()
                Return 0
            End If

            Dim totalFrames As Integer = _sound.AudioData.Length \ 2
            Dim framesRequested As Integer = count \ 2
            Dim gain As Single = GetEffectiveSfxGain() * _relativeGain
            Dim writtenFrames As Integer = 0

            For f As Integer = 0 To framesRequested - 1
                Dim idx0 As Integer = CInt(Math.Floor(_framePos))
                If idx0 >= totalFrames - 1 Then
                    MarkFinished()
                    Exit For
                End If
                Dim frac As Single = CSng(_framePos - CDbl(idx0))
                Dim s0 As Integer = idx0 * 2
                Dim s1 As Integer = (idx0 + 1) * 2
                Dim l As Single = _sound.AudioData(s0) + (_sound.AudioData(s1) - _sound.AudioData(s0)) * frac
                Dim r As Single = _sound.AudioData(s0 + 1) + (_sound.AudioData(s1 + 1) - _sound.AudioData(s0 + 1)) * frac
                buffer(offset + f * 2) = l * gain
                buffer(offset + f * 2 + 1) = r * gain
                writtenFrames += 1
                _framePos += CDbl(_pitch)
            Next

            If writtenFrames = 0 Then
                MarkFinished()
                Return 0
            End If
            Return writtenFrames * 2
        End Function

        Private Sub MarkFinished()
            If Not _finished Then
                _finished = True
                Interlocked.Decrement(_activeSfxCount)
            End If
        End Sub
    End Class

    Private NotInheritable Class LoopingSampleProvider
        Implements ISampleProvider

        Private ReadOnly _reader As AudioFileReader
        Private ReadOnly _shouldLoop As Boolean
        Private ReadOnly _channels As Integer

        Public Sub New(reader As AudioFileReader, shouldLoop As Boolean)
            _reader = reader
            _shouldLoop = shouldLoop
            _channels = Math.Max(1, reader.WaveFormat.Channels)
        End Sub

        Public ReadOnly Property WaveFormat As WaveFormat Implements ISampleProvider.WaveFormat
            Get
                Return _reader.WaveFormat
            End Get
        End Property

        Public Function Read(buffer As Single(), offset As Integer, count As Integer) As Integer Implements ISampleProvider.Read
            Dim totalRead As Integer = 0
            While totalRead < count
                Dim readNow As Integer = 0
                Try
                    readNow = _reader.Read(buffer, offset + totalRead, count - totalRead)
                Catch
                    Exit While
                End Try
                If readNow = 0 Then
                    If Not _shouldLoop OrElse _reader.Length <= 0 Then
                        Exit While
                    End If
                    _reader.Position = 0
                    ' Guard against empty/corrupt stream looping forever
                    If totalRead = 0 Then
                        Dim checkRead As Integer = _reader.Read(buffer, offset, count)
                        totalRead += checkRead
                        If checkRead = 0 Then
                            Exit While
                        End If
                    End If
                Else
                    totalRead += readNow
                End If
            End While
            Return totalRead
        End Function
    End Class

    Private NotInheritable Class BgmFadeProvider
        Implements ISampleProvider

        Private ReadOnly _source As ISampleProvider
        Private ReadOnly _ownedReader As IDisposable
        Private _fadeGain As Single = 0.0F
        Private _retired As Boolean = False

        Public Property TargetFade As Single = 1.0F

        Public ReadOnly Property IsFadingOut As Boolean
            Get
                Return TargetFade <= 0.0F
            End Get
        End Property

        Public Sub New(source As ISampleProvider, ownedReader As IDisposable)
            _source = source
            _ownedReader = ownedReader
        End Sub

        Public ReadOnly Property WaveFormat As WaveFormat Implements ISampleProvider.WaveFormat
            Get
                Return MixerFormat
            End Get
        End Property

        Public Function Read(buffer As Single(), offset As Integer, count As Integer) As Integer Implements ISampleProvider.Read
            If _retired Then
                Return 0
            End If

            Dim readCount As Integer = 0
            Try
                readCount = _source.Read(buffer, offset, count)
            Catch
                Retire()
                Return 0
            End Try

            If readCount = 0 Then
                Retire()
                Return 0
            End If

            Dim stepPerSample As Single = 2.4F / CSng(SampleRate * Channels)
            Dim masterBgm As Single = GetEffectiveBgmGain()
            Dim duckUntil As Long = Interlocked.Read(_duckUntilMs)
            Dim desiredDuck As Single = If(_audioWatch.ElapsedMilliseconds < duckUntil, Volatile.Read(_duckTarget), 1.0F)
            Dim duckStep As Single = If(desiredDuck < _duckGain, 5.5F, 1.6F) / CSng(SampleRate * Channels)

            For i As Integer = 0 To readCount - 1
                If _fadeGain < TargetFade Then
                    _fadeGain = Math.Min(TargetFade, _fadeGain + stepPerSample)
                ElseIf _fadeGain > TargetFade Then
                    _fadeGain = Math.Max(TargetFade, _fadeGain - stepPerSample)
                End If
                If _duckGain < desiredDuck Then
                    _duckGain = Math.Min(desiredDuck, _duckGain + duckStep)
                ElseIf _duckGain > desiredDuck Then
                    _duckGain = Math.Max(desiredDuck, _duckGain - duckStep)
                End If
                buffer(offset + i) *= (_fadeGain * masterBgm * _duckGain)
            Next

            If TargetFade <= 0.0F AndAlso _fadeGain <= 0.001F Then
                Retire()
                Return 0
            End If

            Return readCount
        End Function

        Private Sub Retire()
            If Not _retired Then
                _retired = True
                QueueRetiredDisposable(_ownedReader)
            End If
        End Sub
    End Class
End Module
