using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController instance;
    private GameStatus currentState;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        SetState(GameStatus.Play);
    }

    public void PlayGame()
    {
        SetState(GameStatus.Play);
    }

    public void PauseGame()
    {
        SetState(GameStatus.Paused);
    }

    public void SetState(GameStatus newStatus)
    {
        if(currentState == newStatus) return;

        currentState = newStatus;

        switch (currentState)
        {
            case GameStatus.Play:
            Time.timeScale = 1f;
            break;
            case GameStatus.Paused:
            Time.timeScale = 0;
            break;
        }
    }
}
