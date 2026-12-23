using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Eda.Models.Pcb;

/// <summary>
/// Represents a PCB footprint/component containing pads, tracks, and other primitives.
/// </summary>
public interface IPcbComponent : IComponent
{
    /// <summary>
    /// The component height (for 3D clearance calculations).
    /// </summary>
    Coord Height { get; set; }

    /// <summary>
    /// The layer the component is placed on.
    /// </summary>
    int Layer { get; }

    /// <summary>
    /// The component's name on its board (R1); null for a footprint in a library.
    /// </summary>
    string? Designator { get; }

    /// <summary>
    /// The way to the component in the schematic: an id for each sheet it is on, from the top one's down, then its own. The
    /// same part of a sheet that is used more than once has the same ids after that sheet's. Empty when the board does not say.
    /// </summary>
    IReadOnlyList<string> SchematicPath { get; }

    /// <summary>
    /// Where the component's reference point is on its board.
    /// </summary>
    CoordPoint Location { get; }

    /// <summary>
    /// How far the component is turned, in degrees anticlockwise.
    /// </summary>
    double Rotation { get; }

    /// <summary>
    /// Whether the component is to stay where it is, as a connector or a button that has to fit an enclosure.
    /// </summary>
    bool Locked { get; set; }

    /// <summary>
    /// The ground the component takes up on its side of the board, as closed outlines: its courtyard, where it stands. Empty
    /// when its footprint draws none.
    /// </summary>
    IReadOnlyList<IReadOnlyList<CoordPoint>> Courtyard { get; }

    /// <summary>
    /// The solids the component is made of, where it stands. Empty when its footprint has none.
    /// </summary>
    IReadOnlyList<PcbSolid> Solids { get; }

    /// <summary>
    /// Moves the component, with all it is made of, so that its reference point is at a place.
    /// </summary>
    /// <param name="location">The place.</param>
    void MoveTo(CoordPoint location);

    /// <summary>
    /// Turns the component, with all it is made of, anticlockwise as seen from the top.
    /// </summary>
    /// <param name="degrees">How far.</param>
    /// <param name="center">The point to turn it about; null for its reference point.</param>
    void RotateBy(double degrees, CoordPoint? center = null);

    /// <summary>
    /// Turns the component over to the other side of the board: mirrored left to right about its reference point, with every
    /// layer changed for its opposite. <see cref="Rotation"/> becomes 180° less what it was.
    /// </summary>
    void Flip();

    /// <summary>
    /// All pads belonging to this component.
    /// </summary>
    IReadOnlyList<IPcbPad> Pads { get; }

    /// <summary>
    /// All tracks belonging to this component.
    /// </summary>
    IReadOnlyList<IPcbTrack> Tracks { get; }

    /// <summary>
    /// All vias belonging to this component.
    /// </summary>
    IReadOnlyList<IPcbVia> Vias { get; }

    /// <summary>
    /// All arcs belonging to this component.
    /// </summary>
    IReadOnlyList<IPcbArc> Arcs { get; }

    /// <summary>
    /// All text objects belonging to this component.
    /// </summary>
    IReadOnlyList<IPcbText> Texts { get; }

    /// <summary>
    /// All regions belonging to this component.
    /// </summary>
    IReadOnlyList<IPcbRegion> Regions { get; }

    /// <summary>Adds a pad to the component.</summary>
    void AddPad(IPcbPad pad);

    /// <summary>Removes a pad from the component.</summary>
    /// <returns><c>true</c> if the pad was found and removed; otherwise <c>false</c>.</returns>
    bool RemovePad(IPcbPad pad);

    /// <summary>Adds a track to the component.</summary>
    void AddTrack(IPcbTrack track);

    /// <summary>Removes a track from the component.</summary>
    /// <returns><c>true</c> if the track was found and removed; otherwise <c>false</c>.</returns>
    bool RemoveTrack(IPcbTrack track);

    /// <summary>Adds a via to the component.</summary>
    void AddVia(IPcbVia via);

    /// <summary>Removes a via from the component.</summary>
    /// <returns><c>true</c> if the via was found and removed; otherwise <c>false</c>.</returns>
    bool RemoveVia(IPcbVia via);

    /// <summary>Adds an arc to the component.</summary>
    void AddArc(IPcbArc arc);

    /// <summary>Removes an arc from the component.</summary>
    /// <returns><c>true</c> if the arc was found and removed; otherwise <c>false</c>.</returns>
    bool RemoveArc(IPcbArc arc);

    /// <summary>Adds a text object to the component.</summary>
    void AddText(IPcbText text);

    /// <summary>Removes a text object from the component.</summary>
    /// <returns><c>true</c> if the text was found and removed; otherwise <c>false</c>.</returns>
    bool RemoveText(IPcbText text);

    /// <summary>Adds a region to the component.</summary>
    void AddRegion(IPcbRegion region);

    /// <summary>Removes a region from the component.</summary>
    /// <returns><c>true</c> if the region was found and removed; otherwise <c>false</c>.</returns>
    bool RemoveRegion(IPcbRegion region);
}
