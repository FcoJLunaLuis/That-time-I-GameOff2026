using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealt : MonoBehaviour
{

    public event Action OnPlayerDied;

    [Header("Configuracion de vida")]
    [SerializeField, Min(1)] private int maxHealth = 100;
    [SerializeField] private int currentHealt;
    [SerializeField] private bool isDead; //Este bool nos servira para evitar que el player ejecute codigo dos veces si es que lo golpean y cae al vacio o si lo golpean, muere y lo vuelven a golpear

    [Header("Referencias HUD")]
    [SerializeField] private Image healtBarFill;
    [SerializeField] private Animator anim;
    [SerializeField] private float deathScreenDelay = 1f;

    [Header("Referencias sfx")]
    [SerializeField] private AudioClip takeDamage;
    [SerializeField] private AudioClip playerDie;
    [SerializeField] private float volumeDamage = 0.75f; 
    [SerializeField] private float volumeDie = 0.75f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealt = maxHealth;
        isDead = false;
        UpdateHealthUI();
        if (anim == null)
        {
            anim = GetComponent<Animator>();
        }
    }

    // Update is called once per frame
    public void TakeDamage(int damageAmount)
    {
        if (isDead || damageAmount <= 0) return;

        currentHealt = Mathf.Clamp(currentHealt - damageAmount, 0, maxHealth); //Evita que baje de 0

        SFXManager.Instance.PlaySFX(takeDamage,volumeDamage);
        anim.SetTrigger("damage_take");

        UpdateHealthUI();

        if (currentHealt <= 0)
        {
            Die();
        }
    }

    public void Kill()
    {
        if(isDead) return;

        currentHealt = 0;
        UpdateHealthUI();
        Die();
    }

    //Metodo para curar al personaje
    public void Heal(int healAmount)
    {
        if(isDead || healAmount <= 0) return;

        currentHealt = Mathf.Clamp(currentHealt + healAmount,0,maxHealth);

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
        if(isDead) return;
        isDead = true;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        SFXManager.Instance.PlaySFX(playerDie,volumeDie);
        
        anim.SetTrigger("die");

        gameObject.GetComponent<PlayerMovement>().enabled = false;
        gameObject.GetComponent<PlayerShooter>().enabled = false;

        StartCoroutine(DieSequence());
    }

    private IEnumerator DieSequence()
    {
        yield return new WaitForSeconds(deathScreenDelay);
        OnPlayerDied?.Invoke();
    }
}
