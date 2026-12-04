using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Zapisuje aktualny stan gry (scena + gracz) do jedynego zapisu na dysku.
// Podpinany pod przyciski UI (np. "Save" w menu pauzy). Nie trzyma zadnej
// referencji do gracza - wysyla tylko zadanie zapisu eventem i czeka na
// odpowiedz z danymi od PlayerSaveDataProvider (patrz HandlePlayerDataCaptured).
public class GameSaver : MonoBehaviour
{
    // Wysylane po wcisnieciu przycisku "Save" - sygnal, ze gracz chce zapisac gre.
    public static event Action OnSaveRequested;

    private void OnEnable()
    {
        PlayerSaveDataProvider.OnPlayerDataCaptured += HandlePlayerDataCaptured;
        InventorySaveDataProvider.OnInventoryDataCaptured += HandleInventoryDataCaptured;
        WorldItemSaveDataProvider.OnWorldItemsCaptured += HandleWorldItemsCaptured;
        DepositSaveDataProvider.OnDepositsCaptured += HandleDepositsCaptured;
    }

    private void OnDisable()
    {
        PlayerSaveDataProvider.OnPlayerDataCaptured -= HandlePlayerDataCaptured;
        InventorySaveDataProvider.OnInventoryDataCaptured -= HandleInventoryDataCaptured;
        WorldItemSaveDataProvider.OnWorldItemsCaptured -= HandleWorldItemsCaptured;
        DepositSaveDataProvider.OnDepositsCaptured -= HandleDepositsCaptured;
    }

    // Wypelniane synchronicznie w ramach OnSaveRequested?.Invoke() w SaveGame -
    // kazdy provider odpowiada wlasnymi danymi, zanim zapis trafi na dysk.
    private PlayerSaveData capturedPlayerData;
    private InventorySaveData capturedInventoryData;
    private string[] capturedPresentWorldItemIds;
    private DepositSaveData[] capturedDeposits;
    private bool playerDataWasCaptured;
    private bool worldItemsWereCaptured;

    // Podpinane pod przycisk "Save" w UI.
    public void SaveGame()
    {
        playerDataWasCaptured = false;
        capturedInventoryData = null;
        capturedPresentWorldItemIds = null;
        capturedDeposits = null;
        worldItemsWereCaptured = false;

        OnSaveRequested?.Invoke();

        if (!playerDataWasCaptured)
        {
            Debug.LogWarning("Nikt nie odpowiedzial na zadanie zapisu - sprawdz, czy PlayerSaveDataProvider jest obecny i aktywny w scenie.");
            return;
        }

        SaveData data = new SaveData
        {
            sceneName = SceneManager.GetActiveScene().name,
            player = capturedPlayerData,
            // InventorySaveDataProvider/WorldItemSaveDataProvider/DepositSaveDataProvider
            // sa opcjonalne - ich brak w scenie nie blokuje zapisu.
            inventory = capturedInventoryData ?? new InventorySaveData(),
            worldState = new WorldStateSaveData
            {
                worldItemsTracked = worldItemsWereCaptured,
                presentWorldItemIds = capturedPresentWorldItemIds ?? new string[0],
                deposits = capturedDeposits ?? new DepositSaveData[0]
            }
        };

        SaveSystem.Save(data);
    }

    private void HandlePlayerDataCaptured(PlayerSaveData playerData)
    {
        playerDataWasCaptured = true;
        capturedPlayerData = playerData;
    }

    private void HandleInventoryDataCaptured(InventorySaveData inventoryData)
    {
        capturedInventoryData = inventoryData;
    }

    private void HandleWorldItemsCaptured(WorldStateSaveData worldItemsData)
    {
        worldItemsWereCaptured = true;
        capturedPresentWorldItemIds = worldItemsData.presentWorldItemIds;
    }

    private void HandleDepositsCaptured(WorldStateSaveData depositsData)
    {
        capturedDeposits = depositsData.deposits;
    }
}
