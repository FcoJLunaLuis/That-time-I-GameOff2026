using UnityEngine;

public enum UnlockableAbility
{
    GrayProjectile,
    ProjectileSwap,
    Jump,
    YellowProjectile,
    RedProjectile,
    MeleeAndCharge
}

[RequireComponent(typeof(Collider2D))]
public class PickingPowerUp : MonoBehaviour
{
    [Header("Habilidad a desbloquear")]
    [SerializeField] private UnlockableAbility abilityToUnlock;

    [Header("Refrescar Hud al instante")]
    [SerializeField] private ProjectileUI projectileUI;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void Start()
    {
        if (IsAlreadyUnlocked())
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player") && collision.GetComponentInParent<PlayerHealt>() == null)
        {
            return;
        }

        if (IsAlreadyUnlocked())
        {
            gameObject.SetActive(false);
            return;
        }

        UnLockAbility();
        SaveProgress();
        NotifyUI();
        gameObject.SetActive(false);
    }

    private bool IsAlreadyUnlocked()
    {
        switch (abilityToUnlock)
        {
            case UnlockableAbility.GrayProjectile:
                return GameManager.Instance.playerData.hasGrayProjectile;
            case UnlockableAbility.ProjectileSwap:
                return GameManager.Instance.playerData.hasShiftAbility;
            case UnlockableAbility.Jump:
                return GameManager.Instance.playerData.hasJumpAbility;
            case UnlockableAbility.YellowProjectile:
                return GameManager.Instance.playerData.hasYellowProjectile;
            case UnlockableAbility.RedProjectile:
                return GameManager.Instance.playerData.hasRedProjectile;
            case UnlockableAbility.MeleeAndCharge:
                return GameManager.Instance.playerData.hasMeleeAttack;
            default:
                return false;
            
        }
    }

    private void UnLockAbility()
    {
        switch (abilityToUnlock)
        {
            case UnlockableAbility.GrayProjectile:
                GameManager.Instance.playerData.hasGrayProjectile = true;
                break;
            case UnlockableAbility.ProjectileSwap:
                GameManager.Instance.playerData.hasShiftAbility = true;
                break;
            case UnlockableAbility.Jump:
                GameManager.Instance.playerData.hasJumpAbility = true;
                break;
            case UnlockableAbility.YellowProjectile:
                GameManager.Instance.playerData.hasYellowProjectile = true;
                break;
            case UnlockableAbility.RedProjectile:
                GameManager.Instance.playerData.hasRedProjectile = true;
                break;
            case UnlockableAbility.MeleeAndCharge:
                GameManager.Instance.playerData.hasMeleeAttack = true;
                break;
            default:
                break;
        }
    }

    private void SaveProgress()
    {
        SaveSystem.SaveData(GameManager.Instance.playerData);
    }

    private void NotifyUI()
    {
        if (abilityToUnlock == UnlockableAbility.GrayProjectile)
        {
            if (projectileUI == null)
            {
                projectileUI = FindAnyObjectByType<ProjectileUI>();
            }

            if (projectileUI != null)
            {
                projectileUI.SetAbilityUnlocked(true);
            }
        }
    }
}
