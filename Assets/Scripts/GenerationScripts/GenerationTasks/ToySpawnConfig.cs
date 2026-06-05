using System.Collections.Generic;
using UnityEngine;

public class ToySpawnConfig : MonoBehaviour
{
    [SerializeField] private List<ToySpawnData> taskToySpawn;
    [SerializeField] private List<ToySpawnData> randomToySpawn;
    public List<ToySpawnData> TaskToySpawn => taskToySpawn;
    public List<ToySpawnData> RandomToySpawn => randomToySpawn;
}
