# Development roadmap

This roadmap is staged to reduce unknowns. Completion of a stage requires recorded acceptance evidence, not merely code being present.

## Stage 0 — Project foundation

**Status: IMPLEMENTED (documentation baseline)**

- [x] Establish ORP Δ project governance.
- [x] Define product vision and system boundaries.
- [x] Define evidence statuses and contribution rules.
- [x] Add vector identity assets and style guide.
- [x] Commit a local Unity source scaffold.

## Stage 1 — Local Unity interaction proof

**Status: PROPOSED / source scaffold EXPERIMENTAL**

- [ ] Import scripts into a clean compatible Unity project.
- [ ] Resolve all compiler errors and warnings.
- [ ] Build one tool-tip trigger and one PCB pad.
- [ ] Verify active/inactive tool behavior.
- [ ] Verify normalized exposure and single completion event.
- [ ] Record test environment and results.

**Exit gate:** a reproducible local test record, including failures and limitations.

## Stage 2 — Avatar equipment presentation

**Status: EXPERIMENTAL**

- [ ] Select a compatible humanoid test avatar.
- [ ] Create and calibrate a hand-mounted tool anchor.
- [ ] Verify local attachment and animation.
- [ ] Verify remote presentation with a second client.
- [ ] Test respawn, avatar swap and tracking loss.

**Exit gate:** remote and local behavior documented under named client and SDK versions.

## Stage 3 — Tracking input experiments

**Status: EXPERIMENTAL**

- [ ] Verify the supported native face-tracking parameter path.
- [ ] Verify independent facial animation path.
- [ ] Check for endpoint/parameter collisions.
- [ ] Measure local and remote behavior.
- [ ] Document parameter limits, update behavior and failure recovery.

**Exit gate:** reproducible evidence for each input mapping. No generic sensor-bus assumption.

## Stage 4 — Shared workpiece interaction

**Status: PROPOSED**

- [ ] Compare contact receivers with avatar-bone-based approaches.
- [ ] Define a single authority for each workpiece state.
- [ ] Test contact false positives and missed contacts.
- [ ] Test late join, disconnect and authority change.
- [ ] Add state reconstruction and recovery behavior.

**Exit gate:** consistent multi-client workpiece state under recorded failure conditions.

## Stage 5 — Instructor workflow

**Status: PROPOSED**

- [ ] Instructor demonstration mode.
- [ ] Learner observation and annotation.
- [ ] Task instructions and progress review.
- [ ] Session event log with provenance.
- [ ] Accessibility and multilingual workflow review.

## Stage 6 — Physical transfer evaluation

**Status: PROPOSED**

- [ ] Define a bounded physical electronics task.
- [ ] Establish a physical performance baseline.
- [ ] Design a fair virtual-versus-physical comparison.
- [ ] Record instructor observations and limitations.
- [ ] Avoid claims of certification or transfer beyond the evidence.

## Release principle

A stage can be delayed or redesigned when evidence contradicts the hypothesis. A failed experiment is a useful result; it is not a reason to relabel an unverified feature as complete.
