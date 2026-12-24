# M15 C05 T1 — Minimal exact wire RED observation (RS642)

RS641 delivered at `608ba48ece2e58eab7fd1219a74c66e6618e1008`, attempt 001, first-pass success, executor 0.1.82. C01 and its task and Decision leaf are done. C05, T1 and RED are ready. RS642 activates these three nodes; it does not close RED or ready GREEN.

## Observation protocol

The [RS640 ADR](m15-quantity-architecture-adr-rs640.md) and [independent expected corpus](../evidence/m15-minimal-wire-oracles-rs640.json) are retained byte-for-byte. The corpus contains 12 positive, 35 negative and four byte-boundary vectors; none is a production-wire result. The proposed public API has not been admitted.

Use the existing quantity MSTest project and the six focused tests in `tests/projects/dw.quantities.tests/M15WireRedTests.cs`. Observe the compiled core and Standard assemblies for the three proposed types, normalized exact rationals and independent decimal/binary64 values, 250 g as 1/4 kg with explicit presentation identity, profile ambiguity and distinct catalogue identity, tagged affine temperature behavior, and historical math-ir/1 canonical bytes and its existing lexical/1024-character behavior. A confirmed missing proposed API is an intentional RED observation, not an infrastructure failure. The absence assertion must be replaced with actual positive public-contract assertions in GREEN, after RED evidence is delivered and reconciled. The remaining controls are retained.

The existing core can represent magnitudes beyond the proposed wire limits. Do not extend the new wire budget into the existing arithmetic or IR guard. Preserve the existing source and package graph, aliases, dimension-only semantics and affine behavior. No production source, dependency, package, provider, or sibling mutation. Do not use the test success count as evidence that any of the expected new wire vectors execute.

Run the exact focused test command with locked restore and NuGet audit. The durable local report is the actual observation evidence; this document specifies expected observations only. After success, reconcile that report and the native RED lifecycle before preparing GREEN. EXT-MATH-WIRE remains HOLD; M13 remains blocked and C02/C03/C04 plus the final Discovery/M20 gates remain intact. T2 independent package-only qualification and any needed publication authorization remain separate.
