# Unity prototype source scaffold

**Status: EXPERIMENTAL source scaffold.** This folder contains starter C# scripts and setup notes, not a complete Unity project or a VRChat-ready package.

## Target environment

Use a Unity 2022.3 LTS project only after confirming the currently supported VRChat SDK compatibility. Install the Avatars SDK and Worlds SDK through the official VRChat Creator Companion workflow. Do not copy SDK binaries into this repository.

## Import

1. Create a clean Unity project with the compatible Unity editor version.
2. Copy `Assets/VirtualWorkshop` into the project's `Assets` folder.
3. Allow Unity to compile.
4. Create a test scene and add the components as described below.
5. Run locally in the Unity editor first. VRChat-specific integration is a separate stage.

## Suggested scene layout

```text
VW_Soldering_Test
├── WorkshopRoot
│   ├── SessionController
│   ├── DebugOverlay
│   └── PCB
│       ├── Pad_A
│       ├── Pad_B
│       └── Pad_C
├── ToolTest
│   ├── ToolStateController
│   └── ToolTip
└── TestCamera
```

## Component setup

- Add `WorkshopSessionController` to SessionController.
- Add `WorkshopPad` to each pad collider object. Give each a unique Pad ID.
- Add `ToolStateController` to the tool root.
- Add `ToolContactProbe` to the tool-tip object. Configure a trigger collider and a Rigidbody on the moving tool hierarchy as required by Unity trigger rules.
- Add `ToolInputAdapter` to the tool root and reference the state controller.
- Add `WorkshopDebugOverlay` to an active scene object and reference the session and tool components.

The first version uses local Unity trigger callbacks and local state only. It does not implement Udon networking, VRChat parameter synchronization, remote avatar tracking, authoritative multiplayer simulation, thermal physics or persistence.

## Prototype sequence

1. Confirm scripts compile in a clean Unity project.
2. Build one pad and one tool-tip trigger.
3. Confirm local exposure accumulation and completion event.
4. Add multiple pads and debug output.
5. Replace the local input adapter with a platform-specific adapter only after documenting the supported input contract.
6. Design a separate Udon/world networking layer after the local behavior is understood.
