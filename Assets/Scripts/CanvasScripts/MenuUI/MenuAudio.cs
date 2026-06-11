using UnityEngine;

public class MenuAudio : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AduioData aduioButtonClick;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        audioSource.volume = aduioButtonClick.Value;
        audioSource.clip = aduioButtonClick.AudioClip;
    }
    public void PlayButtonSound()
    {
        audioSource.Play();
    }
}
