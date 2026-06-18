using System;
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
        if (GameController.instance.CurrentState != GameState.Play)
            return;

        pairItemPlacer.RequestPlacer(pairItem, gameObject);
    }
}
