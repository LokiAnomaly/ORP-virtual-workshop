# Local Unity prototype — implementation boundary

**Status: EXPERIMENTAL source scaffold.** The C# scripts are committed, but have not been compiled or run in Unity in this repository workflow.

## What is included

- `ToolStateController`: local tool presentation state.
- `ToolInputAdapter`: narrow input boundary for editor/test input.
- `ToolContactProbe`: local trigger-based contact experiment.
- `WorkshopPad`: simplified normalized exposure target.
- `WorkshopSessionController`: local event observer.
- `WorkshopDebugOverlay`: local debug display.

## What is deliberately not included

- VRChat SDK or Udon integration.
- Native Unified Expressions reading or parameter forwarding.
- VRCFaceTracking OSC integration.
- Avatar hierarchy automation or synchronized equipment implementation.
- Network ownership, authoritative multiplayer simulation or persistence.
- Physical thermal modeling or validated soldering assessment.

## First verification gate

Before adding platform integration:
1. Import the scripts into a clean compatible Unity project.
2. Confirm compilation without errors.
3. Create one pad collider and one tool-tip trigger collider.
4. Ensure Unity trigger prerequisites are met.
5. Call `ToolInputAdapter.SetInput(1f, true, 0.5f)` from a temporary test control.
6. Observe exposure increase and a single completion event.
7. Repeat with inactive tool and zero trigger; exposure must not increase.
8. Record Unity version, test scene and results.

Do not upgrade this source scaffold to IMPLEMENTED or VERIFIED in project claims until the test record exists.
