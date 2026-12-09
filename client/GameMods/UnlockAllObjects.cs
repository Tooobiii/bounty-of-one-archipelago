// TODO Remove when objects are implemented as AP Items

using HarmonyLib;
using UnityAtoms.BaseAtoms;

[HarmonyPatch(typeof(UnlockableManager), nameof(UnlockableManager.SetupUnlocks))]
public static class UnlockAllObjects
{
    static void Postfix(UnlockableManager __instance)
    {
        var traverse = Traverse.Create(__instance);

        var unlocks = traverse
            .Field("_unlocks")
            .GetValue<UnlockableSOValueList>();

        var objectsAvailable = traverse
            .Field("_objectAvailables")
            .GetValue<UpgradeSOValueList>();

        foreach (UnlockableSO unlock in unlocks)
        {
            foreach (UpgradeSO item in unlock._objectsToUnlock)
            {
                if (!objectsAvailable.Contains(item))
                {
                    objectsAvailable.Add(item);
                }
            }
        }
    }
}