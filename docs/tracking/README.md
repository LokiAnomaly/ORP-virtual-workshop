# Tracking and avatar synchronization

**Status: EXPERIMENTAL.** The project intends to reuse existing social-VR tracking and avatar synchronization rather than assume custom tracking infrastructure is required.

## Hypothesis

Avatar-attached equipment may be synchronized as part of the participant's avatar presentation. If the tool is parented to a suitable hand/rig anchor, its visual pose can follow the avatar's synchronized motion.

This does not automatically provide precise tool-tip pose, physical contact, sensor telemetry or authoritative simulation.

## Separate tracking paths

The prototype specification considers two distinct paths:

1. **Platform-native face tracking:** investigate whether selected Unified Expressions values and supported parameter behaviors can drive non-facial equipment animation.
2. **VRCFaceTracking:** investigate its supported OSC/avatar-parameter path for facial expression animation.

These paths must be configured and tested so that two systems do not unintentionally write conflicting data to the same endpoint or parameter.

## Questions to verify

- Which values are available to the local avatar and remote observers?
- What values are synchronized, transformed or filtered?
- How do distance, network conditions and avatar performance affect fidelity?
- Can equipment controls be mapped without impairing facial expression?
- What happens when tracking is unavailable, lost or reinitialized?
- Are avatar parameter limits and platform restrictions respected?

## Safety against overclaiming

Do not treat face tracking as a general-purpose arbitrary sensor bus. Do not assume every remote viewer receives raw sensor data or identical high-frequency values. Record exact SDK/client versions and measured behavior.

See [the prototype build sheet](../prototype/UNITY-BUILD-SHEET.md) and [test plan](../testing/TEST-PLAN.md).
