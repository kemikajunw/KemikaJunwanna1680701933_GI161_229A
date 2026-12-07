
using UnityEngine;

public class PuzzleDoor : MonoBehaviour
{
    [Header("Level Settings")]
    public LevelManager levelManager;

    private bool isUnlocked = false;
    private bool isPlayerInside = false;
    private bool isLoadingLevel = false;

    public bool IsUnlocked => isUnlocked;

    // เรียกเมื่อ Puzzle สำเร็จ
    public void UnlockDoor()
    {
        if (isUnlocked)
            return;

        isUnlocked = true;

        Debug.Log("Puzzle Solved! Door Unlocked!");

        if (isPlayerInside)
        {
            GoToNextLevel();
        }
    }

    // ตรวจจับผู้เล่นเข้าประตู
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger detected: " + other.name);

        if (!other.CompareTag("Player"))
        {
            Debug.Log("Object is not Player!");
            return;
        }

        Debug.Log("Player entered Door!");
        Debug.Log("Door unlocked status: " + isUnlocked);

        isPlayerInside = true;

        if (isUnlocked)
        {
            GoToNextLevel();
        }
        else
        {
            Debug.Log("Door is Locked!");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
        }
    }

    private void GoToNextLevel()
    {
        Debug.Log("GoToNextLevel called!");

        if (isLoadingLevel)
            return;

        if (levelManager == null)
            levelManager = LevelManager.Instance;

        if (levelManager == null)
        {
            Debug.LogError("LevelManager is missing!");
            return;
        }

        isLoadingLevel = true;

        levelManager.NextLevel();
    }
}