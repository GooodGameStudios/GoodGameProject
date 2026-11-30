using UnityEngine;

// Podpiety recznie pod Damageable.onDeath (ten sam wzorzec co
// GoldDepositManager.NotifyRockDestroyed) - na tym samym GameObjeckie, ktory
// juz nosi Damageable/Highlightable/Collider skaly. Po smierci: wlacza fizyke
// (odrzut + obrot), czeka na osiadanie przez lifetime sekund i usuwa obiekt -
// zamiast natychmiastowego Destroy w Damageable.
public class RockDeathEffect : MonoBehaviour
{
    [SerializeField] private float minImpulse = 2f;
    [SerializeField] private float maxImpulse = 5f;
    [SerializeField] private float torqueRange = 5f;
    [SerializeField] private float rigidbodyMass = 10f;
    [SerializeField] private float rigidbodyDrag = 0.5f;
    [SerializeField] private float lifetime = 3f;

    public void OnDeath()
    {
        Highlightable highlightable = GetComponent<Highlightable>();
        if (highlightable != null)
        {
            highlightable.LeaveGroup();
            highlightable.enabled = false;
        }

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();

        rb.mass = rigidbodyMass;
        rb.linearDamping = rigidbodyDrag;
        rb.isKinematic = false;

        rb.AddForce(Random.onUnitSphere * Random.Range(minImpulse, maxImpulse), ForceMode.Impulse);
        rb.AddTorque(Random.insideUnitSphere * torqueRange, ForceMode.Impulse);

        Destroy(gameObject, lifetime);
    }
}
