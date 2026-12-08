
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    private Queue<string> levelQueue =
        new Queue<string>();

    private bool isChangingLevel = false;

    public string CurrentLevel { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        levelQueue.Enqueue("Level 1");
        levelQueue.Enqueue("Level 2");
        levelQueue.Enqueue("Level 3");

        CurrentLevel = SceneManager.GetActiveScene().name;

        if (levelQueue.Count > 0 &&
            levelQueue.Peek() == CurrentLevel)
        {
            levelQueue.Dequeue();
        }
    }

    // บันทึกว่าผ่านด่านแล้ว
    public void CompleteCurrentLevel()
    {
        PlayerPrefs.SetInt(CurrentLevel + "_Cleared", 1);
        PlayerPrefs.Save();

        Debug.Log(CurrentLevel + " Completed!");
    }

    // ตรวจสอบว่าเคยผ่านด่านหรือยัง
    public bool IsLevelCleared(string levelName)
    {
        return PlayerPrefs.GetInt(
            levelName + "_Cleared", 0) == 1;
    }

    public void NextLevel()
    {
        if (isChangingLevel)
            return;

        if (levelQueue.Count == 0)
        {
            Debug.Log("Game Completed!");
            return;
        }

        string nextLevel = levelQueue.Dequeue();

        isChangingLevel = true;

        Debug.Log("Loading Next Level: " + nextLevel);

        SceneManager.LoadScene(nextLevel);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isChangingLevel = false;
        CurrentLevel = scene.name;

        Debug.Log("Current Level: " + scene.name);
    }
}