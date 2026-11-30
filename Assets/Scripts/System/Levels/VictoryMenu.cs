using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryMenu : MonoBehaviour
{
    //Metodo para el boton de continuar al siguietne nivel
    public void LoadNextLeven()
    {
        Time.timeScale = 1f; // Muy importante restaurar el tiempo antes de cambiar de escena o nivel

        //Aqui podemos cargar el siguiente nivel cargando la nueva escena
        int currenctSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneTransitionManager.Instance.LoadScene(GetSceneNameForLevel(currenctSceneIndex)); 
    }

    //Metodo para regresar al menu principal
    public void LoadMainMenu()
    {
        Time.timeScale =1f;
        SceneManager.LoadScene("MainMenu");
    }

    private string GetSceneNameForLevel(int levelNumber)
    {
        return $"Level_0{levelNumber+1}";
    }
}
