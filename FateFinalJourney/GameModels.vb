Option Strict On
Option Explicit On

Public Enum GameState
    TitleScreen
    MainMenu
    PlayerSelect
    Shop
    Missions
    Profile
    Playing
    Paused
    LevelUp
    ChestReward
    GameOver
    Victory
End Enum

Public Enum PairNpKind
    LordCamelot
    ViyViyViy
    BolverkGram
    ConquerorsWrath
    SudarshanaChakra
    AnimaAnimusphere
    FetchFailnaught
    FirstSunXibalba
End Enum

Public Enum EnemyKind
    Normal
    Fast
    Tank
    Ranged
    Boss
    FouRunner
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
    RailgunBullet
    BoomerangBlade
    GunBullet
    LightningArc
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

Public Enum BossAttackKind
    Dash
    Blast
    Signature
End Enum

Public Enum ArenaHazardKind
    FrostZone
    FlamePillar
    FaeBloom
    GateVolley
    GravityRift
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

Public Class MasterServantPairSpec
    Public Property Id As String = String.Empty
    Public Property FactionTag As String = "CHALDEA"
    Public Property MasterName As String = String.Empty
    Public Property ServantName As String = String.Empty
    Public Property ClassName As String = String.Empty
    Public Property ClassShortCode As String = String.Empty
    Public Property TitleEn As String = String.Empty
    Public Property TitleId As String = String.Empty
    Public Property AccentColor As Color = Color.Gold
    Public Property UsesGenderToggle As Boolean = False
    Public Property MasterFileCandidates As String() = Array.Empty(Of String)()
    Public Property ServantFileCandidates As String() = Array.Empty(Of String)()
    Public Property PrimaryWeaponKey As String = String.Empty
    Public Property SecondaryWeaponKey As String = String.Empty
    Public Property MaxHpBonus As Integer = 0
    Public Property DamageBonus As Single = 0.0F
    Public Property SpeedBonus As Single = 0.0F
    Public Property CooldownBonus As Single = 0.0F
    Public Property AreaBonus As Single = 0.0F
    Public Property CritChance As Single = 0.0F
    Public Property DashCooldownMult As Single = 1.0F
    Public Property NpGainMult As Single = 1.0F
    Public Property MagnetBonus As Single = 0.0F
    Public Property DamageReduction As Single = 0.0F
    Public Property BossDamageBonus As Single = 0.0F
    Public Property ExtraGutsBonus As Integer = 0
    Public Property PassiveSummaryEn As String = String.Empty
    Public Property PassiveSummaryId As String = String.Empty
    Public Property NpKind As PairNpKind = PairNpKind.LordCamelot
    Public Property NpTitle As String = String.Empty
    Public Property NpEffectEn As String = String.Empty
    Public Property NpEffectId As String = String.Empty
    Public Property UnlockCostQP As Integer = 0
    Public Property UnlockConditionKey As String = "default"
    Public Property UnlockDescEn As String = String.Empty
    Public Property UnlockDescId As String = String.Empty
End Class

Public Class StarterPreset
    Public Property Title As String
    Public Property PrimaryWeaponKey As String
    Public Property SecondaryWeaponKey As String = String.Empty
    Public Property Description As String
    Public Property AccentColor As Color
End Class

Public Class StageTheme
    Public Property Id As String
    Public Property LostbeltNumber As Integer = 1
    Public Property ChapterCode As String = "LB1"
    Public Property Name As String
    Public Property Subtitle As String
    Public Property LostbeltKingName As String = String.Empty
    Public Property LostbeltKingTitle As String = String.Empty
    Public Property BossSpriteStem As String = String.Empty
    Public Property UnlockCostQP As Integer = 0
    Public Property RewardPairId As String = String.Empty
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

Public Class MissionSpec
    Public Property Id As String = String.Empty
    Public Property ShortCode As String = String.Empty
    Public Property TitleEn As String = String.Empty
    Public Property TitleId As String = String.Empty
    Public Property DescEn As String = String.Empty
    Public Property DescId As String = String.Empty
    Public Property StatKey As String = String.Empty
    Public Property TargetValue As Integer = 1
    Public Property RewardQP As Integer = 100
    Public Property AccentColor As Color = Color.Gold
End Class

Public Class QuestDifficultyTier
    Public Property Level As Integer = 10
    Public Property RankEn As String = String.Empty
    Public Property RankId As String = String.Empty
    Public Property StarsLabel As String = "★"
    Public Property IsGrailTier As Boolean = False
End Class

