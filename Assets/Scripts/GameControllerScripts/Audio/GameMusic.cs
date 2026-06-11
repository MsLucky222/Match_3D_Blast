using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMusic : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AduioData[] aduioData;
    private int currentScene;
    private bool isStoped;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        currentScene = SceneManager.GetActiveScene().buildIndex;
        ChooseMusic();
    }

    private void Update()
    {
        if (GameController.instance.CurrentState != GameState.Play)
        {
            isStoped = true;
            audioSource.Pause();
        }
        else if (GameController.instance.CurrentState == GameState.Play && isStoped)
        {
            isStoped = false;
            audioSource.UnPause();
        }
    }

    private void ChooseMusic()
    {
        switch (currentScene)
        {
            case 1:
                PlayMusic(aduioData[0]);
                break;
            case 2:
                PlayMusic(aduioData[1]);
                break;
            case 3:
                PlayMusic(aduioData[2]);
                break;
            case 4:
                PlayMusic(aduioData[3]);
                break;
            default:
                PlayMusic(aduioData[4]);
                break;
        }
    }

    private void PlayMusic(AduioData aduioData)
    {
        audioSource.volume = aduioData.Value;
        audioSource.clip = aduioData.AudioClip;
        audioSource.Play();
    }
}
