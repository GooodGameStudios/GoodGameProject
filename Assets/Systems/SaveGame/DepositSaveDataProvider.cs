using System;
using System.Collections.Generic;
using UnityEngine;

// Odpowiednik WorldItemSaveDataProvider, ale dla zloz (GoldDepositManager). Na
// zadanie GameSaver.OnSaveRequested skanuje scene i zglasza, ile kamieni zostalo
// wybitych w kazdym zlozu oznaczonym SceneObjectId - patrz WorldStateSaveData.deposits.
public class DepositSaveDataProvider : MonoBehaviour
{
    public static event Action<WorldStateSaveData> OnDepositsCaptured;

    private void OnEnable()
    {
        GameSaver.OnSaveRequested += HandleSaveRequested;
    }

    private void OnDisable()
    {
        GameSaver.OnSaveRequested -= HandleSaveRequested;
    }

    private void HandleSaveRequested()
    {
        OnDepositsCaptured?.Invoke(CaptureDepositsData());
    }

    private WorldStateSaveData CaptureDepositsData()
    {
        List<DepositSaveData> deposits = new();

        foreach (GoldDepositManager deposit in FindObjectsByType<GoldDepositManager>(FindObjectsSortMode.None))
        {
            if (!deposit.TryGetComponent(out SceneObjectId sceneId) || string.IsNullOrEmpty(sceneId.Id)) continue;

            deposits.Add(new DepositSaveData
            {
                id = sceneId.Id,
                rocksDestroyed = deposit.RocksDestroyed,
                oreCollected = deposit.OreCollected
            });
        }

        return new WorldStateSaveData { deposits = deposits.ToArray() };
    }
}
