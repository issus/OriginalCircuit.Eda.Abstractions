using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>A hole through the board, or through some of its layers: round, or a slot as wide as <paramref name="Diameter"/>.</summary>
/// <param name="Source">The pad or via it is in.</param>
/// <param name="Start">The centre, or the centre of a slot's one end.</param>
/// <param name="End">The centre again, or the centre of a slot's other end.</param>
/// <param name="Diameter">The hole's width.</param>
/// <param name="IsPlated">Whether it joins the copper of the layers it passes.</param>
/// <param name="Layers">The copper layers it passes, by <see cref="PcbLayerInfo.Id"/>.</param>
/// <param name="NetName">The net it is on; null for none.</param>
public sealed record PcbHole(object Source, CoordPoint Start, CoordPoint End, Coord Diameter, bool IsPlated, IReadOnlyList<int> Layers, string? NetName);
