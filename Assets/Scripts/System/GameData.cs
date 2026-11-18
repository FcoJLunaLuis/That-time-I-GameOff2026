using UnityEngine;

[System.Serializable]

public class GameData
{
    [Header("Progreso de niveles")]
    public int unLockedLevel = 1;

    [Header("Habilidades y proyectiles desbloqueados")]
    public bool hasYellowProjectile = false;
    public bool hasRedProjectile = false;
    public bool hasMeleeAttack = false;
    public bool hasJumpAbility = false;
    public bool hasShiftAbility = false;
    public bool hasGrayProjectile = false;

    public GameData()
    {
        unLockedLevel = 1;
        hasGrayProjectile = false;
        hasYellowProjectile = false;
        hasRedProjectile = false;
        hasMeleeAttack = false;
        hasJumpAbility = false;
        hasShiftAbility = false;
    }
}
