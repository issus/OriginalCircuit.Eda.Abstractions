using OriginalCircuit.Eda.Enums;
using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Eda.Models.Nets;

/// <summary>
/// A pin of a component in a schematic.
/// </summary>
public interface INetPin
{
    /// <summary>
    /// The component's name on the board.
    /// </summary>
    string Designator { get; }

    /// <summary>
    /// The pin's own name (3, A7), which its pad has too.
    /// </summary>
    string PinDesignator { get; }

    /// <summary>
    /// What the pin is called (VCC, GPIO0); null when it is not.
    /// </summary>
    string? PinName { get; }

    /// <summary>
    /// What kind of pin it is.
    /// </summary>
    PinElectricalType ElectricalType { get; }

    /// <summary>
    /// The way to the component in the schematic, as <see cref="Pcb.IPcbComponent.SchematicPath"/> gives it for the component
    /// on the board. Empty when it is not known.
    /// </summary>
    IReadOnlyList<string> SchematicPath { get; }

    /// <summary>
    /// The sheet the pin is on, as an index into <see cref="INetlist.Sheets"/>.
    /// </summary>
    int Sheet { get; }

    /// <summary>
    /// Where on its sheet the pin is joined.
    /// </summary>
    CoordPoint Location { get; }

    /// <summary>
    /// The drawn piece of its net the pin is on. Pins with the same number are on one sheet and joined there by wires, or
    /// touch. Pins of a net with different ones are joined by name alone: by labels, supply symbols, ports or other sheets.
    /// </summary>
    int WireGroup { get; }

    /// <summary>
    /// Whether the pin is not shown on its sheet.
    /// </summary>
    bool IsHidden { get; }

    /// <summary>
    /// Whether the pin is marked as meant to be left as it is.
    /// </summary>
    bool IsMarkedNoConnect { get; }
}
