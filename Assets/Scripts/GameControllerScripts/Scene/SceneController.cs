using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController instance;
    private int maxCountScene;
    private int currentScene;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        currentScene = SceneManager.GetActiveScene().buildIndex;
        maxCountScene = SceneManager.sceneCountInBuildSettings;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(currentScene);
    }

    public void NextScene()
    {
        Time.timeScale = 1f;
        int nextScene = currentScene > maxCountScene ? 0 : currentScene + 1;
        SceneManager.LoadScene(nextScene);
    }

    public void Quit()
    {
        EditorApplication.isPlaying = false;
    }
}
