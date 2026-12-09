using HarmonyLib;

[HarmonyPatch(typeof(MetaBonusSO), nameof(MetaBonusSO.GainLevel))]
public static class Shop
{
    private static bool Prefix(MetaBonusSO __instance)
    {
        int cost = __instance.CostOfNextLevel();

        if (__instance.currency.Value < cost)
            return false;

        // __instance.currency.Value -= cost;

        return false;
    }
}