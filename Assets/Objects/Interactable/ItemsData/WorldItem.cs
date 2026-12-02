using UnityEngine;

// Reprezentuje przedmiot lezacy w swiecie gry, ktory gracz moze podniesc.
public class WorldItem : MonoBehaviour
{

    [SerializeField] private ScriptableObject itemDataAsset;
    [SerializeField] private int stackCount = 1;

    [SerializeField] private GameObject poolRoot;

    public IItemData ItemData => itemDataAsset as IItemData;

    public int StackCount => stackCount;

    public GameObject PoolRoot => poolRoot != null ? poolRoot : gameObject;

    // Ustawiane przez WorldItemPoolManager.Release, gdy ten obiekt zostaje faktycznie
    // podniesiony przez gracza. Ten sam, pulowany obiekt bywa potem ponownie uzyty
    // jako model trzymany w rece (WeaponHolderController/ItemViewController) - wciaz
    // aktywny i wciaz z komponentem WorldItem, ale logicznie juz NIE lezy w swiecie.
    // WorldItemSaveDataProvider polega na tej fladze zamiast na samym GameObject.activeSelf.
    public bool IsPickedUp { get; private set; }

    public void MarkPickedUp()
    {
        IsPickedUp = true;
    }

    // Ustawia dane przedmiotu i liczbe sztuk. Uzywane przy spawnowaniu/upuszczaniu
    // przedmiotu w swiecie oraz przy aktualizacji resztek stacku na ziemi - w obu
    // przypadkach przedmiot na nowo staje sie obecnym w swiecie celem podniesienia.
    public void Initialize(IItemData item, int count)
    {
        itemDataAsset = item as ScriptableObject;
        stackCount = count;
        IsPickedUp = false;
    }

    private void Awake()
    {
        if (ItemData?.Prefab != null)
        {
            WorldItemPoolManager.Instance.RegisterExisting(PoolRoot, ItemData.Prefab);
        }
    }
}
