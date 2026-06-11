using UnityEngine;

public class TimerAudio : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] private AduioData audioTick;
    [SerializeField] private AduioData audioTickEnd;
    [SerializeField] private AduioData audioFreezTimer;
    private Timer timer;
    private TimerModifier timerModifier;

    private bool isPlayTick;
    private bool isPlayTickEnd;
    private bool isLoss;

    private void Awake()
    {
        timer = GetComponent<Timer>();
        timerModifier = GetComponent<TimerModifier>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        timerModifier.FreezAbility.FreezTimer += PlayFreezTimerSound;
    }

    private void Update()
    {
        if (GameController.instance.CurrentState == GameState.Play)
        {
            ChooseSound();
        }
        else
        {
            audioSource.Stop();
        }
    }
    private void ChooseSound()
    {
        if (timer.TimerUI <= 6 && !isPlayTick)
        {
            isPlayTick = true;
            PlaySound(audioTick);
        }
        else if (timer.TimerUI <= 2 && !isPlayTickEnd)
        {
            isPlayTickEnd = true;
            PlaySound(audioTickEnd);
        }
        else if (timer.TimerUI <= 1 && !isLoss)
        {
            isLoss = true;
            AudioGameController.instance.PlayLossAduio();
        }
    }

    private void PlayFreezTimerSound()
    {
        PlaySound(audioFreezTimer);
    }

    private void PlaySound(AduioData aduioData)
    {
        audioSource.volume = aduioData.Value;
        audioSource.clip = aduioData.AudioClip;
        audioSource.Play();
    }
}
