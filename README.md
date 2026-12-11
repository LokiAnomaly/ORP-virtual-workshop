# ORP Δ — Virtual Workshop

<p align="center">
  <strong>ORP Δ / GROUNDED SYSTEMS</strong><br>
  <em>Applied systems. Shared interaction. Verifiable competence.</em>
</p>

**Virtual Workshop** is a research and prototyping project exploring multiplayer practical-skills training through synchronized avatars, tracked equipment, shared simulation and human instruction.

It is organized under the ORP Δ engineering framework. The framework governs how claims, experiments, implementation status and evidence are recorded; it is not a claim that the prototype is already implemented or validated.

> The workshop is virtual. The interaction is shared. The instruction is human. The competence must be real.

## Project status

**Stage:** Concept and prototype specification  
**Implementation status:** No working Unity implementation is claimed by this repository yet.

| Area | Status | Meaning |
|---|---|---|
| Product concept | PROPOSED | Scope and intended use are described |
| Avatar-synchronized equipment | EXPERIMENTAL | Feasibility requires prototype testing |
| VRChat tracking integration | EXPERIMENTAL | Platform behavior and constraints must be verified |
| Shared workpiece simulation | PROPOSED | Architecture and authority model remain to be implemented |
| Training assessment | PROPOSED | Validity requires comparison with real-world performance |

See [evidence statuses](docs/STATUS.md) before interpreting project claims.

## Why this project exists

Practical training is often limited by access to equipment, instructors, facilities, schedules and geographic location. Social VR already provides multiplayer presence and increasingly capable hand, body and face tracking. Virtual Workshop investigates whether those existing capabilities can be assembled into useful, instrumented training environments without rebuilding every subsystem from scratch.

The initial example is an electronics workshop: a learner handles a virtual soldering iron, works on a shared PCB, receives instructor feedback and practises a task whose outcomes can be inspected and compared with physical exercises.

## Architectural direction

1. **Avatar as participant interface.** Equipment can be attached to the participant's avatar rig and follow synchronized avatar motion where platform behavior permits.
2. **World as shared workspace.** Workpieces, task state, contact interpretation and simulation consequences belong to the shared environment or its explicitly defined authority.
3. **Tracking as input, not proof.** Tracking values can drive interaction and presentation, but their fidelity, latency and synchronization must be measured.
4. **Human instruction first.** Instructors demonstrate, observe, guide and evaluate. AI may later assist with translation or documentation, but is not a prerequisite.
5. **Real competence requires real validation.** A successful virtual task is not automatically proof of physical-world competence.

## Initial prototype target

A small multiplayer PCB soldering exercise:

- One compatible test avatar with a tool mount and soldering-iron visual.
- A virtual PCB with identifiable pads and task state.
- A simple contact/interaction experiment.
- Two-client observation of local and remote behavior.
- Instructor observation and feedback.
- Logging of test conditions, limitations and failures.
- A later comparison against a physical PCB exercise.

The detailed build specification is in [the Unity prototype guide](docs/prototype/UNITY-BUILD-SHEET.md).

## Repository map

- [ORP Δ framework](ORP-DELTA.md) — governance and evidence principles.
- [Project vision](docs/vision/PROJECT-VISION.md) — problem, users and intended outcomes.
- [Architecture](docs/architecture/OVERVIEW.md) — system boundaries and responsibilities.
- [Tracking experiments](docs/tracking/README.md) — tracking paths and open questions.
- [Simulation](docs/simulation/README.md) — workpiece state and authority.
- [Prototype build sheet](docs/prototype/UNITY-BUILD-SHEET.md) — initial Unity experiment.
- [Testing plan](docs/testing/TEST-PLAN.md) — verification approach.
- [Evidence statuses](docs/STATUS.md) — how claims are classified.
- [Contributing](CONTRIBUTING.md) — how to submit changes and experiments.

## Current constraints

This project is not affiliated with or endorsed by VRChat, its platform operators, hardware vendors or training institutions. Platform APIs and SDK behavior may change. Compatibility claims must name the tested SDK, client, hardware and test conditions.

The repository currently contains documentation and specifications. It does not contain a finished Unity project, a production-ready simulator, certified training content or validated assessment instruments.

## ORP Δ

**Grounding > Mirroring**  
**Recoverability > Completion**  
**Provenance Preservation > Coherent Storytelling**  
**Governance > Persona**  
**Stability > Recursion**

Without testing against reality, a system can produce an astronomical quantity of internally coherent nonsense.
