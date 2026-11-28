using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.UI;

public class ProjectileCDHUD : MonoBehaviour
{
    [Header("Weas para el cooldown del proyectil")]
    [SerializeField] private Image baseIcon;
    [SerializeField] private Image fillIcon;
    [SerializeField] private Color readyColor = Color.white;
    [SerializeField] private Color cdColor = new Color(0.5f,0.5f,0.5f,1f);

    public void UpdateCooldownUI(float remainingTime, float totalCooldown)
    {
        if(fillIcon == null)return;

        if (totalCooldown <= 0f || remainingTime <= 0f)
        {
            fillIcon.fillAmount = 1f;
            fillIcon.color = readyColor;

            if(baseIcon != null) baseIcon.color = readyColor;
            return;
        }

        float progress = Mathf.Clamp01(remainingTime / totalCooldown);

        fillIcon.fillAmount = progress;
        fillIcon.color = cdColor;

        if (baseIcon != null)
        {
            baseIcon.color = cdColor;
        }
    }
}
