using TMPro;
using UnityEngine;

public class StarCoinsUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    private int countCoint;

    private void Awake()
    {
        FindFirstObjectByType<PairCollector>().FindedMatchItem += UpCoin;
    }

    private void Start()
    {
        text.text = countCoint.ToString();
    }

    private void UpCoin()
    {
        countCoint++;
        text.text = countCoint.ToString();
    }
}
