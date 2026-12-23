namespace OriginalCircuit.Eda.Enums;

/// <summary>
/// What gives a net of a schematic its name.
/// </summary>
public enum NetNaming
{
    /// <summary>Nothing does: it is named after one of its pins.</summary>
    None = 0,

    /// <summary>A label.</summary>
    Label = 1,

    /// <summary>A supply or ground symbol, or a hidden supply pin.</summary>
    PowerSymbol = 2,

    /// <summary>A port, or a pin of a sheet symbol.</summary>
    Port = 3,

    /// <summary>A bundle of nets it is one of, such as a harness.</summary>
    Bundle = 4
}
