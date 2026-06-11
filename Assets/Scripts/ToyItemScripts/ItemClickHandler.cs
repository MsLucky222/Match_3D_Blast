using System;
using UnityEngine;

public class ItemClickHandler : MonoBehaviour
{
    [SerializeField] private PairItemPlacer pairItemPlacer;
    private ICollectable pairItem;

    public event Action ClickedToyItem;
    private void Awake()
    {
        pairItem = GetComponent<ICollectable>();
        pairItemPlacer = FindFirstObjectByType<PairItemPlacer>();
    }
    private void OnMouseDown()
    {
        if (GameController.instance.CurrentState != GameState.Play)
            return;

        ClickedToyItem?.Invoke();
        pairItemPlacer.RequestPlacer(pairItem, gameObject);
    }
}
