namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>A named group of nets, for design rules to apply to.</summary>
public interface IPcbNetClass
{
    /// <summary>The class's name.</summary>
    string Name { get; }

    /// <summary>The names of its nets.</summary>
    IReadOnlyList<string> NetNames { get; }
}
