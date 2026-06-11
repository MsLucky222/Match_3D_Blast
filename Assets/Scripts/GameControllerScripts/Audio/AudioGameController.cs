using UnityEngine;

public class AudioGameController : MonoBehaviour
{
    [SerializeField] private AduioData audioLoss;
    [SerializeField] private AduioData audioWin;
    public static AudioGameController instance;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        instance = this;
    }
    public void PlayLossAduio()
    {
        PlaySound(audioLoss);
    }

    public void PlayWinAudio()
    {
        PlaySound(audioWin);
    }

    private void PlaySound(AduioData aduioData)
    {
        audioSource.volume = aduioData.Value;
        audioSource.clip = aduioData.AudioClip;
        audioSource.Play();
    }
}
