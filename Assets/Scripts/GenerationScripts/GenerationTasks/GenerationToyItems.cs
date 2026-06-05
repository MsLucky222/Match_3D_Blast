using System.Collections.Generic;
using UnityEngine;

public class GenerationToyItems : MonoBehaviour
{
    [SerializeField] protected Transform[] points;
    [SerializeField] private ToySpawnConfig toyItemsSpawn;

    private void Start()
    {
        ToyItemsSpawn(toyItemsSpawn.TaskToySpawn);
        ToyItemsSpawn(toyItemsSpawn.RandomToySpawn);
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

        Instantiate(prefabToy, points[index].position, rotation);
    }
}
