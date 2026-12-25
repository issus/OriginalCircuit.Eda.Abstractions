using OriginalCircuit.Eda.Enums;
using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>
/// Represents a PCB document containing placed components and board-level primitives.
/// </summary>
public interface IPcbDocument : IAsyncDisposable
{
    /// <summary>
    /// All placed component instances on the board.
    /// </summary>
    IReadOnlyList<IPcbComponent> Components { get; }

    /// <summary>
    /// All pads on the board.
    /// </summary>
    IReadOnlyList<IPcbPad> Pads { get; }

    /// <summary>
    /// All vias on the board.
    /// </summary>
    IReadOnlyList<IPcbVia> Vias { get; }

    /// <summary>
    /// All tracks on the board.
    /// </summary>
    IReadOnlyList<IPcbTrack> Tracks { get; }

    /// <summary>
    /// All arcs on the board.
    /// </summary>
    IReadOnlyList<IPcbArc> Arcs { get; }

    /// <summary>
    /// All text objects on the board.
    /// </summary>
    IReadOnlyList<IPcbText> Texts { get; }

    /// <summary>
    /// All regions on the board.
    /// </summary>
    IReadOnlyList<IPcbRegion> Regions { get; }

    /// <summary>
    /// The board's layers: copper from top to bottom, then the others.
    /// </summary>
    IReadOnlyList<PcbLayerInfo> Layers { get; }

    /// <summary>
    /// What the board is built of, from top to bottom; empty when the file does not say.
    /// </summary>
    IReadOnlyList<PcbStackLayerInfo> Stackup { get; }

    /// <summary>
    /// The impedances the board's tracks are worked out for; empty when the file gives none.
    /// </summary>
    IReadOnlyList<PcbImpedanceProfile> ImpedanceProfiles { get; }

    /// <summary>
    /// The point the board's own program shows coordinates from. Coordinates here are not measured from it: a place that
    /// program shows at (10, 5) is here at the origin plus (10, 5).
    /// </summary>
    CoordPoint Origin { get; }

    /// <summary>
    /// The board's shape; null when it has none.
    /// </summary>
    PcbOutline? Outline { get; }

    /// <summary>
    /// The board's nets.
    /// </summary>
    IReadOnlyList<IPcbNet> Nets { get; }

    /// <summary>
    /// The board's classes: named groups of nets, components, pads, differential pairs and signal paths.
    /// </summary>
    IReadOnlyList<PcbClass> Classes { get; }

    /// <summary>
    /// The ways of single signals from one part to another that the board has named, through what is in series with them.
    /// </summary>
    IReadOnlyList<PcbSignalPath> SignalPaths { get; }

    /// <summary>
    /// The board's differential pairs.
    /// </summary>
    IReadOnlyList<IPcbDifferentialPair> DifferentialPairs { get; }

    /// <summary>
    /// The areas the board fills with copper.
    /// </summary>
    IReadOnlyList<IPcbZone> Zones { get; }

    /// <summary>
    /// The areas closed to copper.
    /// </summary>
    IReadOnlyList<IPcbKeepout> Keepouts { get; }

    /// <summary>
    /// The board's design rules.
    /// </summary>
    IReadOnlyList<PcbDesignRule> DesignRules { get; }

    /// <summary>
    /// Works out the copper of every object on every copper layer, each as it is made: a pad once for each layer it has
    /// copper on, a zone as the pieces it is poured in. Keepouts, and planes drawn as what they leave out, are not in it.
    /// </summary>
    IReadOnlyList<PcbCopperShape> GetCopper();

    /// <summary>
    /// Works out the board's holes: those of its vias and pads.
    /// </summary>
    IReadOnlyList<PcbHole> GetHoles();

    /// <summary>
    /// Gets the bounding box encompassing all board primitives.
    /// </summary>
    CoordRect Bounds { get; }

    /// <summary>Adds a component to the document.</summary>
    void AddComponent(IPcbComponent component);

