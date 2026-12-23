namespace OriginalCircuit.Eda.Models.Nets;

/// <summary>
/// A component of a design, as its schematics describe it: once, however many parts it is drawn as.
/// </summary>
public interface INetlistPart
{
    /// <summary>
    /// The component's name on the board.
    /// </summary>
    string Designator { get; }

    /// <summary>
    /// The way to the component in the schematic, as <see cref="Pcb.IPcbComponent.SchematicPath"/> gives it for the component
    /// on the board. Empty when it is not known.
    /// </summary>
    IReadOnlyList<string> SchematicPath { get; }

    /// <summary>
    /// What is written beside it, such as a value (10 µF) or a part number; null when nothing is.
    /// </summary>
    string? Comment { get; }

    /// <summary>
    /// What it is, in words; null when the schematic does not say.
    /// </summary>
    string? Description { get; }

    /// <summary>
    /// The component's pins that are drawn, joined to something or not.
    /// </summary>
    IReadOnlyList<INetPin> Pins { get; }

    /// <summary>
    /// The names of what else the schematic says of the component.
    /// </summary>
    IReadOnlyList<string> ParameterNames { get; }

    /// <summary>
    /// Something else the schematic says of the component, such as its rated current.
    /// </summary>
    /// <param name="name">Its name; capitals do not matter.</param>
    /// <returns>Its text; null when the component has nothing of that name.</returns>
    string? Parameter(string name);
}
