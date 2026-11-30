
using UnityEngine;


public class GameManager : MonoBehaviour
{
    [Header("Boton Continuar")]
    [SerializeField] private GameObject continueBtn;
    //Patron Singleton para acceder facilmente al manager desde cualqueir script ej GameManager.Instance...
    public static GameManager Instance {get; private set;}

    public GameData playerData;

    private void OnEnable()
    {
        bool hasSaveData = GameManager.Instance != null && GameManager.Instance.playerData.unLockedLevel > 1;
        Debug.Log($"Hay datos guardados? {hasSaveData}");
        if (continueBtn != null)
        {
            continueBtn.SetActive(hasSaveData);   
            
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadGameData();
        }
        else
        {
            Destroy(gameObject); //Evita duplicados si regresas al menu principal
        }
    }

    private void Start()
    {
        LocalizationManager.Instance?.SetLanguage("en");
    }

    public void LoadGameData()
    {
        playerData = SaveSystem.LoadData();
    }

    public void SaveGameData()
    {
        SaveSystem.SaveData(playerData);
    }

}
