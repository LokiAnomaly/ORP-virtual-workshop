# Complete system architecture

**Status: PROPOSED / EXPERIMENTAL.** This is the complete intended architecture and research direction. It is not a claim that the integrations or runtime systems are already implemented.

## 1. Architectural thesis

Virtual Workshop composes capabilities that already exist across social VR, avatar systems, tracking hardware and interactive simulation.

The participant's avatar is the synchronized representation of the participant. Where technically suitable, participant-owned tools are attached to the avatar rig and follow its tracked motion. This uses the avatar's existing presentation and synchronization path instead of treating every hand-held tool as an independent networked world object.

The avatar is not the simulator. The shared world owns the workshop context; the simulation layer owns task-specific workpiece state and consequences. The instructor remains responsible for teaching and human evaluation.

**Core separation:**
- Avatar = participant representation and synchronized tool presentation.
- Tracking = measurements/estimates that drive avatar or control inputs.
- World = shared workspace and interaction context.
- Simulation = workpiece state and task consequences.
- Instructor = demonstration, guidance and evaluation.
- Evidence = records that show what was actually tested.

## 2. Participant and hardware layer

The participant may use any supported combination of:
- VR headset and controllers;
- hand tracking;
- full-body tracking;
- face tracking;
- haptic gloves, suits or other feedback hardware;
- optional instrumented physical tools or companion devices, if a later experiment justifies them.

The design does not require every participant to own the same hardware. The workshop should define capability tiers and graceful fallbacks. A learner with controller tracking should still be able to participate in a task designed for that tier; additional tracking may improve fidelity but must not silently become a hard requirement.

## 3. Avatar as synchronized equipment carrier

A tool can be placed under a suitable avatar rig anchor (for example, a hand mount) and configured to follow the participant's tracked avatar motion. Examples include:
- soldering iron attached to a hand;
- screwdriver, wrench or probe attached to a hand;
- wearable instrument or safety equipment attached to a body anchor;
- visual status indicators or interaction handles attached to the tool.

This is primarily a presentation strategy. It can reduce the need to independently network every tool transform, but it does not guarantee precise remote tool-tip coordinates, collision authority or high-frequency sensor telemetry.

Avatar compatibility, attachment offsets, animation layers, hand pose, avatar swapping, respawn, tracking loss and remote viewing all require tests.

## 4. Tracking architecture: independent paths

### 4.1 Hand and body tracking

Hand and body tracking drive the avatar's pose through platform-supported mechanisms. The tool follows the corresponding avatar anchor. The project should measure how accurately remote observers see the tool relative to the workpiece, rather than assuming the local tracking quality is preserved unchanged over the network.

### 4.2 Platform-native face tracking as an experimental control path

Investigate the VR platform's native face-tracking support and supported parameter behaviors. The hypothesis is that selected Unified Expressions values can drive chosen non-facial Animator parameters, which in turn can control equipment presentation or a limited interaction state.

This is a constrained experiment:
- It depends on the platform's supported face-tracking and parameter behavior.
- It is not a general-purpose arbitrary sensor-data transport.
- Remote visibility and update fidelity must be measured.
- Parameter limits, filtering, conflicts and tracking-loss behavior must be documented.
- A jaw-open-to-trigger mapping is only a proof that a path can be connected; it is not a final user-interface design.

### 4.3 VRCFaceTracking for actual facial expression

A separate VRCFaceTracking path may continue to drive facial blendshapes and avatar expressions. It must be configured independently from the native control experiment. Confirm current VRCFaceTracking OSC and avatar-parameter behavior for the selected software version.

Do not configure two systems to compete for the same OSC endpoint or let two systems write the same parameter unintentionally. Document which process owns each input and output.

### 4.4 Tracking fallback and recovery

Every tracked input needs a defined unavailable state:
- tracking absent at join;
- tracking temporarily lost;
- tracking software restarted;
- avatar changed or respawned;
- participant switches hardware mode;
- remote updates become stale or degraded.

The tool should return to a safe neutral presentation/input state rather than retaining a stale active command.

## 5. Shared workshop world

The world contains the shared environment:
- stations and work surfaces;
- workpieces such as PCBs;
- task steps and visual instructions;
- interaction zones;
- instructor demonstration and observation tools;
- feedback and status displays.

The world provides context and interprets interaction events. It should not blindly accept a remote avatar's rendered appearance as proof that an interaction occurred.

## 6. Contact and interaction interpretation

Candidate approaches include:
1. world-side contact receivers paired with avatar/tool contact senders;
2. world-side inspection of available avatar bone transforms;
3. a dedicated interaction proxy or local tool collider;
4. optional instrumented hardware/companion input in later stages.

Each approach has trade-offs in fidelity, ownership, platform support, latency, false positives and implementation complexity. The first prototype should compare simple candidates instead of assuming one is reliable.

