using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using System.Xml;
using UnityEngine;
using System;
using static UnityEngine.Audio.GeneratorInstance;
using Unity.VisualScripting;

static public class Grue
{
    static public CraneData craneData;

    static public void LoadGrue(string filename)
    {
        string fullPath = System.IO.Path.Combine(Paths.FOLDER_GRUES, filename.EndsWith(".xml") ? filename : filename + ".xml");

        if (!System.IO.File.Exists(fullPath))
        {
            Debug.LogError($"File does not exist: {fullPath}");
            return;
        }

        Debug.Log($"Ready to load: {fullPath}");
        craneData = LoadXml<CraneData>(fullPath);
        Debug.Log(craneData.IsUnityNull());
    }

    public static T LoadXml<T>(string fullPath)
    {
        if (!File.Exists(fullPath))
        {
            UnityEngine.Debug.LogError("Fichier XML introuvable : " + fullPath);
            return default;
        }

        XmlSerializer serializer = new XmlSerializer(typeof(T));

        using (FileStream stream = new FileStream(fullPath, FileMode.Open))
        {
            return (T)serializer.Deserialize(stream);
        }
    }
}


[XmlRoot("CraneData")]
public class CraneData
{
    public CraneInfo CraneInfo { get; set; }
    public Configuration Configuration { get; set; }
    public Equipment Equipment { get; set; }

    [XmlArray("Charts")]
    [XmlArrayItem("ChartForBoom", typeof(ChartForBoom))]
    [XmlArrayItem("ChartForJib", typeof(ChartForJib))]
    public List<object> Charts { get; set; }
    public ChartsSummary ChartsSummary { get; set; }
    public FinalNotes FinalNotes { get; set; }
}

public class CraneInfo
{
    public string Owner { get; set; }
    public string Model { get; set; }
    public string SerialNumber { get; set; }
    public string Year { get; set; }
    public int MaxRatedCapacity_lbs { get; set; }

    public string AvailableBoomLengths_ft { get; set; }
    public string AvailableJibs_ft { get; set; }
    public string OutriggerModes { get; set; }
    public string HookBlocks { get; set; }

    public Offsets Offsets { get; set; }
    public DirectionPriorities DirectionPriorities { get; set; }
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
    public Clearances Clearances { get; set; }
    public HeadToHookClearance HeadToHookClearance { get; set; }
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
    public float Rear_ft { get; set; }
    public float Front_ft { get; set; }
    public LateralClearance Lateral { get; set; }
}

public class LateralClearance
{
    public float Stowed_in { get; set; }
    public float Stowed_ft { get; set; }
    public float Partial_in { get; set; }
    public float Partial_ft { get; set; }
    public float Full_in { get; set; }
    public float Full_ft { get; set; }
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

public class ChartForBoom
{
    [XmlAttribute("length_ft")]
    public float LengthFt { get; set; }

    [XmlAttribute("outrigger")]
    public string Outrigger { get; set; }

    public FlechetteAdjustment FlechetteAdjustment { get; set; }
    public ChartOffsets Offsets { get; set; }

    [XmlElement("Entry")]
    public List<ChartEntry> Entries { get; set; }
}

public class ChartForJib
{
    [XmlAttribute("name")]
    public string Name { get; set; }

    [XmlAttribute("length_ft")]
    public float LengthFt { get; set; }

    [XmlAttribute("outrigger")]
    public string Outrigger { get; set; }

    public ChartJibOffsets Offsets { get; set; }

    [XmlElement("Entry")]
    public List<ChartEntry> Entries { get; set; }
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

public class ChartOffsets
{
    public float ChartHookOffset_ft { get; set; }
    public float ChartBoomOffset_ft { get; set; }
}

public class ChartJibOffsets
{
    public float ChartJibOffset_ft { get; set; }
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

public class FinalNotes
{
    [XmlElement("Note")]
    public List<string> Notes { get; set; }
}