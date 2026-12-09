using HarmonyLib;
using System.Collections;
using System.Collections.Generic;
using UnityAtoms.BaseAtoms;
using UnityEngine;

public static class UnlockSheriff
{
    private static readonly HashSet<long> UnlockedSheriffs =
        new HashSet<long>();

    public static bool IsUnlocked(long itemId)
    {
        return UnlockedSheriffs.Contains(itemId);
    }

    private static string GetSaveKey(long itemId)
    {
        return $"AP_Sheriff_{itemId}";
    }

    public static bool HandleItem(long itemId)
    {
        switch (itemId)
        {
            case APItem.SheriffSimpleTom:
            case APItem.SheriffRex:
            case APItem.SheriffRuthlessRuth:
            case APItem.SheriffCrazyDenzel:
            case APItem.SheriffUndertaker:
                UnlockedSheriffs.Add(itemId);
                FileSaveSystem.SaveInt(GetSaveKey(itemId), 1);
                return true;

            default:
                return false;
        }
    }

    public static void LoadUnlockedSheriffs()
    {
        UnlockedSheriffs.Clear();

        long[] sheriffItems =
        {
        APItem.SheriffSimpleTom,
        APItem.SheriffRex,
        APItem.SheriffRuthlessRuth,
        APItem.SheriffCrazyDenzel,
        APItem.SheriffUndertaker
    };

        foreach (long itemId in sheriffItems)
        {
            if (FileSaveSystem.GetInt(GetSaveKey(itemId)) == 1)
                UnlockedSheriffs.Add(itemId);
        }
    }
}


public static class SheriffPity
{
    private static GameObject FindSheriffPrefab(int sheriffId)
    {
        EnemyData[] enemies = Resources.FindObjectsOfTypeAll<EnemyData>();

        foreach (EnemyData enemy in enemies)
        {
            if (enemy == null)
                continue;

            EnemySO enemySO = enemy.GetEnemySO();

            if (enemySO == null || enemySO.ID != sheriffId)
                continue;

            GameObject root = enemy.transform.root.gameObject;

            if (sheriffId == 5 && root.name != "Cerberus_T3")
                continue;

            return root;
        }

        Client.Log.LogError(
            $"[AP] Couldn't find sheriff prefab with ID {sheriffId}");

        return null;
    }

    public static GameObject GetReplacement(GameObject originalPrefab)
    {
        if (APSlotData.SheriffPity != 1 || originalPrefab == null)
            return originalPrefab;

        int originalId = GetSheriffId(originalPrefab);

        int replacementId = originalId switch
        {
            5 => 77,
            77 => 5,
            52 => 81,
            81 => 52,
            _ => -1
        };

        if (replacementId == -1)
            return originalPrefab;

        if (!APItemMapping.Sheriffs.TryGetValue(
            originalId, out long originalItem))
            return originalPrefab;

        if (UnlockSheriff.IsUnlocked(originalItem))
            return originalPrefab;

        if (!APItemMapping.Sheriffs.TryGetValue(
            replacementId, out long replacementItem))
            return originalPrefab;

        if (!UnlockSheriff.IsUnlocked(replacementItem))
            return originalPrefab;

        GameObject replacement = FindSheriffPrefab(replacementId);

        if (replacement == null)
            return originalPrefab;

        return replacement;
    }

    private static int GetSheriffId(GameObject sheriffPrefab)
    {
        EnemyData enemyData = sheriffPrefab.GetComponentInChildren<EnemyData>(true);

        if (enemyData == null)
            return -1;

        EnemySO enemySO = enemyData.GetEnemySO();

        return enemySO != null ? enemySO.ID : -1;
    }
}



[HarmonyPatch(typeof(SpawnEnemiesHandler), "SpawnBossWIthDelay")]
public static class LockedSheriffWinPatch
{
    private static bool Prefix(
        SpawnEnemiesHandler __instance,
        SpawnEnemiesHandler.Chapter chapter,
        ref IEnumerator __result)
    {
        if (chapter == null || chapter.sherrif == null)
            return true;

        int sheriffId = GetSheriffId(chapter.sherrif);

        if (!APItemMapping.Sheriffs.TryGetValue(
            sheriffId, out long apItemId))
            return true;

        if (UnlockSheriff.IsUnlocked(apItemId))
            return true;

        GameObject replacement = SheriffPity.GetReplacement(chapter.sherrif);

        if (replacement != chapter.sherrif)
        {
            chapter.sherrif = replacement;
            return true;
        }

        RaiseWinGameEvent();

        return false;
    }


    private static int GetSheriffId(GameObject sheriffPrefab)
    {
        EnemyData enemyData =
            sheriffPrefab.GetComponentInChildren<EnemyData>(true);

        if (enemyData == null)
        {
            Client.Log.LogError($"[AP] Couldn't find prefab for {sheriffPrefab.name}");

            return -1;
        }

        EnemySO enemySO = enemyData.GetEnemySO();

        if (enemySO == null)
        {
            Client.Log.LogError($"[AP] Couldn't find active EnemySO {sheriffPrefab.name}");

            return -1;
        }

        return enemySO.ID;
    }

    private static void RaiseWinGameEvent()
    {
        PlayerPickedAndCompletedRunTracker tracker =
            Object.FindObjectOfType<PlayerPickedAndCompletedRunTracker>();

        if (tracker == null)
        {
            Client.Log.LogError("[AP] Couldn't find active PlayerPickedAndCompletedRunTracker");
            return;
        }

        var field = AccessTools.Field(
            typeof(PlayerPickedAndCompletedRunTracker),
            "_winGame"
        );

        if (field == null)
        {
            Client.Log.LogError("[AP] Couldn't find field _winGame");
            return;
        }

        VoidBaseEventReference winGame = (VoidBaseEventReference)field.GetValue(tracker);

        if (winGame?.Event == null)
        {
            Client.Log.LogError("[AP] Couldn't raise event _winGame");
            return;
        }

        winGame.Event.Raise();
    }
}