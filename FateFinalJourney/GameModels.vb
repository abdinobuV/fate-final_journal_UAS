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
            .UnlockConditionKey = "stage_1",
            .UnlockDescEn = "Clear Stage 1 or Unlock for 400 QP",
            .UnlockDescId = "Selesaikan Stage 1 atau Buka 400 QP"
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
            .UnlockConditionKey = "stage_2",
            .UnlockDescEn = "Clear Stage 2 or Unlock for 600 QP",
            .UnlockDescId = "Selesaikan Stage 2 atau Buka 600 QP"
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
            .UnlockConditionKey = "stage_3",
            .UnlockDescEn = "Clear Stage 3 or Unlock for 850 QP",
            .UnlockDescId = "Selesaikan Stage 3 atau Buka 850 QP"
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
            .UnlockConditionKey = "stage_4",
            .UnlockDescEn = "Clear Stage 4 or Unlock for 1,100 QP",
            .UnlockDescId = "Selesaikan Stage 4 atau Buka 1.100 QP"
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
            .UnlockConditionKey = "stage_5",
            .UnlockDescEn = "Clear Stage 5 or Unlock for 1,500 QP",
            .UnlockDescId = "Selesaikan Stage 5 atau Buka 1.500 QP"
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
            .UnlockConditionKey = "bosses_10",
            .UnlockDescEn = "Defeat 10 Bosses or Unlock for 1,800 QP",
            .UnlockDescId = "Kalahkan 10 Boss atau Buka 1.800 QP"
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
            .UnlockConditionKey = "endless_300",
            .UnlockDescEn = "Survive 5:00 Endless or Unlock for 2,200 QP",
            .UnlockDescId = "Bertahan 5:00 Endless atau Buka 2.200 QP"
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
            Case "chaldea" : Return "Padang salju terang Chaldea dengan kristal es"
            Case "fuyuki" : Return "Distrik kota malam & lingkaran sihir biru"
            Case "avalon" : Return "Padang rumput abadi & kelopak cahaya"
            Case "babylon" : Return "Pelataran batu emas & segel matahari"
            Case "singularity" : Return "Retakan astral ungu & bintang leyline"
            Case Else : Return stage.Subtitle
        End Select
    End Function

    Public Function GetStageHazardName(stageId As String, isIndonesian As Boolean) As String
        Select Case stageId
            Case "chaldea" : Return If(isIndonesian, "Zona Beku Badai Salju", "Blizzard Frost Zones")
            Case "fuyuki" : Return If(isIndonesian, "Pilar Api Singularitas", "Burning Singularity Pillars")
            Case "avalon" : Return If(isIndonesian, "Lingkaran Suaka Fae Avalon", "Avalon Fae Sanctuary Rings")
            Case "babylon" : Return If(isIndonesian, "Hujan Pedang Gate of Babylon", "Gate of Babylon Rain")
            Case "singularity" : Return If(isIndonesian, "Retakan Gravitasi Astral", "Astral Gravity Rifts")
            Case Else : Return If(isIndonesian, "Anomali Singularitas", "Singularity Anomaly")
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
            .DescEn = "Clear Level 3 in Level Mode.",
            .DescId = "Selesaikan Level 3 di Mode Level.",
            .StatKey = "level",
            .TargetValue = 3,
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
    Public Property BossStageId As String = "chaldea"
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
