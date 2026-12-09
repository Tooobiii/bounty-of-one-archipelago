public enum APItemCategory
{
    Sheriff,
    Character,
    Progressive,
    PermanentUpgrade,
    TemporaryUpgrade,
    Utility,
    Trap
}

public sealed class APItemDefinition
{
    public long Id { get; private set; }
    public string Name { get; private set; }
    public APItemCategory Category { get; private set; }

    public APItemDefinition(
        long id,
        string name,
        APItemCategory category)
    {
        Id = id;
        Name = name;
        Category = category;
    }
}

public static class APItem
{
    // Sheriff
    public const long SheriffSimpleTom = 110000;
    public const long SheriffRex = 110001;
    public const long SheriffRuthlessRuth = 110002;
    public const long SheriffCrazyDenzel = 110003;
    public const long SheriffUndertaker = 110004;

    // Character
    public const long CharacterSerra = 120000;
    public const long CharacterNigel = 120001;
    public const long CharacterOllin = 120002;
    public const long CharacterNatoko = 120003;
    public const long CharacterRoger = 120004;
    public const long CharacterR0b3rt = 120005;
    public const long CharacterMadlyn = 120006;
    public const long CharacterJody = 120007;
    public const long CharacterErnesto = 120008;
    public const long CharacterSisyphus = 120009;
    public const long CharacterRichard = 120010;
    public const long CharacterMitchell = 120011;

    // Progressive
    public const long ProgressiveInfamy = 130000;
    public const long ProgressiveUpgradeRarity = 140000;
    public const long ProgressiveObjectRarity = 140001;
    public const long ProgressiveShop = 140002;

    // PermanentUpgrade
    public const long PermanentDamageUp = 150000;
    public const long PermanentAttackSpeedUp = 150001;
    public const long PermanentDash = 150002;
    public const long PermanentHealthUp = 150003;
    public const long PermanentSpeedUp = 150004;
    public const long PermanentCooldownReduction = 150005;
    public const long PermanentAreaEffect = 150006;
    public const long PermanentCritChance = 150007;
    public const long PermanentCritDamage = 150008;
    public const long PermanentBounce = 150009;
    public const long PermanentPierce = 150010;
    public const long PermanentAdditionalUpgradeChoice = 150011;

    public const long PermanentUpgradeDie = 150012;
    public const long PermanentObjectDie = 150013;

    // TemporaryUpgrade
    public const long DamageUp = 160000;
    public const long AttackSpeedUp = 160001;
    public const long Dash = 160002;
    public const long HealthUp = 160003;
    public const long SpeedUp = 160004;
    public const long CooldownReduction = 160005;
    public const long AreaEffectUp = 160006;
    public const long CritChanceUp = 160007;
    public const long CritDamageUp = 160008;
    public const long Bounce = 160009;
    public const long Pierce = 160010;

    public const long UpgradeDie = 160011;
    public const long ObjectDie = 160012;

    // Utility
    /*
    public const long GoldNuggets20 = 160012;       IntVariable Save_MetaPointTotal = 0
    public const long LevelUp = 160013;             IntVariable XP_level = 0, call XPHandler.GainLevel(1)?
    public const long HealthRefill = 160014;        IntVariable Player_health = 0, _maxHealth?
    public const long CollectAllCoins = 160015;     Use Butterfly.BugCaught() or other coin collecting Object
    public const long KillAllEnemies = 160016;      TODO Not sure
    */

    // Trap
    public const long DamageTrap = 170000;
    public const long FreezingTrap = 170001;
    public const long PacifistTrap = 170002;
    public const long DashTrap = 170003;
}