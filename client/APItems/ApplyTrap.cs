using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityAtoms.BaseAtoms;

public static class ApplyTrap
{
    private static bool isFreezingActive;
    private static bool isPacifistActive;

    private static PlayerData cachedPlayerData;
    private static DashHandler cachedDashHandler;
    private static HealthHandler cachedHealthHandler;

    private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly FieldInfo HealthField =
        typeof(HealthHandler).GetField("_health", PrivateInstance);
    private static readonly FieldInfo HealthChangeField =
        typeof(HealthHandler).GetField("_healthChangeValue", PrivateInstance);
    private static readonly FieldInfo HealthListenersField =
        typeof(HealthHandler).GetField("_healthChangeListener", PrivateInstance);
    private static readonly FieldInfo DashAmountField =
        typeof(DashHandler).GetField("_dashAmount", PrivateInstance);
    private static readonly FieldInfo DashIsDashingField =
        typeof(DashHandler).GetField("_isDashing", PrivateInstance);

    public static void HandleItem(long itemId)
    {
        switch (itemId)
        {
            case APItem.DamageTrap:
                ApplyDamageTrap();
                break;

            case APItem.FreezingTrap: // TODO Disable dashing?
                ApplyFreezingTrap();
                break;

            case APItem.PacifistTrap:
                ApplyPacifistTrap();
                break;

            case APItem.DashTrap:
                ApplyDashTrap();
                break;

            default:
                Client.Log.LogWarning($"[AP] Unknown trap ID: {itemId}");
                break;
        }
    }

    private static void ApplyDamageTrap(float damage = 1f)
    {
        HealthHandler handler = FindActiveHealthHandler();

        if (handler == null)
        {
            Client.Log.LogWarning("[AP] Couldn't find active player HealthHandler");
            return;
        }

        try
        {
            if (HealthField == null ||
                HealthChangeField == null ||
                HealthListenersField == null)
            {
                Client.Log.LogWarning("[AP] Couldn't find HealthHandler fields");
                return;
            }

            var health = HealthField.GetValue(handler) as FloatReference;
            var change = HealthChangeField.GetValue(handler) as FloatReference;
            var listeners = HealthListenersField.GetValue(handler)
                as List<VoidBaseEventReference>;

            if (health == null || change == null || listeners == null)
            {
                Client.Log.LogWarning("[AP] Couldn't find HealthHandler references");
                return;
            }

            if (listeners.Count <= 2 || listeners[2]?.Value == null)
            {
                Client.Log.LogWarning("[AP] Couldn't trigger health change");
                return;
            }

            float oldChange = change.Value;

            try
            {
                change.Value = -Mathf.Abs(damage);
                listeners[2].Value.Raise();
            }
            finally
            {
                change.Value = oldChange;
            }
        }
        catch (Exception ex)
        {
            Client.Log.LogError($"[AP] Damage Trap failed: {ex}");
        }
    }

    private static void ApplyFreezingTrap()
    {
        if (isFreezingActive)
            return;

        PlayerData playerData = FindActivePlayerData();

        if (playerData == null)
        {
            Client.Log.LogWarning("[AP] Couldn't find active PlayerData");
            return;
        }

        isFreezingActive = true;
        playerData.StartCoroutine(FreezingSequence(playerData));
    }

    private static void ApplyPacifistTrap()
    {
        if (isPacifistActive)
            return;

        PlayerData playerData = FindActivePlayerData();

        if (playerData == null)
        {
            Client.Log.LogWarning("[AP] Couldn't find active PlayerData");
            return;
        }

        isPacifistActive = true;
        playerData.StartCoroutine(PacifistSequence(playerData));
    }

    private static void ApplyDashTrap()
    {
        DashHandler dashHandler = FindActiveDashHandler();

        if (dashHandler == null)
        {
            Client.Log.LogWarning("[AP] Couldn't find active DashHandler");
            return;
        }

        dashHandler.StartCoroutine(ForceDashSequence(dashHandler));
    }

    private static IEnumerator FreezingSequence(PlayerData playerData)
    {
        float originalMoveSpeed = playerData.GetMoveSpeed();

        if (!SetFloatReferenceValue(playerData, "_moveSpd", 0f))
        {
            isFreezingActive = false;
            yield break;
        }

        yield return new WaitForSeconds(3f);

        if (playerData != null)
            SetFloatReferenceValue(playerData, "_moveSpd", originalMoveSpeed);

        isFreezingActive = false;
    }

