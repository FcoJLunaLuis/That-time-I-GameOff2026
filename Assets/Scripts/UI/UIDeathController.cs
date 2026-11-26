
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIDeathController : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private GameObject deathCanvas;
    [SerializeField] private Button btn_retry;
    [SerializeField] private string mainMenuSceneName = "";

    [Header("Vida Jugador")]
    [SerializeField] private PlayerHealt playerHealt;

    private void Awake()
    {
        // Aegura que al pantalla inicie oculta
        if (deathCanvas != null)
        {
            deathCanvas.SetActive(false);
        }

        if (btn_retry != null)
        {
            btn_retry.onClick.AddListener(RetryLevel);
        }
    }

    private void OnEnable()
    {
        TrySuscribe();
    }

    private void Start()
    {
        //Respaldo por si PLaherHealt inicializa o aparece en start
        TrySuscribe();
    }

    private void OnDisable()
    {
        Unsuscribe();
    }

    private void TrySuscribe()
    {
        if (playerHealt == null)
        {
            playerHealt = FindAnyObjectByType<PlayerHealt>();
        }

        if (playerHealt != null)
        {
            //Evita suscripciones duplicadadas usando -= antes de +=
            playerHealt.OnPlayerDied -= HandlePlayerDied;
            playerHealt.OnPlayerDied += HandlePlayerDied;
        }
    }

    private void Unsuscribe()
    {
        if (playerHealt != null)
        {
            playerHealt.OnPlayerDied -= HandlePlayerDied;
        }
    }

    private void HandlePlayerDied()
    {
        if (deathCanvas != null)
        {
            deathCanvas.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);        

    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(mainMenuSceneName))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }


}
