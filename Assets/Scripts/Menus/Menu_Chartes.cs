using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static UnityEngine.EventSystems.EventTrigger;

public class Menu_Chartes : MonoBehaviour
{
    [Header("Dropdowns")]
    public TMP_Dropdown dropdownOutriggers;
    [Header("Header Top (Boom + Jib)")]
    public Transform headerTopContainer;       // Le parent (HeaderTop)
    public GameObject headerTopCellPrefab;     // Le prefab d’une cellule d’entête
    [Header("Header Left (Radii)")]
    public Transform headerLeftContainer;       // Le parent (HeaderLeft)
    public GameObject headerLeftCellPrefab;     // Le prefab d’une cellule d’entête
    [Header("Body (Cells)")]
    public Transform bodyContent;
    public GameObject cellPrefab;

    [Header("Scroll")]
    [SerializeField] private ScrollRect scrollRect;

    // Longueurs Boom et Jib
    private List<float> lengthsBoom;
    private List<float> lengthsJib;

    // Rayons Boom et Jib
    private List<float> radiiBoom;
    private List<float> radiiJib;

    // Listes fusionnées
    private List<float> allLengths;
    private List<ChartType> lengthTypes;
    private List<float> allRadii;

    // ---------------------------------------------------------
    // INITIALISATION
    // ---------------------------------------------------------

    void Awake()
    {
        // S'abonner à l'événement de changement de grue
        CraneEvents.OnGrueChanged += OnGrueChanged;
    }

    private void OnEnable()
    {
        RegenerateChart();
    }

    void OnDestroy()
    {
        CraneEvents.OnGrueChanged -= OnGrueChanged;
    }

    void Start()
    {
        // Listener du dropdown Outrigger
        dropdownOutriggers.onValueChanged.AddListener(OnOutriggerModeChanged);
    }

    // ---------------------------------------------------------
    // ÉVÉNEMENTS
    // ---------------------------------------------------------

    private void OnGrueChanged()
    {
        RefreshOutriggerDropdown();
        RegenerateChart();
    }

    private void OnOutriggerModeChanged(int index)
    {
        RegenerateChart();
    }

    // ---------------------------------------------------------
    // DROPDOWN OUTRIGGER
    // ---------------------------------------------------------

    public void RefreshOutriggerDropdown()
    {
        dropdownOutriggers.ClearOptions();

        var modes = Grue.craneData.CraneInfo.OutriggerModeList;
        dropdownOutriggers.AddOptions(modes);

        dropdownOutriggers.value = 0;
    }

    // ---------------------------------------------------------
    // RÉGÉNÉRATION COMPLÈTE DES CHARTES
    // ---------------------------------------------------------

    public void RegenerateChart()
    {
        if (Grue.craneData == null)
            return;

        // 1) Construire les listes Boom et Jib
        BuildBoomLists();
        BuildJibLists();

        // 2) Construire les listes fusionnées (longueurs + types)
        BuildUnifiedLengthList();   // Remplit allLengths + lengthTypes
        BuildUnifiedRadiusList();   // Remplit allRadii

        // 3) Récupérer les listes fusionnées
        var lengths = GetAllLengths();   // allLengths
        var radii = GetAllRadii();       // allRadii

        int columnCount = lengths.Count;
        int rowCount = radii.Count;

        // Taille d'une cellule
        Vector2 cellSize = new Vector2(180f, 90f);

        // 4) Génération des entêtes
        GenerateHeaderTop(lengths, cellSize);
        GenerateHeaderLeft(radii, cellSize);

        // 5) Génération des cellules (avec type par colonne)
        GenerateCells(radii, lengths, lengthTypes, cellSize);

        // 6) Ajustement du BodyContent
        float totalWidth = columnCount * cellSize.x;
        float totalHeight = rowCount * cellSize.y;

        var contentRT = bodyContent.GetComponent<RectTransform>();
        contentRT.sizeDelta = new Vector2(totalWidth, totalHeight);

        DebugScrollState("After RegenerateChart()");
    }

    private void GenerateCells(List<float> radii, List<float> lengths, List<ChartType> lengthTypes, Vector2 cellSize)
    {
        // 1) Nettoyer l'ancien tableau
        foreach (Transform child in bodyContent)
            Destroy(child.gameObject);

        int rowCount = radii.Count;
        int columnCount = lengths.Count;

        // 2) Générer les cellules
        for (int r = 0; r < rowCount; r++)
        {
            for (int c = 0; c < columnCount; c++)
            {
                var cell = Instantiate(cellPrefab, bodyContent);
                var rt = cell.GetComponent<RectTransform>();

                rt.anchorMin = new Vector2(0, 1);
                rt.anchorMax = new Vector2(0, 1);
                rt.pivot = new Vector2(0, 1);

                rt.anchoredPosition = new Vector2(c * cellSize.x, -r * cellSize.y);

                // 🔥 Le point crucial : on passe le type BOOM/JIB de la colonne
                FillCellUnified(cell, radii[r], lengths[c], lengthTypes[c]);
            }
        }
    }


