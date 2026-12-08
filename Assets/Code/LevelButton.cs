using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelButton : MonoBehaviour
{
    [Header("Level Settings")]
    public string sceneName;          // ชื่อฉากที่จะโหลด (เช่น Level 1)
    public string requiredLevelName;  // ชื่อฉากก่อนหน้าที่ต้องผ่าน (ปล่อยว่างไว้สำหรับ Level 1)

    [Header("Confirm UI")]
    public GameObject confirmUI;

    // ตัวแปรกลางคอยจำว่าผู้เล่นเพิ่งกดปุ่มด่านไหนมาล่าสุด
    private static LevelButton selectedButton;

    void Start()
    {
        if (confirmUI != null)
        {
            confirmUI.SetActive(false);
        }

        Button btn = GetComponent<Button>();
        if (btn != null && !string.IsNullOrEmpty(requiredLevelName))
        {
            bool isUnlocked = PlayerPrefs.GetInt(requiredLevelName + "_Cleared", 0) == 1;
            btn.interactable = isUnlocked;
        }
    }

    public void PlayLevel()
    {
        selectedButton = this; // จำปุ่มด่านที่เพิ่งกดไว้
        bool cleared = PlayerPrefs.GetInt(sceneName + "_Cleared", 0) == 1;

        if (cleared && confirmUI != null)
        {
            confirmUI.SetActive(true);
        }
        else
        {
            LoadLevel();
        }
    }

    public void Confirm()
    {
        // สั่งโหลดด่านของปุ่มล่าสุดที่ผู้เล่นกด
        if (selectedButton != null)
        {
            selectedButton.LoadLevel();
        }
    }

    public void Cancel()
    {
        if (confirmUI != null)
        {
            confirmUI.SetActive(false);
        }
    }

    private void LoadLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}