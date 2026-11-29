using UnityEngine;

// Odblokowuje rude zlota w zlozu, gdy wszystkie kamienie zostana zniszczone.
// Dopoki ruda jest zablokowana, jej Collider jest wylaczony - nie da sie jej
// wtedy ani podswietlic (PlayerInteractor), ani trafic (PlayerAttack).
public class GoldDepositManager : MonoBehaviour
{
    [SerializeField] private int rockCount;
    [SerializeField] private Collider goldOreCollider;

    private int rocksDestroyed;

    // Podlaczane w Inspectorze pod Damageable.onDeath kazdego kamienia w zlozu.
    public void NotifyRockDestroyed()
    {
        rocksDestroyed++;

        if (rocksDestroyed >= rockCount && goldOreCollider != null)
        {
            goldOreCollider.enabled = true;
        }
    }
}
