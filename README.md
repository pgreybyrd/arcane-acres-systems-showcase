# Arcane Acres Systems Showcase

Selected C# game engine systems and architecture samples from my independent farming and magic RPG.

Arcane Acres is an in-progress solo-developed game built around magical tile interaction, data-driven content, and modular software architecture. This repository does not contain the full game; instead, it is a curated public showcase of selected systems and architecture patterns.

Every system shown here was designed and implemented as part of a custom game engine built on MonoGame.

## Engineering Highlights

- Modular C# architecture
- MonoGame rendering systems
- Data-driven design using JSON
- Resource management and caching
- Configuration and debugging infrastructure
- Extensible game systems designed for future mod support

## Included Samples

### Data-Driven Content
Examples of spell and tile configuration stored outside core code, allowing content to be expanded through structured data rather than hardcoded logic.

### Rendering Architecture
Layer rendering separated through interfaces and specialized renderer classes for static and dynamic map content.

### Resource Management
Texture loading, caching, unloading, disposal, and basic concurrency-aware resource access patterns.

### Configuration and Debugging
Centralized app/game configuration loading, default fallback behavior, debug utilities, and file-based logging with rotation.

## Project Goals

- Build a fully data-driven RPG engine.
- Separate gameplay content from engine code through JSON configuration.
- Design reusable systems supporting long-term expansion.
- Prioritize maintainability and mod-friendly architecture.

## Why I Built It This Way

Honestly, I just really wanted to make a magical world where pretty much everything mattered.

I love games where you can experiment, combine systems, and interact with the world in creative ways instead of just walking through pretty scenery. I wanted Arcane Acres to feel like a place where every object exists for a reason: plants become potion ingredients, wood becomes wands, every tile reacts to spells, and players can even create their own spells!

A lot of the joy for me is in making the world feel alive and interconnected instead of decorative. I want players to experiment constantly and slowly realize how many systems can interact with each other in unexpected ways. The architecture is intentionally designed to support future expansion and mod-friendly content creation, allowing the world to grow well beyond the original implementation.

Also... it turns out that trying to create a cozy magical open-world game where everything interacts with everything else is an excellent way to accidentally disappear into endless engineering rabbit holes. Thankfully, I absolutely love that stuff!

## Note

This repository contains selected samples only. The full game source, art, lore, and gameplay implementation remain private.

Arcane Acres is an entirely solo project, and this showcase is just a small peek into the systems and architecture behind it.
