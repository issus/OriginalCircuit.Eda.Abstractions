namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>A board's shape: its edge, and the holes cut through it.</summary>
/// <param name="Edges">The board's edge, as a closed loop.</param>
/// <param name="Cutouts">The holes cut in the board, each a closed loop.</param>
public sealed record PcbOutline(IReadOnlyList<PcbOutlineEdge> Edges, IReadOnlyList<IReadOnlyList<PcbOutlineEdge>> Cutouts);
