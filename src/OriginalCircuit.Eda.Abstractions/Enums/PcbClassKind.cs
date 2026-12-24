namespace OriginalCircuit.Eda.Enums;

/// <summary>What the members of a board's class are.</summary>
public enum PcbClassKind
{
    /// <summary>Nets, by name.</summary>
    Net,

    /// <summary>Components, by designator.</summary>
    Component,

    /// <summary>Pads, by component designator and pad designator with a hyphen between: <c>U1-3</c>.</summary>
    Pad,

    /// <summary>Differential pairs, by name.</summary>
    DifferentialPair,

    /// <summary>Signal paths, by name.</summary>
    SignalPath,
}
