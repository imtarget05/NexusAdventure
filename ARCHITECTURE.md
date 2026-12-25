# NexusAdventure — Architecture

## Overview
**NexusAdventure (Crystal Causeway)** is an original 3D action-adventure obstacle expedition built with Unity `6000.3.10f1`, C#, `ScriptableObject` configuration, procedural geometry, and an automated pure-C# core rules layer. Architecturally inspired by [Unity Open Project 1](https://github.com/UnityTechnologies/open-project-1) without copying assets, characters, levels, or legacy packages.

## System Design Diagram
```mermaid
flowchart LR
    INPUT["Input System (WASD, Space, R)"] --> CTRL["Player Controller (CharacterController)"]
    SO["LevelConfig (ScriptableObject)"] --> GEN["Procedural Course Generator"]
    CTRL --> CORE["ExpeditionState (Pure C# Core)"]
    GEN --> HAZARDS["Moving Hazards & Checkpoints"]
    HAZARDS --> CORE
    CORE --> HUD["Runtime HUD & Gate Unlock"]
    CORE --> SAVE["Checkpoint Respawn State"]
```
