using System;

namespace DTOMaker.Runtime;

/// <summary>
/// Defines a contract for an entity that supports binary serialization.
/// </summary>
public interface IBinarySerializable
{
    /// <summary>
    /// Serializes the entity to a byte array.
    /// </summary>
    /// <returns>A read-only memory region containing the serialized data.</returns>
    ReadOnlyMemory<byte> Serialize();
}

/// <summary>
/// Defines a contract for an entity that supports binary deserialization.
/// </summary>
public interface IBinarySerializable<T> : IBinarySerializable
{
#if NET5_0_OR_GREATER
    /// <summary>
    /// Deserializes a value from the specified byte buffer.
    /// </summary>
    /// <param name="buffer">The byte buffer containing the serialized value.</param>
    /// <returns>The deserialized value.</returns>
    static abstract T DeserializeFrom(ReadOnlySpan<byte> buffer);
#else
    // todo implement a fallback for older .NET versions that do not support static abstract
    // members, by using an instance method or a factory pattern. This will allow for
    // deserialization without relying on static abstract members.
#endif
}

