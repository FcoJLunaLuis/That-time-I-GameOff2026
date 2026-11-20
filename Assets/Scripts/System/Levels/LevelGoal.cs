using UnityEngine;

public class LevelGoal : MonoBehaviour
{
    [Header("UI Victoria")]
    [SerializeField] private GameObject victoryCanvas; // EL panel o canvas de victoria que aparecera
    private bool levelCompleted = false;

    private void Start()
    {
        LocalizationManager.Instance?.SetLanguage("en");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Verificamos si el que choco con la meta es el jugador
        if (!levelCompleted && collision.CompareTag("Player"))
        {
            levelCompleted = true;
            TriggerVictory();
        }
    }

    private void TriggerVictory()
    {
        Debug.Log("Nivel superado");

        //1. Mostramos la pantalla de victoria si esta asignada
        if (victoryCanvas != null)
        {
            victoryCanvas.SetActive(true);
        }

        //2. Actualizamos los datos de guardado se desbloquea el siguietne nivel
        if (GameManager.Instance != null)
        {
            //Supongamos que avanzamos al siguietne nivel en el progreso
            GameManager.Instance.playerData.unLockedLevel++;
            GameManager.Instance.SaveGameData();
        }

        //3. Pausamos el timepo del juego para congelar al accion
        Time.timeScale =0f;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector3 cubeSize = new Vector3(1f,2f,0f);
        Gizmos.DrawWireCube(gameObject.transform.position,cubeSize);
    }
}
