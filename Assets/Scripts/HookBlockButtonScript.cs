using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HookBlockButtonScript : MonoBehaviour
{
    public HookBlock hookData;          // Le hook réel (du XML)
    public Image background;            // L’image du root pour le highlight
    public TextMeshProUGUI label;       // Le texte du hook

    public void Initialize(HookBlock hook)
    {
        hookData = hook;
        label.text =  $"{hook.Description}\n" +
                        $"masse= {hook.Weight_lbs} lbs — capacité: {hook.Capacity_lbs} lbs";

    }
}