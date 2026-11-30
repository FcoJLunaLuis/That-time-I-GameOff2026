
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{

    [Header("Prefabs de proyectiles")]
    [SerializeField] private Proyectil grayPrefab;
    [SerializeField] private Proyectil yellowPrefab;
    [SerializeField] private Proyectil redPrefab;

    [Header("Punto de disparo")]
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private float firePointDistance = 0.6f; //Que tan adelante del centro del personaje aparece el proyectil
    [SerializeField] private float fireCD = 1f;


    [Header("Conexion con HUD")]
    [SerializeField] private GameObject projectileHUD;
    [SerializeField] private ProjectileUI cooldownHud;
    
    [Header("SFX")]
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip clipSwap;
    [SerializeField] private float swapVolumne = 0.75f;

    [SerializeField] private float shootVolumne = 0.75f;
    

    private Proyectil currentSelectedPrefab;
    private int currentIndex = 0;
    private const int totalTypes = 3;

    private int totalTypesUnloked = 0;

    private Proyectil proyectilActivo;

    //Variable para recordar hacia dodne estaba apuntando el jugador
    private Vector2 lastAimDirection = Vector2.right; //Por defecto aputna a la derecha
    private float nextFireTime = 0f;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Proyectil por defecto
        currentSelectedPrefab = grayPrefab;
    }

    // Update is called once per frame
    void Update()
    {
        HandleProjectileSelection();

        HandleShoot();
        
        HandleSwapOnProjectile();

        HandleAimInput();

        UpdateCooldownVisuals();
        
    }

    private void UpdateCooldownVisuals()
    {
        if (cooldownHud == null) return;
        
        float remaining = Mathf.Max(0f, nextFireTime - Time.time);
        cooldownHud.UpdateCooldownUI(remaining, fireCD);
    }

    private void UpdateTotalTypes()
    {
        if (GameManager.Instance.playerData.hasRedProjectile)
        {
            totalTypesUnloked = 3;
        }
        else if (GameManager.Instance.playerData.hasYellowProjectile)
        {
            totalTypesUnloked = 2;
        }else if (GameManager.Instance.playerData.hasGrayProjectile)
        {
            totalTypesUnloked = 1;
        }
    }

    private void HandleSwapOnProjectile()
    {
        if (GameManager.Instance != null && !GameManager.Instance.playerData.hasShiftAbility)
        {
            return;
        }

        if (Keyboard.current.shiftKey.wasPressedThisFrame)//Presionar shift para intercambiar
        {
            //Validad que exista el proycitl y que siga vivo en escena
            if (proyectilActivo != null)
            {
                //Aqui deberemos corroborar que tipo de accion se desea hacer, si intercambiar y cargar o solo intercambiar
                bool isHoldingAttack = Keyboard.current.jKey.isPressed;
                if (isHoldingAttack)
                {
                    SFXManager.Instance.PlaySFX(clipSwap,swapVolumne);
                    //Si esta presionando J al hacer swap con el proyectil entonces cargara el arma con el proyectil
                    SwapPotitionsAndCharge();
                }
                else
                {
                    SFXManager.Instance.PlaySFX(clipSwap,swapVolumne);
                    //Si presiona el shift para intercambiar sin mantener presionado el ataque entonces el proyectil sigue vivo
                    SwapPotitionsAndRedirect();   
                }
            }
        }
    }

    private void HandleProjectileSelection()
    {

        ProjectileUI projectileUI = projectileHUD.GetComponent<ProjectileUI>();
        UpdateTotalTypes();

        if (Keyboard.current.eKey.wasPressedThisFrame)//Intercambia entre los proyectiles moviendolos a la izquierda
        {   
            currentIndex = (currentIndex + 1) % totalTypesUnloked; //Avanza y da la vuelta
            projectileUI.SetSelectedProjectile(currentIndex);
            NextProjectile();
        }
        if (Keyboard.current.qKey.wasPressedThisFrame)//Intercambia entre los proyectiles moviendolos a la derecha
        {
            currentIndex = (currentIndex -1 + totalTypesUnloked) % totalTypesUnloked; //Retrocede y da la vuetla si baj de 0, por que saben, estamos usando indexes
            projectileUI.SetSelectedProjectile(currentIndex);
            NextProjectile();
        }
    }

    private void HandleShoot()
    {
        //Comprobamos si tiene desbloqueado el proyectil gris, sino lo tiene, simplemente no dispara
        if (GameManager.Instance != null && !GameManager.Instance.playerData.hasGrayProjectile)
        {
            return;
        }
        //Como esta blqueado el proyectil entra y pasa directo al return, por lo que no sigue al siguiente if
        if (Keyboard.current.kKey.wasPressedThisFrame && Time.time >= nextFireTime) //disprar el proyectil
        {
            nextFireTime = Time.time + fireCD;
            Shoot();
        }
    }

    private void Shoot()
    {
        if (currentSelectedPrefab == null || puntoDisparo == null) return;

        Proyectil prefabToSwap = grayPrefab;

        SFXManager.Instance.PlaySFX(shootSound,shootVolumne);

        //Determina la direccion sgun hacia donde mira el personaje
        Vector2 direction = lastAimDirection; // Calcula la direccion dependiendo del ultimo lado al que se apunto

        //1.- Calculamos el angulo en grados basado en el vector de direccion
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        //2.- Creamos la rotacion en  quaternion usando ese angulo en el eje Z
        Quaternion projectileRotation = Quaternion.Euler(0,0,angle);

        //Instanciar proyectil pasando la posicion del punt ode disparo y al nueva rotacion
        Proyectil  newProyectil = Instantiate(currentSelectedPrefab, puntoDisparo.position, projectileRotation);
        newProyectil.Launch(direction);

        if (prefabToSwap != null)
        {
            //Si ya habia un proyectil activo lo dejamos pero para la mecanica de intercambio usaremos el ultimo proyectil disparado
            proyectilActivo = newProyectil;
        }
        
    }

    private void NextProjectile()
    {
        //Obtenemos los datos del GameManager de forma segura

        GameData data = GameManager.Instance != null ? GameManager.Instance.playerData : null;

        //Si por alguna razon el GameManager no existe aun, por seguridad dejamos al menos el gris
        if (data != null)
        {
            //Bucle de seguridad, si el indice acutal apunta a un proyectil bloqueado avanzamos o retrocedemos hasta encontrar uno desbloqueado
            int safeCounter = 0; //Evita bucles inifinitos por si acaso
            while (!IsProjectileUnlocked(currentIndex, data) && safeCounter < totalTypes)
            {
                // Si esta bloqueado, avanzamos al siguietne indice automaticamente
                currentIndex = (currentIndex + 1) % totalTypes;
                safeCounter++;
            }
        }

        switch (currentIndex)
        {
            case 0:
                currentSelectedPrefab = grayPrefab;
                break;
            case 1:
                currentSelectedPrefab = yellowPrefab;
                break;
            case 2:
                currentSelectedPrefab = redPrefab;
                break;
        }
    }

    private bool IsProjectileUnlocked(int index, GameData data)
    {
        switch (index)
        {
            case 0: return data.hasGrayProjectile;
            case 1: return data.hasYellowProjectile;
            case 2: return data.hasRedProjectile;
            default: return false;
        }
    }

    private void SwapPotitionsAndRedirect()
    {
        Vector3 playerPos = transform.position;
        Vector3 projectilePos = proyectilActivo.transform.position;

        //1.- Intercambiar posiciones fisicas
        transform.position = projectilePos;
        proyectilActivo.transform.position = playerPos;

        //2.- Determinar la direccion a la que apunta el jugador actualmetne (Soporta 4 u 8 direcciones)
        Vector2 playerAimDirection = lastAimDirection;
        
        //3.- Reorienta el proyectil para que sigua su camino segun hacia dodne mira el jugador
        proyectilActivo.Redirect(playerAimDirection, 12f);//12f es la velocidad base del proyectil, o la que decidas
    }

    private void SwapPotitionsAndCharge()
    {
        if(proyectilActivo == null) return;

        //Guardamos posiciones
        Vector3 playerPos = transform.position;
        Vector3 projectilePos = proyectilActivo.transform.position;

        //Intercambiamos posiciones fisicas
        transform.position = projectilePos;

        //Cargamos la energia del proyectil en la espada O jugador
        ProjectileType projectileType = proyectilActivo.type;

        PlayerMelee meleeComponent = GetComponent<PlayerMelee>();
        if (meleeComponent != null)
        {
            meleeComponent.ChargeWeapon(projectileType);
        }

        //Destruimos el proyectil ya que fue consuimido al hacer swap
        Destroy(proyectilActivo.gameObject);
        proyectilActivo = null;
    }

    private void HandleAimInput()
    {
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
        {
            lastAimDirection = Vector2.up;
            UpdateFirePointPotition(Vector2.up);
        }
        else if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
        {
            lastAimDirection = Vector2.down;
            UpdateFirePointPotition(Vector2.down);
        }
        else if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            lastAimDirection = Vector2.left;
            UpdateFirePointPotition(Vector2.left);
        }
        else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            lastAimDirection = Vector2.right;
            UpdateFirePointPotition(Vector2.right);
        }
    }

    private void UpdateFirePointPotition(Vector2 direction)
    {
        if(puntoDisparo == null) return;

        //Multiplicamos la direccion por la distancia desea para colocar el firepointal frente arriba o abajo
        puntoDisparo.localPosition = new Vector3(direction.x * firePointDistance, direction.y * firePointDistance, 0f);
    }

    private void OnDrawGizmos()
    {
        //Aseguramos que solo se dibuje si el objeto esta seleccionado o  siempre en escena
        Gizmos.color = Color.red;

        //Si tenemos un firePoint dibujamos una esfera en el 
        if (puntoDisparo != null)
        {
            Gizmos.DrawWireSphere(puntoDisparo.position, 0.2f);

            //Dibujamos uan liena desde el personaje hasta el firepoint o ne la direccion de la mira
            Gizmos.DrawLine(transform.position, puntoDisparo.position);
        }
    }

    public Vector2 getLastAimDirection()
    {
        return lastAimDirection;
    }

}
