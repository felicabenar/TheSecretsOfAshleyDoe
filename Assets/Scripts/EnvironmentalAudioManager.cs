using UnityEngine;
using UnityEngine.UI;

//THIS CODE WAS FULLY GENERATED USING CHAT GPT 6.2

public class EnvironmentalAudioManager : MonoBehaviour
{
    [System.Serializable]
    public class EnvironmentalAudio
    {
        public string audioName;
        public AudioSource audioSource;
        public Sprite[] activeBackgrounds;

        [Range(0f, 1f)]
        public float targetVolume = 0.5f;
    }

    [Header("Background")]
    [SerializeField] private Image backgroundImage;

    [Header("Environmental Audio")]
    [SerializeField] private EnvironmentalAudio[] audioEffects;

    [Header("Transitions")]
    [SerializeField, Min(0f)] private float fadeDuration = 1.5f;

    private void Start()
    {
        foreach (EnvironmentalAudio effect in audioEffects)
        {
            if (effect.audioSource == null)
                continue;

            effect.audioSource.Stop();
            effect.audioSource.volume = 0f;
        }
    }

    private void LateUpdate()
    {
        // Do not change audio while the game is paused.
        if (Time.timeScale == 0f || AudioListener.pause)
            return;

        if (backgroundImage == null)
            return;

        foreach (EnvironmentalAudio effect in audioEffects)
        {
            if (effect.audioSource == null)
                continue;

            bool shouldPlay = false;

            // Check whether the current background
            // is assigned to this audio effect.
            if (backgroundImage.isActiveAndEnabled &&
                backgroundImage.sprite != null &&
                backgroundImage.color.a > 0f &&
                effect.activeBackgrounds != null)
            {
                foreach (Sprite background in effect.activeBackgrounds)
                {
                    if (backgroundImage.sprite == background)
                    {
                        shouldPlay = true;
                        break;
                    }
                }
            }

            AudioSource source = effect.audioSource;

            // Start playback if required.
            if (shouldPlay && !source.isPlaying)
            {
                source.volume = 0f;
                source.Play();
            }

            // Determine the desired volume.
            float desiredVolume = shouldPlay
                ? effect.targetVolume
                : 0f;

            // Smoothly adjust the volume.
            source.volume = fadeDuration <= 0f
                ? desiredVolume
                : Mathf.MoveTowards(
                    source.volume,
                    desiredVolume,
                    Time.deltaTime / fadeDuration);

            // Stop playback after fading out.
            if (!shouldPlay && source.volume <= 0f)
            {
                if (source.isPlaying)
                    source.Stop();
            }
        }
    }
}