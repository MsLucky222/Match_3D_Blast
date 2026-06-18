using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class TimelineController : MonoBehaviour
{
    [SerializeField] private PlayableDirector playable;
    private TimelineSequence timelineSequence;
    private Queue<PlayableAsset> films;

    private void Awake()
    {
        playable = GetComponent<PlayableDirector>();
        timelineSequence = GetComponent<TimelineSequence>();
    }

    private void Start()
    {
        films = new Queue<PlayableAsset>();
        GameController.instance.TutorialGame();
        StartFilm();
    }

    private void StartFilm()
    {
        films.Clear();
        foreach (var item in timelineSequence.Films)
        {
            films.Enqueue(item);
        }
        NextFilm();
    }

    public void NextFilm()
    {
        if (films.Count == 0)
        {
            EndFilm();
            return;
        }

        PlayableAsset asset = films.Dequeue();
        playable.playableAsset = asset;
        playable.Play();
    }

    public void EndFilm()
    {
        GameController.instance.PlayGame();
        playable.Stop();
        gameObject.SetActive(false);
    }

}
