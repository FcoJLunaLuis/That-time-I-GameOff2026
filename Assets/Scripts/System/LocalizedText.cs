using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] private string key;
    private TMP_Text label;

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        RefreshText();        
    }

    public void RefreshText()
    {
        if(label == null || LocalizationManager.Instance == null) return;
        label.text = LocalizationManager.Instance.GetText(key);
    }
}
