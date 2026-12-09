using System.Collections.Generic;

public static class APVictory
{
    private const string SaveKeyPrefix = "AP_Victory_";

    private static readonly HashSet<string> VictoriousCharacters = new HashSet<string>();

    private static bool GoalReported;

    public static void LoadVictory()
    {
        VictoriousCharacters.Clear();
        GoalReported = false;

        foreach (string character in APSlotData.CharacterPool)
        {
            if (FileSaveSystem.GetInt(SaveKeyPrefix + character) == 1)
                VictoriousCharacters.Add(character);
        }

        CheckGoal();
    }

    public static void RegisterVictory(string character)
    {
        if (!APSlotData.CharacterPool.Contains(character))
        {
            Client.Log.LogWarning(
                $"[AP] Couldn't register victory: Unknown character {character}");
            return;
        }

        if (!VictoriousCharacters.Add(character))
            return;

        FileSaveSystem.SaveInt(SaveKeyPrefix + character, 1);

        CheckGoal();
    }

    private static void CheckGoal()
    {
        if (GoalReported)
            return;

        if (VictoriousCharacters.Count < APSlotData.RequiredCharacterCount)
            return;

        Client.APConnection.ReportGoal();
        GoalReported = true;
    }
}