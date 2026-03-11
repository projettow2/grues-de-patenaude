using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Audio.GeneratorInstance;

static public class Grue
{
    static public CraneData craneData;

    static public bool LoadGrue(string filename)
    {
        string fullPath = System.IO.Path.Combine(Paths.FOLDER_GRUES, filename.EndsWith(".xml") ? filename : filename + ".xml");

        if (!System.IO.File.Exists(fullPath))
        {
            Debug.LogError($"File does not exist: {fullPath}");
            return false;
        }

        //Debug.Log($"Ready to load: {fullPath}");
        craneData = LoadXml<CraneData>(fullPath);
        //Debug.Log("Charts loaded = " + Grue.craneData.Charts.ChartList?.Count);
        //foreach (var chart in Grue.craneData.Charts.ChartList)
        //{
        //    Debug.Log(
        //        $"[{chart.GetType().Name}] Length={chart.LengthFt}, Mode={chart.Type}, Outrigger={chart.Outrigger}, Entries={chart.Entries?.Count}"
        //    );
        //}

        if (craneData.IsUnityNull())
        {
            Debug.LogError("Failed to load crane data.");
            return false;
        }

        return true;
    }

    public static T LoadXml<T>(string fullPath)
    {
        if (!File.Exists(fullPath))
        {
            UnityEngine.Debug.LogError("Fichier XML introuvable : " + fullPath);
            return default;
        }

        XmlSerializer serializer = new XmlSerializer(typeof(T));
        T result;

        // Désérialisation standard
        using (FileStream stream = new FileStream(fullPath, FileMode.Open))
        {
            result = (T)serializer.Deserialize(stream);
        }

        // Charger le XML brut pour le post-traitement
        XElement xml = XElement.Load(fullPath);

        // Si on charge un CraneData, on applique les parsers spécialisés
        if (result is CraneData crane)
        {
            // Aller chercher <Configuration>
            var configXml = xml.Element("Configuration");
            if (configXml == null)
            {
                Debug.LogError("Pas de noeud <Configuration> dans le XML");
                return result;
            }

            // Aller chercher <Clearances>
            var clearancesXml = configXml.Element("Clearances");
            if (clearancesXml == null)
            {
                Debug.LogError("Pas de noeud <Clearances> dans <Configuration>");
                return result;
            }

            // Parser les dégagements latéraux
            ClearanceParser.ParseLateralClearances(crane.Configuration.Clearances, clearancesXml);

            // Debug temporaire
            Debug.Log("Nombre de valeurs latérales: "
                + crane.Configuration.Clearances.Lateral.Values.Count);
        }

        return result;
    }
}
public enum ChartType
{
    Boom,
    Jib
}

public abstract class Chart
{
    [XmlAttribute("length_ft")]
    public float LengthFt { get; set; }

    [XmlIgnore]
    public ChartType Type { get; set; } // Boom ou Jib

    [XmlAttribute("outrigger")]
    public string Outrigger { get; set; }

    // IMPORTANT : XmlElement("Entry") pour matcher ton XML existant
    [XmlElement("Entry")]
    public List<ChartEntry> Entries { get; set; }
}

[XmlRoot("CraneData")]
public class CraneData
{
    [XmlElement]
    public CraneInfo CraneInfo { get; set; }

    [XmlElement]
    public Configuration Configuration { get; set; }

    [XmlElement]
    public Equipment Equipment { get; set; }

    // 🔵 Charts devient un conteneur (JibConfig + Chart list)
    [XmlElement("Charts")]
    public ChartsContainer Charts { get; set; }

    [XmlElement]
    public Notes Notes { get; set; }

    // 🔵 Index des chartes
    [XmlIgnore]
    public Dictionary<(ChartType type, string outrigger, float length), Chart> chartIndex;

    // 🔵 Index des corrections du jib
    [XmlIgnore]
    public Dictionary<float, float> jibCorrectionIndex { get; private set; }

    // 🔵 BuildIndex mis à jour
    public void BuildIndex()
    {
        chartIndex = new Dictionary<(ChartType type, string outrigger, float length), Chart>();
        jibCorrectionIndex = new Dictionary<float, float>();

        // Index des chartes
        if (Charts?.ChartList != null)
        {
            foreach (var chart in Charts.ChartList)
            {
                chartIndex[(chart.Type, chart.Outrigger.ToLower(), chart.LengthFt)] = chart;
            }
        }

        // Index des corrections du jib
        if (Charts?.JibConfig?.JibCorrections != null)
        {
            foreach (var jc in Charts.JibConfig.JibCorrections)
            {
                jibCorrectionIndex[jc.Length_ft] = jc.Value_lbs;
            }
        }
    }
}

public class CraneInfo
{
    public string Manufacturer { get; set; }
    public string Model { get; set; }
    public string SerialNumber { get; set; }
    public string Year { get; set; }
    public string CraneType { get; set; }
    public int MaxRatedCapacity_lbs { get; set; }

    public string AvailableBoomLengths_ft { get; set; }
    public string AvailableJibs_ft { get; set; }
    public string OutriggerModes { get; set; }
    public string HookBlocks { get; set; }

