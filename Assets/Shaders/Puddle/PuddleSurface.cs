using System.Collections;
using UnityEngine;

// Kaluza stawiana recznie przez projektanta na scenie - nie generuje fali
// sama z siebie. Wywolaj TriggerRipple(pozycja), gdy kropla wody
// (WaterDropCollision) trafi w jej collider. Sterowana shaderem
// S_Puddle.shadergraph (property "_RippleCenter", "_RippleTime" i
// "_NoiseTime" - starsze "_RippleOrigin"/"_WavesActive" nie istnieja w tym
// grafie). Zanik glownej fali jest wbudowany w formule shadera przez
// (1 - _RippleTime). "_NoiseTime" steruje osobnym, ciaglym szumem (Gradient
// Noise) na powierzchni kaluzy - w grafie jest wygaszany/wlaczany przez dwa
// Smoothstepy, wiec ma sens dopiero jak dojdzie od 0 do ok. 0.6; tutaj jest
// trzymany na 0 przez caly czas trwania glownej fali i dopiero po jej
// zakonczeniu dogrywany do 1, zeby kaluza najpierw pokazala wyrazny splash,
// a potem osiadla w spokojne, lekko drgajace residuum. Mesh musi byc
// standardowym Unity Plane (10x10, lokalnie od -5 do 5), bo na tym zakresie
// oparte jest przeliczenie UV.
[RequireComponent(typeof(Renderer))]
public class PuddleSurface : MonoBehaviour
{
    [SerializeField] private float rippleDuration = 1f;
    [SerializeField] private float noiseFadeInDuration = 1f;

    private static readonly int RippleCenterId = Shader.PropertyToID("_RippleCenter");
    private static readonly int RippleTimeId = Shader.PropertyToID("_RippleTime");
    private static readonly int NoiseTimeId = Shader.PropertyToID("_NoiseTime");

    private Renderer puddleRenderer;
    private MaterialPropertyBlock propertyBlock;
    private Coroutine rippleCoroutine;

    private void Awake()
    {
        puddleRenderer = GetComponent<Renderer>();
        propertyBlock = new MaterialPropertyBlock();
    }

    public void TriggerRipple(Vector3 worldPosition)
    {
        if (rippleCoroutine != null)
        {
            StopCoroutine(rippleCoroutine);
        }

        Vector3 local = transform.InverseTransformPoint(worldPosition);
        Vector2 uv = new Vector2((local.x + 5f) / 10f, (local.z + 5f) / 10f);

        rippleCoroutine = StartCoroutine(PlayRippleThenNoise(uv));
    }

    private IEnumerator PlayRippleThenNoise(Vector2 uv)
    {
        puddleRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetVector(RippleCenterId, new Vector4(uv.x, uv.y, 0f, 0f));
        propertyBlock.SetFloat(NoiseTimeId, 0f);
        puddleRenderer.SetPropertyBlock(propertyBlock);

        float elapsed = 0f;
        while (elapsed < rippleDuration)
        {
            elapsed += Time.deltaTime;

            puddleRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetFloat(RippleTimeId, elapsed / rippleDuration);
            puddleRenderer.SetPropertyBlock(propertyBlock);

            yield return null;
        }

        elapsed = 0f;
        while (elapsed < noiseFadeInDuration)
        {
            elapsed += Time.deltaTime;

            puddleRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetFloat(NoiseTimeId, elapsed / noiseFadeInDuration);
            puddleRenderer.SetPropertyBlock(propertyBlock);

            yield return null;
        }

        rippleCoroutine = null;
    }
}
