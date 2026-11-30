using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Tipo de escudo actual")]
    public EnemyShieldType enemyShieldType = EnemyShieldType.Red;
    public ProjectileType enemyType;

    [Header("Referencias Visuales")]
    [SerializeField] private SpriteRenderer enemyRender;
    [SerializeField] private SpriteRenderer shieldRender;
    [SerializeField] private Color noShield = Color.white;
    [SerializeField] private Color yellowShield = Color.yellow;
    [SerializeField] private Color redShield = Color.red;
    [SerializeField] private float timeToDie = 1f;

    [Header("Animator Controller")]
    [SerializeField] private Animator anim;
    [SerializeField] private Animator shieldAnim;

    [Header("SFX")]
    [SerializeField] private AudioClip clipDie;
    [SerializeField] private float dieVolume = 0.75f;

    private bool isDead = false;

    void Start()
    {
        UpdateEnemyVisuals();
    }

    public void TakeDamage(ProjectileType incomingType)
    {

        if(anim == null) return;
        if(shieldAnim == null)return;

        anim.SetTrigger("got_hit");
        shieldAnim.SetTrigger("got_hit");
        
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
                isDead = true;
                Die(); // Si ya es gris, cualquier proyectil podria eliminarlo
                break;
        }
    }

    private void UpdateEnemyVisuals()
    {
        if(enemyRender == null) return;
        enemyRender.color = Color.white;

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
        anim.SetTrigger("die");
        gameObject.GetComponent<Collider2D>().enabled =false;
        Rigidbody2D rb = gameObject.GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;
        rb.linearVelocity = Vector2.zero;
        gameObject.GetComponentInChildren<EnemyIA>().enabled = false;
        SFXManager.Instance.PlaySFX(clipDie,dieVolume);
        StartCoroutine(DieSequence());
    }

    private IEnumerator DieSequence()
    {
        yield return new WaitForSeconds(timeToDie);
        Destroy(gameObject);
    }

    public bool getIsDead()
    {
        return isDead;
    }
}
