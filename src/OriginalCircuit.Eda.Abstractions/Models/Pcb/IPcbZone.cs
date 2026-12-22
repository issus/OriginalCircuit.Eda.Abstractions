namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>
/// An area to be filled with copper of a net, flowing round what is in it. The copper itself, once poured, is
/// among the board's regions.
/// </summary>
public interface IPcbZone
{
    /// <summary>The zone's name, if it has one.</summary>
    string? Name { get; }

    /// <summary>The name of the net its copper is on; null for none.</summary>
    string? NetName { get; }

    /// <summary>The layers it fills.</summary>
    IReadOnlyList<int> Layers { get; }

    /// <summary>The edge of the area, as a closed loop.</summary>
    IReadOnlyList<PcbOutlineEdge> Outline { get; }

    /// <summary>When it is poured among the board's zones: lower first, and later ones flow round it.</summary>
    int PourOrder { get; }
}
