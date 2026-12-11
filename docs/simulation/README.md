# Shared simulation

**Status: PROPOSED.**

The simulation layer represents shared workpiece state and task-specific consequences. It is separate from avatar animation and equipment presentation.

## Initial electronics exercise

A first PCB exercise may model:
- board and pad identity;
- tool-tip contact region;
- selected task step;
- contact duration;
- simplified temperature state;
- completion and error conditions.

The first version should deliberately use a simple model. A visually convincing simulation is not automatically a physically accurate soldering model.

## Authority and synchronization

Define one authority for each shared state object. Specify how updates are replicated, how late joiners reconstruct state, and what happens when the authority disconnects or ownership changes.

Do not infer reliable contact or exact tool-tip position solely from a rendered avatar pose. Compare candidate methods (for example, world-side contact receivers versus reading avatar bone transforms) under recorded test conditions.

## Validation boundary

Any thermal or material model must be labeled as simplified until validated against appropriate physical measurements. Assessment claims require separate evidence.
