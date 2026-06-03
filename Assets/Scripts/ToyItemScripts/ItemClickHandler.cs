using UnityEngine;

public class ItemClickHandler : MonoBehaviour
{
    [SerializeField] private PairItemPlacer pairItemPlacer;
    private Rigidbody rgb;
    private ICollectable pairItem;
    private void Awake()
    {
        pairItem = GetComponent<ICollectable>();
        pairItemPlacer = FindFirstObjectByType<PairItemPlacer>();
        rgb = gameObject.GetComponent<Rigidbody>();
    }
    private void OnMouseDown()
    {
        pairItemPlacer.RequestPlacer(pairItem, rgb, gameObject);
    }
}
