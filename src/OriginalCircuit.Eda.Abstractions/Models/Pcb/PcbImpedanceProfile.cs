using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>An impedance the board's tracks are worked out for, and the tracks that give it on each layer.</summary>
/// <param name="Name">The profile's name.</param>
/// <param name="Impedance">The impedance in ohms: a single track's, or a pair's differential impedance.</param>
/// <param name="IsDifferential">Whether it is for differential pairs.</param>
public sealed record PcbImpedanceProfile(string Name, double Impedance, bool IsDifferential)
{
    /// <summary>The track that gives the impedance on each layer it is worked out for, by <see cref="PcbLayerInfo.Id"/>.</summary>
    public IReadOnlyDictionary<int, PcbImpedanceTrack> ByLayer { get; init; } = new Dictionary<int, PcbImpedanceTrack>();
}

/// <summary>The track that gives an impedance on one layer.</summary>
/// <param name="Width">Its width.</param>
public sealed record PcbImpedanceTrack(Coord Width)
{
    /// <summary>The gap between the two tracks of a pair; null for a single track.</summary>
    public Coord? Gap { get; init; }

    /// <summary>The impedance in ohms the width was found to give, when known.</summary>
    public double? Impedance { get; init; }

    /// <summary>How long a signal takes to travel along it, in picoseconds per millimetre, when known.</summary>
    public double? Delay { get; init; }

    /// <summary>
    /// The copper layers above and below that the impedance is against, where return currents run, by <see cref="PcbLayerInfo.Id"/>;
    /// empty when not known.
    /// </summary>
    public IReadOnlyList<int> References { get; init; } = [];
}
