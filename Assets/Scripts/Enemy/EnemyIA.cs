
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyIA : MonoBehaviour
{
    public enum AIState {Patrol,Chase,Attack,Stay}

    [Header("Estado actual(Solo lectura)")]
    [SerializeField] private AIState currentState = AIState.Patrol;

    [Header("Movimiento y deteccion")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float detectionRange = 6f;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private bool isStay = false;

    [Header("Sensores de Entorno(Para no caerse)")]
    [SerializeField] private Transform edgeCheck; //Punto frente a los pies para detectar abismos
    [SerializeField] private Transform wallCheck; // Puinto frente al cuerpo para detectar paredes
    [SerializeField] private float checkDistance = 0.4f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Combate y Telegrafia (Aviso)")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float meleeRadius = 0.8f;
    [SerializeField] private int attackDamage = 20;
    [SerializeField] private float telegraphDuration = 0.45f; // Timepo que avisa antes de pegar
    [SerializeField] private float attackCD = 1.2f;
    [SerializeField] private LayerMask playerLayer;

    [Header("Feedback visual de ataque")]
    [SerializeField] private SpriteRenderer bodySprite;
    [SerializeField] private Color telegraphColor = Color.white;
    [SerializeField] private Animator anim;
    [SerializeField] private Animator shieldAnimator;

    [Header("SFX")]
    [SerializeField] private AudioClip clipAttack;
    [SerializeField] private float attackVolume = 0.75f;

    private Rigidbody2D rb;
    private Transform player;
    private int facingDirection = 1; //1 es derecha -1 izquierda
    private bool isAttacking = false;
    private float cdTimer = 0f;

    private Enemy isDead;

    void Awake()
    {
        isDead = GetComponent<Enemy>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Buscamos al jugador automaticamente por su tag
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(player == null) return;
        if(anim == null)return;
        if(shieldAnimator == null)return;

        if (cdTimer > 0)
        {
            cdTimer -= Time.deltaTime;
        }

        // Si esta ejecutando la animacion/corrutina de ataque, no cambiamos de estado hasta que termine 
        if(isAttacking) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        //Transiciones de ddla maquina de estados
        if (distanceToPlayer <= attackRange && cdTimer <= 0f )
        {
            currentState = AIState.Attack;
            anim.SetTrigger("attacking");
            shieldAnimator.SetTrigger("attacking");
            StartCoroutine(PerformTelegraphedAttack());
        }
        else if(distanceToPlayer <= detectionRange)
        {
            currentState = AIState.Chase;
        }
        else
        {
            currentState = AIState.Patrol;
        }

        if (isStay)
        {
            currentState = AIState.Stay;
        }
    }

    private void FixedUpdate() {
        if (isAttacking)
        {
            //Se queda quieto mientras prepara y lanza el golpe
            rb.linearVelocity = new Vector2(0f,rb.linearVelocity.y);
            return;
        }

        switch (currentState)
        {
            case AIState.Patrol:
                PatrolBehavior();
                break;
            case AIState.Chase:
                ChaseBehavior();
                break;
            case AIState.Stay:
                StayBehavior();
                break;
        }
    }

    private void StayBehavior()
    {
        rb.linearVelocity = new Vector2(0f,rb.linearVelocity.y);
        anim.SetBool("is_walking",false);
        shieldAnimator.SetBool("is_walking",false);
        
    }

    private void PatrolBehavior()
    {
        //Revisar si hay pared enfrete o se acabo el suelo
        bool hitWall = Physics2D.Raycast(wallCheck.position, Vector2.right * facingDirection, checkDistance, groundLayer);
        bool hasGround = Physics2D.Raycast(edgeCheck.position, Vector2.down, checkDistance, groundLayer);

        if (hitWall || !hasGround)
        {
            Flip();
        }

        if (!isDead.getIsDead())
        {
            rb.linearVelocity = new Vector2(patrolSpeed * facingDirection, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void ChaseBehavior()
    {
        //Mirar hacia donde esta el jugador
        float directionToPlayer = player.position.x - transform.position.x;

        if(directionToPlayer > 0.1f && facingDirection == -1) Flip();
        else if (directionToPlayer < -0.1f && facingDirection == 1) Flip();

        //Verificar que no se suicide saltando a un abismo mientras te persigue
        bool hasGround = Physics2D.Raycast(edgeCheck.position, Vector2.down, checkDistance, groundLayer);

        if (hasGround)
        {
            if (!isDead.getIsDead())
            {
                rb.linearVelocity = new Vector2(chaseSpeed * facingDirection, rb.linearVelocity.y);    
            }
            else
            {
                
                rb.linearVelocity = Vector2.zero;
            }
            
        }
        else
        {
            //Se detiene al borde de la plataforma mirando hacai ti
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    private IEnumerator PerformTelegraphedAttack()
    {
        isAttacking = true;
        rb.linearVelocity = new Vector2(0f,rb.linearVelocity.y);

        

        //1.- Fase de aviso (Telegrafia) Guardamos si color actual y lo hacemos brillar
        Color originalColor = bodySprite != null ? bodySprite.color : Color.white;

        if(bodySprite != null) bodySprite.color = telegraphColor;

        yield return new WaitForSeconds(telegraphDuration);

        //Restauramos su color antes de soltar el golpe
        if(bodySprite != null) bodySprite.color = originalColor;

        //2.- Fase de impacto: Detectamos si el jugador sigue dentro del hitbox del golpe
        Collider2D hitPlayer = Physics2D.OverlapCircle(attackPoint.position, meleeRadius, playerLayer);
        SFXManager.Instance.PlaySFX(clipAttack,attackVolume);
        if (hitPlayer != null)
        {
            PlayerHealt healt = hitPlayer.GetComponent<PlayerHealt>();
            if (healt != null)
            {
                healt.TakeDamage(attackDamage);
            }
        }

        //3.- Fase de recuperacion 
        cdTimer = attackCD;
        isAttacking = false;
        currentState = AIState.Chase;
    }

    private void Flip()
    {
        facingDirection *= -1;
        //Volteamos el objeto en el eje x para que todos sus sensores (edgeCheck, wallCheck, attackPoint) roten con el
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * facingDirection;
        transform.localScale = scale;
    }

    //Gizmos para ver todos los rangos y sensores en la pestaña scene 
    private void OnDrawGizmosSelected() {

        //Rango de deteccion 
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        //Rango de ataque
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (attackPoint != null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(attackPoint.position,meleeRadius);
        }

        if (edgeCheck != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(edgeCheck.position, edgeCheck.position + Vector3.down * checkDistance);
        }

        if (wallCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(wallCheck.position, wallCheck.position + Vector3.right * facingDirection * checkDistance);
        }

    }
}
