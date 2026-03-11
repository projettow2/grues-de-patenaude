using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Menu_Grue : Menu
{
    private TMP_Dropdown dropdown;
    public Transform infoRoot;
    public ScrollRect scrollRect;


    private void OnEnable()
    {
        if (dropdown == null)
        {
            dropdown = GetComponentInChildren<TMP_Dropdown>();
        }

        LoadGrueXMLs();
    }

    private void LoadGrueXMLs()
    {
        dropdown.ClearOptions();
        System.Collections.Generic.List<string> names = new System.Collections.Generic.List<string>();

        string[] files = Paths.GetXmlFiles(Paths.FOLDER_GRUES);
        names.Add("---");
        foreach (string file in files)
        {
            Debug.Log(System.IO.Path.GetFileNameWithoutExtension(file));
            names.Add(System.IO.Path.GetFileNameWithoutExtension(file));
        }
        dropdown.AddOptions(names);
    }

    public void LoadGrue()
    {
        Debug.Log("Request load Grue sur: " + dropdown.options[dropdown.value].text);

        if (!Grue.LoadGrue(dropdown.options[dropdown.value].text)) return;

        // Grue chargee
        ClearFields();
        // Fill fields
        Grue.craneData.BuildIndex();
        InitialValues();


        FillFields();
        CraneEvents.RaiseGrueChanged();
    }


    private void ClearFields()
    {

    }

    private void FillFields()
    {
        Debug.Log("FillFields -- START");
        var panelSectionPrefab = PrefabLibrary.Instance.panelSection;
        var prefab = PrefabLibrary.Instance.fieldDisplayPrefab;
        string label;

        // Section General
        GameObject panelSectionGO = Instantiate(panelSectionPrefab, infoRoot);
        PanelSection panelSection = panelSectionGO.GetComponent<PanelSection>();
        panelSection.SetPanelSectionInfo("General");
        FieldDisplay instance = Instantiate(prefab, panelSectionGO.transform);
        FillField("Manufacturer", instance, Grue.craneData.CraneInfo.Manufacturer);
        instance = Instantiate(prefab, panelSectionGO.transform);
        FillField("Model", instance, Grue.craneData.CraneInfo.Model);
        instance = Instantiate(prefab, panelSectionGO.transform);
        FillField("Year", instance, Grue.craneData.CraneInfo.Year);
        instance = Instantiate(prefab, panelSectionGO.transform);
        FillField("Type de grue", instance, Grue.craneData.CraneInfo.CraneType);
        instance = Instantiate(prefab, panelSectionGO.transform);
        FillField("Capacity (lb)", instance, Grue.craneData.CraneInfo.MaxRatedCapacity_lbs.ToString());

        // Section Dimensions
        panelSectionGO = Instantiate(panelSectionPrefab, infoRoot);
        panelSection = panelSectionGO.GetComponent<PanelSection>();
        var t = Grue.craneData.Configuration.Height;
        foreach (var prop in typeof(Height).GetProperties())
        {
            var value = prop.GetValue(t) as float?;
            if (value.HasValue)
            {
                label = prop.Name.Replace("_ft", " (ft)");
                instance = Instantiate(prefab, panelSectionGO.transform);
                FillField(label, instance, value.Value.ToString());
            }
        }

        panelSection.SetPanelSectionInfo("Dimensions");
        instance = Instantiate(prefab, panelSectionGO.transform);
        FillField("Degagement avant (ft)", instance, Grue.craneData.Configuration.Clearances.Front_ft.ToString());
        instance = Instantiate(prefab, panelSectionGO.transform);
        FillField("Degagement arriere (ft)", instance, Grue.craneData.Configuration.Clearances.Rear_ft.ToString());
        foreach (var kvp in Grue.craneData.Configuration.Clearances.Lateral.Values)
        {
            string key = kvp.Key;
            float? value = kvp.Value;

            if (!value.HasValue)
                continue;

            label = key == "Default"
                ? "Dégagement latéral"
                : $"Latéral ({key})";

            string fieldName = $"Lateral_{key}";

            instance = Instantiate(prefab, panelSectionGO.transform);
            FillField(label, instance, value.Value.ToString());
        }


        Debug.Log("FillFields -- END");
    }

    private void FillField(string fieldName, FieldDisplay fd, string val)
    {
        fd.fieldName = fieldName;
        fd.SetLabel(fieldName);
        fd.SetValue(val);
        RectTransform rt = fd.GetComponent<RectTransform>();
        Vector2 size = rt.sizeDelta;
        size.y = infoHeight;
        rt.sizeDelta = size;

    }

    private void InitialValues()
    {
        // Initialisation des valeurs de LiftContext

        // JibState
        var jibConfig = Grue.craneData.Charts.JibConfig;
        if (jibConfig == null) LiftContext.JibState = JibState.None;
        else LiftContext.JibState = jibConfig.DefaultJibState;

    }
}
