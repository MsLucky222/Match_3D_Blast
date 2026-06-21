using UnityEngine;

public class PairCollectorAudio : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AduioData aduioMerge;
    [SerializeField] private AduioData aduioErrorMerge;
    [SerializeField] private AduioData audioClick;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        audioSource.volume = aduioMerge.Value;
        audioSource.clip = aduioMerge.AudioClip;
    }

    public void ChooseClikSound()
    {
        PlaySound(audioClick);
    }

    public void ChoosErrorMergeSound()
    {
        PlaySound(aduioErrorMerge);
    }
    public void ChoosMergeSound()
    {
        PlaySound(aduioMerge);
    }

    private void PlaySound(AduioData aduioData)
    {
        audioSource.volume = aduioData.Value;
        audioSource.clip = aduioData.AudioClip;
        audioSource.PlayOneShot(audioSource.clip);
    }
}
