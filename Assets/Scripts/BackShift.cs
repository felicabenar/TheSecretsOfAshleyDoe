using System.Reflection;
using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity; 

//THE CODE FOR BACKGROUND CHANGE WAS CLEANED UP USING CHAT GPT
//THE CODE FOR FADE ANIMATION WAS FULLY GENERATED USING CHAT GPT

public class BackShift : MonoBehaviour
{
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite[] backgrounds;

    [Header("Fade Animation")]
    [SerializeField, Min(0.01f)]
    private float fadeDuration = 0.4f;

    private Sprite nextBackground;
    private float opacity = 0f;

    private bool fadingOut;
    private bool fadingIn;

    private bool IsTransitioning =>
    fadingOut || fadingIn;

    void Awake()
    {
        backgroundImage.enabled = false;
        backgroundImage.raycastTarget = false;

        SetOpacity(0f);
    }

    // CHANGE BACKGROUND
    [YarnCommand("back_shift")]
    public async YarnTask ChangeBackground(int index)
    {
        if (backgroundImage == null ||
            !isActiveAndEnabled)
            return;

        // Validate the requested background.
        if (backgrounds == null ||
            index < 0 ||
            index >= backgrounds.Length)
        {
            Debug.LogWarning(
                $"Invalid background index: {index}. " +
                $"Array size: {backgrounds?.Length ?? 0}");

            return;
        }

        Sprite requestedBackground = backgrounds[index];

        if (requestedBackground == null)
        {
            Debug.LogWarning(
                $"Background {index} has no sprite.");

            return;
        }

        // Wait for any previous transition.
        await WaitForTransition();

        if (!isActiveAndEnabled)
            return;

        // Skip the animation if already displaying
        // the requested background.
        if (backgroundImage.enabled &&
            backgroundImage.sprite == requestedBackground &&
            opacity >= 1f)
        {
            return;
        }

        nextBackground = requestedBackground;

        if (!backgroundImage.enabled || opacity <= 0f)
        {
            ShowNextBackground();
        }
        else
        {
            fadingOut = true;
            fadingIn = false;
        }

        // Prevent Yarn from continuing until finished.
        await WaitForTransition();
    }

    // HIDE BACKGROUND

    [YarnCommand("hide_background")]
    public async YarnTask HideBackground(bool hide)
    {
        if (!hide || !isActiveAndEnabled)
            return;

        await WaitForTransition();

        if (!isActiveAndEnabled ||
            !backgroundImage.enabled)
            return;

        nextBackground = null;

        fadingOut = true;
        fadingIn = false;

        // Wait until the background is fully hidden.
        await WaitForTransition();
    }

    // WAIT FOR ANIMATION
    private async YarnTask WaitForTransition()
    {
        while (this != null &&
               isActiveAndEnabled &&
               IsTransitioning)
        {
            await YarnTask.Yield();
        }
    }

    // UPDATE FADE ANIMATION
    private void Update()
    {
        float fadeSpeed =
            Time.deltaTime / Mathf.Max(0.01f, fadeDuration);

        if (fadingOut)
        {
            opacity = Mathf.MoveTowards(
                opacity, 0f, fadeSpeed);

            SetOpacity(opacity);

            if (opacity <= 0f)
            {
                fadingOut = false;

                if (nextBackground != null)
                {
                    ShowNextBackground();
                }
                else
                {
                    backgroundImage.enabled = false;
                }
            }
        }
        else if (fadingIn)
        {
            opacity = Mathf.MoveTowards(
                opacity, 1f, fadeSpeed);

            SetOpacity(opacity);

            if (opacity >= 1f)
            {
                fadingIn = false;
            }
        }
    }

    // DISPLAY NEXT BACKGROUND
    private void ShowNextBackground()
    {
        backgroundImage.sprite = nextBackground;
        backgroundImage.enabled = true;

        nextBackground = null;

        SetOpacity(0f);

        fadingOut = false;
        fadingIn = true;
    }

    // CONTROL IMAGE OPACITY
    private void SetOpacity(float alpha)
    {
        opacity = alpha;

        backgroundImage.color =
            new Color(1f, 1f, 1f, alpha);
    }

    private void OnDisable()
    {
        fadingOut = false;
        fadingIn = false;
        nextBackground = null;
    }
}
