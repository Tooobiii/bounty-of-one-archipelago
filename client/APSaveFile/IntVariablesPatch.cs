using System.Collections.Generic;
using HarmonyLib;
using UnityAtoms.BaseAtoms;

[HarmonyPatch(typeof(DataSaveAtomSyncroniser), "SetAtomInt")]
public static class DisableIntVariableUpdate
{
    private static readonly HashSet<string> ExcludedVariables = new HashSet<string>
        {
            "Save_MaxInfamyLevelSelectable"
        };

    private static bool Prefix(DataSaveAtomSyncroniser __instance)
    {
        var atomField = AccessTools.Field(
            typeof(DataSaveAtomSyncroniser),
            "_intAtom"
        );

        IntVariable variable = atomField.GetValue(__instance) as IntVariable;

        if (variable == null)
            return true;

        if (ExcludedVariables.Contains(variable.name))
            return false;

        return true;
    }
}