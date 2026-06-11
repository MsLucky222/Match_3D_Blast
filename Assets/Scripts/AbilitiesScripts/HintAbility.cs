using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HintAbility : MonoBehaviour, IAbility
{
    [Header("Count Use Ability")]
    [SerializeField] TextMeshProUGUI textCount;
    [SerializeField] private int countHintAbility;

    [Header("Effect  Ability")]
    [SerializeField] TextMeshProUGUI textTime;
    [SerializeField] private float hintCooldown;
    private Button button;

    private PairItemPlacer pairItemPlacer;
    private PairCollector pairCollector;
    private GenerationToyItems generationToyItems;

    private void Awake()
    {
        pairItemPlacer = FindFirstObjectByType<PairItemPlacer>();
        pairCollector = FindFirstObjectByType<PairCollector>();
        generationToyItems = FindFirstObjectByType<GenerationToyItems>();

        button = GetComponent<Button>();
        button.onClick.AddListener(OnButtonClick);
    }

    private void Start()
    {
        textCount.text = countHintAbility.ToString();
    }
    private void OnButtonClick()
    {
        if (countHintAbility > 0)
        {
            countHintAbility--;
            textCount.text = countHintAbility.ToString();

            button.interactable = false;
            StartCoroutine(Cooldown(hintCooldown));
            FindToyItem();
        }
    }

    private void FindToyItem()
    {
        generationToyItems.ToyPairItems.RemoveAll(x => x == null);
        bool isTakeOnThePlatform = false;

        PairItem firstPairItem = CheckItemToyIsOnThePlatform(ref isTakeOnThePlatform);
        PairItem secondPairItem = generationToyItems.ToyPairItems.Find(x => x != firstPairItem && x.ToyData == firstPairItem.ToyData);

        StartCoroutine(TransferToy(firstPairItem, secondPairItem, isTakeOnThePlatform));
    }

    private PairItem CheckItemToyIsOnThePlatform(ref bool isTakeOnThePlatform)
    {
        if (pairCollector.ItemOnTheLeftDoor == null)
        {
            isTakeOnThePlatform = true;
            int num = Random.Range(0, generationToyItems.ToyPairItems.Count);
            return generationToyItems.ToyPairItems[num];
        }
        else
        {
            PairItem firstPairItem = pairCollector.ItemOnTheLeftDoor.GetComponent<PairItem>();
            return firstPairItem;
        }
    }

    private void OffAbility()
    {
        button.interactable = false;
    }

    private IEnumerator TransferToy(PairItem first, PairItem second, bool isTakeOnThePlatform)
    {
        if (isTakeOnThePlatform)
        {
            pairItemPlacer.RequestPlacer(first, first.gameObject);
        }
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

        if (countHintAbility <= 0)
        {
            OffAbility();
        }
    }
}
