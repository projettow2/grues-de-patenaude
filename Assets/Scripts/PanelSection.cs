using UnityEngine;

public class PanelSection : MonoBehaviour
{
    private bool isOpen;
    public string sectionName { get; set; }

    private void Start()
    {
        isOpen = true;
        HideOrShowSection();
    }

    public void SetPanelSectionInfo(string name)
    { 
        sectionName = name;
        gameObject.name = "PanelSection_" + name;
    }

    public void ToggleVisibilty()
    {
        isOpen = !isOpen;
        HideOrShowSection();
    }

    private void HideOrShowSection()
    {
        transform.GetChild(0).GetComponent<TMPro.TMP_Text>().text = isOpen ? " ▲ " + sectionName : " ▼ " + sectionName;

         //   Debug.Log("isOpen?  " + isOpen);
        foreach (FieldDisplay fd in GetComponentsInChildren<FieldDisplay>(true))
        {
            fd.gameObject.SetActive(isOpen);
        //    Debug.Log("Setting " + fd.fieldName + " to " + isOpen);
        }
    }
}
