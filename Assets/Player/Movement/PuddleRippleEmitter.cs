using UnityEngine;

// Wykrywa, kiedy gracz stawia krok w kaluzy, i przekazuje pozycje uderzenia do
// PuddleSurface pod nim. Osobny skrypt od Footsteps.cs (ktorego nie da sie tu
// edytowac - plik jest zapisany w kodowaniu innym niz UTF-8), ale powtarza ten
// sam rytm krokow co Footsteps.PlayFootsteps, zeby fale pojawialy sie w tej samej
// chwili co dzwiek kroku.
public class PuddleRippleEmitter : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private LayerMask puddleLayer;
    [SerializeField] private float raycastDistance = 1.5f;

    private float lastRippleTime;

    private void Update()
    {
        if (!playerMovement.IsMoving) return;

        float stepInterval = playerMovement.isRunning ? 0.25f : 0.45f;
        if (Time.time - lastRippleTime < stepInterval) return;

        lastRippleTime = Time.time;
        TryEmitRipple();
    }

    private void TryEmitRipple()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit,
            raycastDistance, puddleLayer, QueryTriggerInteraction.Collide))
        {
            if (hit.collider.TryGetComponent(out PuddleSurface puddle))
            {
                puddle.AddRipple(hit.point);
            }
        }
    }
}
