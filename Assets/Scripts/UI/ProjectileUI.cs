using UnityEngine.UI;
using UnityEngine;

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

    [Header("Visualizar CD de projectil")]
    [SerializeField] private Image fillIcon;
    [SerializeField] private Color readyColor = Color.white;
    [SerializeField] private Color cdColor = new Color(0.5f,0.5f,0.5f,1f);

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

    public void UpdateCooldownUI(float remainingTime, float totalCooldown)
    {
        if(fillIcon == null)return;

        if (totalCooldown <= 0f || remainingTime <= 0f)
        {
            fillIcon.fillAmount = 1f;
            fillIcon.color = GetCurrentColor();

            if(projectileDisplayImage != null) projectileDisplayImage.color = readyColor;
            return;
        }

        float progress = Mathf.Clamp01(remainingTime / totalCooldown);

        fillIcon.fillAmount = progress;
        fillIcon.color = cdColor;

        if (projectileDisplayImage != null)
        {
            projectileDisplayImage.color = cdColor;
        }
    }

    private Color GetCurrentColor()
    {
        switch (currentIndex)
        {
            case 0:
                return grayColor;
                

            case 1:
                return yellowColor;
                

            case 2:
                return redColor;

            default:
                return Color.white;
                
        }
    }
}
