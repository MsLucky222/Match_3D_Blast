using System;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private float timer;
    private int minute;
    private int second;

    private TimerAudio timerAudio;
    private bool playedFirstSound;
    private bool playedSecondSound;
    private bool playedLastSound;

    public event Action TimeOut;

    private void Awake()
    {
        timerAudio = GetComponent<TimerAudio>();
    }

    private void Update()
    {
        TimerCount();
        PlaySound();
    }

    private void TimerCount()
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

    private void PlaySound()
    {
        if(timer <= 10 && !playedFirstSound)
        {
            TimeOut?.Invoke();
            playedFirstSound = true;
            timerAudio.ChooseSound(1);
        }

        if(timer <= 2 && !playedSecondSound)
        {
            playedSecondSound = true;
            timerAudio.ChooseSound(2);
        }

        if(timer <= 0 && !playedLastSound)
        {
            playedLastSound = true;
            timerAudio.ChooseSound(3);
        }
    }
}
