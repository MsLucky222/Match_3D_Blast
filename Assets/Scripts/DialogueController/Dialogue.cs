using UnityEngine;

[System.Serializable]
public class Dialogue : MonoBehaviour
{
    [TextArea(3, 10)]
    [SerializeField] private string[] sentences;
    public string[] Sentences { get { return sentences; } }
}
