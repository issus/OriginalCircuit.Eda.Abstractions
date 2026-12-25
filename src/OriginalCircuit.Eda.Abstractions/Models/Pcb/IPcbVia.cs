using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>
/// Represents a PCB via primitive that provides a copper connection between layers.
/// </summary>
public interface IPcbVia : IPrimitive
{
    /// <summary>
    /// The center location of the via.
    /// </summary>
    CoordPoint Location { get; set; }

    /// <summary>
    /// The outer diameter of the via annular ring.
    /// </summary>
    Coord Diameter { get; set; }

    /// <summary>
    /// The drill hole diameter.
    /// </summary>
    Coord HoleSize { get; set; }

    /// <summary>
    /// The starting (top) layer of the via.
    /// </summary>
    int StartLayer { get; }

    /// <summary>
    /// The ending (bottom) layer of the via.
    /// </summary>
    int EndLayer { get; }

    /// <summary>
    /// The name of the net the via is on; null for none. A name set here is the board's to resolve: saving a
    /// board adds a net it does not have.
    /// </summary>
    string? NetName { get; set; }

    /// <summary>
    /// Whether solder mask covers the via on the top of the board. Setting it holds for this via, whatever the board's rules say.
    /// </summary>
    bool IsTentedTop { get; set; }

    /// <summary>The same for the bottom of the board.</summary>
    bool IsTentedBottom { get; set; }
}
