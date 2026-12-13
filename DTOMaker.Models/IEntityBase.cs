using System;

namespace DTOMaker.Models;

/// <summary>
/// Represents an entity, a freezable type which is modifiable until frozen.
/// </summary>
public interface IEntityBase
{
    /// <summary>
    /// Returns true if the entity is frozen, otherwise false.
    /// </summary>
    bool IsFrozen();

    /// <summary>
    /// If not already frozen, recursively freezes the entity, making it immutable.
    /// </summary>
    void Freeze();

    /// <summary>
    /// Returns an unfrozen, shallow copy of the entity.
    /// </summary>
    IEntityBase ShallowCopy();
}

/// <summary>
/// Represents an entity which is writable, meaning it can be modified until frozen.
/// </summary>
public interface IEntityBase_Writable : IEntityBase { }
