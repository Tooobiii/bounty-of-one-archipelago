using HarmonyLib;
using Steamworks;
using System;
using System.IO;
using System.Reflection;
using UnityEngine;

public static class APSaveManager
{
    private static string apDirectory;
    private static string apSaveFile;
    private static string apBackupDirectory;

    public static bool SwitchToAPSave()
    {
        try
        {
            Type type = typeof(FileSaveSystem);

            FieldInfo gameDataField =
                AccessTools.Field(type, "gameData");

            FieldInfo saveFileField =
                AccessTools.Field(type, "saveFile");

            FieldInfo backupField =
                AccessTools.Field(type, "backUpLocation");

            MethodInfo encryptMethod =
                AccessTools.Method(type, "EncryptDecrypt");

            if (gameDataField == null ||
                saveFileField == null ||
                backupField == null ||
                encryptMethod == null)
            {
                Client.Log.LogError("[AP] Couldn't find required FileSaveSystem members");
                return false;
            }

            string steamId = SteamManager.Initialized
                ? SteamUser.GetSteamID().ToString()
                : "NoSteam";

            apDirectory = Path.Combine(
                Application.persistentDataPath,
                "Archipelago",
                steamId
            );

            apBackupDirectory = Path.Combine(
                apDirectory,
                "Backups"
            );

            apSaveFile = Path.Combine(
                apDirectory,
                "gamedata.sav"
            );

            Directory.CreateDirectory(apDirectory);
            Directory.CreateDirectory(apBackupDirectory);

            object apData;

            if (File.Exists(apSaveFile))
            {
                string encrypted = File.ReadAllText(apSaveFile);

                string json = (string)encryptMethod.Invoke(
                    null,
                    new object[] { encrypted }
                );

                apData = JsonUtility.FromJson(
                    json,
                    gameDataField.FieldType
                );

                if (apData == null)
                    throw new Exception("[AP] Couldn't deserialize AP save");
            }
            else
            {
                apData = Activator.CreateInstance(gameDataField.FieldType);
            }

            saveFileField.SetValue(null, apSaveFile);
            backupField.SetValue(null, apBackupDirectory);
            gameDataField.SetValue(null, apData);

            FileSaveSystem.UpdateFile();

            return true;
        }
        catch (Exception ex)
        {
            Client.Log.LogError("[AP] Couldn't switch to save: " + ex);

            return false;
        }
    }
}