using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityAtoms.BaseAtoms;

public static class ApplyUpgrade
{
    private static EffectInterpretor cachedInterpreter;
    private static readonly MethodInfo InterpretUpgradeMethod =
        typeof(EffectInterpretor).GetMethod(
            "InterpretUpgrade",
            BindingFlags.Instance | BindingFlags.NonPublic
        );

    private static readonly Dictionary<int, UpgradeSO> UpgradeById = 
        new Dictionary<int, UpgradeSO>();
    private static readonly Dictionary<string, IntVariable> CachedDice =
        new Dictionary<string, IntVariable>();

    private static readonly FieldInfo UpgradeIdField =
        typeof(UpgradeSO).GetField(
            "id",
            BindingFlags.Instance |
            BindingFlags.Public |
            BindingFlags.NonPublic
        );

    private static bool UpgradeIndexInitialized;

    public static EffectInterpretor FindActiveInterpreter()
    {
        if (cachedInterpreter != null &&
            cachedInterpreter.isActiveAndEnabled)
        {
            return cachedInterpreter;
        }

        cachedInterpreter = UnityEngine.Object.FindObjectOfType<EffectInterpretor>();

        if (cachedInterpreter == null || !cachedInterpreter.isActiveAndEnabled)
        {
            cachedInterpreter = null;
            return null;
        }

        return cachedInterpreter;
    }

    public static bool TryApplyUpgrade(
        EffectInterpretor interpretor,
        int upgradeId)
    {
        if (interpretor == null || !interpretor.isActiveAndEnabled)
            return false;

        if (InterpretUpgradeMethod == null)
        {
            Client.Log.LogError("[AP] Couldn't find EffectInterpretor.InterpretUpgrade()");
            return false;
        }

        UpgradeSO upgrade = FindUpgrade(upgradeId);

        if (upgrade == null)
            return false;

        try
        {
            InterpretUpgradeMethod.Invoke(
                interpretor,
                new object[] { upgrade }
            );

            return true;
        }
        catch (Exception ex)
        {
            Client.Log.LogError($"[AP] Failed to apply UpgradeSO with ID '{upgradeId}': {ex}"
            );
            return false;
        }
    }

    public static bool TryApplyDice(string variableName)
    {
        if (!CachedDice.TryGetValue(variableName, out IntVariable variable) ||
            variable == null)
        {
            variable = Resources
                .FindObjectsOfTypeAll<IntVariable>()
                .FirstOrDefault(x =>
                    x != null && x.name == variableName);

            if (variable == null)
            {
                Client.Log.LogError($"[AP] Couldn't find IntVariable '{variableName}'");

                return false;
            }

            CachedDice[variableName] = variable;
        }

        try
        {
            variable.Value++;

            return true;
        }
        catch (Exception ex)
        {
            Client.Log.LogError($"[AP] Failed to apply IntVariable '{variableName}': {ex}");

            return false;
        }
    }

    private static UpgradeSO FindUpgrade(int upgradeId)
    {
        BuildUpgradeIndex();

        if (UpgradeById.TryGetValue(upgradeId, out UpgradeSO upgrade))
        {
            if (upgrade != null)
                return upgrade;
        }

        Client.Log.LogError($"[AP] Couldn't find UpgradeSO with ID '{upgradeId}'");

        return null;
    }

    private static void BuildUpgradeIndex()
    {
        if (UpgradeIndexInitialized)
            return;

        if (UpgradeIdField == null)
        {
            Client.Log.LogError("[AP] Couldn't find UpgradeSO.id");
            return;
        }

        UpgradeSO[] upgrades = Resources.FindObjectsOfTypeAll<UpgradeSO>();

        HashSet<int> duplicateIds = new HashSet<int>();

        foreach (UpgradeSO upgrade in upgrades)
        {
            if (upgrade == null)
                continue;

            int id = (int)UpgradeIdField.GetValue(upgrade);

            if (duplicateIds.Contains(id))
                continue;

            if (UpgradeById.ContainsKey(id))
            {
                UpgradeById.Remove(id);
                duplicateIds.Add(id);

                Client.Log.LogError($"[AP] Duplicate UpgradeSO with ID: {id}");

                continue;
            }

            UpgradeById.Add(id, upgrade);
        }

        UpgradeIndexInitialized = true;
    }
}