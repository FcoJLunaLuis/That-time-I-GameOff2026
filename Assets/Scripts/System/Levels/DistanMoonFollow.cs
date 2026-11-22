using UnityEngine;

public class DistanMoonFollow : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform playerTransform;

    [Header("Posicion relativa a la camara cuando esta quiero")]
    [Tooltip("Desplazamiento respecto al centro de la camara")]
    [SerializeField] private Vector2 restOffSetFromCamera = new Vector2(4.5f,3.0f);

    [Header("Desfase al moverse")]
    [Tooltip("Que tanto se queda atras en direccion opuesta al movimiento del jugador")]
    [SerializeField] private float movementLagFactor = 0.25f;
    [SerializeField] private float maxLagOffset = 2.0f;

    [Header("Suavisado")]
    [Tooltip("Menor tiempo = responde mas rapido; mayor tiempo = se siente mas lejana y pesada")]
    [SerializeField] private float smoothTime = 0.45f;

    private Vector3 currentVelocity;
    private Vector3 lastPLayerPos;

    private void Start()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (playerTransform == null)
        {
            PlayerHealt player = FindAnyObjectByType<PlayerHealt>();
        }

        if (playerTransform != null)
        {
            lastPLayerPos = playerTransform.position;
        }

        //Coloca la luna en su posicion de reposo al iniciar para que aparezca ya encuadrada
        if (cameraTransform != null)
        {
            transform.position = new Vector3(
                cameraTransform.position.x + restOffSetFromCamera.x,
                cameraTransform.position.y + restOffSetFromCamera.y,
                transform.position.z
            );
        }
    }

    private void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 lagOffset = Vector3.zero;

        if (playerTransform != null && Time.deltaTime > 0f)
        {
            //Velocidad aproximada del jugador en unidades por segundo
            Vector3 playerVelocity = (playerTransform.position - lastPLayerPos) / Time.deltaTime;
            lastPLayerPos = playerTransform.position;

            //Al moverse a la derecha (+X) el desfase tira un poco hacia atras (-X)
            Vector3 rawLag = -playerVelocity * movementLagFactor;
            rawLag.z = 0f;
            lagOffset = Vector3.ClampMagnitude(rawLag, maxLagOffset);
        }

        Vector3 targetPosition = new Vector3(
            cameraTransform.position.x + restOffSetFromCamera.x + lagOffset.x,
            cameraTransform.position.y + restOffSetFromCamera.y + lagOffset.y,
            transform.position.z
        );

        //Usamos unscaledDeltaTime pos si en algun moment ose congela el timeScale o  deltatime normal
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref currentVelocity,
            smoothTime,
            Mathf.Infinity,
            Time.deltaTime
        );
    }

}
