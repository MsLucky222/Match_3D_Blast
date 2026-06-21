using System.Collections;
using UnityEngine.UI;
using UnityEngine;

public class TimerModifier : MonoBehaviour
{
    [SerializeField] private GameObject imageFreez;
    private FreezAbility freezAbility;
    private Timer timer;
    private TimerAudio timerAudio;

    private Image image;
    private float speedChangeColor;

    private void Awake()
    {
        image = GetComponent<Image>();

        freezAbility = FindFirstObjectByType<FreezAbility>();
        timerAudio = GetComponent<TimerAudio>();
        timer = GetComponent<Timer>();
    }

    private void Start()
    {
        speedChangeColor = 0.2f;

        freezAbility.FreezTimer += TimerFreez;
        GameController.instance.ChangeGameState += IsStopTimer;
        IsStopTimer(GameController.instance.CurrentState);
        timer.TimeOut += ColorChange;
    }

    private void IsStopTimer(GameState currentState)
    {
        if (currentState != GameState.Play)
        {
            timer.enabled = false;
        }
        else
        {
            timer.enabled = true;
        }
    }

    private void TimerFreez()
    {
        timerAudio.PlayFreezTimerSound();
        timer.enabled = false;
        imageFreez.SetActive(true);
        StartCoroutine(ResetTimerFreez(freezAbility.FreezCooldown));
    }

    private IEnumerator ResetTimerFreez(float freezCoolDown)
    {
        while (freezCoolDown > 0)
        {
            freezCoolDown -= Time.deltaTime;
            yield return null;
        }

        imageFreez.SetActive(false);
        timer.enabled = true;
    }

    private void ColorChange()
    {
        StartCoroutine(SmoothColorChange());
    }

    private IEnumerator SmoothColorChange()
    {
        Color targetColor = Color.red;
        while (Vector4.Distance(image.color, targetColor) > 0.3f)
        {
            image.color = Color.Lerp(image.color, targetColor, speedChangeColor * Time.deltaTime);
            yield return null;
        }
    }
}
