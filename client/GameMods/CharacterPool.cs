using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityAtoms.BaseAtoms;

public static class CharacterPool
{
    public static void Apply()
    {
        if (!APSlotData.IsLoaded)
            return;

        UnlockableManager manager = UnlockableManagerReference.Instance;

        if (manager == null)
            return;

        Apply(manager);
    }

    public static void Apply(UnlockableManager manager)
    {
        if (!APSlotData.IsLoaded || manager == null)
            return;

        PlayerSOValueList visible = Traverse.Create(manager)
            .Field("_charactersVisible")
            .GetValue<PlayerSOValueList>();

        if (visible == null)
        {
            Client.Log.LogWarning("[AP] Couldn't access UnlockableManager._charactersVisible.");

            return;
        }

        HashSet<string> allowedCharacters =
            new HashSet<string>(
                APSlotData.CharacterPool,
                StringComparer.OrdinalIgnoreCase);

        int removedCount = 0;

        for (int i = visible.Count - 1; i >= 0; i--)
        {
            PlayerSO character = visible[i];

            if (character == null)
                continue;

            if (!allowedCharacters.Contains(character.name))
            {
                visible.RemoveAt(i);
                removedCount++;
            }
        }
    }
}


[HarmonyPatch(typeof(UnlockableManager), "SetupUnlocks")]
public static class SetCharacterPool
{
    [HarmonyPostfix]
    [HarmonyPriority(Priority.Last)]
    private static void Postfix(UnlockableManager __instance)
    {
        CharacterPool.Apply(__instance);
    }
}