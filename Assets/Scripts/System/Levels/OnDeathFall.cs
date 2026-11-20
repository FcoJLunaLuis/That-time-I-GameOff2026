using UnityEngine;

public class OnDeathFall : MonoBehaviour
{

    private void Reset()
    {
        //Asegura que el collider2D sea tigger al eagregar el script
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerHealt playerHealt = collision.GetComponentInParent<PlayerHealt>();

        if (playerHealt != null && collision.CompareTag("Player"))
        {
            playerHealt.Kill();
        }
    }
}
