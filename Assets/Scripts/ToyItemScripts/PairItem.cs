using UnityEngine;

public class PairItem : MonoBehaviour, ICollectable
{
    [SerializeField] private ToyData toyData;
    [SerializeField] private Rigidbody toyBody;
    public ToyData ToyData => toyData;
    public Transform Transform => transform;
    public Rigidbody Rigidbody => toyBody;

    private void Awake()
    {
        toyBody = GetComponent<Rigidbody>();
    }
}
