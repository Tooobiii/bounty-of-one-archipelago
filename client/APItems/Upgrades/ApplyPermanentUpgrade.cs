using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;

public static class ApplyPermanentUpgrade
{
    private static readonly Dictionary<long, int> ReceivedCounts = new();
    private static readonly Dictionary<long, int> AppliedCounts = new();

    private static string GetReceivedSaveKey(long itemId)
    {
        return $"AP_PermUpgrade_Received_{itemId}";
    }

    public static void LoadUpgrades()
    {
        ReceivedCounts.Clear();
        AppliedCounts.Clear();

        foreach (long itemId in APItemMapping.PermUpgrades.Keys)
        {
            ReceivedCounts[itemId] = FileSaveSystem.GetInt(GetReceivedSaveKey(itemId));
        }

        foreach (long itemId in APItemMapping.Dies.Keys)
        {
            ReceivedCounts[itemId] = FileSaveSystem.GetInt(GetReceivedSaveKey(itemId));
        }
    }

    public static bool HandleItem(long itemId)
    {
        bool isUpgrade = APItemMapping.PermUpgrades.ContainsKey(itemId);
        bool isDice = APItemMapping.Dies.ContainsKey(itemId);

        if (!isUpgrade && !isDice)
        {
            Client.Log.LogWarning($"[AP] Unknown item ID: {itemId}");
            return false;
        }

        ReceivedCounts.TryGetValue(itemId, out int count);

        int newCount = count + 1;
        ReceivedCounts[itemId] = newCount;

        FileSaveSystem.SaveInt(GetReceivedSaveKey(itemId), newCount);

        ApplyPendingUpgrades();

        return true;
    }

    public static void BeginRun()
    {
        AppliedCounts.Clear();

        ApplyPendingUpgrades();
    }

    private static void ApplyPendingUpgrades()
    {
        EffectInterpretor interpretor = ApplyUpgrade.FindActiveInterpreter();

        if (interpretor == null)
            return;

        foreach (var pair in ReceivedCounts)
        {
            long itemId = pair.Key;
            int receivedCount = pair.Value;

            AppliedCounts.TryGetValue(itemId, out int appliedCount);

            if (APItemMapping.PermUpgrades.TryGetValue(itemId, out int upgradeId))
            {
                while (appliedCount < receivedCount)
                {
                    if (!ApplyUpgrade.TryApplyUpgrade(interpretor, upgradeId))
                        break;

                    appliedCount++;
                    AppliedCounts[itemId] = appliedCount;
                }
            }
            else if (APItemMapping.Dies.TryGetValue(itemId, out string variableName))
            {
                while (appliedCount < receivedCount)
                {
                    if (!ApplyUpgrade.TryApplyDice(variableName))
                        break;

                    appliedCount++;
                    AppliedCounts[itemId] = appliedCount;
                }
            }
        }
    }
}

[HarmonyPatch(typeof(StartingChestAndUpgradeHandler), "Start")]
public static class RunStartPermanentUpgrades
{
    [HarmonyPostfix]
    public static void Postfix(StartingChestAndUpgradeHandler __instance)
    {
        __instance.StartCoroutine(ApplyAfterDelay());
    }

    private static System.Collections.IEnumerator ApplyAfterDelay()
    {
        yield return new WaitForSeconds(0.5f);

        ApplyPermanentUpgrade.BeginRun();
    }
}