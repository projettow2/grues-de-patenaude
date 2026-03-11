using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Menu_Equipement : MonoBehaviour
{
    // -----------------------------
    // Références UI
    // -----------------------------
    [Header("Boom")]
    public Toggle toggleBoomStowed;

    [Header("HookBlocks")]
    public Transform hookBlockContainer; // parent des boutons
    public GameObject hookBlockButtonPrefab;
    public Color hookNormalColor = Color.white;
    public Color hookSelectedColor = Color.yellow;

    [Header("Brins")]
    public GameObject brinsControls;
    public Button btnMinusBrins;
    public Button btnPlusBrins;
    public TextMeshProUGUI txtNbBrins;

    [Header("Auxiliary Sheave")]
    public TextMeshProUGUI txtAuxSheaveLabel;
    public Toggle toggleAuxSheave;
    public Transform auxSheaveContainer; // parent des boutons (si besoin d'en faire)

    [Header("Cables")]
    public Transform cableContainer;
    public GameObject cableButtonPrefab;

    [Header("Résumé")]
    public TextMeshProUGUI txtResumeHook;
    public TextMeshProUGUI txtBoomIsStowed;
    public TextMeshProUGUI txtResumeAux;
    public TextMeshProUGUI txtResumePoids;
    public TextMeshProUGUI txtResumeCapacite;


    // -----------------------------
    // Données internes
    // -----------------------------
    private Equipment equipment;

    private HookBlock selectedHookBlock;
    private int selectedNbBrins;

    private Sheave selectedAuxSheave; // null si OFF

    private Cable selectedCable;
    private bool isInitCompleted = false;


    // -----------------------------
    // Initialisation
    // -----------------------------

    private void OnEnable()
    {
        // Si la grue est déjà chargée, on initialise immédiatement
        if (Grue.craneData != null && equipment == null)
        {
            InitializeMenu();
        }
    }

    private void OnDisable()
    {
        toggleBoomStowed.onValueChanged.RemoveListener(OnJibToggleChanged);
    }

    private void OnJibToggleChanged(bool value)
    {
        LiftContext.JibState = value ? JibState.Stowed : JibState.NotInstalled;
        Debug.Log($"JibState changed to: {LiftContext.JibState}");
        UpdateResume();
    }


    private void InitializeMenu()
    {
        Debug.Log("Menu_Equipement: Initialize Menu");
        equipment = Grue.craneData.Equipment;

        if (equipment == null)
        {
            Debug.LogWarning("Menu_Equipement: Equipment is null, cannot initialize.");
            return;
        }

        // Synchroniser l'état du toggle avec le contexte
        Debug.Log($"Initializing Menu_Equipement with JibState: {LiftContext.JibState}");
        toggleBoomStowed.transform.parent.gameObject.SetActive(LiftContext.JibState != JibState.None);
        if (LiftContext.JibState != JibState.None)
        {
            Debug.Log("Before setting toggle: " + toggleBoomStowed.isOn);
            toggleBoomStowed.isOn = (LiftContext.JibState == JibState.Stowed);
            Debug.Log("After setting toggle: " + toggleBoomStowed.isOn);
        }



        InitHookBlocks();
        selectedNbBrins = 1;
        txtNbBrins.text = selectedNbBrins.ToString() + " / " + selectedHookBlock.NbBrinsMax;

        InitCables();
        InitAuxSheave();
        InitBoom();
        isInitCompleted = true;
        UpdateResume();
    }

    // -----------------------------
    // HookBlocks
    // -----------------------------
    private List<HookBlockButtonScript> hookButtons = new List<HookBlockButtonScript>();

    private void InitHookBlocks()
    {
        hookButtons.Clear();

        foreach (var hook in equipment.HookBlocks)
        {
            var go = Instantiate(hookBlockButtonPrefab, hookBlockContainer);
            var ui = go.GetComponent<HookBlockButtonScript>();

            ui.Initialize(hook);

            // Ajouter à la liste
            hookButtons.Add(ui);

            // Ajouter le listener
            ui.GetComponent<Button>().onClick.AddListener(() =>
            {
                SelectHookBlock(hook);
            });
        }

        if (equipment.HookBlocks.Count > 0)
        {
            // Sélectionner le premier hook par défaut
            selectedHookBlock = equipment.HookBlocks[0];
        }

        brinsControls.transform.SetAsLastSibling();

        UpdateHookSelectionUI();
    }


    private void SelectHookBlock(HookBlock hb)
    {
        selectedHookBlock = hb;

        selectedNbBrins = 1;
        txtNbBrins.text = selectedNbBrins.ToString() + " / " + selectedHookBlock.NbBrinsMax.ToString() + " (brins)";
        

        btnMinusBrins.interactable = true;
        btnPlusBrins.interactable = true;

        btnMinusBrins.onClick.RemoveAllListeners();
        btnPlusBrins.onClick.RemoveAllListeners();

        btnMinusBrins.onClick.AddListener(() =>
        {
            if (selectedNbBrins > 1)
            {
                selectedNbBrins--;
                txtNbBrins.text = selectedNbBrins.ToString() + " / " + selectedHookBlock.NbBrinsMax.ToString() + " (brins)";
                UpdateResume();
            }
        });

        btnPlusBrins.onClick.AddListener(() =>
        {
            int maxBrins = 1 + hb.pulley * 2;
            if (selectedNbBrins < maxBrins)
            {
                selectedNbBrins++;
                txtNbBrins.text = selectedNbBrins.ToString() + " / " + selectedHookBlock.NbBrinsMax.ToString() + " (brins)";
                UpdateResume();
            }
        });

        UpdateHookSelectionUI();

        UpdateResume();
    }
    private void UpdateHookSelectionUI()
{
        Debug.Log("hookBlockContainer.childCount: " + hookBlockContainer.childCount);

        HookBlockButtonScript[] hbs = transform.GetComponentsInChildren<HookBlockButtonScript>();
        for (int i = 0; i < hbs.Length; i++)
        { 
            var btn = hbs[i].GetComponent<Button>();
            if (btn != null)
            {
                bool isSelected = (hbs[i].hookData == selectedHookBlock);
                hbs[i].background.color = isSelected ? hookSelectedColor : hookNormalColor;
            }
        }
    }
    


    // -----------------------------
    // Poulie auxiliaire
    // -----------------------------
    private void InitAuxSheave()
    {
        if (equipment.AuxiliarySheaves.Count == 0)
        {
            selectedAuxSheave = null;
            return;
        }

        selectedAuxSheave = equipment.AuxiliarySheaves[0];

        txtAuxSheaveLabel.text =
            $"{selectedAuxSheave.Description}\n" +
            $"masse= {selectedAuxSheave.Weight_lbs} lbs";

        //StartCoroutine(RefreshAuxSheaveLayout());

        toggleAuxSheave.isOn = false;

        toggleAuxSheave.onValueChanged.AddListener((on) =>
        {
            UpdateResume();
        });
    }

    private System.Collections.IEnumerator RefreshAuxSheaveLayout()
    {
        // attendre 1 frame pour laisser TMP recalculer sa hauteur
        yield return null;

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            txtAuxSheaveLabel.transform.parent.GetComponent<RectTransform>()
        );
    }




    // -----------------------------
    // Câbles
    // -----------------------------+
    private List<CableButtonScript> cableButtons = new List<CableButtonScript>();

    private void InitCables()
    {
        cableButtons.Clear();

        foreach (var cable in equipment.LiftingCables)
        {
            var go = Instantiate(cableButtonPrefab, cableContainer);
            var ui = go.GetComponent<CableButtonScript>();

            ui.Initialize(cable);
            cableButtons.Add(ui);

            ui.GetComponent<Button>().onClick.AddListener(() =>
            {
                SelectCable(cable);
            });
        }

        // Sélection par défaut
        if (equipment.LiftingCables.Count > 0)
            selectedCable = equipment.LiftingCables[0];

        UpdateCableSelectionUI();
    }


    public void SelectCable(Cable cable)
    {
        selectedCable = cable;
        UpdateResume();
    }
    private void UpdateCableSelectionUI()
    {
        foreach (var ui in cableButtons)
        {
            bool isSelected = (ui.cableData == selectedCable);
            ui.background.color = isSelected ? hookSelectedColor : hookNormalColor;
        }
    }

    // -----------------------------
    // Boom
    // -----------------------------
    private void InitBoom()
    {
        toggleBoomStowed.onValueChanged.AddListener(OnJibToggleChanged);
    }


    // -----------------------------
    // Calculs
    // -----------------------------
    private float ComputePoidsTotal()
    {
        float poids = 0;

        // Hookblock
        poids += selectedHookBlock.Weight_lbs;

        // Aux sheave
        if (selectedAuxSheave != null && toggleAuxSheave.isOn)
            poids += selectedAuxSheave.Weight_lbs;

        return poids;
    }

    private float ComputeCapacite()
    {
        float capHook = selectedHookBlock.Capacity_lbs;
        float cap = capHook;

        if (selectedCable != null)
        {
            float capCable = selectedCable.NominalCapacity_lbs * selectedNbBrins;
            cap = Mathf.Min(capHook, capCable);
        }

        if (selectedAuxSheave != null && toggleAuxSheave.isOn)
            cap = Mathf.Min(cap, selectedAuxSheave.Capacity_lbs);

        return cap;
    }


    // -----------------------------
    // Mise à jour du résumé
    // -----------------------------
    private void UpdateResume()
    {
        if (!isInitCompleted) return;
         Debug.Log("Updating résumé with current selections:");
         Debug.Log($"- HookBlock: {selectedHookBlock.Description} ({selectedNbBrins} brins)");
         Debug.Log($"- AuxSheave: {(selectedAuxSheave != null ? selectedAuxSheave.Description : "Aucune")}");
         Debug.Log($"- Boom Stowed: {(LiftContext.JibState == JibState.None ? "n/a" : (toggleBoomStowed.isOn ? "Boom remis" : "Boom non remis"))}");
         Debug.Log($"- Poids Total: {ComputePoidsTotal()} lbs");
         Debug.Log($"- Capacité: {ComputeCapacite()} lbs");

        // HOOK BLOCK (moufles + crochet)
        if (selectedHookBlock == null)
        {
            txtResumeHook.text = "Aucun moufle sélectionné";
        }
        else
        {
            txtResumeHook.text =
                $"{selectedHookBlock.Description} ({selectedNbBrins} brins) \n" +
                $"masse = {selectedHookBlock.Weight_lbs} lbs , capacité = {selectedHookBlock.Capacity_lbs} lbs";
        }


        // Aux sheave
        if (selectedAuxSheave == null)
        {
            // Aucune tête auxiliaire dans le XML
            txtResumeAux.text = "Aucune poulie auxiliaire";
        }
        else
        {
            if (toggleAuxSheave.isOn)
            {
                // Présente et activée
                txtResumeAux.text =
                    $"{selectedAuxSheave.Description}\n" +
                    $"masse= {selectedAuxSheave.Weight_lbs} lbs";
            }
            else
            {
                // Présente mais désactivée
                txtResumeAux.text = "Tête auxiliaire non installée";
            }
        }


        // Boom stowed / JibState
        if (LiftContext.JibState == JibState.None)
        {
            txtBoomIsStowed.text = "n/a";
        }
        else
        {
            txtBoomIsStowed.text = toggleBoomStowed.isOn ? "Fléchette remisée" : "Fléchette non remisée";
        }

        // Poids total
        txtResumePoids.text =  "Masse équipement= " + ComputePoidsTotal().ToString("0 lbs");

        // Capacité
        txtResumeCapacite.text = "Capacité équipement= " + ComputeCapacite().ToString("0 lbs");
    }
}