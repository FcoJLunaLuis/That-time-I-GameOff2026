using UnityEngine;

[RequireComponent(typeof(Collision2D))]
public class TP_Stone : MonoBehaviour
{
    [Header("Destino del tp")]
    [SerializeField] private Transform destino;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(destino == null) return;
        if(!collision.CompareTag("Player")) return;

        collision.transform.position = destino.position;

        if (collision.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
        {
            rb.linearVelocity = Vector2.zero;
        }
        
    }
}
