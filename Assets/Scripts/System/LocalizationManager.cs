using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
    public class LocalizationEntry
    {
        public string key;
        public string en;
        public string es;
    } 

[Serializable]
public class LocalizationTable
{
    public List<LocalizationEntry> entries = new List<LocalizationEntry>();
}

public class LocalizationManager : MonoBehaviour
{
     public static LocalizationManager Instance {get; private set;}

     [SerializeField] private string currentLanguage = "en"; //Por defecto ingles para la jam
     private Dictionary<string, LocalizationEntry> lookup = new Dictionary<string, LocalizationEntry>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadTable();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadTable()
    {
        lookup.Clear();
        TextAsset jsonFile = Resources.Load<TextAsset>("localization");
        if (jsonFile == null) return;

        LocalizationTable table = JsonUtility.FromJson<LocalizationTable>(jsonFile.text);
        if (table == null || table.entries == null) return;
        foreach (var entry in table.entries)
        {
            if (!string.IsNullOrEmpty(entry.key) && !lookup.ContainsKey(entry.key))
            {
                lookup.Add(entry.key, entry);
            }
        }
        Debug.Log("Load completed");
    }

    public string GetText(string key)
    {
        if (string.IsNullOrEmpty(key) || !lookup.TryGetValue(key, out LocalizationEntry entry))
        {
            return key; //Fallback para notar si falta alguna clave
        }
        return currentLanguage == "es" ? entry.es : entry.en;
    }

    public void SetLanguage(string langCode)
    {
        if (langCode != "en" && langCode != "es") return;
        
        currentLanguage = langCode;

        //Regresca todos los textos activos en la escena actual
        LocalizedText[] activeLabels = FindObjectsByType<LocalizedText>();

        foreach (var label in activeLabels)
        {
            label.RefreshText();
        }
    }

    public void ToggleLanguage()
    {
        SetLanguage(currentLanguage == "en" ? "es" : "en");
    }

    public string GetCurrentLanguage()
    {
        return currentLanguage;
    }
}
