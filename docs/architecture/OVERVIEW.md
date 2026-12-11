# Architecture overview

**Status: PROPOSED.** This document describes intended boundaries, not a deployed system.

## Logical components

1. **Participant avatar**
   - Represents the participant in the shared environment.
   - Carries avatar-attached tool visuals and interaction anchors.
   - Uses platform-supported tracking and synchronization.

2. **Tracking inputs**
   - Hand, body and (where supported) face tracking.
   - Optional external sensors or instrumented tool inputs.
   - Each input must have a documented source, mapping and failure behavior.

3. **Shared workshop world**
   - Contains workpieces, stations, task instructions and instructor tools.
   - Interprets interactions and maintains shared task state.

4. **Simulation layer**
   - Models task-specific consequences such as contact, heat and workpiece state.
   - Has an explicit authority model and synchronization policy.

5. **Instruction and evaluation**
   - Supports demonstrations, observation, annotation, feedback and review.
   - Does not equate simulated scores with certified competence.

6. **Persistence and recovery**
   - Stores only necessary session/task information.
   - Defines how late join, disconnect and recovery affect state.

## Key boundary

Avatar/tool presentation is not the same as authoritative simulation. A remote avatar may visibly hold a tool while the world-side simulation independently determines whether the tool contacted a workpiece and what consequence followed.

## Initial authority hypothesis

For a first prototype, keep the workpiece state under a single clearly identified world-side authority where platform constraints allow. Test ownership changes, late join, disconnect and conflicting interaction. Do not assume VRChat provides a deterministic dedicated simulation server.

## Open architecture questions

- Which tracking signals are available to local and remote clients?
- What fidelity is retained across distance and network conditions?
- How should tool contact be detected and validated?
- What state must be synchronized versus locally interpolated?
- How are authority transfer and recovery handled?
- What data is retained, and for how long?
