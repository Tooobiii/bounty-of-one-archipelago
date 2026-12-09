using HarmonyLib;
using UnityAtoms.BaseAtoms;

[HarmonyPatch(typeof(UnlockableManager), "SetupUnlocks")]
public static class HandleSerra
{
    private const string SaveKey = "AP_SerraUnlocked";

    public static bool SerraUnlocked { get; private set; }

    static void Postfix(UnlockableManager __instance)
    {
        SerraUnlocked = FileSaveSystem.GetInt(SaveKey) == 1;

        if (!ApplySerraState(__instance, SerraUnlocked))
        {
            Client.Log.LogError("[AP] Couldn't apply state of Serra");
        }
    }

    private static bool ApplySerraState(
        UnlockableManager manager,
        bool unlock)
    {
        if (manager == null)
            return false;

        var traverse = Traverse.Create(manager);

        var available = traverse
            .Field("_charactersAvailables")
            .GetValue<PlayerSOValueList>();

        var availableBase = traverse
            .Field("_charactersAvailablesBase")
            .GetValue<PlayerSOValueList>();

        PlayerSO serra = FindSerra(availableBase);

        if (serra == null || available == null)
        {
            Client.Log.LogWarning( "[AP] Couldn't find Serra or character lists");
            return false;
        }

        if (unlock)
        {
            if (!available.Contains(serra))
                available.Add(serra);
        }
        else
        {
            RemoveFromList(available);
        }

        return unlock
            ? available.Contains(serra)
            : !available.Contains(serra);
    }

    public static bool UnlockSerra()
    {
        if (SerraUnlocked)
            return true;

        UnlockableManager manager = UnlockableManagerReference.Instance;

        if (manager == null)
        {
            Client.Log.LogWarning("[AP] Couldn't find active UnlockableManager");
            return false;
        }

        if (!ApplySerraState(manager, true))
            return false;

        SerraUnlocked = true;
        FileSaveSystem.SaveInt(SaveKey, 1, true);

        return true;
    }

    private static PlayerSO FindSerra(
        PlayerSOValueList availableBase)
    {
        if (availableBase != null)
        {
            foreach (PlayerSO character in availableBase)
            {
                if (character != null && character.GetID() == 0)
                    return character;
            }
        }

        return null;
    }

    private static void RemoveFromList(PlayerSOValueList list)
    {
        for (int i = list.Count - 1; i >= 0; i--)
        {
            if (list[i] != null && list[i].GetID() == 0)
                list.RemoveAt(i);
        }
    }
}