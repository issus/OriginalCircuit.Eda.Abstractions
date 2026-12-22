namespace OriginalCircuit.Eda.Enums;

/// <summary>What a board layer is for.</summary>
public enum PcbLayerKind
{
    /// <summary>A purpose none of the other kinds names.</summary>
    Other = 0,

    /// <summary>Copper that tracks are routed on.</summary>
    Signal,

    /// <summary>A copper plane: solid copper of one net, cleared round the holes of others.</summary>
    Plane,

    /// <summary>Every copper layer at once: where through-hole pads and vias are.</summary>
    AllCopper,

    /// <summary>Silkscreen.</summary>
    Silkscreen,

    /// <summary>Openings in the solder mask.</summary>
    SolderMask,

    /// <summary>Solder paste.</summary>
    SolderPaste,

    /// <summary>The room a component needs round it.</summary>
    Courtyard,

    /// <summary>Component bodies and names for assembly.</summary>
    Assembly,

    /// <summary>The board's edge.</summary>
    BoardOutline,

    /// <summary>Areas closed to routing or components.</summary>
    Keepout,
}
