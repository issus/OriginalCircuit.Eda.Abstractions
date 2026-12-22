using OriginalCircuit.Eda.Enums;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>Which of a board's objects a design rule is about, as a tree of tests.</summary>
public abstract record PcbRuleScope
{
    private PcbRuleScope()
    {
    }

    /// <summary>Every object.</summary>
    public sealed record All : PcbRuleScope;

    /// <summary>The objects one test holds for.</summary>
    /// <param name="Kind">The test.</param>
    /// <param name="Name">The name it asks for (a net, class, component, layer), for a test that has one.</param>
    public sealed record Test(PcbScopeTest Kind, string? Name = null) : PcbRuleScope
    {
        /// <summary>For a layer test, the <see cref="PcbLayerInfo.Id"/>s of the layers the name stands for on this board.</summary>
        public IReadOnlyList<int> Layers { get; init; } = [];
    }

    /// <summary>The objects another scope does not cover.</summary>
    /// <param name="Inner">The other scope.</param>
    public sealed record Not(PcbRuleScope Inner) : PcbRuleScope;

    /// <summary>The objects two scopes both cover.</summary>
    /// <param name="Left">One scope.</param>
    /// <param name="Right">The other.</param>
    public sealed record And(PcbRuleScope Left, PcbRuleScope Right) : PcbRuleScope;

    /// <summary>The objects either of two scopes covers.</summary>
    /// <param name="Left">One scope.</param>
    /// <param name="Right">The other.</param>
    public sealed record Or(PcbRuleScope Left, PcbRuleScope Right) : PcbRuleScope;

    /// <summary>A scope that could not be understood: what it covers is not known, and must not be guessed.</summary>
    /// <param name="Text">The scope as its file has it.</param>
    public sealed record Unknown(string Text) : PcbRuleScope;
}
