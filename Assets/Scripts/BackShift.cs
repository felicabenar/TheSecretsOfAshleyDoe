using System.Reflection;
using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity; 

public class BackShift : MonoBehaviour
{
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite[] backgrounds;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
