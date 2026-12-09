using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;

public enum ChoiceSource
{
    Unknown,
    Upgrade,
    Object
}

public sealed class ChoiceContext
{
    public ChoiceSource Source;
}

public static class ProgressiveRarityContext
{
    private static readonly ConditionalWeakTable<
        ChoiceGeneratorForUpgradeSO,
        ChoiceContext
    > Contexts = new();

    public static void Set(
        ChoiceGeneratorForUpgradeSO instance,
        ChoiceSource source)
    {
        Contexts.GetValue(
            instance,
            _ => new ChoiceContext()
        ).Source = source;
    }

    public static ChoiceSource Get(ChoiceGeneratorForUpgradeSO instance)
    {
        return Contexts.TryGetValue(instance, out var context)
            ? context.Source
            : ChoiceSource.Unknown;
    }
}

public static class ProgressiveRarityHelper
{
    public static Rarity GetHighestUnlocked(ChoiceSource source)
    {
        switch (source)
        {
            case ChoiceSource.Upgrade:
                return ApplyProgressive.HighestUnlockedUpgradeRarity;

            case ChoiceSource.Object:
                return ApplyProgressive.HighestUnlockedObjectRarity;

            default:
                return Rarity.Common;
        }
    }
}


[HarmonyPatch(typeof(ChoiceGeneratorForUpgradeSO), "OnLevelUp")]
public static class MarkLevelUp
{
    private static void Prefix(
        ChoiceGeneratorForUpgradeSO __instance,
        int obj)
    {
        if (obj == 0)
            return;

        var field = AccessTools.Field(
            typeof(ChoiceGeneratorForUpgradeSO),
            "_levelUpDisabled"
        );

        if (field == null)
            return;

        bool disabled = (bool)field.GetValue(__instance);

        if (!disabled)
        {
            ProgressiveRarityContext.Set(
                __instance,
                ChoiceSource.Upgrade
            );
        }
    }
}


[HarmonyPatch(typeof(ChoiceGeneratorForUpgradeSO), "GenerateChoice")]
public static class MarkChestDrop
{
    private static void Prefix(
        ChoiceGeneratorForUpgradeSO __instance)
    {
        ProgressiveRarityContext.Set(
            __instance,
            ChoiceSource.Object
        );
    }
}


[HarmonyPatch(typeof(ChoiceGeneratorForUpgradeSO), "GenerateRareChoice")]
public static class MarkSheriffChestDrop
{
    private static void Prefix(
        ChoiceGeneratorForUpgradeSO __instance)
    {
        ProgressiveRarityContext.Set(
            __instance,
            ChoiceSource.Object
        );
    }
}


[HarmonyPatch(typeof(ChoiceGeneratorForUpgradeSO), "GetRandomUpgrade")]
public static class RefillUpgradePool
{
    private static readonly System.Reflection.FieldInfo OriginalPoolField =
        AccessTools.Field(typeof(ChoiceGeneratorForUpgradeSO), "_upgradesAvailable");

    private static void Prefix(
        ChoiceGeneratorForUpgradeSO __instance,
        List<UpgradeSO> availableUpgrade)
    {
        if (availableUpgrade == null || OriginalPoolField == null)
            return;

        ChoiceSource source = ProgressiveRarityContext.Get(__instance);
        if (source == ChoiceSource.Unknown)
            return;

        Rarity highestUnlocked = ProgressiveRarityHelper.GetHighestUnlocked(source);

        bool hasAllowedUpgrade = availableUpgrade.Any(
            x => x != null && x.rarity <= highestUnlocked
        );

        if (hasAllowedUpgrade)
            return;

        object rawPool = OriginalPoolField.GetValue(__instance);

        if (!(rawPool is IEnumerable originalPool))
            return;

        foreach (object entry in originalPool)
        {
            if (!(entry is UpgradeSO upgrade))
                continue;

            if (upgrade.rarity > highestUnlocked)
                continue;

            if (availableUpgrade.Contains(upgrade))
                continue;

            availableUpgrade.Add(upgrade);
        }
    }
}


[HarmonyPatch(typeof(ChoiceGeneratorForUpgradeSO), "GetRarity")]
public static class GetRarityPatch
{
    private static void Postfix(
        ChoiceGeneratorForUpgradeSO __instance,
        List<UpgradeSO> availableUpgrade,
        bool onlyRare,
        bool onlyEpic,
        ref Rarity __result)
    {
        Rarity originalResult = __result;

        if (availableUpgrade == null || availableUpgrade.Count == 0)
            return;

        ChoiceSource source = ProgressiveRarityContext.Get(__instance);

        if (source == ChoiceSource.Unknown)
            return;

        Rarity highestUnlocked = ProgressiveRarityHelper.GetHighestUnlocked(source);

        bool resultIsAvailable = availableUpgrade.Any(
            x => x != null &&
                 x.rarity == originalResult &&
                 x.rarity <= highestUnlocked
        );

        if (!resultIsAvailable)
        {
            var allowedRarities = availableUpgrade
                .Where(x => x != null && x.rarity <= highestUnlocked)
                .Select(x => x.rarity)
                .Distinct()
                .Where(r =>
                    (!onlyRare || r != Rarity.Common) &&
                    (!onlyEpic || r != Rarity.Rare))
                .ToList();

            if (allowedRarities.Count == 0)
            {
                allowedRarities = availableUpgrade
                    .Where(x => x != null && x.rarity <= highestUnlocked)
                    .Select(x => x.rarity)
                    .Distinct()
                    .ToList();
            }

            if (allowedRarities.Count == 0)
                return;

            __result = allowedRarities[UnityEngine.Random.Range(0, allowedRarities.Count)
            ];
        }
    }
}