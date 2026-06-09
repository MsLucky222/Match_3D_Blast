using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FreezAbility : MonoBehaviour, IAbility
{
    [SerializeField] TextMeshProUGUI textTime;
    [SerializeField] private float freezCooldown;
    Button button;

    public event Action<float> FreezTimer;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        button.interactable = false;
        StartCoroutine(Cooldown(freezCooldown));
        FreezTimer?.Invoke(freezCooldown);
    }

    public IEnumerator Cooldown(float time)
    {
        while (time > 0)
        {
            time -= Time.deltaTime;
            textTime.text = ((int)time).ToString();
            yield return null;
        }

        textTime.text = "";
        button.interactable = true;
    }
}