Contact interpretation should consider task context: correct tool, correct workpiece, correct region, permitted task step and plausible duration. The event should be recorded with its source and confidence/limitations. A contact event is not automatically a physically accurate force or temperature measurement.

## 7. Simulation and authority

The simulation layer updates shared workpiece state. For the electronics example it may track:
- board and pad identity;
- target pad and task step;
- tool-tip contact region;
- contact duration;
- simplified thermal/exposure state;
- completion, error and recovery conditions.

Start with a simple event model. Do not label normalized exposure as temperature or claim realistic solder flow. A later thermal model needs physical assumptions, measurements, calibration and validation.

Every shared state object needs one explicit authority at a time. Define:
- who may submit interaction events;
- who validates and applies them;
- how state updates replicate;
- how late joiners reconstruct state;
- what happens on disconnect or ownership transfer;
- how inconsistent state is detected and recovered.

VRChat is not assumed to be a deterministic dedicated simulation server. A world object owner may be an experimental authority for a prototype, but ownership transfer, malicious or malformed inputs, race conditions and recovery must be tested. If the required guarantees exceed platform capabilities, a separate authoritative service may be considered later—not assumed at the start.

## 8. Instruction and learning workflow

The first product model is instructor-led:
- instructor demonstrates a task;
- learners observe from their own viewpoint;
- instructor can highlight or annotate a workpiece;
- learner practises while instructor observes;
- task state and notable events can be reviewed;
- instructor provides feedback and decides whether repetition or physical practice is needed.

The design should support multilingual instruction and accessible alternatives for participants with different hardware. AI can optionally assist with translation, session notes or content preparation, but it is not the instructor and is not required for the MVP.

## 9. Haptics and sensory feedback

Existing haptic devices may provide vibration, pressure or other feedback, depending on supported hardware and integrations. The architecture treats haptics as an optional output channel.

Do not claim that haptics reproduce real tool forces, heat, vibration spectra or material resistance unless those properties have been measured. A visual/haptic cue can communicate a simulated state without being physically equivalent to the real task.

## 10. Persistence, provenance and privacy

Persist only information needed for session continuity, instructor review and evaluation. Potential records include:
- task and session identifiers;
- software/SDK/avatar/world versions;
- task-step transitions;
- interaction events and their source;
- simulation state changes;
- instructor annotations;
- test conditions and known limitations.

Tracking data can be sensitive. Avoid retaining raw face, body or hand streams by default. Define consent, retention, access and deletion rules before collecting participant data. Keep evidence records separate from marketing claims.

## 11. Initial vertical: electronics / PCB soldering

The first vertical is a small, bounded electronics exercise:
1. Learner enters a shared workshop.
2. Learner's avatar presents a soldering iron attached to the selected hand.
3. The world presents a PCB and target pads.
4. The learner follows a task step while the instructor observes.
5. A candidate contact method emits an interaction event.
6. The simulation validates the event against task context and updates a deliberately simplified workpiece state.
7. The instructor reviews the result and provides feedback.
8. The learner repeats the exercise and later performs an equivalent physical task.

The initial goal is not to create a perfect soldering simulator. It is to prove that participant-owned equipment presentation, shared workpiece interaction and instructor workflow can be composed into a useful training loop.

## 12. Verification plan

Build in dependency order:
1. compile and run the local Unity source scaffold;
2. test local tool input and contact events;
3. test avatar attachment locally;
4. test remote avatar/tool presentation with two clients;
5. test the native tracking control experiment;
6. test independent facial expression tracking;
7. compare contact-detection approaches;
8. implement a minimal shared state authority;
9. test late join, disconnect and authority recovery;
10. add instructor workflow;
11. evaluate a bounded virtual-to-physical task transfer study.

Every test record must include versions, hardware, network conditions, procedure, expected result, observed result, failures and limitations. A failed experiment is a useful result and must remain visible.

## 13. Non-goals and limits

The initial project does not claim:
- a new face/body tracking system;
- a replacement for existing avatar or tracking ecosystems;
- arbitrary high-bandwidth sensor networking through face tracking;
- deterministic authoritative simulation supplied by VRChat;
- physically exact tool contact or thermal behavior;
- automatic certification or proof of professional competence;
- that virtual practice can replace all physical training;
- that AI is necessary to teach the workshop.

## 14. Architecture success criteria

The architecture is useful if it can demonstrate, under recorded conditions:
- participant-owned equipment follows the avatar consistently;
- remote users can interpret tool presentation;
- tracking paths remain independent and recover safely;
- shared workpiece state is coherent across clients;
- interaction events have traceable sources and limitations;
- instructors can guide and evaluate learners;
- the virtual exercise can be compared fairly with physical performance.
