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
        if (deposits.Length == 0) return;

        foreach (GoldDepositManager deposit in FindObjectsByType<GoldDepositManager>(FindObjectsSortMode.None))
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
                deposit.RestoreMinedRocks(savedDeposit.rocksDestroyed, savedDeposit.oreCollected);
                break;
            }

            if (!matched)
            {
                Debug.LogWarning($"[DepositSaveDataReceiver] {deposit.name} (id={sceneId.Id}): brak dopasowania w zapisie.");
            }
        }
    }
}
