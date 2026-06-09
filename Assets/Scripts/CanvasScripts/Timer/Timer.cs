using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private float time;
    private int minute;
    private int second;

    private void Update()
    {
        TimeOut();
    }

    private void TimeOut()
    {
        if (time > 0)
        {
            time -= Time.deltaTime;

            minute = Mathf.FloorToInt(time / 60);
            second = Mathf.FloorToInt(time % 60);

            text.text = $"{minute:00} : {second:00}";
        }
        else
        {
            text.text = $"00 : 00";
            AudioGameController.instance.PlayLossAduio();
            GameController.instance.SetState(GameState.Loss);
        }
    }
}
