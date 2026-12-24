namespace OriginalCircuit.Eda.Enums;

/// <summary>In what order a net joins its pads.</summary>
public enum PcbTopology
{
    /// <summary>In whichever is shortest.</summary>
    Shortest,

    /// <summary>One after another from the pad that drives it, with no branches (a daisy chain, or fly-by).</summary>
    DaisyChain,
}
