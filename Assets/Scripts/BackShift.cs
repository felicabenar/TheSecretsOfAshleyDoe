using System.Reflection;
using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity; 

//THIS CODE WAS FIXED && CLEANED UP USING CHAT GPT

public class BackShift : MonoBehaviour
{
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite[] backgrounds;
    void Awake()
    {
        backgroundImage.enabled = false;
    }

    [YarnCommand("back_shift")]
    public void ChangeBackground(int index)
    {
        if (index >= 0 && index < backgrounds.Length)
        {
        backgroundImage.sprite = backgrounds[index];
        backgroundImage.enabled = true;
        }
        
    }

}
