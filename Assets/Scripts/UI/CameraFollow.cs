using Unity.VisualScripting;
using UnityEngine;

public class CaneraFollow : MonoBehaviour
{
    [SerializeField] private Transform target; //Arrastra aqui a tu jugador
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.5f, -10f); //Poco arriba del jugador y en Z = -10
    [SerializeField] private float smoothTime = 0.15f; // Que tan rapido te alcanza (menor = mas pegada)
    private Vector3 currentVelocity = Vector3.zero;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void LateUpdate() {
        if(target == null) return;

        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position,targetPosition, ref currentVelocity, smoothTime);
    }
}
