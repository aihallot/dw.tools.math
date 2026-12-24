# Bounded Gamma inverse GREEN (RS939)

RS938 delivered 160 tests first pass under executor 0.1.83. Retain all HOLDs.

Reuse the qualified Gamma scaled-tail implementation with an explicit work limit per evaluation and a shared total numerical step budget capped at 65536. Search the scaled [0,128] bracket by at most 160 bisections; use the lower probability for p <= 0.5 and direct survival for p > 0.5. Require relative bracket width <= 2e-10 and relative probability residual <= 2e-8, and re-evaluate the projected finite positive result within the same budgets. Zero maps to zero; one, invalid inputs, nonrepresentable projections, exhausted work and unresolved crossings refuse. No universal error bound or truncation of the law. Extremely small probabilities may refuse within the bounded inverse work/profile.

Stage G03 exponential reduction, independent Erlang and half-integer crossings, small and near-one probabilities, monotonicity and explicit negative cases. Gamma sampling, beta, independent verification and admission remain open. Local qualification pending.
