using OriginalCircuit.Eda.Enums;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>
/// One layer of a board. File formats number their layers differently, so the <c>Layer</c> of a primitive means
/// something only through its board's list of these: match layers of two boards by kind, side and order, not number.
/// </summary>
/// <param name="Id">The number primitives of this board name the layer by.</param>
/// <param name="Name">The layer's name on this board.</param>
/// <param name="Kind">What the layer is for.</param>
/// <param name="Side">The side it is on.</param>
public sealed record PcbLayerInfo(int Id, string Name, PcbLayerKind Kind, PcbSide Side = PcbSide.None)
{
    /// <summary>The net of a <see cref="PcbLayerKind.Plane"/>; null for other layers and for a plane without one.</summary>
    public string? PlaneNet { get; init; }

    /// <summary>Whether the layer is one layer of copper.</summary>
    public bool IsCopper => Kind is PcbLayerKind.Signal or PcbLayerKind.Plane;
}
