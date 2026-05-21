# Rendering Architecture

This section contains a modular map rendering system used in *Arcane Acres* to separate rendering responsibilities across different layer types and improve rendering performance.

The rendering pipeline was designed to support scalable map rendering workflows while keeping rendering logic organized, extensible, and maintainable.

## Goals

- Separate rendering responsibilities by layer type
- Improve rendering performance through cached static layers
- Support scalable map rendering workflows
- Reduce redundant rendering operations
- Keep rendering systems modular and extensible

## Included Files

### `ILayerRenderer.cs`

Defines the rendering contract used by all map layer renderers.

This abstraction allows different rendering strategies to share a consistent rendering pipeline while maintaining separate internal implementations.

### `MapRenderer.cs`

Coordinates map rendering by:
- delegating layers to the appropriate renderer
- managing tile texture mappings
- coordinating rendering flow
- separating static and dynamic rendering behavior

The renderer selection process is interface-driven to keep layer rendering modular and extensible.

### `StaticLayerRenderer.cs`

Handles rendering for non-changing map layers such as:
- terrain
- background layers
- static environmental objects

Static layers are rendered to cached render targets to reduce unnecessary per-frame tile rendering and improve runtime performance.

The implementation also includes:
- cache validation and recreation
- camera-aware rendering
- texture lookup optimization
- debug visualization tooling for cached render targets

## Design Notes

The rendering architecture separates orchestration logic from individual rendering implementations.

This approach improves:
- maintainability
- extensibility
- rendering performance
- debugging workflows

Layer rendering responsibilities are delegated through interfaces, allowing additional renderer types to be added without restructuring the overall rendering pipeline.

Static layer caching was implemented to reduce repeated rendering work for layers that do not frequently change during gameplay.

Debug-only rendering diagnostics are conditionally compiled using `#if DEBUG` blocks to avoid unnecessary overhead in release builds.

## Future Expansion

Potential future improvements include:
- dynamic region streaming
- render culling optimizations
- additional specialized renderer types
- asynchronous asset preparation
- expanded rendering diagnostics and profiling tools