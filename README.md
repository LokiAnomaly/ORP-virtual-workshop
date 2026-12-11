# ORP Δ — Virtual Workshop

<p align="center">
  <img src="https://raw.githubusercontent.com/LokiAnomaly/ORP/main/Docs/banner.webp" alt="ORP Δ — Chaos & Entropy Research Department banner" width="100%">
</p>

<p align="center">
  <strong>MODE: GROUNDED</strong><br>
  <em>Applied systems. Shared interaction. Verifiable competence.</em>
</p>

<p align="center">
  <img src="docs/media/virtual-workshop-system.svg" alt="Virtual Workshop system architecture" width="100%">
</p>

**Virtual Workshop** is a multiplayer, embodied learning environment concept. It combines existing social-VR capabilities—avatars, hand and body tracking, face tracking, haptics and synchronized avatar motion—with shared practical workspaces, task-specific simulation and human instruction.

The central idea is simple: **do not rebuild the participant's tracking and presentation stack as a collection of independent networked world objects if the avatar already provides a synchronized representation of that participant.** Attach participant-owned equipment to the avatar rig where appropriate, let the platform carry the avatar presentation, and keep the shared workpiece and its authoritative state in a separate simulation layer.

The project begins with electronics training, especially guided PCB soldering, but the architecture is intended to support other practical skills where embodied manipulation, shared observation and feedback matter.

> The avatar carries the tools. The world carries the task. The simulation carries the consequences. The instructor guides the learner. Reality validates the result.

## The core idea

A learner joins a shared VR workshop as their own avatar. Their existing hand/body tracking drives their avatar. Tools and equipment can be mounted to the avatar's hand or body anchors, so they move with the participant and appear to other users through the avatar's supported synchronization path.

The workshop itself remains a separate system. A shared PCB, machine, workpiece or training station is represented in the world. The world interprets interaction events and passes them to a task-specific simulation. That simulation updates the workpiece state, task progress and feedback under an explicitly defined authority model.

This division avoids confusing a convincing visual representation with a verified physical interaction. Seeing a soldering iron in someone's hand is not, by itself, proof that its tip contacted the correct pad, that heat was applied correctly or that the shared workpiece should change state.

<p align="center">
  <img src="docs/media/avatar-equipment-flow.svg" alt="Participant tracking, avatar-attached equipment and shared workshop interaction flow" width="100%">
</p>

## What makes the approach interesting

- **Reuse what already exists.** Social VR already has avatar rigs, synchronized motion, hand/body tracking, face tracking and a growing ecosystem of trackers and haptic equipment. The project investigates how far those systems can be composed before custom infrastructure is necessary.
- **Avatar-attached equipment.** A participant's virtual soldering iron, screwdriver, probe or other tool can be attached to a suitable avatar rig anchor. Its visual presentation follows the avatar rather than requiring every tool to be independently positioned and synchronized as a world prop.
- **Multiple tracking paths can coexist.** The design explores platform-native face tracking as a possible source for selected non-facial equipment controls, while a separate VRCFaceTracking path can continue to drive the avatar's actual facial expressions. These are distinct integration paths and must be tested for endpoint, parameter and ownership conflicts.
- **Shared simulation stays authoritative.** Workpiece state, contact interpretation, task rules and consequences are not delegated to avatar visuals. They belong to a clearly defined world/simulation authority.
- **Human instruction is central.** An instructor can demonstrate, observe, guide, annotate and evaluate. AI assistance is optional and not a prerequisite for the concept.
- **Virtual practice is a means, not proof.** Learning transfer must be checked against physical tasks and qualified human assessment.

## System layers

| Layer | Responsibility |
|---|---|
| Participant and hardware | Human actions; headset, controllers, hand/body/face trackers and optional haptics |
| Tracking and input | Converts available sensor signals into platform-supported avatar or control inputs |
| Avatar and equipment | Represents the participant; carries attached tools and presents synchronized motion |
| Shared workshop world | Workstations, workpieces, task instructions, interaction zones and instructor view |
| Contact and interaction | Interprets candidate contact events and validates them against task context |
| Task simulation | Updates workpiece state, simplified physical variables, task progress and feedback |
| Instruction and evaluation | Human demonstration, observation, annotation, feedback and review |
| Session records | Versioned, minimal records for recovery, provenance and experiment analysis |

### Two separate face-tracking roles

The prototype explores two independent purposes rather than treating face tracking as one undifferentiated channel:

1. **Platform-native VR face tracking:** investigate whether supported Unified Expressions values and platform parameter behaviors can be mapped to selected equipment animation/control parameters. This is an experimental control path, not a claim that face tracking is a general-purpose arbitrary sensor bus.
2. **VRCFaceTracking:** retain a separate supported path for actual facial expression animation and blendshape control.

