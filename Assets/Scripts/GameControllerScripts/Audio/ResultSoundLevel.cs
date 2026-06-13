using UnityEngine;

public class ResultSoundLevel : MonoBehaviour
{
    [SerializeField] private AduioData audioLoss;
    [SerializeField] private AduioData audioWin;
    public static ResultSoundLevel instance;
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
