# Unity prototype build sheet — Version 0.1

**Status: PROPOSED / EXPERIMENTAL.** This is a build specification. It is not evidence that the scene or avatar has already been built.

## Goal

Create a minimal two-client VRChat experiment in which a participant avatar carries a soldering-iron visual, a shared PCB is visible to both clients, and a simple interaction signal can be observed and logged.

## Baseline toolchain

The prior design baseline was:
- Unity 2022.3 LTS;
- VRChat Avatars SDK and Worlds SDK versions compatible with that Unity release;
- Blender for optional model preparation;
- a humanoid test avatar;
- optional VRCFury for avatar configuration.

**Version caveat:** confirm current VRChat SDK compatibility and release notes before creating or upgrading the Unity project. Do not assume a historical SDK version remains the current recommendation.

## Suggested asset layout

```text
Assets/VirtualWorkshop/
├── Avatars/
├── Equipment/SolderingIron/
├── Tracking/NativeFaceTracking/
├── Tracking/VRCFaceTracking/
├── Workshop/PCB/
├── Worlds/TestScene/
└── Documentation/
```

## Avatar hierarchy concept

```text
VW_TestAvatar
└── Armature
    └── RightHand
        └── VW_ToolMount
            └── VW_SolderingIron
                └── ToolBody
                    ├── Grip
                    ├── ToolTip
                    ├── Trigger
                    └── StatusLight
```

Names are illustrative. Confirm actual humanoid rig paths and attachment offsets on the chosen avatar.

## Animator parameter candidates

| Parameter | Type | Intended role |
|---|---|---|
| VW_ToolTrigger | Float | Experimental control input |
| VW_ToolActive | Bool | Tool enabled visual state |
| VW_ToolHeatVisual | Float | Visual heat indicator |
| VW_ToolStatus | Int | Discrete status display |

These are proposed parameter names, not a guarantee that every proposed tracking source can drive them. Check platform parameter limits and synchronization rules.

## Tracking experiment

### Native tracking path

Investigate platform-native face tracking and supported parameter behaviors. A temporary mapping such as a jaw-open value to a tool trigger can prove that a parameter path works, but is not a suitable final human interface without usability testing.

### VRCFaceTracking path

Keep actual facial animation on its separately configured supported path. Verify the current VRCFaceTracking OSC and avatar parameter documentation. Avoid configuring two independent systems to compete for the same endpoint.

## World test scene

Create a scene named `VW_Soldering_Test` containing:
- a static PCB mock-up with identifiable pads;
- a workshop station;
- a simple world-side simulation/controller;
- debug display for interaction state;
- optional contact sender/receiver experiment at the tool tip.

Begin with contact detection only. Do not infer precise physics, heat transfer or reliable remote tool-tip tracking from a successful visual contact effect.

## Two-client acceptance tests

1. Tool is attached correctly on the local avatar.
2. A second client sees the tool attached to the remote avatar.
3. Proposed control animation behaves as expected on both clients.
4. Facial animation remains independent.
5. Tracking loss and recovery do not leave the tool stuck in an unsafe state.
6. Contact experiment produces interpretable results.
7. Late joiner receives coherent workpiece state.
8. Disconnect/ownership change has a defined and tested outcome.

Record client versions, SDK versions, hardware, network conditions, observed results and failures for every test.

## Exit criteria

The prototype is ready for the next iteration only when the tests above have recorded outcomes. A failed test is a valid result and should be documented rather than hidden.
