using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>An area closed to some of a board's objects.</summary>
public interface IPcbKeepout
{
    /// <summary>The closed area.</summary>
    IReadOnlyList<CoordPoint> Outline { get; }

    /// <summary>The copper layers it closes.</summary>
    IReadOnlyList<int> Layers { get; }

    /// <summary>Whether tracks and arcs are kept out.</summary>
    bool BlocksTracks { get; }

    /// <summary>Whether vias are kept out.</summary>
    bool BlocksVias { get; }

    /// <summary>Whether poured copper is kept out.</summary>
    bool BlocksPours { get; }
}
