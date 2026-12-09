using HarmonyLib;

[HarmonyPatch]
public static class BlockSteamProgress
{
    [HarmonyPatch(typeof(SteamAchievement),nameof(SteamAchievement.SetAchievement),
        new[] { typeof(string), typeof(bool) })]
    [HarmonyPrefix]
    private static bool BlockAchievement(string achievement)
    {
        return false;
    }

    [HarmonyPatch(typeof(SteamAchievement),nameof(SteamAchievement.SetStats),
        new[] { typeof(int), typeof(string), typeof(bool) })]
    [HarmonyPrefix]
    private static bool BlockStats(
        int value,
        string statName,
        bool achievementDisabled)
    {
        return false;
    }

    [HarmonyPatch(typeof(SteamLeaderboards),nameof(SteamLeaderboards.UpdateScore))]
    [HarmonyPrefix]
    private static bool BlockLeaderboard(int score)
    {
        return false;
    }
}