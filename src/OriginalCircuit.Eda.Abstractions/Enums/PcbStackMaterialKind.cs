namespace OriginalCircuit.Eda.Enums;

/// <summary>What a layer of a board's stackup is made of.</summary>
public enum PcbStackMaterialKind
{
    /// <summary>Copper.</summary>
    Copper = 0,

    /// <summary>Core or prepreg between copper layers.</summary>
    Dielectric,

    /// <summary>Solder mask.</summary>
    SolderMask,

    /// <summary>Silkscreen or paste, which has no thickness of its own.</summary>
    SurfacePrint,
}
