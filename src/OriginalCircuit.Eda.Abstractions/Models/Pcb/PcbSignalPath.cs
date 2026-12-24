namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>
/// The way of one signal over a board, from the pad it comes from to the pad it goes to, through what is in series with it,
/// such as a resistor or a capacitor. A rule can be on the whole of it where the nets it is made of each have only a part.
/// </summary>
/// <param name="Name">The path's name.</param>
/// <param name="Pads">
/// The pads it goes by, in order, each by component designator and pad designator with a hyphen between (<c>U1-3</c>): the
/// first, then the pad it enters and the pad it leaves each component in series by, and the last.
/// </param>
public sealed record PcbSignalPath(string Name, IReadOnlyList<string> Pads);
