using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Yarn.Unity;

//PAUSE CODE FROM Y3 INDUSTRY PROJECT +++ YARNSPINNER CODE FROM DOCUMENTATION AND CHAT GPT 6.2

[DefaultExecutionOrder(-10000)]  //execute 'press esc' before yarnspinner executes it
public class PauseMenu : MonoBehaviour
{
    public bool isPaused;
    [SerializeField] private GameObject pauseMenu;
    private LineAdvancer yarnLineAdvancer; //line advancer in dialogue system
    private GameObject yarnLineAdvancerObject;
    private bool yarnObjectWasActive;

     void Awake()
    {
        isPaused = false; 
        Time.timeScale = 1f;
        AudioListener.pause = false;
        yarnLineAdvancer = FindFirstObjectByType<LineAdvancer>();
        if (yarnLineAdvancer != null)
        {
            yarnLineAdvancerObject = yarnLineAdvancer.gameObject;
        }
    }
    void Update()
    {
        if(Input.GetKeyDown("escape"))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }
    public void Pause()
    {
        AudioListener.pause = true;
        Time.timeScale = 0f;
        isPaused = true;
        pauseMenu.SetActive(true);
        if (yarnLineAdvancer != null)
        {
            yarnObjectWasActive = yarnLineAdvancerObject.activeSelf;
            yarnLineAdvancerObject.SetActive(false); //on pause disable the whole yarn line advancer (prev. issue: dialogue was advancing on 'space' durig pause)
        }
    } 

    public void Resume()
    {
        AudioListener.pause = false;
        Time.timeScale = 1f;
        isPaused = false;
        pauseMenu.SetActive(false);
        StartCoroutine(RestoreYarnInput()); //continue dialogue from where it was stopped
    }

    private IEnumerator RestoreYarnInput()
    {
        yield return null;

        if (yarnLineAdvancerObject != null)
        {
            yarnLineAdvancerObject.SetActive(yarnObjectWasActive); //enable line advancer again
        }
    }
}