    private void BuildBoomLists()
    {
        lengthsBoom = Grue.craneData.Charts.ChartList
            .Where(c => c.Type == ChartType.Boom)
            .Select(c => c.LengthFt)
            .Distinct()
            .OrderBy(v => v)
            .ToList();

        radiiBoom = Grue.craneData.Charts.ChartList
            .Where(c => c.Type == ChartType.Boom)
            .SelectMany(c => c.Entries.Select(e => e.Radius))
            .Distinct()
            .OrderBy(v => v)
            .ToList();
    }
    private void BuildJibLists()
    {
        lengthsJib = Grue.craneData.Charts.ChartList
            .Where(c => c.Type == ChartType.Jib)
            .Select(c => c.LengthFt)
            .Distinct()
            .OrderBy(v => v)
            .ToList();

        radiiJib = Grue.craneData.Charts.ChartList
            .Where(c => c.Type == ChartType.Jib)
            .SelectMany(c => c.Entries.Select(e => e.Radius))
            .Distinct()
            .OrderBy(v => v)
            .ToList();
    }
    private void BuildUnifiedRadiusList()
    {
        allRadii = radiiBoom
            .Union(radiiJib)
            .Distinct()
            .OrderBy(v => v)
            .ToList();
    }
    private void BuildUnifiedLengthList()
    {
        allLengths = new List<float>();
        lengthTypes = new List<ChartType>();

        // Ajouter les longueurs Boom
        foreach (var len in lengthsBoom)
        {
            allLengths.Add(len);
            lengthTypes.Add(ChartType.Boom);
        }

        // Ajouter les longueurs Jib
        foreach (var len in lengthsJib)
        {
            allLengths.Add(len);
            lengthTypes.Add(ChartType.Jib);
        }
    }






    // ---------------------------------------------------------
    // EXTRACTION DES LONGUEURS (BOOM + JIB)
    // ---------------------------------------------------------

    private List<float> GetAllLengths()
    {
        string mode = dropdownOutriggers.options[dropdownOutriggers.value].text;

        var boomCharts = Grue.craneData.Charts.ChartList
            .OfType<ChartForBoom>()
            .Where(c => c.Outrigger.Equals(mode, StringComparison.OrdinalIgnoreCase));

        var jibCharts = Grue.craneData.Charts.ChartList
            .OfType<ChartForJib>()
            .Where(c => c.Outrigger.Equals(mode, StringComparison.OrdinalIgnoreCase));

        var boomLengths = boomCharts
            .Select(c => c.LengthFt)
            .Distinct()
            .OrderBy(v => v);

        var jibLengths = jibCharts
            .Select(c => c.LengthFt)
            .Distinct()
            .OrderBy(v => v);

        // Boom en premier, Jib ensuite
        return boomLengths.Concat(jibLengths).ToList();
    }

    // ---------------------------------------------------------
    // EXTRACTION DES RAYONS (BOOM + JIB)
    // ---------------------------------------------------------

    private List<float> GetAllRadii()
    {
        string mode = dropdownOutriggers.options[dropdownOutriggers.value].text;

        var boomRadii = Grue.craneData.Charts.ChartList
            .OfType<ChartForBoom>()
            .Where(c => c.Outrigger.Equals(mode, StringComparison.OrdinalIgnoreCase))
            .SelectMany(c => c.Entries.Select(e => e.Radius));

        var jibRadii = Grue.craneData.Charts.ChartList
            .OfType<ChartForJib>()
            .Where(c => c.Outrigger.Equals(mode, StringComparison.OrdinalIgnoreCase))
            .SelectMany(c => c.Entries.Select(e => e.Radius));

        return boomRadii
            .Concat(jibRadii)
            .Distinct()
            .OrderBy(v => v)
            .ToList();
    }

    // ---------------------------------------------------------
    // GÉNÉRATION DES ENTÊTES
    // ---------------------------------------------------------

    public void GenerateHeaderTop(List<float> lengths, Vector2 cellSize)
    {
        // 1. Clear existing cells
        foreach (Transform child in headerTopContainer)
            Destroy(child.gameObject);

        // 2. Create new header cells
        foreach (var length in lengths)
        {
            var cell = Instantiate(headerTopCellPrefab, headerTopContainer);

            // Set text
            var text = cell.GetComponentInChildren<TextMeshProUGUI>();
            text.text = length + " ft";

            // Set size (VERY IMPORTANT)
            var layout = cell.GetComponent<LayoutElement>();
            if (layout == null)
                layout = cell.gameObject.AddComponent<LayoutElement>();

            layout.preferredWidth = cellSize.x;
            layout.preferredHeight = cellSize.y;
        }

        // 3. Resize the whole headerTop container
        RectTransform rt = headerTopContainer.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(
            lengths.Count * cellSize.x,   // total width
            cellSize.y                     // height of one header cell
        );
    }

