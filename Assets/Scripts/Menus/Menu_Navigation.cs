using UnityEngine;

public class Menu_Navigation : Menu
{
    public enum MenuType { None, Grue, Equipement, Chartes, Simulateurs }

    [Header("Type de menu")]
    public MenuType menuType;

    [Header("Panels associés")]
    public GameObject panelGrue;
    public GameObject panelEquipement;
    public GameObject panelChartes;
    public GameObject panelSimulateurs;



    void Start()
    {
        menuType = MenuType.None;
        panelGrue.SetActive(true);
        panelGrue.SetActive(false);
        panelEquipement.SetActive(true);
        panelEquipement.SetActive(false);
        panelChartes.SetActive(true);
        panelChartes.SetActive(false);
        panelSimulateurs.SetActive(true);
        panelSimulateurs.SetActive(false);

    }

    public void SelectPanelGrue() { SelectPanel(MenuType.Grue); }
    public void SelectPanelEquipement() { SelectPanel(MenuType.Equipement); }
    public void SelectPanelChartes() { SelectPanel(MenuType.Chartes); }
    public void SelectPanelSimulateur() { SelectPanel(MenuType.Simulateurs); }

    public void SelectPanel(MenuType menuType)
    {
        if (this.menuType == menuType) return;
        GetPanel(this.menuType)?.SetActive(false);
        this.menuType = menuType;
        GetPanel(this.menuType)?.SetActive(true);
    }

    private GameObject GetPanel(MenuType menuType)
    {
        GameObject panelToReturn = null;
        switch (menuType)
        {
            case MenuType.None: break;
            case MenuType.Grue: panelToReturn = panelGrue; break;
            case MenuType.Equipement: panelToReturn = panelEquipement; break;
            case MenuType.Chartes: panelToReturn = panelChartes; break;
            case MenuType.Simulateurs: panelToReturn = panelSimulateurs; break;

        }
        return panelToReturn;
    }
}
