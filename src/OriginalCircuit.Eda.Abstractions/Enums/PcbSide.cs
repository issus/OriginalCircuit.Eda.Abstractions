namespace OriginalCircuit.Eda.Enums;

/// <summary>The side of a board a layer or component is on.</summary>
public enum PcbSide
{
    /// <summary>Neither side: an inner layer, or one that belongs to the whole board.</summary>
    None = 0,

    /// <summary>The top.</summary>
    Top,

    /// <summary>The bottom.</summary>
    Bottom,
}
