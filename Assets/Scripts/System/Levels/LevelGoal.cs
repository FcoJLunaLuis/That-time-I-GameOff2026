using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelGoal : MonoBehaviour
{
    [Header("UI Victoria")]
    [SerializeField] private GameObject victoryCanvas; // EL panel o canvas de victoria que aparecera
    [SerializeField] private bool finalLevel = false; //Si es el nivel final, se marca como true y se borra la gamedata para iniciar desde el nivel 1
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
            Debug.Log("Nivel completo");
            levelCompleted = true;
            TriggerVictory();

            if (finalLevel)
            {
                SaveSystem.DeleteSaveData();
            }
        }
    }

    private void TriggerVictory()
    {
        //1. Mostramos la pantalla de victoria si esta asignada
        if (victoryCanvas != null && finalLevel)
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
        /* Time.timeScale = 0f; */

        //TODO aqui debemos verificar si es finallevel o no, para activar el victorycanvas que en este caso es el canvas de la escena final
        if (!finalLevel)
        {
            int currenctSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneTransitionManager.Instance.LoadScene(GetSceneNameForLevel(currenctSceneIndex));    
        }
    }

    private string GetSceneNameForLevel(int levelNumber)
    {
        return $"Level_0{levelNumber+1}";
    }

}
