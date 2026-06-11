using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FreezAbility : MonoBehaviour, IAbility
{
    [Header("Count Use Ability")]
    [SerializeField] TextMeshProUGUI textCount;
    [SerializeField] private int countFreezAbility;

    [Header("Effect  Ability")]
    [SerializeField] TextMeshProUGUI textTime;
    [SerializeField] private float freezCooldown;
    Button button;

    public float FreezCooldown => freezCooldown;
    public event Action FreezTimer;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnButtonClick);
    }

    private void Start()
    {
        textCount.text = countFreezAbility.ToString();
    }

    private void OnButtonClick()
    {
        if (countFreezAbility > 0)
        {
            countFreezAbility--;
            textCount.text = countFreezAbility.ToString();
            
            button.interactable = false;
            StartCoroutine(Cooldown(freezCooldown));
            FreezTimer?.Invoke();
        }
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
