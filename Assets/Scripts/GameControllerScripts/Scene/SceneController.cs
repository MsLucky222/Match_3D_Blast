using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController instance;
    private int maxCountScene;
    private int currentScene;

    public int CurrentScene => currentScene;
    public int MaxCountScene => maxCountScene;

    private void Awake()
    {
        instance = this;
        Application.targetFrameRate = 144;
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
        int nextScene = currentScene + 1;
        SceneManager.LoadScene(nextScene);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        Debug.Log("Exit");
        EditorApplication.isPlaying = false;
#else
Debug.Log("Exit 2");
        Application.Quit();
#endif
    }
}
