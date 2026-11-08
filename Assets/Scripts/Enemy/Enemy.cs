using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Tipo de escudo actual")]
    public EnemyShieldType enemyShieldType = EnemyShieldType.Red;
    public ProjectileType enemyType;

    [Header("Referencias Visuales")]
    [SerializeField] private SpriteRenderer enemyRender;
    [SerializeField] private SpriteRenderer shieldRender;
    [SerializeField] private Color noShield = Color.gray;
    [SerializeField] private Color yellowShield = Color.yellow;
    [SerializeField] private Color redShield = Color.red;

    void Start()
    {
        UpdateEnemyVisuals();
    }

    public void TakeDamage(ProjectileType incomingType)
    {
    
        //evalua la interaccion segun el tipo de escudo acutal del enemigo
        switch (enemyShieldType)
        {
            case EnemyShieldType.Red:
                //El rojo baja a amarillo si le pegan con proyectil rojo
                if (incomingType == ProjectileType.Red)
                {
                    enemyShieldType = EnemyShieldType.Yellow;
                    enemyType = ProjectileType.Yellow;
                    UpdateEnemyVisuals();

                }
                break;
            
            case EnemyShieldType.Yellow:
                //De amarillo baja a gris si le pegan con amarillo o rojo
                if (incomingType == ProjectileType.Yellow || incomingType == ProjectileType.Red)
                {
                    enemyShieldType = EnemyShieldType.Gray;
                    enemyType = ProjectileType.Gray;
                    UpdateEnemyVisuals();
                }
                break;
            
            case EnemyShieldType.Gray:
                Die(); // Si ya es gris, cualquier proyectil podria eliminarlo
                break;
        }


        /* if (incomingType >= enemyShieldType)
        {
            Debug.Log($"Enemigo {enemyShieldType} destruido por proyectil {incomingType}");
            Destroy(gameObject);
        }
        else
        {
            Debug.Log($"El proyectil {incomingType} reboto sin hacer daño contra el enemigo {enemyShieldType}");
        } */
    }

    private void UpdateEnemyVisuals()
    {
        if(enemyRender == null) return;
        enemyRender.color = Color.gray;

        //Cambiamos el color del sprite del enemigo para que el jugador sepa visualmente su estado
        switch (enemyShieldType)
        {
            case EnemyShieldType.Red:
                shieldRender.color = Color.red;
                break;
            
            case EnemyShieldType.Yellow:
                shieldRender.color = Color.yellow;
                break;
            case EnemyShieldType.Gray:
                shieldRender.gameObject.SetActive(false);
                break;
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}
