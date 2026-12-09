using System.Collections.Generic;

public static class APItemMapping
{
    public static readonly Dictionary<long, int> Characters = new ()
    {
        { APItem.CharacterSerra, 0 },
        { APItem.CharacterRoger, 1 },
        { APItem.CharacterOllin, 2 },
        { APItem.CharacterNigel, 3 },
        { APItem.CharacterNatoko, 4 },
        { APItem.CharacterMadlyn, 5 },
        { APItem.CharacterR0b3rt, 6 },
        { APItem.CharacterJody, 7 },
        { APItem.CharacterErnesto, 9 },
        { APItem.CharacterSisyphus, 12 },
        { APItem.CharacterRichard, 13 },
        { APItem.CharacterMitchell, 14 }
    };

    public static readonly Dictionary<int, long> Sheriffs = new()
    {
        { 77, APItem.SheriffSimpleTom },
        { 5, APItem.SheriffRex },
        { 81, APItem.SheriffRuthlessRuth },
        { 52, APItem.SheriffCrazyDenzel },
        { 42, APItem.SheriffUndertaker }
    };

    public static readonly Dictionary<long, int> PermUpgrades = new()
    {
        { APItem.PermanentDamageUp, 54 },
        { APItem.PermanentAttackSpeedUp, 45 },
        { APItem.PermanentDash, 59 },
        { APItem.PermanentHealthUp, 61 },
        { APItem.PermanentSpeedUp, 62 },
        { APItem.PermanentCooldownReduction, 41 },
        { APItem.PermanentAreaEffect, 44 },
        { APItem.PermanentCritChance, 52 },
        { APItem.PermanentCritDamage, 51 },
        { APItem.PermanentBounce, 64 },
        { APItem.PermanentPierce, 63 },
        { APItem.PermanentAdditionalUpgradeChoice, 49 }
    };

    public static readonly Dictionary<long, int> TempUpgrades = new()
    {
        { APItem.DamageUp, 54 },
        { APItem.AttackSpeedUp, 45 },
        { APItem.Dash, 59 },
        { APItem.HealthUp, 61 },
        { APItem.SpeedUp, 62 },
        { APItem.CooldownReduction, 41 },
        { APItem.AreaEffectUp, 44 },
        { APItem.CritChanceUp, 52 },
        { APItem.CritDamageUp, 51 },
        { APItem.Bounce, 64 },
        { APItem.Pierce, 63 }
    };

    public static readonly Dictionary<long, string> Dies = new()
    {
        { APItem.PermanentUpgradeDie, "Upgrade_RerollAmount" },
        { APItem.PermanentObjectDie, "Loot_ObjectsRerollAmount" },
        { APItem.UpgradeDie, "Upgrade_RerollAmount" },
        { APItem.ObjectDie, "Loot_ObjectsRerollAmount" }
    };
}