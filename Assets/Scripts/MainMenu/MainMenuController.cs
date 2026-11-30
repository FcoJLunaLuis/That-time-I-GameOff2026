using UnityEngine;


public class MainMenuController : MonoBehaviour
{

    [Header("Paneles a ocultar en creditos")]
    [SerializeField] private GameObject mainButtonsPanel;
    [SerializeField] private GameObject creditsPanel;
    [Header("Titulo ES/EN")]
    [SerializeField] private GameObject titleEN;
    [SerializeField] private GameObject titleES;
    [SerializeField] private LocalizationManager localizationManager;

    public void OnNewGameClicked()
    {
        Time.timeScale = 1f;
        GameManager.Instance.playerData = new GameData();
        SaveSystem.SaveData(GameManager.Instance.playerData);
        MusicManager.Instance.ClearAllSavedPositions();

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
        if(titleEN == null || mainButtonsPanel == null || creditsPanel == null || titleES == null) return;

        if (localizationManager.GetCurrentLanguage() == "es")
        {
            titleES.SetActive(false);
        }else if (localizationManager.GetCurrentLanguage() == "en")
        {
            titleEN.SetActive(false);
        }

        mainButtonsPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void OnReturnToTitleClicled()
    {
        if(titleEN == null || mainButtonsPanel == null || creditsPanel == null || titleES == null) return;

        if (localizationManager.GetCurrentLanguage() == "es")
        {
            titleES.SetActive(true);
        }else if (localizationManager.GetCurrentLanguage() == "en")
        {
            titleEN.SetActive(true);
        }
        mainButtonsPanel.SetActive(true);
        creditsPanel.SetActive(false);
    }

    public void onEsEnClicked()
    {
        LocalizationManager.Instance.ToggleLanguage();
        if (titleEN == null || titleES == null) return;

        string language = localizationManager.GetCurrentLanguage();

        if (language == "es")
        {
            titleES.SetActive(true);
            titleEN.SetActive(false);
        }
        else if(language == "en")
        {
            titleES.SetActive(false);
            titleEN.SetActive(true);
        }
    }

    public void OnExitCliked()
    {
        Application.Quit();
    }
}
