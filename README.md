# ORP Δ — Virtual Workshop

<p align="center"><strong>PROJECT WEBSITE SOURCE</strong> · <a href="index.html">Open landing-page source</a> · GitHub Pages deployment pending configuration

<p align="center">
  <img src="assets/Sigil.svg" alt="ORP Δ Entropia Sigil" width="180">
</p>

<p align="center">
  <strong>MODE: GROUNDED</strong><br>
  <em>Applied systems. Shared interaction. Verifiable competence.</em>
</p>

**Virtual Workshop** is a research and prototyping project exploring multiplayer practical-skills training through synchronized avatars, tracked equipment, shared simulation and human instruction.

It is organized under the ORP Δ engineering framework. The framework governs how claims, experiments, implementation status and evidence are recorded; it is not a claim that the prototype is already implemented or validated.

> The workshop is virtual. The interaction is shared. The instruction is human. The competence must be real.

## Project status

**Stage:** Prototype foundation  
**Implementation status:** A local Unity C# source scaffold is committed, but it has not yet been compiled or run in Unity. No working VRChat integration or multiplayer simulation is claimed.

| Area | Status | Meaning |
|---|---|---|
| Product concept | PROPOSED | Scope and intended use are described |
| Avatar-synchronized equipment | EXPERIMENTAL | Feasibility requires platform testing |
| VRChat tracking integration | EXPERIMENTAL | Platform behavior and constraints must be verified |
| Local tool/contact source scaffold | EXPERIMENTAL | Code committed; Unity compilation and runtime tests pending |
| Shared multiplayer simulation | PROPOSED | Network authority and replication remain to be implemented |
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

A small electronics exercise progressing toward multiplayer PCB soldering:

- One compatible test avatar with a tool mount and soldering-iron visual.
- A local Unity test scene with a tool-tip trigger and simple PCB pads.
- Two-client observation of local and remote behavior in a later VRChat integration stage.
- Instructor observation and feedback.
- Logging of test conditions, limitations and failures.
- A later comparison against a physical PCB exercise.

The [Unity build sheet](docs/prototype/UNITY-BUILD-SHEET.md) describes the platform experiment. The [local Unity prototype guide](docs/prototype/LOCAL-UNITY-PROTOTYPE.md) describes the committed source scaffold and its limits.

## Repository map

- [ORP Δ framework](ORP-DELTA.md) — governance and evidence principles.
- [Project vision](docs/vision/PROJECT-VISION.md) — problem, users and intended outcomes.
- [Architecture overview](docs/architecture/OVERVIEW.md) — system boundaries and responsibilities.
- [System boundary diagram](docs/architecture/SYSTEM-BOUNDARIES.md) — separation of avatar, tracking, world and simulation.
- [Architecture decisions](docs/architecture/DECISIONS.md) — recorded decisions and rationale.
- [Tracking experiments](docs/tracking/README.md) — tracking paths and open questions.
- [Simulation](docs/simulation/README.md) — workpiece state and authority.
- [Unity build sheet](docs/prototype/UNITY-BUILD-SHEET.md) — initial VRChat experiment.
- [Local Unity prototype](docs/prototype/LOCAL-UNITY-PROTOTYPE.md) — source scaffold and first verification gate.
- [Roadmap](docs/ROADMAP.md) — staged development milestones.
- [Testing plan](docs/testing/TEST-PLAN.md) — verification approach.
- [Evidence statuses](docs/STATUS.md) — how claims are classified.
- [Brand style guide](branding/STYLE-GUIDE.md) — ORP visual language and attribution.
- [Project website](index.html) — ORP-branded Virtual Workshop landing page.
- [Licensing](Licensing/README.md) — GPL-3.0 code, CC BY-SA visuals and DAL-1.0 provenance.
- [Contributing](CONTRIBUTING.md) — how to submit changes and experiments.

## Current constraints

This project is not affiliated with or endorsed by VRChat, its platform operators, hardware vendors or training institutions. Platform APIs and SDK behavior may change. Compatibility claims must name the tested SDK, client, hardware and test conditions.

The repository contains documentation, the ORP-native website source and an unverified local Unity source scaffold. The website deployment workflow is present, but GitHub Pages is not yet configured for this repository. It does not contain a complete Unity project, a production-ready simulator, a working VRChat integration, certified training content or validated assessment instruments.

## ORP Δ

**Grounding > Mirroring**  
**Recoverability > Completion**  
**Provenance Preservation > Coherent Storytelling**  
**Governance > Persona**  
**Stability > Recursion**

Without testing against reality, a system can produce an astronomical quantity of internally coherent nonsense.
