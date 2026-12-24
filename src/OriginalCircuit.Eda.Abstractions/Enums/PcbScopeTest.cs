namespace OriginalCircuit.Eda.Enums;

/// <summary>What a design rule's scope asks of an object (see <c>PcbRuleScope.Test</c>).</summary>
public enum PcbScopeTest
{
    /// <summary>It is on the net named.</summary>
    Net,

    /// <summary>Its net is in the net class named.</summary>
    NetClass,

    /// <summary>Its net is one of the differential pair named; of any pair, when none is.</summary>
    DifferentialPair,

    /// <summary>Its net is one of a differential pair in the pair class named.</summary>
    DifferentialPairClass,

    /// <summary>It belongs to the component with the designator named.</summary>
    Component,

    /// <summary>It belongs to a component in the component class named.</summary>
    ComponentClass,

    /// <summary>It belongs to a component with the footprint named.</summary>
    Footprint,

    /// <summary>It belongs to a component.</summary>
    AnyComponent,

    /// <summary>It is a pad in the pad class named.</summary>
    PadClass,

    /// <summary>It is on the layer named, and on no other.</summary>
    Layer,

    /// <summary>It has copper on the layer named, perhaps among others.</summary>
    ExistsOnLayer,

    /// <summary>It is a zone, or its poured copper; the zone named, when one is.</summary>
    Zone,

    /// <summary>It is a track.</summary>
    Track,

    /// <summary>It is an arc.</summary>
    Arc,

    /// <summary>It is a via.</summary>
    Via,

    /// <summary>It is a pad.</summary>
    Pad,

    /// <summary>It is a pad without a hole.</summary>
    SmdPad,

    /// <summary>It is a pad with a hole.</summary>
    ThroughHolePad,

    /// <summary>It is a filled rectangle.</summary>
    Fill,

    /// <summary>It is a region.</summary>
    Region,

    /// <summary>It is a text.</summary>
    Text,

    /// <summary>It is a component.</summary>
    IsComponent,

    /// <summary>It is a keepout.</summary>
    Keepout,

    /// <summary>It is part of the signal path named.</summary>
    SignalPath,

    /// <summary>It is part of a signal path in the path class named.</summary>
    SignalPathClass,

    /// <summary>
    /// It is a drilled hole, plated or not, that of a via among them. Only for the distance between two kinds of object
    /// (<c>PcbRuleConstraint.KindClearance</c>): from the hole's edge to the copper beside it.
    /// </summary>
    Hole,
}
