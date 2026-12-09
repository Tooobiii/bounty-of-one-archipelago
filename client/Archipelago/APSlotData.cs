using System;
using System.Collections;
using System.Collections.Generic;

public static class APSlotData
{
    public static List<string> CharacterPool { get; private set; } = new List<string>();
    public static int ObjectCount { get; private set; }
    public static int UpgradeCount { get; private set; }
    public static int ObjectChance { get; private set; }
    public static int UpgradeChance { get; private set; }
    public static int RequiredInfamy { get; private set; }
    public static int RequiredCharacterCount { get; private set; }
    public static int MaxInfamy { get; private set; }
    public static int SheriffPity { get; private set; }

    public static bool IsLoaded { get; private set; }

    public static bool Load(IDictionary<string, object> slotData)
    {
        IsLoaded = false;

        try
        {
            UpgradeCount = Convert.ToInt32(slotData["upgrade_count"]);
            ObjectCount = Convert.ToInt32(slotData["object_count"]);
            UpgradeChance = Convert.ToInt32(slotData["upgrade_chance"]);
            ObjectChance = Convert.ToInt32(slotData["object_chance"]);
            RequiredInfamy = Convert.ToInt32(slotData["required_infamy"]);
            RequiredCharacterCount = Convert.ToInt32(slotData["required_character"]);
            MaxInfamy = Convert.ToInt32(slotData["max_infamy"]);
            SheriffPity = Convert.ToInt32(slotData["sheriff_pity"]);

            CharacterPool.Clear();

            if (slotData["character_pool"] is IEnumerable entries)
            {
                foreach (object entry in entries)
                {
                    if (entry != null)
                        CharacterPool.Add(entry.ToString());
                }
            }

            IsLoaded = true;
            return true;
        }
        catch (Exception ex)
        {
            Client.Log.LogError($"[AP] Couldn't load SlotData: {ex}");
            return false;
        }
    }
}