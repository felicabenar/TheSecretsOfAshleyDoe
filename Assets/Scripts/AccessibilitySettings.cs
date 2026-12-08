using UnityEngine;
using UnityEngine.UI;
using TMPro;

//THIS CODE WAS FULLY GENERATED USING CHAT GPT

public class AccessibilitySettings : MonoBehaviour
{
    [Header("Accessibility UI")]
    [SerializeField] private Slider dialogueSpeedSlider;
    [SerializeField] private Toggle disableTypewriterToggle;
    [SerializeField] private TMP_Text dialogueSpeedText;

    public const string SpeedKey = "dialogueSpeed";
    public const string InstantKey = "disableTypewriter";

    public const int DefaultSpeed = 40;

    private void OnEnable()
    {
        LoadSettings();

        dialogueSpeedSlider.onValueChanged.AddListener(
            SetDialogueSpeed);

        disableTypewriterToggle.onValueChanged.AddListener(
            SetDisableTypewriter);
    }

    private void OnDisable()
    {
        dialogueSpeedSlider.onValueChanged.RemoveListener(
            SetDialogueSpeed);

        disableTypewriterToggle.onValueChanged.RemoveListener(
            SetDisableTypewriter);
    }

    public void SetDialogueSpeed(float value)
    {
        int speed = Mathf.Clamp(
            Mathf.RoundToInt(value), 30, 70);

        PlayerPrefs.SetInt(SpeedKey, speed);
        PlayerPrefs.Save();

        UpdateUI();
        ApplyDialogueSettings();
    }

    public void SetDisableTypewriter(bool disabled)
    {
        PlayerPrefs.SetInt(InstantKey, disabled ? 1 : 0);
        PlayerPrefs.Save();

        UpdateUI();
        ApplyDialogueSettings();
    }

    private void LoadSettings()
    {
        int speed = Mathf.Clamp(
            PlayerPrefs.GetInt(SpeedKey, DefaultSpeed),
            30, 70);

        bool disabled =
            PlayerPrefs.GetInt(InstantKey, 0) == 1;

        dialogueSpeedSlider.SetValueWithoutNotify(speed);

        disableTypewriterToggle.SetIsOnWithoutNotify(
            disabled);

        UpdateUI();
    }

    private void UpdateUI()
    {
        bool disabled = disableTypewriterToggle.isOn;

        dialogueSpeedSlider.interactable = !disabled;

        dialogueSpeedText.text = disabled
            ? "Instant"
            : $"{dialogueSpeedSlider.value:0} letters/sec";
    }

    private void ApplyDialogueSettings()
    {
        DialogueAccessibility dialogue =
            FindFirstObjectByType<DialogueAccessibility>();

        if (dialogue != null)
        {
            dialogue.ApplySettings();
        }
    }
}