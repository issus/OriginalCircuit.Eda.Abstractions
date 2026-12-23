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
    /// The board's shape; null when it has none.
    /// </summary>
    PcbOutline? Outline { get; }

    /// <summary>
    /// The board's nets.
    /// </summary>
    IReadOnlyList<IPcbNet> Nets { get; }

    /// <summary>
    /// The board's classes: named groups of nets, components, pads and differential pairs.
    /// </summary>
    IReadOnlyList<PcbClass> Classes { get; }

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
    /// <returns>The via.</returns>
    IPcbVia CreateVia(CoordPoint location, Coord diameter, Coord holeSize, int startLayer, int endLayer, string? netName = null);

    /// <summary>Adds a net to the board, unless it has one of that name.</summary>
    /// <returns>The net.</returns>
    IPcbNet AddNet(string name);

    /// <summary>Adds a differential pair to the board, and its two nets if the board lacks them.</summary>
    /// <returns>The pair.</returns>
    IPcbDifferentialPair CreateDifferentialPair(string name, string positiveNetName, string negativeNetName);

    /// <summary>Adds a class to the board, in place of one of the same kind and name.</summary>
    void AddClass(PcbClass pcbClass);

    /// <summary>Gives the board another shape.</summary>
    void SetOutline(PcbOutline outline);

    /// <summary>
    /// Adds a zone to the board on one layer, not yet poured: its copper is made by the format's own software or library.
    /// </summary>
    /// <returns>The zone.</returns>
    IPcbZone CreateZone(IReadOnlyList<PcbOutlineEdge> outline, int layer, string? netName = null, string? name = null, int pourOrder = 0);

    /// <summary>Closes an area of the board to some objects on some copper layers.</summary>
    void CreateKeepout(IReadOnlyList<CoordPoint> outline, IReadOnlyList<int> layers, bool blocksTracks = true, bool blocksVias = true, bool blocksPours = true);

    /// <summary>
    /// Adds a design rule to the board. It takes its <see cref="PcbDesignRule.Priority"/> among the rules of its kind,
    /// moving a rule that has it, and those after, one down; a name already in use gets a number after it.
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <exception cref="NotSupportedException">The board's format cannot state the rule's limit or scope. The board is unchanged.</exception>
    void AddDesignRule(PcbDesignRule rule);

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
