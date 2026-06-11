using UnityEngine;

public class PairItemAudio : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AduioData clickAudio;
    private ItemClickHandler itemClickHandler;

    private void Awake()
    {
        itemClickHandler = GetComponent<ItemClickHandler>();
        audioSource = GetComponent<AudioSource>();

        audioSource.volume = clickAudio.Value;
        audioSource.clip = clickAudio.AudioClip;
    }

    private void Start()
    {
        itemClickHandler.ClickedToyItem += PlayClickSound;
    }

    private void PlayClickSound()
    {
        audioSource.Play();
    }
}
