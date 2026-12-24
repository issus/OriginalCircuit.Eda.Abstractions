using OriginalCircuit.Eda.Enums;
using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>What a design rule limits, and to what.</summary>
public abstract record PcbRuleConstraint
{
    private PcbRuleConstraint()
    {
    }

    /// <summary>The least distance between copper of different nets.</summary>
    /// <param name="Gap">The distance.</param>
    public sealed record Clearance(Coord Gap) : PcbRuleConstraint
    {
        /// <summary>The pairs of object kinds kept another distance apart than <paramref name="Gap"/>.</summary>
        public IReadOnlyList<KindClearance> ByKind { get; init; } = [];

        /// <summary>Whether pads of one component are exempt from each other.</summary>
        public bool IgnoresPadsInOneComponent { get; init; }
    }

    /// <summary>The distance to keep between two kinds of object, in either order.</summary>
    /// <param name="First">One kind.</param>
    /// <param name="Second">The other.</param>
    /// <param name="Gap">The distance.</param>
    public readonly record struct KindClearance(PcbScopeTest First, PcbScopeTest Second, Coord Gap);

    /// <summary>How wide tracks are.</summary>
    /// <param name="Width">The width on a layer <see cref="ByLayer"/> does not name.</param>
    public sealed record TrackWidth(PcbValueRange Width) : PcbRuleConstraint
    {
        /// <summary>The width on each layer that has its own, by <see cref="PcbLayerInfo.Id"/>.</summary>
        public IReadOnlyDictionary<int, PcbValueRange> ByLayer { get; init; } = new Dictionary<int, PcbValueRange>();

        /// <summary>The impedance in ohms the widths are worked out for, when they are.</summary>
        public double? Impedance { get; init; }

        /// <summary>The name of the <see cref="PcbImpedanceProfile"/> the widths are taken from, when they are.</summary>
        public string? Profile { get; init; }
    }

    /// <summary>The gap between the two tracks of a differential pair.</summary>
    /// <param name="Gap">The gap on a layer <see cref="ByLayer"/> does not name.</param>
    public sealed record PairGap(PcbValueRange Gap) : PcbRuleConstraint
    {
        /// <summary>The gap on each layer that has its own, by <see cref="PcbLayerInfo.Id"/>.</summary>
        public IReadOnlyDictionary<int, PcbValueRange> ByLayer { get; init; } = new Dictionary<int, PcbValueRange>();

        /// <summary>The width of the pair's tracks on each layer the rule gives one for.</summary>
        public IReadOnlyDictionary<int, PcbValueRange> WidthByLayer { get; init; } = new Dictionary<int, PcbValueRange>();

        /// <summary>How far the two may run apart from each other; null for no limit.</summary>
        public Coord? MaxUncoupledLength { get; init; }

        /// <summary>The differential impedance in ohms the pair is worked out for, when it is.</summary>
        public double? Impedance { get; init; }

        /// <summary>The name of the <see cref="PcbImpedanceProfile"/> the widths and gaps are taken from, when they are.</summary>
        public string? Profile { get; init; }
    }

    /// <summary>The size of vias.</summary>
    /// <param name="Diameter">The copper's diameter.</param>
    /// <param name="Hole">The hole's diameter.</param>
    public sealed record ViaSize(PcbValueRange Diameter, PcbValueRange Hole) : PcbRuleConstraint;

    /// <summary>The copper layers tracks may be on.</summary>
    /// <param name="Layers">Their <see cref="PcbLayerInfo.Id"/>s.</param>
    public sealed record RoutingLayers(IReadOnlyList<int> Layers) : PcbRuleConstraint;

    /// <summary>The least distance between two holes' edges.</summary>
    /// <param name="Gap">The distance.</param>
    public sealed record HoleToHole(Coord Gap) : PcbRuleConstraint;

    /// <summary>The least distance from copper to the board's edge.</summary>
    /// <param name="Gap">The distance.</param>
    public sealed record EdgeClearance(Coord Gap) : PcbRuleConstraint;

    /// <summary>The sizes holes may have.</summary>
    /// <param name="Min">The least.</param>
    /// <param name="Max">The most.</param>
    public sealed record HoleSize(Coord Min, Coord Max) : PcbRuleConstraint;

    /// <summary>The least copper round a hole.</summary>
    /// <param name="Width">Its width.</param>
    public sealed record AnnularRing(Coord Width) : PcbRuleConstraint;

    /// <summary>How long a net may be.</summary>
    /// <param name="Min">The least.</param>
    /// <param name="Max">The most.</param>
    public sealed record Length(Coord Min, Coord Max) : PcbRuleConstraint;

    /// <summary>
    /// How closely the lengths of nets, or of whole signal paths, must match. Each rule matches what it is on for itself: unlike
    /// with other limits, one of less importance counts too.
    /// </summary>
    /// <param name="Tolerance">The most they may differ by.</param>
    public sealed record MatchedLength(Coord Tolerance) : PcbRuleConstraint
    {
        /// <summary>The most their delays may differ by, in picoseconds, when delay is what must match.</summary>
        public double? DelayTolerance { get; init; }

        /// <summary>Whether the nets the rule is on are matched to one another.</summary>
        public bool BetweenNets { get; init; } = true;

        /// <summary>Whether the two nets of a differential pair are matched to each other.</summary>
        public bool WithinPairs { get; init; }

        /// <summary>Whether differential pairs are matched to each other.</summary>
        public bool BetweenPairs { get; init; }
    }

    /// <summary>The order nets join their pads in.</summary>
    /// <param name="Order">The order.</param>
    public sealed record Topology(PcbTopology Order) : PcbRuleConstraint;

    /// <summary>
    /// Tracks are to have the copper their return current runs in above or below them, without a break: that of the layers
    /// their impedance is worked out against.
    /// </summary>
    /// <param name="Margin">How far that copper is to go on past the track's edges.</param>
    public sealed record ReturnPath(Coord Margin) : PcbRuleConstraint
    {
        /// <summary>The name of the <see cref="PcbImpedanceProfile"/> that tells which layers those are, when one does.</summary>
        public string? Profile { get; init; }

        /// <summary>Whether the openings round the net's own pads and vias are left out of account.</summary>
        public bool IgnoresOwnOpenings { get; init; }
    }

    /// <summary>The least distance between components.</summary>
    /// <param name="Gap">The distance.</param>
    public sealed record ComponentClearance(Coord Gap) : PcbRuleConstraint
    {
        /// <summary>The least distance between one component and another above it; null for the same as beside it.</summary>
        public Coord? VerticalGap { get; init; }
    }

    /// <summary>How high components may be.</summary>
    /// <param name="Min">The least height.</param>
    /// <param name="Max">The greatest.</param>
    public sealed record ComponentHeight(Coord Min, Coord Max) : PcbRuleConstraint;

    /// <summary>The nets are supplies, at a voltage.</summary>
    /// <param name="Voltage">The voltage; 0 for a ground.</param>
    public sealed record Supply(double Voltage) : PcbRuleConstraint;

    /// <summary>Every pin of a net is to be joined.</summary>
    public sealed record FullyRouted : PcbRuleConstraint;

    /// <summary>
    /// A limit of a kind not modelled here, as its file has it, so that it can be shown, carried over or reported and
    /// is not lost unseen.
    /// </summary>
    /// <param name="Kind">The file format's name for the kind of rule.</param>
    /// <param name="Values">The rule's settings.</param>
    public sealed record Other(string Kind, IReadOnlyDictionary<string, string> Values) : PcbRuleConstraint;
}
