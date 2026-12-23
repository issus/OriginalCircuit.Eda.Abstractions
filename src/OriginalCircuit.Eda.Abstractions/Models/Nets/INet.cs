using OriginalCircuit.Eda.Enums;

namespace OriginalCircuit.Eda.Models.Nets;

/// <summary>
/// A net of a design's schematics.
/// </summary>
public interface INet
{
    /// <summary>
    /// The net's name on the board.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// The net's name as drawn, which the nets of a sheet that is used more than once share.
    /// </summary>
    string SchematicName { get; }

    /// <summary>
    /// What gives the net its name.
    /// </summary>
    NetNaming Naming { get; }

    /// <summary>
    /// Whether a supply or ground symbol is on the net, whatever gives it its name.
    /// </summary>
    bool HasPowerSymbol { get; }

    /// <summary>
    /// The pins on the net.
    /// </summary>
    IReadOnlyList<INetPin> Pins { get; }

    /// <summary>
    /// The sheets the net is on, as indexes into <see cref="INetlist.Sheets"/>.
    /// </summary>
    IReadOnlyList<int> Sheets { get; }

    /// <summary>
    /// What the schematic asks of the net.
    /// </summary>
    IReadOnlyList<INetDirective> Directives { get; }
}
