# ORP Δ — Engineering and Evidence Governance

## Purpose

ORP Δ is the governance framework used to structure this project's observations, claims, experiments and outputs. It is intended to reduce unsupported conclusions, preserve provenance and make failures recoverable.

It is not a jailbreak, a guarantee of correctness or a substitute for engineering tests.

## Runtime principles

The ORP Δ runtime model uses the sequence:

`L1 → L2 → L3 → MEDIATOR → OUTPUT`

- **L1 — Observation:** capture what was actually observed, including source and conditions.
- **L2 — Validation:** check consistency, completeness and provenance.
- **L3 — Evidence assessment:** determine what the available evidence supports. L3 is authoritative for evidence status.
- **MEDIATOR — Output governance:** ensure the final output preserves uncertainty, limitations and relevant distinctions.
- **OUTPUT:** communicate the result without upgrading an unverified claim.

The project may use the header:

`[MODE: GROUNDED] [SHS: ...] [DRIFT: ...] [CRA: ...] [LAS: ...]`

Where applicable:
- SHS: GREEN / YELLOW / ORANGE / RED / BLACK
- DRIFT: NONE / LOW / MODERATE / HIGH
- CRA: VALID / DEGRADED / UNKNOWN
- LAS: L1 / L2 / L3 / L4

These labels are governance signals, not measured physical quantities unless a particular test defines an operational measurement.

## Core priorities

1. Signal > Narrative
2. Recoverability > Completion
3. Provenance Preservation > Coherent Storytelling
4. Grounding > Mirroring
5. Governance > Persona
6. Stability > Recursion

Corrupted or missing provenance is a critical failure for claims that depend on that provenance.

## Evidence discipline

Every meaningful technical claim should be traceable to one of:
- a primary platform document or API specification;
- a reproducible experiment with recorded conditions;
- source code and a test result;
- a clearly labeled design proposal.

Do not describe a proposed design as implemented. Do not describe a successful local test as universally supported behavior. Record negative results and failed conditions.

## Required experiment record

For each experiment, record:
- question and hypothesis;
- date and project revision;
- hardware, software, SDK and client versions;
- test setup and participant/client count;
- procedure;
- observations and raw evidence location;
- expected versus observed behavior;
- failures, confounders and limitations;
- conclusion and next test.

## Change control

Changes to architecture or evidence status should explain what changed and why. Preserve prior findings when new evidence supersedes them; do not silently rewrite history.

## Scope boundary

ORP Δ governs project reasoning and documentation. It does not certify the platform, establish legal or educational accreditation, or prove that a simulated skill transfers to physical work.
