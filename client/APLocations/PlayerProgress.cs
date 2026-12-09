using HarmonyLib;
using System.Reflection;
using UnityAtoms.BaseAtoms;

[HarmonyPatch(typeof(XpHandler), "GainLevel")]
public static class CheckLevel
{
    private static readonly int[] LevelMilestones =
    {
        5, 15, 25, 35
    };
    private static readonly FieldInfo LevelField =
        AccessTools.Field(typeof(XpHandler), "_level");

    private static void Postfix(XpHandler __instance)
    {
        if (!GameStateHelper.TryGetCurrentCharacter(out string characterName))
            return;

        IntReference levelReference = (IntReference)LevelField.GetValue(__instance);
        int currentLevel = levelReference.Value;

        foreach (int milestone in LevelMilestones)
        {
            if (currentLevel < milestone)
                continue;

            string locationName = APLocation.Level(characterName, milestone);

            APLocationCheck.Trigger(locationName);
        }
    }
}


[HarmonyPatch(typeof(AllBountyTracker), "UpdateBounty")]
public static class CheckBounty
{
    private static readonly (int Value, string Name)[] BountyMilestones =
    {
        (5000, "5.000"),
        (10000, "10.000"),
        (25000, "25.000"),
        (40000, "40.000"),
        (50000, "50.000")
    };
    private static readonly FieldInfo BountyField =
        AccessTools.Field(typeof(AllBountyTracker), "_allBounty");

    private static void Postfix(AllBountyTracker __instance)
    {
        if (!GameStateHelper.TryGetCurrentCharacter(out string characterName))
            return;

        IntReference bountyReference = (IntReference)BountyField.GetValue(__instance);
        int currentBounty = bountyReference.Value;

        foreach (var milestone in BountyMilestones)
        {
            if (currentBounty < milestone.Value)
                continue;

            string locationName = APLocation.Bounty(
                characterName,
                milestone.Name
            );

            APLocationCheck.Trigger(locationName);
        }
    }
}