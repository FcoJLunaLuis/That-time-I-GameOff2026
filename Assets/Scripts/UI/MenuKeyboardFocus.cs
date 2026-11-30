using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MenuKeyboardFocus : MonoBehaviour
{
    [Header("El boton que se seleccionara primero")]
    [SerializeField] private Selectable firstSelectedButton;

    private void Update() {
        if(EventSystem.current == null || firstSelectedButton == null) return;
        bool pressNavKey = Keyboard.current != null && (
            Keyboard.current.wKey.wasPressedThisFrame ||
            Keyboard.current.sKey.wasPressedThisFrame ||
            Keyboard.current.upArrowKey.wasPressedThisFrame ||
            Keyboard.current.downArrowKey.wasPressedThisFrame
        );

        if (pressNavKey && EventSystem.current.currentSelectedGameObject == null)
        {
            FocusDefaultButton();
        }
    }

    private void OnEnable()
    {
        StartCoroutine(SelectedFirtsNextFrame());
    }

    public void FocusDefaultButton()
    {
        if (EventSystem.current == null || firstSelectedButton == null) return;

        if(!firstSelectedButton.gameObject.activeInHierarchy || !firstSelectedButton.interactable) return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstSelectedButton.gameObject);
    }

    private IEnumerator SelectedFirtsNextFrame()
    {
        yield return null;

        if (EventSystem.current != null && firstSelectedButton != null )
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedButton.gameObject);
        }
    }
}
