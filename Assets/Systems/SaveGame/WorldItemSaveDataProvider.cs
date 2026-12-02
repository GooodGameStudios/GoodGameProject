using System;
using System.Collections.Generic;
using UnityEngine;

// Odpowiednik PlayerSaveDataProvider/InventorySaveDataProvider, ale dla recznie
// rozstawionych WorldItem. Na zadanie GameSaver.OnSaveRequested skanuje scene i
// zglasza, ktore oznaczone SceneObjectId przedmioty wciaz leza w swiecie (nie
// zostaly jeszcze podniesione) - patrz WorldStateSaveData.presentWorldItemIds.
public class WorldItemSaveDataProvider : MonoBehaviour
{
    public static event Action<WorldStateSaveData> OnWorldItemsCaptured;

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
        OnWorldItemsCaptured?.Invoke(CaptureWorldItemsData());
    }

    private WorldStateSaveData CaptureWorldItemsData()
    {
        List<string> presentIds = new();

        // FindObjectsByType domyslnie zwraca tylko aktywne obiekty - podniesiony
        // przedmiot przechodzi przez WorldItemPoolManager.Release (deaktywacja),
        // wiec sam wypada z tego skanu, bez potrzeby osobnego sledzenia zdarzen.
        foreach (WorldItem worldItem in FindObjectsByType<WorldItem>(FindObjectsSortMode.None))
        {
            if (worldItem.TryGetComponent(out SceneObjectId sceneId) && !string.IsNullOrEmpty(sceneId.Id))
            {
                presentIds.Add(sceneId.Id);
            }
        }

        return new WorldStateSaveData { presentWorldItemIds = presentIds.ToArray() };
    }
}
