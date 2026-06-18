using UnityEngine;

public class ButtonUI : MonoBehaviour
{
    public enum ButtonAction
    {
        play,
        pause,
        nextLevel,
        restartLevel,
        quitGame
    }

    [SerializeField] private ButtonAction action;

    public void Execute()
    {
        switch (action)
        {
            case ButtonAction.play:
                GameController.instance.PlayGame();
                break;
            case ButtonAction.pause:
                GameController.instance.PauseGame();
                break;
            case ButtonAction.nextLevel:
                SceneController.instance.NextScene();
                break;
            case ButtonAction.restartLevel:
                SceneController.instance.RestartLevel();
                break;
            case ButtonAction.quitGame:
                SceneController.instance.Quit();
                break;
        }
    }
}
