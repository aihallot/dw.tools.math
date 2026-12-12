# M14 C03 — Exact CLR civil and signed elapsed ticks GREEN (RS825)

RS824 delivered at `e357b76fb7ebac138a8ad7d180f3f27851c864a9`, attempt 001, first-pass success, executor 0.1.82. The receipt attests 16 numeric tests (including 65 independent rounding literals and formatter parity), nine temporal tests and 16 retained scientific tests, plus 14 actual compiler-positive controls and 16 isolated refusals. U09 and Q08 passed. All four structural rehearsals passed and no mutation boundary was violated.

Implement the third slice selected by RS815 and RS821, in the existing temporal project only. The new ClrTickConversions facade separates exact civil ticks (zero origin at 0001-01-01, explicit supported uniform scale and zero offset, civil range 0 through 3155378975999999999) from signed elapsed ticks (full Int64). Both have a 100 ns quantum. Reuse ExactRational, TemporalExactPolicy, TemporalInstant, SignedElapsedDuration and ExactRationalBudget.TryScaleToInt64; do not introduce a new numerical kernel or BCL object mapping.

Civil import requires the exact scale identity and civil range before rational construction. Export validates the exact civil coordinate range before scaling and refuses loss; no rounding or narrowing of the core instant range. Elapsed conversion has no civil epoch, uses the retained exact scaling statuses and does not inherit civil bounds. No DateTimeKind, ambient zone/clock, leap-aware UTC, implicit cast or provider admission.

The five focused temporal tests exercise K01–K08, both civil bounds, independent literal coordinate checks, signed elapsed bounds, exact inverse, invalid/null authority and range-before-resolution refusal. The incremental actual-binary harness retains the 14 positive and 16 negative Unix/rounding cases and adds six CLR positives and seven isolated actual compiler refusals, including K09. The affected retained exact Unix, rounding and Int64 scaling tests are also selected. Actual outcomes remain pending local execution.

The original CLR RED missing-type probe remains immutable history; remove its command from the active recipe as it is no longer applicable after this implementation. Preserve all frozen reference rows and prior receipts. No changes to the numerical substrate, prior adapters, project/lock/dependency graphs, Discovery, provider or distribution policy.

Roadmap 0.1.492. GREEN remains in progress; the strict uniform timestamp text slice is next after durable qualification.
