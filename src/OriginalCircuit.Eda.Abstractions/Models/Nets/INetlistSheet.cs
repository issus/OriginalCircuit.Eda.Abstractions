namespace OriginalCircuit.Eda.Models.Nets;

/// <summary>
/// One use of a sheet in a design.
/// </summary>
public interface INetlistSheet
{
    /// <summary>
    /// The sheet's place in <see cref="INetlist.Sheets"/>.
    /// </summary>
    int Index { get; }

    /// <summary>
    /// The name of the file it is in.
    /// </summary>
    string FileName { get; }

    /// <summary>
    /// The names from the top sheet down to this one, with a / between.
    /// </summary>
    string Path { get; }

    /// <summary>
    /// The sheet this one is used on; null for a top one.
    /// </summary>
    int? Parent { get; }

    /// <summary>
    /// The ids by which the <see cref="Pcb.IPcbComponent.SchematicPath"/> of the sheet's components begins. Empty for a top one.
    /// </summary>
    IReadOnlyList<string> SchematicPath { get; }

    /// <summary>
    /// The name of the channel it is, for a sheet used more than once; null for others.
    /// </summary>
    string? ChannelName { get; }
}
