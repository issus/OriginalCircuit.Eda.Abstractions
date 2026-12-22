using OriginalCircuit.Eda.Enums;
using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>
/// The copper one object has on one layer: lines (one of no length is a point) and filled areas, all grown by a
/// radius. A track is its centre line grown by half its width, a round pad a point grown by its radius, a rounded
/// rectangle a smaller rectangle grown by its corner radius.
/// </summary>
/// <param name="Source">The object: a pad, via, track, arc, region or other primitive of the board.</param>
/// <param name="Kind">What it is: track, arc, via, pad with or without a hole, fill, region, zone (poured copper) or text.</param>
/// <param name="Layer">The copper layer's <see cref="PcbLayerInfo.Id"/>.</param>
/// <param name="NetName">The net it is on; null for none.</param>
public sealed record PcbCopperShape(object Source, PcbScopeTest Kind, int Layer, string? NetName)
{
    /// <summary>The component it belongs to; null for none.</summary>
    public IPcbComponent? Component { get; init; }

    /// <summary>For poured copper, the zone it fills.</summary>
    public IPcbZone? Zone { get; init; }

    /// <summary>The lines.</summary>
    public IReadOnlyList<(CoordPoint Start, CoordPoint End)> Lines { get; init; } = [];

    /// <summary>The filled areas.</summary>
    public IReadOnlyList<PcbCopperArea> Areas { get; init; } = [];

    /// <summary>How far the copper reaches beyond the lines and areas.</summary>
    public Coord Radius { get; init; }

    /// <summary>How far the true copper may reach beyond this shape, where curves are given as short lines.</summary>
    public Coord Tolerance { get; init; }
}

/// <summary>A filled area with holes in it, its corners in order and the first not repeated at the end.</summary>
/// <param name="Outline">The edge.</param>
/// <param name="Holes">The edges of the holes.</param>
public sealed record PcbCopperArea(IReadOnlyList<CoordPoint> Outline, IReadOnlyList<IReadOnlyList<CoordPoint>> Holes);
