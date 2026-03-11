using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CableButtonScript : MonoBehaviour
{
    public Cable cableData;
    public TextMeshProUGUI label;
    public Image background;

    public void Initialize(Cable cable)
    {
        cableData = cable;

        label.text =
            $"{cable.Description}  (Pull line: {cable.NominalCapacity_lbs} lbs)\n" +
            $"diamètre = {cable.Diameter_in} in , masse = {cable.Mass_lbs_per_ft} lbs/ft";
    }
}