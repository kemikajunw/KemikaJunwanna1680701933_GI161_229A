
using UnityEngine;
using UnityEngine.SceneManagement;

public class ConfirmLevel : MonoBehaviour
{
    public GameObject confirmUI;
    public string sceneName;

    private void Start()
    {
        confirmUI.SetActive(false);
    }

    public void Yes()
    {
        SceneManager.LoadScene(sceneName);
    }

    public void No()
    {
        confirmUI.SetActive(false);
    }
}