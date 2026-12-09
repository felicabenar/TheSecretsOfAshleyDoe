using UnityEngine;
using UnityEngine.Audio;

//THIS CODE WAS FULLY GENERATED USING CHAT GPT 6.2

public class AudioVolumeLoader : MonoBehaviour
{
    [SerializeField] private AudioMixer mainMixer;

    private void Start()
    {
        LoadVolume();
    }

    private void LoadVolume()
    {
        float musicVolume =
            PlayerPrefs.GetFloat("musicVolume", 1f);

        float sfxVolume =
            PlayerPrefs.GetFloat("sFXVolume", 1f);

        float ambienceVolume =
            PlayerPrefs.GetFloat("ambienceVolume", 1f);

        mainMixer.SetFloat("MusicVolume",
            ConvertToDecibels(musicVolume));

        mainMixer.SetFloat("SFXVolume",
            ConvertToDecibels(sfxVolume));

        mainMixer.SetFloat("AmbienceVolume",
            ConvertToDecibels(ambienceVolume));
    }

    private float ConvertToDecibels(float volume)
    {
        return Mathf.Log10(
            Mathf.Clamp(volume, 0.0001f, 1f)) * 20f;
    }
}