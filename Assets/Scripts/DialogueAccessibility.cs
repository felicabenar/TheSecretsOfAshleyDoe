using UnityEngine;
using Yarn.Unity;

//THIS CODE WAS FULLY GENERATED USING CHAT GPT

public class DialogueAccessibility : MonoBehaviour
{
    [SerializeField] private LinePresenter linePresenter;

    private void Start()
    {
        ApplySettings();
    }

    public void ApplySettings()
    {
        if (linePresenter == null)
            return;

        int speed = Mathf.Clamp(
            PlayerPrefs.GetInt(
                AccessibilitySettings.SpeedKey, 40),
            30, 70);

        bool disabled = PlayerPrefs.GetInt(
            AccessibilitySettings.InstantKey, 0) == 1;

        int finalSpeed = disabled ? 0 : speed;

        linePresenter.lettersPerSecond = finalSpeed;

        // Update Yarn Spinner's active typewriter.
        if (linePresenter.Typewriter is LetterTypewriter typewriter)
        {
            typewriter.CharactersPerSecond = finalSpeed;
        }
        else
        {
            Debug.LogWarning(
                "Line Presenter must use By Letter typewriter.");
        }
    }
}