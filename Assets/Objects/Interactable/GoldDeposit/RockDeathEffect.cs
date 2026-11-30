using System.Collections;
using UnityEngine;

// Podpiety recznie pod Damageable.onDeath (ten sam wzorzec co
// GoldDepositManager.NotifyRockDestroyed) - na tym samym GameObjeckie, ktory
// juz nosi Damageable/Highlightable/Renderer/Collider skaly. Po smierci: wlacza
// fizyke (odrzut + obrot), czeka na osiadanie przez fallDuration sekund, przez
// fadeDuration sekund zmniejsza alpha do 0, a potem usuwa obiekt - zamiast
// natychmiastowego Destroy w Damageable.
//
// Zywe skaly zostaja caly czas na oryginalnym Opaque materiale (zero problemow
// z sortowaniem transparentnych obiektow lezacych blisko siebie) - dopiero w
// momencie smierci ta JEDNA instancja przelacza sie na "dyingMaterial"
// (duplikat z Surface Type = Transparent, przygotowany w edytorze). Fade alpha
// idzie przez MaterialPropertyBlock, wiec nawet gdy kilka skal umiera naraz i
// dzieli ten sam dyingMaterial, kazda gasnie niezaleznie.
[RequireComponent(typeof(Renderer))]
public class RockDeathEffect : MonoBehaviour
{
    [SerializeField] private Material dyingMaterial;

    [SerializeField] private float minImpulse = 2f;
    [SerializeField] private float maxImpulse = 5f;
    [SerializeField] private float torqueRange = 5f;
    [SerializeField] private float rigidbodyMass = 10f;
    [SerializeField] private float rigidbodyDrag = 0.5f;
    [SerializeField] private float fallDuration = 2f;
    [SerializeField] private float fadeDuration = 1f;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    private Renderer rockRenderer;
    private MaterialPropertyBlock propertyBlock;
    private Color baseColor;

    private void Awake()
    {
        rockRenderer = GetComponent<Renderer>();
        propertyBlock = new MaterialPropertyBlock();
    }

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

        if (dyingMaterial != null)
        {
            rockRenderer.sharedMaterial = dyingMaterial;
            baseColor = dyingMaterial.GetColor(BaseColorId);
        }

        StartCoroutine(FallThenFade());
    }

    private IEnumerator FallThenFade()
    {
        yield return new WaitForSeconds(fallDuration);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            ApplyAlpha(Mathf.Lerp(baseColor.a, 0f, elapsed / fadeDuration));
            yield return null;
        }

        Destroy(gameObject);
    }

    private void ApplyAlpha(float alpha)
    {
        rockRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetColor(BaseColorId, new Color(baseColor.r, baseColor.g, baseColor.b, alpha));
        rockRenderer.SetPropertyBlock(propertyBlock);
    }
}
