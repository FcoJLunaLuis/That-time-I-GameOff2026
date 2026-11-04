using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Tipo de enemigo")]
    public ProjectileType enemyType;

    public void TakeDamage(ProjectileType incomingType)
    {
        if (incomingType >= enemyType)
        {
            Debug.Log($"Enemigo {enemyType} destruido por proyectil {incomingType}");
            Destroy(gameObject);
        }
        else
        {
            Debug.Log($"El proyectil {incomingType} reboto sin hacer daño contra el enemigo {enemyType}");
        }
    }
}
