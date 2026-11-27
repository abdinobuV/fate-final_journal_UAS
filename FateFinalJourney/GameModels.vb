Option Strict On
Option Explicit On

Public Enum GameState
    MainMenu
    PlayerSelect
    Shop
    Playing
    Paused
    LevelUp
    ChestReward
    GameOver
    Victory
End Enum

Public Enum EnemyKind
    Normal
    Fast
    Tank
    Ranged
    Boss
End Enum

Public Enum CrateKind
    QuartzCrystal
    SupplyCrate
End Enum

Public Enum UpgradeKind
    Weapon
    Passive
    Evolution
    Consumable
End Enum

Public Enum ProjectileKind
    SlashArc
    VictoryBeam
    PartnerBolt
    VolleyBolt
    HomingSpear
    CrimsonPiercer
    NovaRing
End Enum

Public Enum ParticleShape
    Circle
    Star
    Smoke
End Enum

Public Enum PickupKind
    SuperMagnet
    MiniChest
    BossChest
End Enum

Public Enum BossAttackPhase
    None
    Telegraphing
    Executing
End Enum

Public Enum PlayMode
    LevelMode
    EndlessMode
End Enum

Public Enum ServantClassKind
    Saber
    Archer
    Lancer
    Caster
    Berserker
End Enum

Public Class ServantClassSpec
    Public Property Kind As ServantClassKind
    Public Property Name As String = String.Empty
    Public Property ShortCode As String = String.Empty
    Public Property Title As String = String.Empty
    Public Property PassiveSummary As String = String.Empty
    Public Property AccentColor As Color = Color.Gold
    Public Property MaxHpBonus As Integer = 0
    Public Property DamageBonus As Single = 0.0F
    Public Property SpeedBonus As Single = 0.0F
    Public Property CooldownBonus As Single = 0.0F
    Public Property AreaBonus As Single = 0.0F
    Public Property CritChance As Single = 0.0F
    Public Property DashCooldownMult As Single = 1.0F
    Public Property NpGainMult As Single = 1.0F
    Public Property MagnetBonus As Single = 0.0F
End Class

Public Class StarterPreset
    Public Property Title As String
    Public Property PrimaryWeaponKey As String
    Public Property Description As String
    Public Property AccentColor As Color
End Class

Public Class StageTheme
    Public Property Id As String
    Public Property Name As String
    Public Property Subtitle As String
    Public Property BaseColor As Color
    Public Property TileColor As Color
    Public Property GridMinorColor As Color
    Public Property GridMajorColor As Color
    Public Property AccentColor As Color
    Public Property DecorColor As Color
    Public Property BorderColor As Color
    Public Property IsLightTheme As Boolean = False
End Class

Public Class WorldLandmark
    Public Property X As Single
    Public Property Y As Single
    Public Property Radius As Single
    Public Property VariantIndex As Integer
End Class

Public Class EvolutionRecipe
    Public Property WeaponKey As String
    Public Property PassiveKey As String
    Public Property EvolutionKey As String
    Public Property Description As String
    Public Property ShortCode As String
    Public Property AccentColor As Color
End Class

Public Class MetaUpgradeSpec
    Public Property Id As String = String.Empty
    Public Property Name As String = String.Empty
    Public Property ShortCode As String = String.Empty
    Public Property MaxLevel As Integer = 5
    Public Property BaseCost As Integer = 150
    Public Property CostStep As Integer = 150
    Public Property EffectPerLevel As String = String.Empty
    Public Property AccentColor As Color = Color.Gold
End Class

