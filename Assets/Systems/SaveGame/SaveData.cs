using UnityEngine;

// Korzen danych zapisu - wszystko, co trzeba zachowac miedzy sesjami gry,
// trafia tutaj jako kolejne pola (np. inventory, stan swiata) w kolejnych krokach.
[System.Serializable]
public class SaveData
{
    // Nazwa sceny, w ktorej gracz byl w momencie zapisu (SceneManager.GetActiveScene().name).
    public string sceneName;

    public PlayerSaveData player = new PlayerSaveData();

    public InventorySaveData inventory = new InventorySaveData();

    public WorldStateSaveData worldState = new WorldStateSaveData();
}

// Dane gracza potrzebne do przywrocenia jego stanu po wczytaniu zapisu.
[System.Serializable]
public class PlayerSaveData
{
    public Vector3 position;

    // Obrot korpusu gracza (yaw) - transform.rotation z PlayerMovement/CameraHandler.
    public Quaternion rotation;

    // Pochylenie kamery gora/dol - odpowiednik CameraHandler.cameraRotationX.
    public float cameraPitch;

    public float currentStamina;
}

// Zawartosc calego ekwipunku - jeden wpis na slot, w tej samej kolejnosci co Inventory.GetSlot.
[System.Serializable]
public class InventorySaveData
{
    public InventorySlotSaveData[] slots = new InventorySlotSaveData[0];
}

// Zawartosc jednego slotu. itemName == null/puste oznacza pusty slot.
[System.Serializable]
public class InventorySlotSaveData
{
    public string itemName;
    public int stackCount;
}

// Stan recznie rozstawionych obiektow swiata, identyfikowanych przez SceneObjectId -
// patrz WorldItemSaveDataProvider/Receiver i DepositSaveDataProvider/Receiver.
[System.Serializable]
public class WorldStateSaveData
{
    // true, jesli WorldItemSaveDataProvider byl obecny w scenie w chwili zapisu.
    // Odrozna "nic nie zostalo podniesione" (puste presentWorldItemIds, ale
    // sledzenie aktywne) od "sledzenie bylo wylaczone dla tego zapisu" - w drugim
    // przypadku WorldItemSaveDataReceiver nie powinien niczego usuwac ze swiata.
    public bool worldItemsTracked;

    // Id recznie rozstawionych WorldItem, ktore WCIAZ leza w swiecie w chwili zapisu.
    // Przedmiot, ktorego id nie jest na tej liscie, zostal juz podniesiony.
    public string[] presentWorldItemIds = new string[0];

    public DepositSaveData[] deposits = new DepositSaveData[0];
}

// Stan jednego zloza (GoldDepositManager) - liczba kamieni wybitych do chwili zapisu.
[System.Serializable]
public class DepositSaveData
{
    public string id;
    public int rocksDestroyed;

    // Czy ruda zostala faktycznie PODNIESIONA (nie tylko wydobyta) przed zapisem -
    // patrz GoldDepositManager.OreCollected. Odrozna to od sytuacji, w ktorej zloze
    // jest w pelni wydobyte, ale ruda nadal lezy nie podniesiona w swiecie.
    public bool oreCollected;
}
