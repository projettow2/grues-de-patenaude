public enum JibState
{
    None,           // La grue n’a pas de jib du tout
    Stowed,         // Jib remis (rangé sur la flèche)
    NotInstalled    // Jib non installé (resté au sol)
}


public static class LiftContext
{
    // --- Données de la cellule ---
    public static float Load { get; set; }
    public static float Radius { get; set; }
    public static float Length { get; set; }
    public static float Angle { get; set; }
    public static ChartType Type { get; set; }
    public static string Outrigger { get; set; }
    public static bool HasSelection { get; set; }
    public static JibState JibState { get; set; } = JibState.None;

    // --- Accessoires (à venir) ---
    public static float HookWeight { get; set; }
    public static float SlingWeight { get; set; }
    public static float BlockWeight { get; set; }
    public static float AdditionalAccessoriesWeight { get; set; }

    // --- Deductions (à venir) ---
    public static float ReevingDeduction { get; set; }
    public static float BoomAngleReduction { get; set; }
    public static float WindReduction { get; set; }
    public static float DynamicFactor { get; set; } = 1f;

    // --- Calculs ---
    public static float NetCapacity { get; set; }
    public static int NumberOfParts { get; set; }

    public static void Clear()
    {
        Load = 0;
        Radius = 0;
        Length = 0;
        Angle = 0;
        Type = ChartType.Boom;
        Outrigger = "";
        HasSelection = false;

        HookWeight = 0;
        SlingWeight = 0;
        BlockWeight = 0;
        AdditionalAccessoriesWeight = 0;

        ReevingDeduction = 0;
        BoomAngleReduction = 0;
        WindReduction = 0;
        DynamicFactor = 1f;

        NetCapacity = 0;
        NumberOfParts = 0;
    }
}