using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingController : MonoBehaviour
{
    [SerializeField] private AudioMixer myMixer;
    [SerializeField] private Slider allAudioSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider SFXSlider;
    private float multiply;

    private void Start()
    {
        multiply = 25f;
        SetBaseVolumeAudio();
    }

    private void SetBaseVolumeAudio()
    {
        allAudioSlider.value = PlayerPrefs.GetFloat("allAudioVolume");
        musicSlider.value = PlayerPrefs.GetFloat("musicVolume");
        SFXSlider.value = PlayerPrefs.GetFloat("SFXVolume");
    }

    public void SetAllAudioVolume()
    {
        float volume = allAudioSlider.value;
        myMixer.SetFloat("allAudio", Mathf.Log10(volume) * multiply);
        PlayerPrefs.SetFloat("allAudioVolume", volume);
    }

    public void SetMusicVolume()
    {
        float volume = musicSlider.value;
        myMixer.SetFloat("music", Mathf.Log10(volume) * multiply);
        PlayerPrefs.SetFloat("musicVolume", volume);
    }

    public void SetSFXVolume()
    {
        float volume = SFXSlider.value;
        myMixer.SetFloat("SFX", Mathf.Log10(volume) * multiply);
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }
}
