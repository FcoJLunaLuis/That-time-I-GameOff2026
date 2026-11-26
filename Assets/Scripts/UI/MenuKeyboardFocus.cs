using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuKeyboardFocus : MonoBehaviour
{
    [Header("El boton que se seleccionara primero")]
    [SerializeField] private Selectable firstSelectedButton;

    private void OnEnable()
    {
        StartCoroutine(SelectedFirtsNextFrame());
    }

    private IEnumerator SelectedFirtsNextFrame()
    {
        yield return null;

        if (EventSystem.current != null && firstSelectedButton != null && firstSelectedButton.gameObject.activeInHierarchy)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedButton.gameObject);
        }
    }
}
