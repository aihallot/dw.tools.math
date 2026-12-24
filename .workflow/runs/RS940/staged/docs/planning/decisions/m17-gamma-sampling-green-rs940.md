# Bounded Gamma sampling GREEN (RS940)

RS939 delivered 164 tests first pass under executor 0.1.83. Retain all HOLDs.

Use the versioned splitmix64-gamma-inverse-cdf/v1 transform: one raw word, high 53 bits mapped to the half-open uniform grid [0,1), then the bounded Gamma inverse. Zero maps to zero. Validate transform identity and both budgets (1..65536) before drawing; the constructor retains its per-tail bound and the explicit numerical budget governs total inverse work. Counter exhaustion refuses without a draw. Numerical refusal after a draw retains the consumed word; no retry, cache, rollback or clipping. The finite-grid transform is approximate and inherits the inverse's numerical profile and refusals rather than defining a truncated Gamma law. Bitwise replay is scoped to the same numerical runtime profile.

Stage independent exponential and Erlang crossing witnesses, endpoint and exact next-word accounting, checkpoint replay, invalid requests and numerical refusal tests. Beta, independent VERIFY and admission remain open. Local qualification pending.
