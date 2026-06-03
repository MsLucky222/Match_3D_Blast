using UnityEngine;

public class PairItem : MonoBehaviour, ICollectable
{
    [SerializeField] private ToyData data;
    public ToyData TypeData => data;
    public Transform Transform => transform;
}
