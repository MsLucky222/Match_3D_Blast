using UnityEngine;

public class PairItem : MonoBehaviour, ICollectable
{
    [SerializeField] private TypeToys typeToys;
    public TypeToys TypeToys { get { return typeToys; } private set { } }
    public Transform Transform => transform;
}
