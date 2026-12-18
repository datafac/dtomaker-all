![Icon](GreenPrinterIcon256.jpg)

*Warning: This repo is the main development branch for V3 of DTOMaker, which is still in pre-release, so use at your own risk.*

# DTOMaker (V3)

[![Build-Deploy](https://github.com/datafac/dtomaker-all/actions/workflows/dotnet.yml/badge.svg)](https://github.com/datafac/dtomaker-all/actions/workflows/dotnet.yml)
![NuGet Version](https://img.shields.io/nuget/v/DTOMaker.Models)
![NuGet Downloads](https://img.shields.io/nuget/dt/DTOMaker.Models)
![GitHub License](https://img.shields.io/github/license/Datafac/dtomaker-all)
![GitHub Sponsors](https://img.shields.io/github/sponsors/psiman62)
![GitHub Repo stars](https://img.shields.io/github/stars/datafac/dtomaker-all)

*Note: V3 has many breaking changes over V2. Refer to Upgrading from V2 for more details. 
V2 remains supported for the foreseeable future, and can be found at https://github.com/datafac/dtomaker-v2.*

This repo contains model-driven compile-time source generators for quickly creating 
and maintaining polymorphic, immutable DTOs (Data Transport Objects) supporting various
serialization protocols.

The objective of these generators is to improve developer productivity, saving time and 
reducing errors incurred maintaining boilerplate DTO code, by allowing developers to focus
on the more interesting data model design, rather than on coding the implementations.

## Features

### Model evolution
- Backward-compatible. New properties can be added to models without breaking backward 
  compatibility. Older versions of the DTOs will simply ignore new properties.
- Future-safe. Members and entities can be 'reserved' for future use.
- Refactor-safe. Model entity and member names can be renamed without affecting serialization.

### Immutability/Freezability
- Newly created instances are mutable until frozen. Once frozen, instances become immutable 
and can be safely shared across threads without locking.

### Polymorphism
- Model types (entities) are defined as interfaces that can inherit from another entity, allowing
  you to create serializable polymorphic entity hierarchies.

### Incremental serialization
- When serializing an object graph, only the entities in the graph that have changed need 
  to be re-serialized. This can significantly improve performance when working with large 
  or deep object graphs. All generated DTOs support this at the member level using the IPackable 
  interface. Only strings, binary (Octets) and entities are packable.

### Common interfaces
- Models are defined as C# interfaces and each generator implements these directly. As each 
  implementation has constructors accepting these interfaces, different implementations can 
  be used interchangeably, allowing easy conversion between different serialization formats.

### Generic member types
- You can define generic models i.e. models with generic member types. This can be useful 
  for implementing generic patterns in your models, such as specialized collections, that 
  can be handled generically. There are limitations however.

### Built-in types
- Most .NET primitive types are supported out of the box, including integers, floats, strings, 
  Guid, etc. Raw byte arrays are supported using the built-in Octets type. Other common types 
  such as DateTime, DateTimeOffset, TimeSpan are supported by built-in converters. All value 
  types can be nullable. All reference types always optional (not required).

### Built-in converters
- Common types such as: DateTime, TimeSpan, BitArray and many others
- System.Numerics: Complex, Vector2, vector3, etc.
- NodaTime
- UOM

### Custom member types
- User-defined value types can be supported via user-defined converters 
  to built-in types. For example, a custom type representing a 3D point could be converted 
  to and from a built-in type such as a tuple of three floats.

### Collections
- TBD

### Serialization protocols
- The following serialization protocols are supported via separate source generators and 
  runtime libraries. You can choose which ones to use by referencing the appropriate source 
  generator and runtime library in your project.
  - JSON (System.Text.Json)
  - MessagePack 4.x
  - MemBlox2

## Example

```C#
using DTOMaker.Models;
namespace MyModels;
[Entity(1)] public interface INode : IEntityBase
{
    [Member(1)] String Key { get; set; } 
}
[Entity(2)] public interface IStringNode : INode
{
    [Member(1)] String Value { get; set; } 
}
[Entity(3)] public interface INumberNode : INode
{
    [Member(1)] Int64 Value  { get; set; } 
}
[Entity(4)] public interface ITree : IEntityBase
{
    [Member(1)] ITree? Left  { get; set; }
    [Member(2)] ITree? Right { get; set; }
    [Member(3)] INode? Node  { get; set; }
}
```

## Workflow
```mermaid
flowchart TB
    defmodel(Define models e.g. IMyDTO.cs)
    refmodel(Reference DTOMaker.Models)
    choose(Choose serialization protocol e.g. JsonSystemText)
    refruntime(Reference runtime e.g. DTOMaker.Runtime.JsonSystemText)
    refsrcgen(Reference source generator e.g. DTOMaker.SrcGen.JsonSystemText)
    bld(Build/Run)
    refmodel-->defmodel
    defmodel-->choose
    choose-->refruntime
    choose-->refsrcgen
    refruntime-->bld
    refsrcgen-->bld
```

## Open Source Declaration

This is an open source project. This means that you are free to use the source code
and released binaries within the terms of the license. Use of such constitutes agreement
to the license terms.

This project is maintained by unpaid developers who enjoy doing this. Please remember that 
developers are ordinary people, probably much like you, that have families, homes, vehicles 
and other everyday expenses.

If you find this project useful in any way, including generating revenue for your
organisation, we ask that you consider sponsoring this project financially. We leave
it up to you to decide how much. Any amount is appreciated.

You can [contribute via GitHub Sponsors](https://github.com/sponsors/Psiman62).

## Upgrading from V2
### What's new in V3
- Incremental serialization: When serializing an object graph, only the parts of the graph 
  that have changed since the last serialization need to be re-serialized. This can significantly 
  improve performance when working with large object graphs where only a small portion of 
  the data changes between serializations. All DTOs implement incremental serialization via 
  the IPackable interface.
- support for generic types: you can now define generic models i.e. models with generic 
  member types. This can be useful for implementing generic patterns in your models, such as specialized
  collections, that can be handled generically. There are limitations however.
- MemBlox2: a new serialization format that is incredibly fast.
- MessagePack 4.x
### What's not in V3
- support for Json.NET (NewtonSoft)
- MemBlocks (V1).

## Coming later
- more collection types
- reference type converters
- generators for records and plain classes
- MessagePack 3.x generator
- Orleans generators
- Protobuf.Net generators
- model.json generation
- command-line alternative
- logical value equality

# License
This project is licensed under the Apache-2.0 License - see the [LICENSE](LICENSE) file for details.

## Miscellaneous
- This readme was last updated 9th June 2026.
