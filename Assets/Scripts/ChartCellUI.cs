using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChartCellUI : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text text;
    public Button button;
    public Image background;

    // Cellule sélectionnée globalement
    public static ChartCellUI SelectedCell;


    // Données internes de la cellule
    private float load;
    private float radius;
    private float length;
    private float angle;
    private ChartType type;
    private string outrigger;

    private void Awake()
    {
        background.enabled = false; // invisible par défaut
        button.onClick.AddListener(OnCellClicked);
    }

    public void SetEmpty()
    {
        text.text = "-\n-";
        button.interactable = false;
        background.enabled = false;
    }

    public void SetData(float load, float radius, float length, float angle, ChartType type, string outrigger)
    {
        this.load = load;
        this.radius = radius;
        this.length = length;
        this.angle = angle;
        this.type = type;
        this.outrigger = outrigger;

        text.text = $"{load}\n{angle}";
        button.interactable = true;
    }

    private void OnCellClicked()
    {
        // 1) Désélectionner l’ancienne cellule
        if (SelectedCell != null)
            SelectedCell.background.enabled = false;

        // 2) Sélectionner celle-ci
        SelectedCell = this;
        background.enabled = true;

        // 3) Remplir LiftContext
        LiftContext.Load = load;
        LiftContext.Radius = radius;
        LiftContext.Length = length;
        LiftContext.Angle = angle;
        LiftContext.Type = type;
        LiftContext.Outrigger = outrigger;
        LiftContext.HasSelection = true;

        Debug.Log($"📌 Cell selected: Load={load}, R={radius}, L={length}, A={angle}, Type={type}, Outrigger={outrigger}");
    }
}