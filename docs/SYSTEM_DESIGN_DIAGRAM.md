# NexusAdventure — System Design Diagram

```mermaid
stateDiagram-v2
    [*] --> Exploring
    Exploring --> Exploring: Collect(id) / ReachCheckpoint(id) / Fall()
    Exploring --> GateUnlocked: Collected >= Goal
    GateUnlocked --> Complete: Finish()
    Complete --> [*]
```
