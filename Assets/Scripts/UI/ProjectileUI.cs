using System;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.InputSystem;

public class ProjectileUI : MonoBehaviour
{

    [Header("Referencia a la imagen de la UI")]
    [SerializeField] private Image projectileDisplayImage;

    [Header("Colores para cada proyectil")]
    [SerializeField] private Color grayColor = Color.gray;
    [SerializeField] private Color yellowColor = Color.yellow;

    [SerializeField] private Color redColor = Color.red;

    private int  currentIndex = 0;
    private const int totalTypes = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateVisuals();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            currentIndex = (currentIndex + 1) % totalTypes; //Avanza y da la vuelta
            UpdateVisuals();
        }

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            currentIndex = (currentIndex -1 + totalTypes) % totalTypes; //Retrocede y da la vuetla si baj de 0, por que saben, estamos usando indexes
            UpdateVisuals();
        }
    }

    private void UpdateVisuals()
    {
        //cambiar el color de la UI imagen segun el indice activo
        switch (currentIndex)
        {
            case 0:
                projectileDisplayImage.color = grayColor;
                break;

            case 1:
                projectileDisplayImage.color = yellowColor;
                break;

            case 2:
                projectileDisplayImage.color = redColor;
                break;

        }
    }
}
