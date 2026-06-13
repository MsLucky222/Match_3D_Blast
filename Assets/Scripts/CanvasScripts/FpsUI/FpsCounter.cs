using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FpsCounter : MonoBehaviour
{
    public int fpsAvg { get; private set; }
    public int n_Frame_To_Track { get; private set; } = 100;

    public float fpsMs { get; private set; }
    private Queue<float> frame_durations = new Queue<float>();
    private float avgDelta;

    private void Update()
    {
        frame_durations.Enqueue(Time.deltaTime);
        if (frame_durations.Count > n_Frame_To_Track)
        {
            frame_durations.Dequeue();
        }
        avgDelta = frame_durations.Average();
        fpsAvg = (int)(1 / avgDelta);
        fpsMs = 1000 * avgDelta;
    }
}
