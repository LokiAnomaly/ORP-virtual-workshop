# Evidence and implementation statuses

Use these labels consistently in documentation, issues and experiment reports.

| Status | Meaning | What it does not mean |
|---|---|---|
| **IMPLEMENTED** | The described component exists in the project source or build. | It is not necessarily tested or reliable. |
| **VERIFIED** | The described behavior passed a stated test under recorded conditions. | It is not a universal compatibility guarantee. |
| **EXPERIMENTAL** | A plausible approach is being investigated or has partial evidence. | It is not a settled capability. |
| **PROPOSED** | A design or intended feature has been described. | It does not exist as working functionality. |
| **UNKNOWN** | Available evidence is insufficient to make a determination. | It is not evidence of impossibility. |
| **DEGRADED** | A known limitation, failure or reduced operating condition exists. | It should not be hidden by an overall success label. |

## Rules

- Status applies to a specific claim or component, not automatically to the entire project.
- A status change should cite the test, source or decision that justifies it.
- Record environment and version constraints alongside VERIFIED claims.
- Preserve failed and contradictory observations.
- Do not infer IMPLEMENTED from a specification or VERIFIED from implementation alone.

## Initial repository baseline

At repository creation, the project is in concept/specification stage. The documents describe proposals and experiments. No Unity runtime feature is marked IMPLEMENTED or VERIFIED by this repository baseline.
