using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>The least and most a design rule allows, and what to use when there is a choice; zero for one it does not give.</summary>
/// <param name="Min">The least allowed.</param>
/// <param name="Preferred">What to use.</param>
/// <param name="Max">The most allowed.</param>
public readonly record struct PcbValueRange(Coord Min, Coord Preferred, Coord Max);
