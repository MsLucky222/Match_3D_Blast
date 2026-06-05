using UnityEngine;

public class GenerationToyItemsByTasks : MonoBehaviour
{
    [SerializeField] protected Transform[] points;
    [SerializeField] private ToySpawnConfig toySpawnTasks;

    private void Start()
    {
        TaskToyItemsSpawn();
    }

    private void TaskToyItemsSpawn()
    {
        for (int i = 0; i < toySpawnTasks.TaskToySpawn.Count; i++)
        {
            for (int j = 0; j < toySpawnTasks.TaskToySpawn[i].CountToy; j++)
            {
                int index = Random.Range(0, points.Length);
                Quaternion rotation = Random.rotation;

                Instantiate(toySpawnTasks.TaskToySpawn[i].Toy, points[index].position, rotation);
            }
        }
    }
}
