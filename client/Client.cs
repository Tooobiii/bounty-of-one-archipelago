using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;


[BepInPlugin(
    "zohma.ap_client",
    "Bounty of One AP Client",
    "0.1.0"
)]

public class Client : BaseUnityPlugin
{
    internal static ManualLogSource Log;
    public static ArchipelagoConnection APConnection
    {
        get;
        private set;
    }
    private APItemHandler itemHandler;

    private static readonly ConcurrentQueue<Action> MainThreadQueue = new ConcurrentQueue<Action>();
    private static int mainThreadId;
    internal static bool IsMainThread => Thread.CurrentThread.ManagedThreadId == mainThreadId;
    private const int MaxActionsPerFrame = 50;


    private void Awake()
    {
        Log = Logger;
        mainThreadId = Thread.CurrentThread.ManagedThreadId;

        InitializeHarmony();

        if (!APSaveManager.SwitchToAPSave())
        {
            Log.LogError("[AP] Could not create separate AP Save");
            return;
        }

        InitializeArchipelago();
    }

    private void InitializeHarmony()
    {
        Harmony harmony = new Harmony("zohma.ap_client");
        harmony.PatchAll();
    }

    private void InitializeArchipelago()
    {
        itemHandler = new APItemHandler();
        APConnection = new ArchipelagoConnection(itemHandler);
    }

    // Force main thread execution for items
    internal static void EnqueueMainThread(Action action)
    {
        if (action == null)
            return;

        MainThreadQueue.Enqueue(action);
    }


    private void Update()
    {
        for (int i = 0; i < MaxActionsPerFrame; i++)
        {
            if (!MainThreadQueue.TryDequeue(out Action action))
                break;

            try
            {
                action();
            }
            catch (Exception ex)
            {
                Log.LogError($"[AP] Main thread action failed: {ex}");
            }
        }

        APConnectMenu.RenameOriginalButton();
        APConnection?.CheckConnectionState();
    }

    public static async Task<bool> ConnectToArchipelago(
        string server,
        string playerName,
        string password)
    {
        if (APConnection == null)
        {
            Log.LogError("[AP] APConnection is null");
            return false;
        }

        bool connected = await APConnection.ConnectAsync(
            server,
            playerName,
            password
        );

        if (!connected)
        {
            Log.LogError("[AP] Connection failed");
            return false;
        }

        CharacterPool.Apply();
        PickChoice.Initialize();
        APLocationCheck.SendPendingLocations();

        UnlockSheriff.LoadUnlockedSheriffs();
        ApplyProgressive.LoadProgressives();
        ApplyPermanentUpgrade.LoadUpgrades();
        APVictory.LoadVictory();

        APConnection.StartReceivingItems();

        return true;
    }
}