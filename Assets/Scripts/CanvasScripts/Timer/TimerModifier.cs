using System.Collections;
using UnityEngine;

public class TimerModifier : MonoBehaviour
{
    [SerializeField] private FreezAbility freezAbility;
    private Timer timer;

    private void Awake()
    {
        freezAbility = FindFirstObjectByType<FreezAbility>();
        timer = GetComponent<Timer>();
    }

    private void Start()
    {
        freezAbility.FreezTimer += TimerFreez;
    }

    private void TimerFreez(float freezCoolDown)
    {
        timer.enabled = false;
        StartCoroutine(ResetTimerFreez(freezCoolDown));
    }

    private IEnumerator ResetTimerFreez(float freezCoolDown)
    {
        while (freezCoolDown > 0)
        {
            freezCoolDown -= Time.deltaTime;
            yield return null;
        }

        timer.enabled = true;
    }
}
