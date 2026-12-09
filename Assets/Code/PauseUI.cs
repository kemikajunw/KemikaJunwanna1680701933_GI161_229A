using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseUI : MonoBehaviour
{
    [Header("Next Level Setting")]
    public string nextLevelScene; // พิมพ์ชื่อด่านถัดไปใน Inspector ได้เลย

    private GameObject panel;
    private bool isPaused = false;

    void Start()
    {
        // 1. ค้นหาหน้าต่างชื่อ "PausePanel" ที่อยู่ใต้ Canvas อัตโนมัติ
        Transform panelTransform = transform.Find("PausePanel");
        if (panelTransform != null)
        {
            panel = panelTransform.gameObject;
            panel.SetActive(false); // ซ่อนหน้าต่าง Pause ไว้ตอนเริ่มเกม
        }

        // 2. ค้นหาปุ่มทั้งหมดใน Canvas (ทั้งปุ่มเปิดเมนู และปุ่มข้างใน Panel)
        Button[] buttons = GetComponentsInChildren<Button>(true);

        foreach (Button btn in buttons)
        {
            switch (btn.gameObject.name)
            {
                case "PauseButton": // ปุ่มเปิด/ปิดเมนูที่อยู่บนหน้าจอ
                case "Resume":      // ปุ่มเล่นต่อที่อยู่ใน Panel
                    btn.onClick.AddListener(TogglePause);
                    break;
                case "Menu":
                    btn.onClick.AddListener(() => LoadScene("Game Menu"));
                    break;
                case "Select":
                    btn.onClick.AddListener(() => LoadScene("Level Menu"));
                    break;
                case "NextLevel":
                    btn.onClick.AddListener(() => {
                        Time.timeScale = 1f;
                        if (LevelManager.Instance != null){LevelManager.Instance.NextLevel(); // ดึงด่านถัดไปจาก Queue จริงๆ!
                        }
                    });
                    break;

                case "Quit":
                    btn.onClick.AddListener(QuitGame);
                    break;
            }
        }
    }

    void Update()
    {
        // 3. ใช้คำสั่งของ New Input System เช็กการกดปุ่ม ESC
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (panel == null) return;

        isPaused = !isPaused;
        panel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    void LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("ยังไม่ได้ใส่ชื่อ Scene ในช่อง Next Level Scene!");
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    void QuitGame()
    {
        Debug.Log("ออกจากเกมแล้ว!");
        Application.Quit();
    }
}