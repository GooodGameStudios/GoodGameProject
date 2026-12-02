using UnityEngine;

// Pojedyncza kaluza w swiecie. Wlacza/wygasza fale (property "_WavesActive" w
// Puddle.shadergraph) na podstawie tego, czy gracz aktualnie stoi na jej
// colliderze (musi byc Trigger) - poza tym czasem kaluza jest plaska/bez fal.
[RequireComponent(typeof(Renderer))]
public class PuddleSurface : MonoBehaviour
{
    [SerializeField] private float fadeSpeed = 4f;

    private static readonly int WavesActiveId = Shader.PropertyToID("_WavesActive");

    private Renderer puddleRenderer;
    private MaterialPropertyBlock propertyBlock;
    private float targetActivity;
    private float currentActivity;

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
        if (Mathf.Approximately(currentActivity, targetActivity)) return;

        currentActivity = Mathf.MoveTowards(currentActivity, targetActivity, fadeSpeed * Time.deltaTime);

        puddleRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat(WavesActiveId, currentActivity);
        puddleRenderer.SetPropertyBlock(propertyBlock);
    }
}
