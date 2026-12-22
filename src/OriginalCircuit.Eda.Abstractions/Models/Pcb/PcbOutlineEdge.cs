using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>
/// One edge of an outline (a board's, or a pour's): from <see cref="Start"/> to the start of the next edge (the
/// last edge closing back to the first), straight, or an arc about <see cref="Center"/> when it has one. An arc's
/// two ends must be the same distance from its centre.
/// </summary>
/// <param name="Start">Where the edge starts.</param>
/// <param name="Center">The centre of an arc edge; null for a straight one.</param>
/// <param name="Clockwise">Whether an arc edge turns clockwise from its start to its end.</param>
public readonly record struct PcbOutlineEdge(CoordPoint Start, CoordPoint? Center = null, bool Clockwise = false)
{
    /// <summary>A straight edge from <paramref name="start"/>.</summary>
    public static PcbOutlineEdge Line(CoordPoint start) => new(start);

    /// <summary>An arc edge from <paramref name="start"/> about <paramref name="center"/>, anticlockwise unless <paramref name="clockwise"/>.</summary>
    public static PcbOutlineEdge Arc(CoordPoint start, CoordPoint center, bool clockwise = false) => new(start, center, clockwise);

    /// <summary>Whether the edge is an arc.</summary>
    public bool IsArc => Center is not null;
}
