using UnityEngine;
using UnityEngine.Playables;

public class TimelineSequence : MonoBehaviour
{
    [SerializeField] private PlayableAsset[] flims;
    public PlayableAsset[] Films => flims;
}
