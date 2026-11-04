using System;
using Unity.VisualScripting;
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
    private Proyectil currentSelectedPrefab;
    private int currentIndex = 0;
    private const int totalTypes = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Proyectil por defecto
        currentSelectedPrefab = grayPrefab;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            currentIndex = (currentIndex + 1) % totalTypes; //Avanza y da la vuelta
            NextProjectile();
        }
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            currentIndex = (currentIndex -1 + totalTypes) % totalTypes; //Retrocede y da la vuetla si baj de 0, por que saben, estamos usando indexes
            NextProjectile();
        }

        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (currentSelectedPrefab == null || puntoDisparo == null) return;

        //Determina la direccion sgun hacia donde mira el personaje
        Vector2 direction = transform.right; // Calcula la direccion basada en tu sprite

        //Instanciar proyectil
        Proyectil  newProyectil = Instantiate(currentSelectedPrefab, puntoDisparo.position, Quaternion.identity);
        newProyectil.Launch(direction);
    }

    private void NextProjectile()
    {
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
        
        /* if(currentSelectedPrefab.type == ProjectileType.Gray ) currentSelectedPrefab = yellowPrefab;
        if(currentSelectedPrefab.type == ProjectileType.Yellow ) currentSelectedPrefab = redPrefab;
        if(currentSelectedPrefab.type == ProjectileType.Red ) currentSelectedPrefab = grayPrefab; */
    }


}
