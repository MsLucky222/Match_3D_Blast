using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private float timer;
    private int minute;
    private int second;

    public float TimerUI => timer;

    private void Update()
    {
        TimeOut();
    }

    private void TimeOut()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;

            minute = Mathf.FloorToInt(timer / 60);
            second = Mathf.FloorToInt(timer % 60);

            text.text = $"{minute:00} : {second:00}";
        }
        else
        {
            text.text = $"00 : 00";
            GameController.instance.SetState(GameState.Loss);
        }
    }
}
