using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryMenu : MonoBehaviour
{
    //Metodo para el boton de continuar al siguietne nivel
    public void LoadNextLeven()
    {

        Debug.Log("Oh si nivel siguiente prra");
        /* Time.timeScale = 1f; // Muy importante restaurar el tiempo antes de cambiar de escena o nivel

        //Aqui podemos cargar el siguiente nivel cargando la nueva escena
        int currenctSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currenctSceneIndex +1);  */
    }

    //Metodo para regresar al menu principal
    public void LoadMainMenu()
    {

        Debug.Log("Oh si perra menu principal");
        /* Time.timeScale =1f;
        SceneManager.LoadScene("MainMenu"); *///NombreProvicional pero si se cambia el nombre se debe cambiar aqui tambien por la escena que sea el menu principal
    }
}
