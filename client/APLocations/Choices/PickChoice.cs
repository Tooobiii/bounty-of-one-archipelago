using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class PickChoice
{
    private static int MaxInfamyLevel => APSlotData.MaxInfamy;

    // TODO Fully recreate Template instead
    private const string ItemTemplate = "HealthUpLegendary";

    private static Sprite APItemIcon;

    private const int FirstUpgradeId = -1000;
    private const int FirstObjectId = -2000;

    public static readonly List<UpgradeSO> APUpgradeItems = new();
    public static readonly List<UpgradeSO> APObjectItems = new();

    private static readonly Dictionary<int, List<UpgradeSO>>
        UpgradePools = new();

    private static readonly Dictionary<int, List<UpgradeSO>>
        ObjectPools = new();

    private static readonly Dictionary<UpgradeSO, LocationData>
        LocationByItem = new();

    private class LocationData
    {
        public int Infamy;
        public int Count;
        public bool IsObject;
        public string LocationName;
        public string PickedSaveKey;
        public string SentSaveKey;
    }

    public static void Initialize()
    {
        APUpgradeItems.Clear();
        APObjectItems.Clear();
        UpgradePools.Clear();
        ObjectPools.Clear();
        LocationByItem.Clear();

        LoadAPItemIcon();

        int objectAmount = APSlotData.ObjectCount;
        int upgradeAmount = APSlotData.UpgradeCount;

        UpgradeSO template = FindUpgrade(ItemTemplate);

        if (template == null)
        {
            Client.Log.LogError($"[AP] Couldn't find template {ItemTemplate}");
            return;
        }

        for (int infamy = 0; infamy <= MaxInfamyLevel; infamy++)
        {
            UpgradePools[infamy] = new List<UpgradeSO>();
            ObjectPools[infamy] = new List<UpgradeSO>();

            for (int count = 1; count <= upgradeAmount; count++)
            {
                CreateLocationItem(
                    template,
                    $"APUpgrade_Infamy{infamy}_{count}",
                    FirstUpgradeId - (infamy * upgradeAmount + count),
                    infamy,
                    count,
                    false);
            }

            for (int count = 1; count <= objectAmount; count++)
            {
                CreateLocationItem(
                    template,
                    $"APObject_Infamy{infamy}_{count}",
                    FirstObjectId - (infamy * objectAmount + count),
                    infamy,
                    count,
                    true);
            }
        }
    }

    private static void CreateLocationItem(
        UpgradeSO template,
        string itemName,
        int id,
        int infamy,
        int count,
        bool isObject)
    {

        UpgradeSO item = Object.Instantiate(template);

        item.name = itemName;
        item.sprite = APItemIcon;
        item.SetObjId(id);
        item.type = isObject ? EffectType.Object : EffectType.Upgrade;
        item.shouldNotAppearInGame = true;
        item.statsChange = new List<UpgradeSO.StatChange>();
        item.canBePickedMultipleTimes = false;
        item._superiorUpgrade = item;

        string locationName = isObject
            ? APLocation.Object(infamy, count)
            : APLocation.Upgrade(infamy, count);

        string prefix = isObject ? "Object" : "Upgrade";

        UpgradeLocalization.Apply(item, locationName);

        LocationData data = new LocationData
        {
            Infamy = infamy,
            Count = count,
            IsObject = isObject,
            LocationName = locationName,
            PickedSaveKey = $"AP_Location_Picked_{prefix}_{infamy}_{count}",
            SentSaveKey = $"AP_Location_Sent_{prefix}_{infamy}_{count}"
        };

        LocationByItem[item] = data;

        bool alreadyPicked = FileSaveSystem.GetInt(data.PickedSaveKey) == 1;

        if (alreadyPicked)
            return;

        if (isObject)
        {
            ObjectPools[infamy].Add(item);
            APObjectItems.Add(item);
        }
        else
        {
            UpgradePools[infamy].Add(item);
            APUpgradeItems.Add(item);
        }
    }

    public static bool TryGetAvailableItem(
        ChoiceType type,
        int currentInfamy,
        List<UpgradeSO> excluded,
        out UpgradeSO item)
    {
        item = null;

        Dictionary<int, List<UpgradeSO>> pools =
            type == ChoiceType.Object ? ObjectPools : UpgradePools;

        for (int infamy = Mathf.Clamp(currentInfamy, 0, MaxInfamyLevel);
             infamy >= 0;
             infamy--)
        {
            List<UpgradeSO> available = pools[infamy]
                .Where(x => x != null && !excluded.Contains(x))
                .ToList();

            if (available.Count == 0)
                continue;

            item = available[Random.Range(0, available.Count)];
            return true;
        }

        return false;
    }

    public static void RegisterPicked(UpgradeSO item)
    {
        if (item == null ||
            !LocationByItem.TryGetValue(item, out LocationData data))
            return;

        if (FileSaveSystem.GetInt(data.PickedSaveKey) == 1)
            return;

        FileSaveSystem.SaveInt(data.PickedSaveKey, 1);

        if (data.IsObject)
        {
            ObjectPools[data.Infamy].Remove(item);
            APObjectItems.Remove(item);
        }
        else
        {
            UpgradePools[data.Infamy].Remove(item);
            APUpgradeItems.Remove(item);
        }

        APLocationCheck.Trigger(data.LocationName);
    }

    private static void LoadAPItemIcon()
    {
        var assembly = typeof(PickChoice).Assembly;

        using (Stream stream = assembly.GetManifestResourceStream(
            "BountyOfOneAP.APLocations.Choices.sprite.png"))
        {
            if (stream == null)
            {
                Client.Log.LogError("[AP] Couldn't find icon");
                return;
            }

            byte[] imageData = new byte[stream.Length];
            stream.Read(imageData, 0, imageData.Length);

            Texture2D texture = new Texture2D(2, 2);

            if (!texture.LoadImage(imageData))
            {
                Client.Log.LogError("[AP] Couldn't load icon");
                Object.Destroy(texture);
                return;
            }

            APItemIcon = Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f)
            );

            APItemIcon.name = "ArchipelagoIcon";
        }
    }

    // TODO Remove after we recreated our own template
    private static UpgradeSO FindUpgrade(string name)
    {
        return Resources.FindObjectsOfTypeAll<UpgradeSO>()
            .FirstOrDefault(x => x != null && x.name == name);
    }
}