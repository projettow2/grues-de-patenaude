using NUnit.Framework;
using TMPro;
using UnityEngine;

public class Menu_Grue : MonoBehaviour
{
    private TMP_Dropdown dropdown;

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
        Grue.LoadGrue(dropdown.options[dropdown.value].text);
    }
}