Public Module GameKeys
    ' 10 Official Base Weapons
    Public Const WeaponMusashiBlades As String = "Musashi's Dual Blades"
    Public Const WeaponBlackKeys As String = "Black Keys"
    Public Const WeaponMedjed As String = "Medjed-sama"
    Public Const WeaponMiniTarasque As String = "Mini Tarasque"
    Public Const WeaponSakeGourd As String = "Shinpen Kidokushu"
    Public Const WeaponFiveStones As String = "Five Stones"
    Public Const WeaponAgeOfBabylon As String = "Age of Babylon"
    Public Const WeaponExcalibur As String = "Excalibur"
    Public Const WeaponGaeBolg As String = "Gae Bolg"
    Public Const WeaponFireDragonFan As String = "Fire Dragon Fan"

    ' 10 Official Passive Items
    Public Const PassiveBushidoManga As String = "Magical Bushido Musashi"
    Public Const PassiveAssassinMask As String = "Assassin's Mask"
    Public Const PassiveTutangohan As String = "Tutankhamun Rice"
    Public Const PassiveSparrowBounty As String = "Sparrow's Bounty"
    Public Const PassiveGoldenOnigiri As String = "Golden Onigiri"
    Public Const PassiveSpecialDango As String = "Special Dango"
    Public Const PassiveChalice As String = "Chalice of Treasure"
    Public Const PassiveAltrium As String = "Altrium"
    Public Const PassiveCheesecake As String = "Cheesecake"
    Public Const PassivePumpkinLantern As String = "Pumpkin Lantern"

    ' 10 Official Synthesized / Evolved Weapons
    Public Const EvoSixRealms As String = "Six Realms Five Planes"
    Public Const EvoKnightOfOwner As String = "Knight of Owner"
    Public Const EvoRamesseum As String = "Ramesseum Tentyris"
    Public Const EvoUnlimitedBladeWorks As String = "Unlimited Blade Works"
    Public Const EvoKusanagi As String = "Kusanagi Great Sword"
    Public Const EvoApolloPlush As String = "Apollo Plush Toy"
    Public Const EvoEnumaElish As String = "Enuma Elish"
    Public Const EvoSecretCalibur As String = "Unnamed Victory Sword"
    Public Const EvoCurruidCoinhen As String = "Creed Coinhen"
    Public Const EvoPillowFight As String = "Lingerie Pillow Fight"

    Public Const ConsumableGoldenApple As String = "Golden Apple"

    Public ReadOnly AllWeapons As String() = {
        WeaponMusashiBlades,
        WeaponBlackKeys,
        WeaponMedjed,
        WeaponMiniTarasque,
        WeaponSakeGourd,
        WeaponFiveStones,
        WeaponAgeOfBabylon,
        WeaponExcalibur,
        WeaponGaeBolg,
        WeaponFireDragonFan
    }

    Public ReadOnly AllPassives As String() = {
        PassiveBushidoManga,
        PassiveAssassinMask,
        PassiveTutangohan,
        PassiveSparrowBounty,
        PassiveGoldenOnigiri,
        PassiveSpecialDango,
        PassiveChalice,
        PassiveAltrium,
        PassiveCheesecake,
        PassivePumpkinLantern
    }

    Public ReadOnly StarterPresets As StarterPreset() = {
        New StarterPreset() With {
            .Title = "Saber Vanguard",
            .PrimaryWeaponKey = WeaponExcalibur,
            .SecondaryWeaponKey = WeaponBlackKeys,
            .Description = "Excalibur + Black Keys. Radiant golden sword arcs with rapid key throws.",
            .AccentColor = Color.FromArgb(245, 205, 78)
        },
        New StarterPreset() With {
            .Title = "Pharaoh Guardian",
            .PrimaryWeaponKey = WeaponMedjed,
            .SecondaryWeaponKey = WeaponFiveStones,
            .Description = "Medjed-sama + Five Stones. Orbiting Medjed spirits & seeking sling stones.",
            .AccentColor = Color.FromArgb(95, 205, 255)
        },
        New StarterPreset() With {
            .Title = "Crimson Lancer",
            .PrimaryWeaponKey = WeaponGaeBolg,
            .SecondaryWeaponKey = WeaponAgeOfBabylon,
            .Description = "Gae Bolg + Age of Babylon. Anti-boss piercing lance & golden sword volleys.",
            .AccentColor = Color.FromArgb(245, 82, 102)
        },
        New StarterPreset() With {
            .Title = "Blazing Ronin",
            .PrimaryWeaponKey = WeaponMusashiBlades,
            .SecondaryWeaponKey = WeaponFireDragonFan,
            .Description = "Musashi's Dual Blades + Fire Dragon Fan. Crossed katana cuts & flame waves.",
            .AccentColor = Color.FromArgb(255, 138, 76)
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

    Public ReadOnly AllMasterServantPairs As MasterServantPairSpec() = {
        New MasterServantPairSpec() With {
            .Id = "chaldea",
            .FactionTag = "CHALDEA",
            .MasterName = "Gudako",
            .ServantName = "Mash Kyrielight",
            .ClassName = "Shielder",
            .ClassShortCode = "SHD",
            .TitleEn = "Shield of Chaldea",
            .TitleId = "Perisai Chaldea",
            .AccentColor = Color.FromArgb(148, 178, 255),
            .UsesGenderToggle = True,
            .MasterFileCandidates = {"Gudako", "Gudao"},
            .ServantFileCandidates = {"Mash"},
            .PrimaryWeaponKey = WeaponMedjed,
            .SecondaryWeaponKey = WeaponExcalibur,
            .MaxHpBonus = 35,
            .AreaBonus = 0.10F,
            .DamageReduction = 0.15F,
            .PassiveSummaryEn = "+35 HP • -15% Damage Taken • +10% Area",
            .PassiveSummaryId = "+35 HP • -15% Damage Masuk • +10% Area",
            .NpKind = PairNpKind.LordCamelot,
            .NpTitle = "LORD CAMELOT: FORTRESS OF CHALDEA",
            .NpEffectEn = "AoE Fortress Blast + Heals 35% Max HP + +2.2s Extra Invulnerability.",
            .NpEffectId = "Ledakan AoE Benteng + Heal 35% Max HP + Kebal Ekstra +2.2 detik.",
            .UnlockCostQP = 0,
            .UnlockConditionKey = "default",
            .UnlockDescEn = "Unlocked by default",
            .UnlockDescId = "Terbuka sejak awal"
        },
        New MasterServantPairSpec() With {
            .Id = "lb1_kadoc",
            .FactionTag = "LB1",
            .MasterName = "Kadoc Zemlupus",
            .ServantName = "Anastasia",
            .ClassName = "Caster",
            .ClassShortCode = "CAS",
            .TitleEn = "Permafrost Principality",
            .TitleId = "Kadipaten Es Abadi",
            .AccentColor = Color.FromArgb(128, 224, 255),
            .MasterFileCandidates = {"Kadoc"},
            .ServantFileCandidates = {"Anastasia"},
            .PrimaryWeaponKey = WeaponMiniTarasque,
            .SecondaryWeaponKey = WeaponFiveStones,
            .CooldownBonus = -0.16F,
            .NpGainMult = 1.40F,
            .MagnetBonus = 35.0F,
            .PassiveSummaryEn = "-16% Cooldown • +40% NP Gain • +35px Magnet",
            .PassiveSummaryId = "-16% Cooldown • +40% Isi NP • +35px Magnet",
            .NpKind = PairNpKind.ViyViyViy,
            .NpTitle = "VIY VIY VIY: FROST OF THE TSAR",
            .NpEffectEn = "AoE Blizzard + Freezes enemies (4.5s) & slows Bosses (2.2s).",
            .NpEffectId = "Badai Es AoE + Bekukan musuh (4.5d) & perlambat Boss (2.2d).",
            .UnlockCostQP = 400,
            .UnlockConditionKey = "clear_lb1",
            .UnlockDescEn = "Clear LB1 Anastasia or Unlock for 400 QP",
            .UnlockDescId = "Selesaikan LB1 Anastasia atau Buka 400 QP"
        },
        New MasterServantPairSpec() With {
            .Id = "lb2_ophelia",
            .FactionTag = "LB2",
            .MasterName = "Ophelia Phamrsolone",
            .ServantName = "Sigurd",
            .ClassName = "Saber",
            .ClassShortCode = "SAB",
            .TitleEn = "Mystic Eye of Retrogression",
            .TitleId = "Mata Mistik Penentu Takdir",
            .AccentColor = Color.FromArgb(88, 178, 255),
            .MasterFileCandidates = {"Ophelia"},
            .ServantFileCandidates = {"Sigurd"},
            .PrimaryWeaponKey = WeaponExcalibur,
            .SecondaryWeaponKey = WeaponMusashiBlades,
            .MaxHpBonus = 20,
            .DamageBonus = 0.15F,
            .AreaBonus = 0.15F,
            .PassiveSummaryEn = "+20 HP • +15% ATK • +15% Area",
            .PassiveSummaryId = "+20 HP • +15% ATK • +15% Area",
            .NpKind = PairNpKind.BolverkGram,
            .NpTitle = "BOLVERK GRAM: DAWN OF RUIN",
            .NpEffectEn = "Colossal twin sword burst + 1.6x Bonus Damage against Bosses.",
            .NpEffectId = "Tebasan ganda raksasa + Bonus Damage 1.6x ke Boss.",
            .UnlockCostQP = 600,
            .UnlockConditionKey = "clear_lb2",
            .UnlockDescEn = "Clear LB2 Götterdämmerung or Unlock for 600 QP",
            .UnlockDescId = "Selesaikan LB2 Götterdämmerung atau Buka 600 QP"
        },
        New MasterServantPairSpec() With {
            .Id = "lb3_hinako",
            .FactionTag = "LB3",
            .MasterName = "Hinako Akuta",
            .ServantName = "Xiang Yu",
            .ClassName = "Berserker",
            .ClassShortCode = "BER",
            .TitleEn = "Crimson True Ancestor",
            .TitleId = "Leluhur Sejati Merah",
            .AccentColor = Color.FromArgb(255, 92, 118),
            .MasterFileCandidates = {"Hinako", "Akuta"},
            .ServantFileCandidates = {"XiangYu", "Xiang_Yu"},
            .PrimaryWeaponKey = WeaponMusashiBlades,
            .SecondaryWeaponKey = WeaponFireDragonFan,
            .DamageBonus = 0.35F,
            .SpeedBonus = 0.12F,
            .MaxHpBonus = -15,
            .PassiveSummaryEn = "+35% ATK • +12% Speed • -15 HP",
            .PassiveSummaryId = "+35% ATK • +12% Kecepatan • -15 HP",
            .NpKind = PairNpKind.ConquerorsWrath,
            .NpTitle = "CONQUEROR'S WRATH: HEGEMON CLEAVE",
            .NpEffectEn = "AoE Shockwave + Triggers 6.0s Frenzy (+35% ATK & +20% Speed).",
            .NpEffectId = "Ledakan AoE + Frenzy 6.0d (+35% ATK & +20% Kecepatan).",
            .UnlockCostQP = 850,
            .UnlockConditionKey = "clear_lb3",
            .UnlockDescEn = "Clear LB3 SIN or Unlock for 850 QP",
            .UnlockDescId = "Selesaikan LB3 SIN atau Buka 850 QP"
        },
        New MasterServantPairSpec() With {
            .Id = "lb4_pepe",
            .FactionTag = "LB4",
            .MasterName = "Scandinavia Peperoncino",
            .ServantName = "Ashwatthama",
            .ClassName = "Archer",
            .ClassShortCode = "ARC",
            .TitleEn = "Raging Wheel of Karma",
            .TitleId = "Roda Amarah Karma",
            .AccentColor = Color.FromArgb(255, 148, 72),
            .MasterFileCandidates = {"Peperoncino", "Pepe"},
            .ServantFileCandidates = {"Ashwatthama"},
            .PrimaryWeaponKey = WeaponSakeGourd,
            .SecondaryWeaponKey = WeaponFireDragonFan,
            .CritChance = 0.22F,
            .CooldownBonus = -0.12F,
            .SpeedBonus = 0.08F,
            .PassiveSummaryEn = "+22% Crit • -12% Cooldown • +8% Speed",
            .PassiveSummaryId = "+22% Crit • -12% Cooldown • +8% Kecepatan",
            .NpKind = PairNpKind.SudarshanaChakra,
            .NpTitle = "SUDARSHANA CHAKRA: WHEEL OF WRATH",
            .NpEffectEn = "AoE Blaze + Calls 12 instant chain-lightning strikes on nearby foes.",
            .NpEffectId = "Api AoE + Memanggil 12 sambaran petir berantai instan.",
            .UnlockCostQP = 1100,
            .UnlockConditionKey = "clear_lb4",
            .UnlockDescEn = "Clear LB4 Yuga Kshetra or Unlock for 1,100 QP",
            .UnlockDescId = "Selesaikan LB4 Yuga Kshetra atau Buka 1.100 QP"
        },
        New MasterServantPairSpec() With {
            .Id = "lb5_wodime",
            .FactionTag = "LB5",
            .MasterName = "Kirschtaria Wodime",
            .ServantName = "Caenis",
            .ClassName = "Lancer",
            .ClassShortCode = "LAN",
            .TitleEn = "Grand Astromancer of Atlantis",
            .TitleId = "Astromancer Agung Atlantis",
            .AccentColor = Color.FromArgb(255, 214, 86),
            .MasterFileCandidates = {"Wodime", "Kirschtaria"},
            .ServantFileCandidates = {"Caenis"},
            .PrimaryWeaponKey = WeaponGaeBolg,
            .SecondaryWeaponKey = WeaponAgeOfBabylon,
            .SpeedBonus = 0.18F,
            .DashCooldownMult = 0.70F,
            .DamageBonus = 0.12F,
            .CritChance = 0.15F,
            .PassiveSummaryEn = "+18% SPD • -30% Dash CD • +12% ATK • +15% Crit",
            .PassiveSummaryId = "+18% SPD • -30% Dash CD • +12% ATK • +15% Crit",
            .NpKind = PairNpKind.AnimaAnimusphere,
            .NpTitle = "ANIMA ANIMUSPHERE: STARLIGHT METEOR",
            .NpEffectEn = "3-wave Starlight Meteor AoE rain + Immediately resets Dash CD.",
            .NpEffectId = "Hujan Meteor Starlight 3 gelombang + Reset Cooldown Dash.",
            .UnlockCostQP = 1500,
            .UnlockConditionKey = "clear_lb5",
            .UnlockDescEn = "Clear LB5 Olympus or Unlock for 1,500 QP",
            .UnlockDescId = "Selesaikan LB5 Olympus atau Buka 1.500 QP"
        },
        New MasterServantPairSpec() With {
            .Id = "lb6_beryl",
            .FactionTag = "LB6",
            .MasterName = "Beryl Gut",
            .ServantName = "Baobhan Sith",
            .ClassName = "Archer",
            .ClassShortCode = "FAE",
            .TitleEn = "Curse of Britain",
            .TitleId = "Kutukan Tanah Fae",
            .AccentColor = Color.FromArgb(236, 92, 156),
            .MasterFileCandidates = {"Beryl"},
            .ServantFileCandidates = {"BaobhanSith", "Baobhan_Sith"},
            .PrimaryWeaponKey = WeaponBlackKeys,
            .SecondaryWeaponKey = WeaponGaeBolg,
            .CritChance = 0.28F,
            .BossDamageBonus = 0.15F,
            .CooldownBonus = -0.08F,
            .PassiveSummaryEn = "+28% Crit • +15% Boss Damage • -8% Cooldown",
            .PassiveSummaryId = "+28% Crit • +15% Boss Damage • -8% Cooldown",
            .NpKind = PairNpKind.FetchFailnaught,
            .NpTitle = "FETCH FAILNAUGHT: CURSED VOLLEY",
            .NpEffectEn = "Fires 6 piercing cursed lances + Lifesteal +20% Max HP.",
            .NpEffectId = "Menembakkan 6 tombak kutukan penembus + Lifesteal +20% Max HP.",
            .UnlockCostQP = 1800,
            .UnlockConditionKey = "clear_lb6",
            .UnlockDescEn = "Clear LB6 Avalon le Fae or Unlock for 1,800 QP",
            .UnlockDescId = "Selesaikan LB6 Avalon le Fae atau Buka 1.800 QP"
        },
        New MasterServantPairSpec() With {
            .Id = "lb7_daybit",
            .FactionTag = "LB7",
            .MasterName = "Daybit Sem Void",
            .ServantName = "Tezcatlipoca",
            .ClassName = "Assassin",
            .ClassShortCode = "GRD",
            .TitleEn = "Grand of Smoking Mirror",
            .TitleId = "Grand Cermin Berasap",
            .AccentColor = Color.FromArgb(198, 138, 255),
            .MasterFileCandidates = {"Daybit"},
            .ServantFileCandidates = {"Tezcatlipoca"},
            .PrimaryWeaponKey = WeaponAgeOfBabylon,
            .SecondaryWeaponKey = WeaponBlackKeys,
            .CritChance = 0.20F,
            .NpGainMult = 1.25F,
            .SpeedBonus = 0.10F,
            .ExtraGutsBonus = 1,
            .PassiveSummaryEn = "+20% Crit • +25% NP Gain • +10% SPD • +1 Guts",
            .PassiveSummaryId = "+20% Crit • +25% Isi NP • +10% SPD • +1 Guts",
            .NpKind = PairNpKind.FirstSunXibalba,
            .NpTitle = "FIRST SUN XIBALBA: SMOKING MIRROR",
            .NpEffectEn = "1.35x Execution AoE Damage + +2.0s Extra Invulnerability.",
            .NpEffectId = "Damage Eksekusi AoE 1.35x + Kebal Ekstra +2.0 detik.",
            .UnlockCostQP = 2200,
            .UnlockConditionKey = "clear_lb7",
            .UnlockDescEn = "Clear LB7 Nahui Mictlan or Unlock for 2,200 QP",
            .UnlockDescId = "Selesaikan LB7 Nahui Mictlan atau Buka 2.200 QP"
        }
    }

    Public Function FindPairById(pairId As String) As MasterServantPairSpec
        If Not String.IsNullOrWhiteSpace(pairId) Then
            For Each pair As MasterServantPairSpec In AllMasterServantPairs
                If String.Equals(pair.Id, pairId, StringComparison.OrdinalIgnoreCase) Then
                    Return pair
                End If
            Next
        End If
        Return AllMasterServantPairs(0)
    End Function

    Public Function FindPairIndexById(pairId As String) As Integer
        If Not String.IsNullOrWhiteSpace(pairId) Then
            For i As Integer = 0 To AllMasterServantPairs.Length - 1
                If String.Equals(AllMasterServantPairs(i).Id, pairId, StringComparison.OrdinalIgnoreCase) Then
                    Return i
                End If
            Next
        End If
        Return 0
    End Function

    Public Function GetPairMasterDisplayName(pair As MasterServantPairSpec, masterGender As String) As String
        If pair Is Nothing Then
            Return "Gudako"
        End If
        If pair.UsesGenderToggle Then
            Return If(String.Equals(masterGender, "Male", StringComparison.OrdinalIgnoreCase), "Gudao", "Gudako")
        End If
        Return pair.MasterName
    End Function

    Public Function GetPairTitle(pair As MasterServantPairSpec, isIndonesian As Boolean) As String
        If pair Is Nothing Then Return String.Empty
        Return If(isIndonesian, pair.TitleId, pair.TitleEn)
    End Function

    Public Function GetPairPassiveSummary(pair As MasterServantPairSpec, isIndonesian As Boolean) As String
        If pair Is Nothing Then Return String.Empty
        Return If(isIndonesian, pair.PassiveSummaryId, pair.PassiveSummaryEn)
    End Function

    Public Function GetPairNpEffect(pair As MasterServantPairSpec, isIndonesian As Boolean) As String
        If pair Is Nothing Then Return String.Empty
        Return If(isIndonesian, pair.NpEffectId, pair.NpEffectEn)
    End Function

    Public Function GetPairUnlockDesc(pair As MasterServantPairSpec, isIndonesian As Boolean) As String
        If pair Is Nothing Then Return String.Empty
        Return If(isIndonesian, pair.UnlockDescId, pair.UnlockDescEn)
    End Function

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
            .Id = "lb1",
            .LostbeltNumber = 1,
            .ChapterCode = "LB1",
            .Name = "Anastasia",
            .Subtitle = "Permafrost Empire • Yaga Moscow",
            .LostbeltKingName = "Ivan the Terrible",
            .LostbeltKingTitle = "Tsar of Eternal Permafrost",
            .BossSpriteStem = "figure_205",
            .UnlockCostQP = 0,
            .RewardPairId = "lb1_kadoc",
            .BaseColor = Color.FromArgb(224, 236, 248),
            .TileColor = Color.FromArgb(212, 226, 242),
            .GridMinorColor = Color.FromArgb(190, 210, 232),
            .GridMajorColor = Color.FromArgb(158, 188, 222),
            .AccentColor = Color.FromArgb(72, 168, 242),
            .DecorColor = Color.FromArgb(145, 186, 228),
            .BorderColor = Color.FromArgb(105, 182, 245),
            .IsLightTheme = True
        },
        New StageTheme() With {
            .Id = "lb2",
            .LostbeltNumber = 2,
            .ChapterCode = "LB2",
            .Name = "Götterdämmerung",
            .Subtitle = "Century of Flame & Ice • Nordic Snow",
            .LostbeltKingName = "Scáthach-Skadi",
            .LostbeltKingTitle = "Queen of Ice & Flame",
            .BossSpriteStem = "figure_215",
            .UnlockCostQP = 400,
            .RewardPairId = "lb2_ophelia",
            .BaseColor = Color.FromArgb(18, 26, 44),
            .TileColor = Color.FromArgb(24, 34, 58),
            .GridMinorColor = Color.FromArgb(34, 48, 78),
            .GridMajorColor = Color.FromArgb(56, 78, 118),
            .AccentColor = Color.FromArgb(108, 218, 255),
            .DecorColor = Color.FromArgb(255, 138, 76),
            .BorderColor = Color.FromArgb(115, 212, 255)
        },
        New StageTheme() With {
            .Id = "lb3",
            .LostbeltNumber = 3,
            .ChapterCode = "LB3",
            .Name = "SIN",
            .Subtitle = "Crimson Beauty Under the Moon • Xianyang",
            .LostbeltKingName = "Qin Shi Huang",
            .LostbeltKingTitle = "True Human Emperor",
            .BossSpriteStem = "figure_229",
            .UnlockCostQP = 650,
            .RewardPairId = "lb3_hinako",
            .BaseColor = Color.FromArgb(36, 16, 24),
            .TileColor = Color.FromArgb(48, 22, 32),
            .GridMinorColor = Color.FromArgb(66, 30, 44),
            .GridMajorColor = Color.FromArgb(108, 52, 68),
            .AccentColor = Color.FromArgb(255, 198, 86),
            .DecorColor = Color.FromArgb(245, 92, 118),
            .BorderColor = Color.FromArgb(255, 168, 96)
        },
        New StageTheme() With {
            .Id = "lb4",
            .LostbeltNumber = 4,
            .ChapterCode = "LB4",
            .Name = "Yuga Kshetra",
            .Subtitle = "Final Dark Kali Yuga • Cosmic Lotus",
            .LostbeltKingName = "Arjuna Alter",
            .LostbeltKingTitle = "God of World Cycles",
            .BossSpriteStem = "figure_247",
            .UnlockCostQP = 900,
            .RewardPairId = "lb4_pepe",
            .BaseColor = Color.FromArgb(22, 16, 40),
            .TileColor = Color.FromArgb(30, 22, 54),
            .GridMinorColor = Color.FromArgb(44, 32, 76),
            .GridMajorColor = Color.FromArgb(80, 56, 128),
            .AccentColor = Color.FromArgb(215, 146, 255),
            .DecorColor = Color.FromArgb(255, 205, 86),
            .BorderColor = Color.FromArgb(220, 152, 255)
        },
        New StageTheme() With {
            .Id = "lb5",
            .LostbeltNumber = 5,
            .ChapterCode = "LB5",
            .Name = "Olympus",
            .Subtitle = "Interstellar Mountainous City • Starlight",
            .LostbeltKingName = "Romulus-Quirinus",
            .LostbeltKingTitle = "Grand Lancer of Roma",
            .BossSpriteStem = "figure_280",
            .UnlockCostQP = 1200,
            .RewardPairId = "lb5_wodime",
            .BaseColor = Color.FromArgb(20, 28, 48),
            .TileColor = Color.FromArgb(28, 40, 66),
            .GridMinorColor = Color.FromArgb(42, 60, 96),
            .GridMajorColor = Color.FromArgb(88, 118, 168),
            .AccentColor = Color.FromArgb(255, 222, 108),
            .DecorColor = Color.FromArgb(132, 228, 255),
            .BorderColor = Color.FromArgb(255, 218, 112)
        },
        New StageTheme() With {
            .Id = "lb6",
            .LostbeltNumber = 6,
            .ChapterCode = "LB6",
            .Name = "Avalon le Fae",
            .Subtitle = "Planet of the Fae • Fairy Britain",
            .LostbeltKingName = "Morgan",
            .LostbeltKingTitle = "High Queen of Britain",
            .BossSpriteStem = "figure_309",
            .UnlockCostQP = 1500,
            .RewardPairId = "lb6_beryl",
            .BaseColor = Color.FromArgb(14, 32, 34),
            .TileColor = Color.FromArgb(20, 44, 46),
            .GridMinorColor = Color.FromArgb(28, 60, 64),
            .GridMajorColor = Color.FromArgb(48, 96, 102),
            .AccentColor = Color.FromArgb(128, 245, 210),
            .DecorColor = Color.FromArgb(255, 178, 218),
            .BorderColor = Color.FromArgb(135, 242, 210)
        },
        New StageTheme() With {
            .Id = "lb7",
            .LostbeltNumber = 7,
            .ChapterCode = "LB7",
            .Name = "Nahui Mictlan",
            .Subtitle = "Golden Sea of Trees • Underworld Sun",
            .LostbeltKingName = "Kukulkan",
            .LostbeltKingTitle = "Heart of the Archetype Sun",
            .BossSpriteStem = "figure_373",
            .UnlockCostQP = 1900,
            .RewardPairId = "lb7_daybit",
            .BaseColor = Color.FromArgb(24, 24, 16),
            .TileColor = Color.FromArgb(34, 34, 22),
            .GridMinorColor = Color.FromArgb(48, 50, 30),
            .GridMajorColor = Color.FromArgb(88, 84, 42),
            .AccentColor = Color.FromArgb(255, 214, 78),
            .DecorColor = Color.FromArgb(95, 238, 168),
            .BorderColor = Color.FromArgb(255, 210, 82)
        }
    }

    Public Function GetPresetDescription(preset As StarterPreset, isIndonesian As Boolean) As String
        If Not isIndonesian Then
            Return preset.Description
        End If
        Select Case preset.PrimaryWeaponKey
            Case WeaponExcalibur
                Return "Excalibur + Black Keys. Tebasan pedang emas bercahaya dan lemparan Black Key cepat."
            Case WeaponMedjed
                Return "Medjed-sama + Five Stones. Roh Medjed berputar melindungi diri & batu pelacak."
            Case WeaponGaeBolg
                Return "Gae Bolg + Age of Babylon. Tombak penembus anti-boss & rentetan pedang emas."
            Case WeaponMusashiBlades
                Return "Musashi's Dual Blades + Fire Dragon Fan. Tebasan katana ganda & gelombang api."
            Case Else
                Return preset.Description
        End Select
    End Function

    Public Function GetStageSubtitle(stage As StageTheme, isIndonesian As Boolean) As String
        If Not isIndonesian Then
            Return stage.Subtitle
        End If
        Select Case stage.Id
            Case "lb1" : Return "Kekaisaran Es Abadi • Yaga Moskow"
            Case "lb2" : Return "Abad Api & Es • Salju Nordik"
            Case "lb3" : Return "Keindahan Merah di Bawah Bulan • Xianyang"
            Case "lb4" : Return "Kali Yuga Gelap Terakhir • Teratai Kosmik"
            Case "lb5" : Return "Kota Pegunungan Antarbintang • Cahaya Bintang"
            Case "lb6" : Return "Planet Para Peri • Britania Fae"
            Case "lb7" : Return "Lautan Pohon Emas • Matahari Bawah Tanah"
            Case Else : Return stage.Subtitle
        End Select
    End Function

    Public Function GetStageHazardName(stageId As String, isIndonesian As Boolean) As String
        Select Case stageId
            Case "lb1" : Return If(isIndonesian, "Zona Beku Badai Salju", "Permafrost Blizzard Zones")
            Case "lb2" : Return If(isIndonesian, "Pilar Api Surtr & Zona Es", "Surtr Flame & Frost Rings")
            Case "lb3" : Return If(isIndonesian, "Hujan Senjata Kekaisaran", "Imperial Arsenal Rain")
            Case "lb4" : Return If(isIndonesian, "Retakan Gravitasi Mahapralaya", "Mahapralaya Gravity Rifts")
            Case "lb5" : Return If(isIndonesian, "Tembakan Tombak Starlight", "Starlight Spear Salvos")
            Case "lb6" : Return If(isIndonesian, "Lingkaran Duri Suaka Fae", "Fairy Sanctuary Thorn Rings")
            Case "lb7" : Return If(isIndonesian, "Letusan Matahari & Retakan Xibalba", "Solar Eruptions & Xibalba Rifts")
            Case Else : Return If(isIndonesian, "Anomali Lostbelt", "Lostbelt Anomaly")
        End Select
    End Function

    Public Function GetLostbeltDialogue(stageId As String, isOutro As Boolean, masterName As String, servantName As String) As List(Of StoryDialogueLine)
        Dim lines As New List(Of StoryDialogueLine)()
        Dim mName As String = If(String.IsNullOrWhiteSpace(masterName), "Gudako", masterName)
        Dim sName As String = If(String.IsNullOrWhiteSpace(servantName), "Mash", servantName)
        Dim duoSpeaker As String = mName & " & " & sName

        Select Case stageId
            Case "lb1"
                If Not isOutro Then
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = mName, .TextEn = "Brrr! Why is the Lostbelt full of Riyo chibis instead of giant Yaga?!", .TextId = "Hiii! Kenapa Lostbelt ini penuh chibi Riyo bukannya Yaga raksasa?!", .IsBossSide = False, .AccentColor = Color.FromArgb(118, 224, 255)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = "Ivan the Terrible", .TextEn = "MUHAHAHA! Even flattened into an April Fools sprite, my Mammoth Majesty crushes all!", .TextId = "MUHAHAHA! Walau digambar jadi sprite April Fools, keagungan Tsar tetap tak tergoyahkan!", .IsBossSide = True, .AccentColor = Color.FromArgb(128, 205, 255)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = duoSpeaker, .TextEn = "Grab the Bronze Embers and clear the snowfield—10 minutes to prune LB1!", .TextId = "Kumpulkan Ember & bersihkan padang salju—10 menit untuk memangkas LB1!", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 218, 86)})
                Else
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = "Ivan the Terrible", .TextEn = "Impossible... beaten by a Master wielding rolling Saint Quartz and cardboard memes!", .TextId = "Mustahil... dikalahkan Master yang bertarung pakai meme Saint Quartz dan Ember!", .IsBossSide = True, .AccentColor = Color.FromArgb(128, 205, 255)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = sName, .TextEn = "Lostbelt No.1 Anastasia confirmed pruned! Our path to the Nordic snow is open.", .TextId = "Lostbelt No.1 Anastasia terkonfirmasi pangkas! Jalan ke salju Nordik terbuka.", .IsBossSide = False, .AccentColor = Color.FromArgb(128, 232, 255)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = mName, .TextEn = "Wait—did Kadoc & Anastasia just join our roster?! Sweet victory loot!", .TextId = "Tunggu—Kadoc & Anastasia baru ikut bergabung ke tim kita?! Mantap jiwa!", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 222, 86)})
                End If

            Case "lb2"
                If Not isOutro Then
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = "Scáthach-Skadi", .TextEn = "Shall I freeze you with ice cream, or roast you in Nordic flames, Chaldea?", .TextId = "Mau kubekukan dengan es krim, atau kupanggang di api Nordik, Chaldea?", .IsBossSide = True, .AccentColor = Color.FromArgb(145, 225, 255)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = mName, .TextEn = "Wait—Quick meta support is the Final Boss here?! Don't eat my Quartz!", .TextId = "Hah—support Quick andalan malah jadi Final Boss?! Jangan makan Quartz-ku!", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 168, 92)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = sName, .TextEn = "Watch the alternating ice and Surtr flame zones. Stay sharp, Master!", .TextId = "Waspadai zona es dan pilar api Surtr bergantian. Tetap fokus, Master!", .IsBossSide = False, .AccentColor = Color.FromArgb(118, 224, 255)})
                Else
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = "Scáthach-Skadi", .TextEn = "Hmph... Perhaps I spoiled those runes too much. Go ahead then, little traveler.", .TextId = "Hmph... Sepertinya rune-ku terlalu baik. Majulah ke Lostbelt berikutnya, pengembara.", .IsBossSide = True, .AccentColor = Color.FromArgb(145, 225, 255)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = duoSpeaker, .TextEn = "Götterdämmerung cleared! Ophelia & Sigurd are now unlocked in Chaldea Terminal.", .TextId = "Götterdämmerung selesai! Ophelia & Sigurd kini terbuka di Chaldea Terminal.", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 222, 86)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = mName, .TextEn = "Onward to LB3 SIN—hopefully there are plenty of Golden Apples along the way!", .TextId = "Lanjut ke LB3 SIN—semoga banyak Golden Apple di perjalanan!", .IsBossSide = False, .AccentColor = Color.FromArgb(135, 238, 175)})
                End If

            Case "lb3"
                If Not isOutro Then
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = "Qin Shi Huang", .TextEn = "Behold the Ultimate Human Form! Why does this Riyo body look like a plushie?!", .TextId = "Saksikan Wujud Manusia Sejati! ...Kenapa badan Riyo ini malah mirip boneka chibi?!", .IsBossSide = True, .AccentColor = Color.FromArgb(255, 198, 86)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = mName, .TextEn = "No smartphones allowed in Xianyang? Good thing auto-battle runs on pure vibes!", .TextId = "Tidak boleh pakai HP di Xianyang? Untung serangan otomatis kita jalan pakai insting!", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 108, 132)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = sName, .TextEn = "Imperial Gate volleys incoming! Collect Embers fast and prepare our Evolution.", .TextId = "Tembakan kekaisaran datang! Kumpulkan Ember cepat dan siapkan Evolusi senjata!", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 220, 96)})
                Else
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = "Qin Shi Huang", .TextEn = "Fascinating... Confucians and comedians alike bow before your bullet-heaven chaos.", .TextId = "Menarik... Bahkan Kaisar Teragung mengakui kekacauan peluru kalian.", .IsBossSide = True, .AccentColor = Color.FromArgb(255, 198, 86)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = duoSpeaker, .TextEn = "LB3 SIN pruned! Hinako Akuta & Xiang Yu joined the Spirit Origin roster.", .TextId = "LB3 SIN terpangkas! Hinako Akuta & Xiang Yu bergabung ke daftar Spirit Origin.", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 128, 152)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = mName, .TextEn = "Next stop: India's Yuga Kshetra. Time to out-spin cosmic judgment!", .TextId = "Tujuan berikutnya: Yuga Kshetra. Saatnya memutar balik penghakiman kosmik!", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 222, 86)})
                End If

            Case "lb4"
                If Not isOutro Then
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = "Arjuna Alter", .TextEn = "All evil... all lag... all stray drops... shall be purged by Mahapralaya.", .TextId = "Segala kejahatan... segala lag... akan dimusnahkan oleh Mahapralaya.", .IsBossSide = True, .AccentColor = Color.FromArgb(215, 148, 255)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = mName, .TextEn = "Hey! Don't reset the Yuga before we pick up that Golden Apple and Boss Chest!", .TextId = "Hei! Jangan reset Yuga sebelum kami ambil Golden Apple dan Peti Boss itu!", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 212, 92)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = sName, .TextEn = "Gravity rifts detected across the lotus temple. Keep dashing through the pulls!", .TextId = "Retakan gravitasi terdeteksi di kuil teratai. Gunakan Dash untuk lepas dari tarikannya!", .IsBossSide = False, .AccentColor = Color.FromArgb(210, 158, 255)})
                Else
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = "Arjuna Alter", .TextEn = "This warmth... even in April Fools chaos, humanity refuses to be erased.", .TextId = "Kehangatan ini... bahkan di tengah kekacauan April Fools, umat manusia menolak punah.", .IsBossSide = True, .AccentColor = Color.FromArgb(215, 148, 255)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = duoSpeaker, .TextEn = "Yuga Kshetra stabilized! Peperoncino & Ashwatthama unlocked & LB5 opened!", .TextId = "Yuga Kshetra stabil! Peperoncino & Ashwatthama terbuka & jalur ke LB5 menyala!", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 222, 86)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = mName, .TextEn = "Olympus awaits! Better stock up on Chaldea Gate QP upgrades first.", .TextId = "Olympus menanti! Pastikan upgrade QP di Chaldea Gate sudah siap.", .IsBossSide = False, .AccentColor = Color.FromArgb(135, 232, 255)})
                End If

            Case "lb5"
                If Not isOutro Then
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = "Romulus-Quirinus", .TextEn = "Raise your arms in a Y-pose! All roads, all bullets, all Lostbelts—ARE ROMA!", .TextId = "Angkat tanganmu! Semua jalan, semua peluru, semua Lostbelt—ADALAH ROMA!", .IsBossSide = True, .AccentColor = Color.FromArgb(255, 222, 108)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = mName, .TextEn = "Whoa, a Grand Lancer?! Even in chibi form he shines brighter than our screen!", .TextId = "Waduh, Grand Lancer?! Bahkan versi chibi-nya menyilaukan layar kita!", .IsBossSide = False, .AccentColor = Color.FromArgb(132, 228, 255)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = sName, .TextEn = "Brace for starlight spear salvos, Master! Aim our Noble Phantasm carefully.", .TextId = "Siaga hujan tombak starlight, Master! Arahkan Noble Phantasm kita dengan tepat.", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 222, 92)})
                Else
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = "Romulus-Quirinus", .TextEn = "Splendid spirit! Truly, you too embody the stars of ROMA!", .TextId = "Semangat yang luar biasa! Kalian pun memancarkan cahaya bintang ROMA!", .IsBossSide = True, .AccentColor = Color.FromArgb(255, 222, 108)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = duoSpeaker, .TextEn = "Olympus cleared! Kirschtaria Wodime & Caenis now join the Chaldea roster!", .TextId = "Olympus selesai! Kirschtaria Wodime & Caenis kini bergabung ke Chaldea!", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 222, 86)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = mName, .TextEn = "Heading into Avalon le Fae next... Why do I hear boss music already?", .TextId = "Berikutnya ke Avalon le Fae... Kenapa aku sudah dengar musik boss ya?", .IsBossSide = False, .AccentColor = Color.FromArgb(135, 242, 210)})
                End If

            Case "lb6"
                If Not isOutro Then
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = "Morgan", .TextEn = "Trespassing in my Fairy Britain, my husband/wife? Leave all your QP at the door.", .TextId = "Berani menerobos Britania Peri milikku? Tinggalkan semua QP kalian di pintu!", .IsBossSide = True, .AccentColor = Color.FromArgb(135, 245, 210)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = mName, .TextEn = "Your Majesty?! Let's survive ten minutes of Fae thorns without dropping a single Apple!", .TextId = "Yang Mulia?! Ayo bertahan 10 menit dari duri peri tanpa kehabisan Golden Apple!", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 178, 218)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = sName, .TextEn = "Fairy Sanctuary rings distort the air—watch her Phase 2 Overdrive below 50% HP!", .TextId = "Lingkaran suaka peri menyelimuti arena—waspadai Phase 2 saat HP Morgan di bawah 50%!", .IsBossSide = False, .AccentColor = Color.FromArgb(135, 242, 210)})
                Else
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = "Morgan", .TextEn = "...Hmph. Very well. Britain survives in your hands. Do not embarrass me in LB7.", .TextId = "...Hmph. Baiklah. Jangan permalukan aku di Lostbelt ketujuh nanti.", .IsBossSide = True, .AccentColor = Color.FromArgb(135, 245, 210)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = duoSpeaker, .TextEn = "Avalon le Fae conquered! Beryl & Baobhan Sith unlocked—only LB7 remains!", .TextId = "Avalon le Fae ditaklukkan! Beryl & Baobhan Sith terbuka—tinggal LB7 tersisa!", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 222, 86)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = mName, .TextEn = "Pack your dino snacks—we're diving into Nahui Mictlan!", .TextId = "Siapkan perbekalan—kita menyelam ke Nahui Mictlan!", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 214, 78)})
                End If

            Case Else
                If Not isOutro Then
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = "Kukulkan", .TextEn = "Hola, Chaldea! Ready for solar nuclear fusion at 60 FPS under the Golden Sea?!", .TextId = "Hola, Chaldea! Siap menerima fusi surya 60 FPS di bawah Lautan Pohon Emas?!", .IsBossSide = True, .AccentColor = Color.FromArgb(255, 214, 78)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = mName, .TextEn = "Final Lostbelt! Everyone unleash full Weapon Evolutions & Noble Phantasms!", .TextId = "Lostbelt Terakhir! Kerahkan semua Weapon Evolution dan Noble Phantasm!", .IsBossSide = False, .AccentColor = Color.FromArgb(95, 238, 168)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = sName, .TextEn = "Solar eruptions and Xibalba rifts everywhere—this is our Final Journey!", .TextId = "Letusan surya & retakan Xibalba di mana-mana—inilah Perjalanan Terakhir kita!", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 222, 86)})
                Else
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = "Kukulkan", .TextEn = "Muy bien! What a dazzling finale—you really cleared all 7 Lostbelts!", .TextId = "Muy bien! Akhir yang memukau—kalian menaklukkan ketujuh Lostbelt!", .IsBossSide = True, .AccentColor = Color.FromArgb(255, 214, 78)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = duoSpeaker, .TextEn = "ALL 7 LOSTBELTS CLEARED! Daybit Sem Void & Tezcatlipoca unlocked!", .TextId = "SEMUA 7 LOSTBELT SELESAI! Daybit Sem Void & Tezcatlipoca kini terbuka!", .IsBossSide = False, .AccentColor = Color.FromArgb(255, 222, 86)})
                    lines.Add(New StoryDialogueLine() With {.SpeakerName = mName, .TextEn = "Now let's celebrate in Endless Singularity for infinite QP and memes!", .TextId = "Saatnya merayakan di Endless Singularity demi QP tak terbatas!", .IsBossSide = False, .AccentColor = Color.FromArgb(135, 232, 255)})
                End If
        End Select

        Return lines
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
            .WeaponKey = WeaponMusashiBlades,
            .PassiveKey = PassiveBushidoManga,
            .EvolutionKey = EvoSixRealms,
            .ShortCode = "6R",
            .AccentColor = Color.FromArgb(255, 168, 74),
            .Description = "The Six Realms and Five Rings, and the Kurikara Celestial Phenomenon: 6-way blazing katana storm."
        },
        New EvolutionRecipe() With {
            .WeaponKey = WeaponBlackKeys,
            .PassiveKey = PassiveAssassinMask,
            .EvolutionKey = EvoKnightOfOwner,
            .ShortCode = "KOH",
            .AccentColor = Color.FromArgb(192, 92, 232),
            .Description = "Knight of Honor: hijacks a Berserker rotary minigun firing relentless piercing volleys."
        },
        New EvolutionRecipe() With {
            .WeaponKey = WeaponMedjed,
            .PassiveKey = PassiveTutangohan,
            .EvolutionKey = EvoRamesseum,
            .ShortCode = "RAM",
            .AccentColor = Color.FromArgb(255, 208, 72),
            .Description = "Ramesseum Tentyris: 8 spinning twin golden sun pyramids crushing all surrounding foes."
        },
        New EvolutionRecipe() With {
            .WeaponKey = WeaponMiniTarasque,
            .PassiveKey = PassiveSparrowBounty,
            .EvolutionKey = EvoUnlimitedBladeWorks,
            .ShortCode = "UBW",
            .AccentColor = Color.FromArgb(228, 236, 252),
            .Description = "Unlimited Blade Works: unleashes 6 paired Kanshou & Bakuya swords sweeping back and forth."
        },
        New EvolutionRecipe() With {
            .WeaponKey = WeaponSakeGourd,
            .PassiveKey = PassiveGoldenOnigiri,
            .EvolutionKey = EvoKusanagi,
            .ShortCode = "KUS",
            .AccentColor = Color.FromArgb(108, 228, 255),
            .Description = "Divine Sword, Kusanagi Great Sword: radiant thunder slashes chaining up to 10 targets."
        },
        New EvolutionRecipe() With {
            .WeaponKey = WeaponFiveStones,
            .PassiveKey = PassiveSpecialDango,
            .EvolutionKey = EvoApolloPlush,
            .ShortCode = "APL",
            .AccentColor = Color.FromArgb(255, 228, 128),
            .Description = "Apollo Plush Toy: launches seeking celestial sheep plushies that detonate on impact."
        },
        New EvolutionRecipe() With {
            .WeaponKey = WeaponAgeOfBabylon,
            .PassiveKey = PassiveChalice,
            .EvolutionKey = EvoEnumaElish,
            .ShortCode = "EA",
            .AccentColor = Color.FromArgb(255, 76, 86),
            .Description = "Enuma Elish: fires Ea's colossal crimson-gold rupture beam tearing through entire waves."
        },
        New EvolutionRecipe() With {
            .WeaponKey = WeaponExcalibur,
            .PassiveKey = PassiveAltrium,
            .EvolutionKey = EvoSecretCalibur,
            .ShortCode = "UVS",
            .AccentColor = Color.FromArgb(255, 218, 86),
            .Description = "Unnamed Victory Sword: unleashes crossed X-shaped dual light & shadow beams."
        },
        New EvolutionRecipe() With {
            .WeaponKey = WeaponGaeBolg,
            .PassiveKey = PassiveCheesecake,
            .EvolutionKey = EvoCurruidCoinhen,
            .ShortCode = "CC",
            .AccentColor = Color.FromArgb(245, 72, 92),
            .Description = "Creed Coinhen: 3-lance crimson railgun barrage prioritizing Bosses with high pierce."
        },
        New EvolutionRecipe() With {
            .WeaponKey = WeaponFireDragonFan,
            .PassiveKey = PassivePumpkinLantern,
            .EvolutionKey = EvoPillowFight,
            .ShortCode = "LPF",
            .AccentColor = Color.FromArgb(255, 138, 198),
            .Description = "Lingerie Pillow Fight: hurls chaotic explosive YES & NO pillows with huge knockback."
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
            Case WeaponMusashiBlades : Return "MD"
            Case WeaponBlackKeys : Return "BK"
            Case WeaponMedjed : Return "MJ"
            Case WeaponMiniTarasque : Return "MT"
            Case WeaponSakeGourd : Return "SK"
            Case WeaponFiveStones : Return "5S"
            Case WeaponAgeOfBabylon : Return "AB"
            Case WeaponExcalibur : Return "EX"
            Case WeaponGaeBolg : Return "GB"
            Case WeaponFireDragonFan : Return "FF"
            Case PassiveBushidoManga : Return "BM"
            Case PassiveAssassinMask : Return "AM"
            Case PassiveTutangohan : Return "TR"
            Case PassiveSparrowBounty : Return "SB"
            Case PassiveGoldenOnigiri : Return "GO"
            Case PassiveSpecialDango : Return "SD"
            Case PassiveChalice : Return "CH"
            Case PassiveAltrium : Return "AL"
            Case PassiveCheesecake : Return "CC"
            Case PassivePumpkinLantern : Return "PL"
            Case EvoSixRealms : Return "6R"
            Case EvoKnightOfOwner : Return "KOH"
            Case EvoRamesseum : Return "RAM"
            Case EvoUnlimitedBladeWorks : Return "UBW"
            Case EvoKusanagi : Return "KUS"
            Case EvoApolloPlush : Return "APL"
            Case EvoEnumaElish : Return "EA"
            Case EvoSecretCalibur : Return "UVS"
            Case EvoCurruidCoinhen : Return "CC*"
            Case EvoPillowFight : Return "LPF"
            Case Else : Return "GA"
        End Select
    End Function

    Public Function GetItemIconSlug(key As String) As String
        Select Case key
            Case WeaponMusashiBlades : Return "musashi_blades"
            Case WeaponBlackKeys : Return "black_keys"
            Case WeaponMedjed : Return "medjed"
            Case WeaponMiniTarasque : Return "mini_tarasque"
            Case WeaponSakeGourd : Return "sake_gourd"
            Case WeaponFiveStones : Return "five_stones"
            Case WeaponAgeOfBabylon : Return "age_of_babylon"
            Case WeaponExcalibur : Return "excalibur"
            Case WeaponGaeBolg : Return "gae_bolg"
            Case WeaponFireDragonFan : Return "fire_dragon_fan"
            Case PassiveBushidoManga : Return "bushido_manga"
            Case PassiveAssassinMask : Return "assassin_mask"
            Case PassiveTutangohan : Return "tutangohan"
            Case PassiveSparrowBounty : Return "sparrow_bounty"
            Case PassiveGoldenOnigiri : Return "golden_onigiri"
            Case PassiveSpecialDango : Return "special_dango"
            Case PassiveChalice : Return "chalice"
            Case PassiveAltrium : Return "altrium"
            Case PassiveCheesecake : Return "cheesecake"
            Case PassivePumpkinLantern : Return "pumpkin_lantern"
            Case EvoSixRealms : Return "six_realms"
            Case EvoKnightOfOwner : Return "knight_of_owner"
            Case EvoRamesseum : Return "ramesseum"
            Case EvoUnlimitedBladeWorks : Return "unlimited_blade_works"
            Case EvoKusanagi : Return "kusanagi"
            Case EvoApolloPlush : Return "apollo_plush"
            Case EvoEnumaElish : Return "enuma_elish"
            Case EvoSecretCalibur : Return "secret_calibur"
            Case EvoCurruidCoinhen : Return "curruid_coinhen"
            Case EvoPillowFight : Return "pillow_fight"
            Case Else : Return "golden_apple"
        End Select
    End Function

    Public Function GetItemColor(key As String) As Color
        Select Case key
            Case WeaponMusashiBlades, EvoSixRealms
                Return Color.FromArgb(255, 168, 86)
            Case WeaponBlackKeys, EvoKnightOfOwner
                Return Color.FromArgb(192, 118, 245)
            Case WeaponMedjed, EvoRamesseum
                Return Color.FromArgb(255, 214, 92)
            Case WeaponMiniTarasque, EvoUnlimitedBladeWorks
                Return Color.FromArgb(210, 224, 248)
            Case WeaponSakeGourd, EvoKusanagi
                Return Color.FromArgb(105, 222, 255)
            Case WeaponFiveStones, EvoApolloPlush
                Return Color.FromArgb(255, 232, 152)
            Case WeaponAgeOfBabylon, EvoEnumaElish
                Return Color.FromArgb(255, 98, 92)
            Case WeaponExcalibur, EvoSecretCalibur
                Return Color.FromArgb(245, 205, 78)
            Case WeaponGaeBolg, EvoCurruidCoinhen
                Return Color.FromArgb(245, 82, 102)
            Case WeaponFireDragonFan, EvoPillowFight
                Return Color.FromArgb(255, 138, 188)
            Case PassiveBushidoManga
                Return Color.FromArgb(245, 132, 178)
            Case PassiveAssassinMask
                Return Color.FromArgb(172, 188, 212)
            Case PassiveTutangohan
                Return Color.FromArgb(105, 224, 158)
            Case PassiveSparrowBounty
                Return Color.FromArgb(228, 178, 108)
            Case PassiveGoldenOnigiri
                Return Color.FromArgb(255, 222, 86)
            Case PassiveSpecialDango
                Return Color.FromArgb(255, 168, 188)
            Case PassiveChalice
                Return Color.FromArgb(255, 208, 72)
            Case PassiveAltrium
                Return Color.FromArgb(130, 212, 255)
            Case PassiveCheesecake
                Return Color.FromArgb(255, 215, 118)
            Case PassivePumpkinLantern
                Return Color.FromArgb(255, 148, 62)
            Case Else
                Return Color.FromArgb(255, 215, 95)
        End Select
    End Function

    Public Function GetItemDescription(key As String, nextLevel As Integer) As String
        Select Case key
            Case WeaponMusashiBlades
                Return If(nextLevel = 1,
                    "Sweeps twin crossed katana slashes toward nearby enemies.",
                    "Increases twin slash damage, arc size, and swing rate. Lv.5 adds rear cross slashes.")
            Case WeaponBlackKeys
                Return If(nextLevel = 1,
                    "Hurls a rapid fan of silver Black Keys at the nearest enemy.",
                    "Throws more blades per volley with higher speed and pierce.")
            Case WeaponMedjed
                Return If(nextLevel = 1,
                    "Summons spooky orbiting Medjed-sama spirits around your Servant.",
                    "Adds another orbiting Medjed spirit with faster rotation and impact.")
            Case WeaponMiniTarasque
                Return If(nextLevel = 1,
                    "Emits a heavy arcane Tarasque shockwave around you periodically.",
                    "Expands shockwave radius, damage, and reduces cooldown.")
            Case WeaponSakeGourd
                Return If(nextLevel = 1,
                    "Unleashes demonic thunder arcs from Shinpen Kidokushu that chain targets.",
                    "Chains to additional enemies with stronger lightning stun.")
            Case WeaponFiveStones
                Return If(nextLevel = 1,
                    "Your Partner flings homing sling stones toward nearby threats.",
                    "Launches extra homing stones with sharper tracking and damage.")
            Case WeaponAgeOfBabylon
                Return If(nextLevel = 1,
                    "Opens golden Gate ripples firing rapid sword volleys at enemies.",
                    "Fires more golden blades simultaneously with piercing power.")
            Case WeaponExcalibur
                Return If(nextLevel = 1,
                    "Sweeps a radiant golden Excalibur crescent toward nearby foes.",
                    "Boosts Excalibur blade damage, arc size, and speed. Lv.5 adds back slash.")
            Case WeaponGaeBolg
                Return If(nextLevel = 1,
                    "Fires high-velocity crimson spears prioritizing Boss Servants.",
                    "Increases lance penetration, velocity, and Boss-slaying damage.")
            Case WeaponFireDragonFan
                Return If(nextLevel = 1,
                    "Waves a blazing Fire Dragon Fan launching wide-cone flame bursts.",
                    "Widens flame fan burst count, knockback, and burn damage.")
            Case PassiveBushidoManga
                Return "+15% Damage to all weapons and Noble Phantasms per level."
            Case PassiveAssassinMask
                Return "+7% Crit Chance (1.75x) and -5% Weapon Cooldown per level."
            Case PassiveTutangohan
                Return "+18 Max HP immediately and +0.6 HP/sec regeneration per level."
            Case PassiveSparrowBounty
                Return "+16% Attack Area / Projectile Size per level."
            Case PassiveGoldenOnigiri
                Return "+10% Movement Speed per level."
            Case PassiveSpecialDango
                Return "+38px EXP & Heal Orb Magnet Radius per level."
            Case PassiveChalice
                Return "+18% Noble Phantasm Gauge charge rate per level."
            Case PassiveAltrium
                Return "-10% Weapon Cooldown per level."
            Case PassiveCheesecake
                Return "+10% All Damage and +14% extra Boss Damage per level."
            Case PassivePumpkinLantern
                Return "+8% All Damage and +10% Attack Area per level."
            Case Else
                Return "Restores +30 HP immediately and grants +500 Score."
        End Select
    End Function

    Public ReadOnly AllMissions As MissionSpec() = {
        New MissionSpec() With {
            .Id = "kills_100",
            .ShortCode = "KIL",
            .TitleEn = "Vanguard Exterminator",
            .TitleId = "Pembasmi Garda Depan",
            .DescEn = "Defeat 100 enemies in total.",
            .DescId = "Kalahkan total 100 musuh.",
            .StatKey = "kills",
            .TargetValue = 100,
            .RewardQP = 150,
            .AccentColor = Color.FromArgb(255, 118, 108)
        },
        New MissionSpec() With {
            .Id = "kills_500",
            .ShortCode = "KIL",
            .TitleEn = "Singularity Sweeper",
            .TitleId = "Pembersih Singularitas",
            .DescEn = "Defeat 500 enemies in total.",
            .DescId = "Kalahkan total 500 musuh.",
            .StatKey = "kills",
            .TargetValue = 500,
            .RewardQP = 350,
            .AccentColor = Color.FromArgb(255, 96, 118)
        },
        New MissionSpec() With {
            .Id = "kills_2000",
            .ShortCode = "KIL",
            .TitleEn = "Grand Order Slayer",
            .TitleId = "Penumpas Grand Order",
            .DescEn = "Defeat 2,000 enemies in total.",
            .DescId = "Kalahkan total 2.000 musuh.",
            .StatKey = "kills",
            .TargetValue = 2000,
            .RewardQP = 800,
            .AccentColor = Color.FromArgb(245, 76, 128)
        },
        New MissionSpec() With {
            .Id = "boss_1",
            .ShortCode = "BOS",
            .TitleEn = "First Anomaly Down",
            .TitleId = "Anomali Pertama Tumbang",
            .DescEn = "Defeat 1 Boss Servant.",
            .DescId = "Kalahkan 1 Boss Servant.",
            .StatKey = "bosses",
            .TargetValue = 1,
            .RewardQP = 200,
            .AccentColor = Color.FromArgb(255, 186, 72)
        },
        New MissionSpec() With {
            .Id = "boss_5",
            .ShortCode = "BOS",
            .TitleEn = "Calamity Hunter",
            .TitleId = "Pemburu Bencana",
            .DescEn = "Defeat 5 Boss Servants in total.",
            .DescId = "Kalahkan total 5 Boss Servant.",
            .StatKey = "bosses",
            .TargetValue = 5,
            .RewardQP = 500,
            .AccentColor = Color.FromArgb(255, 148, 62)
        },
        New MissionSpec() With {
            .Id = "np_5",
            .ShortCode = "NP",
            .TitleEn = "True Name Release",
            .TitleId = "Pelepasan Nama Sejati",
            .DescEn = "Unleash Noble Phantasm 5 times.",
            .DescId = "Aktifkan Noble Phantasm 5 kali.",
            .StatKey = "np",
            .TargetValue = 5,
            .RewardQP = 250,
            .AccentColor = Color.FromArgb(110, 212, 255)
        },
        New MissionSpec() With {
            .Id = "evo_3",
            .ShortCode = "EVO",
            .TitleEn = "Noble Evolution",
            .TitleId = "Evolusi Noble Phantasm",
            .DescEn = "Unlock 3 Weapon Evolutions in total.",
            .DescId = "Buka total 3 Evolusi Senjata.",
            .StatKey = "evos",
            .TargetValue = 3,
            .RewardQP = 400,
            .AccentColor = Color.FromArgb(255, 218, 86)
        },
        New MissionSpec() With {
            .Id = "chest_5",
            .ShortCode = "CHS",
            .TitleEn = "Chaldea Treasure Seeker",
            .TitleId = "Pencari Harta Chaldea",
            .DescEn = "Open 5 Treasure Chests in total.",
            .DescId = "Buka total 5 Peti Harta Karun.",
            .StatKey = "chests",
            .TargetValue = 5,
            .RewardQP = 300,
            .AccentColor = Color.FromArgb(245, 195, 72)
        },
        New MissionSpec() With {
            .Id = "level_3",
            .ShortCode = "CLR",
            .TitleEn = "Singularity Conqueror",
            .TitleId = "Penakluk Singularitas",
            .DescEn = "Clear Recommend Lv.30 in Level Mode.",
            .DescId = "Selesaikan Recommend Lv.30 di Mode Level.",
            .StatKey = "level",
            .TargetValue = 30,
            .RewardQP = 600,
            .AccentColor = Color.FromArgb(96, 232, 152)
        },
        New MissionSpec() With {
            .Id = "endless_180",
            .ShortCode = "END",
            .TitleEn = "Endless Sentinel",
            .TitleId = "Penjaga Tak Terbatas",
            .DescEn = "Survive 03:00 in Endless Mode.",
            .DescId = "Bertahan 03:00 di Mode Tak Terbatas.",
            .StatKey = "endless",
            .TargetValue = 180,
            .RewardQP = 500,
            .AccentColor = Color.FromArgb(128, 224, 255)
        },
        New MissionSpec() With {
            .Id = "codex_15",
            .ShortCode = "CDX",
            .TitleEn = "Spirit Origin Archivist",
            .TitleId = "Arsiparis Spirit Origin",
            .DescEn = "Discover 15 unique Spirit Origins.",
            .DescId = "Temukan 15 Spirit Origin unik.",
            .StatKey = "codex",
            .TargetValue = 15,
            .RewardQP = 450,
            .AccentColor = Color.FromArgb(195, 142, 255)
        },
        New MissionSpec() With {
            .Id = "codex_40",
            .ShortCode = "CDX",
            .TitleEn = "Grand Saint Graph",
            .TitleId = "Grand Saint Graph",
            .DescEn = "Discover 40 unique Spirit Origins.",
            .DescId = "Temukan 40 Spirit Origin unik.",
            .StatKey = "codex",
            .TargetValue = 40,
            .RewardQP = 900,
            .AccentColor = Color.FromArgb(230, 158, 255)
        }
    }

    Public ReadOnly QuestDifficultyTiers As QuestDifficultyTier() = {
        New QuestDifficultyTier() With {.Level = 10, .RankEn = "Novice", .RankId = "Pemula", .StarsLabel = "★", .IsGrailTier = False},
        New QuestDifficultyTier() With {.Level = 20, .RankEn = "Beginner", .RankId = "Dasar", .StarsLabel = "★", .IsGrailTier = False},
        New QuestDifficultyTier() With {.Level = 30, .RankEn = "Intermediate", .RankId = "Menengah", .StarsLabel = "★★", .IsGrailTier = False},
        New QuestDifficultyTier() With {.Level = 40, .RankEn = "Advanced", .RankId = "Lanjutan", .StarsLabel = "★★", .IsGrailTier = False},
        New QuestDifficultyTier() With {.Level = 50, .RankEn = "Expert", .RankId = "Ahli", .StarsLabel = "★★★", .IsGrailTier = False},
        New QuestDifficultyTier() With {.Level = 60, .RankEn = "Extreme", .RankId = "Ekstrem", .StarsLabel = "★★★", .IsGrailTier = False},
        New QuestDifficultyTier() With {.Level = 70, .RankEn = "Master", .RankId = "Master", .StarsLabel = "★★★★", .IsGrailTier = False},
        New QuestDifficultyTier() With {.Level = 80, .RankEn = "Heroic", .RankId = "Heroik", .StarsLabel = "★★★★", .IsGrailTier = False},
        New QuestDifficultyTier() With {.Level = 90, .RankEn = "Grand", .RankId = "Agung", .StarsLabel = "★★★★★", .IsGrailTier = False},
        New QuestDifficultyTier() With {.Level = 100, .RankEn = "Lostbelt EX", .RankId = "Lostbelt EX", .StarsLabel = "★★★★★", .IsGrailTier = False},
        New QuestDifficultyTier() With {.Level = 110, .RankEn = "Grail EX", .RankId = "Grail EX", .StarsLabel = "✦EX", .IsGrailTier = True},
        New QuestDifficultyTier() With {.Level = 120, .RankEn = "Palingenesis", .RankId = "Palingenesis", .StarsLabel = "✦MAX", .IsGrailTier = True}
    }

    Public Function GetMissionTitle(spec As MissionSpec, isIndonesian As Boolean) As String
        If spec Is Nothing Then
            Return String.Empty
        End If
        Return If(isIndonesian, spec.TitleId, spec.TitleEn)
    End Function

    Public Function GetMissionDesc(spec As MissionSpec, isIndonesian As Boolean) As String
        If spec Is Nothing Then
            Return String.Empty
        End If
        Return If(isIndonesian, spec.DescId, spec.DescEn)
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
    Public Property ExpToNext As Integer = 24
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
    Public Property FrenzyTimer As Single = 0.0F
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
    Public Property BossAttackType As BossAttackKind = BossAttackKind.Blast
    Public Property BossStageId As String = "lb1"
    Public Property BossPhase2Triggered As Boolean = False
    Public Property FreezeTimer As Single = 0.0F
    Public Property AttackCooldown As Single = 2.4F
    Public Property StrafeDir As Single = 1.0F
    Public Property StrafePhase As Single = 0.0F
    Public Property ActionState As Integer = 0
    Public Property ActionTimer As Single = 0.0F
    Public Property ActionDirX As Single = 0.0F
    Public Property ActionDirY As Single = 0.0F
    Public Property ShotPatternCounter As Integer = 0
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
    Public Property SpinAngle As Single = 0.0F
    Public Property ReturnPhase As Boolean = False
    Public Property IsEvolvedProjectile As Boolean = False
    Public Property SourceKey As String = String.Empty
    Public Property VisualTag As String = String.Empty
    Public Property ExplodeOnHit As Boolean = False
    Public Property ExplosionRadius As Single = 0.0F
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
    Public Property ItemKey As String = String.Empty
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

Public Class ArenaHazardEntity
    Public Property Kind As ArenaHazardKind
    Public Property X As Single
    Public Property Y As Single
    Public Property Radius As Single = 92.0F
    Public Property TelegraphTimer As Single = 1.1F
    Public Property MaxTelegraph As Single = 1.1F
    Public Property ActiveTimer As Single = 4.5F
    Public Property MaxActive As Single = 4.5F
    Public Property TickTimer As Single = 0.0F
    Public Property Damage As Integer = 10
    Public Property HasTriggeredBurst As Boolean = False
    Public Property AnimPhase As Single = 0.0F
    Public ReadOnly Property IsActive As Boolean
        Get
            Return TelegraphTimer <= 0.0F
        End Get
    End Property
End Class

Public Class StoryDialogueLine
    Public Property SpeakerName As String = String.Empty
    Public Property TextEn As String = String.Empty
    Public Property TextId As String = String.Empty
    Public Property IsBossSide As Boolean = False
    Public Property AccentColor As Color = Color.Gold
End Class

Public Class RunHistoryEntry
    Public Property TimestampText As String = String.Empty
    Public Property PairName As String = String.Empty
    Public Property ModeTag As String = "LB"
    Public Property StageCode As String = "LB1"
    Public Property DurationSeconds As Integer = 0
    Public Property Kills As Integer = 0
    Public Property Evolutions As Integer = 0
    Public Property Victory As Boolean = False
End Class
