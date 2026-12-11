
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Yarn.Unity;

//THIS CODE WAS FULLY GENERATED USING CHAT GPT 6.2

public class EndGame : MonoBehaviour
{
    [Header("Yarn Spinner")]
    [SerializeField] private DialogueRunner dialogueRunner;

    [Header("Background")]
    [SerializeField] private Image backgroundImage;

    [Header("UI Panels")]
    [SerializeField] private GameObject dialogueUI;
    [SerializeField] private GameObject characterContainer;
    [SerializeField] private GameObject endGamePanel;

    [Header("Optional Components")]
    [SerializeField] private BackShift backShift;
    [SerializeField] private BackgroundEffects backgroundEffects;
    [SerializeField] private MonoBehaviour pauseMenuScript;

    private bool gameEnded = false;
    private bool stopDialogueRequested = false;

    private void Start()
    {
        if (endGamePanel != null)
            endGamePanel.SetActive(false);
    }

    // END GAME YARN COMMAND

    [YarnCommand("end_game")]
    public void FinishGame(bool end)
    {
        if (!end || gameEnded)
            return;

        gameEnded = true;

        // Stop background animations.
        if (backgroundEffects != null)
            backgroundEffects.enabled = false;

        if (backShift != null)
            backShift.enabled = false;

        // Hide the background Image component.
        if (backgroundImage != null)
            backgroundImage.enabled = false;

        // Prevent the pause menu from opening.
        if (pauseMenuScript != null)
            pauseMenuScript.enabled = false;

        // Display the ending panel.
        if (endGamePanel != null)
            endGamePanel.SetActive(true);

        // Request dialogue termination.
        stopDialogueRequested = true;

        // Restore mouse cursor.
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void Update()
    {
        if (!stopDialogueRequested)
            return;

        stopDialogueRequested = false;

        // Stop Yarn outside its command execution.
        if (dialogueRunner != null &&
            dialogueRunner.IsDialogueRunning)
        {
            dialogueRunner.Stop();
        }

        // Hide remaining gameplay UI.
        if (dialogueUI != null)
            dialogueUI.SetActive(false);

        if (characterContainer != null)
            characterContainer.SetActive(false);
    }

    // RETURN TO MAIN MENU

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(0);
    }
}
