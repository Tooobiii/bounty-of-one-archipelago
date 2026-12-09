using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using UnityAtoms.BaseAtoms;
using UnityEngine;

public static class ApplyProgressive
{
    private const string InfamyVariableName =
        "Save_MaxInfamyLevelSelectable";
    private const string InfamySaveKey =
        "AP_Progressive_Infamy";
    private const string UpgradeRaritySaveKey =
        "AP_Progressive_UpgradeRarity";
    private const string ObjectRaritySaveKey =
        "AP_Progressive_ObjectRarity";

    private static int MaxInfamyLevel => APSlotData.MaxInfamy;
    public static int InfamyProgress { get; private set; }
    private static IntVariable cachedInfamy;

    public static int UpgradeRarityProgress { get; private set; }
    public static Rarity HighestUnlockedUpgradeRarity =>
        (Rarity)Mathf.Clamp(UpgradeRarityProgress, 0, 4);
    public static int ObjectRarityProgress { get; private set; }
    public static Rarity HighestUnlockedObjectRarity =>
        (Rarity)Mathf.Clamp(ObjectRarityProgress, 0, 3);

    private static readonly Queue<byte> PendingShops = new Queue<byte>();

    public static bool HandleItem(long itemId)
    {
        switch (itemId)
        {
            case APItem.ProgressiveInfamy:
                return ApplyProgressiveInfamy();

            case APItem.ProgressiveUpgradeRarity:
                return ApplyProgressiveUpgradeRarity();

            case APItem.ProgressiveObjectRarity:
                return ApplyProgressiveObjectRarity();

            case APItem.ProgressiveShop:
                return ApplyProgressiveShop();

            default:
                Client.Log.LogWarning($"[AP] Unknown progressive item ID: {itemId}");
                return false;
        }
    }

    public static void LoadProgressives()
    {
        InfamyProgress = Mathf.Clamp(
            FileSaveSystem.GetInt(InfamySaveKey), 0, APSlotData.MaxInfamy);

        UpgradeRarityProgress = Mathf.Clamp(
            FileSaveSystem.GetInt(UpgradeRaritySaveKey), 0, 4);

        ObjectRarityProgress = Mathf.Clamp(
            FileSaveSystem.GetInt(ObjectRaritySaveKey), 0, 3);

        FileSaveSystem.SaveInt(InfamySaveKey, InfamyProgress);

        ApplyInfamyToMenu();
    }

    private static bool ApplyProgressiveInfamy()
    {
        if (InfamyProgress >= MaxInfamyLevel)
            return true;

        InfamyProgress++;

        FileSaveSystem.SaveInt(InfamySaveKey, InfamyProgress);

        ApplyInfamyToMenu();

        return true;
    }

    private static void ApplyInfamyToMenu()
    {
        if (cachedInfamy == null)
        {
            cachedInfamy = Resources
                .FindObjectsOfTypeAll<IntVariable>()
                .FirstOrDefault(x =>
                    x != null && x.name == InfamyVariableName);

            if (cachedInfamy == null)
            {
                Client.Log.LogWarning($"[AP] Couldn't find IntVariable {InfamyVariableName}");
                return;
            }
        }

        cachedInfamy.Value = InfamyProgress;
    }


    private static bool ApplyProgressiveUpgradeRarity()
    {
        if (UpgradeRarityProgress >= 4)
            return true;

        UpgradeRarityProgress++;

        FileSaveSystem.SaveInt(UpgradeRaritySaveKey, UpgradeRarityProgress);

        UpdateMythicUnlock();

        return true;
    }

    private static bool ApplyProgressiveObjectRarity()
    {
        if (ObjectRarityProgress >= 3)
            return true;

        ObjectRarityProgress++;

        FileSaveSystem.SaveInt(ObjectRaritySaveKey, ObjectRarityProgress);

        return true;
    }

    private static void UpdateMythicUnlock()
    {
        const string variableName = "MetaBonusSave_MythicEnabled";

        var mythicVariable = Resources
            .FindObjectsOfTypeAll<IntVariable>()
            .FirstOrDefault(v => v.name == variableName);

        if (mythicVariable == null)
        {
            Client.Log.LogWarning($"[AP] Couldn't find IntVariable {variableName}");
            return;
        }

        bool shouldEnable = UpgradeRarityProgress >= 4;

        if (mythicVariable.Value != (shouldEnable ? 1 : 0))
        {
            mythicVariable.Value = shouldEnable ? 1 : 0;
        }
    }

    private static bool ApplyProgressiveShop()
    {
        // Queue if UnlockableManager not active
        if (UnlockableManagerReference.Instance == null)
        {
            PendingShops.Enqueue(0);
            return true;
        }

        return UnlockShop();
    }

    public static void ProcessPendingShops()
    {
        if (UnlockableManagerReference.Instance == null)
            return;

        int pendingCount = PendingShops.Count;

        for (int i = 0; i < pendingCount; i++)
        {
            PendingShops.Dequeue();

            if (!UnlockShop())
                PendingShops.Enqueue(0);
        }
    }

    private static bool UnlockShop()
    {
        var unlocks = Traverse
            .Create(UnlockableManagerReference.Instance)
            .Field("_unlocks")
            .GetValue<UnlockableSOValueList>();

        string[] shopUnlocks =
        {
        "Achievement_SomethingBig",
        "Achievement_Billionaire"
    };

        foreach (string unlockName in shopUnlocks)
        {
            UnlockableSO shopUnlock = null;

            foreach (UnlockableSO unlock in unlocks)
            {
                if (unlock != null && unlock.name == unlockName)
                {
                    shopUnlock = unlock;
                    break;
                }
            }

            if (shopUnlock == null)
            {
                Client.Log.LogError($"[AP] Couldn't find achievement {unlockName}");
                return false;
            }

            if (shopUnlock.IsUnlocked())
                continue;

            try
            {
                BlockAchievements.AllowUnlock = true;
                BlockAchievements.AllowMetaPoints = true;

                shopUnlock.Unlock(
                    alsoSteam: false,
                    setAsSeen: false,
                    noCheckForDisabledAchievement: true
                );
            }
            finally
            {
                BlockAchievements.AllowUnlock = false;
                BlockAchievements.AllowMetaPoints = false;
            }

            if (!shopUnlock.IsUnlocked())
            {
                Client.Log.LogError($"[AP] Couldn't unlock achievement {unlockName}");
                return false;
            }

            return true;
        }

        return true;
    }
}