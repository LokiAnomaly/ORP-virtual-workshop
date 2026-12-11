# System boundaries

**Status: PROPOSED.** This diagram shows intended responsibility boundaries, not a deployed network topology.

```mermaid
flowchart LR
    H[Human participant]
    T[Tracking sources]
    A[Avatar rig and animation]
    E[Avatar-attached equipment]
    W[Shared workshop world]
    C[Contact interpretation]
    S[Workpiece simulation]
    I[Instructor and evaluation]
    P[Session records]

    H --> T
    T --> A
    A --> E
    E -. visual pose is not authority .-> C
    W --> C
    C --> S
    S --> W
    W --> I
    S --> P
    I --> P
```

## Boundary rules

- Tracking sources provide measurements or estimates. Their availability and fidelity must be tested.
- Avatar animation presents participant motion and attached equipment.
- The world interprets interaction and owns the shared task context.
- Simulation applies task-specific rules to workpiece state.
- Instructor evaluation remains distinct from automatic task-state transitions.
- Session records preserve relevant provenance, version and test conditions.

The dashed relationship is intentional: an avatar's rendered tool pose may inform an interaction experiment, but it does not by itself prove valid contact or grant authority to change shared workpiece state.
