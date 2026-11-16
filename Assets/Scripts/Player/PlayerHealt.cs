using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerHealt : MonoBehaviour
{

    [Header("Configuracion de vida")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealt;

    [Header("Referencias HUD")]
    [SerializeField] private Image healtBarFill;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealt = maxHealth;
        UpdateHealthUI();
    }

    // Update is called once per frame
    public void TakeDamage(int damageAmount)
    {
        currentHealt -= damageAmount;
        currentHealt = Mathf.Clamp(currentHealt, 0, maxHealth); //Evita que baje de 0

        UpdateHealthUI();
        if (currentHealt <= 0)
        {
            Die();
        }
    }

    //Metodo para curar al personaje
    public void Heal(int healAmount)
    {
        currentHealt += healAmount;
        currentHealt = Mathf.Clamp(currentHealt,0,maxHealth);
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (healtBarFill != null)
        {
            //Dividimos la vida acutal entre la maxima para obtener un valor entre 0.0 y 1.0
            healtBarFill.fillAmount = (float)currentHealt / maxHealth;
        }
    }

    private void Die()
    {
        Debug.Log("El jugador ha morido");
    }
}