    public void GenerateHeaderLeft(List<float> radii, Vector2 cellSize)
    {
        // 1. Clear existing cells
        foreach (Transform child in headerLeftContainer)
            Destroy(child.gameObject);

        // 2. Get cell size from the GridLayoutGroup (no magic numbers)
        var grid = bodyContent.GetComponent<GridLayoutGroup>();

        // 3. Create new header cells
        foreach (var radius in radii)
        {
            var cell = Instantiate(headerLeftCellPrefab, headerLeftContainer);

            // Set text
            var text = cell.GetComponentInChildren<TextMeshProUGUI>();
            text.text = radius + " ft";

            // Ensure the cell has a LayoutElement
            var layout = cell.GetComponent<LayoutElement>();
            if (layout == null)
                layout = cell.gameObject.AddComponent<LayoutElement>();

            // Use grid cell size instead of magic numbers
            layout.preferredWidth = cellSize.x;   // same width as BodyContent cells
            layout.preferredHeight = cellSize.y;   // same height as BodyContent cells
        }

        // 4. Resize the headerLeft container
        RectTransform rt = headerLeftContainer.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(
            cellSize.x,                 // width of one header cell
            radii.Count * cellSize.y    // total height
        );

    }

    // ---------------------------------------------------------
    // GÉNÉRATION DES CELLULES (BOOM + JIB)
    // ---------------------------------------------------------


    private void GenerateCells(List<float> radii, List<float> lengths, Vector2 cellSize)
    {
        foreach (Transform child in bodyContent)
            Destroy(child.gameObject);

        int rowCount = radii.Count;
        int columnCount = lengths.Count;

        for (int r = 0; r < rowCount; r++)
        {
            for (int c = 0; c < columnCount; c++)
            {
                var cell = Instantiate(cellPrefab, bodyContent);
                var rt = cell.GetComponent<RectTransform>();

                rt.anchorMin = new Vector2(0, 1);
                rt.anchorMax = new Vector2(0, 1);
                rt.pivot = new Vector2(0, 1);

                float x = c * cellSize.x;
                float y = -r * cellSize.y;

                rt.anchoredPosition = new Vector2(x, y);

                FillCellUnified(cell, radii[r], lengths[c], lengthTypes[c]);
            }
        }


        // 3. Ajuster la taille du Content
        RectTransform rt_bodyContent = bodyContent.GetComponent<RectTransform>();
        rt_bodyContent.sizeDelta = new Vector2(
            columnCount * cellSize.x,
            rowCount * cellSize.y
        );

        // 4. Forcer Unity à recalculer AVANT de scroller
        LayoutRebuilder.ForceRebuildLayoutImmediate(rt_bodyContent);
        scrollRect.verticalNormalizedPosition = 1f;
        scrollRect.horizontalNormalizedPosition = 0f;

    }

    private void FillCellUnified(GameObject cell, float radius, float length, ChartType type)
    {
        string outrigger = dropdownOutriggers.options[dropdownOutriggers.value].text.ToLower();

        var ui = cell.GetComponent<ChartCellUI>();
        if (ui == null)
        {
            Debug.LogError("❌ ChartCellUI manquant sur le prefab !");
            return;
        }

        // 1) Trouver la charte
        if (!Grue.craneData.chartIndex.TryGetValue((type, outrigger, length), out var chart))
        {
            ui.SetEmpty();
            return;
        }

        // 2) Trouver l'entrée
        var entry = chart.Entries.FirstOrDefault(e => Mathf.Abs(e.Radius - radius) < 0.1f);

        if (entry == null)
        {
            ui.SetEmpty();
            return;
        }

        // 3) Calcul du load de base
        float baseLoad = entry.Load;

        // 4) Calcul de la correction du jib
        float correction = 0f;

        var jibConfig = Grue.craneData.Charts.JibConfig;

        // 1) Aucun jib dans la configuration → aucune correction
        if (LiftContext.JibState == JibState.None)
        {
            // aucune correction
        }
        else
        {
            // 2) Le jib existe (Stowed ou NotInstalled)
            if (Grue.craneData.jibCorrectionIndex.TryGetValue(length, out float adj))
            {
                // Si l'état réel diffère de l'état des chartes
                if (LiftContext.JibState != jibConfig.DefaultJibState)
                {
                    correction = jibConfig.JibCorrectionIncluded ? adj : -adj;
                }
            }
        }


        float finalLoad = baseLoad + correction;

        // 5) Remplir la cellule
        ui.SetData(finalLoad, radius, length, entry.Angle, type, outrigger);
    }

    private void DebugScrollState(string tag)
    {
        var contentRT = bodyContent.GetComponent<RectTransform>();
        var viewportRT = scrollRect.viewport.GetComponent<RectTransform>();

        Debug.Log($"[Chartes Debug] {tag}\n" +
                  $"Content Height: {contentRT.rect.height}\n" +
                  $"Viewport Height: {viewportRT.rect.height}\n" +
                  $"Anchored Pos Y: {contentRT.anchoredPosition.y}\n" +
                  $"Vertical Norm Pos: {scrollRect.verticalNormalizedPosition}\n");
    }
}
