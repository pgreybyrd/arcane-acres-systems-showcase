# Resource Management

This section contains a lightweight resource management system used in *Arcane Acres* to centralize texture loading, caching, unloading, and cleanup responsibilities.

## Goals

- Prevent redundant texture loads
- Reduce unnecessary disk access
- Centralize resource lifecycle management
- Simplify asset retrieval across gameplay systems
- Support scalable content-heavy environments

## Included Files

### IResourceManager.cs

Defines the contract for loading and unloading graphical resources.

### ResourceManager.cs

Handles:

- Texture caching
- Lazy loading
- Explicit unloading/disposal
- Resource cleanup through the IDisposable pattern
- Debug logging during development builds

## Design Notes

Textures are cached using a dictionary keyed by resource path to avoid duplicate loads during gameplay.

The implementation prioritizes simplicity, readability, and maintainability while still supporting:

- reusable systems architecture
- memory-conscious resource handling
- modular rendering workflows

Debug logging is conditionally compiled using #if DEBUG blocks to avoid unnecessary logging overhead in release builds.

## Future Expansion

- asynchronous asset loading
- reference counting
- background streaming
- support for additional asset types beyond textures