using UnityEngine;
using UnityEngine.InputSystem;

public class ColumnPuzzleInteractor : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactDistance = 3f;

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        if (Physics.Raycast(playerCamera.transform.position,
            playerCamera.transform.forward, out RaycastHit hit, interactDistance))
        {
            RotatingColumn column =
                hit.collider.GetComponentInParent<RotatingColumn>();

            column?.Rotate();
        }
    }
}