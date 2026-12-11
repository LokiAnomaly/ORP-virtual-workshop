# Architecture decision records

This file records decisions and unresolved choices. New decisions should include context, options, rationale, consequences and status.

## ADR-001 — Separate avatar presentation from workpiece authority

**Status:** ACCEPTED as an architectural boundary.

**Context:** A synchronized avatar can present a tool in a participant's hand, but rendered pose alone does not establish authoritative contact or workpiece consequences.

**Decision:** Treat avatar/tool presentation and shared workpiece simulation as separate logical responsibilities.

**Consequences:** The world/simulation layer must define how contact is detected, validated and replicated. Visual synchronization is not accepted as proof of physical interaction.

## ADR-002 — Start with a local Unity interaction experiment

**Status:** ACCEPTED for prototype sequencing.

**Context:** Platform networking and tracking integration introduce additional variables before basic interaction behavior is understood.

**Decision:** First test local tool state, trigger contact and pad exposure in plain Unity scripts.

**Consequences:** The current scripts are not VRChat networking code. A later adapter must be designed and tested against the actual platform APIs and constraints.

## ADR-003 — Do not treat normalized exposure as temperature

**Status:** ACCEPTED.

**Context:** The first pad model is intended only to test event flow and completion.

**Decision:** Use normalized exposure units and explicitly label the model as non-physical.

**Consequences:** No thermal realism or soldering skill validity is implied. A physically meaningful model requires separate measurements and validation.
