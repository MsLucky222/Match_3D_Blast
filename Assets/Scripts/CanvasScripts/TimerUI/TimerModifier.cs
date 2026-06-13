using System.Collections;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

public class TimerModifier : MonoBehaviour
{
    [SerializeField] private GameObject imageFreez;
    private FreezAbility freezAbility;
    private Timer timer;

    public FreezAbility FreezAbility => freezAbility;

    private void Awake()
    {
        freezAbility = FindFirstObjectByType<FreezAbility>();
        timer = GetComponent<Timer>();
    }

    private void Start()
    {
        freezAbility.FreezTimer += TimerFreez;
    }

    private void TimerFreez()
    {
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
}
