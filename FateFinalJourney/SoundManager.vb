Option Strict On
Option Explicit On

Imports System.IO
Imports System.Media
Imports System.Runtime.InteropServices
Imports System.Text

Public Module SoundManager
    Private Const BgmAlias As String = "ffj_bgm"
    Private Const SampleRate As Integer = 22050

    <DllImport("winmm.dll", CharSet:=CharSet.Unicode)>
    Private Function mciSendString(command As String, buffer As StringBuilder, bufferSize As Integer, hwndCallback As IntPtr) As Integer
    End Function

    Private _initialized As Boolean = False
    Private _isMuted As Boolean = False
    Private _bgmPath As String = String.Empty
    Private _bgmOpened As Boolean = False

    Private _dashWav As Byte() = Nothing
    Private _levelUpWav As Byte() = Nothing
    Private _bossWav As Byte() = Nothing
    Private _victoryWav As Byte() = Nothing
    Private _gameOverWav As Byte() = Nothing
    Private _npWav As Byte() = Nothing

    Private _activePlayer As SoundPlayer = Nothing
    Private _activeStream As MemoryStream = Nothing

    Public Property IsMuted As Boolean
        Get
            Return _isMuted
        End Get
        Set(value As Boolean)
            If _isMuted = value Then
                Return
            End If
            _isMuted = value
            If _isMuted Then
                StopActiveSfx()
                PauseBgm()
            Else
                ResumeOrStartBgm()
            End If
        End Set
    End Property

    Public Sub Initialize()
        If _initialized Then
            Return
        End If
        _initialized = True

        Dim audioRoot As String = ResolveAudioRoot()
        Directory.CreateDirectory(audioRoot)

        Dim mp3Path As String = Path.Combine(audioRoot, "bgm.mp3")
        Dim wavBgmPath As String = Path.Combine(audioRoot, "bgm.wav")
        If File.Exists(mp3Path) Then
            _bgmPath = mp3Path
        ElseIf File.Exists(wavBgmPath) Then
            _bgmPath = wavBgmPath
        End If

        _dashWav = LoadOrSynthesize(Path.Combine(audioRoot, "sfx_dash.wav"), Function() CreateSweepWav(520.0, 880.0, 0.11, 0.28))
        _levelUpWav = LoadOrSynthesize(Path.Combine(audioRoot, "sfx_levelup.wav"), Function() CreateChordArpeggioWav(New Double() {523.25, 659.25, 783.99, 1046.5}, 0.075, 0.30))
        _bossWav = LoadOrSynthesize(Path.Combine(audioRoot, "sfx_boss.wav"), Function() CreateChordArpeggioWav(New Double() {220.0, 185.0, 220.0, 164.81}, 0.12, 0.34))
        _victoryWav = LoadOrSynthesize(Path.Combine(audioRoot, "sfx_victory.wav"), Function() CreateChordArpeggioWav(New Double() {523.25, 659.25, 783.99, 1046.5, 1318.5}, 0.11, 0.34))
        _gameOverWav = LoadOrSynthesize(Path.Combine(audioRoot, "sfx_gameover.wav"), Function() CreateSweepWav(340.0, 120.0, 0.42, 0.32))
        _npWav = LoadOrSynthesize(Path.Combine(audioRoot, "sfx_np.wav"), Function() CreateChordArpeggioWav(New Double() {392.0, 523.25, 659.25, 783.99, 1046.5, 1318.5}, 0.085, 0.36))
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
        Return File.Exists(Path.Combine(folder, "bgm.mp3")) OrElse
               File.Exists(Path.Combine(folder, "bgm.wav")) OrElse
               Directory.GetFiles(folder, "*.wav").Length > 0
    End Function

    Private Function LoadOrSynthesize(filePath As String, fallbackFactory As Func(Of Byte())) As Byte()
        Try
            If File.Exists(filePath) Then
                Return File.ReadAllBytes(filePath)
            End If
        Catch
            ' Fall back to synthesized WAV on disk error
        End Try
        Return fallbackFactory()
    End Function

    Public Sub StartBgm()
        If String.IsNullOrEmpty(_bgmPath) OrElse Not File.Exists(_bgmPath) Then
            Return
        End If

        Try
            If _bgmOpened Then
                mciSendString("close " & BgmAlias, Nothing, 0, IntPtr.Zero)
                _bgmOpened = False
            End If

            Dim mciType As String = If(_bgmPath.EndsWith(".wav", StringComparison.OrdinalIgnoreCase), "waveaudio", "mpegvideo")
            Dim openCmd As String = String.Format("open ""{0}"" type {1} alias {2}", _bgmPath, mciType, BgmAlias)
            If mciSendString(openCmd, Nothing, 0, IntPtr.Zero) = 0 Then
                _bgmOpened = True
                If Not _isMuted Then
                    mciSendString("play " & BgmAlias & " repeat", Nothing, 0, IntPtr.Zero)
                End If
            End If
        Catch
            _bgmOpened = False
        End Try
    End Sub

    Private Sub PauseBgm()
        If _bgmOpened Then
            Try
                mciSendString("pause " & BgmAlias, Nothing, 0, IntPtr.Zero)
            Catch
            End Try
        End If
    End Sub

    Private Sub ResumeOrStartBgm()
        If String.IsNullOrEmpty(_bgmPath) Then
            Return
        End If
        If _bgmOpened Then
            Try
                mciSendString("play " & BgmAlias & " repeat", Nothing, 0, IntPtr.Zero)
            Catch
            End Try
        Else
            StartBgm()
        End If
    End Sub

    Public Sub ToggleMute()
        IsMuted = Not IsMuted
    End Sub

    Public Sub PlayDash()
        PlayWavBuffer(_dashWav)
    End Sub

    Public Sub PlayLevelUp()
        PlayWavBuffer(_levelUpWav)
    End Sub

    Public Sub PlayBossWarning()
        PlayWavBuffer(_bossWav)
    End Sub

    Public Sub PlayVictory()
        PlayWavBuffer(_victoryWav)
    End Sub

    Public Sub PlayGameOver()
        PlayWavBuffer(_gameOverWav)
    End Sub

    Public Sub PlayNoblePhantasm()
        PlayWavBuffer(_npWav)
    End Sub

    Private Sub PlayWavBuffer(wavBytes As Byte())
        If _isMuted OrElse wavBytes Is Nothing OrElse wavBytes.Length = 0 Then
            Return
        End If

        Try
            StopActiveSfx()
            _activeStream = New MemoryStream(wavBytes, writable:=False)
            _activePlayer = New SoundPlayer(_activeStream)
            _activePlayer.Play()
        Catch
            StopActiveSfx()
        End Try
    End Sub

    Private Sub StopActiveSfx()
        If _activePlayer IsNot Nothing Then
            Try
                _activePlayer.Stop()
                _activePlayer.Dispose()
            Catch
            End Try
            _activePlayer = Nothing
        End If
        If _activeStream IsNot Nothing Then
            Try
                _activeStream.Dispose()
            Catch
            End Try
            _activeStream = Nothing
        End If
    End Sub

    Public Sub StopAll()
        StopActiveSfx()
        If _bgmOpened Then
            Try
                mciSendString("stop " & BgmAlias, Nothing, 0, IntPtr.Zero)
                mciSendString("close " & BgmAlias, Nothing, 0, IntPtr.Zero)
            Catch
            End Try
            _bgmOpened = False
        End If
    End Sub

    Private Function CreateSweepWav(startFreq As Double, endFreq As Double, durationSec As Double, volume As Double) As Byte()
        Dim totalSamples As Integer = Math.Max(1, CInt(Math.Round(durationSec * SampleRate)))
        Dim pcm(totalSamples - 1) As Short

        Dim phase As Double = 0.0
        For i As Integer = 0 To totalSamples - 1
            Dim t As Double = CDbl(i) / CDbl(totalSamples)
            Dim freq As Double = startFreq + (endFreq - startFreq) * t
            phase += (2.0 * Math.PI * freq) / CDbl(SampleRate)
            Dim env As Double = Math.Sin(Math.PI * t)
            Dim sampleVal As Double = Math.Sin(phase) * env * volume
            pcm(i) = CShort(Math.Clamp(sampleVal * 32767.0, -32767.0, 32767.0))
        Next

        Return EncodePcm16MonoWav(pcm)
    End Function

    Private Function CreateChordArpeggioWav(notes As Double(), noteDurationSec As Double, volume As Double) As Byte()
        Dim noteSamples As Integer = Math.Max(1, CInt(Math.Round(noteDurationSec * SampleRate)))
        Dim totalSamples As Integer = noteSamples * notes.Length
        Dim pcm(totalSamples - 1) As Short

        For n As Integer = 0 To notes.Length - 1
            Dim freq As Double = notes(n)
            Dim offset As Integer = n * noteSamples
            For i As Integer = 0 To noteSamples - 1
                Dim localT As Double = CDbl(i) / CDbl(noteSamples)
                Dim env As Double = Math.Sin(Math.PI * Math.Min(1.0, localT * 1.15)) * (1.0 - localT * 0.35)
                Dim wave As Double = 0.72 * Math.Sin(2.0 * Math.PI * freq * (CDbl(i) / CDbl(SampleRate))) +
                                     0.28 * Math.Sin(4.0 * Math.PI * freq * (CDbl(i) / CDbl(SampleRate)))
                pcm(offset + i) = CShort(Math.Clamp(wave * env * volume * 32767.0, -32767.0, 32767.0))
            Next
        Next

        Return EncodePcm16MonoWav(pcm)
    End Function

    Private Function EncodePcm16MonoWav(samples As Short()) As Byte()
        Dim dataSize As Integer = samples.Length * 2
        Using ms As New MemoryStream(44 + dataSize),
              bw As New BinaryWriter(ms, Encoding.ASCII)
            bw.Write(Encoding.ASCII.GetBytes("RIFF"))
            bw.Write(36 + dataSize)
            bw.Write(Encoding.ASCII.GetBytes("WAVE"))
            bw.Write(Encoding.ASCII.GetBytes("fmt "))
            bw.Write(16)
            bw.Write(CShort(1))
            bw.Write(CShort(1))
            bw.Write(SampleRate)
            bw.Write(SampleRate * 2)
            bw.Write(CShort(2))
            bw.Write(CShort(16))
            bw.Write(Encoding.ASCII.GetBytes("data"))
            bw.Write(dataSize)
            For i As Integer = 0 To samples.Length - 1
                bw.Write(samples(i))
            Next
            bw.Flush()
            Return ms.ToArray()
        End Using
    End Function
End Module

