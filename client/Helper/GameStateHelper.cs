using System.Linq;
using UnityAtoms.BaseAtoms;
using UnityEngine;

public static class GameStateHelper
{
    public static bool TryGetCurrentCharacter(out string characterName)
    {
        characterName = null;

        PlayerData playerData = Object.FindObjectOfType<PlayerData>();

        if (playerData == null || playerData._playerSO.Value == null)
            return false;

        int characterId = playerData._playerSO.Value.GetID();

        if (!APLocationMapping.Characters.TryGetValue(
            characterId, out characterName))
        {
            Client.Log.LogWarning($"[AP] Unknown character ID: {characterId}");
            return false;
        }

        return true;
    }

    public static int GetCurrentInfamy()
    {
        var variable = Resources
            .FindObjectsOfTypeAll<IntVariable>()
            .FirstOrDefault(x =>
                x != null &&
                x.name == "Save_CurrentInfamyLevel");

        if (variable == null)
        {
            Client.Log.LogError("[AP] Couldn't find IntVariable Save_CurrentInfamyLevel");

            return 0;
        }

        return variable.Value;
    }
}