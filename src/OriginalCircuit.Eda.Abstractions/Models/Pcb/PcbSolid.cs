using OriginalCircuit.Eda.Enums;
using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>A piece of a component as a solid: an outline seen from above, from one height to another over the board.</summary>
/// <param name="Outline">The outline, closed, as seen from the top of the board.</param>
/// <param name="Bottom">How far its lower face is from the board's surface: what may be under it.</param>
/// <param name="Top">How far its upper face is.</param>
/// <param name="Side">The side of the board it is on.</param>
public sealed record PcbSolid(IReadOnlyList<CoordPoint> Outline, Coord Bottom, Coord Top, PcbSide Side);
