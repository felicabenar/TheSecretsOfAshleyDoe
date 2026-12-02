using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Yarn.Unity;

/*
public class BackgroundControllerGPT : MonoBehaviour
{
    [Header("Yarn")]
    [SerializeField] private DialogueRunner dialogueRunner;

    [Header("Background")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite blackBackground;
    [SerializeField] private Sprite bloodyHandsBackground;

    [Header("Chapter Title Card")]
    [SerializeField] private GameObject chapterCard;

    private void Awake()
    {
        if (chapterCard != null)
            chapterCard.SetActive(false);
    }

    private void Start()
    {
        if (dialogueRunner == null)
        {
            dialogueRunner = FindFirstObjectByType<DialogueRunner>();
        }

        if (dialogueRunner == null)
        {
            Debug.LogError("BackgroundController: DialogueRunner not found!");
            return;
        }

        dialogueRunner.AddCommandHandler("background_black", SetBlackBackground);
        dialogueRunner.AddCommandHandler("background_bloody_hands", SetBloodyHandsBackground);
        dialogueRunner.AddCommandHandler("chapter_card", ShowChapterCard);
        dialogueRunner.AddCommandHandler("hide_chapter_card", HideChapterCard);
    }

    private void SetBlackBackground()
    {
        backgroundImage.sprite = blackBackground;
        backgroundImage.color = Color.white;
        backgroundImage.enabled = true;
    }

    private void SetBloodyHandsBackground()
    {
        backgroundImage.sprite = bloodyHandsBackground;
        backgroundImage.color = Color.white;
        backgroundImage.enabled = true;
    }

    private void ShowChapterCard()
    {
        chapterCard.SetActive(true);
    }

    private void HideChapterCard()
    {
        chapterCard.SetActive(false);
    }
}
*/