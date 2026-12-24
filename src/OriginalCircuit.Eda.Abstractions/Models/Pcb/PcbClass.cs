using OriginalCircuit.Eda.Enums;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>A named group of a board's nets, components, pads, differential pairs or signal paths, for rules to refer to.</summary>
/// <param name="Kind">What its members are.</param>
/// <param name="Name">The class's name.</param>
/// <param name="Members">The members' names.</param>
public sealed record PcbClass(PcbClassKind Kind, string Name, IReadOnlyList<string> Members);
