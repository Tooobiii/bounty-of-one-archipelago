using System;
using System.Reflection;
using HarmonyLib;
using UnityAtoms.BaseAtoms;

[HarmonyPatch(typeof(InfamyLevelUnlockHandler), "OnWinGame")]
public static class BlockInfamy
{
    private sealed class PatchState
    {
        public IntReference MaxInfamy;
        public int OriginalValue;
    }

    private static readonly FieldInfo CurrentInfamyField =
        AccessTools.Field(
            typeof(InfamyLevelUnlockHandler),
            "_currentInfamyLvl");

    private static readonly FieldInfo MaxInfamyField =
        AccessTools.Field(
            typeof(InfamyLevelUnlockHandler),
            "_maxInfamyLvl");

    private static readonly FieldInfo InfamyListField =
        AccessTools.Field(
            typeof(InfamyLevelUnlockHandler),
            "_infamyList");

    private static void Prefix(
        InfamyLevelUnlockHandler __instance,
        out PatchState __state)
    {
        __state = null;

        try
        {
            var currentRef = CurrentInfamyField?.GetValue(__instance)
                as IntReference;

            var maxRef = MaxInfamyField?.GetValue(__instance)
                as IntReference;

            var infamyList = InfamyListField?.GetValue(__instance)
                as InfamyListSO;

            if (currentRef == null ||
                maxRef == null ||
                infamyList == null)
            {
                Client.Log.LogWarning(
                    "[AP] Couldn't find required InfamyLevelUnlockHandler members"
                );
                return;
            }

            int current = currentRef.Value;
            int max = maxRef.Value;

            if (current != max ||
                infamyList.infamyLevels == null ||
                infamyList.infamyLevels.Count <= max)
            {
                return;
            }

            __state = new PatchState
            {
                MaxInfamy = maxRef,
                OriginalValue = max
            };

            maxRef.Value = current + 1;
        }
        catch (Exception ex)
        {
            __state = null;

            Client.Log.LogError($"[AP] InfamyBlock Prefix failed: {ex}");
        }
    }

    private static void Postfix(PatchState __state)
    {
        if (__state == null || __state.MaxInfamy == null)
            return;

        try
        {
            __state.MaxInfamy.Value = __state.OriginalValue;
        }
        catch (Exception ex)
        {
            Client.Log.LogError($"[AP] InfamyBlock Postfix failed: {ex}");
        }
    }
}