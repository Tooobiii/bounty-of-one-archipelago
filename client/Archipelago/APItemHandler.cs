using System.Collections.Generic;

public sealed class APItemHandler
{
    private readonly Dictionary<long, APItemDefinition> items = 
        new Dictionary<long, APItemDefinition>();

    public APItemHandler()
    {
        RegisterItems();
    }

    private void RegisterItems()
    {
        // Sheriff
        Add(APItem.SheriffSimpleTom, "Sheriff Simple Tom Unlock",
            APItemCategory.Sheriff);
        Add(APItem.SheriffRex, "Sheriff Rex, Cupcake and Brutus Unlock",
            APItemCategory.Sheriff);
        Add(APItem.SheriffRuthlessRuth, "Sheriff Ruthless Ruth Unlock",
            APItemCategory.Sheriff);
        Add(APItem.SheriffCrazyDenzel, "Sheriff Crazy Denzel Unlock",
            APItemCategory.Sheriff);
        Add(APItem.SheriffUndertaker, "Sheriff Undertaker Unlock",
            APItemCategory.Sheriff);

        // Character
        Add(APItem.CharacterSerra, "Character Serra Unlock",
            APItemCategory.Character);
        Add(APItem.CharacterNigel, "Character Nigel Unlock",
            APItemCategory.Character);
        Add(APItem.CharacterOllin, "Character Ollin Unlock",
            APItemCategory.Character);
        Add(APItem.CharacterNatoko, "Character Natoko Unlock",
            APItemCategory.Character);
        Add(APItem.CharacterRoger, "Character Roger Unlock",
            APItemCategory.Character);
        Add(APItem.CharacterR0b3rt, "Character R0b3rt Unlock",
            APItemCategory.Character);
        Add(APItem.CharacterMadlyn, "Character Madlyn Unlock",
            APItemCategory.Character);
        Add(APItem.CharacterJody, "Character Jody Unlock",
            APItemCategory.Character);
        Add(APItem.CharacterErnesto, "Character Ernesto Unlock",
            APItemCategory.Character);
        Add(APItem.CharacterSisyphus, "Character Sisyphus Unlock",
            APItemCategory.Character);
        Add(APItem.CharacterRichard, "Character Richard Unlock",
            APItemCategory.Character);
        Add(APItem.CharacterMitchell, "Character Mitchell Unlock",
            APItemCategory.Character);

        // Progressive
        Add(APItem.ProgressiveInfamy, "Progressive Infamy",
            APItemCategory.Progressive);
        Add(APItem.ProgressiveUpgradeRarity, "Progressive Upgrade Rarity",
            APItemCategory.Progressive);
        Add(APItem.ProgressiveObjectRarity, "Progressive Object Rarity",
            APItemCategory.Progressive);
        Add(APItem.ProgressiveShop, "Progressive Shop",
            APItemCategory.Progressive);

        // PermanentUpgrade
        Add(APItem.PermanentDamageUp, "Permanent Damage Up",
            APItemCategory.PermanentUpgrade);
        Add(APItem.PermanentAttackSpeedUp, "Permanent Attack Speed Up",
            APItemCategory.PermanentUpgrade);
        Add(APItem.PermanentDash, "Permanent +1 Dash",
            APItemCategory.PermanentUpgrade);
        Add(APItem.PermanentHealthUp, "Permanent Health Up",
            APItemCategory.PermanentUpgrade);
        Add(APItem.PermanentSpeedUp, "Permanent Speed Up",
            APItemCategory.PermanentUpgrade);
        Add(APItem.PermanentCooldownReduction, "Permanent Cooldown Reduction",
            APItemCategory.PermanentUpgrade);
        Add(APItem.PermanentAreaEffect, "Permanent Area Effect",
            APItemCategory.PermanentUpgrade);
        Add(APItem.PermanentCritChance, "Permanent Crit Chance Up",
            APItemCategory.PermanentUpgrade);
        Add(APItem.PermanentCritDamage, "Permanent Crit Damage Up",
            APItemCategory.PermanentUpgrade);
        Add(APItem.PermanentBounce, "Permanent +1 Bounce",
            APItemCategory.PermanentUpgrade);
        Add(APItem.PermanentPierce, "Permanent +1 Pierce",
            APItemCategory.PermanentUpgrade);
        Add(APItem.PermanentAdditionalUpgradeChoice, "Permanent Additional Upgrade Choice",
            APItemCategory.PermanentUpgrade);
        Add(APItem.PermanentUpgradeDie, "Permanent Upgrade Die",
            APItemCategory.PermanentUpgrade);
        Add(APItem.PermanentObjectDie, "Permanent Object Die",
            APItemCategory.PermanentUpgrade);

        // TemporaryUpgrade
        Add(APItem.DamageUp, "Damage Up",
            APItemCategory.TemporaryUpgrade);
        Add(APItem.AttackSpeedUp, "Attack Speed Up",
            APItemCategory.TemporaryUpgrade);
        Add(APItem.Dash, "+1 Dash",
            APItemCategory.TemporaryUpgrade);
        Add(APItem.HealthUp, "Health Up",
            APItemCategory.TemporaryUpgrade);
        Add(APItem.SpeedUp, "Speed Up",
            APItemCategory.TemporaryUpgrade);
        Add(APItem.CooldownReduction, "Cooldown Reduction",
            APItemCategory.TemporaryUpgrade);
        Add(APItem.AreaEffectUp, "Area Effect Up",
            APItemCategory.TemporaryUpgrade);
        Add(APItem.CritChanceUp, "Crit Chance Up",
            APItemCategory.TemporaryUpgrade);
        Add(APItem.CritDamageUp, "Crit Damage Up",
            APItemCategory.TemporaryUpgrade);
        Add(APItem.Bounce, "+1 Bounce",
            APItemCategory.TemporaryUpgrade);
        Add(APItem.Pierce, "+1 Pierce",
            APItemCategory.TemporaryUpgrade);
        Add(APItem.UpgradeDie, "Upgrade Die",
            APItemCategory.TemporaryUpgrade);
        Add(APItem.ObjectDie, "Object Die",
            APItemCategory.TemporaryUpgrade);

        // Utility
        /*
        Add(APItem.GoldNuggets20, "20 Gold Nuggets",
            APItemCategory.Utility);
        Add(APItem.LevelUp, "Level Up",
            APItemCategory.Utility);
        Add(APItem.HealthRefill, "Health Refill",
            APItemCategory.Utility);
        Add(APItem.CollectAllCoins, "Collect all Coins",
            APItemCategory.Utility);
        Add(APItem.KillAllEnemies, "Kill all Enemies",
            APItemCategory.Utility);
        */

        // Traps
        Add(APItem.DamageTrap, "Damage Trap",
            APItemCategory.Trap);
        Add(APItem.FreezingTrap, "Freezing Trap",
            APItemCategory.Trap);
        Add(APItem.PacifistTrap, "Pacifist Trap",
            APItemCategory.Trap);
        Add(APItem.DashTrap, "Dash Trap",
            APItemCategory.Trap);
    }

    private void Add(
        long id,
        string name,
        APItemCategory category)
    {
        items.Add(id, new APItemDefinition(id, name, category));
    }

    public bool Dispatch(long itemId)
    {
        if (!items.TryGetValue(itemId, out APItemDefinition item))
        {
            Client.Log.LogWarning($"[AP] Unknown item ID: {itemId}");
            return false;
        }

        switch (item.Category)
        {
            case APItemCategory.Sheriff:
                return UnlockSheriff.HandleItem(item.Id);

            case APItemCategory.Character:
                return UnlockCharacter.HandleItem(item.Id);

            case APItemCategory.Progressive:
                return ApplyProgressive.HandleItem(item.Id);

            case APItemCategory.PermanentUpgrade:
                return ApplyPermanentUpgrade.HandleItem(item.Id);

            case APItemCategory.TemporaryUpgrade:
                ApplyTemporaryUpgrade.HandleItem(item.Id);
                return true;

            case APItemCategory.Utility:
                ApplyUtility.HandleItem(item.Id);
                return true;
       
            case APItemCategory.Trap:
                ApplyTrap.HandleItem(item.Id);
                return true;

            default:
                Client.Log.LogWarning($"[AP] Couldn't handle item {item.Name}");
                return false;
        }
    }
}