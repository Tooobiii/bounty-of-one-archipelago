using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Helpers;
using System;
using System.Threading.Tasks;

public class ArchipelagoConnection
{
    public ArchipelagoConnection(APItemHandler itemHandler)
    {
        this.itemHandler = itemHandler;
    }

    private ArchipelagoSession _session;
    private readonly APItemHandler itemHandler;

    private const string game = "Bounty of One";

    public bool IsConnected { get; private set; }
    private bool _isConnecting;
    private bool _isReceivingItems;
    private const string ProcessedItemCountKey = "AP_ProcessedItemCount";

    public async Task<bool> ConnectAsync(
        string server,
        string playerName,
        string password = null)
    {
        if (_isConnecting || IsConnected)
        {
            Client.Log.LogWarning("[AP] Already connected or connecting to Archipelago");
            return false;
        }

        _isConnecting = true;

        try
        {
            Client.Log.LogInfo($"[AP] Connecting to {server} as {playerName}...");

            ArchipelagoSession session = ArchipelagoSessionFactory.CreateSession(server);

            _session = session;

            LoginResult result = await Task.Run(() =>
                session.TryConnectAndLogin(
                    game,
                    playerName,
                    ItemsHandlingFlags.AllItems,
                    password: password
                )
            );

            if (!result.Successful)
            {
                LoginFailure failure = (LoginFailure)result;

                foreach (string error in failure.Errors)
                {
                    Client.Log.LogError($"[AP] Connection failed: {error}");
                }

                await session.Socket.DisconnectAsync();
                _session = null;
                return false;
            }

            LoginSuccessful success = (LoginSuccessful)result;

            if (!APSlotData.Load(success.SlotData))
            {
                Client.Log.LogError($"[AP] Connection failed, couldn't load SlotData.");
                await session.Socket.DisconnectAsync();
                _session = null;
                return false;
            }

            IsConnected = true;

            return true;
        }
        catch (Exception ex)
        {
            Client.Log.LogError($"[AP] Connection failed: {ex}");

            if (_session != null)
            {
                await _session.Socket.DisconnectAsync();
                _session = null;
            }

            IsConnected = false;
            _isReceivingItems = false;

            return false;
        }
        finally
        {
            _isConnecting = false;
        }
    }

    public void CheckConnectionState()
    {
        if (_session == null || !IsConnected)
            return;

        if (!_session.Socket.Connected)
        {
            IsConnected = false;
            _isReceivingItems = false;

            Client.Log.LogWarning("[AP] Connection to Archipelago lost");
        }
    }

    public void StartReceivingItems()
    {
        if (!IsConnected || _session == null)
            return;

        if (_isReceivingItems)
            return;

        _session.Items.ItemReceived += OnItemReceived;
        _isReceivingItems = true;

        OnItemReceived(_session.Items);
    }

    private void OnItemReceived(IReceivedItemsHelper helper)
    {
        if (!Client.IsMainThread)
        {
            Client.EnqueueMainThread(() => ProcessReceivedItems(helper));

            return;
        }

        ProcessReceivedItems(helper);
    }

    private void ProcessReceivedItems(IReceivedItemsHelper helper)
    {
        while (helper.Any())
        {
            var item = helper.PeekItem();

            if (item == null)
                return;

            int itemIndex = helper.AllItemsReceived.IndexOf(item);

            if (itemIndex < 0)
            {
                Client.Log.LogError("[AP] Couldn't determine item index");
                return;
            }

            int processedCount = FileSaveSystem.GetInt(ProcessedItemCountKey);

            if (itemIndex < processedCount)
            {
                helper.DequeueItem();
                continue;
            }

            if (itemIndex > processedCount)
            {
                Client.Log.LogError(
                    $"[AP] Item index mismatch: expected {processedCount}, got {itemIndex}"
                );
                return;
            }

            string itemName = helper.GetItemName(item.ItemId);

            bool dispatched = itemHandler.Dispatch(item.ItemId);

            if (!dispatched)
            {
                Client.Log.LogError($"[AP] Couldn't dispatch item: {itemName}");
                return;
            }

            helper.DequeueItem();

            FileSaveSystem.SaveInt(
                ProcessedItemCountKey,
                itemIndex + 1
            );

            Client.Log.LogInfo(
                $"[AP] Received item {itemName}, ID = {item.ItemId}, Player = {item.Player}"
            );
        }
    }

    public bool CompleteLocation(string locationName)
    {
        if (!IsConnected || _session == null)
        {
            Client.Log.LogWarning($"[AP] Couldn't check location {locationName}: Not connected");
            return false;
        }

        try
        {
            long locationId =
                _session.Locations.GetLocationIdFromName(
                    game,
                    locationName);

            Client.Log.LogInfo($"[AP] Checking location {locationName}, ID {locationId}");

            _session.Locations.CompleteLocationChecks(locationId);
            return true;
        }
        catch (Exception ex)
        {
            Client.Log.LogError(
                $"[AP] Couldn't check location {locationName}: {ex}"
            );

            return false;
        }
    }

    public void ReportGoal()
    {
        if (!IsConnected || _session == null)
            return;

        _session.SetGoalAchieved();
    }
}