Public Module GameKeys
    Public Const WeaponExcalibur As String = "Excalibur Slash"
    Public Const WeaponManaOrb As String = "Mana Orb"
    Public Const WeaponPartnerBarrage As String = "Partner Barrage"
    Public Const WeaponCommandNova As String = "Command Nova"
    Public Const WeaponHomingSpear As String = "Homing Spear"

    Public Const PassiveAttackCrest As String = "Attack Crest"
    Public Const PassiveAgilityBoots As String = "Agility Boots"
    Public Const PassiveHasteRune As String = "Haste Rune"
    Public Const PassiveAreaTome As String = "Area Tome"
    Public Const PassiveQuartzMagnet As String = "Quartz Magnet"

    Public Const EvoVictoryBeam As String = "Victory Beam"
    Public Const EvoCelestialRing As String = "Celestial Ring"
    Public Const EvoUnlimitedVolley As String = "Unlimited Volley"
    Public Const EvoGrandSingularity As String = "Grand Singularity"
    Public Const EvoCrimsonPiercer As String = "Crimson Piercer"

    Public Const ConsumableGoldenApple As String = "Golden Apple"

    Public ReadOnly AllWeapons As String() = {
        WeaponExcalibur,
        WeaponManaOrb,
        WeaponPartnerBarrage,
        WeaponCommandNova,
        WeaponHomingSpear
    }

    Public ReadOnly AllPassives As String() = {
        PassiveAttackCrest,
        PassiveAgilityBoots,
        PassiveHasteRune,
        PassiveAreaTome,
        PassiveQuartzMagnet
    }

    Public ReadOnly StarterPresets As StarterPreset() = {
        New StarterPreset() With {
            .Title = "Saber Vanguard",
            .PrimaryWeaponKey = WeaponExcalibur,
            .Description = "Excalibur Slash + Partner Barrage. Strong close-range crescent slashes.",
            .AccentColor = Color.FromArgb(245, 205, 78)
        },
        New StarterPreset() With {
            .Title = "Astral Guardian",
            .PrimaryWeaponKey = WeaponManaOrb,
            .Description = "Mana Orb + Partner Barrage. Orbiting energy orbs protect your flank.",
            .AccentColor = Color.FromArgb(95, 205, 255)
        },
        New StarterPreset() With {
            .Title = "Crimson Hunter",
            .PrimaryWeaponKey = WeaponHomingSpear,
            .Description = "Homing Spear + Partner Barrage. Auto-seeking long-range spears.",
            .AccentColor = Color.FromArgb(245, 82, 102)
        }
    }

    Public ReadOnly AllServantClasses As ServantClassSpec() = {
        New ServantClassSpec() With {
            .Kind = ServantClassKind.Saber,
            .Name = "Saber",
            .ShortCode = "SAB",
            .Title = "Knight of the Sword",
            .PassiveSummary = "+25 HP • +15% Area • +10% ATK",
            .AccentColor = Color.FromArgb(88, 178, 255),
            .MaxHpBonus = 25,
            .DamageBonus = 0.10F,
            .AreaBonus = 0.15F
        },
        New ServantClassSpec() With {
            .Kind = ServantClassKind.Archer,
            .Name = "Archer",
            .ShortCode = "ARC",
            .Title = "Bow of Independent Action",
            .PassiveSummary = "+25% Crit (1.75x) • -10% CD",
            .AccentColor = Color.FromArgb(245, 98, 92),
            .CritChance = 0.25F,
            .CooldownBonus = -0.10F
        },
        New ServantClassSpec() With {
            .Kind = ServantClassKind.Lancer,
            .Name = "Lancer",
            .ShortCode = "LAN",
            .Title = "Spear of Flash Step",
            .PassiveSummary = "+18% Speed • -30% Dash CD",
            .AccentColor = Color.FromArgb(72, 222, 185),
            .SpeedBonus = 0.18F,
            .DashCooldownMult = 0.70F,
            .DamageBonus = 0.10F
        },
        New ServantClassSpec() With {
            .Kind = ServantClassKind.Caster,
            .Name = "Caster",
            .ShortCode = "CAS",
            .Title = "Magus of Chaldea",
            .PassiveSummary = "+45% NP • -18% CD • +35 Mag",
            .AccentColor = Color.FromArgb(196, 132, 255),
            .NpGainMult = 1.45F,
            .CooldownBonus = -0.18F,
            .MagnetBonus = 35.0F
        },
        New ServantClassSpec() With {
            .Kind = ServantClassKind.Berserker,
            .Name = "Berserker",
            .ShortCode = "BER",
            .Title = "Madness Enhancement",
            .PassiveSummary = "+40% ATK • +10% Speed • -20 HP",
            .AccentColor = Color.FromArgb(255, 76, 112),
            .DamageBonus = 0.40F,
            .SpeedBonus = 0.10F,
            .MaxHpBonus = -20
        }
    }

    Public ReadOnly AllMetaUpgrades As MetaUpgradeSpec() = {
        New MetaUpgradeSpec() With {
            .Id = "hp",
            .Name = "Max HP Up",
            .ShortCode = "HP+",
            .MaxLevel = 5,
            .BaseCost = 150,
            .CostStep = 150,
            .EffectPerLevel = "+15 Max HP per level",
            .AccentColor = Color.FromArgb(95, 228, 145)
        },
        New MetaUpgradeSpec() With {
            .Id = "atk",
            .Name = "Base Attack Up",
            .ShortCode = "ATK+",
            .MaxLevel = 5,
            .BaseCost = 180,
            .CostStep = 180,
            .EffectPerLevel = "+8% All Damage per level",
            .AccentColor = Color.FromArgb(255, 115, 95)
        },
        New MetaUpgradeSpec() With {
            .Id = "spd",
            .Name = "Agility Up",
            .ShortCode = "SPD+",
            .MaxLevel = 5,
            .BaseCost = 150,
            .CostStep = 150,
            .EffectPerLevel = "+6% Move Speed per level",
            .AccentColor = Color.FromArgb(100, 225, 255)
        },
        New MetaUpgradeSpec() With {
            .Id = "np",
            .Name = "NP Charge Up",
            .ShortCode = "NP+",
            .MaxLevel = 5,
            .BaseCost = 200,
            .CostStep = 200,
            .EffectPerLevel = "+12% NP Gain Rate per level",
            .AccentColor = Color.FromArgb(255, 215, 78)
        },
        New MetaUpgradeSpec() With {
            .Id = "mag",
            .Name = "Quartz Magnet",
            .ShortCode = "MAG+",
            .MaxLevel = 5,
            .BaseCost = 140,
            .CostStep = 140,
            .EffectPerLevel = "+20px Pickup Radius per level",
            .AccentColor = Color.FromArgb(196, 138, 255)
        },
        New MetaUpgradeSpec() With {
            .Id = "guts",
            .Name = "Extra Guts",
            .ShortCode = "GUTS",
            .MaxLevel = 2,
            .BaseCost = 450,
            .CostStep = 650,
            .EffectPerLevel = "+1 Extra Guts Revive per run",
            .AccentColor = Color.FromArgb(255, 180, 72)
        }
    }

    Public ReadOnly AllStages As StageTheme() = {
        New StageTheme() With {
            .Id = "chaldea",
            .Name = "Chaldea Snow",
            .Subtitle = "Bright Chaldea snowfield with ice crystals",
            .BaseColor = Color.FromArgb(228, 238, 248),
            .TileColor = Color.FromArgb(216, 230, 244),
            .GridMinorColor = Color.FromArgb(196, 214, 234),
            .GridMajorColor = Color.FromArgb(164, 192, 224),
            .AccentColor = Color.FromArgb(65, 160, 240),
            .DecorColor = Color.FromArgb(148, 184, 222),
            .BorderColor = Color.FromArgb(105, 175, 240),
            .IsLightTheme = True
        },
        New StageTheme() With {
            .Id = "fuyuki",
            .Name = "Fuyuki Night",
            .Subtitle = "Night city district & blue magic circles",
            .BaseColor = Color.FromArgb(18, 22, 34),
            .TileColor = Color.FromArgb(24, 29, 45),
            .GridMinorColor = Color.FromArgb(32, 38, 58),
            .GridMajorColor = Color.FromArgb(52, 62, 92),
            .AccentColor = Color.FromArgb(95, 200, 255),
            .DecorColor = Color.FromArgb(72, 130, 195),
            .BorderColor = Color.FromArgb(95, 185, 255)
        },
        New StageTheme() With {
            .Id = "avalon",
            .Name = "Avalon Meadow",
            .Subtitle = "Eternal meadow & luminous petals",
            .BaseColor = Color.FromArgb(16, 32, 28),
            .TileColor = Color.FromArgb(22, 42, 36),
            .GridMinorColor = Color.FromArgb(28, 52, 44),
            .GridMajorColor = Color.FromArgb(44, 78, 66),
            .AccentColor = Color.FromArgb(115, 235, 175),
            .DecorColor = Color.FromArgb(255, 210, 150),
            .BorderColor = Color.FromArgb(120, 235, 175)
        },
        New StageTheme() With {
            .Id = "babylon",
            .Name = "Babylon Citadel",
            .Subtitle = "Golden stone courtyard & sun seals",
            .BaseColor = Color.FromArgb(34, 24, 20),
            .TileColor = Color.FromArgb(45, 32, 26),
            .GridMinorColor = Color.FromArgb(58, 42, 33),
            .GridMajorColor = Color.FromArgb(92, 68, 46),
            .AccentColor = Color.FromArgb(255, 205, 82),
            .DecorColor = Color.FromArgb(230, 165, 70),
            .BorderColor = Color.FromArgb(255, 205, 82)
        },
        New StageTheme() With {
            .Id = "singularity",
            .Name = "Singularity Void",
            .Subtitle = "Purple astral rift & leyline stars",
            .BaseColor = Color.FromArgb(22, 14, 34),
            .TileColor = Color.FromArgb(30, 19, 46),
            .GridMinorColor = Color.FromArgb(42, 26, 64),
            .GridMajorColor = Color.FromArgb(72, 44, 106),
            .AccentColor = Color.FromArgb(220, 130, 255),
            .DecorColor = Color.FromArgb(255, 110, 175),
            .BorderColor = Color.FromArgb(220, 130, 255)
        }
    }

    Public Function GetPresetDescription(preset As StarterPreset, isIndonesian As Boolean) As String
        If Not isIndonesian Then
            Return preset.Description
        End If
        Select Case preset.PrimaryWeaponKey
            Case WeaponExcalibur
                Return "Excalibur Slash + Partner Barrage. Kuat untuk tebasan jarak dekat."
            Case WeaponManaOrb
                Return "Mana Orb + Partner Barrage. Bola energi berputar melindungi badan."
            Case WeaponHomingSpear
                Return "Homing Spear + Partner Barrage. Tombak pelacak otomatis jarak jauh."
            Case Else
                Return preset.Description
        End Select
    End Function

    Public Function GetStageSubtitle(stage As StageTheme, isIndonesian As Boolean) As String
        If Not isIndonesian Then
            Return stage.Subtitle
        End If
        Select Case stage.Id
            Case "chaldea" : Return "Padang salju terang Chaldea dengan kristal es"
            Case "fuyuki" : Return "Distrik kota malam & lingkaran sihir biru"
            Case "avalon" : Return "Padang rumput abadi & kelopak cahaya"
            Case "babylon" : Return "Pelataran batu emas & segel matahari"
            Case "singularity" : Return "Retakan astral ungu & bintang leyline"
            Case Else : Return stage.Subtitle
        End Select
    End Function

    Public Function GetMetaUpgradeName(spec As MetaUpgradeSpec, isIndonesian As Boolean) As String
        If Not isIndonesian Then
            Return spec.Name
        End If
        Select Case spec.Id
            Case "hp" : Return "Tambah Max HP"
            Case "atk" : Return "Serangan Dasar"
            Case "spd" : Return "Kelincahan"
            Case "np" : Return "Pengisian NP"
            Case "mag" : Return "Magnet Quartz"
            Case "guts" : Return "Ekstra Guts"
            Case Else : Return spec.Name
        End Select
    End Function

    Public Function GetMetaUpgradeEffect(spec As MetaUpgradeSpec, isIndonesian As Boolean) As String
        If Not isIndonesian Then
            Return spec.EffectPerLevel
        End If
        Select Case spec.Id
            Case "hp" : Return "+15 Max HP per level"
            Case "atk" : Return "+8% Semua Damage per level"
            Case "spd" : Return "+6% Kecepatan Gerak per level"
            Case "np" : Return "+12% Laju Isi NP per level"
            Case "mag" : Return "+20px Radius Magnet per level"
            Case "guts" : Return "+1 Ekstra Revive Guts per run"
            Case Else : Return spec.EffectPerLevel
        End Select
    End Function

    Public ReadOnly AllEvolutions As EvolutionRecipe() = {
        New EvolutionRecipe() With {
            .WeaponKey = WeaponExcalibur,
            .PassiveKey = PassiveAttackCrest,
            .EvolutionKey = EvoVictoryBeam,
            .ShortCode = "VB",
            .AccentColor = Color.FromArgb(255, 215, 78),
            .Description = "Evolves Excalibur Slash: unleashes a wide radiant golden beam that pierces through entire waves of enemies."
        },
        New EvolutionRecipe() With {
            .WeaponKey = WeaponManaOrb,
            .PassiveKey = PassiveAgilityBoots,
            .EvolutionKey = EvoCelestialRing,
            .ShortCode = "CR",
            .AccentColor = Color.FromArgb(100, 225, 255),
            .Description = "Evolves Mana Orb: permanent high-speed ring of 8 astral orbs with wider orbit radius and heavy impact."
        },
        New EvolutionRecipe() With {
            .WeaponKey = WeaponPartnerBarrage,
            .PassiveKey = PassiveHasteRune,
            .EvolutionKey = EvoUnlimitedVolley,
            .ShortCode = "UV",
            .AccentColor = Color.FromArgb(200, 145, 255),
            .Description = "Evolves Partner Barrage: rapid-fire volley targeting up to 4 enemies simultaneously with piercing astral bolts."
        },
        New EvolutionRecipe() With {
            .WeaponKey = WeaponCommandNova,
            .PassiveKey = PassiveAreaTome,
            .EvolutionKey = EvoGrandSingularity,
            .ShortCode = "GS",
            .AccentColor = Color.FromArgb(255, 130, 88),
            .Description = "Evolves Command Nova: colossal radial shockwave that crushes nearby foes with massive knockback."
        },
        New EvolutionRecipe() With {
            .WeaponKey = WeaponHomingSpear,
            .PassiveKey = PassiveQuartzMagnet,
            .EvolutionKey = EvoCrimsonPiercer,
            .ShortCode = "CP",
            .AccentColor = Color.FromArgb(255, 72, 92),
            .Description = "Evolves Homing Spear: launches blazing crimson lances that pierce multiple foes and prioritize Boss Servants."
        }
    }

    Public Function FindEvolutionForWeapon(weaponKey As String) As EvolutionRecipe
        For Each recipe As EvolutionRecipe In AllEvolutions
            If String.Equals(recipe.WeaponKey, weaponKey, StringComparison.OrdinalIgnoreCase) Then
                Return recipe
            End If
        Next
        Return Nothing
    End Function

    Public Function FindEvolutionForPassive(passiveKey As String) As EvolutionRecipe
        For Each recipe As EvolutionRecipe In AllEvolutions
            If String.Equals(recipe.PassiveKey, passiveKey, StringComparison.OrdinalIgnoreCase) Then
                Return recipe
            End If
        Next
        Return Nothing
    End Function

    Public Function GetItemShortCode(key As String) As String
        Select Case key
            Case WeaponExcalibur : Return "EX"
            Case WeaponManaOrb : Return "MO"
            Case WeaponPartnerBarrage : Return "PB"
            Case WeaponCommandNova : Return "CN"
            Case WeaponHomingSpear : Return "HS"
            Case PassiveAttackCrest : Return "ATK"
            Case PassiveAgilityBoots : Return "AGI"
            Case PassiveHasteRune : Return "CD"
            Case PassiveAreaTome : Return "AOE"
            Case PassiveQuartzMagnet : Return "MAG"
            Case EvoVictoryBeam : Return "VB"
            Case EvoCelestialRing : Return "CR"
            Case EvoUnlimitedVolley : Return "UV"
            Case EvoGrandSingularity : Return "GS"
            Case EvoCrimsonPiercer : Return "CP"
            Case Else : Return "GA"
        End Select
    End Function

    Public Function GetItemColor(key As String) As Color
        Select Case key
            Case WeaponExcalibur, EvoVictoryBeam
                Return Color.FromArgb(245, 205, 78)
            Case WeaponManaOrb, EvoCelestialRing
                Return Color.FromArgb(95, 205, 255)
            Case WeaponPartnerBarrage, EvoUnlimitedVolley
                Return Color.FromArgb(185, 135, 255)
            Case WeaponCommandNova, EvoGrandSingularity
                Return Color.FromArgb(255, 135, 78)
            Case WeaponHomingSpear, EvoCrimsonPiercer
                Return Color.FromArgb(245, 82, 102)
            Case PassiveAttackCrest
                Return Color.FromArgb(238, 102, 92)
            Case PassiveAgilityBoots
                Return Color.FromArgb(95, 220, 155)
            Case PassiveHasteRune
                Return Color.FromArgb(120, 195, 255)
            Case PassiveAreaTome
                Return Color.FromArgb(240, 165, 90)
            Case PassiveQuartzMagnet
                Return Color.FromArgb(190, 130, 250)
            Case Else
                Return Color.FromArgb(255, 215, 95)
        End Select
    End Function

    Public Function GetItemDescription(key As String, nextLevel As Integer) As String
        Select Case key
            Case WeaponExcalibur
                Return If(nextLevel = 1,
                    "Sweeps a crescent golden blade arc toward nearby enemies.",
                    "Increases Excalibur arc damage, size, and slash speed. Lv.5 adds a back slash.")
            Case WeaponManaOrb
                Return If(nextLevel = 1,
                    "Summons rotating astral mana orbs around your Servant.",
                    "Adds another orbiting orb and increases spin speed and damage.")
            Case WeaponPartnerBarrage
                Return If(nextLevel = 1,
                    "Your Partner Servant fires astral bolts at the nearest enemy.",
                    "Fires faster and launches additional bolts per burst.")
            Case WeaponCommandNova
                Return If(nextLevel = 1,
                    "Triggers a periodic Command Seal shockwave around you.",
                    "Expands nova blast radius, damage, and cooldown speed.")
            Case WeaponHomingSpear
                Return If(nextLevel = 1,
                    "Launches seeking spears that curve toward nearby enemies.",
                    "Increases spear damage, firing rate, and extra projectiles.")
            Case PassiveAttackCrest
                Return "+18% Damage to all weapons and Noble Phantasms per level."
            Case PassiveAgilityBoots
                Return "+10% Movement Speed per level."
            Case PassiveHasteRune
                Return "-10% Weapon Cooldown per level."
            Case PassiveAreaTome
                Return "+16% Attack Area / Radius per level."
            Case PassiveQuartzMagnet
                Return "+38px EXP & Heal Orb Magnet Radius per level."
            Case Else
                Return "Restores +30 HP immediately and grants +500 Score."
        End Select
    End Function
