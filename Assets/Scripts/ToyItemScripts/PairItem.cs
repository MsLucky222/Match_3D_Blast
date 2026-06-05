using UnityEngine;

public class PairItem : MonoBehaviour, ICollectable
{
    [SerializeField] private ToyData toyData;
    public ToyData ToyData => toyData;
    public Transform Transform => transform;
}
