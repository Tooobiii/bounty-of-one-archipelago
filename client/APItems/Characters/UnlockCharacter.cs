using HarmonyLib;
using System.Collections.Generic;
using UnityAtoms.BaseAtoms;

public static class UnlockCharacter
{
    private static readonly Queue<int> PendingCharacters = new Queue<int>();

    private static readonly HashSet<int> PendingCharacterIds = new HashSet<int>();

    private static PlayerSOValueList CharactersAvailable =>
        Traverse.Create(UnlockableManagerReference.Instance)
            .Field("_charactersAvailables")
            .GetValue<PlayerSOValueList>();

    private static UnlockableSOValueList Unlocks =>
        Traverse.Create(UnlockableManagerReference.Instance)
            .Field("_unlocks")
            .GetValue<UnlockableSOValueList>();

    public static bool HandleItem(long itemId)
    {
        if (!APItemMapping.Characters.TryGetValue(itemId, out int characterId))
        {
            Client.Log.LogWarning($"[AP] Couldn't find character with ID {itemId}");
            return false;
        }

        // Queue if UnlockableManger not active
        if (UnlockableManagerReference.Instance == null)
        {
            if (PendingCharacterIds.Add(characterId))
                PendingCharacters.Enqueue(characterId);

            return true;
        }

        return UnlockCharacterByGameId(characterId);
    }

    private static bool UnlockCharacterByGameId(int characterId)
    {
        if (characterId == 0)
        {
            return HandleSerra.UnlockSerra();
        }

        PlayerSO character = FindCharacter(characterId);

        if (character == null)
        {
            Client.Log.LogError($"[AP] Couldn't find character with ID {characterId}");
            return false;
        }

        try
        {
            if (character._unlock != null)
            {
                BlockAchievements.AllowUnlock = true;
                BlockAchievements.AllowMetaPoints = true;

                character._unlock.Unlock(
                    alsoSteam: false,
                    setAsSeen: false,
                    noCheckForDisabledAchievement: true);
            }

            if (!CharactersAvailable.Contains(character))
                CharactersAvailable.Add(character);

            return true;
        }
        catch (System.Exception ex)
        {
            Client.Log.LogError($"[AP] Failed to unlock character with ID {characterId}: {ex}");
            return false;
        }
        finally
        {
            BlockAchievements.AllowUnlock = false;
            BlockAchievements.AllowMetaPoints = false;
        }
    }

    public static void ProcessPendingCharacters()
    {
        if (UnlockableManagerReference.Instance == null)
            return;

        int pendingCount = PendingCharacters.Count;

        for (int i = 0; i < pendingCount; i++)
        {
            int characterId = PendingCharacters.Dequeue();
            PendingCharacterIds.Remove(characterId);

            if (!UnlockCharacterByGameId(characterId))
            {
                if (PendingCharacterIds.Add(characterId))
                    PendingCharacters.Enqueue(characterId);
            }
        }
    }

    private static PlayerSO FindCharacter(int characterId)
    {
        foreach (UnlockableSO unlock in Unlocks)
        {
            foreach (PlayerSO character in unlock._charactersToUnlock)
            {
                if (character != null && character.GetID() == characterId)
                    return character;
            }
        }

        return null;
    }
}