End Module

Public Class PlayerEntity
    Public Property X As Single
    Public Property Y As Single
    Public Property Radius As Single = 24.0F
    Public Property HP As Integer = 100
    Public Property MaxHP As Integer = 100
    Public Property BaseSpeed As Single = 260.0F
    Public Property FacingLeft As Boolean = False
    Public Property DashTimer As Single = 0.0F
    Public Property DashCooldown As Single = 0.0F
    Public Property DashDirX As Single = 0.0F
    Public Property DashDirY As Single = 0.0F

    Public Property Level As Integer = 1
    Public Property Exp As Integer = 0
    Public Property ExpToNext As Integer = 18
    Public Property MagnetRadius As Single = 125.0F
    Public Property InvulnTimer As Single = 0.0F
    Public Property AimAngle As Single = 0.0F
    Public Property NpGauge As Single = 0.0F
    Public Property GutsRemaining As Integer = 1
    Public ReadOnly Property GutsAvailable As Boolean
        Get
            Return GutsRemaining > 0
        End Get
    End Property
    Public Property NpCutInTimer As Single = 0.0F
    Public Property NpCutInMax As Single = 1.15F
    Public Property NpTitle As String = "EXCALIBUR: FINAL JOURNEY"

    Public ReadOnly Property Weapons As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
    Public ReadOnly Property Passives As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
    Public ReadOnly Property Evolutions As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
