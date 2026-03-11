using System.Xml.Serialization;

public class HookBlock
{
    [XmlAttribute]
    public string id { get; set; }

    public string Description { get; set; }
    public float Weight_lbs { get; set; }
    public int pulley { get; set; }
    public float Capacity_lbs { get; set; }

    [XmlIgnore]
    public int NbBrinsMax => 1 + pulley * 2;
}

public class Sheave
{
    [XmlAttribute]
    public string id { get; set; }

    public string Description { get; set; }
    public float Weight_lbs { get; set; }
    public float Capacity_lbs { get; set; }
}

public class Cable
{
    [XmlAttribute]
    public string id { get; set; }

    public string Description { get; set; }
    public float Length_ft { get; set; }
    public float NominalCapacity_lbs { get; set; }
    public string Diameter_in { get; set; }
    public bool RotationResistant { get; set; }
    public float Mass_lbs_per_ft { get; set; }
}
