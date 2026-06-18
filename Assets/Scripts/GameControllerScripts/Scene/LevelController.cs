using UnityEngine;

public class LevelController : MonoBehaviour
{
    [SerializeField] private GameObject menuWin;
    [SerializeField] private GameObject menuLoss;
    [SerializeField] private GameObject menuWinGame;

    private void Start()
    {
        GameController.instance.ChangeGameState += CheckStatus;
    }
    private void CheckStatus(GameState currentState)
    {
        switch (currentState)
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
