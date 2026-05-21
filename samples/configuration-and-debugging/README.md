# Configuration and Debugging

This section contains configuration, logging, and visual debugging utilities used in *Arcane Acres* to support maintainable application setup and development workflows.

These systems help centralize runtime settings, provide safe fallback behavior, and make development issues easier to diagnose.

## Goals

- Centralize application and game configuration
- Provide safe default settings when config loading fails
- Support structured JSON-based configuration
- Improve debugging visibility during development
- Keep logging and diagnostic tools reusable across systems

## Included Files

### `AppConfig.cs`

Defines application-level configuration settings for shared systems such as:
- logging
- font configuration
- debug mode

### `GameConfig.cs`

Defines game-level configuration settings such as:
- graphics
- audio
- gameplay preferences
- UI settings
- accessibility options
- performance settings
- player customization defaults

### `ConfigManager.cs`

Handles loading, saving, and fallback behavior for configuration files.

This includes:
- JSON deserialization
- default configuration fallback
- file IO error handling
- parsing error handling
- debug logging during development builds

### `Logger.cs`

Provides a lightweight file-based logging system with:
- error logs
- warning logs
- debug logs
- timestamped entries
- basic log rotation
- thread-safe file writes

### `DebugUtility.cs`

Provides visual debugging helpers for rendering development, including:
- debug rectangles
- debug crosshairs
- boundary visualization
- collision/debug positioning support

## Design Notes

The configuration system was designed to separate runtime settings from hardcoded application behavior wherever practical.

This approach improves:
- maintainability
- iteration speed
- debugging workflows
- resilience when configuration files are missing or invalid

The logging system supports development diagnostics while keeping logging behavior centralized and reusable.

The visual debugging utilities prioritize simplicity and readability for development use. A future optimization could reuse a shared 1x1 pixel texture instead of allocating one per draw call.

## Future Expansion

Potential future improvements include:
- configurable logging levels from external settings
- stronger validation for configuration files
- schema-based config checking
- expanded visual debugging tools
- reusable debug overlays
- centralized diagnostic toggles