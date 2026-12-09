using System;
using UnityEngine.Localization.Settings;

public static class UpgradeLocalization
{
    private static readonly Guid NameTableGuid =
        new Guid("7085bfbe-a024-95a4-0978-0cd09bb67b9c");

    private static readonly Guid DescriptionTableGuid =
        new Guid("94d50250-5278-15c4-39ac-73742e16bce1");

    public static void Apply(
        UpgradeSO item,
        string locationName)
    {
        if (item == null)
            return;

        var nameTable = LocalizationSettings.StringDatabase
            .GetTable(NameTableGuid);

        var descriptionTable = LocalizationSettings.StringDatabase
            .GetTable(DescriptionTableGuid);

        if (nameTable == null || descriptionTable == null)
        {
            Client.Log.LogError("[AP] Couldn't load localization tables");
            return;
        }

        string nameKey = item.name + "_AP_Name";
        string descriptionKey = item.name + "_AP_Description";

        nameTable.AddEntry(nameKey, locationName);

        descriptionTable.AddEntry(
            descriptionKey,
            "Item from another world"
        );

        item._name.SetReference(
            NameTableGuid,
            nameKey
        );

        item._description.SetReference(
            DescriptionTableGuid,
            descriptionKey
        );
    }
}