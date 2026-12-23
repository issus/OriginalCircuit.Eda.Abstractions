namespace OriginalCircuit.Eda.Enums;

/// <summary>
/// What a schematic asks of a net.
/// </summary>
public enum NetDirectiveKind
{
    /// <summary>Something else, given only as its text.</summary>
    Other = 0,

    /// <summary>An impedance to keep.</summary>
    Impedance = 1,

    /// <summary>The highest frequency it carries.</summary>
    Frequency = 2,

    /// <summary>Its voltage.</summary>
    Voltage = 3,

    /// <summary>To be one of a differential pair.</summary>
    DifferentialPair = 4,

    /// <summary>To be in a class of nets.</summary>
    NetClass = 5,

    /// <summary>A length or delay to match.</summary>
    LengthMatch = 6,

    /// <summary>A design rule.</summary>
    Rule = 7
}
