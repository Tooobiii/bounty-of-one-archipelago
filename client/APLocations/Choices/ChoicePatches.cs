using HarmonyLib;
using System.Collections.Generic;
using UnityAtoms.BaseAtoms;
using UnityEngine;

public enum ChoiceType
{
    None,
    Upgrade,
    Object
}

public static class ChoiceState
{
    public static ChoiceType CurrentType { get; set; } = ChoiceType.None;
}

[HarmonyPatch(typeof(ChoiceGeneratorForUpgradeSO), "OnLevelUp")]
public static class CheckLevelUp
{
    private static void Prefix(int obj)
    {
        ChoiceState.CurrentType =
            obj == 0 ? ChoiceType.None : ChoiceType.Upgrade;
    }
}

[HarmonyPatch(typeof(ChoiceGeneratorForUpgradeSO), "GenerateChoice")]
public static class CheckChestDrop
{
    private static void Prefix()
    {
        ChoiceState.CurrentType = ChoiceType.Object;
    }
}

[HarmonyPatch(typeof(ChoiceGeneratorForUpgradeSO), "GenerateRareChoice")]
public static class CheckSheriffChestDrop
{
    private static void Prefix()
    {
        ChoiceState.CurrentType = ChoiceType.Object;
    }
}

[HarmonyPatch(typeof(ChoiceGeneratorForUpgradeSO), "NewChoice")]
public static class ReplaceChoice
{
    private static void Postfix(
        UpgradeSOValueList ____upgradeCurrentChoice)
    {
        ChoiceType type = ChoiceState.CurrentType;
        ChoiceState.CurrentType = ChoiceType.None;

        if (type == ChoiceType.None ||
            ____upgradeCurrentChoice == null ||
            ____upgradeCurrentChoice.Count == 0)
            return;

        int currentInfamy = GameStateHelper.GetCurrentInfamy();

        float chance = type == ChoiceType.Upgrade
            ? APSlotData.UpgradeChance / 100f
            : APSlotData.ObjectChance / 100f;

        List<UpgradeSO> usedInThisChoice = new();

        for (int i = 0; i < ____upgradeCurrentChoice.Count; i++)
        {
            if (Random.value > chance)
                continue;

            if (!PickChoice.TryGetAvailableItem(
                    type,
                    currentInfamy,
                    usedInThisChoice,
                    out UpgradeSO replacement))
            {
                Client.Log.LogWarning(
                    $"[AP] No available replacement: Type={type}, Infamy={currentInfamy}."
                );

                break;
            }

            UpgradeSO oldChoice = ____upgradeCurrentChoice[i];

            ____upgradeCurrentChoice.Remove(oldChoice);
            ____upgradeCurrentChoice.Insert(i, replacement);

            usedInThisChoice.Add(replacement);
        }
    }
}

[HarmonyPatch(typeof(ChoiceGeneratorForUpgradeSO), "RegisterUpgradeObtained")]
public static class RegisterChoice
{
    private static UpgradeSO lastRegisteredUpgrade;
    private static int lastRegisteredFrame = -1;

    private static void Postfix(UpgradeSO obj)
    {
        if (obj == null)
            return;

        if (lastRegisteredUpgrade == obj &&
            lastRegisteredFrame == Time.frameCount)
            return;

        lastRegisteredUpgrade = obj;
        lastRegisteredFrame = Time.frameCount;

        PickChoice.RegisterPicked(obj);
    }
}