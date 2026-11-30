
using System.Collections;
using UnityEngine;

public class BossBehavior : MonoBehaviour
{
    public enum ShieldState
    {
        UnShield,
        YellowShield,
        RedShield
    }

    [Header("Estado de vida")]
    [SerializeField] private ShieldState shieldState = ShieldState.RedShield;
    [SerializeField] private int maxHealt = 3;
    private int currentBossHealth;
    private ProjectileType projectileIncoming;

    [Header("Puntos de teletransporte en la arena")]
    [SerializeField] private Transform[] teleportPoints;
    [SerializeField] private float teleportCoolDown = 0.25f;
    private int lastPointIndex = -1;
    private bool canTakeDamage = true;

    [Header("Ataque con proyectil gris")]
    [SerializeField] private Proyectil bossProjectile;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float shootInterval = 1.8f;
    [SerializeField] private float projectileSpeed = 1f;
    private Transform player;
    private float shootTimer;

    [Header("Feedback visual")]
    [SerializeField] private SpriteRenderer bossShieldRenderer;
    [SerializeField] private SpriteRenderer bossSpriteRenderer;
    [SerializeField] private Color redShieldColor = Color.red;
    [SerializeField] private Color yellowShieldColor = Color.yellow;
    [SerializeField] private Color unShieldColor = Color.white;
    [SerializeField] private float timeToDie = 1f;
    [SerializeField] private Animator bossAnim;
    [SerializeField] private Animator shieldAnim;

    [Header("Restarurar limites de la camara y la musica")]
    [SerializeField] private CaneraFollow camera;
    [SerializeField] private SceneMusicTrigger levelMusicTrigger;

    [Header("SFX")]
    [SerializeField] private AudioClip clipBossAttack;
    [SerializeField] private AudioClip clipBossDie;
    [SerializeField] private AudioClip clipBossHit;
    [SerializeField] private float bossAttackVolume = 0.75f;
    [SerializeField] private float bossDieVolume = 0.75f;
    [SerializeField] private float bossHitVolume = 0.75f;

    private void Awake()
    {
        currentBossHealth = maxHealt;
        if (bossShieldRenderer == null)
        {
            Debug.Log("Wey te falto el escudo");
            //bossShieldRenderer = GetComponent<SpriteRenderer>();
        }
        projectileIncoming = ProjectileType.Red;
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        shootTimer = shootInterval;
        UpdateVisualState();
    }

    private void Update()
    {
        if (player == null || currentBossHealth <= 0) return;
        
        shootTimer -= Time.deltaTime;

        FacePlayer();

        if (shootTimer <= 0f)
        {
            ShootGrayProjectile();
            shootTimer = shootInterval;
        }
    }

    private void FacePlayer()
    {
        if (player == null) return;

        float deltaX = player.position.x - transform.position.x;

        if(Mathf.Abs(deltaX) < 0.05f) return;
        
        bossSpriteRenderer.flipX = deltaX < 0f;
        bossShieldRenderer.flipX = deltaX < 0f;
        
    }

    public void ReciveHit(ProjectileType incomingType, int damageAmount = 1)
    {
        if(!canTakeDamage || currentBossHealth <= 0) return;
        if(bossAnim == null) return;
        if(shieldAnim == null) return;

        bossAnim.SetTrigger("got_hit");
        shieldAnim.SetTrigger("got_hit");

        SFXManager.Instance.PlaySFX(clipBossHit,bossHitVolume);

        switch (shieldState)
        {
            case ShieldState.RedShield:
                shieldState = ShieldState.YellowShield;
                projectileIncoming = ProjectileType.Yellow;
                UpdateVisualState();
                TeleportToNextPoint();
                StartCoroutine(DamageCooldown());
                break;
            
            case ShieldState.YellowShield:
                if (incomingType == ProjectileType.Yellow)
                {
                    shieldState = ShieldState.UnShield;
                    projectileIncoming = ProjectileType.Gray;
                    UpdateVisualState();
                    TeleportToNextPoint();
                    StartCoroutine(DamageCooldown());
                }
                break;
            
            case ShieldState.UnShield:
                currentBossHealth -= damageAmount;
                if (currentBossHealth <= 0)
                {
                    Die();
                    return;
                }
                shieldState = ShieldState.RedShield;
                projectileIncoming = ProjectileType.Red;
                UpdateVisualState();
                TeleportToNextPoint();
                StartCoroutine(DamageCooldown());
                break;
        }
    }

    private void TeleportToNextPoint()
    {
        if (teleportPoints == null || teleportPoints.Length == 0) return;

        Debug.Log("TPBros");

        int nextIndex = Random.Range(0, teleportPoints.Length);

        if (teleportPoints.Length > 1 && nextIndex == lastPointIndex)
        {
            nextIndex = (nextIndex + 1) % teleportPoints.Length;
        }

        lastPointIndex = nextIndex;
        transform.position = teleportPoints[nextIndex].position;
    }

    private IEnumerator DamageCooldown()
    {
        canTakeDamage = false;
        yield return new WaitForSeconds(teleportCoolDown);
        canTakeDamage = true;
    }

    private void ShootGrayProjectile()
    {
        if (bossProjectile == null || firePoint == null || player == null) return;
        if(bossAnim == null) return;
        if(shieldAnim == null) return;
        
        bossAnim.SetTrigger("attacking");
        shieldAnim.SetTrigger("attacking");

        SFXManager.Instance.PlaySFX(clipBossAttack,bossAttackVolume);
        
        Vector2 dir = (player.position - firePoint.position).normalized;
        float angle = Mathf.Atan2(dir.y,dir.x) * Mathf.Rad2Deg;
        Quaternion rot = Quaternion.Euler(0f,0f,angle);

        Proyectil proyectil = Instantiate(bossProjectile, firePoint.position, rot);

        if (proyectil.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
        {
            rb.linearVelocity = dir * projectileSpeed;
        }
    }

    private void UpdateVisualState()
    {
        if (bossShieldRenderer == null) return;

        switch (shieldState)
        {
            case ShieldState.RedShield:
                bossShieldRenderer.color = redShieldColor;
                break;
            case ShieldState.YellowShield:
                bossShieldRenderer.color = yellowShieldColor;
                break;
            case ShieldState.UnShield:
                bossShieldRenderer.color = unShieldColor;
                break;
        }
    }

    private void Die()
    {
        if (camera != null)
        {
            camera.RestoreOriginalLimits();
        }
        bossShieldRenderer.enabled = false;
        bossAnim.SetTrigger("die");

        SFXManager.Instance.PlaySFX(clipBossDie,bossDieVolume);

        levelMusicTrigger.PlaySceneMusic();
        StartCoroutine(DieSequence());
    }

    private IEnumerator DieSequence()
    {
        yield return new WaitForSeconds(timeToDie);
        Destroy(gameObject);
    }

    public ProjectileType GetShieldState()
    {
        return projectileIncoming;
    }
}
