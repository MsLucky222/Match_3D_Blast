using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController instance;
    private GameState currentState;
    public GameState CurrentState => currentState;

    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        SetState(GameState.Play);
    }

    public void PlayGame()
    {
        SetState(GameState.Play);
    }

    public void PauseGame()
    {
        SetState(GameState.Paused);
    }

    public void TutorialGame()
    {
        SetState(GameState.Tutorial);
    }

    public void SetState(GameState newState)
    {
        if (currentState == newState) return;

        currentState = newState;

        switch (currentState)
        {
            case GameState.Tutorial:
            case GameState.Loss:
            case GameState.Play:
                Time.timeScale = 1f;
                break;
            case GameState.Paused:
                Time.timeScale = 0;
                break;
            default:
                Time.timeScale = 0;
                break;
        }
    }
}
