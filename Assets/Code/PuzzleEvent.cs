
using UnityEngine;
using UnityEngine.Events;

public class PuzzleEvent : MonoBehaviour
{
    [Header("Puzzle Settings")]
    public bool isSolved = false;

    [Header("Actions On Solved")]
    public UnityEvent onPuzzleSolved;

    public void SolvePuzzle()
    {
        if (isSolved)
            return;

        isSolved = true;

        Debug.Log("Puzzle Solved!");

        // เรียกทุก Action ที่กำหนดไว้
        onPuzzleSolved.Invoke();
    }
}