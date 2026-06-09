using UnityEngine;

public class AudioGameController : MonoBehaviour
{
    public static AudioGameController instance;
    [SerializeField] private AudioClip lossAudioClip;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        instance = this;
    }
    public void PlayLossAduio()
    {
        audioSource.clip = lossAudioClip;
        audioSource.Play();
    }
}
