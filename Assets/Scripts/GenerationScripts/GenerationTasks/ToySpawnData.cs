using UnityEngine;

[System.Serializable]
public class ToySpawnData
{
    [SerializeField] private GameObject toy;
    [SerializeField] private int countToy;
    public GameObject Toy => toy;
    public int CountToy => countToy;
}
