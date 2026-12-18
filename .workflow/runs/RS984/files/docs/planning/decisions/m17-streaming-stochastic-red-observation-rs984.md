# M17 W01 C04 — Streaming and stochastic process RED observation (RS984)

RS983 delivered at a9d48f72e715da82deeba9bc2a22088a923eeea5, attempt 1, first-pass success, executor 0.1.83: 384 focused tests, five rehearsed structural checks, no warnings or boundary violation. C04, task and RED are ready. See [receipt](../../../.aura/workflow/reports/RS983/attempt-001.json) and [proof](../../../.workflow/runs/RS983/preparation-proof.json).

Activate C04, task and RED only; GREEN and VERIFY remain not-ready. The [ledger](../evidence/m17-streaming-stochastic-oracles-rs984.json) pins retained sources and freezes independent candidate references for:
- empirical strict/inclusive rank counts with ties, distinct existing nearest-rank and Type-7 batch medians;
- half-open histogram bins, underflow and overflow and mass conservation;
- complete count-based trailing windows with direct recomputation and eviction;
- two disjoint partitions with independently recomputed moments, observing existing ordered checkpoint replay, not an implemented merge;
- finite two-state integer-weight Markov paths, with exact enumerated probabilities after two and three transitions; observe existing bounded draw replay separately.

These are candidate reference semantics, not an approved streaming approximation guarantee, histogram/window API, merge admission or process implementation. RED must refine error semantics, bounds, refusal behavior, deterministic replay, explicit deferrals and API contracts before GREEN. Preserve the RS513 rejected performance design and independent M11/M12 and temporal contracts. No production source, Discovery, publication or HOLD changes. Roadmap 0.1.651. Six observation tests and retained controls are staged; execution pending locally.
