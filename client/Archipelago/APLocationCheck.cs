public static class APLocationCheck
{
    private const string PendingCountKey = "AP_Location_PendingCount";

    private static string GetTriggeredKey(string locationName)
    {
        return $"AP_Location_Triggered_{locationName}";
    }

    private static string GetSentKey(string locationName)
    {
        return $"AP_Location_Sent_{locationName}";
    }

    private static string GetPendingKey(int index)
    {
        return $"AP_Location_Pending_{index}";
    }

    public static void Trigger(string locationName)
    {
        if (string.IsNullOrEmpty(locationName))
            return;

        if (FileSaveSystem.GetInt(GetTriggeredKey(locationName)) != 1)
        {
            int count = FileSaveSystem.GetInt(PendingCountKey);

            FileSaveSystem.SaveString(GetPendingKey(count), locationName);

            FileSaveSystem.SaveInt(PendingCountKey, count + 1);
            FileSaveSystem.SaveInt(GetTriggeredKey(locationName), 1);
        }

        TrySend(locationName);
    }

    public static void SendPendingLocations()
    {
        int count = FileSaveSystem.GetInt(PendingCountKey);

        for (int i = 0; i < count; i++)
        {
            string locationName = FileSaveSystem.GetString(GetPendingKey(i));

            if (string.IsNullOrEmpty(locationName))
                continue;

            TrySend(locationName);
        }
    }

    private static bool TrySend(string locationName)
    {
        if (FileSaveSystem.GetInt(GetSentKey(locationName)) == 1)
            return true;

        if (Client.APConnection == null)
            return false;

        if (!Client.APConnection.CompleteLocation(locationName))
            return false;

        FileSaveSystem.SaveInt(GetSentKey(locationName), 1);

        return true;
    }
}