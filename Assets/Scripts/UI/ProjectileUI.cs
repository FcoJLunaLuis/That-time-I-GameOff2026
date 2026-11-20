using System;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.InputSystem;

public class ProjectileUI : MonoBehaviour
{

    [Header("Referencia a la imagen de la UI")]
    [SerializeField] private Image projectileDisplayImage;
    [Tooltip("Si dejas esto vacio se oculatara el gameobject del projectileDisplayImage")]
    [SerializeField] private GameObject hudContainerToggle;

    [Header("Colores para cada proyectil")]
    [SerializeField] private Color grayColor = Color.gray;
    [SerializeField] private Color yellowColor = Color.yellow;

    [SerializeField] private Color redColor = Color.red;

    private bool hasProjectileAbility = false;

    private int  currentIndex = 0;
    private const int totalTypes = 3;

    private void Awake()
    {
        hasProjectileAbility = GameManager.Instance.playerData.hasGrayProjectile;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetAbilityUnlocked(hasProjectileAbility);
        UpdateVisuals();
    }

    // Update is called once per frame
    void Update()
    {
        /* if(!hasProjectileAbility )return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            currentIndex = (currentIndex + 1) % totalTypes; //Avanza y da la vuelta
            UpdateVisuals();
        }

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            currentIndex = (currentIndex -1 + totalTypes) % totalTypes; //Retrocede y da la vuetla si baj de 0, por que saben, estamos usando indexes
            UpdateVisuals();
        } */
    }

    public void SetSelectedProjectile(int index)
    {
        currentIndex = Mathf.Clamp(index, 0, totalTypes -1);
        UpdateVisuals();
    }

    public void SetAbilityUnlocked(bool unlocked)
    {
        hasProjectileAbility = unlocked;

        GameObject targetToToggle = hudContainerToggle != null ? hudContainerToggle:(projectileDisplayImage != null ? projectileDisplayImage.gameObject : null);

        if (targetToToggle != null)
        {
            targetToToggle.SetActive(hasProjectileAbility);
        }

        if (hasProjectileAbility)
        {
            UpdateVisuals();
        }
    }

    private void UpdateVisuals()
    {
        if(!hasProjectileAbility || projectileDisplayImage == null) return;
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
