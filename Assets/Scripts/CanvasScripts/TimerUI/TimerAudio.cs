using Unity.VisualScripting;
using UnityEngine;

public class TimerAudio : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] private AduioData audioTick;
    [SerializeField] private AduioData audioTickEnd;
    [SerializeField] private AduioData audioFreezTimer;
    private int currentSound;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        GameController.instance.ChangeGameState += IsPausedAudio;
    }

    private void IsPausedAudio(GameState currentState)
    {
        if (currentState != GameState.Play)
        {
            audioSource.Pause();
        }
        else
        {
            audioSource.UnPause();
        }
    }
    public void ChooseSound(int sound)
    {
        if(currentSound == sound) return;


        switch (sound)
        {
            case 1:
                PlaySound(audioTick);
                break;
            case 2:
                PlaySound(audioTickEnd);
                break;
            case 3:
                audioSource.loop = false;
                ResultSoundLevel.instance.PlayLossAduio();
                break;
            default:
                Debug.Log("not exist this audio");
                break;
        }

        currentSound = sound;
    }

    public void PlayFreezTimerSound()
    {
        audioSource.volume = audioFreezTimer.Value;
        audioSource.PlayOneShot(audioFreezTimer.AudioClip);
    }

    private void PlaySound(AduioData aduioData)
    {
        audioSource.volume = aduioData.Value;
        audioSource.clip = aduioData.AudioClip;
        audioSource.Play();
    }
}
