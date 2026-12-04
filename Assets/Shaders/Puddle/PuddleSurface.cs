using UnityEngine;

// Pojedyncza kaluza w swiecie. Wlacza/wygasza fale (property "_WavesActive" w
// Puddle.shadergraph) na podstawie tego, czy gracz aktualnie stoi na jej
// colliderze (musi byc Trigger) - poza tym czasem kaluza jest plaska/bez fal.
// Punkt, z ktorego rozchodza sie kola (property "_RippleOrigin"), jest ustawiany
// na pozycje gracza w chwili wejscia - mesh musi byc standardowym Unity Plane
// (10x10, lokalnie od -5 do 5), bo na tym zakresie oparte jest przeliczenie UV.
// "_RippleTime" to lokalny zegar (zamiast globalnego Time w shaderze) - zerowany
// przy kazdym wejsciu, zeby obwiednia w shaderze ("_RippleDuration") mogla
// wygasic fale po ustalonym czasie od wejscia, a nie w nieskonczonosc.
[RequireComponent(typeof(Renderer))]
public class PuddleSurface : MonoBehaviour
{
    [SerializeField] private float fadeSpeed = 4f;

    private static readonly int WavesActiveId = Shader.PropertyToID("_WavesActive");
    private static readonly int RippleOriginId = Shader.PropertyToID("_RippleOrigin");
    private static readonly int RippleTimeId = Shader.PropertyToID("_RippleTime");

    private Renderer puddleRenderer;
    private MaterialPropertyBlock propertyBlock;
    private float targetActivity;
    private float currentActivity;
    private float rippleTimer;

    private void Awake()
    {
        puddleRenderer = GetComponent<Renderer>();
        propertyBlock = new MaterialPropertyBlock();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            targetActivity = 1f;
            rippleTimer = 0f;
            SetRippleOrigin(other.transform.position);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            targetActivity = 0f;
        }
    }

    private void Update()
    {
        rippleTimer += Time.deltaTime;

        bool activityChanged = !Mathf.Approximately(currentActivity, targetActivity);
        if (activityChanged)
        {
            currentActivity = Mathf.MoveTowards(currentActivity, targetActivity, fadeSpeed * Time.deltaTime);
        }

        puddleRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat(WavesActiveId, currentActivity);
        propertyBlock.SetFloat(RippleTimeId, rippleTimer);
        puddleRenderer.SetPropertyBlock(propertyBlock);
    }

    private void SetRippleOrigin(Vector3 worldPosition)
    {
        Vector3 local = transform.InverseTransformPoint(worldPosition);
        Vector2 uv = new Vector2((local.x + 5f) / 10f, (local.z + 5f) / 10f);

        puddleRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetVector(RippleOriginId, new Vector4(uv.x, uv.y, 0f, 0f));
        puddleRenderer.SetPropertyBlock(propertyBlock);
    }
}
