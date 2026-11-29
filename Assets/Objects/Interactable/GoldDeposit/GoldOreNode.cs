using UnityEngine;

// Podlaczany pod Damageable.onDeath rudy zlota w zlozu - po wydobyciu zamienia
// ja w normalny podnoszalny WorldItem (fizyka + mozliwosc podniesienia),
// zamiast niszczyc obiekt jak kamienie w zlozu.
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
