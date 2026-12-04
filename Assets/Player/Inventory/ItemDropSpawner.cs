using UnityEngine;

// Odpowiada za fizyczne umieszczenie przedmiotu w swiecie gry

public class ItemDropSpawner : MonoBehaviour
{
    [SerializeField] private float throwForce = 5f;
    [SerializeField] private float dropDistance = 1f;

    // Opcjonalny, recznie przypisany w inspektorze punkt wyrzutu - jesli ustawiony,
    // przedmiot spawnuje sie w jego pozycji, zamiast pozycji wyliczanej z origin.
    [SerializeField] private Transform spawnPosition;

    // Tworzy prefab przedmiotu przed danym punktem (origin), ustawia jego dane
    // (itemData/stackCount) i rzuca nim do przodu sila throwForce.
    public void Spawn(IItemData item, int stackCount, Transform origin)
    {
        if (item.Prefab == null) return;

        // origin to kamera gracza - jej forward ma pitch (gora/dol). Gdy gracz patrzy
        // w dol (np. na ekwipunek), pelny origin.forward wskazuje w ziemie i pozycja
        // spawnu wychodzi pod kamera - czyli pod/w graczu. Do samej pozycji liczymy
        // wiec kierunek tylko w plaszczyznie XZ, zeby przedmiot zawsze ladowal przed
        // graczem na wysokosci kamery, niezaleznie od pitcha.
        Vector3 flatForward = origin.forward;
        flatForward.y = 0f;
        if (flatForward.sqrMagnitude < 0.0001f) flatForward = origin.up;
        flatForward.Normalize();

        Vector3 targetPosition = spawnPosition != null
            ? spawnPosition.position
            : origin.position + flatForward * dropDistance;

        GameObject dropped = WorldItemPoolManager.Instance.Get(item.Prefab);
        dropped.transform.SetParent(null);
        dropped.transform.SetPositionAndRotation(targetPosition, origin.rotation);
        // Model mogl byc wczesniej zmniejszony do trzymania w rece (WeaponHolderController) -
        // przy wyrzuceniu do swiata przywracamy oryginalna skale z prefaba.
        dropped.transform.localScale = item.Prefab.transform.localScale;

        // Przekazanie informacji o przedmiocie i liczbie sztuk do nowo utworzonego obiektu.
        WorldItem worldItem = dropped.GetComponentInChildren<WorldItem>();
        if (worldItem != null)
        {
            worldItem.Initialize(item, stackCount);
        }

        // Przedmiot potrzebuje Rigidbody, aby mozna go bylo rzucic fizyka. Wiele prefabow
        // (np. materialy/ore) ma wlasny Rigidbody na dziecku, a nie na roocie - GetComponent
        // na samym roocie by go nie widzial i dodawalby drugi, zbedny Rigidbody.
        Rigidbody rb = dropped.GetComponentInChildren<Rigidbody>();
        if (rb == null)
        {
            rb = dropped.AddComponent<Rigidbody>();
        }

        // Przedmiot moze lezec w swiecie jako kinematyczny (np. zeby stal nieruchomo,
        // zanim zostanie podniesiony) - przy wyrzuceniu musi przestac byc kinematyczny,
        // inaczej AddForce nie zadziala.
        rb.isKinematic = false;

        // Wlacza Continuous Collision Detection na czas rzutu - przy duzej predkosci
        // (throwForce) domyslny, Discrete rb moze w jednym kroku fizyki przetunelowac
        // przez cienka geometrie (np. podloga/platforma w kopalni) i wyladowac pod nia.
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        // Kierunek rzutu liczymy z flatForward (bez pitcha kamery) - tak samo jak pozycje
        // spawnu - inaczej przy patrzeniu w dol impuls pchalby przedmiot wprost w ziemie.
        rb.AddForce(flatForward * throwForce, ForceMode.Impulse);
    }
}
