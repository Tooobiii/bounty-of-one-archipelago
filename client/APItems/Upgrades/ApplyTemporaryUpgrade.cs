public static class ApplyTemporaryUpgrade
{
    public static bool HandleItem(long itemId)
    {
        EffectInterpretor interpretor =
            ApplyUpgrade.FindActiveInterpreter();

        // Discard if no run is active
        if (interpretor == null)
            return true;

        if (APItemMapping.TempUpgrades.TryGetValue(itemId, out int upgradeId))
        {
            return ApplyUpgrade.TryApplyUpgrade(
                interpretor,
                upgradeId
            );
        }

        if (APItemMapping.Dies.TryGetValue(itemId, out string variableName))
        {
            return ApplyUpgrade.TryApplyDice(variableName);
        }

        Client.Log.LogWarning($"[AP] Unknown temporary item ID: {itemId}");
        return false;
    }
}