    private static IEnumerator PacifistSequence(PlayerData playerData)
    {
        float originalDamage = playerData.GetDamage();
        float originalAttackSpeed = playerData.GetAttackSpeed();

        bool damageChanged = SetFloatReferenceValue(playerData, "_damage", 0f);
        bool attackSpeedChanged = SetFloatReferenceValue(playerData, "_atkSpeed", 0f);

        if (!damageChanged || !attackSpeedChanged)
        {
            if (damageChanged)
                SetFloatReferenceValue(playerData, "_damage", originalDamage);

            if (attackSpeedChanged)
                SetFloatReferenceValue(playerData, "_atkSpeed", originalAttackSpeed);

            isPacifistActive = false;
            yield break;
        }

        yield return new WaitForSeconds(5f);

        if (playerData != null)
        {
            SetFloatReferenceValue(playerData, "_damage", originalDamage);
            SetFloatReferenceValue(playerData, "_atkSpeed", originalAttackSpeed);
        }

        isPacifistActive = false;
    }

    private static IEnumerator ForceDashSequence(DashHandler dashHandler)
    {
        if (DashAmountField == null || DashIsDashingField == null)
        {
            Client.Log.LogWarning("[AP] Couldn't find DashHandler fields");
            yield break;
        }

        var amount = DashAmountField.GetValue(dashHandler)
            as UnityAtoms.BaseAtoms.IntReference;

        var isDashing = DashIsDashingField.GetValue(dashHandler)
            as UnityAtoms.BaseAtoms.BoolReference;

        if (amount == null || isDashing == null)
        {
            Client.Log.LogWarning("[AP] Couldn't find DashHandler references");
            yield break;
        }

        while (dashHandler != null &&
               dashHandler.isActiveAndEnabled &&
               amount.Value > 0)
        {
            while (dashHandler != null &&
                   dashHandler.isActiveAndEnabled &&
                   isDashing.Value)
            {
                yield return null;
            }

            if (dashHandler == null ||
                !dashHandler.isActiveAndEnabled ||
                amount.Value <= 0)
            {
                yield break;
            }

            dashHandler.ForceDash();

            if (!isDashing.Value)
            {
                Client.Log.LogWarning("[AP] Couldn't start dash");
                yield break;
            }

            while (dashHandler != null &&
                   dashHandler.isActiveAndEnabled &&
                   isDashing.Value)
            {
                yield return null;
            }

            yield return new WaitForSeconds(0.2f);
        }
    }

    private static PlayerData FindActivePlayerData()
    {
        if (cachedPlayerData != null && cachedPlayerData.isActiveAndEnabled)
            return cachedPlayerData;

        cachedPlayerData = UnityEngine.Object.FindObjectOfType<PlayerData>();

        return cachedPlayerData != null && cachedPlayerData.isActiveAndEnabled
            ? cachedPlayerData
            : null;
    }

    private static DashHandler FindActiveDashHandler()
    {
        if (cachedDashHandler != null && cachedDashHandler.isActiveAndEnabled)
            return cachedDashHandler;

        cachedDashHandler = UnityEngine.Object.FindObjectOfType<DashHandler>();

        return cachedDashHandler != null && cachedDashHandler.isActiveAndEnabled
            ? cachedDashHandler
            : null;
    }

    private static HealthHandler FindActiveHealthHandler()
    {
        if (cachedHealthHandler != null &&
            cachedHealthHandler.isActiveAndEnabled &&
            IsPlayerHealthHandler(cachedHealthHandler.transform))
        {
            return cachedHealthHandler;
        }

        cachedHealthHandler = null;

        var handlers = UnityEngine.Object.FindObjectsOfType<HealthHandler>(true);

        foreach (var handler in handlers)
        {
            if (handler == null ||
                handler is HealthHandlerEnemies ||
                !handler.isActiveAndEnabled ||
                !IsPlayerHealthHandler(handler.transform))
            {
                continue;
            }

            cachedHealthHandler = handler;
            return cachedHealthHandler;
        }

        return null;
    }

    private static bool IsPlayerHealthHandler(Transform transform)
    {
        for (Transform current = transform.parent;
             current != null;
             current = current.parent)
        {
            if (current.name == "PlayersInGame")
                return true;
        }

        return false;
    }

    private static bool SetFloatReferenceValue(
        object target,
        string fieldName,
        float value)
    {
        if (target == null)
            return false;

        var field = target.GetType().GetField(
            fieldName,
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic);

        if (field == null)
        {
            Client.Log.LogWarning($"[AP] Couldn't find field {fieldName}");
            return false;
        }

        var reference = field.GetValue(target);

        if (reference == null)
        {
            Client.Log.LogWarning($"[AP] Couldn't find reference of {fieldName}");
            return false;
        }

        var valueProperty = reference.GetType().GetProperty("Value");

        if (valueProperty == null || !valueProperty.CanWrite)
        {
            Client.Log.LogWarning($"[AP] Couldn't find value of {fieldName}");
            return false;
        }

        valueProperty.SetValue(reference, value);
        return true;
    }
}