using UnityEngine;

[RequireComponent(typeof(Collision2D))]

public class BossCameraZoneTrigger : MonoBehaviour
{
    [Header("Comportamiento del trigger")]
    [SerializeField] private bool entrandoEnPelea = false;

    [Header("Limites de campo batalla")]
    [SerializeField] private Transform nuevoLimiteMin;
    [SerializeField] private Transform nuevoLimiteMax;

    [Header("Camara")]
    [SerializeField] private CaneraFollow cameraFollow;

    [Header("Inicializar al boss")]
    [SerializeField] private GameObject BossPrefab;
    [SerializeField] private SceneMusicTrigger bossMusicTrigger;


    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.CompareTag("Player")) return;
        if(cameraFollow == null) return;

        if (entrandoEnPelea)
        {
            if (nuevoLimiteMin != null && nuevoLimiteMax != null)
            {
                cameraFollow.NewLimits(nuevoLimiteMin,nuevoLimiteMax);
            }
            bossMusicTrigger.PlaySceneMusic();
            BossPrefab.SetActive(true);
        }
        else
        {
            if (nuevoLimiteMin != null && nuevoLimiteMax != null)
            {
                cameraFollow.NewLimits(nuevoLimiteMin, nuevoLimiteMax);
            }
            else
             {
                cameraFollow.RestoreOriginalLimits();
             }
        }
        gameObject.SetActive(false);
    }
}
