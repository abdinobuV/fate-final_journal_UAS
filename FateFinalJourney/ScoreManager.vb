Option Strict On
Option Explicit On

Imports System.Globalization
Imports System.IO

Public Class HighScoreData
    Public Property BestScore As Integer = 0
    Public Property BestTimeSeconds As Integer = 0
    Public Property BestKills As Integer = 0
    Public Property HighestLevelCleared As Integer = 0
    Public Property TotalQP As Integer = 0
    Public Property MetaHpLevel As Integer = 0
    Public Property MetaAtkLevel As Integer = 0
    Public Property MetaSpdLevel As Integer = 0
    Public Property MetaNpLevel As Integer = 0
    Public Property MetaMagLevel As Integer = 0
    Public Property MetaGutsLevel As Integer = 0
    Public Property Language As String = "EN"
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
                If key = "Language" Then
                    Dim langVal As String = parts(1).Trim().ToUpperInvariant()
                    data.Language = If(langVal = "ID", "ID", "EN")
                    Continue For
                End If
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
                    Case "TotalQP"
                        data.TotalQP = Math.Max(0, value)
                    Case "MetaHpLevel"
                        data.MetaHpLevel = Math.Clamp(value, 0, 5)
                    Case "MetaAtkLevel"
                        data.MetaAtkLevel = Math.Clamp(value, 0, 5)
                    Case "MetaSpdLevel"
                        data.MetaSpdLevel = Math.Clamp(value, 0, 5)
                    Case "MetaNpLevel"
                        data.MetaNpLevel = Math.Clamp(value, 0, 5)
                    Case "MetaMagLevel"
                        data.MetaMagLevel = Math.Clamp(value, 0, 5)
                    Case "MetaGutsLevel"
                        data.MetaGutsLevel = Math.Clamp(value, 0, 2)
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
                String.Format(CultureInfo.InvariantCulture, "HighestLevelCleared={0}", data.HighestLevelCleared),
                String.Format(CultureInfo.InvariantCulture, "TotalQP={0}", data.TotalQP),
                String.Format(CultureInfo.InvariantCulture, "MetaHpLevel={0}", data.MetaHpLevel),
                String.Format(CultureInfo.InvariantCulture, "MetaAtkLevel={0}", data.MetaAtkLevel),
                String.Format(CultureInfo.InvariantCulture, "MetaSpdLevel={0}", data.MetaSpdLevel),
                String.Format(CultureInfo.InvariantCulture, "MetaNpLevel={0}", data.MetaNpLevel),
                String.Format(CultureInfo.InvariantCulture, "MetaMagLevel={0}", data.MetaMagLevel),
                String.Format(CultureInfo.InvariantCulture, "MetaGutsLevel={0}", data.MetaGutsLevel),
                String.Format(CultureInfo.InvariantCulture, "Language={0}", If(String.Equals(data.Language, "ID", StringComparison.OrdinalIgnoreCase), "ID", "EN"))
            }
            File.WriteAllLines(HighScoreFilePath, lines)
        Catch
            ' Ignore non-fatal disk write failures
        End Try
    End Sub

    Public Function GetMetaLevel(data As HighScoreData, upgradeId As String) As Integer
        Select Case upgradeId
            Case "hp" : Return data.MetaHpLevel
            Case "atk" : Return data.MetaAtkLevel
            Case "spd" : Return data.MetaSpdLevel
            Case "np" : Return data.MetaNpLevel
            Case "mag" : Return data.MetaMagLevel
            Case "guts" : Return data.MetaGutsLevel
            Case Else : Return 0
        End Select
    End Function

    Public Sub SetMetaLevel(data As HighScoreData, upgradeId As String, level As Integer)
        Select Case upgradeId
            Case "hp" : data.MetaHpLevel = level
            Case "atk" : data.MetaAtkLevel = level
            Case "spd" : data.MetaSpdLevel = level
            Case "np" : data.MetaNpLevel = level
            Case "mag" : data.MetaMagLevel = level
            Case "guts" : data.MetaGutsLevel = level
        End Select
    End Sub

    Public Function GetMetaUpgradeCost(spec As MetaUpgradeSpec, currentLevel As Integer) As Integer
        If currentLevel >= spec.MaxLevel Then
            Return 0
        End If
        Return spec.BaseCost + currentLevel * spec.CostStep
    End Function

    Public Function TryBuyMetaUpgrade(data As HighScoreData, spec As MetaUpgradeSpec) As Boolean
        Dim curLv As Integer = GetMetaLevel(data, spec.Id)
        If curLv >= spec.MaxLevel Then
            Return False
        End If
        Dim cost As Integer = GetMetaUpgradeCost(spec, curLv)
        If data.TotalQP < cost Then
            Return False
        End If
        data.TotalQP -= cost
        SetMetaLevel(data, spec.Id, curLv + 1)
        SaveHighScore(data)
        Return True
    End Function

    Public Function RefundAllMetaUpgrades(data As HighScoreData) As Integer
        Dim refunded As Integer = 0
        For Each spec As MetaUpgradeSpec In GameKeys.AllMetaUpgrades
            Dim curLv As Integer = GetMetaLevel(data, spec.Id)
            For lv As Integer = 0 To curLv - 1
                refunded += GetMetaUpgradeCost(spec, lv)
            Next
            SetMetaLevel(data, spec.Id, 0)
        Next
        If refunded > 0 Then
            data.TotalQP += refunded
            SaveHighScore(data)
        End If
        Return refunded
    End Function

    Public Function AwardRunQP(data As HighScoreData, score As Integer, kills As Integer, elapsedSeconds As Single, victory As Boolean) As Integer
        Dim qp As Integer = Math.Max(15, (score \ 35) + (kills * 2) + CInt(Math.Floor(elapsedSeconds / 15.0F)) * 5)
        If victory Then
            qp += 180
        End If
        data.TotalQP += qp
        SaveHighScore(data)
        Return qp
    End Function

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

