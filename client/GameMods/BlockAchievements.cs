using HarmonyLib;

[HarmonyPatch(typeof(UnlockableSO), nameof(UnlockableSO.Unlock))]
public static class BlockAchievements
{
    public static bool AllowUnlock { get; set; } = false;
    public static bool AllowMetaPoints { get; set; } = false;

    static bool Prefix(UnlockableSO __instance)
    {
        if (AllowUnlock)
            return true;

        if (__instance.name.StartsWith("Achievement_"))
            return false;

        return true;
    }
}

[HarmonyPatch(typeof(UnlockableSO), "GetMetaProgPoints")]
public static class BlockMetaProgressPoints
{
    static bool Prefix()
    {
        return !BlockAchievements.AllowMetaPoints;
    }
}