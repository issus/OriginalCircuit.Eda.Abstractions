namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>A net of a board.</summary>
public interface IPcbNet
{
    /// <summary>The net's name, by which its copper names it (<see cref="IPcbPad.NetName"/> and the like).</summary>
    string Name { get; }
}
