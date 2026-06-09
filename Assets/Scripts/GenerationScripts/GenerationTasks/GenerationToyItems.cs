using System.Collections.Generic;
using UnityEngine;

public class GenerationToyItems : MonoBehaviour
{
    [SerializeField] protected Transform[] points;
    [SerializeField] private ToySpawnConfig toyItemsSpawnConfig;
    private List<PairItem> toyPairItems;

    public List<PairItem> ToyPairItems => toyPairItems;
    public ToySpawnConfig ToyItemsSpawnConfig => toyItemsSpawnConfig;
    private void Awake()
    {
        toyItemsSpawnConfig = GetComponent<ToySpawnConfig>();
    }

    private void Start()
    {
        toyPairItems = new List<PairItem>();
        if (toyItemsSpawnConfig.TaskToySpawn.Count != 0)
        {
            ToyItemsSpawn(toyItemsSpawnConfig.TaskToySpawn);
        }

        if (toyItemsSpawnConfig.RandomToySpawn.Count != 0)
        {
            ToyItemsSpawn(toyItemsSpawnConfig.RandomToySpawn);
        }
    }

    private void ToyItemsSpawn(List<ToySpawnData> toySpawn)
    {
        for (int i = 0; i < toySpawn.Count; i++)
        {
            for (int j = 0; j < toySpawn[i].CountToy; j++)
            {
                SpawnToy(toySpawn[i].Toy);
            }
        }
    }

    private void SpawnToy(GameObject prefabToy)
    {
        int index = Random.Range(0, points.Length);
        Quaternion rotation = Random.rotation;

        GameObject obj = Instantiate(prefabToy, points[index].position, rotation);
        toyPairItems.Add(obj.GetComponent<PairItem>());
    }
}
