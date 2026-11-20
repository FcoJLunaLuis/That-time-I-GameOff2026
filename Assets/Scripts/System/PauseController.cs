using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private GameObject pausePanel;

    [Header("Bloqueos Opcionales")]
    [Tooltip("Como cuando mueres y no quieres que el player pueda moverse o disparar")]
    [SerializeField] private PlayerHealt playerHealt;
    [SerializeField] private Behaviour[] playerComponentsToDisplay;

    [Header("Canvas de victoria")]
    [Tooltip("Aqui agrega el canvas de victoria pare evitar que se superponga el de pausa")]
    [SerializeField] private GameObject victoryPanel;

    [Header("Escenas")]
    [SerializeField] private string mainMenuSceneName ="";

    private bool isPause;
    private bool isPlayerDead;

    private void Awake()
    {
        SetPauseState(false, force:true);
    }

    private void OnEnable()
    {
        if (playerHealt == null)
        {
            playerHealt = FindAnyObjectByType<PlayerHealt>();
        }

        if (playerHealt != null)
        {
            playerHealt.OnPlayerDied -= HandlePlayerDied;
            playerHealt.OnPlayerDied += HandlePlayerDied;
        }
    }

    private void OnDisable()
    {
        if (playerHealt != null)
        {
            playerHealt.OnPlayerDied -= HandlePlayerDied;
        }

        //Seguridad por si se destruye o descara la escena estando en pausa
        Time.timeScale =  1f;
    }

    private void Update()
    {
        if(isPlayerDead) return;

        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    private void HandlePlayerDied()
    {
        isPlayerDead = true;
        if (isPause)
        {
            SetPauseState(false, force:true);
        }
    }

    public void TogglePause()
    {
        bool isVictoryOpen = victoryPanel != null && victoryPanel.activeInHierarchy;
        if(isPlayerDead || isVictoryOpen) return;
        if (isPlayerDead && !isPause) return;
        SetPauseState(!isPause);
    }

    public void ResumeGame()
    {
        SetPauseState(false);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        isPause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu(){
        Time.timeScale = 1f;
        isPause = false;
        if (!string.IsNullOrEmpty(mainMenuSceneName))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    private void SetPauseState(bool pause, bool force = false)
    {
        if (!force && isPause == pause) return;
        
        isPause = pause;

        if (pausePanel != null)
        {
            pausePanel.SetActive(isPause);
        }

        Time.timeScale = isPause ? 0f:1f;

        if (playerComponentsToDisplay != null)
        {
            foreach (Behaviour component in playerComponentsToDisplay)
            {
                if (component != null)
                {
                    component.enabled = !isPause;
                }
            }
        }
    }
}
