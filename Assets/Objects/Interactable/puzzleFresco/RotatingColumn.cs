using System.Collections;
using UnityEngine;

public class RotatingColumn : MonoBehaviour
{
    [SerializeField] private int correctTurn;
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

        while (timer < 0.5f)
        {
            timer += Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(start, end, timer / 0.5f);
            yield return null;
        }

        transform.localRotation = end;
        currentTurn = (currentTurn + 1) % 4;
        rotating = false;

        manager.CheckPuzzle();
    }
}
