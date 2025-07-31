using System.Collections.Generic;

namespace EscapeLoopingMansion.Explorer;

/// <summary>
/// Something the player can do with a thing, which changes the world and the player in some way
/// </summary>
public class ObjectUsage(
    string name,
    string description,
    Dictionary<string, int> newKeys,
    string newRoom,
    bool win,
    bool front,
    string sound)
{
    /// <summary>
    /// A short name for this action, i.e. "push button"
    /// </summary>
    public string Name { get; private set; } = name;

    /// <summary>
    /// Description written to the player when this usage is used
    /// </summary>
    public string Description { get; private set; } = description;

    /// <summary>
    /// What effect this usage has on the game keys, may be empty
    /// </summary>
    public Dictionary<string, int> NewKeys { get; private set; } = newKeys;

    /// <summary>
    /// Where we end up after this usage,
    /// </summary>
    public string NewRoom { get; private set; } = newRoom;

    /// <summary>
    /// Do we win by doing this
    /// </summary>
    public bool Win { get; private set; } = win;

    /// <summary>
    /// Do we end up looking back
    /// </summary>
    public bool Front { get; private set; } = front;
    
    
    public string Sound {get; private set;} = sound;
}