End Class

Public Class DashAfterimage
    Public Property X As Single
    Public Property Y As Single
    Public Property FacingLeft As Boolean
    Public Property Life As Single
    Public Property MaxLife As Single
End Class

Public Class PartnerEntity
    Public Property X As Single
    Public Property Y As Single
    Public Property Radius As Single = 17.0F
    Public Property OrbitAngle As Single = 0.0F
    Public Property OrbitDistance As Single = 66.0F
    Public Property FacingLeft As Boolean = False
    Public Property FireCooldown As Single = 0.0F
    Public Property BobPhase As Single = 0.0F
End Class

Public Class EnemyEntity
    Public Property Id As Integer
    Public Property Kind As EnemyKind
    Public Property X As Single
    Public Property Y As Single
    Public Property Radius As Single = 16.0F
    Public Property HP As Integer = 30
    Public Property MaxHP As Integer = 30
    Public Property Speed As Single = 95.0F
    Public Property ContactDamage As Integer = 10
    Public Property ExpValue As Integer = 6
    Public Property ScoreValue As Integer = 20
    Public Property KnockbackX As Single = 0.0F
    Public Property KnockbackY As Single = 0.0F
    Public Property HitFlashTimer As Single = 0.0F
    Public Property WalkPhase As Single = 0.0F
    Public Property FacingLeft As Boolean = False
    Public Property BossTitle As String = String.Empty
    Public Property SpriteIndex As Integer = -1
    Public Property IsFinalBoss As Boolean = False
    Public Property BossAttackCooldown As Single = 4.2F
    Public Property BossAttackState As BossAttackPhase = BossAttackPhase.None
    Public Property BossAttackTimer As Single = 0.0F
    Public Property BossAttackDuration As Single = 0.8F
    Public Property BossAttackIsDash As Boolean = False
    Public Property BossTargetX As Single = 0.0F
    Public Property BossTargetY As Single = 0.0F
    Public Property BossBlastRadius As Single = 120.0F
    Public Property BossDashDirX As Single = 0.0F
    Public Property BossDashDirY As Single = 0.0F
    Public Property FreezeTimer As Single = 0.0F
    Public Property AttackCooldown As Single = 2.4F
