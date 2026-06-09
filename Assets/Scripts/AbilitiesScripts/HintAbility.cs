using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HintAbility : MonoBehaviour, IAbility
{
    [SerializeField] TextMeshProUGUI textTime;
    [SerializeField] private float hintCooldown;
    private Button button;

    private PairItemPlacer pairItemPlacer;
    private GenerationToyItems generationToyItems;

    private void Awake()
    {
        pairItemPlacer = FindFirstObjectByType<PairItemPlacer>();
        generationToyItems = FindFirstObjectByType<GenerationToyItems>();

        button = GetComponent<Button>();
        button.onClick.AddListener(OnButtonClick);
    }
    private void OnButtonClick()
    {
        button.interactable = false;
        StartCoroutine(Cooldown(hintCooldown));
        FindToyItem();
    }

    private void FindToyItem()
    {
        int num = Random.Range(0, generationToyItems.ToyPairItems.Count);
        PairItem firstPairItem = generationToyItems.ToyPairItems[num];

        PairItem secondPairItem = generationToyItems.ToyPairItems.Find(x => x != firstPairItem && x.ToyData == firstPairItem.ToyData);

        StartCoroutine(TransferToy(firstPairItem, secondPairItem));

        generationToyItems.ToyPairItems.Remove(firstPairItem);
        generationToyItems.ToyPairItems.Remove(secondPairItem);

        if (generationToyItems.ToyPairItems.Count <= 0)
        {
            button.interactable = false;
        }
    }

    private IEnumerator TransferToy(PairItem first, PairItem second)
    {
        pairItemPlacer.RequestPlacer(first, first.gameObject);
        yield return new WaitForSeconds(0.1f);
        pairItemPlacer.RequestPlacer(second, second.gameObject);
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
