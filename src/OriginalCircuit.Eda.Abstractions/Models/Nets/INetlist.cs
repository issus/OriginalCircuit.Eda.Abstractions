namespace OriginalCircuit.Eda.Models.Nets;

/// <summary>
/// What a design's schematics join: its nets, the pins on each, and the sheets they are drawn on.
/// </summary>
public interface INetlist
{
    /// <summary>
    /// The nets, those with one pin included.
    /// </summary>
    IReadOnlyList<INet> Nets { get; }

    /// <summary>
    /// The pins that nothing is joined to.
    /// </summary>
    IReadOnlyList<INetPin> UnconnectedPins { get; }

    /// <summary>
    /// The components.
    /// </summary>
    IReadOnlyList<INetlistPart> Parts { get; }

    /// <summary>
    /// The sheets, each as often as it is used. <see cref="INetPin.Sheet"/> and <see cref="INet.Sheets"/> are indexes into it.
    /// </summary>
    IReadOnlyList<INetlistSheet> Sheets { get; }

    /// <summary>
    /// Finds the net of a pin.
    /// </summary>
    /// <param name="designator">The component's name on the board.</param>
    /// <param name="pin">The pin's own name, which is its pad's.</param>
    /// <returns>The net; null when there is no such pin, or nothing is joined to it.</returns>
    INet? NetOf(string designator, string pin);
}
