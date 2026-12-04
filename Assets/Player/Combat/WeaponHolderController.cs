using UnityEngine;

// Pokazuje model aktywnie wybranej broni/narzedzia w WeaponHolder - sockecie
// osadzonym w rigu rak (f_hands_01), ktory porusza sie wraz z animacjami.
// Dziala tylko dla przedmiotow typu WeaponData - inne przedmioty nie trafiaja do reki.
public class WeaponHolderController : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private Transform weaponHolder;

    private GameObject currentView;

    // Gdy przechodzimy na slot bez broni, model nie jest usuwany od razu -
    // czeka na zakonczenie animacji chowania (HidePickaxeStateBehaviour).
    private bool pendingClear;

    private void OnEnable()
    {
        Inventory.OnActiveSlotSelected += HandleActiveSlotSelected;
        Inventory.OnItemAdded += HandleItemAdded;
        Inventory.OnItemRemoved += HandleItemRemoved;
        HidePickaxeStateBehaviour.OnHidePickaxeFinished += ClearPendingView;
        PullPickaxeStateBehaviour.OnPullPickaxeStarted += HandlePullPickaxeStarted;
        PickUpStateBehaviour.OnPickUpStarted += HandlePickUpStarted;
        PlayerItemPickup.OnHeldItemDropped += ClearPendingView;
    }

    private void OnDisable()
    {
        Inventory.OnActiveSlotSelected -= HandleActiveSlotSelected;
        Inventory.OnItemAdded -= HandleItemAdded;
        Inventory.OnItemRemoved -= HandleItemRemoved;
        HidePickaxeStateBehaviour.OnHidePickaxeFinished -= ClearPendingView;
        PullPickaxeStateBehaviour.OnPullPickaxeStarted -= HandlePullPickaxeStarted;
        PickUpStateBehaviour.OnPickUpStarted -= HandlePickUpStarted;
        PlayerItemPickup.OnHeldItemDropped -= ClearPendingView;
    }

    private void HandleActiveSlotSelected(int slotIndex) => RefreshView();

    // Lapie przypadek podmiany zawartosci aktywnego slotu (np. podniesienie
    // nowej broni z ziemi w miejsce trzymanej), bez zmiany samego indeksu slotu.
    private void HandleItemAdded(int slotIndex, InventorySlot slot)
    {
        if (slotIndex == inventory.ActiveSlotIndex) RefreshView();
    }

    private void HandleItemRemoved(int slotIndex)
    {
        if (slotIndex == inventory.ActiveSlotIndex) RefreshView();
    }

    private void RefreshView()
    {
        InventorySlot slot = inventory.ActiveSlot;
        if (slot?.Item is not WeaponData weapon || weapon.Prefab == null)
        {
            // Nic nowego do pokazania - jesli w reku juz byl model, usuwamy go
            // dopiero gdy animacja chowania pickaxe faktycznie sie zakonczy.
            pendingClear = currentView != null;
            return;
        }

        pendingClear = false;

        // Rece juz trzymaja jakas bron - dla samej zamiany nie ma animacji wyciagania,
        // wiec podmieniamy model natychmiast.
        if (currentView != null)
        {
            ShowWeapon(weapon.Prefab);
        }

        // Rece sa puste - model pojawi sie dopiero na starcie animacji wyciagania
        // (patrz HandlePullPickaxeStarted), ktora wtedy sama odczyta aktualny stan
        // ekwipunku - zamiast zapamietywac go tutaj, co przy szybkim przelaczaniu
        // slotow moglo rozjechac sie z tym, co faktycznie jest juz wybrane w chwili,
        // gdy animacja startuje.
    }

    // Uruchamiane, gdy animacja "pulling_out_pickaxe" faktycznie sie zaczyna (PullPickaxeStateBehaviour).
    // Jesli model juz istnieje, byl tylko schowany na czas innej animacji (np. pick_up -
    // patrz HandlePickUpStarted) - wystarczy go z powrotem wlaczyc. Jesli nie istnieje (rece byly
    // puste), odczytujemy aktualnie wybrany slot na zywo, zamiast korzystac z wartosci zapamietanej
    // w chwili wcisniecia klawisza - przy szybkim przelaczaniu slotow mogloby to byc juz nieaktualne.
    private void HandlePullPickaxeStarted()
    {
        if (currentView != null)
        {
            currentView.SetActive(true);
            return;
        }

        if (inventory.ActiveSlot?.Item is WeaponData weapon && weapon.Prefab != null)
        {
            ShowWeapon(weapon.Prefab);
        }
    }

    // Uruchamiane, gdy animacja "pick_up" faktycznie sie zaczyna (PickUpStateBehaviour) - kilof
    // nie powinien byc widoczny w reku w trakcie podnoszenia przedmiotu z ziemi. Model nie jest
    // usuwany (jak przy chowaniu bron), tylko chwilowo wylaczany - wraca w HandlePullPickaxeStarted.
    private void HandlePickUpStarted()
    {
        if (currentView != null) currentView.SetActive(false);
    }

    // Usuwa czekajacy model, gdy animacja "hiding_pickaxe" dobiegnie konca (HidePickaxeStateBehaviour)
    // albo gdy trzymany przedmiot zostaje fizycznie wyrzucony w swiat (PlayerItemPickup.OnHeldItemDropped) -
    // w drugim przypadku bez tego model byby widoczny jednoczesnie w reku i juz lezacy/lecacy w swiecie.
    private void ClearPendingView()
    {
        if (!pendingClear) return;

        ClearCurrentView();
        pendingClear = false;
    }

    private void ShowWeapon(GameObject prefab)
    {
        ClearCurrentView();

        currentView = WorldItemPoolManager.Instance.Get(prefab);
        currentView.transform.SetParent(weaponHolder);
        currentView.transform.localPosition = Vector3.zero;
        currentView.transform.localRotation = Quaternion.identity;
        // W rece model jest mniejszy niz w swiecie (patrz ItemDropSpawner, ktory
        // przywraca oryginalna skale prefaba przy wyrzuceniu).
        currentView.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
    }

    private void ClearCurrentView()
    {
        if (currentView == null) return;

        WorldItemPoolManager.Instance.Release(currentView);
        currentView = null;
    }
}
