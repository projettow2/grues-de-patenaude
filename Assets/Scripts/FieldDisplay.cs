using UnityEngine;
using TMPro;

public class FieldDisplay : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text labelText;
    public TMP_Text valueText;

    [Header("Field Identifier")]
    public string fieldName;   // ex: "Manufacturer", "Model", etc.

    void OnEnable()
    {
        FieldEvents.OnUpdateFieldValue.AddListener(OnExternalValueChanged);
    }

    void OnDisable()
    {
        FieldEvents.OnUpdateFieldValue.RemoveListener(OnExternalValueChanged);
    }

    // Appelé quand un event global est lancé
    private void OnExternalValueChanged(string changedField, object newValue)
    {
        if (changedField != fieldName) return;

        SetValue(newValue.ToString());
    }

    public void SetLabel(string label)
    {
        if (labelText != null)
            labelText.text = label + " :";
    }

    public void SetValue(string value)
    {
        if (valueText != null)
            valueText.text = value;
    }

    public string GetValue()
    {
        return valueText != null ? valueText.text : "";
    }
}