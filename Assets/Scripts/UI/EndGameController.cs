using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameController : MonoBehaviour
{

    [Header("Nombre escena menu principal")]
    [SerializeField] private string mainMenuSceneName = "";
    [SerializeField] private SceneMusicTrigger finalClip;
    [SerializeField] private GameObject EndGamePanel;

    void Update()
    {
        if (EndGamePanel.activeInHierarchy)
        {
            finalClip.PlaySceneMusic();
        }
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
