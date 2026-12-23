using OriginalCircuit.Eda.Enums;
using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Eda.Models.Nets;

/// <summary>
/// Something a schematic asks of a net. What its text could not be read as is null.
/// </summary>
public interface INetDirective
{
    /// <summary>
    /// What it is about.
    /// </summary>
    NetDirectiveKind Kind { get; }

    /// <summary>
    /// Its name as drawn.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Its value as drawn.
    /// </summary>
    string Value { get; }

    /// <summary>
    /// The impedance, in ohms.
    /// </summary>
    double? Impedance { get; }

    /// <summary>
    /// The frequency, in hertz.
    /// </summary>
    double? Frequency { get; }

    /// <summary>
    /// The voltage, in volts.
    /// </summary>
    double? Voltage { get; }

    /// <summary>
    /// The length to match, or to match within.
    /// </summary>
    Coord? Length { get; }

    /// <summary>
    /// The delay to match, or to match within, in picoseconds.
    /// </summary>
    double? Delay { get; }

    /// <summary>
    /// The nets of a differential pair.
    /// </summary>
    (string Positive, string Negative)? Pair { get; }

    /// <summary>
    /// The class the net is in.
    /// </summary>
    string? NetClass { get; }
}
