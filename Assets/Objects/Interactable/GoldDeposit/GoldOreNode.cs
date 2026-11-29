using UnityEngine;

// Wywolywane przez GoldDepositManager, gdy ostatni kamien w zlozu zostaje
// zniszczony - ruda od razu wypada z zloza, zamieniajac sie w normalny
// podnoszalny WorldItem (fizyka + mozliwosc podniesienia).
public class GoldOreNode : MonoBehaviour
{
    [SerializeField] private ScriptableObject oreItemAsset;
    [SerializeField] private int stackCount = 1;
    [SerializeField] private Rigidbody oreRigidbody;

    public void OnMined()
    {
        if (oreRigidbody != null)
        {
            oreRigidbody.isKinematic = false;
        }

        WorldItem worldItem = gameObject.AddComponent<WorldItem>();
        worldItem.Initialize(oreItemAsset as IItemData, stackCount);
    }
}
