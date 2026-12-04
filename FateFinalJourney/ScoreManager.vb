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
    Public Property MasterGender As String = "Female"
    Public Property SelectedPairId As String = "chaldea"
    Public Property TotalKillsLifetime As Integer = 0
    Public Property TotalBossesDefeated As Integer = 0
    Public Property TotalNpActivations As Integer = 0
    Public Property TotalEvolutionsUnlocked As Integer = 0
    Public Property TotalChestsOpened As Integer = 0
    Public Property BestEndlessSeconds As Integer = 0
    Public Property BgmVolume As Integer = 70
    Public Property SfxVolume As Integer = 80
    Public Property AudioMuted As Boolean = False
    Public Property BgmMuted As Boolean = False
    Public Property SfxMuted As Boolean = False
    Public Property AimMode As String = "AUTO"
    Public ReadOnly Property RecentRuns As New List(Of RunHistoryEntry)()
    Public ReadOnly Property ClaimedMissionIds As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
    Public ReadOnly Property UnlockedPairIds As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {"chaldea"}
    Public ReadOnly Property UnlockedStageIds As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {"lb1"}
    Public ReadOnly Property ClearedStageIds As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
    Public ReadOnly Property DiscoveredOrigins As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
End Class

Public Module ScoreManager
    Private ReadOnly Property HighScoreFilePath As String
        Get
            Return Path.Combine(AppContext.BaseDirectory, "highscore.txt")
        End Get
    End Property

    Private ReadOnly Property BackupFilePath As String
        Get
            Return Path.Combine(AppContext.BaseDirectory, "highscore.txt.bak")
        End Get
    End Property

    Private ReadOnly Property TempFilePath As String
        Get
            Return Path.Combine(AppContext.BaseDirectory, "highscore.txt.tmp")
        End Get
    End Property

    Private Function TryLoadScoreFromFile(filePath As String, ByRef outData As HighScoreData) As Boolean
        outData = Nothing
        If Not File.Exists(filePath) Then
            Return False
        End If
        Dim rawLines As String() = File.ReadAllLines(filePath)
        If rawLines Is Nothing OrElse rawLines.Length = 0 Then
            Return False
        End If
        Dim data As New HighScoreData()
        For Each rawLine As String In rawLines
                Dim parts As String() = rawLine.Split("="c, 2)
                If parts.Length <> 2 Then
                    Continue For
                End If
                Dim key As String = parts(0).Trim()
                If key = "Language" Then
                    Dim langVal As String = parts(1).Trim().ToUpperInvariant()
                    data.Language = If(langVal = "ID", "ID", "EN")
                    Continue For
                ElseIf key = "MasterGender" Then
                    Dim gVal As String = parts(1).Trim()
                    data.MasterGender = If(String.Equals(gVal, "Male", StringComparison.OrdinalIgnoreCase), "Male", "Female")
                    Continue For
                ElseIf key = "SelectedPairId" Then
                    Dim pVal As String = parts(1).Trim()
                    data.SelectedPairId = GameKeys.FindPairById(pVal).Id
                    Continue For
                ElseIf key = "AimMode" Then
                    Dim aVal As String = parts(1).Trim().ToUpperInvariant()
                    data.AimMode = If(aVal = "CURSOR", "CURSOR", "AUTO")
                    Continue For
                ElseIf key = "RunHistory" Then
                    For Each recToken As String In parts(1).Split("|"c, StringSplitOptions.RemoveEmptyEntries)
                        Dim fields As String() = recToken.Split("~"c)
                        If fields.Length >= 8 Then
                            Dim durSec As Integer = 0
                            Dim kCnt As Integer = 0
                            Dim evoCnt As Integer = 0
                            Dim vicFlag As Integer = 0
                            Integer.TryParse(fields(4), NumberStyles.Integer, CultureInfo.InvariantCulture, durSec)
                            Integer.TryParse(fields(5), NumberStyles.Integer, CultureInfo.InvariantCulture, kCnt)
                            Integer.TryParse(fields(6), NumberStyles.Integer, CultureInfo.InvariantCulture, evoCnt)
                            Integer.TryParse(fields(7), NumberStyles.Integer, CultureInfo.InvariantCulture, vicFlag)
                            data.RecentRuns.Add(New RunHistoryEntry() With {
                                .TimestampText = fields(0),
                                .PairName = fields(1),
                                .ModeTag = fields(2),
                                .StageCode = fields(3),
                                .DurationSeconds = Math.Max(0, durSec),
                                .Kills = Math.Max(0, kCnt),
                                .Evolutions = Math.Max(0, evoCnt),
                                .Victory = (vicFlag <> 0)
                            })
                        End If
                    Next
                    If data.RecentRuns.Count > 8 Then
                        data.RecentRuns.RemoveRange(8, data.RecentRuns.Count - 8)
                    End If
                    Continue For
                ElseIf key = "UnlockedPairs" Then
                    For Each token As String In parts(1).Split(","c, StringSplitOptions.RemoveEmptyEntries)
                        Dim trimmedPair As String = token.Trim()
                        If Not String.IsNullOrEmpty(trimmedPair) Then
                            data.UnlockedPairIds.Add(GameKeys.FindPairById(trimmedPair).Id)
                        End If
                    Next
                    data.UnlockedPairIds.Add("chaldea")
                    Continue For
                ElseIf key = "UnlockedStages" Then
                    For Each token As String In parts(1).Split(","c, StringSplitOptions.RemoveEmptyEntries)
                        Dim trimmedStage As String = token.Trim().ToLowerInvariant()
                        If Not String.IsNullOrEmpty(trimmedStage) Then
                            data.UnlockedStageIds.Add(trimmedStage)
                        End If
                    Next
                    data.UnlockedStageIds.Add("lb1")
                    Continue For
                ElseIf key = "ClearedStages" Then
                    For Each token As String In parts(1).Split(","c, StringSplitOptions.RemoveEmptyEntries)
                        Dim trimmedCleared As String = token.Trim().ToLowerInvariant()
                        If Not String.IsNullOrEmpty(trimmedCleared) Then
                            data.ClearedStageIds.Add(trimmedCleared)
                        End If
                    Next
                    Continue For
                ElseIf key = "ClaimedMissions" Then
                    For Each token As String In parts(1).Split(","c, StringSplitOptions.RemoveEmptyEntries)
                        Dim trimmedId As String = token.Trim()
                        If Not String.IsNullOrEmpty(trimmedId) Then
                            data.ClaimedMissionIds.Add(trimmedId)
                        End If
                    Next
                    Continue For
                ElseIf key = "Codex" Then
                    For Each entry As String In parts(1).Split(","c, StringSplitOptions.RemoveEmptyEntries)
                        Dim entryParts As String() = entry.Split(":"c, 2)
                        Dim originKey As String = entryParts(0).Trim()
                        If String.IsNullOrEmpty(originKey) OrElse AssetManager.IsMasterCharacterId(originKey) Then
                            Continue For
                        End If
                        Dim originCount As Integer = 1
                        If entryParts.Length = 2 Then
                            Dim parsedCnt As Integer = 1
                            If Integer.TryParse(entryParts(1).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, parsedCnt) Then
                                originCount = Math.Max(1, parsedCnt)
                            End If
                        End If
                        data.DiscoveredOrigins(originKey) = originCount
                    Next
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
                        If value <= 0 Then
                            data.HighestLevelCleared = 0
                        ElseIf value < 10 Then
                            data.HighestLevelCleared = value * 10
                        Else
                            data.HighestLevelCleared = Math.Clamp(((value + 5) \ 10) * 10, 10, 120)
                        End If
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
                    Case "TotalKillsLifetime"
                        data.TotalKillsLifetime = Math.Max(0, value)
                    Case "TotalBossesDefeated"
                        data.TotalBossesDefeated = Math.Max(0, value)
                    Case "TotalNpActivations"
                        data.TotalNpActivations = Math.Max(0, value)
                    Case "TotalEvolutionsUnlocked"
                        data.TotalEvolutionsUnlocked = Math.Max(0, value)
                    Case "TotalChestsOpened"
                        data.TotalChestsOpened = Math.Max(0, value)
                    Case "BestEndlessSeconds"
                        data.BestEndlessSeconds = Math.Max(0, value)
                    Case "BgmVolume"
                        data.BgmVolume = Math.Clamp(value, 0, 100)
                    Case "SfxVolume"
                        data.SfxVolume = Math.Clamp(value, 0, 100)
                    Case "AudioMuted"
                        data.AudioMuted = (value <> 0)
                    Case "BgmMuted"
                        data.BgmMuted = (value <> 0)
                    Case "SfxMuted"
                        data.SfxMuted = (value <> 0)
                End Select
            Next
            If data.TotalKillsLifetime < data.BestKills Then
                data.TotalKillsLifetime = data.BestKills
            End If
            data.UnlockedPairIds.Add("chaldea")
            data.UnlockedStageIds.Add("lb1")
            Dim selSpec As MasterServantPairSpec = GameKeys.FindPairById(data.SelectedPairId)
            If Not IsPairUnlocked(data, selSpec) Then
                data.SelectedPairId = "chaldea"
            End If
        outData = data
        Return True
    End Function

    Public Function LoadHighScore() As HighScoreData
        Dim loaded As HighScoreData = Nothing
        Try
            If TryLoadScoreFromFile(HighScoreFilePath, loaded) AndAlso loaded IsNot Nothing Then
                Return loaded
            End If
        Catch
        End Try
        Try
            If TryLoadScoreFromFile(BackupFilePath, loaded) AndAlso loaded IsNot Nothing Then
                Return loaded
            End If
        Catch
        End Try
        Return New HighScoreData()
    End Function

    Public Sub SaveHighScore(data As HighScoreData)
        Try
            data.UnlockedPairIds.Add("chaldea")
            data.UnlockedStageIds.Add("lb1")
            Dim claimedList As New List(Of String)(data.ClaimedMissionIds)
            claimedList.Sort(StringComparer.OrdinalIgnoreCase)

            Dim pairList As New List(Of String)(data.UnlockedPairIds)
            pairList.Sort(StringComparer.OrdinalIgnoreCase)

            Dim unlockedStageList As New List(Of String)(data.UnlockedStageIds)
            unlockedStageList.Sort(StringComparer.OrdinalIgnoreCase)

            Dim clearedStageList As New List(Of String)(data.ClearedStageIds)
            clearedStageList.Sort(StringComparer.OrdinalIgnoreCase)

            Dim codexKeys As New List(Of String)(data.DiscoveredOrigins.Keys)
            codexKeys.Sort(StringComparer.OrdinalIgnoreCase)
            Dim codexPairs As New List(Of String)(codexKeys.Count)
            For Each ck As String In codexKeys
                codexPairs.Add(String.Format(CultureInfo.InvariantCulture, "{0}:{1}", ck, Math.Max(1, data.DiscoveredOrigins(ck))))
            Next

            Dim historyTokens As New List(Of String)(data.RecentRuns.Count)
            For Each runEntry As RunHistoryEntry In data.RecentRuns
                Dim safeTs As String = runEntry.TimestampText.Replace("|"c, "/"c).Replace("~"c, "-"c)
                Dim safePair As String = runEntry.PairName.Replace("|"c, "/"c).Replace("~"c, "-"c)
                Dim safeMode As String = runEntry.ModeTag.Replace("|"c, "/"c).Replace("~"c, "-"c)
                Dim safeStage As String = runEntry.StageCode.Replace("|"c, "/"c).Replace("~"c, "-"c)
                historyTokens.Add(String.Format(CultureInfo.InvariantCulture, "{0}~{1}~{2}~{3}~{4}~{5}~{6}~{7}",
                    safeTs, safePair, safeMode, safeStage,
                    Math.Max(0, runEntry.DurationSeconds), Math.Max(0, runEntry.Kills),
                    Math.Max(0, runEntry.Evolutions), If(runEntry.Victory, 1, 0)))
            Next

            Dim lines As New List(Of String) From {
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
                String.Format(CultureInfo.InvariantCulture, "Language={0}", If(String.Equals(data.Language, "ID", StringComparison.OrdinalIgnoreCase), "ID", "EN")),
                String.Format(CultureInfo.InvariantCulture, "MasterGender={0}", If(String.Equals(data.MasterGender, "Male", StringComparison.OrdinalIgnoreCase), "Male", "Female")),
                String.Format(CultureInfo.InvariantCulture, "SelectedPairId={0}", GameKeys.FindPairById(data.SelectedPairId).Id),
                String.Format(CultureInfo.InvariantCulture, "AimMode={0}", If(String.Equals(data.AimMode, "CURSOR", StringComparison.OrdinalIgnoreCase), "CURSOR", "AUTO")),
                "UnlockedPairs=" & String.Join(",", pairList),
                "UnlockedStages=" & String.Join(",", unlockedStageList),
                "ClearedStages=" & String.Join(",", clearedStageList),
                String.Format(CultureInfo.InvariantCulture, "TotalKillsLifetime={0}", data.TotalKillsLifetime),
                String.Format(CultureInfo.InvariantCulture, "TotalBossesDefeated={0}", data.TotalBossesDefeated),
                String.Format(CultureInfo.InvariantCulture, "TotalNpActivations={0}", data.TotalNpActivations),
                String.Format(CultureInfo.InvariantCulture, "TotalEvolutionsUnlocked={0}", data.TotalEvolutionsUnlocked),
                String.Format(CultureInfo.InvariantCulture, "TotalChestsOpened={0}", data.TotalChestsOpened),
                String.Format(CultureInfo.InvariantCulture, "BestEndlessSeconds={0}", data.BestEndlessSeconds),
                String.Format(CultureInfo.InvariantCulture, "BgmVolume={0}", Math.Clamp(data.BgmVolume, 0, 100)),
                String.Format(CultureInfo.InvariantCulture, "SfxVolume={0}", Math.Clamp(data.SfxVolume, 0, 100)),
                String.Format(CultureInfo.InvariantCulture, "AudioMuted={0}", If(data.AudioMuted, 1, 0)),
                String.Format(CultureInfo.InvariantCulture, "BgmMuted={0}", If(data.BgmMuted, 1, 0)),
                String.Format(CultureInfo.InvariantCulture, "SfxMuted={0}", If(data.SfxMuted, 1, 0)),
                "RunHistory=" & String.Join("|", historyTokens),
                "ClaimedMissions=" & String.Join(",", claimedList),
                "Codex=" & String.Join(",", codexPairs)
            }
            File.WriteAllLines(TempFilePath, lines)
            If File.Exists(HighScoreFilePath) Then
                File.Copy(HighScoreFilePath, BackupFilePath, True)
            End If
            File.Move(TempFilePath, HighScoreFilePath, True)
        Catch
            ' Ignore non-fatal disk write failures
        End Try
    End Sub

    Public Sub RecordRunHistory(data As HighScoreData, pairName As String, isEndless As Boolean, stageCode As String, durationSeconds As Single, kills As Integer, evolutions As Integer, victory As Boolean)
        If data Is Nothing Then
            Return
        End If
        Dim entry As New RunHistoryEntry() With {
            .TimestampText = DateTime.Now.ToString("MM/dd HH:mm", CultureInfo.InvariantCulture),
            .PairName = If(String.IsNullOrWhiteSpace(pairName), "Chaldea", pairName.Trim()),
            .ModeTag = If(isEndless, "END", "LB"),
            .StageCode = If(String.IsNullOrWhiteSpace(stageCode), "LB1", stageCode.Trim()),
            .DurationSeconds = Math.Max(0, CInt(Math.Floor(durationSeconds))),
            .Kills = Math.Max(0, kills),
            .Evolutions = Math.Max(0, evolutions),
            .Victory = victory
        }
        data.RecentRuns.Insert(0, entry)
        While data.RecentRuns.Count > 8
            data.RecentRuns.RemoveAt(data.RecentRuns.Count - 1)
        End While
        SaveHighScore(data)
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

    Public Function AwardRunQP(data As HighScoreData, score As Integer, kills As Integer, elapsedSeconds As Single, victory As Boolean, Optional qpMultiplier As Single = 1.0F) As Integer
        Dim baseQp As Integer = Math.Max(15, (score \ 35) + (kills * 2) + CInt(Math.Floor(elapsedSeconds / 15.0F)) * 5)
        If victory Then
            baseQp += 180
        End If
        Dim qp As Integer = Math.Max(15, CInt(Math.Round(CSng(baseQp) * Math.Max(1.0F, qpMultiplier))))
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

    Public Function GetMissionProgress(data As HighScoreData, spec As MissionSpec) As Integer
        If data Is Nothing OrElse spec Is Nothing Then
            Return 0
        End If
        Select Case spec.StatKey
            Case "kills" : Return data.TotalKillsLifetime
            Case "bosses" : Return data.TotalBossesDefeated
            Case "np" : Return data.TotalNpActivations
            Case "evos" : Return data.TotalEvolutionsUnlocked
            Case "chests" : Return data.TotalChestsOpened
            Case "level" : Return data.HighestLevelCleared
            Case "endless" : Return data.BestEndlessSeconds
            Case "codex" : Return data.DiscoveredOrigins.Count
            Case Else : Return 0
        End Select
    End Function

    Public Function IsMissionCompleted(data As HighScoreData, spec As MissionSpec) As Boolean
        If data Is Nothing OrElse spec Is Nothing Then
            Return False
        End If
        Return GetMissionProgress(data, spec) >= spec.TargetValue
    End Function

    Public Function IsMissionClaimed(data As HighScoreData, spec As MissionSpec) As Boolean
        If data Is Nothing OrElse spec Is Nothing Then
            Return False
        End If
        Return data.ClaimedMissionIds.Contains(spec.Id)
    End Function

    Public Function IsMissionClaimable(data As HighScoreData, spec As MissionSpec) As Boolean
        Return IsMissionCompleted(data, spec) AndAlso Not IsMissionClaimed(data, spec)
    End Function

    Public Function GetClaimableMissionCount(data As HighScoreData) As Integer
        If data Is Nothing Then
            Return 0
        End If
        Dim count As Integer = 0
        For Each spec As MissionSpec In GameKeys.AllMissions
            If IsMissionClaimable(data, spec) Then
                count += 1
            End If
        Next
        Return count
    End Function

    Public Function GetTotalClaimableMissionQP(data As HighScoreData) As Integer
        If data Is Nothing Then
            Return 0
        End If
        Dim total As Integer = 0
        For Each spec As MissionSpec In GameKeys.AllMissions
            If IsMissionClaimable(data, spec) Then
                total += spec.RewardQP
            End If
        Next
        Return total
    End Function

    Public Function TryClaimMission(data As HighScoreData, spec As MissionSpec) As Integer
        If Not IsMissionClaimable(data, spec) Then
            Return 0
        End If
        data.ClaimedMissionIds.Add(spec.Id)
        data.TotalQP += spec.RewardQP
        SaveHighScore(data)
        Return spec.RewardQP
    End Function

    Public Function ClaimAllMissions(data As HighScoreData) As Integer
        If data Is Nothing Then
            Return 0
        End If
        Dim totalReward As Integer = 0
        For Each spec As MissionSpec In GameKeys.AllMissions
            If IsMissionClaimable(data, spec) Then
                data.ClaimedMissionIds.Add(spec.Id)
                data.TotalQP += spec.RewardQP
                totalReward += spec.RewardQP
            End If
        Next
        If totalReward > 0 Then
            SaveHighScore(data)
        End If
        Return totalReward
    End Function

    Public Function RecordDiscoveredOrigin(data As HighScoreData, originId As String) As Boolean
        If data Is Nothing OrElse String.IsNullOrWhiteSpace(originId) Then
            Return False
        End If
        Dim existingCount As Integer = 0
        If data.DiscoveredOrigins.TryGetValue(originId, existingCount) Then
            data.DiscoveredOrigins(originId) = existingCount + 1
            Return False
        End If
        data.DiscoveredOrigins(originId) = 1
        Return True
    End Function

    Public Function EnsureOriginDiscovered(data As HighScoreData, originId As String) As Boolean
        If data Is Nothing OrElse String.IsNullOrWhiteSpace(originId) OrElse AssetManager.IsMasterCharacterId(originId) Then
            Return False
        End If
        If data.DiscoveredOrigins.ContainsKey(originId) Then
            Return False
        End If
        data.DiscoveredOrigins(originId) = 1
        Return True
    End Function

    Public Function IsPairMilestoneMet(data As HighScoreData, pair As MasterServantPairSpec) As Boolean
        If data Is Nothing OrElse pair Is Nothing Then
            Return False
        End If
        Select Case pair.UnlockConditionKey
            Case "default" : Return True
            Case "clear_lb1" : Return data.ClearedStageIds.Contains("lb1")
            Case "clear_lb2" : Return data.ClearedStageIds.Contains("lb2")
            Case "clear_lb3" : Return data.ClearedStageIds.Contains("lb3")
            Case "clear_lb4" : Return data.ClearedStageIds.Contains("lb4")
            Case "clear_lb5" : Return data.ClearedStageIds.Contains("lb5")
            Case "clear_lb6" : Return data.ClearedStageIds.Contains("lb6")
            Case "clear_lb7" : Return data.ClearedStageIds.Contains("lb7")
            Case "stage_1" : Return data.HighestLevelCleared >= 10
            Case "stage_2" : Return data.HighestLevelCleared >= 20
            Case "stage_3" : Return data.HighestLevelCleared >= 30
            Case "stage_4" : Return data.HighestLevelCleared >= 40
            Case "stage_5" : Return data.HighestLevelCleared >= 50
            Case "bosses_10" : Return data.TotalBossesDefeated >= 10
            Case "endless_300" : Return data.BestEndlessSeconds >= 300
            Case Else : Return False
        End Select
    End Function

    Public Function IsPairUnlocked(data As HighScoreData, pair As MasterServantPairSpec) As Boolean
        If pair Is Nothing Then
            Return False
        End If
        If String.Equals(pair.Id, "chaldea", StringComparison.OrdinalIgnoreCase) Then
            Return True
        End If
        If data Is Nothing Then
            Return False
        End If
        Return data.UnlockedPairIds.Contains(pair.Id) OrElse IsPairMilestoneMet(data, pair)
    End Function

    Public Function SyncMilestonePairUnlocks(data As HighScoreData) As List(Of MasterServantPairSpec)
        Dim newlyUnlocked As New List(Of MasterServantPairSpec)()
        If data Is Nothing Then
            Return newlyUnlocked
        End If
        data.UnlockedPairIds.Add("chaldea")
        Dim changed As Boolean = False
        For Each pair As MasterServantPairSpec In GameKeys.AllMasterServantPairs
            If Not data.UnlockedPairIds.Contains(pair.Id) AndAlso IsPairMilestoneMet(data, pair) Then
                data.UnlockedPairIds.Add(pair.Id)
                newlyUnlocked.Add(pair)
                changed = True
            End If
        Next
        If changed Then
            SaveHighScore(data)
        End If
        Return newlyUnlocked
    End Function

    Public Function TryBuyPairUnlock(data As HighScoreData, pair As MasterServantPairSpec) As Boolean
        If data Is Nothing OrElse pair Is Nothing Then
            Return False
        End If
        If IsPairUnlocked(data, pair) Then
            Return False
        End If
        If data.TotalQP < pair.UnlockCostQP Then
            Return False
        End If
        data.TotalQP -= pair.UnlockCostQP
        data.UnlockedPairIds.Add(pair.Id)
        SaveHighScore(data)
        Return True
    End Function

    Public Function GetUnlockedPairCount(data As HighScoreData) As Integer
        Dim count As Integer = 0
        For Each pair As MasterServantPairSpec In GameKeys.AllMasterServantPairs
            If IsPairUnlocked(data, pair) Then
                count += 1
            End If
        Next
        Return count
    End Function

    Public Function IsStageCleared(data As HighScoreData, stageId As String) As Boolean
        If data Is Nothing OrElse String.IsNullOrWhiteSpace(stageId) Then
            Return False
        End If
        Return data.ClearedStageIds.Contains(stageId)
    End Function

    Public Function IsStageUnlocked(data As HighScoreData, stage As StageTheme) As Boolean
        If stage Is Nothing Then
            Return False
        End If
        If stage.LostbeltNumber <= 1 Then
            Return True
        End If
        If data Is Nothing Then
            Return False
        End If
        If data.UnlockedStageIds.Contains(stage.Id) Then
            Return True
        End If
        Dim prevStageIdx As Integer = stage.LostbeltNumber - 2
        If prevStageIdx >= 0 AndAlso prevStageIdx < GameKeys.AllStages.Length Then
            Return data.ClearedStageIds.Contains(GameKeys.AllStages(prevStageIdx).Id)
        End If
        Return False
    End Function

    Public Function GetClearedLostbeltCount(data As HighScoreData) As Integer
        If data Is Nothing Then
            Return 0
        End If
        Dim count As Integer = 0
        For Each st As StageTheme In GameKeys.AllStages
            If data.ClearedStageIds.Contains(st.Id) Then
                count += 1
            End If
        Next
        Return count
    End Function

    Public Function TryBuyStageUnlock(data As HighScoreData, stage As StageTheme) As Boolean
        If data Is Nothing OrElse stage Is Nothing Then
            Return False
        End If
        If IsStageUnlocked(data, stage) Then
            Return False
        End If
        If data.TotalQP < stage.UnlockCostQP Then
            Return False
        End If
        data.TotalQP -= stage.UnlockCostQP
        data.UnlockedStageIds.Add(stage.Id)
        SaveHighScore(data)
        Return True
    End Function

    Public Function RecordLostbeltClear(data As HighScoreData, stage As StageTheme) As (NextStageName As String, UnlockedPair As MasterServantPairSpec)
        If data Is Nothing OrElse stage Is Nothing Then
            Return (String.Empty, Nothing)
        End If

        data.ClearedStageIds.Add(stage.Id)
        data.UnlockedStageIds.Add(stage.Id)

        Dim nextStageMsg As String = String.Empty
        Dim nextIdx As Integer = stage.LostbeltNumber
        If nextIdx >= 0 AndAlso nextIdx < GameKeys.AllStages.Length Then
            Dim nextStage As StageTheme = GameKeys.AllStages(nextIdx)
            If Not data.UnlockedStageIds.Contains(nextStage.Id) Then
                data.UnlockedStageIds.Add(nextStage.Id)
                nextStageMsg = String.Format(CultureInfo.InvariantCulture, "{0}: {1}", nextStage.ChapterCode, nextStage.Name)
            End If
        End If

        Dim unlockedPair As MasterServantPairSpec = Nothing
        If Not String.IsNullOrWhiteSpace(stage.RewardPairId) Then
            Dim rewardPair As MasterServantPairSpec = GameKeys.FindPairById(stage.RewardPairId)
            If rewardPair IsNot Nothing AndAlso Not data.UnlockedPairIds.Contains(rewardPair.Id) Then
                data.UnlockedPairIds.Add(rewardPair.Id)
                unlockedPair = rewardPair
            End If
        End If

        SaveHighScore(data)
        Return (nextStageMsg, unlockedPair)
    End Function
End Module

