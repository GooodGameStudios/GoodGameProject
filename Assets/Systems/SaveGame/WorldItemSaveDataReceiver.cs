using System.Collections.Generic;
using UnityEngine;

// Odpowiednik InventorySaveDataReceiver, ale dla recznie rozstawionych WorldItem.
// Nasluchuje SaveDataLoader.OnSaveDataLoaded i usuwa ze swiata kazdy oznaczony
// SceneObjectId przedmiot, ktorego id nie znalazlo sie w zapisanej liscie
// "wciaz obecnych" - taki przedmiot zostal podniesiony przed zapisem.
public class WorldItemSaveDataReceiver : MonoBehaviour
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
        ApplyWorldItemsData(data.worldState);
    }

    private void ApplyWorldItemsData(WorldStateSaveData worldState)
    {
        // worldItemsTracked == false oznacza, ze WorldItemSaveDataProvider nie byl
        // obecny w scenie w chwili zapisu - nie usuwamy wtedy niczego, w odroznieniu
        // od "tracked == true, ale lista pusta", co oznacza, ze wszystko juz podniesiono.
        if (worldState == null || !worldState.worldItemsTracked) return;

        HashSet<string> presentIdSet = new(worldState.presentWorldItemIds ?? new string[0]);

        foreach (WorldItem worldItem in FindObjectsByType<WorldItem>(FindObjectsSortMode.None))
        {
            if (!worldItem.TryGetComponent(out SceneObjectId sceneId) || string.IsNullOrEmpty(sceneId.Id)) continue;
            if (presentIdSet.Contains(sceneId.Id)) continue;

            // Id nie wystapilo w zapisie jako "wciaz obecny" - przedmiot zostal
            // juz podniesiony przed zapisem, usuwamy go dokladnie tak jak przy
            // normalnym podniesieniu (patrz PlayerItemPickup.TryPickUpTarget).
            WorldItemPoolManager.Instance.Release(worldItem.gameObject);
        }
    }
}
