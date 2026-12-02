using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class BackgroundChange : MonoBehaviour
{
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite[] backgrounds;

    private void Awake()
    {
        /*if (dialogueRunner == null)
        {
            dialogueRunner = FindFirstObjectByType<DialogueRunner>();
        }*/

    }

    [YarnCommand("change_bg")] //call using <<change_bg ObjectName 1>
    public void ChangeBackground(int index)
    {
        if (index >= 0 && index < backgrounds.Length)
        {
            backgroundImage.sprite = backgrounds[index];
        }
    }
}
