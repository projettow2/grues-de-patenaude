using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CableButtonUI : MonoBehaviour
{
    public TextMeshProUGUI label;

    private Cable cable;
    private Menu_Equipement menu;

    public void Init(Cable cable, Menu_Equipement menu)
    {
        this.cable = cable;
        this.menu = menu;

        label.text = cable.Description; // tu voulais utiliser la description
    }

    public void OnClick()
    {
        menu.SelectCable(cable);
    }
}