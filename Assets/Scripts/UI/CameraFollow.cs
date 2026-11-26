using UnityEngine;

public class CaneraFollow : MonoBehaviour
{
    [Header("Objetivo")]
    [SerializeField] private Transform target; //Arrastra aqui a tu jugador
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.5f, -10f); //Poco arriba del jugador y en Z = -10
    [SerializeField] private float smoothTime = 0.15f; // Que tan rapido te alcanza (menor = mas pegada)

    [Header("Limites del Nivel")]
    [SerializeField] private Transform limitMin;
    [SerializeField] private Transform limitMax;


    private Camera cam;
    private Vector3 currentVelocity = Vector3.zero;

    private float minX, maxX, minY, maxY;

    private Transform deafaultMin;
    private Transform defaultMax;

    private void Start() {
        cam = GetComponent<Camera>();

        defaultMax = limitMax;
        deafaultMin = limitMin;

        //Si asignaste los limites en la escena, calculamos el area permitida
        if (limitMin != null && limitMax != null)
        {
            CalcularCameraBounds();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void LateUpdate() {
        if(target == null) return;

        //1 Posiscion deseada basad en el jugador
        Vector3 targetPosition = target.position + offset;

        //2 TSi tenemos limites configurados, aplicamos Mathf.Clamp()
        if (limitMin != null && limitMax != null)
        {
            float clampedX = Mathf.Clamp(targetPosition.x, minX,maxX);
            float clampedY = Mathf.Clamp(targetPosition.y,minY,maxY);

            targetPosition = new Vector3(clampedX, clampedY, targetPosition.z);
        }

        //3 Seguimiento sauyave con smoothDamp

        transform.position = Vector3.SmoothDamp(transform.position,targetPosition, ref currentVelocity, smoothTime);
    }

    public void NewLimits(Transform newMin, Transform newMax)
    {
        limitMin = newMin;
        limitMax = newMax;

        if (limitMin != null && limitMax != null)
        {
            CalcularCameraBounds();
        }
    }

    public void RestoreOriginalLimits()
    {
        NewLimits(deafaultMin, defaultMax);
    }

    private void CalcularCameraBounds()
    {
        //Calculamos el tamaño visual real de la camara ortografiac en unidades del mundo
        float orthographicSize = cam.orthographicSize;
        float halfHeight = orthographicSize;
        float halfWidth = orthographicSize * cam.aspect; //Multiplicamos por la proporcion 16:9

        //Ajustamos los limites sumando/restando el margen de la pantalla para que al camara no muestre fuera del mapa al lelgar a las esquinas

        minX = limitMin.position.x + halfWidth;
        maxX = limitMax.position.x - halfWidth;
        minY = limitMin.position.y + halfHeight;
        maxY = limitMax.position.y - halfHeight;
    }
}