End Class

Public Class ProjectileEntity
    Public Property Kind As ProjectileKind
    Public Property X As Single
    Public Property Y As Single
    Public Property VelX As Single
    Public Property VelY As Single
    Public Property Angle As Single
    Public Property Radius As Single = 10.0F
    Public Property Length As Single = 60.0F
    Public Property Width As Single = 16.0F
    Public Property Damage As Integer = 15
    Public Property PierceLeft As Integer = 1
    Public Property Life As Single = 1.0F
    Public Property MaxLife As Single = 1.0F
    Public Property HomingSpeed As Single = 0.0F
    Public Property PrioritizeBoss As Boolean = False
    Public Property KnockbackForce As Single = 90.0F
    Public Property ColorPrimary As Color = Color.Gold
    Public Property ColorSecondary As Color = Color.White
    Public ReadOnly Property HitEnemyIds As New HashSet(Of Integer)()
End Class

Public Class ExpOrbEntity
    Public Property X As Single
    Public Property Y As Single
    Public Property Value As Integer = 6
    Public Property IsHeal As Boolean = False
    Public Property IsMagnetized As Boolean = False
    Public Property Speed As Single = 360.0F
    Public Property BobPhase As Single = 0.0F
End Class

Public Class UpgradeOption
    Public Property Id As String = String.Empty
    Public Property Title As String = String.Empty
    Public Property Subtitle As String = String.Empty
    Public Property Description As String = String.Empty
    Public Property Kind As UpgradeKind
    Public Property TargetKey As String = String.Empty
    Public Property NextLevel As Integer = 1
    Public Property AccentColor As Color = Color.Gold
    Public Property SynergyHint As String = String.Empty
    Public Property HasSynergyPartner As Boolean = False
    Public Property CardRect As RectangleF = RectangleF.Empty
