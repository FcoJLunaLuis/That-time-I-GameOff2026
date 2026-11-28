using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{

    [Header("Configuracion de movimiento")]
    [SerializeField] private float moveSpeed =8f;

    [Header("Configuracion de Salto")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float maxJumpHeigth = 3.5f; // Limite exacto de altura en unidades de Unity
    [SerializeField] private Transform groundCheck; //Objeto bacio en los pies del jugador 
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float cortarJumpHeight = 0.5f;
    [SerializeField] private float coyoteTime = 0.12f;

    [SerializeField] private Animator anim;
    private float coyoteTimeCounter;

    [SerializeField] private bool isGrounded;
    private bool isJumping;
    private float jumpStartY;

    private Rigidbody2D rb;
    private PlayerControls controls;
    private Vector2 moveinput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Evita que el objeto ruede o rote si choca con algo
        rb.freezeRotation = true;
        if (anim == null)
        {
            anim = GetComponent<Animator>();    
        }

        controls = new PlayerControls();
    }

    void OnEnable()
    {
        //Activamos el mapa de acciones cuando el objeto esta activo
        controls.Gameplay.Enable();
    }

    void OnDisable()
    {
        //Desactivamos los controles al desactivar el objeto para ahorrar recursos
        controls.Gameplay.Disable();
    }

    void Update()
    {
        //Leemos el valor del vector2 directamente desde el input System
        moveinput = controls.Gameplay.Move.ReadValue<Vector2>();
        HandleJump();
        HandleSaveForTest();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveinput.x * moveSpeed, rb.linearVelocity.y);
        bool isRunning = isGrounded && Mathf.Abs(rb.linearVelocity.x) > 0.1f;
        anim.SetBool("isRuning",isRunning);
    }

    private void HandleJump()
    {
        //Revisar si tocamos el suelo
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius,groundLayer);

        anim.SetBool("isGrounded", isGrounded);

        if (GameManager.Instance != null && !GameManager.Instance.playerData.hasJumpAbility)
        {
            return;
        }

        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        //Si tocamos el suelo y ya ibamos cayendo, resetamos el estado de salto
        if (isGrounded && rb.linearVelocity.y <= 0.1f)
        {
            isJumping = false;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && coyoteTimeCounter > 0f && !isJumping)
        {
            isJumping = true;
            coyoteTimeCounter = 0f;
            jumpStartY = transform.position.y; //Guardamos la altura desde donde despego
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        anim.SetFloat("velocityY",rb.linearVelocity.y);

        //Limite de altura (Techo invisible)
        if (isJumping && rb.linearVelocity.y > 0)
        {
            float currentJumpHeight = transform.position.y - jumpStartY;

            if (currentJumpHeight >= maxJumpHeigth)
            {
                //Cortamos  el impulso verticual al llegar al limite
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, cortarJumpHeight);
                isJumping = false;
            }
        }

        //Gravedad extra al caer para quitar esa sensacion "Flotante"

        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier -1 ) * Time.deltaTime;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(groundCheck.position,groundCheckRadius);
    }

    private void HandleSaveForTest()
    {
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            SaveSystem.SaveData(GameManager.Instance.playerData);
        }
    }
}
