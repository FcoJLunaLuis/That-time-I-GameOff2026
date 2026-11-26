
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMelee : MonoBehaviour
{
    [Header("Configuracion Melee")]
    [SerializeField] private Transform attackPoint;//Un objeto vacio frente del player
    [SerializeField] private float attackRange = 0.8f;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Estado de Carga de energia")]
    public bool hasChargeWeapon = false;
    public ProjectileType currentWeapongCharge;

    [Header("Referencias Visuales del jugador")]
    [SerializeField] private SpriteRenderer playerSpriteRenderer;
    [SerializeField] private Color normalColor = Color.gray;
    [SerializeField] private Color chargeYellow = Color.yellow;
    [SerializeField] private Color chargeRed = Color.red;

    private float attackPointDistance = 0.5f;

    private void Update()
    {
        HandleMeleeInput();
        HandleAimInput();
    }

    private void HandleMeleeInput()
    {
        if (GameManager.Instance != null && !GameManager.Instance.playerData.hasMeleeAttack)
        {
            return;
        }
        //Usaremos la tecla J
        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            Debug.Log("Presionando J!!");
            Attack();
        }
    }

    public void ChargeWeapon(ProjectileType typeToCharge)
    {
        hasChargeWeapon = true;
        currentWeapongCharge = typeToCharge;

        //Actualizamos el color visual del cuadrado protagonista para mostrar que esta cargado
        UpdatePlayerVisuals();
        Debug.Log($"Arma cargada con energia {typeToCharge}");
    }

    private void Attack()
    {
        Debug.Log("Slash");
        bool usedCharge = hasChargeWeapon;
        ProjectileType hitType = usedCharge ? currentWeapongCharge : ProjectileType.Gray;
        //1.- Detectamos enemigos en rango del attackPoint
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        foreach(Collider2D hitCollider in hitEnemies)
        {
            if (hitCollider.TryGetComponent<Enemy>(out Enemy enemy))
            {
                enemy.TakeDamage(currentWeapongCharge);
            }

            if (hitCollider.TryGetComponent<BossBehavior>(out BossBehavior boss))
            {
                boss.ReciveHit(hitType);
            }
            /* Enemy enemy = enemyCollider.GetComponent<Enemy>();
            if (enemy != null)
            {
                if (hasChargeWeapon) 
                {
                    //Si el arma esta cargada, usamos el tipo de energia del proyectil para golpear al enemigo
                    enemy.TakeDamage(currentWeapongCharge);
                    
                    //Consumimos la carga tras dar el golpe
                    ConsumeCharge();
                }
                else
                {
                    enemy.TakeDamage(ProjectileType.Gray);
                }
            } */
        }

        if (usedCharge)
        {
            ConsumeCharge();
        }
    }

    private void ConsumeCharge()
    {
        hasChargeWeapon = false;
        UpdatePlayerVisuals();
    }

    private void UpdatePlayerVisuals()
    {
        if(playerSpriteRenderer == null) return;
        if (!hasChargeWeapon)
        {
            playerSpriteRenderer.color = normalColor;
        }

        switch (currentWeapongCharge)
        {
            case ProjectileType.Yellow:
                playerSpriteRenderer.color = chargeYellow;
                break;
            case ProjectileType.Red:
                playerSpriteRenderer.color = chargeRed;
                break;
        }
    }

    private void HandleAimInput()
    {
        
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            UpdateAtackPointPotition(Vector2.left);
        }
        else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            UpdateAtackPointPotition(Vector2.right);
        }
    }

    private void UpdateAtackPointPotition(Vector2 direction)
    {
        if(attackPoint == null) return;

        //Multiplicamos la direccion por la distancia desea para colocar el firepointal frente arriba o abajo
        attackPoint.localPosition = new Vector3(direction.x * attackPointDistance, direction.y * attackPointDistance, 0f);
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

}
