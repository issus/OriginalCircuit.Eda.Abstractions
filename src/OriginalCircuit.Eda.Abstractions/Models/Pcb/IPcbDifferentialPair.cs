namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>Two nets that carry one signal and are routed side by side.</summary>
public interface IPcbDifferentialPair
{
    /// <summary>The pair's name.</summary>
    string Name { get; }

    /// <summary>The name of the positive net.</summary>
    string PositiveNetName { get; }

    /// <summary>The name of the negative net.</summary>
    string NegativeNetName { get; }
}
