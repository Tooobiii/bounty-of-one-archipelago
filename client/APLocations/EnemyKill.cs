using HarmonyLib;

[HarmonyPatch(typeof(EnemySO), "IncrementKillAmount")]
public static class RegisterEnemyKill
{
    private static void Prefix(EnemySO __instance, ref int __state)
    {
        __state = __instance.GetAmountOfKills();
    }

    private static void Postfix(EnemySO __instance, int __state)
    {
        int newCount = __instance.GetAmountOfKills();

        if (newCount <= __state)
            return;

        if (__instance._isElite.Value)
        {
            HandleDeputyKill(__instance);
        }
        else if (__instance._isBoss.Value)
        {
            HandleSheriffKill(__instance);
        }
    }

    private static void HandleDeputyKill(EnemySO enemySO)
    {
        if (!APLocationMapping.Deputies.TryGetValue(enemySO.ID, out string deputyName))
        {
            Client.Log.LogWarning($"[AP] Unknown Deputy ID: {enemySO.ID}. Name: {enemySO._name}");
            return;
        }

        string locationName = APLocation.Deputy(deputyName);

        APLocationCheck.Trigger(locationName);
    }

    private static void HandleSheriffKill(EnemySO enemySO)
    {
        if (!GameStateHelper.TryGetCurrentCharacter(out string characterName))
            return;

        int sheriffId = enemySO.ID;

        if (!APLocationMapping.Sheriffs.TryGetValue(sheriffId, out string sheriffName))
        {
            Client.Log.LogWarning($"[AP] Unknown Sheriff ID: {sheriffId}");
            return;
        }

        string locationName = APLocation.Sheriff(
            characterName,
            sheriffName
        );

        APLocationCheck.Trigger(locationName);

        if (sheriffId == 42)
        {
            int currentInfamy = GameStateHelper.GetCurrentInfamy();

            if (currentInfamy == APSlotData.RequiredInfamy)
            {
                APVictory.RegisterVictory(characterName);
            }
        }
    }
}