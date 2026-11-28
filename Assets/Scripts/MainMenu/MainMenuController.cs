using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{

    [Header("Paneles a ocultar en creditos")]
    [SerializeField] private GameObject titlePanel;
    [SerializeField] private GameObject mainButtonsPanel;
    [SerializeField] private GameObject creditsPanel;
    public void OnNewGameClicked()
    {
        Time.timeScale = 1f;
        GameManager.Instance.playerData = new GameData();
        SaveSystem.SaveData(GameManager.Instance.playerData);

        SceneTransitionManager.Instance.LoadScene("Level_01");

    }

    public void OnContinueClicked()
    {
        Time.timeScale = 1f;
        int levelToLoad = GameManager.Instance.playerData.unLockedLevel;
        switch (levelToLoad)
        {
            case 2:
                SceneTransitionManager.Instance.LoadScene("Level_02");
                break;
            case 3:
                SceneTransitionManager.Instance.LoadScene("Level_03");
                break;
            case 4:
                SceneTransitionManager.Instance.LoadScene("Level_04");
                break;
            case 5:
                SceneTransitionManager.Instance.LoadScene("Level_05");
                break;
        }

    }

    public void OnCreditsClicked()
    {
        if(titlePanel == null || mainButtonsPanel == null || creditsPanel == null) return;
        titlePanel.SetActive(false);
        mainButtonsPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void OnReturnToTitleClicled()
    {
        if(titlePanel == null || mainButtonsPanel == null || creditsPanel == null) return;
        titlePanel.SetActive(true);
        mainButtonsPanel.SetActive(true);
        creditsPanel.SetActive(false);
    }

    public void onEsEnClicked()
    {
        LocalizationManager.Instance.ToggleLanguage();
    }

    public void OnExitCliked()
    {
        Application.Quit();
    }
}