End Class

Public Class DamageTextEntity
    Public Property X As Single
    Public Property Y As Single
    Public Property VelY As Single = -48.0F
    Public Property Text As String = String.Empty
    Public Property Color As Color = Color.White
    Public Property IsCritOrBig As Boolean = False
    Public Property Life As Single = 0.65F
    Public Property MaxLife As Single = 0.65F
End Class

Public Class ParticleEntity
    Public Property X As Single
    Public Property Y As Single
    Public Property VelX As Single
    Public Property VelY As Single
    Public Property Size As Single = 4.0F
    Public Property Color As Color = Color.White
    Public Property Life As Single = 0.35F
    Public Property MaxLife As Single = 0.35F
    Public Property Shape As ParticleShape = ParticleShape.Circle
End Class

Public Class SpecialPickupEntity
    Public Property Kind As PickupKind
    Public Property X As Single
    Public Property Y As Single
    Public Property BobPhase As Single = 0.0F
    Public Property PulsePhase As Single = 0.0F
End Class

Public Class BossShockwaveEffect
    Public Property X As Single
    Public Property Y As Single
    Public Property MaxRadius As Single = 120.0F
    Public Property Life As Single = 0.36F
    Public Property MaxLife As Single = 0.36F
    Public Property Color As Color = Color.FromArgb(255, 68, 86)
