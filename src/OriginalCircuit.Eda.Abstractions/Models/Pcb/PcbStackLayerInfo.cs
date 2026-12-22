using OriginalCircuit.Eda.Enums;
using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>One layer of a board's build, as listed from top to bottom in <see cref="IPcbDocument.Stackup"/>.</summary>
/// <param name="Name">The layer's name.</param>
/// <param name="Kind">What it is made of.</param>
/// <param name="Thickness">How thick it is.</param>
public sealed record PcbStackLayerInfo(string Name, PcbStackMaterialKind Kind, Coord Thickness)
{
    /// <summary>The <see cref="PcbLayerInfo.Id"/> of the board layer this is, when it is one.</summary>
    public int? Layer { get; init; }

    /// <summary>The material's name, when known.</summary>
    public string? Material { get; init; }

    /// <summary>The relative permittivity of a dielectric, when known.</summary>
    public double? DielectricConstant { get; init; }
}
