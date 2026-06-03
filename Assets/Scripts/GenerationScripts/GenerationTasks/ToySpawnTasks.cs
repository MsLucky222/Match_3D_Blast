using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ToySpawnTasks : MonoBehaviour
{
    [SerializeField] private List<TaskData> taskData;
    [SerializeField] private TextMeshProUGUI[] text;
    public IReadOnlyList<TaskData> TaskData => taskData;

    private void Awake()
    {
        text = new TextMeshProUGUI[taskData.Count];

        for (int i = 0; i < taskData.Count; i++)
        {
            text[i].text = taskData[i].countToy.ToString();
        }
    }
}
