using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UI : MonoBehaviour
{
    //panels/canvases on main menu (scene 0)
    [SerializeField] public GameObject settingsPanel;
    [SerializeField] public GameObject loadPanel;
    [SerializeField] public GameObject aboutPanel;
    [SerializeField] public GameObject quitConfirmationPanel;
    [SerializeField] public GameObject backToMainPanel;
    [SerializeField] private GameObject panelToHide;    //to assign ANY panel in inspector

    //buttons on main menu (scene 0)
    [SerializeField] Button startButton;
    [SerializeField] Button settinsButton;
    [SerializeField] Button closeSettinsButton;
    [SerializeField] Button loadButton;
    [SerializeField] Button closeLoadButton;
    [SerializeField] Button aboutButton;
    [SerializeField] Button closeAboutButton;
    [SerializeField] Button backToMainMenuButton;
    [SerializeField] Button confBackToMainButton;
    [SerializeField] Button denyBackToMainButton;
    [SerializeField] Button quitButton;           
    [SerializeField] Button confQuitButton;
    [SerializeField] Button denyQuitButton;

    public void StartGame()
    {
        if (startButton)
        {
            SceneManager.LoadScene(1);  //on start load Chapter 1 scene
        }
    }
    public void LoadSaves()
    {
        if (loadButton)
        {
            loadPanel.SetActive(true);
        }
    }
    public void Settings()
    {
        if (settinsButton)
        {
            settingsPanel.SetActive(true);  
        }
    }
    public void About()
    {
        if (aboutButton)
        {
            aboutPanel.SetActive(true);
        }
    }
    public void BackToMainMenu()
    {
        if (backToMainMenuButton)
        {
            backToMainPanel.SetActive(true);   
        }
    }
    public void YesBack()
    {
        if (confBackToMainButton)
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;

            SceneManager.LoadScene(0, LoadSceneMode.Single); //return to Main Menu scene (0)
        }
    }
    public void QuitConfirmation()
    {        
        if (quitButton)
        {
            quitConfirmationPanel.SetActive(true);   
        }
    }
    public void YesQuit()
    {
        if (confQuitButton)
        {
            Application.Quit(); //close application after confirming on conf screen
        }
    }

    public void HidePanel()  //hide assigned panel
    {
        if (panelToHide != null)
            panelToHide.SetActive(false);   //if theres a panel active(true) - hide it
    }
}
