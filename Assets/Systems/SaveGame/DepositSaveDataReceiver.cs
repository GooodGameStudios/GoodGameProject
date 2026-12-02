using UnityEngine;

// Odpowiednik WorldItemSaveDataReceiver, ale dla zloz (GoldDepositManager).
// Nasluchuje SaveDataLoader.OnSaveDataLoaded i przywraca kazdemu zlozu oznaczonemu
// SceneObjectId liczbe wybitych kamieni zapisana przed wczytaniem.
public class DepositSaveDataReceiver : MonoBehaviour
{
    private void OnEnable()
    {
        SaveDataLoader.OnSaveDataLoaded += HandleSaveDataLoaded;
    }

    private void OnDisable()
    {
        SaveDataLoader.OnSaveDataLoaded -= HandleSaveDataLoaded;
    }

    private void HandleSaveDataLoaded(SaveData data)
    {
        ApplyDepositsData(data.worldState);
    }

    private void ApplyDepositsData(WorldStateSaveData worldState)
    {
        DepositSaveData[] deposits = worldState?.deposits ?? new DepositSaveData[0];
        Debug.Log($"[DepositSaveDataReceiver] zapisanych zloz: {deposits.Length}");
        if (deposits.Length == 0) return;

        GoldDepositManager[] foundDeposits = FindObjectsByType<GoldDepositManager>(FindObjectsSortMode.None);
        Debug.Log($"[DepositSaveDataReceiver] znalezionych GoldDepositManager w scenie: {foundDeposits.Length}");

        foreach (GoldDepositManager deposit in foundDeposits)
        {
            if (!deposit.TryGetComponent(out SceneObjectId sceneId) || string.IsNullOrEmpty(sceneId.Id))
            {
                Debug.LogWarning($"[DepositSaveDataReceiver] {deposit.name}: brak SceneObjectId lub puste id - pomijam.");
                continue;
            }

            bool matched = false;
            foreach (DepositSaveData savedDeposit in deposits)
            {
                if (savedDeposit.id != sceneId.Id) continue;

                matched = true;
                Debug.Log($"[DepositSaveDataReceiver] {deposit.name} (id={sceneId.Id}): przywracam rocksDestroyed={savedDeposit.rocksDestroyed}");
                deposit.RestoreMinedRocks(savedDeposit.rocksDestroyed);
                break;
            }

            if (!matched)
            {
                Debug.LogWarning($"[DepositSaveDataReceiver] {deposit.name} (id={sceneId.Id}): brak dopasowania w zapisie.");
            }
        }
    }
}
