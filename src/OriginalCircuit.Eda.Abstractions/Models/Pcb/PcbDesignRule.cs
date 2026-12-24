namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>
/// A design rule: a limit, and the objects it is on. Where several rules of one kind cover an object, the one with
/// the lowest <see cref="Priority"/> number counts and the others do not.
/// </summary>
/// <param name="Name">The rule's name.</param>
/// <param name="Constraint">The limit.</param>
/// <param name="Scope">The objects it is on.</param>
public sealed record PcbDesignRule(string Name, PcbRuleConstraint Constraint, PcbRuleScope Scope)
{
    /// <summary>For a limit between two objects, which the other may be; <see cref="Scope"/> is one, in either order.</summary>
    public PcbRuleScope SecondScope { get; init; } = new PcbRuleScope.All();

    /// <summary>Its place among the rules of its kind: 1 is the most important.</summary>
    public int Priority { get; init; } = 1;

    /// <summary>Whether the rule is in force.</summary>
    public bool Enabled { get; init; } = true;

    /// <summary>What there is to say of the rule, such as where its limit comes from; null for nothing.</summary>
    public string? Comment { get; init; }
}
