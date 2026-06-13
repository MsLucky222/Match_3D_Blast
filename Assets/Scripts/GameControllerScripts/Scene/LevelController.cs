using UnityEngine;

public class LevelController : MonoBehaviour
{
    [SerializeField] private GameObject menuWin;
    [SerializeField] private GameObject menuLoss;
    [SerializeField] private GameObject menuWinGame;
    private GameState state;
    private GameState currentState;

    private void Update()
    {
        state = GameController.instance.CurrentState;
        CheckStatus(state);
    }

    private void CheckStatus(GameState gameState)
    {
        if (gameState == currentState) return;

        currentState = gameState;

        switch (gameState)
        {
            case GameState.Win:
                menuWin.SetActive(true);
                break;
            case GameState.Loss:
                menuLoss.SetActive(true);
                break;
            case GameState.WinGame:
                menuWinGame.SetActive(true);
                break;
            default:
                break;
        }
    }
}
