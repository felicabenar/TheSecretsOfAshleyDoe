
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

//THIS CODE WAS FULLY GENERATED WITH CHAT GPT

public class CharacterShift : MonoBehaviour
{
    [System.Serializable]
    public class Character
    {
        public string characterName;
        public Image characterImage;
        public Sprite[] emotions;

        // Runtime animation values.
        [System.NonSerialized] public Image previousImage;
        [System.NonSerialized] public CanvasGroup group;
        [System.NonSerialized] public float opacity;
        [System.NonSerialized] public float brightness = 1f;
        [System.NonSerialized] public float emotionBlend = 1f;
        [System.NonSerialized] public float currentScale = 1f;
        [System.NonSerialized] public string position = "auto";
        [System.NonSerialized] public Vector2 targetPosition;
        [System.NonSerialized] public Vector2 targetSize;

        // Breathing animation.
        [System.NonSerialized] public bool breathing = true;
        [System.NonSerialized] public float breathPhase;
        [System.NonSerialized] public float breathTime;
        [System.NonSerialized] public float breathWeight;

        // Silhouette animation.
        [System.NonSerialized] public bool isSilhouette;
        [System.NonSerialized] public float silhouetteBlend;
    }

    [Header("Characters")]
    [SerializeField] private RectTransform characterContainer;
    [SerializeField] private Character[] characters;

    [Header("Position and Movement")]
    [SerializeField] private float moveSpeed = 8f;

    [SerializeField, Range(0.1f, 1f)]
    private float characterHeight = 0.95f;

    [SerializeField, Range(0.1f, 1f)]
    private float characterWidth = 0.9f;

    [Header("Fade Animations")]
    [SerializeField, Min(0.01f)]
    private float fadeDuration = 0.35f;

    [SerializeField, Min(0.01f)]
    private float emotionDuration = 0.2f;

    [SerializeField]
    private float slideDistance = 80f;

    [Header("Speaker Highlighting")]
    [SerializeField, Range(0f, 1f)]
    private float inactiveBrightness = 0.65f;

    [SerializeField, Range(1f, 1.1f)]
    private float speakerScale = 1.03f;

    [SerializeField]
    private float highlightSpeed = 8f;

    [Header("Breathing Animation")]

    [SerializeField, Range(0f, 0.04f)]
    private float breathingAmount = 0.008f;

    [SerializeField, Range(0.1f, 0.6f)]
    private float breathingSpeed = 0.25f;

    [SerializeField, Min(0.01f)]
    private float breathingTransitionSpeed = 4f;

    [Header("Silhouette Animation")]

    [SerializeField, Min(0.01f)]
    private float silhouetteDuration = 0.8f;

    [SerializeField]
    private Color silhouetteColor = Color.black;

    private List<Character> activeCharacters = new();
    private Character currentSpeaker;

    private void Awake()
    {
        foreach (Character character in characters)
        {
            if (character.characterImage == null)
                continue;

            Image image = character.characterImage;
            RectTransform rect = image.rectTransform;

            image.enabled = false;
            image.preserveAspect = true;
            image.raycastTarget = false;

            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);

            // Controls the entire character's opacity.
            character.group = image.GetComponent<CanvasGroup>();

            if (character.group == null)
                character.group =
                    image.gameObject.AddComponent<CanvasGroup>();

            character.group.alpha = 0f;
            character.group.blocksRaycasts = false;
            character.group.interactable = false;

            // Create an overlay for emotion transitions.
            GameObject overlay = new GameObject(
                "EmotionTransition",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image));

            overlay.transform.SetParent(image.transform, false);

            Image previous = overlay.GetComponent<Image>();

            previous.preserveAspect = true;
            previous.raycastTarget = false;
            previous.material = image.material;
            previous.enabled = false;

            RectTransform previousRect = previous.rectTransform;

            previousRect.anchorMin = Vector2.zero;
            previousRect.anchorMax = Vector2.one;
            previousRect.offsetMin = Vector2.zero;
            previousRect.offsetMax = Vector2.zero;

            character.previousImage = previous;

            // Give every character a unique breathing phase.
            character.breathPhase =
                Random.Range(0f, Mathf.PI * 2f);

            character.breathTime = 0f;
            character.breathWeight = 0f;

