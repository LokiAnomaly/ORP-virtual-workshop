# Local Unity test record

Use this template when running the source scaffold. Do not fill in expected results as if they were observed.

## Run metadata

- Experiment ID:
- Date/time:
- Tester:
- Unity editor version:
- Operating system:
- Scene revision:
- Source commit:
- Hardware:

## Setup

- Tool collider type and dimensions:
- Pad collider type and dimensions:
- Rigidbody placement/configuration:
- ToolInputAdapter references:
- WorkshopDebugOverlay references:

## Procedure

1. Start with tool inactive and trigger at zero.
2. Confirm no pad exposure is accumulated.
3. Activate the tool with a non-zero trigger.
4. Hold contact with one pad until its exposure reaches the configured threshold.
5. Confirm the pad emits one completion event.
6. Deactivate the tool and repeat contact.
7. Test multiple pads and repeated entry/exit.

## Observations

- Expected:
- Observed:
- Console output:
- Unexpected behavior:
- Reproduction steps:

## Evidence

- Screenshots/video:
- Unity logs:
- Relevant source revision:

## Assessment

- Result: UNKNOWN / PASS UNDER CONDITIONS / FAIL
- Limitations:
- Confounders:
- Follow-up:
- Proposed status change (if any):
