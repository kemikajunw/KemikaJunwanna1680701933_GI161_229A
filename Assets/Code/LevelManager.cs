
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    private Queue<string> levelQueue =
        new Queue<string>();

    private bool isChangingLevel = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // กำหนดลำดับด่าน
        levelQueue.Enqueue("Level 1");
        levelQueue.Enqueue("Level 2");
        levelQueue.Enqueue("Level 3");

        // นำ Scene ปัจจุบันออกจาก Queue
        string currentLevel =
            SceneManager.GetActiveScene().name;

        if (levelQueue.Count > 0 &&
            levelQueue.Peek() == currentLevel)
        {
            levelQueue.Dequeue();
        }
        else
        {
            Debug.LogWarning(
                "Current Scene is not the first Level in Queue: "
                + currentLevel
            );
        }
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

        Debug.Log("Current Level: " + scene.name);
    }
}
