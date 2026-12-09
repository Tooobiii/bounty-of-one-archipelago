using HarmonyLib;

[HarmonyPatch(typeof(UnlockableManager), "Awake")]
public static class UnlockableManagerPatch
{
    static void Postfix(UnlockableManager __instance)
    {
        UnlockableManagerReference.Set(__instance);

        UnlockCharacter.ProcessPendingCharacters();
        ApplyProgressive.ProcessPendingShops();

        CharacterPool.Apply(__instance);
    }
}

public static class UnlockableManagerReference
{
    public static UnlockableManager Instance { get; private set; }

    public static void Set(UnlockableManager manager)
    {
        Instance = manager;
    }
}