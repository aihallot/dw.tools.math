# Bounded Poisson sampling GREEN (RS934)

RS933 delivered 138 tests first pass under executor 0.1.83. Retain evaluation and guarded inverse unchanged.

Use the existing high-53 half-open uniform stream and guarded inverse, with immutable transform identity and explicit positive raw draw budget. The constructor numerical budget remains shared across inverse evaluations. Consume exactly one word even for the zero law. Invalid requests refuse before drawing; inverse refusal retains the consumed word. No retry or rollback. The finite grid and empirical inverse guard do not establish exact Poisson sampling; refused draws must not be silently resampled. Replay is scoped to the same numerical runtime, parameters, budgets and checkpoint. No admission. All HOLDs retained. Local qualification pending.