    /// <summary>Removes a component from the document.</summary>
    /// <returns><c>true</c> if the component was found and removed; otherwise <c>false</c>.</returns>
    bool RemoveComponent(IPcbComponent component);

    /// <summary>Adds a pad to the document.</summary>
    void AddPad(IPcbPad pad);

    /// <summary>Removes a pad from the document.</summary>
    /// <returns><c>true</c> if the pad was found and removed; otherwise <c>false</c>.</returns>
    bool RemovePad(IPcbPad pad);

    /// <summary>Adds a via to the document.</summary>
    void AddVia(IPcbVia via);

    /// <summary>Removes a via from the document.</summary>
    /// <returns><c>true</c> if the via was found and removed; otherwise <c>false</c>.</returns>
    bool RemoveVia(IPcbVia via);

    /// <summary>Adds a track to the document.</summary>
    void AddTrack(IPcbTrack track);

    /// <summary>Removes a track from the document.</summary>
    /// <returns><c>true</c> if the track was found and removed; otherwise <c>false</c>.</returns>
    bool RemoveTrack(IPcbTrack track);

    /// <summary>Adds an arc to the document.</summary>
    void AddArc(IPcbArc arc);

    /// <summary>Removes an arc from the document.</summary>
    /// <returns><c>true</c> if the arc was found and removed; otherwise <c>false</c>.</returns>
    bool RemoveArc(IPcbArc arc);

    /// <summary>Adds a text object to the document.</summary>
    void AddText(IPcbText text);

    /// <summary>Removes a text object from the document.</summary>
    /// <returns><c>true</c> if the text was found and removed; otherwise <c>false</c>.</returns>
    bool RemoveText(IPcbText text);

    /// <summary>Adds a region to the document.</summary>
    void AddRegion(IPcbRegion region);

    /// <summary>Removes a region from the document.</summary>
    /// <returns><c>true</c> if the region was found and removed; otherwise <c>false</c>.</returns>
    bool RemoveRegion(IPcbRegion region);

    /// <summary>Adds a new track to the board, on a net when one is named (which is added if the board lacks it).</summary>
    /// <returns>The track.</returns>
    IPcbTrack CreateTrack(CoordPoint start, CoordPoint end, Coord width, int layer, string? netName = null);

    /// <summary>
    /// Adds a new arc to the board, anticlockwise from <paramref name="startAngle"/> to <paramref name="endAngle"/>
    /// (degrees), on a net when one is named.
    /// </summary>
    /// <returns>The arc.</returns>
    IPcbArc CreateArc(CoordPoint center, Coord radius, double startAngle, double endAngle, Coord width, int layer, string? netName = null);

    /// <summary>
    /// Adds a new via to the board from <paramref name="startLayer"/> to <paramref name="endLayer"/>, both among
    /// <see cref="Layers"/>, on a net when one is named.
    /// </summary>
    /// <param name="location">Its centre.</param>
    /// <param name="diameter">The copper's diameter.</param>
    /// <param name="holeSize">The hole's.</param>
    /// <param name="startLayer">The first layer it joins.</param>
    /// <param name="endLayer">The last.</param>
    /// <param name="netName">Its net; null for none.</param>
    /// <param name="like">A via of this board whose other settings, such as its solder mask, the new one gets; null for those
    /// the board's rules give it, or that its other vias have.</param>
    /// <returns>The via.</returns>
    IPcbVia CreateVia(CoordPoint location, Coord diameter, Coord holeSize, int startLayer, int endLayer, string? netName = null, IPcbVia? like = null);

    /// <summary>Adds a net to the board, unless it has one of that name.</summary>
    /// <returns>The net.</returns>
    IPcbNet AddNet(string name);

    /// <summary>Adds a differential pair to the board, and its two nets if the board lacks them.</summary>
    /// <returns>The pair.</returns>
    IPcbDifferentialPair CreateDifferentialPair(string name, string positiveNetName, string negativeNetName);

