using UnityEngine;

[System.Serializable]
public class AduioData
{
    [SerializeField] private AudioClip audioClip;
    [Range(0, 1)]
    [SerializeField] private float value;
    public AudioClip AudioClip => audioClip;
    public float Value => value;
}
