using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Proyectil : MonoBehaviour
{
    public enum ProjectailOwner
    {
        Player,
        Boss
    }
    [Header("Tipo de proyectil")]
    public ProjectileType type;

    [Header("Parametros")]

    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifetime = 0.1f;

    [Header("Configuracion de Rebote/Degradacion")]
    [SerializeField] private float deflectionAngle = 35f;
    [SerializeField] private float speedMultiplierOnHit = 0.6f; //1.0 es la velocidad normal, 0.6 reduce la velocidad en 40%

    [Header("Layers con las que interactua")]
    [SerializeField] private LayerMask solidLayers;

    [Header("Quien disparo el proyectil")]
    [SerializeField] private ProjectailOwner dueñoProjectil;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        //Se destruye automaticamente despues de X segundos si no choca
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector2 direction)
    {
        //Aplica velocidad lineal en la direccion dodne aputna el jugador
        rb.linearVelocity = direction.normalized * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (dueñoProjectil == ProjectailOwner.Player)
        {
            if (collision.TryGetComponent<Enemy>(out Enemy enemy))
        {
            if(type >= enemy.enemyType)
            {
                //1. Aplicamos daño al enemigo
                enemy.TakeDamage(type);

                //2. Evaluamos si debe degradarse (Rojo -> Amarillo o Amarillo -> Gris)
                if (type == ProjectileType.Red)
                {
                    DowngradeProjectile(ProjectileType.Yellow, Color.yellow);
                }
                else if (type == ProjectileType.Yellow)
                {
                    DowngradeProjectile(ProjectileType.Gray,Color.gray);
                }
                else
                {
                    //Si era grios, se destruye al impactar
                    Destroy(gameObject);
                }
            }
            else
            {
                // Si el proyectil es muy debil para este enemigo  rebota sin hacer daño o se destruye
                Destroy(gameObject);
                //enemy.TakeDamage(type);    
            }
        }

        if (collision.TryGetComponent<BossBehavior>(out BossBehavior boss))
        {
            if(type >= boss.GetShieldState())
            {
                //1. Aplicamos daño al enemigo
                boss.ReciveHit(type);

                //2. Evaluamos si debe degradarse (Rojo -> Amarillo o Amarillo -> Gris)
                if (type == ProjectileType.Red)
                {
                    DowngradeProjectile(ProjectileType.Yellow, Color.yellow);
                }
                else if (type == ProjectileType.Yellow)
                {
                    DowngradeProjectile(ProjectileType.Gray,Color.gray);
                }
                else
                {
                    //Si era grios, se destruye al impactar
                    Destroy(gameObject);
                }
            }
            else
            {
                // Si el proyectil es muy debil para este enemigo  rebota sin hacer daño o se destruye
                Destroy(gameObject);
                //enemy.TakeDamage(type);    
            }
        }
        }

        if (dueñoProjectil == ProjectailOwner.Boss)
        {
            if (collision.CompareTag("Player"))
        {
            PlayerHealt playerHealt = collision.GetComponent<PlayerHealt>();
            playerHealt.TakeDamage(20);
            Destroy(gameObject);
        }
        }

        bool hitSolid = (solidLayers.value & (1 << collision.gameObject.layer)) != 0;
        if (hitSolid)
        {
            Destroy(gameObject);
        }
    }



    private void DowngradeProjectile(ProjectileType newType, Color newColor)
    {
        //cambiamos su tipo interno
        type = newType;

        //Cambiamos su color visual instantaneamente para que el jugador lo note
        if (spriteRenderer != null)
        {
            spriteRenderer.color = newColor;
        }

        // Reducimos la velocidad: Multiplicamos la velocidad acutal por nuestro facto de reduccion
        speed *= speedMultiplierOnHit;

        //Desviar la trayectoria 35 grados o lo modificado en el inspector
        UnityEngine.Vector2 currentVelocity = rb.linearVelocity;

        //Desviamos en 35 grados el angulo del proyectil
        float angleInrad = deflectionAngle * Mathf.Deg2Rad;

        //Rotamos el vector de velocidad actual usando trgonometria basica
        float cos = Mathf.Cos(angleInrad);
        float sin = Mathf.Sin(angleInrad);

        float newX = currentVelocity.x * cos - currentVelocity.y * sin;
        float newY = currentVelocity.x * sin + currentVelocity.y * cos;

        UnityEngine.Vector2 deflectedDirection = new UnityEngine.Vector2(newX, newY).normalized;

        rb.linearVelocity = deflectedDirection * speed; 
        float angle = Mathf.Atan2(deflectedDirection.y, deflectedDirection.x) * Mathf.Rad2Deg;
        transform.rotation = UnityEngine.Quaternion.Euler(0, 0, angle);

    }

    public void Redirect(UnityEngine.Vector2 newDirection, float newSpeed)
    {
        speed = newSpeed; // Se puede quitar esta linea para mantener la velocidad actual si se prefiere, aunque en lo personal me gustaria que regresara a su velocidad anterior del rebote
        rb.linearVelocity = newDirection.normalized * speed;

        //Actualizar rotacion visual
        float angle = Mathf.Atan2(newDirection.y, newDirection.x) * Mathf.Rad2Deg;
        transform.rotation = UnityEngine.Quaternion.Euler(0,0,angle);
    }


}
