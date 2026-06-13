using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TaskController : MonoBehaviour
{
    [SerializeField] private PairCollector pairCollector;
    [SerializeField] private ToySpawnConfig toySpawnTasks;
    [SerializeField] private TextMeshProUGUI[] text;
    private Dictionary<ToyData, TextMeshProUGUI> dictText;

    private void Awake()
    {
        pairCollector = FindFirstObjectByType<PairCollector>();
        dictText = new Dictionary<ToyData, TextMeshProUGUI>();

        for (int i = 0; i < toySpawnTasks.TaskToySpawn.Count; i++)
        {
            ToyData toyData = toySpawnTasks.TaskToySpawn[i].Toy.GetComponent<PairItem>().ToyData;
            int countToy = toySpawnTasks.TaskToySpawn[i].CountToy;

            text[i].text = countToy.ToString();

            if (dictText.ContainsKey(toyData))
            {
                dictText[toyData].text += countToy.ToString();
            }
            else
            {
                dictText.Add(toyData, text[i]);
            }
        }
    }

    private void OnEnable()
    {
        pairCollector.RemoveItem += UpdateScore;
    }

    private void OnDisable()
    {
        pairCollector.RemoveItem -= UpdateScore;
    }

    private void UpdateScore(ToyData toyData)
    {
        if (dictText.ContainsKey(toyData))
        {
            StartCoroutine(DicreaseScore(toyData));
        }
    }

    private IEnumerator DicreaseScore(ToyData toyData)
    {
        string str = dictText[toyData].text;
        int count = int.Parse(str);
        count -= 2;
        dictText[toyData].text = count.ToString();

        CheckTasks();
        yield return null;
    }

    private void CheckTasks()
    {
        int sum = 0;
        foreach (var item in dictText.Keys)
        {
            sum += int.Parse(dictText[item].text);
        }

        if (sum == 0)
        {
            ResultSoundLevel.instance.PlayWinAudio();
            if (SceneController.instance.CurrentScene == SceneController.instance.MaxCountScene - 1)
            {
                GameController.instance.SetState(GameState.WinGame);
            }
            else
            {
                GameController.instance.SetState(GameState.Win);
            }
        }
    }

}
