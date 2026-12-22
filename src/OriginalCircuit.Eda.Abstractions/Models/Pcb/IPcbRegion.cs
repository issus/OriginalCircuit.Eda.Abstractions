using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>
/// Represents a PCB region primitive defined by an arbitrary closed polygon outline.
/// </summary>
public interface IPcbRegion : IPrimitive
{
    /// <summary>
    /// The vertices defining the closed outline of the region.
    /// </summary>
    IReadOnlyList<CoordPoint> Outline { get; }

    /// <summary>
    /// The layer the region is on.
    /// </summary>
    int Layer { get; }

    /// <summary>
    /// The name of the net the region is on; null for none. A name set here is the board's to resolve: saving a
    /// board adds a net it does not have.
    /// </summary>
    string? NetName { get; set; }
}
