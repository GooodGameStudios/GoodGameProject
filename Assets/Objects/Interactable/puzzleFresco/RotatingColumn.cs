using System.Collections;
using UnityEngine;

public class RotatingColumn : MonoBehaviour
{
    [SerializeField] private int correctTurn;
    [SerializeField] private float rotationDuration = 0.3f;
    [SerializeField] private PuzzleManager manager;

    private int currentTurn;
    private bool rotating;

    public bool IsCorrect => currentTurn == correctTurn;

    public void Rotate()
    {
        if (!rotating)
            StartCoroutine(RotateAnimation());
    }

    private IEnumerator RotateAnimation()
    {
        rotating = true;
        Quaternion start = transform.localRotation;
        Quaternion end = start * Quaternion.Euler(0, 90, 0);
        float timer = 0f;

        while (timer < rotationDuration)
        {
            timer += Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(start, end, timer / rotationDuration);
            yield return null;
        }

        transform.localRotation = end;
        currentTurn = (currentTurn + 1) % 4;
        rotating = false;

        manager.CheckPuzzle();
    }
}
