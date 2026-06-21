using System;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController instance;
    private GameState currentState;
    private GameState prevState;

    public GameState CurrentState => currentState;
    public event Action<GameState> ChangeGameState;


    private void Awake()
    {
        instance = this;
        SetState(GameState.Play);
    }

    public void PlayGame()
    {
        if (prevState == GameState.Tutorial)
        {
            SetState(prevState);
            prevState = GameState.Play;
        }
        else
        {
            SetState(GameState.Play);
        }
    }

    public void PauseGame()
    {
        prevState = currentState;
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
        ChangeGameState?.Invoke(currentState);
    }
}
