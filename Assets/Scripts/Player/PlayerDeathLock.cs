using Unity.VisualScripting;
using UnityEngine;

public class PlayerDeathLock : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private PlayerHealt playerHealt;

    [Header("Componentes a desactivar al morir")]
    [Tooltip("Arrastra aqui los scripts del player")]
    [SerializeField] private Behaviour[] componentsToDisable;

    [Header("Fisicas opcional")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private bool zeroVelocityOnDeath = true;

    private void Awake()
    {
        if (playerHealt == null)
        {
            playerHealt = GetComponent<PlayerHealt>();
        }

        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }
    }

    private void OnEnable() {
        if (playerHealt != null)
        {
            playerHealt.OnPlayerDied -= HandlePLayerDied;
            playerHealt.OnPlayerDied += HandlePLayerDied;
        }    
    }

    private void OnDisable() {
        if (playerHealt != null)
        {
            playerHealt.OnPlayerDied -= HandlePLayerDied;
        }
    }

    private void HandlePLayerDied()
    {
        if (componentsToDisable != null)
        {
            foreach (Behaviour component in componentsToDisable)
            {
                if (component != null)
                {
                    component.enabled = false;
                }
            }
        }

        if (zeroVelocityOnDeath && rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }
}
