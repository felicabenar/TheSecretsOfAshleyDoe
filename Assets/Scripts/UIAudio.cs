using UnityEngine;

//THIS CODE WAS FULLY GENERATED USING CHAT GPT 6.2

[RequireComponent(typeof(AudioSource))]
public class UIAudio : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<AudioSource>().ignoreListenerPause = true;
    }
}