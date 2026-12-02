using UnityEngine;

// Pojedyncza kaluza w swiecie - trzyma bufor ostatnich "uderzen" (krokow), ktore
// PuddleRippleEmitter przekazuje jako fale rozchodzace sie na powierzchni. Fale
// trafiaja do materialu przez MaterialPropertyBlock (_Ripple0.._Ripple3), zeby
// kazda kaluza miala wlasny, niezalezny stan nawet przy wspoldzielonym materiale.
[RequireComponent(typeof(Renderer))]
public class PuddleSurface : MonoBehaviour
{
    private const int MaxRipples = 4;

    private static readonly int[] RippleIds =
    {
        Shader.PropertyToID("_Ripple0"),
        Shader.PropertyToID("_Ripple1"),
        Shader.PropertyToID("_Ripple2"),
        Shader.PropertyToID("_Ripple3"),
    };

    private Renderer puddleRenderer;
    private MaterialPropertyBlock propertyBlock;
    private int nextRippleIndex;

    private void Awake()
    {
        puddleRenderer = GetComponent<Renderer>();
        propertyBlock = new MaterialPropertyBlock();

        // Startowe czasy daleko w przeszlosci, zeby shader na starcie nie rysowal
        // fali z domyslnego (0,0,0,0) - roznica czasu wyszlaby wtedy ujemna/bliska 0.
        puddleRenderer.GetPropertyBlock(propertyBlock);
        foreach (int id in RippleIds)
        {
            propertyBlock.SetVector(id, new Vector4(0f, 0f, -1000f, 0f));
        }
        puddleRenderer.SetPropertyBlock(propertyBlock);
    }

    // Wywolywane przez PuddleRippleEmitter, gdy cos wejdzie w te kaluze. worldPosition
    // jest konwertowane do przestrzeni lokalnej kaluzy, zeby fala dzialala niezaleznie
    // od obrotu/skali/pozycji konkretnego mesha w scenie (patrz Position (Object Space)
    // w shaderze kaluzy, ktory uzywa tych samych lokalnych wspolrzednych XZ).
    public void AddRipple(Vector3 worldPosition)
    {
        Vector3 local = transform.InverseTransformPoint(worldPosition);

        puddleRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetVector(RippleIds[nextRippleIndex], new Vector4(local.x, local.z, Time.time, 0f));
        puddleRenderer.SetPropertyBlock(propertyBlock);

        nextRippleIndex = (nextRippleIndex + 1) % MaxRipples;
    }
}
