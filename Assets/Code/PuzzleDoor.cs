using UnityEngine;

public class PuzzleDoor : MonoBehaviour
{
    [Header("Level Settings")]
    public LevelManager levelManager;

    private GameObject winPanel; // ไม่ต้องลากใน Inspector แล้ว
    private bool isUnlocked = false;
    private bool isPlayerInside = false;
    private bool hasWon = false;

    public bool IsUnlocked => isUnlocked;

    void Start()
    {
        // ค้นหา Canvas แล้วหาลูกที่ชื่อ "WinPanel" อัตโนมัติ (หาเจอแม้จะซ่อน/ปิดอยู่)
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas != null)
        {
            Transform winTransform = canvas.transform.Find("WinPanel");
            if (winTransform != null)
            {
                winPanel = winTransform.gameObject;
                winPanel.SetActive(false); // มั่นใจว่าซ่อนไว้ตอนเริ่มเกม
            }
        }
    }

    public void UnlockDoor()
    {
        if (isUnlocked)
            return;

        isUnlocked = true;

        if (isPlayerInside)
        {
            ShowWinUI();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        isPlayerInside = true;

        if (isUnlocked)
        {
            ShowWinUI();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
        }
    }

    private void ShowWinUI()
    {
        if (hasWon)
            return;

        hasWon = true;

        if (levelManager == null)
            levelManager = LevelManager.Instance;

        if (levelManager != null)
        {
            levelManager.CompleteCurrentLevel();
        }

        if (winPanel != null)
        {
            winPanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            Debug.LogError("หาหน้าต่างชื่อ WinPanel ใน Canvas ไม่เจอ! เช็กตัวสะกดใน Hierarchy");
        }
    }
}