using HarmonyLib;
using UnityEngine.UI;

[HarmonyPatch(typeof(Button), "Press")]
public static class DisableButtons
{
    private static readonly string[] DisabledButtonNames =
    {
        "NecromancerPactButton",
        "ContinuePlay",
    };

    private static bool Prefix(Button __instance)
    {
        if (__instance == null)
            return true;

        foreach (string buttonName in DisabledButtonNames)
        {
            if (__instance.name != buttonName)
                continue;

            return false;
        }

        return true;
    }
}