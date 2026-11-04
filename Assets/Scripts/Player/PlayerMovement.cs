using System;
using Unity.Hierarchy.Editor;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{

    [Header("Configuracion de movimiento")]
    [SerializeField] private float moveSpeed =8f;

    private Rigidbody2D rb;
    private PlayerControls controls;
    private Vector2 moveinput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Evita que el objeto ruede o rote si choca con algo
        rb.freezeRotation = true;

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
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveinput.x * moveSpeed, rb.linearVelocity.y);
    }
}
