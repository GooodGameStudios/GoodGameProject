using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    [SerializeField] private RotatingColumn[] columns;
    [SerializeField] private HatchController hatch;

    private bool solved;

    public void CheckPuzzle()
    {
        if (solved) return;

        foreach (RotatingColumn column in columns)
            if (!column.IsCorrect) return;

        solved = true;
        hatch.Open();
    }
}