            // Characters start without silhouettes.
            character.isSilhouette = false;
            character.silhouetteBlend = 0f;
        }
    }

    // SHOW CHARACTER / CHANGE EMOTION

    [YarnCommand("show_character")]
    public void ShowCharacter(string characterName, int emotion)
    {
        Character character = FindCharacter(characterName);

        if (character == null ||
            character.characterImage == null)
            return;

        if (character.emotions == null ||
            emotion < 0 ||
            emotion >= character.emotions.Length ||
            character.emotions[emotion] == null)
        {
            Debug.LogWarning(
                "Invalid emotion for " + characterName);
            return;
        }

        Image image = character.characterImage;
        Sprite nextSprite = character.emotions[emotion];

        bool entering = !activeCharacters.Contains(character);
        bool fullyHidden = character.opacity <= 0f;

        // Crossfade between different emotions.
        if (!fullyHidden &&
            image.sprite != null &&
            image.sprite != nextSprite)
        {
            character.previousImage.sprite = image.sprite;
            character.previousImage.enabled = true;
            character.emotionBlend = 0f;
        }

        image.sprite = nextSprite;
        image.enabled = true;

        if (entering)
        {
            activeCharacters.Add(character);

            if (fullyHidden)
            {
                character.previousImage.enabled = false;
                character.emotionBlend = 1f;
                character.brightness = 1f;
                character.currentScale = 1f;
            }

            CalculateLayout();

            if (fullyHidden)
            {
                RectTransform rect = image.rectTransform;

                rect.sizeDelta = character.targetSize;

                rect.anchoredPosition =
                    character.targetPosition +
                    Vector2.right * GetSlideOffset(character);
            }
        }
    }

    // HIDE ONE CHARACTER

    [YarnCommand("hide_character")]
    public void HideCharacter(string characterName)
    {
        Character character = FindCharacter(characterName);

        if (character == null)
            return;

        if (!activeCharacters.Remove(character))
            return;

        character.targetPosition +=
            Vector2.right * GetSlideOffset(character);

        if (currentSpeaker == character)
            currentSpeaker = null;
    }

    // HIDE EVERYONE

    [YarnCommand("hide_all_characters")]
    public void HideAllCharacters(bool hide)
    {
        if (!hide)
            return;

        foreach (Character character in activeCharacters)
        {
            character.targetPosition +=
                Vector2.right * GetSlideOffset(character);
        }

        activeCharacters.Clear();
        currentSpeaker = null;
    }

    // SPEAKER HIGHLIGHTING

    [YarnCommand("focus_character")]
    public void FocusCharacter(string characterName)
    {
        if (characterName.ToLowerInvariant() == "none")
        {
            currentSpeaker = null;
            return;
        }

        Character character = FindCharacter(characterName);

        if (character != null &&
            activeCharacters.Contains(character))
        {
            currentSpeaker = character;
        }
    }

    // MANUAL POSITIONING

    [YarnCommand("position_character")]
    public void PositionCharacter(
        string characterName, string position)
    {
        Character character = FindCharacter(characterName);

        if (character == null)
            return;

        position = position.ToLowerInvariant();

        if (position != "left" &&
            position != "centre" &&
            position != "center" &&
            position != "right" &&
            position != "auto")
        {
            Debug.LogWarning(
                "Invalid character position: " + position);
            return;
        }

        if (position == "center")
            position = "centre";

        character.position = position;
    }

    // ENABLE OR DISABLE BREATHING

    [YarnCommand("character_breathing")]
    public void CharacterBreathing(
        string characterName, bool enabled)
        {
        Character character = FindCharacter(characterName);

        if (character == null)
            return;

        character.breathing = enabled;
        }


    // ENABLE OR DISABLE SILHOUETTE

    [YarnCommand("character_silhouette")]
    public void CharacterSilhouette(
        string characterName, bool enabled)
        {
        Character character = FindCharacter(characterName);

        if (character == null)
            return;

        character.isSilhouette = enabled;

        // Apply immediately if the character is hidden.
        if (character.opacity <= 0f)
        {
            character.silhouetteBlend =
                enabled ? 1f : 0f;
        }
        }

    // FIND CHARACTER

    private Character FindCharacter(string characterName)
    {
        foreach (Character character in characters)
        {
            if (string.Equals(
                character.characterName,
                characterName,
                System.StringComparison.OrdinalIgnoreCase))
            {
                return character;
            }
        }

        Debug.LogWarning(
            "Character not found: " + characterName);

        return null;
    }

    // ENTRANCE / EXIT DIRECTION

    private float GetSlideOffset(Character character)
    {
        if (character.targetPosition.x < -1f)
            return -slideDistance;

        if (character.targetPosition.x > 1f)
            return slideDistance;

        return 0f;
    }

    // CALCULATE CHARACTER POSITIONS

    private void CalculateLayout()
    {
        int count = activeCharacters.Count;

        if (count == 0 || characterContainer == null)
            return;

        float width = characterContainer.rect.width;
        float height = characterContainer.rect.height;

        if (width <= 0f || height <= 0f)
            return;

        bool manualLayout = false;

        foreach (Character character in activeCharacters)
        {
            if (character.position != "auto")
                manualLayout = true;
        }

        // Manual positioning uses three available slots.
        // Larger groups return to automatic positioning.
        if (manualLayout && count <= 3)
        {
            Character[] slots = new Character[3];

            foreach (Character character in activeCharacters)
            {
                int slot = character.position switch
                {
                    "left" => 0,
                    "centre" => 1,
                    "right" => 2,
                    _ => -1
                };

                if (slot >= 0 && slots[slot] == null)
                    slots[slot] = character;
            }

            // Place remaining characters in free slots.
            foreach (Character character in activeCharacters)
            {
                if (System.Array.IndexOf(slots, character) >= 0)
                    continue;

                int[] preferredSlots = { 1, 0, 2 };

                foreach (int slot in preferredSlots)
                {
                    if (slots[slot] == null)
                    {
                        slots[slot] = character;
                        break;
                    }
                }
            }

            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null)
                    SetLayout(slots[i], i, 3, width, height);
            }
        }
        else
        {
            // Original automatic positioning system.
            for (int i = 0; i < count; i++)
            {
                SetLayout(
                    activeCharacters[i],
                    i, count, width, height);
            }
        }
    }

    private void SetLayout(
        Character character,
        int index,
        int count,
        float width,
        float height)
    {
        Sprite sprite = character.characterImage.sprite;

        if (sprite == null)
            return;

        float slotWidth = width / count;

        float x = -width / 2f +
                  slotWidth * (index + 0.5f);

        float aspect = sprite.rect.width /
                       sprite.rect.height;

        // Reserve room for speaker enlargement.
        float maxWidth =
            slotWidth * characterWidth / speakerScale;

        float maxHeight =
            height * characterHeight / speakerScale;

        float finalHeight =
            Mathf.Min(maxHeight, maxWidth / aspect);

        character.targetPosition = new Vector2(x, 0f);

        character.targetSize =
            new Vector2(finalHeight * aspect, finalHeight);
    }

    // UPDATE ANIMATIONS

    private void LateUpdate()
    {
        CalculateLayout();

        float dt = Time.deltaTime;

        float moveT =
            1f - Mathf.Exp(-moveSpeed * dt);

        float highlightT =
            1f - Mathf.Exp(-highlightSpeed * dt);

        foreach (Character character in characters)
        {
            if (character.characterImage == null ||
                character.group == null)
                continue;

            bool visible = activeCharacters.Contains(character);

            Image image = character.characterImage;
            RectTransform rect = image.rectTransform;

            // Fade in or fade out.
            character.opacity = Mathf.MoveTowards(
                character.opacity,
                visible ? 1f : 0f,
                dt / fadeDuration);

            character.group.alpha = character.opacity;

            // Disable rendering after the fade-out finishes.
            if (!visible && character.opacity <= 0f)
            {
                image.enabled = false;
                character.previousImage.enabled = false;
                continue;
            }

            // Smooth positioning and resizing.
            rect.anchoredPosition = Vector2.Lerp(
                rect.anchoredPosition,
                character.targetPosition,
                moveT);

            rect.sizeDelta = Vector2.Lerp(
                rect.sizeDelta,
                character.targetSize,
                moveT);

            // Speaker highlighting.
            float targetBrightness =
                currentSpeaker == null ||
                currentSpeaker == character
                ? 1f : inactiveBrightness;

            character.brightness = Mathf.Lerp(
                character.brightness,
                targetBrightness,
                highlightT);

            // Slightly enlarge the speaking character.
            float targetScale =
                currentSpeaker == character
                ? speakerScale : 1f;

            character.currentScale = Mathf.Lerp(
                character.currentScale,
                targetScale,
                highlightT);

            // SUBTLE BREATHING ANIMATION

            character.breathTime +=
                dt * breathingSpeed * Mathf.PI * 2f;

            // Smoothly enable or disable breathing.
            character.breathWeight = Mathf.MoveTowards(
                character.breathWeight,
                character.breathing ? 1f : 0f,
                dt * breathingTransitionSpeed);

            // Calculate the breathing movement.
            float breath = Mathf.Sin(
                character.breathTime + character.breathPhase)
                * breathingAmount
                * character.breathWeight;

            // Combine breathing with speaker enlargement.
            float scaleX = character.currentScale *
                        (1f + breath * 0.35f);

            float scaleY = character.currentScale *
                        (1f + breath);

            rect.localScale = new Vector3(
                scaleX, scaleY, 1f);

            // Emotion crossfade.
            character.emotionBlend = Mathf.MoveTowards(
                character.emotionBlend,
                1f,
                dt / emotionDuration);

            // SILHOUETTE TRANSITION

            character.silhouetteBlend = Mathf.MoveTowards(
                character.silhouetteBlend,
                character.isSilhouette ? 1f : 0f,
                dt / silhouetteDuration);

            // Original colour with speaker highlighting.
            float b = character.brightness;

            Color normalColor = new Color(b, b, b, 1f);

            // Blend between normal colour and silhouette.
            Color finalColor = Color.Lerp(
                normalColor,
                silhouetteColor,
                character.silhouetteBlend);

            finalColor.a = 1f;

            // Apply colour to the current emotion.
            image.color = finalColor;

            // Apply the same colour to the previous emotion.
            character.previousImage.color = new Color(
                finalColor.r,
                finalColor.g,
                finalColor.b,
                1f - character.emotionBlend);

            if (character.emotionBlend >= 1f)
                character.previousImage.enabled = false;
        }
    }
}
