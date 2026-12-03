
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

//THIS CODE WAS GENERATED USING CHAT GPT

public class BackgroundEffects : MonoBehaviour
{
    [Header("Background")]
    [SerializeField] private Image backgroundImage;

    [Header("Shake Settings")]
    [SerializeField] private float shakeFrequency = 25f;

    [SerializeField, Min(1f)]
    private float shakeZoom = 1.05f;

    [Header("Flicker Settings")]
    [SerializeField, Range(0.1f, 2f)]
    private float flickerFrequency = 1.5f;

    private RectTransform backgroundRect;

    private Vector2 originalPosition;
    private Vector3 originalScale;

    private float shakeDuration;
    private float shakeRemaining;
    private float shakeIntensity;

    private float flickerDuration;
    private float flickerRemaining;
    private float flickerIntensity;

    private float effectTime;

    private void Awake()
    {
        if (backgroundImage == null)
        {
            Debug.LogError("Background Image is not assigned!");
            enabled = false;
            return;
        }

        backgroundRect = backgroundImage.rectTransform;

        originalPosition = backgroundRect.anchoredPosition;
        originalScale = backgroundRect.localScale;
    }

    // BACKGROUND SHAKE

    [YarnCommand("shake_background")]
    public async YarnTask ShakeBackground(
        float duration, float intensity)
    {
        if (!isActiveAndEnabled)
            return;

        shakeDuration = Mathf.Max(0.01f, duration);
        shakeRemaining = shakeDuration;
        shakeIntensity = Mathf.Max(0f, intensity);

        // Wait until the effect finishes.
        while (this != null &&
               isActiveAndEnabled &&
               shakeRemaining > 0f)
        {
            await YarnTask.Yield();
        }
    }

    // BACKGROUND FLICKER

    [YarnCommand("flicker_background")]
    public async YarnTask FlickerBackground(
        float duration, float intensity)
    {
        if (!isActiveAndEnabled)
            return;

        flickerDuration = Mathf.Max(0.01f, duration);
        flickerRemaining = flickerDuration;
        flickerIntensity = Mathf.Clamp01(intensity);

        // Wait until the effect finishes.
        while (this != null &&
               isActiveAndEnabled &&
               flickerRemaining > 0f)
        {
            await YarnTask.Yield();
        }
    }

    private void LateUpdate()
    {
        float dt = Time.deltaTime;

        if (dt <= 0f)
            return;

        effectTime += dt;

        UpdateShake(dt);
        UpdateFlicker(dt);
    }

    // UPDATE SHAKE

    private void UpdateShake(float dt)
    {
        if (shakeRemaining <= 0f)
            return;

        shakeRemaining = Mathf.Max(
            0f, shakeRemaining - dt);

        // Gradually reduce the shake intensity.
        float strength = shakeIntensity *
                         (shakeRemaining / shakeDuration);

        float x = (Mathf.PerlinNoise(
            effectTime * shakeFrequency, 0f)
            * 2f - 1f) * strength;

        float y = (Mathf.PerlinNoise(
            0f, effectTime * shakeFrequency)
            * 2f - 1f) * strength;

        backgroundRect.anchoredPosition =
            originalPosition + new Vector2(x, y);

        // Slightly enlarge the background to hide edges.
        backgroundRect.localScale =
            originalScale * shakeZoom;

        if (shakeRemaining <= 0f)
        {
            ResetShake();
        }
    }

    // UPDATE FLICKER

    private void UpdateFlicker(float dt)
    {
        if (flickerRemaining <= 0f)
            return;

        flickerRemaining = Mathf.Max(
            0f, flickerRemaining - dt);

        float wave = Mathf.Sin(
            effectTime * flickerFrequency *
            Mathf.PI * 2f);

        float flicker = (wave + 1f) / 2f;

        float strength = flickerIntensity *
                         (flickerRemaining / flickerDuration);

        float brightness = 1f - flicker * strength;

        // Preserve alpha so background fading still works.
        Color colour = backgroundImage.color;

        colour.r = brightness;
        colour.g = brightness;
        colour.b = brightness;

        backgroundImage.color = colour;

        if (flickerRemaining <= 0f)
        {
            ResetFlicker();
        }
    }

    // RESET EFFECTS

    private void ResetShake()
    {
        shakeRemaining = 0f;

        backgroundRect.anchoredPosition =
            originalPosition;

        backgroundRect.localScale =
            originalScale;
    }

    private void ResetFlicker()
    {
        flickerRemaining = 0f;

        Color colour = backgroundImage.color;

        colour.r = 1f;
        colour.g = 1f;
        colour.b = 1f;

        backgroundImage.color = colour;
    }

    // MANUALLY STOP ALL EFFECTS

    [YarnCommand("stop_background_effects")]
    public void StopBackgroundEffects(bool stop)
    {
        if (!stop || backgroundRect == null)
            return;

        ResetShake();
        ResetFlicker();
    }

    private void OnDisable()
    {
        if (backgroundRect != null &&
            backgroundImage != null)
        {
            ResetShake();
            ResetFlicker();
        }
    }
}