    /// <summary>Adds a class to the board, in place of one of the same kind and name.</summary>
    void AddClass(PcbClass pcbClass);

    /// <summary>Removes a class from the board. What was in it stays, and so do rules that name it.</summary>
    /// <returns><c>true</c> if there was one; otherwise <c>false</c>.</returns>
    bool RemoveClass(PcbClassKind kind, string name);

    /// <summary>Adds a signal path to the board, in place of one of the same name.</summary>
    /// <param name="path">The path.</param>
    /// <exception cref="ArgumentException">It has fewer than two pads, or one the board lacks.</exception>
    void AddSignalPath(PcbSignalPath path);

    /// <summary>Removes a signal path from the board, and from the classes it is in.</summary>
    /// <returns><c>true</c> if there was one; otherwise <c>false</c>.</returns>
    bool RemoveSignalPath(string name);

    /// <summary>Gives the board another shape.</summary>
    void SetOutline(PcbOutline outline);

    /// <summary>
    /// Adds a zone to the board on one layer, not yet poured: its copper is made by the format's own software or library.
    /// </summary>
    /// <param name="outline">The edge of the area.</param>
    /// <param name="layer">The layer it fills.</param>
    /// <param name="netName">Its net; null for none.</param>
    /// <param name="name">Its name; null for none.</param>
    /// <param name="pourOrder">When it is poured among the board's zones.</param>
    /// <param name="like">A zone of this board whose other settings, such as how it is filled, the new one gets; null for the usual ones.</param>
    /// <returns>The zone.</returns>
    IPcbZone CreateZone(IReadOnlyList<PcbOutlineEdge> outline, int layer, string? netName = null, string? name = null, int pourOrder = 0, IPcbZone? like = null);

    /// <summary>Removes a zone from the board, with the copper it was poured to.</summary>
    /// <returns><c>true</c> if the zone was found and removed; otherwise <c>false</c>.</returns>
    bool RemoveZone(IPcbZone zone);

    /// <summary>Closes an area of the board to some objects on some copper layers.</summary>
    void CreateKeepout(IReadOnlyList<CoordPoint> outline, IReadOnlyList<int> layers, bool blocksTracks = true, bool blocksVias = true, bool blocksPours = true);

    /// <summary>
    /// Adds a design rule to the board. It takes its <see cref="PcbDesignRule.Priority"/> among the rules of its kind,
    /// moving a rule that has it, and those after, one down; a name already in use gets a number after it.
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <exception cref="NotSupportedException">The board's format cannot state the rule's limit or scope. The board is unchanged.</exception>
    void AddDesignRule(PcbDesignRule rule);

    /// <summary>
    /// Gives a design rule another limit of the same kind. Its name, scopes and priority stay, and so does whatever else the
    /// board's format keeps with it.
    /// </summary>
    /// <param name="name">The rule's name.</param>
    /// <param name="constraint">The new limit.</param>
    /// <exception cref="ArgumentException">The board has no rule of that name and kind of limit.</exception>
    /// <exception cref="NotSupportedException">The board's format cannot state the limit. The board is unchanged.</exception>
    void ChangeDesignRule(string name, PcbRuleConstraint constraint);

    /// <summary>Removes the design rules of a name from the board.</summary>
    /// <returns><c>true</c> if there was one; otherwise <c>false</c>.</returns>
    bool RemoveDesignRule(string name);

    /// <summary>
    /// Saves the document to a file.
    /// </summary>
    /// <param name="path">The file path to save to.</param>
    /// <param name="options">Optional save options.</param>
    /// <param name="ct">Cancellation token.</param>
    ValueTask SaveAsync(string path, SaveOptions? options = null, CancellationToken ct = default);

    /// <summary>
    /// Saves the document to a stream.
    /// </summary>
    /// <param name="stream">The stream to save to.</param>
    /// <param name="options">Optional save options.</param>
    /// <param name="ct">Cancellation token.</param>
    ValueTask SaveAsync(Stream stream, SaveOptions? options = null, CancellationToken ct = default);
}