End Class

Public Class FloatingBannerEntity
    Public Property Text As String = String.Empty
    Public Property AccentColor As Color = Color.Gold
    Public Property BgColor As Color = Color.FromArgb(28, 22, 56)
    Public Property Life As Single = 2.0F
    Public Property MaxLife As Single = 2.0F
End Class

Public Class WeatherParticle
    Public Property X As Single
    Public Property Y As Single
    Public Property VelX As Single
    Public Property VelY As Single
    Public Property Size As Single = 3.0F
    Public Property Alpha As Integer = 160
    Public Property Phase As Single = 0.0F
End Class

Public Class EscapePortalEntity
    Public Property IsActive As Boolean = False
    Public Property X As Single
    Public Property Y As Single
    Public Property Radius As Single = 62.0F
    Public Property ChargeProgress As Single = 0.0F
    Public Property AnimPhase As Single = 0.0F
End Class

Public Class ChestRewardItem
    Public Property Title As String = String.Empty
    Public Property Category As String = String.Empty
    Public Property DetailText As String = String.Empty
    Public Property ShortCode As String = String.Empty
    Public Property AccentColor As Color = Color.Gold
    Public Property IsEvolution As Boolean = False
    Public Property IconRect As RectangleF = RectangleF.Empty
End Class

Public Class EnemyProjectileEntity
    Public Property X As Single
    Public Property Y As Single
    Public Property VelX As Single
    Public Property VelY As Single
    Public Property Radius As Single = 7.5F
    Public Property Damage As Integer = 10
    Public Property Life As Single = 3.2F
    Public Property Color As Color = Color.FromArgb(255, 72, 108)
End Class

Public Class DestructibleObjectEntity
    Public Property Id As Integer
    Public Property Kind As CrateKind
    Public Property X As Single
    Public Property Y As Single
    Public Property Radius As Single = 22.0F
    Public Property HP As Integer = 36
    Public Property MaxHP As Integer = 36
    Public Property HitFlashTimer As Single = 0.0F
    Public Property PulsePhase As Single = 0.0F
End Class