    public Offsets Offsets { get; set; }
    public DirectionPriorities DirectionPriorities { get; set; }

    [XmlIgnore]
    public List<string> OutriggerModeList
    {
        get
        {
            return OutriggerModes?
                .Split(';')
                .Select(m => m.Trim())
                .Where(m => !string.IsNullOrEmpty(m))
                .ToList()
                ?? new List<string>();
        }
    }
    [XmlIgnore]
    public List<float> AvailableBoomLengths
    {
        get
        {
            return AvailableBoomLengths_ft?
                .Split(';')
                .Select(v => float.Parse(v.Trim()))
                .ToList()
                ?? new List<float>();
        }
    }


}

public class Offsets
{
    public float HookOffset_ft { get; set; }
    public float BoomPivotOffset_ft { get; set; }
    public float CounterweightOffset_ft { get; set; }
    public float JibTipOffset_ft { get; set; }
    public float OutriggerPadOffset_ft { get; set; }
    public float StabilizerHeightOffset_ft { get; set; }
}

public class DirectionPriorities
{
    [XmlElement("Priority")]
    public List<DirectionPriority> Priorities { get; set; }
}

public class DirectionPriority
{
    [XmlAttribute("order")]
    public int Order { get; set; }

    [XmlText]
    public string Value { get; set; }
}

public class Configuration
{
    public Elevation Elevation { get; set; }
    public Orientation Orientation { get; set; }
    public Clearances Clearances { get; set; } = new Clearances();
    public HeadToHookClearance HeadToHookClearance { get; set; }
    public Height Height { get; set; } = new Height();
}

public class Elevation
{
    public float BaseElevation_in { get; set; }
    public float StabilizerHeightOffset_ft { get; set; }
    public float StabilizerHeightOffset_in { get; set; }
    public float TotalElevation_in { get; set; }
    public float TotalElevation_ft { get; set; }
}

public class Orientation
{
    public int FacingDegrees { get; set; }
    public string FacingDescription { get; set; }
}

public class Clearances
{
    public float? Rear_ft { get; set; }
    public float? Front_ft { get; set; }
    public LateralClearances Lateral { get; set; } = new LateralClearances();
}

public class LateralClearances
{
    [XmlIgnore]
    // Key = "Default", "Stowed", "Partial", "Full", etc.
    public Dictionary<string, float?> Values { get; set; } = new Dictionary<string, float?>();
}

public static class ClearanceParser
{
    public static void ParseLateralClearances(Clearances c, XElement clearancesXml)
    {
        var lateral = clearancesXml.Element("Lateral");
        if (lateral == null)
            return;

        foreach (var element in lateral.Elements())
        {
            string name = element.Name.LocalName;

            // On ne garde que les balises *_ft
            if (name.EndsWith("_ft"))
            {
                string key = name.Replace("_ft", ""); // ex: Stowed_ft → Stowed

                if (float.TryParse(element.Value, out float value))
                    c.Lateral.Values[key] = value;
                else
                    c.Lateral.Values[key] = null;
            }
        }
    }
}


public class HeadToHookClearance
{
    [XmlElement("Clearance")]
    public List<HookClearance> Clearances { get; set; }

    public float DefaultClearance_ft { get; set; }
}

public class HookClearance
{
    [XmlAttribute("equipment_id")]
    public string EquipmentId { get; set; }

    [XmlAttribute("description")]
    public string Description { get; set; }

    [XmlAttribute("value_ft")]
    public float ValueFt { get; set; }

    [XmlAttribute("value_in")]
    public float ValueIn { get; set; }
}

public class ChartForBoom : Chart
{
    public ChartForBoom()
    {
        Type = ChartType.Boom;
    }

    public FlechetteAdjustment FlechetteAdjustment { get; set; }

}

public class ChartForJib : Chart
{
    public ChartForJib()
    {
        Type = ChartType.Jib;
    }

    [XmlAttribute("name")]
    public string Name { get; set; }

}

public class ChartEntry
{
    [XmlAttribute("radius")]
    public float Radius { get; set; }

    [XmlAttribute("angle")]
    public float Angle { get; set; }

    [XmlAttribute("load")]
    public float Load { get; set; }
}

public class FlechetteAdjustment
{
    [XmlAttribute("removed")]
    public bool Removed { get; set; }

    [XmlAttribute("add_lbs")]
    public float AddLbs { get; set; }
}

public class Notes
{
    [XmlElement("Note")]
    public List<string> Items { get; set; }
}

public class Height
{
    public float? TransportHeight_ft { get; set; }
    public float? WorkingHeight_ft { get; set; }
}

public class ChartsContainer
{
    [XmlElement("JibConfig")]
    public JibConfig JibConfig { get; set; }

    [XmlElement("ChartForBoom", typeof(ChartForBoom))]
    [XmlElement("ChartForJib", typeof(ChartForJib))]
    public List<Chart> ChartList { get; set; }
}


public class JibConfig
{
    public JibState DefaultJibState { get; set; }
    public bool JibCorrectionIncluded { get; set; }
    public List<JibCorrection> JibCorrections { get; set; }
}

public class JibCorrection
{
    public float Length_ft { get; set; }
    public float Value_lbs { get; set; }
}

