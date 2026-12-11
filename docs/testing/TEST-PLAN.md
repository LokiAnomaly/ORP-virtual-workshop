# Test plan

**Status: PROPOSED.** No test results are implied by this plan.

## Test record template

For every run record:
- experiment ID and date;
- Unity, SDK and VRChat client versions;
- headset, trackers and tracking software versions;
- avatar and world revision;
- client count and roles;
- network conditions;
- exact procedure;
- expected behavior;
- observed behavior;
- screenshots, logs or video references;
- failures, anomalies and confounders;
- conclusion and next action.

## Test groups

### A. Avatar equipment presentation
- Local attachment alignment.
- Remote visibility.
- Hand pose changes and IK behavior.
- Avatar changes and respawn.
- Tracking loss and recovery.

### B. Tracking/control path
- Input availability.
- Mapping range and update behavior.
- Local versus remote observation.
- Facial animation independence.
- Parameter limits and collisions.

### C. Workpiece interaction
- Contact detection at intended locations.
- False positives and missed contacts.
- Behavior under movement and network delay.
- Late join and state reconstruction.

### D. Session recovery
- Client disconnect.
- Authority/ownership change.
- Rejoin after state changes.
- Inconsistent state detection and recovery.

### E. Learning and transfer
Only after the technical prototype is stable:
- define a task-specific physical baseline;
- define observable performance measures;
- compare virtual practice with physical exercises;
- record instructor assessment and limitations;
- avoid claiming transfer from engagement or completion alone.

## Verification rule

A result is VERIFIED only for the recorded setup and conditions. Replication across additional hardware, clients and network conditions is required before making broader compatibility claims.
