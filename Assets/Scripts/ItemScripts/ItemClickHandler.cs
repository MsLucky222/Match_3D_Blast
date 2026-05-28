using UnityEngine;

public class ItemClickHandler : MonoBehaviour
{
    [SerializeField] private PairItemPlacer pairItemPlacer;
    private ICollectable pairItem;
    private void Awake()
    {
        pairItem = GetComponent<ICollectable>();
        pairItemPlacer = FindFirstObjectByType<PairItemPlacer>();
    }
    private void OnMouseDown()
    {
        pairItemPlacer.RequestPlacer(pairItem);
    }
}
