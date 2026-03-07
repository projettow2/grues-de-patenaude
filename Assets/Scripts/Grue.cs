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

        Debug.Log($"Ready to load: {fullPath}");
        craneData = LoadXml<CraneData>(fullPath);
        Debug.Log("Charts loaded = " + Grue.craneData.Charts?.Count);
        foreach (var chart in Grue.craneData.Charts)
        {
            Debug.Log(
                $"[{chart.GetType().Name}] Length={chart.LengthFt}, Mode={chart.Type}, Outrigger={chart.Outrigger}, Entries={chart.Entries?.Count}"
            );
        }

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
    [XmlElement(Order = 1)]
    public CraneInfo CraneInfo { get; set; }

    [XmlElement(Order = 2)]
    public Configuration Configuration { get; set; }

    [XmlElement(Order = 3)]
    public Equipment Equipment { get; set; }

    [XmlArray("Charts", Order = 4)]
    [XmlArrayItem("ChartForBoom", typeof(ChartForBoom))]
    [XmlArrayItem("ChartForJib", typeof(ChartForJib))]
    public List<Chart> Charts { get; set; }

    [XmlElement(Order = 5)]
    public ChartsSummary ChartsSummary { get; set; }

    [XmlElement(Order = 6)]
    public Notes Notes { get; set; }

    [XmlIgnore]
    public Dictionary<(ChartType type, string outrigger, float length), Chart> chartIndex;


    public ChartEntry GetEntryFor(ChartType type, float length, float radius, string outrigger)
    {
        outrigger = outrigger.ToLower();

        if (!chartIndex.TryGetValue((type, outrigger, length), out var chart))
        {
            Debug.Log($"❌ Chart not found: type={type}, outrigger={outrigger}, length={length}");
            return null;
        }

        return chart.Entries.FirstOrDefault(e => Mathf.Abs(e.Radius - radius) < 0.1f);
    }

    public void BuildIndex()
    {
        chartIndex = new Dictionary<(ChartType, string, float), Chart>();

        foreach (var chart in Charts)
        {
            var key = (chart.Type, chart.Outrigger.ToLower(), chart.LengthFt);
            chartIndex[key] = chart;
        }
    }


    private bool MatchFloat(float a, float b)
    {
        return Mathf.Abs(a - b) < 0.05f;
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

public class Equipment
{
    public HookBlockList HookBlocks { get; set; }
    public AuxiliarySheaveList AuxiliarySheaves { get; set; }
    public LiftingCableList LiftingCables { get; set; }
}

public class HookBlockList
{
    [XmlElement("HookBlock")]
    public List<HookBlock> Items { get; set; }
}

public class HookBlock
{
    [XmlAttribute("id")]
    public string Id { get; set; }

    public string Description { get; set; }
    public float Weight_lbs { get; set; }
    public float Capacity_tons_us { get; set; }
    public float Capacity_lbs { get; set; }
}

public class AuxiliarySheaveList
{
    [XmlElement("Sheave")]
    public List<AuxiliarySheave> Items { get; set; }
}

public class AuxiliarySheave
{
    [XmlAttribute("id")]
    public string Id { get; set; }

    public string Description { get; set; }
    public float Weight_lbs { get; set; }
    public float Capacity_tons_us { get; set; }
    public float Capacity_lbs { get; set; }
}

public class LiftingCableList
{
    [XmlElement("Cable")]
    public List<LiftingCable> Items { get; set; }
}

public class LiftingCable
{
    [XmlAttribute("id")]
    public string Id { get; set; }

    public string Description { get; set; }
    public float Length_ft { get; set; }
    public float NominalCapacity_lbs { get; set; }
    public string Diameter_in { get; set; }
    public bool RotationResistant { get; set; }
    public float Mass_lbs_per_ft { get; set; }
    public float TotalMass_lbs { get; set; }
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



public class ChartsSummary
{
    [XmlElement("ChartSummary")]
    public List<ChartSummary> Items { get; set; }
}

public class ChartSummary
{
    [XmlAttribute("id")]
    public string Id { get; set; }

    public float Length_ft { get; set; }
    public string Outrigger { get; set; }
    public float FlechetteAdjustment_add_lbs { get; set; }
    public int EntriesCount { get; set; }
    public float MinRadius_ft { get; set; }
    public float MaxRadius_ft { get; set; }
    public float MaxLoad_lbs { get; set; }
    public float MinLoad_lbs { get; set; }

    public string Name { get; set; } // pour les jibs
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
