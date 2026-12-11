# Project vision

## One-sentence description

Virtual Workshop is a multiplayer, embodied learning environment that composes existing social-VR avatars, tracking and haptic systems with shared practical workspaces, task-specific simulation and human instruction.

## The opportunity

Practical skills require more than information. Learners need to see a procedure, manipulate tools, understand spatial relationships, make mistakes, receive feedback and repeat a task. Traditional workshops provide this through physical equipment and an instructor, but access can be limited by location, cost, scheduling, equipment availability and instructor capacity.

Video calls and tutorials can explain a task but do not create a shared embodied workspace. Social VR already provides a different starting point: people can inhabit avatars together, use tracked movement, share a space and—in compatible setups—use hand, body and face tracking and haptic hardware.

The opportunity is to compose those existing capabilities into a practical training environment, not to reinvent every tracker or networked avatar system.

## The central design idea

Use the participant's avatar as the synchronized carrier for participant-owned equipment. Attach a virtual tool to an appropriate avatar hand/body anchor so that it follows the participant's tracked avatar motion and is presented to other users through the platform's avatar synchronization.

Keep the shared task separate. A world-side workshop contains the workpiece and task context. A simulation layer interprets validated interaction events and updates the shared workpiece state. An instructor observes and guides the learner.

This produces a deliberate separation:

- **Avatar:** who is acting, and how their tool is visually presented.
- **World:** where the task takes place and what workpiece is shared.
- **Simulation:** what the interaction means for the workpiece.
- **Instructor:** how the learner is guided and evaluated.
- **Evidence:** what was actually observed and tested.

## Why avatar-attached tools

A naive architecture could make every participant's screwdriver, soldering iron, probe or other hand-held item an independent networked world object. That may be appropriate for some interactions, but it duplicates responsibilities that the avatar system may already solve.

The avatar-first hypothesis is to mount the visual equipment to the avatar rig and reuse the participant's existing synchronized representation. The avatar carries the equipment visually; the world does not need to independently network every small transform just to show what the participant is holding.

This is a hypothesis to test, not a blanket claim that avatar synchronization solves physics, tool-tip accuracy or interaction authority. The world still needs its own contact and simulation logic.

## Multiple tracking systems, separate purposes

The project specifically explores coexistence rather than forcing one tracking system to do everything.

- Existing hand/body tracking drives the avatar pose and therefore the attached equipment presentation.
- Platform-native face tracking may expose supported Unified Expressions and parameter behaviors that can be experimentally mapped to non-facial equipment controls.
- VRCFaceTracking can remain a separate path for actual facial blendshape animation.

The native face-tracking path is not treated as an arbitrary sensor bus. Remote fidelity, update rate, parameter limits, conflicts and tracking-loss behavior must be measured. A temporary jaw-open mapping is a proof-of-connection only, not a final ergonomic control scheme.

## First application: electronics workshop

The initial use case is a shared electronics workshop, starting with PCB soldering. It provides a bounded task with identifiable components and visible actions.

The learner handles an avatar-attached soldering iron, works over a shared PCB and follows a structured exercise. The instructor can demonstrate, observe, annotate and provide feedback. The simulation can begin with simple pad/contact/exposure states and become more sophisticated only when there is evidence to justify it.

The objective is to create a useful practice and instruction loop—not to pretend that a virtual soldering iron is physically identical to a real one.

## Intended users

- learners developing practical and technical skills;
- instructors demonstrating and guiding procedures;
- evaluators reviewing task evidence;
- training organizations designing repeatable exercises;
- workshop creators building task-specific environments.

## Product principles

### Integrate before reinventing
Use existing avatar, tracking, haptic and social-VR capabilities where they are fit for purpose. Add custom systems only to solve demonstrated gaps.

### Separate presentation from authority
A rendered avatar/tool pose is not proof of contact or permission to mutate a shared workpiece. Keep world interaction and simulation authority explicit.

### Human instruction first
The initial product is instructor-led. AI may assist with translation or documentation later, but it is optional.

### Make failure recoverable
Tracking loss, disconnects, late joins and authority changes must have defined behavior. Preserve failed experiments and their provenance.

### Validate real-world transfer
Virtual task completion is not certification. Any claim about physical competence requires an appropriately designed physical assessment.

### Design for different hardware
Support capability tiers and graceful fallbacks. Do not make expensive full tracking mandatory for every task unless the learning objective genuinely requires it.

### Minimize sensitive data
Prefer task events and derived state over retaining raw face/body/hand tracking streams. Make consent and retention explicit.

## What success looks like

A learner can join a workshop, use their avatar and supported tracking setup to handle virtual equipment, interact with a coherent shared workpiece, receive useful human guidance and repeat a task. The instructor can observe enough of the interaction to provide feedback. The system can recover from ordinary failures. Finally, the project can test whether the virtual practice improves performance on a corresponding physical exercise.

## What this project is not

It is not a new tracking hardware company, a replacement for VRChat, a promise of perfect physics, a fully autonomous AI school or a claim that virtual training replaces physical practice. It is an applied systems experiment in composing existing capabilities into a useful, verifiable training workflow.
