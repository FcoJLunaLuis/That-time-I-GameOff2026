using UnityEngine;

public class GameManager : MonoBehaviour
{
    //Patron Singleton para acceder facilmente al manager desde cualqueir script ej GameManager.Instance...
    public static GameManager Instance {get; private set;}

    public GameData playerData;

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

    public void LoadGameData()
    {
        playerData = SaveSystem.LoadData();
    }

    public void SaveGameData()
    {
        SaveSystem.SaveData(playerData);
    }

}
