using System.IO;
using UnityEngine;

public class SaveSystem
{
    private static string saveFileName = "player_progress.json";

    //Guardar los datos actuales en un archivo JSON
    public static void SaveData(GameData data)
    {
        string json = JsonUtility.ToJson(data, true); // true formatea el json para sea legible si lo abres con el block de notas
        string paht = Application.persistentDataPath + "/" + saveFileName;

        File.WriteAllText(paht,json);
        Debug.Log("Progreso guardado en: " + paht);
    }

    //Cargar los datos del archivo JSON (o crea unos nuevos por defecto sino existen)
    public static GameData LoadData()
    {
        string paht = Application.persistentDataPath + "/" + saveFileName;
        if (File.Exists(paht))
        {
            string json = File.ReadAllText(paht);
            GameData data = JsonUtility.FromJson<GameData>(json);
            Debug.Log("Progreso de cargado con exito");
            return data;
        }
        else
        {
            Debug.Log("No se encontro arvhico de guardado, creando nueva partida");
            return new GameData();
        }
    }

    //Borrar guardado por si cualquier cosa en la jam
    public static void DeleteSaveData()
    {
        string path = Application.persistentDataPath + "/" + saveFileName;
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("Archivo de guardado borrado");
        }
    }
}
