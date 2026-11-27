Option Strict On
Option Explicit On

Imports System.Globalization
Imports System.IO

Public Class HighScoreData
    Public Property BestScore As Integer = 0
    Public Property BestTimeSeconds As Integer = 0
    Public Property BestKills As Integer = 0
    Public Property HighestLevelCleared As Integer = 0
End Class

Public Module ScoreManager
    Private ReadOnly Property HighScoreFilePath As String
        Get
            Return Path.Combine(AppContext.BaseDirectory, "highscore.txt")
        End Get
    End Property

    Public Function LoadHighScore() As HighScoreData
        Dim data As New HighScoreData()
        Try
            If Not File.Exists(HighScoreFilePath) Then
                Return data
            End If

            For Each rawLine As String In File.ReadAllLines(HighScoreFilePath)
                Dim parts As String() = rawLine.Split("="c, 2)
                If parts.Length <> 2 Then
                    Continue For
                End If
                Dim key As String = parts(0).Trim()
                Dim value As Integer = 0
                If Not Integer.TryParse(parts(1).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, value) Then
                    Continue For
                End If

                Select Case key
                    Case "BestScore"
                        data.BestScore = Math.Max(0, value)
                    Case "BestTimeSeconds"
                        data.BestTimeSeconds = Math.Max(0, value)
                    Case "BestKills"
                        data.BestKills = Math.Max(0, value)
                    Case "HighestLevelCleared"
                        data.HighestLevelCleared = Math.Max(0, value)
                End Select
            Next
        Catch
            Return New HighScoreData()
        End Try
        Return data
    End Function

    Public Sub SaveHighScore(data As HighScoreData)
        Try
            Dim lines As String() = {
                String.Format(CultureInfo.InvariantCulture, "BestScore={0}", data.BestScore),
                String.Format(CultureInfo.InvariantCulture, "BestTimeSeconds={0}", data.BestTimeSeconds),
                String.Format(CultureInfo.InvariantCulture, "BestKills={0}", data.BestKills),
                String.Format(CultureInfo.InvariantCulture, "HighestLevelCleared={0}", data.HighestLevelCleared)
            }
            File.WriteAllLines(HighScoreFilePath, lines)
        Catch
            ' Ignore non-fatal disk write failures
        End Try
    End Sub

    Public Function TryUpdateLevelCleared(clearedLevel As Integer, currentRecord As HighScoreData) As Boolean
        If clearedLevel > currentRecord.HighestLevelCleared Then
            currentRecord.HighestLevelCleared = clearedLevel
            SaveHighScore(currentRecord)
            Return True
        End If
        Return False
    End Function

    Public Function TryUpdateHighScore(score As Integer, elapsedSeconds As Single, kills As Integer, currentRecord As HighScoreData) As Boolean
        Dim timeSec As Integer = Math.Max(0, CInt(Math.Floor(elapsedSeconds)))
        Dim isNewRecord As Boolean = False

        If score > currentRecord.BestScore Then
            currentRecord.BestScore = score
            isNewRecord = True
        End If
        If timeSec > currentRecord.BestTimeSeconds Then
            currentRecord.BestTimeSeconds = timeSec
            isNewRecord = True
        End If
        If kills > currentRecord.BestKills Then
            currentRecord.BestKills = kills
            isNewRecord = True
        End If

        If isNewRecord Then
            SaveHighScore(currentRecord)
        End If

        Return isNewRecord
    End Function
End Module

