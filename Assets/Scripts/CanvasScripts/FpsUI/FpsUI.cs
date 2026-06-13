using TMPro;
using UnityEngine;

public class FpsUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textFps;
    [SerializeField] TextMeshProUGUI textMs;
    private FpsCounter fpsCounter;
    private void Awake()
    {
        fpsCounter = GetComponent<FpsCounter>();
    }

    private void Update()
    {
        textFps.text = "FPS: " + fpsCounter.fpsAvg.ToString();
        textMs.text = "Ms: " + fpsCounter.fpsMs.ToString("F1");
    }
}
