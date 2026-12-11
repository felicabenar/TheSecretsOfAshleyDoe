using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

//THIS CODE WAS FULLY GENERATED USING CHAT GPT 6.2

public class MenuNavigation : MonoBehaviour
{
    [Header("Default Selection")]
    [SerializeField] private Selectable firstSelected;

    private void OnEnable()
    {
        SelectFirst();
    }

    public void SelectFirst()
    {
        StopAllCoroutines();
        StartCoroutine(SelectAfterFrame());
    }

    private IEnumerator SelectAfterFrame()
    {
        // Wait for panels to finish switching.
        yield return null;

        if (EventSystem.current == null ||
            firstSelected == null)
            yield break;

        if (!firstSelected.IsActive() ||
            !firstSelected.IsInteractable())
            yield break;

        EventSystem.current.SetSelectedGameObject(null);

        EventSystem.current.SetSelectedGameObject(
            firstSelected.gameObject);
    }
}