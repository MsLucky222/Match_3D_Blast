using System;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController instance;
    private GameState currentState;
    public GameState CurrentState => currentState;

    public event Action<GameState> ChangeGameState;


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
        ChangeGameState?.Invoke(currentState);
    }
}