The two systems must not accidentally compete for the same OSC endpoint or write to the same parameters. Their exact behavior, remote visibility, update characteristics and failure recovery must be verified against current platform documentation and real clients. A temporary mapping such as jaw-open to a tool trigger is only a plumbing proof; it is not a proposed ergonomic control scheme.

## First use case: multiplayer electronics workshop

The first vertical is an electronics workshop with a shared PCB and a virtual soldering iron.

A learner can:
- enter a workshop with their own compatible avatar;
- use tracked hand motion to handle avatar-attached equipment;
- see a shared PCB and task-specific instructions;
- practise a sequence of tool interactions;
- receive visible task feedback;
- be observed and guided by a human instructor;
- review a session record and repeat the exercise.

An instructor can:
- demonstrate a procedure from their own avatar;
- observe the learner's tool presentation and task state;
- pause, explain, annotate and correct;
- compare the learner's actions with task requirements;
- decide when a physical exercise or additional practice is needed.

The first simulation should be deliberately bounded. It may begin with pad identity, contact region, contact duration and a simplified exposure/temperature state. It must not be presented as physically accurate soldering until it is calibrated against physical measurements and validated.

## Prototype sequence

1. **Local Unity interaction proof** — compile the existing source scaffold, create one tool-tip trigger and one PCB pad, and verify event flow.
2. **Avatar equipment presentation** — attach a tool to a test avatar hand anchor and compare local and remote presentation with two clients.
3. **Independent tracking experiments** — test native face-tracking parameter behavior and the separate facial-expression path; record conflicts, latency and failure behavior.
4. **Shared workpiece interaction** — compare world contact receivers and avatar-bone-based approaches; define authority, replication, late join and recovery.
5. **Instructor workflow** — add demonstration, observation, annotation, task review and session records.
6. **Physical transfer evaluation** — compare a bounded virtual exercise with an equivalent physical task under a documented evaluation protocol.

## Current implementation boundary

**Repository status: documentation and experimental source scaffold.** The repository contains a small set of local Unity C# scripts, but they have not yet been compiled or run in Unity in this workflow. There is no claim of a completed VRChat integration, synchronized avatar tool, production multiplayer simulator, validated thermal model or certified training system.

See [implementation status](docs/STATUS.md), [local Unity prototype boundary](docs/prototype/LOCAL-UNITY-PROTOTYPE.md), [build sheet](docs/prototype/UNITY-BUILD-SHEET.md) and [test plan](docs/testing/TEST-PLAN.md).

## Repository guide

- [Project vision](docs/vision/PROJECT-VISION.md)
- [Complete architecture](docs/architecture/COMPLETE-ARCHITECTURE.md)
- [Architecture overview](docs/architecture/OVERVIEW.md)
- [System boundaries](docs/architecture/SYSTEM-BOUNDARIES.md)
- [Architecture decisions](docs/architecture/DECISIONS.md)
- [Tracking and avatar synchronization](docs/tracking/README.md)
- [Shared simulation](docs/simulation/README.md)
- [Unity build sheet](docs/prototype/UNITY-BUILD-SHEET.md)
- [Local Unity source scaffold](docs/prototype/LOCAL-UNITY-PROTOTYPE.md)
- [Development roadmap](docs/ROADMAP.md)
- [Test plan](docs/testing/TEST-PLAN.md)
- [Evidence and implementation statuses](docs/STATUS.md)
- [ORP Δ framework](ORP-DELTA.md)
- [Brand style guide](branding/STYLE-GUIDE.md)
- [Project website source](index.html)
- [Licensing and provenance](Licensing/README.md)
- [Contributing](CONTRIBUTING.md)

## Design constraints

- Avatar pose and tool visuals are presentation signals, not authoritative proof of contact.
- Face-tracking values are not assumed to be arbitrary high-bandwidth telemetry.
- Remote tracking fidelity, latency, filtering and update behavior must be measured.
- World-side contact methods may be approximate; false positives and missed contacts must be tested.
- VRChat should not be assumed to provide a deterministic dedicated simulation server.
- Shared state needs explicit ownership, late-join reconstruction and disconnect recovery.
- Haptics can improve feedback but do not automatically reproduce real tool forces, heat or material behavior.
- Accessibility, comfort, privacy and data minimization must be considered from the beginning.
- No training or certification claim is made without suitable evidence.

## ORP Δ governance

**Grounding > Mirroring**  
**Signal > Narrative**  
**Recoverability > Completion**  
**Provenance Preservation > Coherent Storytelling**  
**Governance > Persona**  
**Stability > Recursion**

Without testing against reality, a system can produce an astronomical quantity of internally coherent nonsense.
